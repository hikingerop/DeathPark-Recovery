#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
public static class ParkStage304PostFX {
    public static void Configure(Camera camera, bool active, bool sourceDirt = false) {
        string path = sourceDirt ? "Assets/ParkProject/Generated/CameraProfile305.asset" : "Assets/ParkProject/Generated/CameraProfile304.asset";
        var profile = AssetDatabase.LoadAssetAtPath<PostProcessProfile>(path);
        if (profile == null) {
            profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var bloom = profile.AddSettings<Bloom>(); bloom.name="Bloom";
            bloom.threshold.overrideState=false; bloom.softKnee.overrideState=false; bloom.clamp.overrideState=false;
            bloom.diffusion.overrideState=false; bloom.anamorphicRatio.overrideState=false; bloom.color.overrideState=false; bloom.dirtTexture.overrideState=false;
            bloom.enabled.Override(true); bloom.intensity.Override(14f); bloom.fastMode.Override(true);
            // Dirt texture 554 unresolved; leave its override OFF rather than use a substitute.
            bloom.dirtIntensity.Override(5.5f);
            if(sourceDirt) {
                const string dirtPath = "Assets/ParkProject/Textures/BloomDirt_554.png";
                var importer=AssetImporter.GetAtPath(dirtPath) as TextureImporter;
                if(importer==null) throw new InvalidOperationException("Bloom dirt texture missing");
                importer.sRGBTexture=true; importer.mipmapEnabled=false; importer.wrapMode=TextureWrapMode.Clamp; importer.textureCompression=TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
                var dirt=AssetDatabase.LoadAssetAtPath<Texture2D>(dirtPath);
                if(dirt==null) throw new InvalidOperationException("Bloom dirt texture failed import");
                bloom.dirtTexture.Override(dirt);
            }
            var grain = profile.AddSettings<Grain>(); grain.name="Grain";
            grain.colored.overrideState=false; grain.lumContrib.overrideState=false;
            grain.enabled.Override(true); grain.intensity.Override(.12f); grain.size.Override(2.7f);
            var ca = profile.AddSettings<ChromaticAberration>(); ca.name="ChromaticAberration";
            ca.spectralLut.overrideState=false;
            ca.enabled.Override(true); ca.intensity.Override(.15f); ca.fastMode.Override(true);
            foreach (var setting in profile.settings) AssetDatabase.AddObjectToAsset(setting, profile);
            EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
        }
        var resources = AssetDatabase.LoadAssetAtPath<PostProcessResources>("Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset");
        if (resources == null) {
            foreach (var guid in AssetDatabase.FindAssets("t:PostProcessResources")) {
                resources = AssetDatabase.LoadAssetAtPath<PostProcessResources>(AssetDatabase.GUIDToAssetPath(guid));
                if (resources != null) break;
            }
        }
        if(resources == null) throw new InvalidOperationException("Post Processing resources missing; check Package Manager");
        var volume = new GameObject("Stage304_GlobalCameraProfile"); volume.layer=15;
        var v=volume.AddComponent<PostProcessVolume>(); v.isGlobal=true; v.sharedProfile=profile; v.weight=1f;
        var layer=camera.gameObject.AddComponent<PostProcessLayer>(); layer.Init(resources);
        layer.volumeLayer=1<<15; layer.volumeTrigger=camera.transform;
        layer.antialiasingMode=PostProcessLayer.Antialiasing.None;
        layer.fog.enabled=true; layer.fog.excludeSkybox=true; layer.stopNaNPropagation=true;
        layer.enabled=active;
        var toggle=camera.gameObject.AddComponent<ParkStage304Toggle>(); toggle.postLayer=layer;
    }
}
#endif
