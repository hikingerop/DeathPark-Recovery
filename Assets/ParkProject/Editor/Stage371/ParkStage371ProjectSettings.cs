// Stage37.1: project settings restored from the APK's globalgamemanagers (TagManager, physics, time, quality,
// audio, input, navmesh, 2D physics, graphics tiers). Field names are Unity's serialized names (same editor version).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371ProjectSettings
    {
        const string Src = "Assets/ParkProject/Recovery371/ProjectSettings";
        static readonly (string json, string asset, string[] skip)[] Map =
        {
            ("TagManager", "ProjectSettings/TagManager.asset", new string[0]),
            ("PhysicsManager", "ProjectSettings/DynamicsManager.asset", new string[0]),
            ("TimeManager", "ProjectSettings/TimeManager.asset", new string[0]),
            ("QualitySettings", "ProjectSettings/QualitySettings.asset", new string[0]),
            ("AudioManager", "ProjectSettings/AudioManager.asset", new string[0]),
            ("InputManager", "ProjectSettings/InputManager.asset", new string[0]),
            ("NavMeshProjectSettings", "ProjectSettings/NavMeshAreas.asset", new string[0]),
            ("Physics2DSettings", "ProjectSettings/Physics2DSettings.asset", new string[0]),
            // Built-in shader references (deferred, always-included, preloaded) point into Unity's own resources; kept as Unity has them.
            ("GraphicsSettings", "ProjectSettings/GraphicsSettings.asset", new[] { "m_AlwaysIncludedShaders", "m_PreloadedShaders", "m_SpritesDefaultMaterial", "m_CustomRenderPipeline", "m_CurrentRenderPipelineGlobalSettings", "m_Deferred", "m_DeferredReflections", "m_ScreenSpaceShadows", "m_DepthNormals", "m_MotionVectors", "m_LightHalo", "m_LensFlare" }),
        };

        [MenuItem("Park Project/Stage 37.1/Restore Project Settings From APK")]
        public static void RunMenu() => Run();
        public static void RunBatch() { try { Run(); } catch (System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }

        static void Run()
        {
            var report = new StringBuilder("{\n");
            bool first = true;
            foreach (var (json, asset, skip) in Map)
            {
                var data = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{Src}/{json}.json"));
                var target = AssetDatabase.LoadAllAssetsAtPath(asset).FirstOrDefault();
                if (target == null) { Debug.LogError("[Stage371PS] missing " + asset); continue; }
                var so = new SerializedObject(target);
                var ap = new Stage371SerializedApply { ResolvePPtr = (f, id) => null };
                ap.Apply(so, data, skip);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(target);
                if (!first) report.Append(",\n"); first = false;
                report.Append($"  \"{json}\": {{\"asset\": \"{asset}\", \"applied\": {ap.Applied}, \"skipped\": [{string.Join(",", skip.Select(s => "\"" + s + "\""))}], \"unmatched\": [{string.Join(",", ap.Unmatched.Select(s => "\"" + s.Replace("\"", "'") + "\""))}], \"unresolvedRefs\": [{string.Join(",", ap.UnresolvedRefs.Select(s => "\"" + s + "\""))}]}}");
                Debug.Log($"[Stage371PS] {json}: applied {ap.Applied}, unmatched {ap.Unmatched.Count} [{string.Join(", ", ap.Unmatched.Take(12))}], unresolved refs {ap.UnresolvedRefs.Count}");
            }
            // Graphics tiers: in the editor they are per platform group (EditorGraphicsSettings), in the APK m_TierSettings_TierN.
            var g = (Dictionary<string, object>)Stage371Json.Parse(File.ReadAllText($"{Src}/GraphicsSettings.json"));
            var tiers = new[] { UnityEngine.Rendering.GraphicsTier.Tier1, UnityEngine.Rendering.GraphicsTier.Tier2, UnityEngine.Rendering.GraphicsTier.Tier3 };
            var tierLog = new List<string>();
            for (int t = 0; t < 3; t++)
            {
                var d = (Dictionary<string, object>)g["m_TierSettings_Tier" + (t + 1)];
                foreach (var group in new[] { BuildTargetGroup.Android, BuildTargetGroup.Standalone })
                {
                    var ts = UnityEditor.Rendering.EditorGraphicsSettings.GetTierSettings(group, tiers[t]);
                    ts.renderingPath = (RenderingPath)System.Convert.ToInt32(d["renderingPath"]);
                    ts.hdrMode = (UnityEngine.Rendering.CameraHDRMode)System.Convert.ToInt32(d["hdrMode"]);
                    ts.realtimeGICPUUsage = (UnityEngine.Rendering.RealtimeGICPUUsage)System.Convert.ToInt32(d["realtimeGICPUUsage"]);
                    ts.cascadedShadowMaps = (bool)d["useCascadedShadowMaps"];
                    ts.prefer32BitShadowMaps = (bool)d["prefer32BitShadowMaps"];
                    ts.enableLPPV = (bool)d["enableLPPV"];
                    ts.hdr = (bool)d["useHDR"];
                    UnityEditor.Rendering.EditorGraphicsSettings.SetTierSettings(group, tiers[t], ts);
                }
                tierLog.Add($"Tier{t + 1}: path={d["renderingPath"]} hdr={d["useHDR"]} csm={d["useCascadedShadowMaps"]}");
            }
            Debug.Log("[Stage371PS] graphics tiers (Android+Standalone): " + string.Join("; ", tierLog));
            AssetDatabase.SaveAssets();
            report.Append(",\n  \"GraphicsTiers\": \"" + string.Join("; ", tierLog) + " (via EditorGraphicsSettings for Android and Standalone)\"");
            report.Append("\n}\n");
            Directory.CreateDirectory("Assets/ParkProject/Stage371_Generated/Reports");
            File.WriteAllText("Assets/ParkProject/Stage371_Generated/Reports/ProjectSettings.json", report.ToString());
            Debug.Log("[Stage371PS] tags now: " + string.Join(", ", UnityEditorInternal.InternalEditorUtility.tags));
            Debug.Log("[Stage371PS] layers now: " + string.Join(", ", Enumerable.Range(0, 32).Select(i => i + "=" + LayerMask.LayerToName(i)).Where(s => !s.EndsWith("="))));
        }
    }
}
