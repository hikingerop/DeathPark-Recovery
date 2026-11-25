// Stage37.1 verification tool: renders the player camera of each walk-preview scene to PNG.
// Verification only; does not modify scenes.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371Screenshots
    {
        const string WalkDir = "Assets/ParkProject/Stage370_Generated/WalkScenes";

        public static void CaptureAllBatch()
        {
            string outDir = Path.GetFullPath("Logs/Stage371_Screenshots");
            Directory.CreateDirectory(outDir);
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { WalkDir }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var preview = Object.FindFirstObjectByType<ParkProject.Recovery370.Stage370WalkPreview>();
                Camera cam = preview != null ? preview.viewCamera : Object.FindFirstObjectByType<Camera>();
                if (cam == null) { Debug.LogError("[Stage371] No camera in " + path); continue; }
                Save(cam, Path.Combine(outDir, Path.GetFileNameWithoutExtension(path) + ".png"));
                // Second view: same position, turned 180 degrees.
                cam.transform.root.Rotate(0, 180, 0);
                Save(cam, Path.Combine(outDir, Path.GetFileNameWithoutExtension(path) + "_back.png"));
                Debug.Log("[Stage371] Captured " + path + " camera at " + cam.transform.position);
            }
        }

        static void Save(Camera cam, string file)
        {
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            File.WriteAllBytes(file, tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
