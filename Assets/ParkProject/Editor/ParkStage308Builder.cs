#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ParkStage308Builder
{
    const string Base = "Assets/ParkProject";
    [Serializable] public class Config
    {
        public bool fog;
        public float[] fogColor, sky, equator, ground, subtractiveShadowColor, sh;
        public int fogMode, ambientMode, reflectionMode, reflectionResolution, reflectionBounces;
        public float fogDensity, fogStart, fogEnd, ambientIntensity, reflectionIntensity;
        public float haloStrength, flareStrength, flareFadeSpeed;
        public LightLink[] lights;
    }
    [Serializable] public class LightLink
    {
        public string lightId;
        public int shadowType;
        public float innerSpotAngle, shadowStrength, shadowBias, shadowNormalBias, shadowNearPlane;
    }
    static Color ReadColor(float[] a)
    {
        if(a == null || a.Length != 4) throw new InvalidDataException("Stage308 color size");
        return new Color(a[0], a[1], a[2], a[3]);
    }
    public static void Apply()
    {
        var c = JsonUtility.FromJson<Config>(File.ReadAllText(Base + "/Metadata/stage308_environment.json"));
        if(c == null || c.sh == null || c.sh.Length != 27 || c.ambientMode != 3 || c.reflectionMode != 1 || c.reflectionResolution != 128 || c.lights == null || c.lights.Length != 3)
            throw new InvalidDataException("Stage308 source descriptor mismatch");
        var env = new GameObject("Stage308_SavedEnvironment_Experimental").AddComponent<ParkStage308Environment>();
        env.sourceSky = ReadColor(c.sky); env.sourceEquator = ReadColor(c.equator); env.sourceGround = ReadColor(c.ground);
        env.sourceFog = ReadColor(c.fogColor); env.sourceSubtractiveShadow = ReadColor(c.subtractiveShadowColor);
        env.sourceAmbientMode = c.ambientMode; env.sourceAmbientIntensity = c.ambientIntensity;
        env.sourceReflectionMode = c.reflectionMode; env.sourceReflectionResolution = c.reflectionResolution;
        env.sourceReflectionBounces = c.reflectionBounces; env.sourceReflectionIntensity = c.reflectionIntensity;
        env.sourceFogEnabled = c.fog; env.sourceFogMode = c.fogMode; env.sourceFogDensity = c.fogDensity;
        env.sourceFogStart = c.fogStart; env.sourceFogEnd = c.fogEnd;
        env.sourceHaloStrength = c.haloStrength; env.sourceFlareStrength = c.flareStrength; env.sourceFlareFadeSpeed = c.flareFadeSpeed;
        env.candidateSH = c.sh; env.useCandidateProbe = false; env.ApplySavedSettings();
        // Unambiguous, unmerged realtime light entries only. Preserve the mobile no-shadow policy by default.
        foreach(var link in c.lights)
        {
            var go = GameObject.Find("ORIGINAL_Light_" + link.lightId);
            if(go == null || !go.TryGetComponent<Light>(out var l)) throw new InvalidDataException("Missing Stage308 light " + link.lightId);
            l.innerSpotAngle = Mathf.Clamp(link.innerSpotAngle, 0, l.spotAngle);
            l.shadowStrength = link.shadowStrength; l.shadowBias = link.shadowBias;
            l.shadowNormalBias = link.shadowNormalBias; l.shadowNearPlane = link.shadowNearPlane;
            // shadowType is recorded in source evidence, not enabled: performance/runtime policy unknown.
        }
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)) throw new IOException("Stage308 scene save failed");
    }
}
#endif
