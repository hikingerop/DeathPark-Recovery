using UnityEngine;

// Experimental application of the recovered non-directional color atlas.
// The original HDR encoding has not yet been independently verified.
public sealed class ParkStage306Lightmap : MonoBehaviour
{
    public Texture2D atlas;
    public MeshRenderer[] bakedRenderers;
    public void Apply()
    {
        if (atlas == null) return;
        LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
        LightmapSettings.lightmaps = new[] { new LightmapData { lightmapColor = atlas } };
        if (bakedRenderers == null) return;
        foreach (var renderer in bakedRenderers)
        {
            if (renderer == null) continue;
            renderer.lightmapIndex = 0;
            // Static-batch UV2 is already in atlas space. Do not apply the original ST twice.
            renderer.lightmapScaleOffset = new Vector4(1, 1, 0, 0);
        }
    }
    void Awake() { Apply(); }
}
