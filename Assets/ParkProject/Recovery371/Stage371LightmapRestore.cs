using UnityEngine;

namespace ParkProject.Recovery371
{
    // RECOVERED binding data (original lightmap atlases, per-renderer index and scale/offset from the APK),
    // applied by a RECONSTRUCTED loader. The original game used Unity's LightingDataAsset, which cannot be
    // regenerated from the APK, so this component stores the same data in the scene and re-applies it on load.
    [ExecuteAlways]
    [DefaultExecutionOrder(-10000)]
    public sealed class Stage371LightmapRestore : MonoBehaviour
    {
        public Texture2D[] lightmapColor;
        public Texture2D[] lightmapDirection;
        public Texture2D[] shadowMask;
        public LightmapsMode mode = LightmapsMode.NonDirectional;
        public Renderer[] renderers;
        public int[] lightmapIndex;
        public Vector4[] lightmapScaleOffset;
        // Original Light.m_BakingOutput from the APK: lights whose contribution is already in the lightmap
        // must not also render in realtime (without a LightingDataAsset Unity would treat them as realtime).
        public Light[] lights;
        public LightBakingOutput[] lightBaking;
        // Original RenderSettings.m_AmbientProbe (27 SH coefficients, serialized order sh[channel * 9 + coefficient]).
        public float[] ambientProbe;

        void Awake() => Apply();
        void OnEnable() => Apply();

        public void Apply()
        {
            if (lightmapColor == null || renderers == null) return;
            var data = new LightmapData[lightmapColor.Length];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = new LightmapData
                {
                    lightmapColor = lightmapColor[i],
                    lightmapDir = lightmapDirection != null && i < lightmapDirection.Length ? lightmapDirection[i] : null,
                    shadowMask = shadowMask != null && i < shadowMask.Length ? shadowMask[i] : null,
                };
            }
            LightmapSettings.lightmapsMode = mode;
            LightmapSettings.lightmaps = data;
            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null) continue;
                r.lightmapIndex = lightmapIndex[i];
                r.lightmapScaleOffset = lightmapScaleOffset[i];
            }
            if (ambientProbe != null && ambientProbe.Length == 27)
            {
                var sh = new UnityEngine.Rendering.SphericalHarmonicsL2();
                for (int c = 0; c < 3; c++) for (int k = 0; k < 9; k++) sh[c, k] = ambientProbe[c * 9 + k];
                RenderSettings.ambientProbe = sh;
            }
            if (lights != null && lightBaking != null)
                for (int i = 0; i < lights.Length && i < lightBaking.Length; i++)
                    if (lights[i] != null) lights[i].bakingOutput = lightBaking[i];
        }
    }
}
