// Stage37.1: per-object values the Stage35.6 importer did not carry over, set from APK ground truth
// (Reports/Stage371_GroundTruth/GroundTruth_XX.json): GameObject tag, MeshRenderer cast/receive shadows.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace ParkProject.EditorTools
{
    public static class ParkStage371SceneFixes
    {
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };

        public static void RunBatch()
        {
            try { Run(); } catch (System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void Run()
        {
            var known = new HashSet<string>(UnityEditorInternal.InternalEditorUtility.tags);
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    var refs = Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    if (refs.Length == 0) continue;
                    int index = refs[0].sceneIndex;
                    var gt = (Dictionary<string, object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"Reports/Stage371_GroundTruth/GroundTruth_{index:00}.json")))["gameObjects"];
                    int tags = 0, cast = 0, recv = 0, unknownTag = 0, nulled = 0;
                    foreach (var r in refs)
                    {
                        if (!gt.TryGetValue(r.originalGameObjectPathId, out var o)) continue;
                        var g = (Dictionary<string, object>)o;
                        string tag = (string)g["tag"];
                        if (!known.Contains(tag)) unknownTag++;
                        else if (r.gameObject.tag != tag) { r.gameObject.tag = tag; tags++; }
                        if (g.TryGetValue("mr", out var mro) && r.TryGetComponent<MeshRenderer>(out var mr))
                        {
                            var m = (Dictionary<string, object>)mro;
                            var cm = (ShadowCastingMode)System.Convert.ToInt32(m["castShadows"]);
                            bool rs = System.Convert.ToInt64(m["receiveShadows"]) != 0;
                            if (mr.shadowCastingMode != cm) { mr.shadowCastingMode = cm; cast++; }
                            if (mr.receiveShadows != rs) { mr.receiveShadows = rs; recv++; }
                            // Slots that are empty in the APK must stay empty (Stage35.6 put an "UNRESOLVED" placeholder there).
                            if (m.TryGetValue("materialRefs", out var refsObj))
                            {
                                var apkRefs = (List<object>)refsObj; var mats = mr.sharedMaterials; bool changed = false;
                                for (int s = 0; s < mats.Length && s < apkRefs.Count; s++)
                                {
                                    long pathId = System.Convert.ToInt64(((List<object>)apkRefs[s])[1]);
                                    if (pathId == 0 && mats[s] != null && mats[s].name.StartsWith("UNRESOLVED")) { mats[s] = null; changed = true; nulled++; }
                                }
                                if (changed) mr.sharedMaterials = mats;
                            }
                        }
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[Stage371Fix] {Path.GetFileName(path)}: tags set {tags}, castShadows set {cast}, receiveShadows set {recv}, placeholder slots emptied {nulled}, unknown tags {unknownTag}");
                }
        }
    }
}
