// Stage37.1: per-scene RenderSettings compared field by field with the APK (Recovery371/RenderSettings), then set
// from the APK. Differences found before applying are written to Stage371_Generated/Reports/RenderSettings.json.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371RenderSettings
    {
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };

        public static void RunBatch() { try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }

        static UnityEngine.Object GetRenderSettingsObject() =>
            (UnityEngine.Object)typeof(RenderSettings).GetMethod("GetRenderSettings", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).Invoke(null, null);

        static void Diff(SerializedProperty p, object v, string path, List<string> diffs)
        {
            if (p == null) { diffs.Add(path + ": missing in Unity"); return; }
            if (v is Dictionary<string, object> d)
            {
                if (d.Count == 2 && d.ContainsKey("m_FileID") && d.ContainsKey("m_PathID"))
                {
                    bool apkNull = Convert.ToInt64(d["m_PathID"]) == 0, unityNull = p.objectReferenceValue == null;
                    if (apkNull != unityNull) diffs.Add($"{path}: APK {(apkNull ? "null" : d["m_FileID"] + ":" + d["m_PathID"])}, Unity {(unityNull ? "null" : p.objectReferenceValue.name)}");
                    return;
                }
                foreach (var kv in d) Diff(p.FindPropertyRelative(kv.Key), kv.Value, path + "." + kv.Key, diffs);
                return;
            }
            if (v is List<object> l)
            {
                if (!p.isArray) { diffs.Add(path + ": not an array in Unity"); return; }
                if (p.arraySize != l.Count) { diffs.Add($"{path}: size APK {l.Count}, Unity {p.arraySize}"); return; }
                for (int i = 0; i < l.Count; i++) Diff(p.GetArrayElementAtIndex(i), l[i], path + "[" + i + "]", diffs);
                return;
            }
            double a, b;
            switch (p.propertyType)
            {
                case SerializedPropertyType.Boolean: a = v is bool bb ? (bb ? 1 : 0) : Convert.ToDouble(v); b = p.boolValue ? 1 : 0; break;
                case SerializedPropertyType.Float: a = Convert.ToDouble(v, CultureInfo.InvariantCulture); b = p.doubleValue; break;
                case SerializedPropertyType.Integer: case SerializedPropertyType.Enum: a = v is bool bi ? (bi ? 1 : 0) : Convert.ToDouble(v); b = p.propertyType == SerializedPropertyType.Enum ? p.intValue : p.longValue; break;
                default: return;
            }
            if (Math.Abs(a - b) > 1e-4 * Math.Max(1, Math.Abs(a))) diffs.Add($"{path}: APK {a.ToString(CultureInfo.InvariantCulture)}, Unity {b.ToString(CultureInfo.InvariantCulture)}");
        }

        static void Run()
        {
            var report = new StringBuilder("{\n"); bool first = true;
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                {
                    string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    var refs = UnityEngine.Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    if (refs.Length == 0) continue;
                    int index = refs[0].sceneIndex;
                    var gos = refs.GroupBy(r => r.originalGameObjectPathId).ToDictionary(g => g.Key, g => g.First().gameObject);
                    var root = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"Assets/ParkProject/Recovery371/RenderSettings/RenderSettings_{index:00}.json"));
                    var data = (Dictionary<string, object>)root["renderSettings"];
                    var externals = ((List<object>)root["externals"]).Select(x => Path.GetFileName((string)x)).ToList();
                    var cindex = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"Assets/ParkProject/Recovery371/Components/ComponentIndex_{index:00}.json"));
                    UnityEngine.Object Resolve(long f, long id)
                    {
                        if (f == 0)
                        {
                            if (cindex.TryGetValue(id.ToString(), out var ci))
                            {
                                var c = (List<object>)ci; if (!gos.TryGetValue((string)c[0], out var go)) return null;
                                if ((string)c[1] == "Light") { var ls = go.GetComponents<Light>(); int o = Convert.ToInt32(c[2]); return o < ls.Length ? ls[o] : null; }
                            }
                            return null;
                        }
                        if (f < 1 || f > externals.Count) return null;
                        return ParkStage356SceneImporter.EnsureMaterialForTools($"{externals[(int)f - 1]}:{id}");
                    }
                    var rs = GetRenderSettingsObject();
                    var so = new SerializedObject(rs);
                    var before = new List<string>();
                    foreach (var kv in data) Diff(so.FindProperty(kv.Key), kv.Value, kv.Key, before);
                    var ap = new Stage371SerializedApply { ResolvePPtr = Resolve };
                    ap.Apply(so, data);
                    so.ApplyModifiedPropertiesWithoutUndo();
                    so.Update();
                    var after = new List<string>();
                    foreach (var kv in data) Diff(so.FindProperty(kv.Key), kv.Value, kv.Key, after);
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    string Q(IEnumerable<string> xs) => "[" + string.Join(",", xs.Select(x => "\"" + x.Replace("\"", "'") + "\"")) + "]";
                    string row = $"\"{Path.GetFileName(scenePath)}\": {{\"diffsBefore\":{Q(before)},\"diffsAfter\":{Q(after)},\"unmatched\":{Q(ap.Unmatched)},\"unresolved\":{Q(ap.UnresolvedRefs)}}}";
                    if (!first) report.Append(",\n"); first = false; report.Append(row);
                    Debug.Log($"[Stage371RS] {Path.GetFileName(scenePath)}: before {before.Count} diffs [{string.Join("; ", before.Take(8))}] | after {after.Count} [{string.Join("; ", after.Take(6))}] | unresolved {ap.UnresolvedRefs.Count} [{string.Join("; ", ap.UnresolvedRefs)}]");
                }
            report.Append("\n}\n");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/RenderSettings.json", report.ToString());
        }
    }
}
