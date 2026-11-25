// Stage37.1 verification tool: per-spawn diagnostics for walk-preview scenes.
// For every PlayerLevelStart marker: floor raycast, overlap with colliders, nearby lights, and a
// rendered frame in 4 directions. Writes Logs/Stage371_Spawns/report.json. Does not modify scenes.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371SpawnDiagnostics
    {
        const string WalkDir = "Assets/ParkProject/Stage370_Generated/WalkScenes";

        public static void RunBatch()
        {
            string outDir = Path.GetFullPath("Logs/Stage371_Spawns");
            Directory.CreateDirectory(outDir);
            var json = new StringBuilder("[\n");
            bool first = true;
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { WalkDir }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string sceneName = Path.GetFileNameWithoutExtension(path);
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var preview = Object.FindFirstObjectByType<ParkProject.Recovery370.Stage370WalkPreview>();
                if (preview == null) { Debug.LogError("[Stage371] No walk preview in " + path); continue; }
                var cc = preview.GetComponent<CharacterController>();
                Camera cam = preview.viewCamera;
                float eye = cam.transform.position.y - preview.transform.position.y;
                var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                for (int i = 0; i < preview.markers.Length; i++)
                {
                    Transform m = preview.markers[i];
                    Vector3 feet = m.position + Vector3.up * 0.10f;
                    preview.transform.SetPositionAndRotation(feet, Quaternion.Euler(0, m.eulerAngles.y, 0));
                    cam.transform.localRotation = Quaternion.identity;
                    Physics.SyncTransforms();

                    bool floorHit = Physics.Raycast(feet + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 50f, ~0, QueryTriggerInteraction.Ignore);
                    Vector3 p1 = feet + Vector3.up * cc.radius, p2 = feet + Vector3.up * (cc.height - cc.radius);
                    var overlaps = Physics.OverlapCapsule(p1, p2, cc.radius * 0.9f, ~0, QueryTriggerInteraction.Ignore)
                        .Where(c => c.transform.root != preview.transform.root).Select(c => c.name).Distinct().ToArray();
                    int nearLights = lights.Count(l => l.type == LightType.Directional || Vector3.Distance(l.transform.position, cam.transform.position) <= l.range);
                    var lum = new List<float>();
                    for (int d = 0; d < 4; d++)
                    {
                        preview.transform.rotation = Quaternion.Euler(0, m.eulerAngles.y + 90 * d, 0);
                        lum.Add(Render(cam, Path.Combine(outDir, $"{sceneName}_s{i}_d{d}.png")));
                    }
                    if (!first) json.Append(",\n");
                    first = false;
                    json.Append("  {\"scene\":\"").Append(sceneName).Append("\",\"spawn\":").Append(i)
                        .Append(",\"label\":\"").Append(preview.labels != null && i < preview.labels.Length ? preview.labels[i].Replace("\"", "'") : "").Append('"')
                        .Append(",\"marker\":\"").Append(m.position.ToString("F2")).Append('"')
                        .Append(",\"activeInHierarchy\":").Append(m.gameObject.activeInHierarchy ? "true" : "false")
                        .Append(",\"floorHit\":").Append(floorHit ? "true" : "false")
                        .Append(",\"floorDistance\":").Append(floorHit ? (hit.distance - 0.5f).ToString("F3", System.Globalization.CultureInfo.InvariantCulture) : "null")
                        .Append(",\"floorCollider\":\"").Append(floorHit ? hit.collider.name.Replace("\"", "'") : "").Append('"')
                        .Append(",\"overlaps\":[").Append(string.Join(",", overlaps.Select(o => "\"" + o.Replace("\"", "'") + "\""))).Append(']')
                        .Append(",\"lightsAffecting\":").Append(nearLights)
                        .Append(",\"meanLuminance\":[").Append(string.Join(",", lum.Select(v => v.ToString("F4", System.Globalization.CultureInfo.InvariantCulture)))).Append("]}");
                }
                Debug.Log($"[Stage371] {sceneName}: {preview.markers.Length} spawns, eye height {eye:F2}, lights {lights.Length}, ambient {RenderSettings.ambientMode} {RenderSettings.ambientLight}");
            }
            json.Append("\n]\n");
            File.WriteAllText(Path.Combine(outDir, "report.json"), json.ToString());
        }

        static float Render(Camera cam, string file)
        {
            const int w = 640, h = 360;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(file, tex.EncodeToPNG());
            float sum = 0;
            foreach (var c in tex.GetPixels32()) sum += (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
            return sum / (w * h);
        }
    }
}
