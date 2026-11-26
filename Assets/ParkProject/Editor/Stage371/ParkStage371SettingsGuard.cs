// Stage37.1 verification helper: the render/probe tools change QualitySettings and (optionally) graphics tier
// settings in memory. Unity writes such changes to ProjectSettings when a batch run quits, so this guard puts
// every touched value back, including the "automatic" state of the Standalone tier settings.
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace ParkProject.EditorTools
{
    public sealed class ParkStage371SettingsGuard : IDisposable
    {
        readonly ShadowQuality shadows; readonly ShadowResolution shadowResolution; readonly float shadowDistance;
        readonly int pixelLightCount, shadowCascades;
        readonly GraphicsTier[] tiers = (GraphicsTier[])Enum.GetValues(typeof(GraphicsTier));
        readonly TierSettings[] tierSettings; readonly bool[] tierAutomatic;
        static readonly MethodInfo AreAutomatic = typeof(EditorGraphicsSettings).GetMethod("AreTierSettingsAutomatic", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        static readonly MethodInfo MakeAutomatic = typeof(EditorGraphicsSettings).GetMethod("MakeTierSettingsAutomatic", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

        public ParkStage371SettingsGuard()
        {
            shadows = QualitySettings.shadows; shadowResolution = QualitySettings.shadowResolution; shadowDistance = QualitySettings.shadowDistance;
            pixelLightCount = QualitySettings.pixelLightCount; shadowCascades = QualitySettings.shadowCascades;
            tierSettings = tiers.Select(t => EditorGraphicsSettings.GetTierSettings(BuildTargetGroup.Standalone, t)).ToArray();
            tierAutomatic = tiers.Select(t => AreAutomatic != null && (bool)AreAutomatic.Invoke(null, new object[] { BuildTargetGroup.Standalone, t })).ToArray();
        }

        static bool tiersChanged;

        // Mobile path the APK GLES3 code was compiled for: shadow maps sampled directly, no screen-space shadow collection.
        public static void DisableScreenSpaceShadows()
        {
            tiersChanged = true;
            foreach (GraphicsTier t in Enum.GetValues(typeof(GraphicsTier)))
            {
                var ts = EditorGraphicsSettings.GetTierSettings(BuildTargetGroup.Standalone, t);
                ts.cascadedShadowMaps = false;
                EditorGraphicsSettings.SetTierSettings(BuildTargetGroup.Standalone, t, ts);
            }
        }

        public void Dispose()
        {
            QualitySettings.shadows = shadows; QualitySettings.shadowResolution = shadowResolution; QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.pixelLightCount = pixelLightCount; QualitySettings.shadowCascades = shadowCascades;
            if (!tiersChanged) return;
            for (int i = 0; i < tiers.Length; i++)
            {
                EditorGraphicsSettings.SetTierSettings(BuildTargetGroup.Standalone, tiers[i], tierSettings[i]);
                if (tierAutomatic[i] && MakeAutomatic != null) MakeAutomatic.Invoke(null, new object[] { BuildTargetGroup.Standalone, tiers[i], true });
            }
            // The values are back; keep Unity from writing the (now explicit) tier entries to ProjectSettings on exit.
            EditorUtility.ClearDirty(GraphicsSettings.GetGraphicsSettings());
            tiersChanged = false;
        }
    }
}
