// Stage37.1: persistent restoration of original baked lighting.
// Evidence (APK): PlayerSettings m_ActiveColorSpace=0 (Gamma); lightmap Texture2D m_LightmapFormat=1 (Double LDR).
// The Stage35.6 importer assigned LightmapSettings/renderer lightmap indices in memory only, so they were lost on save.
// This tool re-reads the original binding records and stores them in each generated scene via Stage371LightmapRestore.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ParkProject.Recovery371;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371LightingRestore
    {
        const string R = "Assets/ParkProject/Recovery351";
        const string LM = "Assets/ParkProject/Stage371_Generated/Lightmaps"; // .hdr = 2*c of the decoded dLDR PNGs (Stage356_Generated/Lightmaps)
        static readonly string[] SceneDirs = { "Assets/ParkProject/Stage357_Generated/Scenes", "Assets/ParkProject/Stage370_Generated/WalkScenes" };

        [Serializable] class Bindings { public int sceneIndex; public BNode[] nodes; }
        [Serializable] class BNode { public string pathId, name; public Comp[] components; }
        [Serializable] class Comp { public string id; public int classId, firstSubmesh, submeshCount, lightmapIndex; public float[] lightmapST; }
        [Serializable] class LightingRoot { public LightingScene[] scenes; }
        [Serializable] class LightingScene { public int sceneIndex; public LightMapRow[] maps; }
        [Serializable] class LightMapRow { public string colorFile, directionFile, shadowFile; }
        [Serializable] class LightRoot { public int sceneIndex; public LightRow[] lights; }
        [Serializable] class LightRow { public string lightPathId, gameObjectPathId; public bool isBaked, enabled; public int lightmapBakeType, mixedLightingMode, occlusionMaskChannel, probeOcclusionLightIndex, lightmapping, renderMode, shadowCasterMode; public long cullingMask; public float bounceIntensity; }

        [MenuItem("Park Project/Stage 37.1/Restore Original Baked Lighting")]
        public static void RunMenu() => Run();

        public static void RunBatch()
        {
            try { Run(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void Run()
        {
            var report = new StringBuilder();
            ConfigureProject(report);
            ConfigureLightmapTextures(report);
            var lighting = JsonUtility.FromJson<LightingRoot>(File.ReadAllText("Assets/ParkProject/Recovery356/SceneLighting.json"));
            var rows = new List<string>();
            foreach (string dir in SceneDirs)
                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { dir }))
                    rows.Add(RestoreScene(AssetDatabase.GUIDToAssetPath(guid), lighting));
            report.Append("\"scenes\":[\n").Append(string.Join(",\n", rows)).Append("\n]");
            Directory.CreateDirectory("Assets/ParkProject/Stage371_Generated/Reports");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/LightingRestore.json", "{\n" + report + "\n}\n");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Stage371] Lighting restore complete");
        }

        static void ConfigureProject(StringBuilder report)
        {
            UnityEditor.PlayerSettings.colorSpace = ColorSpace.Gamma;
            // Same internal call the Player Settings window uses (no public API in 6000.0). 0 = Low (dLDR), as in the original build.
            var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var set = typeof(PlayerSettings).GetMethods(flags).First(m => m.Name == "SetLightmapEncodingQualityForPlatform" && m.GetParameters().Length == 2);
            var get = typeof(PlayerSettings).GetMethods(flags).First(m => m.Name == "GetLightmapEncodingQualityForPlatform" && m.GetParameters().Length == 1);
            var targetType = set.GetParameters()[0].ParameterType; var qualityType = set.GetParameters()[1].ParameterType;
            var results = new List<string>();
            foreach (var target in new object[] { BuildTarget.StandaloneLinux64, BuildTarget.StandaloneWindows64, BuildTarget.Android })
            {
                object t = targetType == typeof(BuildTarget) ? target : Enum.Parse(targetType, BuildPipeline.GetBuildTargetGroup((BuildTarget)target).ToString());
                set.Invoke(null, new[] { t, Enum.ToObject(qualityType, 0) });
                results.Add(target + "=" + get.Invoke(null, new[] { t }));
            }
            AssetDatabase.SaveAssets();
            report.Append("\"colorSpace\":\"").Append(UnityEditor.PlayerSettings.colorSpace).Append("\",\"lightmapEncoding\":\"").Append(string.Join(", ", results)).Append("\",\n");
            Debug.Log("[Stage371] colorSpace=" + UnityEditor.PlayerSettings.colorSpace + " lightmapEncoding: " + string.Join(", ", results) + " (signature " + targetType.Name + ")");
        }

        static void ConfigureLightmapTextures(StringBuilder report)
        {
            AssetDatabase.Refresh();
            int n = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { LM }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.textureType = TextureImporterType.Lightmap;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.mipmapEnabled = true;     // original had a full mip chain (m_MipCount 11 for 1024)
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.SaveAndReimport();
                n++;
            }
            report.Append("\"lightmapTextures\":").Append(n).Append(",\"lightmapSource\":\"APK ASTC DoubleLDR bytes (Stage371_Generated/LightmapsDLDR) where present; else decoded dLDR PNG x2 as Radiance HDR (Unity re-encodes per platform)\",\n");
        }

        static string RestoreScene(string scenePath, LightingRoot lighting)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var refs = UnityEngine.Object.FindObjectsByType<ParkProject.Recovery35.Stage35SourceReference>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (refs.Length == 0) return $"{{\"scene\":\"{Path.GetFileName(scenePath)}\",\"skipped\":\"no source references\"}}";
            int index = refs[0].sceneIndex;
            var byPath = refs.GroupBy(r => r.originalGameObjectPathId).ToDictionary(g => g.Key, g => g.First().gameObject);
            var entry = lighting.scenes.FirstOrDefault(s => s.sceneIndex == index);
            var maps = entry?.maps ?? Array.Empty<LightMapRow>();

            foreach (var old in UnityEngine.Object.FindObjectsByType<Stage371LightmapRestore>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                UnityEngine.Object.DestroyImmediate(old.gameObject);

            var go = new GameObject("Stage371_OriginalBakedLighting");
            var restore = go.AddComponent<Stage371LightmapRestore>();
            restore.lightmapColor = maps.Select(m => Load(m.colorFile)).ToArray();
            restore.lightmapDirection = maps.Select(m => Load(m.directionFile)).ToArray();
            restore.shadowMask = maps.Select(m => Load(m.shadowFile)).ToArray();
            restore.mode = restore.lightmapDirection.Any(t => t) ? LightmapsMode.CombinedDirectional : LightmapsMode.NonDirectional;

            var bindings = JsonUtility.FromJson<Bindings>(File.ReadAllText($"{R}/Bindings/Bindings_{index:00}.json"));
            var rs = new List<Renderer>(); var idx = new List<int>(); var st = new List<Vector4>();
            int recorded = 0, noObject = 0, noRenderer = 0, noUv2 = 0, baked = 0, perRenderer = 0;
            foreach (var n in bindings.nodes)
            {
                var c = n.components.FirstOrDefault(x => x.classId == 23);
                if (c == null || c.lightmapIndex < 0 || c.lightmapIndex >= 65534 || c.lightmapIndex >= maps.Length) continue;
                recorded++;
                if (!byPath.TryGetValue(n.pathId, out var obj)) { noObject++; continue; }
                var r = obj.GetComponent<MeshRenderer>(); var mf = obj.GetComponent<MeshFilter>();
                if (r == null || mf == null || mf.sharedMesh == null) { noRenderer++; continue; }
                var mesh = mf.sharedMesh;
                var uv2 = new List<Vector2>(); mesh.GetUVs(1, uv2);
                if (uv2.Count != mesh.vertexCount) { noUv2++; } // Unity samples lightmaps with UV0 when UV2 is absent
                var s = c.lightmapST != null && c.lightmapST.Length == 4 ? new Vector4(c.lightmapST[0], c.lightmapST[1], c.lightmapST[2], c.lightmapST[3]) : new Vector4(1, 1, 0, 0);
                // Static-batched slices: decide from data whether UV2 already lies inside the recorded atlas rect.
                Vector4 use = s;
                if (c.submeshCount > 0 && uv2.Count == mesh.vertexCount)
                {
                    float minX = uv2.Min(u => u.x), maxX = uv2.Max(u => u.x), minY = uv2.Min(u => u.y), maxY = uv2.Max(u => u.y);
                    const float eps = 0.002f;
                    bool inside = minX >= s.z - eps && maxX <= s.z + s.x + eps && minY >= s.w - eps && maxY <= s.w + s.y + eps;
                    if (inside) { use = new Vector4(1, 1, 0, 0); baked++; } else perRenderer++;
                }
                else perRenderer++;
                rs.Add(r); idx.Add(c.lightmapIndex); st.Add(use);
            }
            restore.renderers = rs.ToArray(); restore.lightmapIndex = idx.ToArray(); restore.lightmapScaleOffset = st.ToArray();
            string lightFile = $"Assets/ParkProject/Recovery371/LightBaking_{index:00}.json";
            var ls = new List<Light>(); var lb = new List<LightBakingOutput>(); int lightRows = 0, lightMissing = 0, lightBaked = 0;
            if (File.Exists(lightFile))
                foreach (var lr in JsonUtility.FromJson<LightRoot>(File.ReadAllText(lightFile)).lights)
                {
                    lightRows++;
                    Light l = byPath.TryGetValue(lr.gameObjectPathId, out var lo) ? lo.GetComponent<Light>() : null;
                    if (l == null) { lightMissing++; continue; }
                    l.cullingMask = unchecked((int)(uint)lr.cullingMask);
                    l.renderMode = (LightRenderMode)lr.renderMode;
                    l.bounceIntensity = lr.bounceIntensity;
                    l.lightShadowCasterMode = (LightShadowCasterMode)lr.shadowCasterMode;
                    l.lightmapBakeType = (LightmapBakeType)lr.lightmapping;
                    var bo = new LightBakingOutput { isBaked = lr.isBaked, lightmapBakeType = (LightmapBakeType)lr.lightmapBakeType, mixedLightingMode = (MixedLightingMode)lr.mixedLightingMode, occlusionMaskChannel = lr.occlusionMaskChannel, probeOcclusionLightIndex = lr.probeOcclusionLightIndex };
                    l.bakingOutput = bo; ls.Add(l); lb.Add(bo); if (lr.isBaked) lightBaked++;
                }
            restore.lights = ls.ToArray(); restore.lightBaking = lb.ToArray();
            // RenderSettings.m_AmbientProbe from the APK (in the editor it lives in lighting data, not in the scene).
            string rsFile = $"Assets/ParkProject/Recovery371/RenderSettings/RenderSettings_{index:00}.json";
            if (File.Exists(rsFile))
            {
                var rsd = (Dictionary<string, object>)((Dictionary<string, object>)((Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText(rsFile)))["renderSettings"])["m_AmbientProbe"];
                restore.ambientProbe = Enumerable.Range(0, 27).Select(i => Convert.ToSingle(rsd[$"sh[{i,2}]"], CultureInfo.InvariantCulture)).ToArray();
            }
            restore.Apply();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            string row = string.Format(CultureInfo.InvariantCulture,
                "{{\"scene\":\"{0}\",\"sourceIndex\":{1},\"lightmaps\":{2},\"recordedBindings\":{3},\"restored\":{4},\"uv2AlreadyBaked\":{5},\"perRendererST\":{6},\"missingObject\":{7},\"missingRenderer\":{8},\"usesUv0\":{9},\"lightsInApk\":{10},\"lightsRestored\":{11},\"lightsBakedOnly\":{12},\"lightsMissing\":{13}}}",
                Path.GetFileName(scenePath), index, maps.Length, recorded, rs.Count, baked, perRenderer, noObject, noRenderer, noUv2, lightRows, ls.Count, lightBaked, lightMissing);
            Debug.Log("[Stage371] " + row);
            return row;
        }

        // Stage37.1: prefer the APK lightmap bytes (ASTC, DoubleLDR, ParkStage371DldrLightmaps) - the restored APK shaders
        // decode lightmaps as double-LDR; the .hdr copies become RGBM on Standalone. Falls back to the .hdr copy.
        static Texture2D Load(string file) => string.IsNullOrEmpty(file) ? null : ParkStage371DldrLightmaps.Load(file) ?? AssetDatabase.LoadAssetAtPath<Texture2D>($"{LM}/{Path.GetFileNameWithoutExtension(file)}.hdr");
    }
}
