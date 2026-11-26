// Stage37.2 builder for the MonoBehaviour-based assets and editor-side fixes:
//  - PostProcessing profile "Camera Profile" and its effect settings (exact IL2CPP type-tree data from the APK, applied field by
//    field with Stage371SerializedApply), com.unity.postprocessing 3.5.4 (EXACT per library report).
//  - 32 TimelineAssets with all tracks and playable assets as sub-assets (com.unity.timeline 1.8.12, EXACT).
//  - AudioMixer: AssetRipper names the parameters of built-in effects "Param_N"; they are renamed to the editor's own
//    parameter definitions of that effect, in DSP index order (the order the runtime mixer constant stores them).
//  - Materials referenced only by animation PPtr curves are created with the Stage35.6 material importer.
// Writes Recovery372/Timeline/TimelineObjects.json (APK key -> sub-asset) and Logs/Stage372_Build_Unity.json.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage372Build
    {
        const string Root = "Assets/ParkProject/Recovery372";
        static Dictionary<string, object> index;
        static readonly StringBuilder log = new StringBuilder();

        public static void RunBatch()
        {
            try { Run(); ParkStage372Dump.Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // Full Stage37.2 pass: build MonoBehaviour assets and fixes, wire the scenes, dump for verification.
        public static void RunAllBatch()
        {
            try { Run(); ParkStage372Wiring.Run(); ParkStage372Dump.Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static string Norm(string p) => p.Contains("unity default resources") ? "unity default resources" : p.Contains("unity_builtin_extra") ? "unity_builtin_extra" : Path.GetFileName(p);

        // APK key -> project object, through AssetIndex.json
        public static UnityEngine.Object ResolveKey(string key, Type want = null)
        {
            if (index == null)
            {
                index = (Dictionary<string, object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(Root + "/AssetIndex.json")))["assets"];
                // sub-assets created by this builder: current path/fileID from the object maps it writes
                foreach (var mapPath in new[] { Root + "/Timeline/TimelineObjects.json", Root + "/PostProcessing/PostProcessObjects.json" })
                    if (File.Exists(mapPath))
                        foreach (var kv in (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(mapPath)))
                        {
                            var m = (Dictionary<string, object>)kv.Value;
                            if (index.TryGetValue(kv.Key, out var eo2)) { var e2 = (Dictionary<string, object>)eo2; e2["path"] = m["path"]; e2["fileID"] = m["fileID"]; }
                        }
            }
            if (!index.TryGetValue(key, out var eo)) return null;
            var e = (Dictionary<string, object>)eo;
            if (e.TryGetValue("type", out var t) && (string)t == "Material" && e.TryGetValue("path", out var mp) && !File.Exists((string)mp))
                ParkStage356SceneImporter.EnsureMaterialForTools(key);
            if (e.TryGetValue("builtin", out var bi)) return Resources.GetBuiltinResource<Font>((string)bi);
            if (e.TryGetValue("builtinFileID", out var bf)) return AssetDatabase.LoadAllAssetsAtPath("Resources/unity_builtin_extra").FirstOrDefault(o => { AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out _, out long id); return id == Convert.ToInt64(bf); });
            if (!e.TryGetValue("path", out var po)) return null;
            string path = (string)po;
            long fid = e.TryGetValue("fileID", out var fo) ? Convert.ToInt64(fo) : 0;
            var all = AssetDatabase.LoadAllAssetsAtPath(path);
            if (fid != 0)
                foreach (var o in all) { if (o && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out _, out long id) && id == fid) return o; }
            var main = AssetDatabase.LoadMainAssetAtPath(path);
            if (want != null && main && !want.IsInstanceOfType(main)) return all.FirstOrDefault(o => o && want.IsInstanceOfType(o));
            return main;
        }

        static Type FindType(string fullName) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName)).FirstOrDefault(t => t != null);

        static void Run()
        {
            AssetDatabase.Refresh();
            EnsureMaterials();
            BuildPostProcessing();
            BuildTimelines();
            BuildGameData();
            FixMixer();
            AssetDatabase.SaveAssets();
            index = null;   // reload with the new sub-asset identities
            File.WriteAllText("Logs/Stage372_Build_Unity.json", "{\n" + log.ToString().TrimEnd(',', '\n') + "\n}\n");
            Debug.Log("[Stage372Build] done");
        }

        // ---------------- generic: create ScriptableObjects from APK MonoBehaviour JSON and apply their fields
        static (int applied, List<string> unmatched, List<string> unresolved) ApplyAll(List<(ScriptableObject so, Dictionary<string, object> data)> work, Func<long, long, UnityEngine.Object> resolve)
        {
            int applied = 0; var um = new List<string>(); var ur = new List<string>();
            foreach (var (so, data) in work)
            {
                var ser = new SerializedObject(so);
                var ap = new Stage371SerializedApply { ResolvePPtr = resolve };
                ap.Apply(ser, data);
                ser.ApplyModifiedPropertiesWithoutUndo();
                applied += ap.Applied; um.AddRange(ap.Unmatched.Select(x => so.GetType().Name + "." + x)); ur.AddRange(ap.UnresolvedRefs.Select(x => so.GetType().Name + "." + x));
                EditorUtility.SetDirty(so);
            }
            return (applied, um, ur);
        }

        static string J(IEnumerable<string> xs) => "[" + string.Join(",", xs.Select(x => "\"" + x.Replace("\\", "\\\\").Replace("\"", "'") + "\"")) + "]";

        // Re-runs keep the asset (and its GUID): sub-assets are removed and recreated, the main object is re-applied.
        static ScriptableObject GetOrCreateMain(string path, Type type, string name)
        {
            var existing = AssetDatabase.LoadMainAssetAtPath(path) as ScriptableObject;
            if (existing != null && existing.GetType() == type)
            {
                foreach (var sub in AssetDatabase.LoadAllAssetsAtPath(path))
                    if (sub != null && sub != existing) { AssetDatabase.RemoveObjectFromAsset(sub); UnityEngine.Object.DestroyImmediate(sub, true); }
                existing.name = name; return existing;
            }
            if (existing != null) AssetDatabase.DeleteAsset(path);
            var so = ScriptableObject.CreateInstance(type); so.name = name;
            AssetDatabase.CreateAsset(so, path); return so;
        }

        // ---------------- PostProcessing
        static void BuildPostProcessing()
        {
            var root = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(Root + "/PostProcessing/PostProcessData.json"));
            var objs = ((List<object>)root["objects"]).Cast<Dictionary<string, object>>().ToList();
            foreach (var prof in objs.Where(o => ((string)o["class"]).EndsWith(".PostProcessProfile")))
            {
                string file = ((string)prof["key"]).Split(':')[0];
                var exts = ((List<object>)prof["externals"]).Select(x => Norm((string)x)).ToList();
                string path = Root + "/PostProcessing/" + System.Text.RegularExpressions.Regex.Replace((string)prof["name"], @"[^A-Za-z0-9_\-]", "_") + ".asset";
                var created = new Dictionary<string, ScriptableObject>();
                var p = GetOrCreateMain(path, FindType((string)prof["class"]), (string)prof["name"]); created[(string)prof["key"]] = p;
                var work = new List<(ScriptableObject, Dictionary<string, object>)> { (p, (Dictionary<string, object>)prof["data"]) };
                foreach (var s in (List<object>)((Dictionary<string, object>)prof["data"])["settings"])
                {
                    var sd = (Dictionary<string, object>)s; string k = file + ":" + sd["m_PathID"];
                    var o = objs.FirstOrDefault(x => (string)x["key"] == k); if (o == null) continue;
                    var so = ScriptableObject.CreateInstance(FindType((string)o["class"])); so.name = (string)o["name"]; so.hideFlags = (HideFlags)Convert.ToInt32(o["hideFlags"]);
                    AssetDatabase.AddObjectToAsset(so, p); created[k] = so; work.Add((so, (Dictionary<string, object>)o["data"]));
                }
                UnityEngine.Object Resolve(long f, long id)
                {
                    string key = (f == 0 ? file : (f >= 1 && f <= exts.Count ? exts[(int)f - 1] : "?")) + ":" + id;
                    return created.TryGetValue(key, out var c) ? c : ResolveKey(key);
                }
                var (applied, um, ur) = ApplyAll(work, Resolve);
                AssetDatabase.SaveAssets();
                var ppmap = new StringBuilder("{\n"); bool f1 = true;
                foreach (var kv in created)
                {
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(kv.Value, out string g, out long lid);
                    if (!f1) ppmap.Append(",\n"); f1 = false;
                    ppmap.Append($"\"{kv.Key}\":{{\"path\":\"{path}\",\"guid\":\"{g}\",\"fileID\":{lid},\"type\":\"{kv.Value.GetType().Name}\"}}");
                }
                File.WriteAllText(Root + "/PostProcessing/PostProcessObjects.json", ppmap.Append("\n}\n").ToString());
                log.Append($"\"pp:{prof["key"]}\":{{\"path\":\"{path}\",\"objects\":{created.Count},\"applied\":{applied},\"unmatched\":{J(um)},\"unresolved\":{J(ur)}}},\n");
            }
            // PostProcessResources: the APK object is the build copy of the package asset; dump the package asset for comparison
            var res = AssetDatabase.LoadMainAssetAtPath("Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset");
            if (res)
            {
                var sb = new StringBuilder(); var it = new SerializedObject(res).GetIterator(); bool enter = true;
                while (it.Next(enter)) { enter = true; if (it.propertyType == SerializedPropertyType.ObjectReference && it.name != "m_Script") sb.Append(it.propertyPath + "=" + (it.objectReferenceValue ? it.objectReferenceValue.name : "null") + ";"); }
                File.WriteAllText("Logs/Stage372_PostProcessResources_Package.txt", sb.ToString());
            }
        }

        // ---------------- Timeline
        static void BuildTimelines()
        {
            var root = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(Root + "/Timeline/TimelineData.json"));
            var map = new StringBuilder("{\n"); bool firstMap = true;
            int total = 0, applied = 0; var um = new List<string>(); var ur = new List<string>();
            foreach (Dictionary<string, object> tl in (List<object>)root["timelines"])
            {
                string file = (string)tl["file"], path = (string)tl["path"];
                var exts = ((List<object>)tl["externals"]).Select(x => Norm((string)x)).ToList();
                var objects = ((List<object>)tl["objects"]).Cast<Dictionary<string, object>>().ToList();
                var created = new Dictionary<string, ScriptableObject>();
                var work = new List<(ScriptableObject, Dictionary<string, object>)>();
                ScriptableObject main = null;
                foreach (var o in objects)
                {
                    var t = FindType((string)o["class"]);
                    if (t == null) { um.Add("type " + o["class"]); continue; }
                    ScriptableObject so;
                    if (main == null) { so = main = GetOrCreateMain(path, t, (string)o["name"]); }
                    else { so = ScriptableObject.CreateInstance(t); so.name = (string)o["name"]; so.hideFlags = (HideFlags)Convert.ToInt32(o["hideFlags"]); AssetDatabase.AddObjectToAsset(so, main); }
                    created[file + ":" + o["pathId"]] = so; work.Add((so, (Dictionary<string, object>)o["data"]));
                }
                UnityEngine.Object Resolve(long f, long id)
                {
                    string key = (f == 0 ? file : (f >= 1 && f <= exts.Count ? exts[(int)f - 1] : "?")) + ":" + id;
                    return created.TryGetValue(key, out var c) ? c : ResolveKey(key);
                }
                var r = ApplyAll(work, Resolve); applied += r.applied; um.AddRange(r.unmatched); ur.AddRange(r.unresolved); total += created.Count;
                EditorUtility.SetDirty(main);
                AssetDatabase.SaveAssets();
                foreach (var kv in created)
                {
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(kv.Value, out string g, out long lid);
                    if (!firstMap) map.Append(",\n"); firstMap = false;
                    map.Append($"\"{kv.Key}\":{{\"path\":\"{path}\",\"guid\":\"{g}\",\"fileID\":{lid},\"type\":\"{kv.Value.GetType().Name}\"}}");
                }
            }
            map.Append("\n}\n");
            File.WriteAllText(Root + "/Timeline/TimelineObjects.json", map.ToString());
            log.Append($"\"timeline\":{{\"objects\":{total},\"applied\":{applied},\"unmatched\":{J(um.Distinct())},\"unmatchedCount\":{um.Count},\"unresolved\":{J(ur.Take(200))},\"unresolvedCount\":{ur.Count}}},\n");
        }

        // ---------------- game ScriptableObject assets (ItemData, HintInfo, Sound, ...) for classes present in the project
        static void BuildGameData()
        {
            string jp = Root + "/GameData/GameData.json"; if (!File.Exists(jp)) return;
            var objs = ((List<object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(jp)))["objects"]).Cast<Dictionary<string, object>>().ToList();
            var types = TypeCache.GetTypesDerivedFrom<ScriptableObject>().Where(t => t.Assembly.GetName().Name == "Assembly-CSharp").GroupBy(t => t.FullName).ToDictionary(g => g.Key, g => g.First());
            int made = 0, applied = 0; var missingTypes = new Dictionary<string, int>(); var um = new List<string>(); var ur = new List<string>();
            var work = new List<(ScriptableObject, Dictionary<string, object>, string, List<string>)>();
            foreach (var o in objs)
            {
                if (!types.TryGetValue((string)o["class"], out var t)) { missingTypes.TryGetValue((string)o["class"], out int n); missingTypes[(string)o["class"]] = n + 1; continue; }
                string path = (string)o["path"]; Directory.CreateDirectory(Path.GetDirectoryName(path));
                var so = GetOrCreateMain(path, t, (string)o["name"]); so.hideFlags = (HideFlags)Convert.ToInt32(o["hideFlags"]);
                work.Add((so, (Dictionary<string, object>)o["data"], ((string)o["key"]).Split(':')[0], ((List<object>)o["externals"]).Select(x => Norm((string)x)).ToList()));
                made++;
            }
            AssetDatabase.SaveAssets(); index = null;   // created assets must be resolvable among themselves
            foreach (var (so, data, file, exts) in work)
            {
                var ser = new SerializedObject(so);
                var ap = new Stage371SerializedApply { ResolvePPtr = (f, id) => ResolveKey((f == 0 ? file : (f >= 1 && f <= exts.Count ? exts[(int)f - 1] : "?")) + ":" + id) };
                ap.Apply(ser, data); ser.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(so);
                applied += ap.Applied; um.AddRange(ap.Unmatched.Select(x => so.GetType().Name + "." + x)); ur.AddRange(ap.UnresolvedRefs.Select(x => so.GetType().Name + "." + x));
            }
            AssetDatabase.SaveAssets();
            log.Append($"\"gameData\":{{\"created\":{made},\"applied\":{applied},\"classesNotInProject\":{{{string.Join(",", missingTypes.Select(kv => $"\"{kv.Key}\":{kv.Value}"))}}},\"unmatched\":{J(um.Distinct())},\"unresolved\":{J(ur.Take(100))},\"unresolvedCount\":{ur.Count}}},\n");
        }

        // ---------------- AudioMixer: built-in effect parameter names
        static void FixMixer()
        {
            string path = AssetDatabase.FindAssets("t:AudioMixer", new[] { Root + "/Audio" }).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault();
            if (path == null) return;
            var defsType = Type.GetType("UnityEditor.Audio.MixerEffectDefinitions, UnityEditor");
            var getParams = defsType?.GetMethod("GetEffectParameters", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            int renamed = 0; var report = new List<string>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (o == null || o.GetType().Name != "AudioMixerEffectController") continue;
                var so = new SerializedObject(o);
                string effect = so.FindProperty("m_EffectName").stringValue;
                var ps = so.FindProperty("m_Parameters");
                if (ps.arraySize == 0) continue;
                var defs = (Array)getParams?.Invoke(null, new object[] { effect });
                var names = defs?.Cast<object>().Select(d => (string)d.GetType().GetField("name").GetValue(d)).ToList() ?? new List<string>();
                report.Add(effect + ": editor parameters [" + string.Join(", ", names) + "], exported " + ps.arraySize);
                if (names.Count != ps.arraySize) continue;
                for (int i = 0; i < ps.arraySize; i++)
                {
                    var n = ps.GetArrayElementAtIndex(i).FindPropertyRelative("m_ParameterName");
                    if (n.stringValue == "Param_" + i) { n.stringValue = names[i]; renamed++; }
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.SaveAssets();
            log.Append($"\"mixer\":{{\"renamedParameters\":{renamed},\"effects\":{J(report)}}},\n");
        }

        // ---------------- materials referenced by animation PPtr curves that no scene renderer created yet
        static void EnsureMaterials()
        {
            var notes = (Dictionary<string, object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText("Reports/Stage372_Build.json")))["notes"];
            var made = new List<string>();
            if (notes.TryGetValue("unresolvedReferences", out var lo))
                foreach (Dictionary<string, object> n in (List<object>)lo)
                    if (n.TryGetValue("apkKey", out var k) && k is string key && ParkStage356SceneImporter.EnsureMaterialForTools(key)) made.Add(key);
            AssetDatabase.SaveAssets();
            log.Append($"\"materialsEnsured\":{J(made.Distinct())},\n");
        }
    }
}
