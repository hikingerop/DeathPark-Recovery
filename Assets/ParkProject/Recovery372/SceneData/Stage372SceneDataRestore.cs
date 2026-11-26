using UnityEngine;
using UnityEngine.Rendering;

namespace ParkProject.Recovery372
{
    // RECOVERED data (light probes, baked reflection-probe cubemaps and the generated skybox reflection of the scene, all from
    // the APK) applied by a RECONSTRUCTED loader. In the original game these were delivered by the scene's LightingDataAsset,
    // which cannot be regenerated from the APK; like Stage371LightmapRestore, this component re-applies the same objects on load.
    [ExecuteAlways]
    [DefaultExecutionOrder(-9999)]
    public sealed class Stage372SceneDataRestore : MonoBehaviour
    {
        public LightProbes lightProbes;
        public ReflectionProbe[] reflectionProbes;
        public Texture[] reflectionProbeTextures;
        // Original RenderSettings: default reflection mode Skybox with this generated (baked) skybox cubemap.
        public Cubemap generatedSkyboxReflection;

        void Awake() => Apply();
        void OnEnable() => Apply();

        public void Apply()
        {
            if (lightProbes != null) LightmapSettings.lightProbes = lightProbes;
            if (reflectionProbes != null && reflectionProbeTextures != null)
                for (int i = 0; i < reflectionProbes.Length && i < reflectionProbeTextures.Length; i++)
                    if (reflectionProbes[i] != null) reflectionProbes[i].bakedTexture = reflectionProbeTextures[i];
            if (generatedSkyboxReflection != null)
            {
                RenderSettings.customReflectionTexture = generatedSkyboxReflection;
                RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            }
        }
    }
}
