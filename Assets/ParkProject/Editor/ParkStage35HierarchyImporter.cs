#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using ParkProject.Recovery35;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ParkProject.EditorTools
{
    /// <summary>
    /// Builds 12 SOURCE-REFERENCE skeleton scenes from the original GameObject/Transform
    /// records. No original MeshRenderers, MonoBehaviours, cameras or scripts are
    /// reattached automatically. Generated scenes are NOT playable replacements.
    /// </summary>
    public static class ParkStage35HierarchyImporter
    {
        private const string SourceDir = "Assets/ParkProject/Recovery35/SceneBlueprints";
        private const string DestDir = "Assets/ParkProject/Scenes/Stage35_Reference";

        [Serializable]
        private class SourceScene
        {
            public int sceneIndex;
            public string sceneName;
            public string sourceFile;
            public SourceNode[] nodes;
            public int totalGameObjects;
        }

        [Serializable]
        private class SourceNode
        {
            public string pathId;
            public string name;
            public bool activeSelf;
            public string parentPathId;
            public string transformPathId;
            public bool rectTransform;
            public float[] localPosition;
            public float[] localRotation;
            public float[] localScale;
            public int componentCount;
            public string componentReferences;
        }

        [MenuItem("Park Project/Stage 35/Build PARK reference hierarchy")]
        public static void BuildPark() { Build(3); }

        [MenuItem("Park Project/Stage 35/Build ALL 12 reference hierarchies")]
        public static void BuildAll()
        {
            if (!EditorUtility.DisplayDialog("Stage35 reference scenes",
                "Create 12 reference-only scenes? This does not reconstruct gameplay, visuals or original scripts. Scenes are saved in an isolated folder.",
                "Build", "Cancel")) return;
            for (int i = 0; i < 12; ++i) Build(i);
            AssetDatabase.Refresh();
            Debug.Log("Stage35: 12 reference scene hierarchies written to " + DestDir);
        }

        private static Vector3 V3(float[] a, Vector3 fallback)
        {
            return a != null && a.Length == 3 ? new Vector3(a[0], a[1], a[2]) : fallback;
        }
        private static Quaternion Q4(float[] a)
        {
            return a != null && a.Length == 4 ? new Quaternion(a[0], a[1], a[2], a[3]) : Quaternion.identity;
        }
        private static string FileName(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace(' ', '_');
        }
        private static void Build(int sceneIndex)
        {
            var src = Directory.GetFiles(SourceDir, "Scene_" + sceneIndex.ToString("00") + "_*.json");
            if (src.Length != 1) throw new FileNotFoundException("Stage35 source blueprint not found for index " + sceneIndex);
            var snapshot = JsonUtility.FromJson<SourceScene>(File.ReadAllText(src[0]));
            if (snapshot == null || snapshot.nodes == null || snapshot.nodes.Length != snapshot.totalGameObjects)
                throw new InvalidDataException("Incomplete Stage35 source blueprint " + src[0]);
            Directory.CreateDirectory(DestDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var mapping = new Dictionary<string, GameObject>(snapshot.nodes.Length);
            foreach (var source in snapshot.nodes)
            {
                GameObject go = source.rectTransform
                    ? new GameObject(source.name, typeof(RectTransform))
                    : new GameObject(source.name);
                var info = go.AddComponent<Stage35SourceReference>();
                info.sceneIndex = snapshot.sceneIndex;
                info.sceneName = snapshot.sceneName;
                info.originalGameObjectPathId = source.pathId;
                info.originalTransformPathId = source.transformPathId;
                info.originalComponentCount = source.componentCount;
                info.originalComponentReferences = source.componentReferences;
                info.originalRectTransform = source.rectTransform;
                info.originalActiveSelf = source.activeSelf;
                if (mapping.ContainsKey(source.pathId)) throw new InvalidDataException("Duplicate GameObject pathId: " + source.pathId);
                mapping.Add(source.pathId, go);
            }
            foreach (var source in snapshot.nodes)
            {
                var obj = mapping[source.pathId];
                if (!string.IsNullOrEmpty(source.parentPathId) && source.parentPathId != "0")
                {
                    GameObject parent;
                    if (!mapping.TryGetValue(source.parentPathId, out parent))
                        throw new InvalidDataException("Missing parent " + source.parentPathId);
                    obj.transform.SetParent(parent.transform, false);
                }
                obj.transform.localPosition = V3(source.localPosition, Vector3.zero);
                obj.transform.localRotation = Q4(source.localRotation);
                obj.transform.localScale = V3(source.localScale, Vector3.one);
            }
            // Apply active states after parenting to preserve recorded local activeSelf.
            foreach (var source in snapshot.nodes)
                mapping[source.pathId].SetActive(source.activeSelf);
            string path = DestDir + "/Stage35_" + sceneIndex.ToString("00") + "_" + FileName(snapshot.sceneName) + "_Reference.unity";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("Unable to save " + path);
            Debug.Log("Stage35 generated: " + path + " | GameObject: " + snapshot.nodes.Length);
        }
    }
}
#endif
