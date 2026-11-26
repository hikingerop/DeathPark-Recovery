// Stage37.2 scene wiring: assigns the recovered assets to the scene components exactly where the APK references them
// (Recovery372/SceneData/Wiring_XX.json, keys resolved through Recovery372/AssetIndex.json):
// Animator.m_Avatar / m_Controller, PlayableDirector.m_PlayableAsset + m_SceneBindings (track -> scene object, APK order),
// AudioSource.OutputAudioMixerGroup, MeshFilter.m_Mesh (only where still empty), NavMeshSettings.m_NavMeshData, and the
// light probes / reflection-probe cubemaps / generated skybox reflection through Stage372SceneDataRestore.
// Report: Assets/ParkProject/Stage371_Generated/Reports/Stage372_Wiring.json. Re-runnable (assignments are idempotent).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ParkProject.Recovery35;
using ParkProject.Recovery371;
using ParkProject.Recovery372;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;

namespace ParkProject.EditorTools
{
    public static class ParkStage372Wiring
    {
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };
        static readonly Dictionary<string, Type> typeCache = new Dictionary<string, Type>();

        public static void RunBatch()
        {
            try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static Type EngineType(string name)
        {
            if (typeCache.TryGetValue(name, out var t)) return t;
            t = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("UnityEngine"))
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
                .FirstOrDefault(x => x.Name == name && typeof(Component).IsAssignableFrom(x) && (x.Namespace ?? "").StartsWith("UnityEngine"));
            return typeCache[name] = t;
        }

        static Type ScriptType(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return null;
            if (typeCache.TryGetValue("MB:" + fullName, out var t)) return t;
            t = TypeCache.GetTypesDerivedFrom<MonoBehaviour>().FirstOrDefault(x => x.FullName == fullName || x.Name == fullName);
            return typeCache["MB:" + fullName] = t;
        }

        static void Inc(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int v); d[k] = v + 1; }
        static string J(Dictionary<string, int> d) => "{" + string.Join(",", d.OrderBy(kv => kv.Key).Select(kv => $"\"{kv.Key}\":{kv.Value}")) + "}";

        public static void Run()
        {
            var sb = new StringBuilder("{\n"); bool firstScene = true;
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                {
                    string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    // UI layout components (ugui, ExecuteAlways) re-drive RectTransforms after load; this tool only assigns
                    // references, so every RectTransform is restored to its serialized (APK) layout before saving.
                    var rts = UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                        .Select(rt => (rt, rt.anchorMin, rt.anchorMax, rt.anchoredPosition, rt.sizeDelta, rt.pivot, rt.localPosition)).ToList();
                    var refs = UnityEngine.Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    if (refs.Length == 0) continue;
                    int index = refs[0].sceneIndex;
                    var gos = refs.GroupBy(r => r.originalGameObjectPathId).ToDictionary(g => g.Key, g => g.First().gameObject);
                    var plan = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"Assets/ParkProject/Recovery372/SceneData/Wiring_{index:00}.json"));
                    var ok = new Dictionary<string, int>(); var fail = new Dictionary<string, int>(); var failList = new List<string>();

                    Component Comp(Dictionary<string, object> w)
                    {
                        if (!gos.TryGetValue((string)w["go"], out var go)) return null;
                        string type = (string)w["type"];
                        Type ty = type == "MonoBehaviour" ? ScriptType(w["script"] as string) : EngineType(type);
                        if (ty == null) return null;
                        var all = go.GetComponents(ty); int ord = Convert.ToInt32(w["ordinal"]);
                        return ord < all.Length ? all[ord] : null;
                    }
                    UnityEngine.Object SceneObj(Dictionary<string, object> w)
                    {
                        if (w == null) return null;
                        string type = (string)w["type"];
                        if (type == "GameObject") return gos.TryGetValue((string)w["go"], out var g) ? g : null;
                        if (type == "Transform" || type == "RectTransform") return gos.TryGetValue((string)w["go"], out var g2) ? g2.transform : null;
                        return Comp(w);
                    }

                    foreach (Dictionary<string, object> f in (List<object>)plan["fields"])
                    {
                        string what = (string)f["type"] + "." + (string)f["field"];
                        var c = Comp(f);
                        if (c == null) { Inc(fail, what + ":noComponent"); continue; }
                        var so = new SerializedObject(c); var p = so.FindProperty((string)f["field"]);
                        if (p == null) { Inc(fail, what + ":noProperty"); continue; }
                        if (f.ContainsKey("onlyIfEmpty") && p.objectReferenceValue != null) { Inc(ok, what + ":alreadySet"); continue; }
                        var o = ParkStage372Build.ResolveKey((string)f["key"], (string)f["field"] == "OutputAudioMixerGroup" ? typeof(UnityEngine.Audio.AudioMixerGroup) : null);
                        if (o == null) { Inc(fail, what + ":unresolved"); if (failList.Count < 40) failList.Add(what + " " + f["key"]); continue; }
                        p.objectReferenceValue = o; so.ApplyModifiedPropertiesWithoutUndo();
                        if (p.objectReferenceValue != o) { Inc(fail, what + ":rejected"); failList.Add(what + " rejected " + f["key"]); continue; }
                        Inc(ok, what);
                    }
                    foreach (Dictionary<string, object> d in (List<object>)plan["directors"])
                    {
                        var c = Comp(d) as PlayableDirector;
                        if (c == null) { Inc(fail, "PlayableDirector:noComponent"); continue; }
                        var so = new SerializedObject(c);
                        var asset = d["asset"] == null ? null : ParkStage372Build.ResolveKey((string)d["asset"]);
                        if (d["asset"] != null) { if (asset) { so.FindProperty("m_PlayableAsset").objectReferenceValue = asset; Inc(ok, "PlayableDirector.m_PlayableAsset"); } else { Inc(fail, "PlayableDirector.m_PlayableAsset:unresolved"); failList.Add("asset " + d["asset"]); } }
                        var bl = (List<object>)d["bindings"]; var bp = so.FindProperty("m_SceneBindings");
                        bp.arraySize = bl.Count;
                        for (int i = 0; i < bl.Count; i++)
                        {
                            var b = (Dictionary<string, object>)bl[i];
                            var el = bp.GetArrayElementAtIndex(i);
                            var k = b["track"] == null ? null : ParkStage372Build.ResolveKey((string)b["track"]);
                            var v = SceneObj(b["value"] as Dictionary<string, object>);
                            el.FindPropertyRelative("key").objectReferenceValue = k; el.FindPropertyRelative("value").objectReferenceValue = v;
                            if (b["track"] != null && k == null) { Inc(fail, "PlayableDirector.m_SceneBindings.key:unresolved"); failList.Add("track " + b["track"]); }
                            else if (b["track"] != null) Inc(ok, "PlayableDirector.m_SceneBindings.key");
                            if (b["value"] != null && v == null) Inc(fail, "PlayableDirector.m_SceneBindings.value:unresolved");
                            else if (b["value"] != null) Inc(ok, "PlayableDirector.m_SceneBindings.value");
                        }
                        so.ApplyModifiedPropertiesWithoutUndo();
                        int ex = ((List<object>)d["exposed"]).Count; if (ex > 0) Inc(fail, "PlayableDirector.m_ExposedReferences:notWired(" + ex + ")");
                    }
                    // scene settings
                    var st = (Dictionary<string, object>)plan["settings"];
                    if (st["navMeshData"] is string nk)
                    {
                        var nav = ParkStage372Build.ResolveKey(nk);
                        var nso = new SerializedObject(UnityEditor.AI.NavMeshBuilder.navMeshSettingsObject);
                        var np = nso.FindProperty("m_NavMeshData");
                        if (nav && np != null) { np.objectReferenceValue = nav; nso.ApplyModifiedPropertiesWithoutUndo(); Inc(ok, "NavMeshSettings.m_NavMeshData"); }
                        else Inc(fail, "NavMeshSettings.m_NavMeshData");
                    }
                    var lmr = UnityEngine.Object.FindObjectsByType<Stage371LightmapRestore>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
                    var probes = ((List<object>)plan["reflectionProbes"]).Cast<Dictionary<string, object>>().ToList();
                    bool needRestore = st["lightProbes"] != null || st["generatedSkyboxReflection"] != null || probes.Count > 0;
                    if (needRestore)
                    {
                        if (lmr == null) Inc(fail, "SceneDataRestore:noHost");
                        else
                        {
                            var r = lmr.GetComponent<Stage372SceneDataRestore>() ?? lmr.gameObject.AddComponent<Stage372SceneDataRestore>();
                            if (st["lightProbes"] is string lk) { r.lightProbes = ParkStage372Build.ResolveKey(lk) as LightProbes; Inc(r.lightProbes ? ok : fail, "LightmapSettings.m_LightProbes"); }
                            if (st["generatedSkyboxReflection"] is string sk && Convert.ToInt32(st["reflectionMode"]) == 0) { r.generatedSkyboxReflection = ParkStage372Build.ResolveKey(sk) as Cubemap; Inc(r.generatedSkyboxReflection ? ok : fail, "RenderSettings.m_GeneratedSkyboxReflection"); }
                            r.reflectionProbes = probes.Select(p => Comp(p) as ReflectionProbe).ToArray();
                            r.reflectionProbeTextures = probes.Select(p => ParkStage372Build.ResolveKey((string)p["key"]) as Texture).ToArray();
                            for (int i = 0; i < probes.Count; i++) Inc(r.reflectionProbes[i] && r.reflectionProbeTextures[i] ? ok : fail, "ReflectionProbe.m_BakedTexture");
                            EditorUtility.SetDirty(r);
                        }
                    }
                    foreach (var (rt, amin, amax, apos, size, piv, lpos) in rts)
                    {
                        if (!rt) continue;
                        rt.anchorMin = amin; rt.anchorMax = amax; rt.pivot = piv; rt.sizeDelta = size; rt.anchoredPosition = apos; rt.localPosition = lpos;
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    if (!firstScene) sb.Append(",\n"); firstScene = false;
                    sb.Append($"\"{Path.GetFileName(scenePath)}\":{{\"wired\":{J(ok)},\"notWired\":{J(fail)},\"examples\":[{string.Join(",", failList.Select(x => "\"" + x.Replace("\"", "'") + "\""))}]}}");
                    Debug.Log($"[Stage372Wiring] {scenePath}: ok={ok.Values.Sum()} fail={fail.Values.Sum()}");
                }
            sb.Append("\n}\n");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/Stage372_Wiring.json", sb.ToString());
            AssetDatabase.SaveAssets();
        }
    }
}
