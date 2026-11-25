using System;
using UnityEngine;
public sealed class ParkStage320Comparison : MonoBehaviour {
    [Serializable] public class Slot { public MeshRenderer renderer; public int index; public Material baseline; }
    public ParkStage306Lightmap binding;
    public Camera view;
    public Material experimentalSpecular;
    public Slot[] specularSlots;
    public bool lightmapEnabled=true, specularPreview=false;
    public void SetLightmap(bool value){
        lightmapEnabled=value;
        if(binding==null)return;
        if(value){binding.Apply();return;}
        foreach(var r in binding.bakedRenderers)if(r!=null)r.lightmapIndex=-1;
    }
    public void SetSpecular(bool value){
        specularPreview=value;
        if(specularSlots==null||experimentalSpecular==null)return;
        foreach(var s in specularSlots){if(s.renderer==null)continue;var mats=s.renderer.sharedMaterials;if(s.index<0||s.index>=mats.Length)continue;mats[s.index]=value?experimentalSpecular:s.baseline;s.renderer.sharedMaterials=mats;}
    }
    void Update(){if(Input.GetKeyDown(KeyCode.F10))SetLightmap(!lightmapEnabled);if(Input.GetKeyDown(KeyCode.F11))SetSpecular(!specularPreview);}
    void OnGUI(){
        if(GUI.Button(new Rect(12,204,280,44),lightmapEnabled?"Lightmap ON [F10]":"Lightmap OFF [F10]"))SetLightmap(!lightmapEnabled);
        if(GUI.Button(new Rect(12,252,280,44),specularPreview?"Specular preview ON [F11]":"Specular preview OFF [F11]"))SetSpecular(!specularPreview);
    }
}
