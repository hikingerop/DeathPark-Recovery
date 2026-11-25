// Stage37.1 audit: dumps every GameObject of the generated inspection scenes, keyed by original APK pathId,
// for an independent comparison against ground truth exported from the APK. Read-only.
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371SceneAudit
    {
        static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        static string V(Vector3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";
        static string Q(Quaternion q) => $"[{F(q.x)},{F(q.y)},{F(q.z)},{F(q.w)}]";
        static string S(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

        public static void RunBatch()
        {
            string outDir = Path.GetFullPath("Logs/Stage371_Audit");
            Directory.CreateDirectory(outDir);
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/ParkProject/Stage357_Generated/Scenes" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var refs = Object.FindObjectsByType<Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                if (refs.Length == 0) continue;
                int index = refs[0].sceneIndex;
                var sb = new StringBuilder("{\"scene\":").Append(S(Path.GetFileName(path))).Append(",\"gameObjects\":{\n");
                bool first = true;
                foreach (var r in refs)
                {
                    var go = r.gameObject; var t = go.transform;
                    var pref = t.parent ? t.parent.GetComponent<Stage35SourceReference>() : null;
                    if (!first) sb.Append(",\n"); first = false;
                    sb.Append(S(r.originalGameObjectPathId)).Append(":{\"name\":").Append(S(go.name))
                      .Append(",\"active\":").Append(go.activeSelf ? "true" : "false")
                      .Append(",\"layer\":").Append(go.layer).Append(",\"tag\":").Append(S(go.tag))
                      .Append(",\"parent\":").Append(S(pref ? pref.originalGameObjectPathId : "0"))
                      .Append(",\"pos\":").Append(V(t.localPosition)).Append(",\"rot\":").Append(Q(t.localRotation)).Append(",\"scale\":").Append(V(t.localScale))
                      .Append(",\"components\":{").Append(string.Join(",", go.GetComponents<Component>().Where(c => c != null && !(c is Stage35SourceReference))
                            .GroupBy(c => c.GetType().Name).Select(g => S(g.Key) + ":" + g.Count()))).Append('}');
                    int missingScripts = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                    if (missingScripts > 0) sb.Append(",\"missingScripts\":").Append(missingScripts);
                    if (t is RectTransform rt) sb.Append($",\"rect\":{{\"anchorMin\":[{F(rt.anchorMin.x)},{F(rt.anchorMin.y)}],\"anchorMax\":[{F(rt.anchorMax.x)},{F(rt.anchorMax.y)}],\"anchoredPosition\":[{F(rt.anchoredPosition.x)},{F(rt.anchoredPosition.y)}],\"sizeDelta\":[{F(rt.sizeDelta.x)},{F(rt.sizeDelta.y)}],\"pivot\":[{F(rt.pivot.x)},{F(rt.pivot.y)}]}}");
                    var mf = go.GetComponent<MeshFilter>();
                    if (mf) sb.Append(",\"mesh\":{\"name\":").Append(S(mf.sharedMesh ? mf.sharedMesh.name : null)).Append(",\"vertices\":").Append(mf.sharedMesh ? mf.sharedMesh.vertexCount : -1).Append('}');
                    var mr = go.GetComponent<MeshRenderer>();
                    if (mr) sb.Append(",\"mr\":{\"enabled\":").Append(mr.enabled ? "true" : "false").Append(",\"materials\":").Append(mr.sharedMaterials.Length)
                        .Append(",\"shaders\":[").Append(string.Join(",", mr.sharedMaterials.Select(m => S(m ? m.shader.name : "null")))).Append("]")
                        .Append(",\"materialNames\":[").Append(string.Join(",", mr.sharedMaterials.Select(m => S(m ? m.name : "null")))).Append("]")
                        .Append(",\"lightmapIndex\":").Append(mr.lightmapIndex).Append(",\"castShadows\":").Append((int)mr.shadowCastingMode).Append(",\"receiveShadows\":").Append(mr.receiveShadows ? 1 : 0).Append('}');
                    var boxes = go.GetComponents<BoxCollider>();
                    if (boxes.Length > 0) sb.Append(",\"box\":[").Append(string.Join(",", boxes.Select(b => $"{{\"trigger\":{(b.isTrigger ? "true" : "false")},\"enabled\":{(b.enabled ? "true" : "false")},\"size\":{V(b.size)},\"center\":{V(b.center)}}}"))).Append(']');
                    var spheres = go.GetComponents<SphereCollider>();
                    if (spheres.Length > 0) sb.Append(",\"sphere\":[").Append(string.Join(",", spheres.Select(b => $"{{\"trigger\":{(b.isTrigger ? "true" : "false")},\"enabled\":{(b.enabled ? "true" : "false")},\"radius\":{F(b.radius)}}}"))).Append(']');
                    var caps = go.GetComponents<CapsuleCollider>();
                    if (caps.Length > 0) sb.Append(",\"capsule\":[").Append(string.Join(",", caps.Select(b => $"{{\"trigger\":{(b.isTrigger ? "true" : "false")},\"enabled\":{(b.enabled ? "true" : "false")},\"radius\":{F(b.radius)},\"height\":{F(b.height)},\"direction\":{b.direction}}}"))).Append(']');
                    var mcs = go.GetComponents<MeshCollider>();
                    if (mcs.Length > 0) sb.Append(",\"meshCollider\":[").Append(string.Join(",", mcs.Select(b => $"{{\"trigger\":{(b.isTrigger ? "true" : "false")},\"enabled\":{(b.enabled ? "true" : "false")},\"convex\":{(b.convex ? "true" : "false")},\"hasMesh\":{(b.sharedMesh ? "true" : "false")}}}"))).Append(']');
                    var l = go.GetComponent<Light>();
                    if (l) sb.Append($",\"light\":{{\"type\":{(int)l.type},\"range\":{F(l.range)},\"intensity\":{F(l.intensity)},\"enabled\":{(l.enabled ? "true" : "false")}}}");
                    var auds = go.GetComponents<AudioSource>();
                    if (auds.Length > 0) sb.Append(",\"audio\":[").Append(string.Join(",", auds.Select(a => $"{{\"clip\":{S(a.clip ? a.clip.name : null)},\"volume\":{F(a.volume)},\"loop\":{(a.loop ? "true" : "false")},\"playOnAwake\":{(a.playOnAwake ? "true" : "false")},\"enabled\":{(a.enabled ? "true" : "false")}}}"))).Append(']');
                    var cam = go.GetComponent<Camera>();
                    if (cam) sb.Append($",\"camera\":{{\"fov\":{F(cam.fieldOfView)},\"near\":{F(cam.nearClipPlane)},\"far\":{F(cam.farClipPlane)},\"cullingMask\":{(uint)cam.cullingMask},\"depth\":{F(cam.depth)},\"enabled\":{(cam.enabled ? "true" : "false")}}}");
                    sb.Append('}');
                }
                sb.Append("\n}}\n");
                File.WriteAllText(Path.Combine(outDir, $"Unity_{index:00}.json"), sb.ToString());
                Debug.Log($"[Stage371Audit] {path}: {refs.Length} objects");
            }
        }
    }
}
