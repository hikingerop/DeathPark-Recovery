// Stage37.1: puts script components (MonoBehaviours) onto scene objects with the exact serialized data from the APK
// (Recovery371/Scripts/MonoBehaviours_XX.json). Only classes whose source is approved in
// Tools/Stage371/ApprovedScriptSources.json (proven to match the APK exactly) are imported.
// After applying, every component is compared with the APK field by field; differences are reported.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371ScriptImport
    {
        const string ScriptsDir = "Assets/ParkProject/Recovery371/Scripts";
        const string CompDir = "Assets/ParkProject/Recovery371/Components";
        const string Approval = "Tools/Stage371/ApprovedScriptSources.json";
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };

        sealed class Rule { public string assembly, ns, cls; }

        public static void RunBatch() { try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }

        static List<Rule> LoadRules()
        {
            var root = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(Approval));
            return ((List<object>)root["approved"]).Cast<Dictionary<string, object>>().Select(d => new Rule
            {
                assembly = d.TryGetValue("assembly", out var a) ? a as string : null,
                ns = d.TryGetValue("namespace", out var n) ? n as string : null,
                cls = d.TryGetValue("class", out var c) ? c as string : null,
            }).ToList();
        }

        static bool Approved(List<Rule> rules, string asm, string ns, string cls) =>
            rules.Any(r => (r.assembly == null || r.assembly == asm) && (r.ns == null || r.ns == ns) && (r.cls == null || r.cls == cls));

        static Component[] OfExactType(GameObject go, Type t) => go.GetComponents<Component>().Where(c => c != null && c.GetType() == t).ToArray();

        static void Inc(Dictionary<string, int> d, string k, int by = 1) { d.TryGetValue(k, out int v); d[k] = v + by; }

        static void Run()
        {
            var rules = LoadRules();
            ParkStage371ComponentImport.LoadAssetIndex();
            var report = new StringBuilder("{\n"); bool firstScene = true;
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                {
                    string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    var refs = UnityEngine.Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    if (refs.Length == 0) continue;
                    int index = refs[0].sceneIndex;
                    var gos = refs.GroupBy(r => r.originalGameObjectPathId).ToDictionary(g => g.Key, g => g.First().gameObject);
                    var mbRoot = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{ScriptsDir}/MonoBehaviours_{index:00}.json"));
                    var rows = ((List<object>)mbRoot["monoBehaviours"]).Cast<Dictionary<string, object>>().ToList();
                    var compRoot = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{CompDir}/Components_{index:00}.json"));
                    var externals = ((List<object>)compRoot["externals"]).Select(x => ParkStage371ComponentImport.NormalizeExternal((string)x)).ToList();
                    var cindex = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{CompDir}/ComponentIndex_{index:00}.json"));

                    UnityEngine.Object Resolve(long fileId, long pathId)
                    {
                        if (fileId == 0)
                        {
                            string pid = pathId.ToString();
                            if (gos.TryGetValue(pid, out var g)) return g;
                            if (cindex.TryGetValue(pid, out var ci))
                            {
                                var c = (List<object>)ci; if (!gos.TryGetValue((string)c[0], out var go)) return null;
                                string type = (string)c[1]; int ord = Convert.ToInt32(c[2]);
                                if (type == "Transform" || type == "RectTransform") return go.transform;
                                if (type == "MonoBehaviour")
                                {
                                    var st = ParkStage371ComponentImport.ScriptType(c[3] as string); if (st == null) return null;
                                    var all = OfExactType(go, st); return ord < all.Length ? all[ord] : null;
                                }
                                var et = ParkStage371ComponentImport.EngineType(type); if (et == null) return null;
                                var eall = go.GetComponents(et); return ord < eall.Length ? eall[ord] : null;
                            }
                            return ParkStage371ComponentImport.ResolveAsset($"level{index}:{pid}");
                        }
                        if (fileId < 1 || fileId > externals.Count) return null;
                        return ParkStage371ComponentImport.ResolveAsset($"{externals[(int)fileId - 1]}:{pathId}");
                    }

                    var created = new Dictionary<string, int>(); var notApproved = new Dictionary<string, int>(); var noType = new Dictionary<string, int>();
                    var unmatched = new Dictionary<string, int>(); var unresolved = new Dictionary<string, int>(); var diffs = new Dictionary<string, int>();
                    var diffSamples = new List<string>(); var autoAdded = new Dictionary<string, int>();
                    var work = new List<(Component comp, Dictionary<string, object> row, string cls)>();
                    // UI graphics first: effect components (UIEffect) look up their Graphic when added.
                    rows = rows.OrderBy(r => (r["assembly"] as string) == "UnityEngine.UI" ? 0 : 1).ToList();
                    foreach (var r in rows)
                    {
                        string asm = r["assembly"] as string, ns = r["namespace"] as string, cls = r["class"] as string;
                        string full = string.IsNullOrEmpty(ns) ? cls : ns + "." + cls;
                        if (!Approved(rules, asm, ns, cls)) { Inc(notApproved, asm + "/" + (string.IsNullOrEmpty(ns) ? "-" : ns)); continue; }
                        var t = ParkStage371ComponentImport.ScriptType(full);
                        if (t == null) { Inc(noType, full); continue; }
                        if (!gos.TryGetValue((string)r["gameObject"], out var go)) { Inc(noType, full + " (no object)"); continue; }
                        int ord = cindex.TryGetValue((string)r["pathId"], out var ci) ? Convert.ToInt32(((List<object>)ci)[2]) : 0;
                        var existing = OfExactType(go, t);
                        while (existing.Length <= ord)
                        {
                            var before = go.GetComponents<Component>().Select(c => c.GetType()).ToList();
                            if (go.AddComponent(t) == null) break;
                            var after = go.GetComponents<Component>().Select(c => c.GetType()).ToList();
                            foreach (var extra in after.Except(before).Where(x => x != t)) Inc(autoAdded, extra.Name);
                            existing = OfExactType(go, t);
                        }
                        if (existing.Length <= ord) { Inc(noType, full + " (AddComponent failed)"); continue; }
                        Inc(created, full); work.Add((existing[ord], r, full));
                    }
                    foreach (var (comp, row, cls) in work)
                    {
                        if (comp is Behaviour b && row.TryGetValue("enabled", out var en)) b.enabled = (bool)en;
                        var data = (Dictionary<string, object>)row["data"];
                        var so = new SerializedObject(comp);
                        var ap = new Stage371SerializedApply { ResolvePPtr = Resolve };
                        ap.Apply(so, data);
                        so.ApplyModifiedPropertiesWithoutUndo();
                        so.Update();
                        foreach (var u in ap.Unmatched) Inc(unmatched, cls + "." + Regex.Replace(u, @"\[\d+\]", "[]"));
                        foreach (var u in ap.UnresolvedRefs) Inc(unresolved, cls + "." + Regex.Replace(u.Split(new[] { " -> " }, StringSplitOptions.None)[0], @"\[\d+\]", "[]"));
                    }
                    // Compare only after everything is applied, so changes one component makes to another are caught.
                    foreach (var (comp, row, cls) in work)
                    {
                        var so2 = new SerializedObject(comp);
                        var data2 = (Dictionary<string, object>)row["data"];
                        var dl = new List<string>();
                        foreach (var kv in data2) Stage371SerializedApply.Diff(so2.FindProperty(kv.Key), kv.Value, kv.Key, dl, Resolve);
                        var real = dl.Where(x => !x.Contains(", Unity null")).ToList();
                        if (real.Count > 0) { Inc(diffs, cls, real.Count); if (diffSamples.Count < 20) diffSamples.Add(cls + ": " + real[0]); }
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    string J(Dictionary<string, int> d) => "{" + string.Join(",", d.OrderByDescending(kv => kv.Value).Select(kv => $"\"{kv.Key.Replace("\"", "'")}\":{kv.Value}")) + "}";
                    string Q(IEnumerable<string> xs) => "[" + string.Join(",", xs.Select(x => "\"" + x.Replace("\\", "/").Replace("\"", "'") + "\"")) + "]";
                    string line = $"\"{Path.GetFileName(scenePath)}\": {{\"created\":{J(created)},\"autoAdded\":{J(autoAdded)},\"notApproved\":{J(notApproved)},\"noType\":{J(noType)},\"unmatchedFields\":{J(unmatched)},\"unresolvedRefs\":{J(unresolved)},\"valueDiffsAfterApply\":{J(diffs)},\"diffSamples\":{Q(diffSamples)}}}";
                    if (!firstScene) report.Append(",\n"); firstScene = false; report.Append(line);
                    Debug.Log($"[Stage371Scripts] {Path.GetFileName(scenePath)}: created {created.Values.Sum()}, notApproved {notApproved.Values.Sum()}, noType {noType.Values.Sum()}, diffs {diffs.Values.Sum()}, unresolved {unresolved.Values.Sum()}, autoAdded {J(autoAdded)}");
                }
            report.Append("\n}\n");
            Directory.CreateDirectory("Assets/ParkProject/Stage371_Generated/Reports");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/ScriptImport.json", report.ToString());
        }
    }
}
