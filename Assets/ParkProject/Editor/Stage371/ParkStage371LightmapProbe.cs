// Stage37.1 verification: reports whether baked lightmaps survive scene reload.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ParkProject.EditorTools {
    public static class ParkStage371LightmapProbe {
        public static void RunBatch() {
            foreach (var dir in new[]{"Assets/ParkProject/Stage357_Generated/Scenes","Assets/ParkProject/Stage370_Generated/WalkScenes"})
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[]{dir})) {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var rs = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                int idx = rs.Count(r => r.lightmapIndex >= 0 && r.lightmapIndex < 65534);
                var lms = LightmapSettings.lightmaps;
                var lda = Lightmapping.lightingDataAsset;
                Debug.Log($"[Stage371LM] {System.IO.Path.GetFileName(path)} renderers={rs.Length} withLightmapIndex={idx} lightmaps={lms.Length} nonNullColor={lms.Count(l=>l.lightmapColor)} lightingDataAsset={(lda?AssetDatabase.GetAssetPath(lda):"none")} ambient={RenderSettings.ambientMode}/{RenderSettings.ambientIntensity:F2}");
            }
        }
    }
}
