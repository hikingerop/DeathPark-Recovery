// Stage37.1: adds the engine components that the generated scenes were missing (Rigidbody, Camera, AudioListener,
// ParticleSystem(+Renderer), NavMeshObstacle/Agent, Occlusion*, LightProbeGroup, LODGroup, AudioReverbZone,
// ReflectionProbe, Animator, Animation, PlayableDirector, Canvas, CanvasRenderer, and missing Mesh* components),
// with every serialized field copied from the APK (Recovery371/Components/Components_XX.json).
// References are resolved only to objects/assets that exist and are proven to be the same APK object; others stay
// empty and are listed in the report.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371ComponentImport
    {
        const string Dir = "Assets/ParkProject/Recovery371/Components";
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };
        // Components the Stage35.6 importer already creates: only add the ones it could not create, never overwrite.
        static readonly HashSet<string> AlreadyImported = new HashSet<string> { "MeshFilter", "MeshRenderer", "MeshCollider", "SkinnedMeshRenderer" };
        static readonly string[] Order = { "Rigidbody", "ParticleSystem", "ParticleSystemRenderer" };

        static Dictionary<string, string> texturePaths, audioPaths;
        static readonly Dictionary<string, Type> typeCache = new Dictionary<string, Type>();

        public static void RunBatch()
        {
            try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        internal static Type EngineType(string name)
        {
            if (typeCache.TryGetValue(name, out var t)) return t;
            t = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("UnityEngine"))
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
                .FirstOrDefault(x => x.Name == name && typeof(Component).IsAssignableFrom(x) && (x.Namespace ?? "").StartsWith("UnityEngine"));
            return typeCache[name] = t;
        }

        internal static Type ScriptType(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return null;
            if (typeCache.TryGetValue("MB:" + fullName, out var t)) return t;
            t = TypeCache.GetTypesDerivedFrom<MonoBehaviour>().FirstOrDefault(x => x.FullName == fullName);
            return typeCache["MB:" + fullName] = t;
        }

        // Stage37.2 asset index (APK key -> asset path + local file id), produced by the assets stage; only verified files are used.
        static Dictionary<string, (string path, long fileId)> assetIndex;
        static Dictionary<string, (string type, string name)> builtinIndex;
        static readonly Dictionary<string, UnityEngine.Object[]> loadedCache = new Dictionary<string, UnityEngine.Object[]>();
        static UnityEngine.Object FromAssetIndex(string key)
        {
            // Built-in Unity resources referenced by the build (same objects the build copied), e.g. LegacyRuntime.ttf.
            if (builtinIndex != null && builtinIndex.TryGetValue(key.Replace("Resources/", ""), out var bi))
                return bi.type == "Font" ? Resources.GetBuiltinResource<Font>(bi.name) : null;
            if (assetIndex == null || !assetIndex.TryGetValue(key, out var e)) return null;
            if (!loadedCache.TryGetValue(e.path, out var objs)) loadedCache[e.path] = objs = AssetDatabase.LoadAllAssetsAtPath(e.path);
            foreach (var o in objs)
                if (o != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string _, out long local) && local == e.fileId) return o;
            return null;
        }

        internal static void LoadAssetIndex()
        {
            assetIndex = new Dictionary<string, (string, long)>(); builtinIndex = new Dictionary<string, (string, string)>(); loadedCache.Clear();
            const string idx = "Assets/ParkProject/Recovery372/AssetIndex.json";
            if (File.Exists(idx))
                foreach (var kv in (Dictionary<string, object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(idx)))["assets"])
                {
                    var e = (Dictionary<string, object>)kv.Value;
                    if (e.TryGetValue("builtin", out var bn) && bn is string bns) { builtinIndex[kv.Key] = ((string)e["type"], bns); continue; }
                    if (e.TryGetValue("pending", out var pend) && pend is bool pb && pb) continue;
                    if (e.TryGetValue("exists", out var ex) && ex is bool eb && !eb) continue;
                    if (!e.TryGetValue("path", out var path) || path == null || !e.TryGetValue("fileID", out var fid) || fid == null) continue;
                    assetIndex[kv.Key] = ((string)path, Convert.ToInt64(fid));
                }
            texturePaths = new Dictionary<string, string>();
            var tex = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText("Assets/ParkProject/Recovery351/TextureManifest.json"));
            foreach (Dictionary<string, object> r in (List<object>)tex["textures"]) texturePaths[(string)r["key"]] = "Assets/ParkProject/Recovery351/Textures/" + (string)r["file"];
            audioPaths = new Dictionary<string, string>();
            var au = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText("Assets/ParkProject/Recovery360/AudioIntegration.json"));
            foreach (Dictionary<string, object> r in (List<object>)au["clips"]) audioPaths[(string)r["key"]] = (string)r["file"];
        }

        internal static string NormalizeExternal(string p) => p.Contains("unity default resources") ? "Resources/unity default resources" : p.Contains("unity_builtin_extra") ? "Resources/unity_builtin_extra" : Path.GetFileName(p);

        internal static UnityEngine.Object ResolveAsset(string key)
        {
            var mat = ParkStage356SceneImporter.EnsureMaterialForTools(key); if (mat) return mat;
            var mesh = ParkStage356SceneImporter.EnsureMeshForTools(key); if (mesh) return mesh;
            if (texturePaths.TryGetValue(key, out var tp)) { var t = AssetDatabase.LoadAssetAtPath<Texture2D>(tp); if (t) return t; }
            if (audioPaths.TryGetValue(key, out var ap)) { var a = AssetDatabase.LoadAssetAtPath<AudioClip>(ap); if (a) return a; }
            return FromAssetIndex(key);
        }

        static void Run()
        {
            LoadAssetIndex();
            var summary = new StringBuilder("{\n"); bool firstScene = true;
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                {
                    string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    var refs = UnityEngine.Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    if (refs.Length == 0) continue;
                    int index = refs[0].sceneIndex;
                    var gos = refs.GroupBy(r => r.originalGameObjectPathId).ToDictionary(g => g.Key, g => g.First().gameObject);
                    var root = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{Dir}/Components_{index:00}.json"));
                    var externals = ((List<object>)root["externals"]).Select(x => NormalizeExternal((string)x)).ToList();
                    var cindex = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{Dir}/ComponentIndex_{index:00}.json"));
                    var rows = ((List<object>)root["components"]).Cast<Dictionary<string, object>>()
                        .OrderBy(r => { int i = Array.IndexOf(Order, (string)r["type"]); return i < 0 ? 99 : i; }).ToList();

                    // Resolver for references inside this scene file and to shared assets.
                    UnityEngine.Object Resolve(long fileId, long pathId)
                    {
                        if (fileId == 0)
                        {
                            string pid = pathId.ToString();
                            if (gos.TryGetValue(pid, out var g)) return g;
                            if (cindex.TryGetValue(pid, out var ci))
                            {
                                var c = (List<object>)ci; var go = gos.TryGetValue((string)c[0], out var gg) ? gg : null; if (go == null) return null;
                                string type = (string)c[1]; int ord = Convert.ToInt32(c[2]);
                                if (type == "Transform" || type == "RectTransform") return go.transform;
                                Type ty = type == "MonoBehaviour" ? ScriptType(c[3] as string) : EngineType(type);
                                if (ty == null) return null;
                                var all = go.GetComponents(ty); return ord < all.Length ? all[ord] : null;
                            }
                            return ResolveAsset($"level{index}:{pid}");
                        }
                        if (fileId < 1 || fileId > externals.Count) return null;
                        return ResolveAsset($"{externals[(int)fileId - 1]}:{pathId}");
                    }

                    var created = new Dictionary<string, int>(); var skippedExisting = new Dictionary<string, int>(); var noType = new Dictionary<string, int>();
                    var unmatched = new Dictionary<string, int>(); var unresolved = new Dictionary<string, int>(); int applied = 0, noObject = 0;
                    var work = new List<(Component comp, Dictionary<string, object> data, string type)>();
                    foreach (var r in rows)
                    {
                        string type = (string)r["type"], pid = (string)r["pathId"];
                        if (!gos.TryGetValue((string)r["gameObject"], out var go)) { noObject++; continue; }
                        var ty = EngineType(type); if (ty == null) { Inc(noType, type); continue; }
                        int ord = cindex.TryGetValue(pid, out var ci) ? Convert.ToInt32(((List<object>)ci)[2]) : 0;
                        var existing = go.GetComponents(ty);
                        if (AlreadyImported.Contains(type) && existing.Length > ord) { Inc(skippedExisting, type); continue; }
                        Component comp = existing.Length > ord ? existing[ord] : null;
                        while (comp == null)
                        {
                            var added = go.AddComponent(ty);
                            if (added == null) break;
                            existing = go.GetComponents(ty); comp = existing.Length > ord ? existing[ord] : null;
                        }
                        if (comp == null) { Inc(noType, type + "(AddComponent failed)"); continue; }
                        Inc(created, type); work.Add((comp, (Dictionary<string, object>)r["data"], type));
                    }
                    foreach (var (comp, data, type) in work)
                    {
                        var so = new SerializedObject(comp);
                        var ap = new Stage371SerializedApply { ResolvePPtr = Resolve };
                        ap.Apply(so, data);
                        so.ApplyModifiedPropertiesWithoutUndo();
                        applied += ap.Applied;
                        foreach (var u in ap.Unmatched) Inc(unmatched, type + "." + System.Text.RegularExpressions.Regex.Replace(u, @"\[\d+\]", "[]"));
                        foreach (var u in ap.UnresolvedRefs) Inc(unresolved, type + "." + System.Text.RegularExpressions.Regex.Replace(u.Split(new[] { " -> " }, StringSplitOptions.None)[0], @"\[\d+\]", "[]"));
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    string J(Dictionary<string, int> d) => "{" + string.Join(",", d.OrderByDescending(kv => kv.Value).Select(kv => $"\"{kv.Key.Replace("\"", "'")}\":{kv.Value}")) + "}";
                    string row = $"\"{Path.GetFileName(scenePath)}\": {{\"created\":{J(created)},\"keptExisting\":{J(skippedExisting)},\"noType\":{J(noType)},\"noObject\":{noObject},\"fieldsApplied\":{applied},\"unmatchedFields\":{J(unmatched)},\"unresolvedRefs\":{J(unresolved)}}}";
                    if (!firstScene) summary.Append(",\n"); firstScene = false; summary.Append(row);
                    Debug.Log("[Stage371Comp] " + row);
                }
            summary.Append("\n}\n");
            Directory.CreateDirectory("Assets/ParkProject/Stage371_Generated/Reports");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/ComponentImport.json", summary.ToString());
            AssetDatabase.SaveAssets();
        }

        static void Inc(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int v); d[k] = v + 1; }
    }
}
