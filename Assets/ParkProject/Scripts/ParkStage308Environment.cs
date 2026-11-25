using UnityEngine;
using UnityEngine.Rendering;

// Experimental restoration of the saved RenderSettings, separate from runtime overrides.
public sealed class ParkStage308Environment : MonoBehaviour
{
    public Color sourceSky, sourceEquator, sourceGround, sourceFog, sourceSubtractiveShadow;
    public float sourceAmbientIntensity, sourceReflectionIntensity, sourceFogDensity, sourceFogStart, sourceFogEnd;
    public float sourceHaloStrength, sourceFlareStrength, sourceFlareFadeSpeed;
    public int sourceAmbientMode, sourceReflectionMode, sourceReflectionResolution, sourceReflectionBounces, sourceFogMode;
    public bool sourceFogEnabled;
    public float[] candidateSH;
    public bool useCandidateProbe = false;

    public void ApplySavedSettings()
    {
        RenderSettings.ambientMode = (AmbientMode)sourceAmbientMode;
        RenderSettings.ambientSkyColor = sourceSky;
        RenderSettings.ambientEquatorColor = sourceEquator;
        RenderSettings.ambientGroundColor = sourceGround;
        RenderSettings.ambientIntensity = sourceAmbientIntensity;
        RenderSettings.subtractiveShadowColor = sourceSubtractiveShadow;
        RenderSettings.defaultReflectionMode = (DefaultReflectionMode)sourceReflectionMode;
        RenderSettings.defaultReflectionResolution = sourceReflectionResolution;
        RenderSettings.reflectionBounces = sourceReflectionBounces;
        RenderSettings.reflectionIntensity = sourceReflectionIntensity;
        // Source custom-reflection reference is null. Never substitute the skybox as a custom reflection asset.
        RenderSettings.customReflectionTexture = null;
        RenderSettings.fogMode = (FogMode)sourceFogMode;
        RenderSettings.fogColor = sourceFog;
        RenderSettings.fogDensity = sourceFogDensity;
        RenderSettings.fogStartDistance = sourceFogStart;
        RenderSettings.fogEndDistance = sourceFogEnd;
        RenderSettings.fog = sourceFogEnabled;
        RenderSettings.haloStrength = sourceHaloStrength;
        RenderSettings.flareStrength = sourceFlareStrength;
        RenderSettings.flareFadeSpeed = sourceFlareFadeSpeed;
    }

    void Awake() { ApplySavedSettings(); }
    void Start() { if (useCandidateProbe) ApplyCandidateProbe(); }

    // Serialized coefficient ordering has not been independently confirmed; opt-in only.
    public void ApplyCandidateProbe()
    {
        if (candidateSH == null || candidateSH.Length != 27) return;
        var probe = new SphericalHarmonicsL2();
        for (int channel = 0; channel < 3; channel++)
            for (int coefficient = 0; coefficient < 9; coefficient++)
                probe[channel, coefficient] = candidateSH[channel * 9 + coefficient];
        RenderSettings.ambientProbe = probe;
    }
}
