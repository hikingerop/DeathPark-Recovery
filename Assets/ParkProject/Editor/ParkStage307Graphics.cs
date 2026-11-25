#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Source-informed graphics laboratory. New assets only, preserving previous variants.
public static class ParkStage307Graphics {
    const string Base = "Assets/ParkProject";
    const string Dir = Base + "/Generated/Graphics307";
    [Serializable] public class Config { public SkyFace[] sky; public MapLink[] maps; public float exposure, rotation; public float[] tint; public string lightmap; }
    [Serializable] public class SkyFace { public string slot, path; public long pathId; }
    [Serializable] public class MapLink { public int index; public string slot, path, usage, keyword; public long pathId; }
    public static Config Load() {
        var c=JsonUtility.FromJson<Config>(File.ReadAllText(Base+"/Metadata/stage307_graphics.json"));
        if(c==null || c.sky==null || c.sky.Length!=6 || c.maps==null || c.maps.Length!=24 || c.tint==null || c.tint.Length!=4) throw new InvalidDataException("Stage307 graphics descriptor mismatch");
        Directory.CreateDirectory(Dir); AssetDatabase.Refresh(); return c;
    }
    static Texture2D ImportTexture(string path,string usage) {
        if(!path.StartsWith(Base+"/Textures/Stage307/",StringComparison.Ordinal)) throw new InvalidDataException("Unexpected Stage307 path");
        var ti=AssetImporter.GetAtPath(path) as TextureImporter;
        if(ti==null) throw new FileNotFoundException("Missing texture importer",path);
        ti.textureType=usage=="normal"?TextureImporterType.NormalMap:TextureImporterType.Default;
        ti.sRGBTexture=usage=="sky" || usage=="emission" || usage=="spec";
        ti.alphaSource=TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency=false;
        ti.convertToNormalmap=false;
        ti.textureCompression=TextureImporterCompression.Uncompressed;
        ti.npotScale=TextureImporterNPOTScale.None;
        ti.maxTextureSize=2048;
        ti.mipmapEnabled=true;
        ti.filterMode=FilterMode.Bilinear;
        ti.wrapMode=usage=="sky"?TextureWrapMode.Clamp:TextureWrapMode.Repeat;
        ti.SaveAndReimport();
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(tex==null)throw new InvalidDataException("Texture import failed: "+path);
        return tex;
    }
    static float GetFloat(ParkStage305Materials.Profile p,string name,float fallback) {
        if(p.floats!=null)foreach(var v in p.floats)if(v.key==name)return v.value; return fallback;
    }
    static Color GetColor(ParkStage305Materials.Profile p,string name,Color fallback) {
        if(p.colors!=null)foreach(var v in p.colors)if(v.key==name && v.value!=null && v.value.Length==4)return new Color(v.value[0],v.value[1],v.value[2],v.value[3]); return fallback;
    }
    public static Material[] BuildMaterials(Material[] baseline, ParkProjectUnityStage304Builder.Descriptor desc, Config c) {
        var profiles=JsonUtility.FromJson<ParkStage305Materials.ProfileSet>(File.ReadAllText(Base+"/Metadata/stage305_material_profiles.json"));
        var byIndex=new Dictionary<int,ParkStage305Materials.Profile>();foreach(var p in profiles.materials)byIndex.Add(p.index,p);
        var result=new Material[baseline.Length]; var cache=new Dictionary<string,Texture2D>();
        foreach(var link in c.maps)if(!cache.ContainsKey(link.path))cache.Add(link.path,ImportTexture(link.path,link.usage));
        var diffuse=Shader.Find("ParkProject/Stage307/SourceInformedDiffuse");if(diffuse==null)throw new InvalidOperationException("Stage307 shader missing");
        int adjusted=0, linked=0;
        for(int i=0;i<result.Length;i++) {
            var mat=new Material(baseline[i]); var d=desc.materials[i];
            if(byIndex.TryGetValue(i,out var p)) {
                bool tint=p.sourceShader=="Mobile/DiffuseX" || p.sourceShader=="EG/Diffuse Color";
                bool plain=p.sourceShader=="Mobile/Diffuse" || p.sourceShader=="EG/Diffuse" || p.sourceShader=="EG/Cutout";
                if((tint || plain) && d.alphaMode!="BLEND" && d.normalImageIndex<0) {
                    var main=mat.GetTexture("_MainTex"); mat.shader=diffuse; mat.SetTexture("_MainTex",main);
                    mat.SetTextureScale("_MainTex",Vector2.one); mat.SetTextureOffset("_MainTex",Vector2.zero);
                    mat.SetFloat("_UseTint",tint?1:0); mat.SetColor("_Color",tint?GetColor(p,"_Color",new Color(.5f,.5f,.5f,1)):Color.white);
                    // Preserve the GLB's mask where it differs from the original shader family; this is a compatibility decision.
                    bool cut=p.sourceShader=="EG/Cutout" || d.alphaMode=="MASK";
                    mat.SetFloat("_UseCutout",cut?1:0); mat.SetFloat("_Cutoff",GetFloat(p,"_Cutoff",d.alphaCutoff));
                    mat.SetFloat("_Cull",d.doubleSided?0:2); mat.SetOverrideTag("RenderType",cut?"TransparentCutout":"Opaque");
                    mat.renderQueue=p.renderQueue>=0?p.renderQueue:(cut?2450:2000); adjusted++;
                }
                foreach(var link in c.maps) {
                    if(link.index!=i)continue;
                    if(!mat.HasProperty(link.slot)) throw new InvalidDataException("Shader lacks source map slot: "+i+" "+link.slot);
                    mat.SetTexture(link.slot,cache[link.path]); mat.SetTextureScale(link.slot,Vector2.one); mat.SetTextureOffset(link.slot,Vector2.zero);
                    mat.EnableKeyword(link.keyword); linked++;
                }
            }
            mat.name="Graphics307_"+i.ToString("D3");string path=Dir+"/material_"+i.ToString("D3")+".mat";
            result[i]=ParkStage320Assets.Store(mat,path);
        }
        if(linked!=24)throw new InvalidDataException("Stage307 texture link count mismatch: "+linked);
        Debug.Log("Stage307: "+adjusted+" source-informed diffuse material variants and "+linked+" map links.");return result;
    }
    public static void ApplySky(Config c) {
        var shader=Shader.Find("Skybox/6 Sided");if(shader==null)throw new InvalidOperationException("Built-in six-sided skybox missing");
        var sky=new Material(shader){name="Stage307_SkyMidnight"};var slots=new HashSet<string>();
        foreach(var f in c.sky) { if(!slots.Add(f.slot)||!sky.HasProperty(f.slot))throw new InvalidDataException("Invalid sky slot: "+f.slot);sky.SetTexture(f.slot,ImportTexture(f.path,"sky")); }
        sky.SetFloat("_Exposure",c.exposure);sky.SetFloat("_Rotation",c.rotation);sky.SetColor("_Tint",new Color(c.tint[0],c.tint[1],c.tint[2],c.tint[3]));
        string path=Dir+"/SkyMidnight.mat";sky=ParkStage320Assets.Store(sky,path);
        RenderSettings.skybox=sky;var cam=Camera.main;if(cam==null)throw new InvalidOperationException("Stage307 camera missing");cam.clearFlags=CameraClearFlags.Skybox;
        // Keep the previous ambient / fog values; skybox display alone does not prove original ambient probe fidelity.
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        if(!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene()))throw new IOException("Stage307 scene save failed");
    }
}
#endif
