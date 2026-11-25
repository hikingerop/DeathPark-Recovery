#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
public static class ParkStage305Materials {
    [Serializable] public class ProfileSet { public Profile[] materials; }
    [Serializable] public class Profile { public int index; public string sourceName, sourceShader; public FloatValue[] floats; public ColorValue[] colors; public string[] validKeywords; public int renderQueue; public bool doubleSidedGI, instancing; }
    [Serializable] public class FloatValue { public string key; public float value; }
    [Serializable] public class ColorValue { public string key; public float[] value; }
    const string Base = "Assets/ParkProject";
    public static Material[] Build(Material[] baseline, ParkProjectUnityStage304Builder.Descriptor desc) {
        string dir=Base+"/Generated/SourceMaterials305";
        Directory.CreateDirectory(dir); AssetDatabase.Refresh();
        var set=JsonUtility.FromJson<ProfileSet>(File.ReadAllText(Base+"/Metadata/stage305_material_profiles.json"));
        if(set==null || set.materials==null || set.materials.Length!=143) throw new InvalidDataException("Source material inventory mismatch");
        var output=new Material[baseline.Length]; var profiles=new Profile[baseline.Length];
        foreach(var p in set.materials) { if(p.index<0 || p.index>=profiles.Length || profiles[p.index]!=null) throw new InvalidDataException("Invalid material index"); profiles[p.index]=p; }
        for(int i=0;i<output.Length;i++) {
            var m=new Material(baseline[i]); var p=profiles[i]; var d=desc.materials[i];
            if(p!=null) {
                bool standard=p.sourceShader=="Standard" || p.sourceShader=="Standard (Specular setup)";
                bool diffuse=p.sourceShader=="Mobile/Diffuse" || p.sourceShader=="Mobile/DiffuseX" || p.sourceShader=="EG/Diffuse" || p.sourceShader=="EG/Diffuse Color" || p.sourceShader=="EG/Cutout";
                bool sourceUnlit=p.sourceShader=="Unlit/Color" && d.alphaMode=="OPAQUE";
                if(diffuse && d.alphaMode!="BLEND" && d.normalImageIndex<0) {
                    var shader=Shader.Find("ParkProject/Stage305/DiffuseApproximation");
                    if(shader==null) throw new InvalidOperationException("Missing Stage305 diffuse shader");
                    var tex=m.GetTexture("_MainTex"); m.shader=shader; m.SetTexture("_MainTex",tex);
                    m.SetFloat("_Cull",d.doubleSided?0:2);
                    m.SetFloat("_Cutoff",d.alphaMode=="MASK"?d.alphaCutoff:0f);
                    m.SetOverrideTag("RenderType",d.alphaMode=="MASK"?"TransparentCutout":"Opaque");
                    m.renderQueue=d.alphaMode=="MASK"?2450:2000;
                } else if(sourceUnlit) { var sh=Shader.Find("Unlit/Color"); if(sh!=null)m.shader=sh; }
                foreach(var v in p.colors) {
                    if(v.value==null || v.value.Length!=4 || !m.HasProperty(v.key))continue;
                    if(v.key=="_Color" || (standard && (v.key=="_EmissionColor" || v.key=="_SpecColor"))) m.SetColor(v.key,new Color(v.value[0],v.value[1],v.value[2],v.value[3]));
                }
                foreach(var v in p.floats) {
                    if(!m.HasProperty(v.key))continue;
                    if((v.key=="_Cutoff" && d.alphaMode=="MASK") || v.key=="_BumpScale" || (standard && (v.key=="_Glossiness" || v.key=="_Metallic" || v.key=="_GlossMapScale" || v.key=="_SpecularHighlights" || v.key=="_GlossyReflections"))) m.SetFloat(v.key,v.value);
                }
                // Existing GLB UVs already contain conversion choices: do not apply source tiling twice.
                // Missing original texture slots are documented, not replaced with invented maps.
                if(standard && (m.shader.name=="Standard" || m.shader.name=="Standard (Specular setup)")) {
                    foreach(string k in new[]{"_EMISSION","_SPECULARHIGHLIGHTS_OFF","_GLOSSYREFLECTIONS_OFF"}) {
                        if(Array.IndexOf(p.validKeywords,k)>=0)m.EnableKeyword(k); else m.DisableKeyword(k);
                    }
                    if(m.HasProperty("_EmissionColor") && Array.IndexOf(p.validKeywords,"_EMISSION")>=0) m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
                m.doubleSidedGI=p.doubleSidedGI; m.enableInstancing=p.instancing;
                if(p.renderQueue>=0)m.renderQueue=p.renderQueue;
            }
            m.name="Source305_"+i.ToString("D3")+"_"+d.name;
            string path=dir+"/material_"+i.ToString("D3")+".mat";
            output[i]=ParkStage320Assets.Store(m,path);
        }
        return output;
    }
}
#endif
