#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using ParkProject.Recovery35;

namespace ParkProject.EditorTools {
    // This creates inspection scenes, not a recovered game. No original gameplay scripts run.
    public static class ParkStage356SceneImporter {
        const string R="Assets/ParkProject/Recovery351";
        const string B="Assets/ParkProject/Recovery35/SceneBlueprints";
        const string O="Assets/ParkProject/Stage356_Generated";
        [Serializable] class Hierarchy { public int sceneIndex,totalGameObjects; public string sceneName; public HNode[] nodes; }
        [Serializable] class HNode { public string pathId,name,parentPathId,transformPathId,componentReferences; public bool activeSelf,rectTransform; public float[] localPosition,localRotation,localScale; public int componentCount; }
        [Serializable] class Bindings { public int sceneIndex; public BNode[] nodes; }
        [Serializable] class BNode { public string pathId,name; public int layer; public Comp[] components; }
        [Serializable] class Comp { public string id,mesh,meshStatus,staticRoot,skinnedMesh,rootBone; public int classId,firstSubmesh,submeshCount,lightmapIndex,direction,lightType,shadowType; public bool enabled,isTrigger,convex; public string[] materials,boneReferences; public float[] lightmapST,size,center,color,anchorMin,anchorMax,anchoredPosition,sizeDelta,pivot,localBoundsCenter,localBoundsExtents; public float radius,height,intensity,range,spotAngle,innerSpotAngle,shadowStrength,shadowBias,shadowNormalBias,shadowNearPlane; }
        [Serializable] class MeshManifest { public MeshRow[] meshes; }
        [Serializable] class MeshRow { public string key,name,file,skinFile; public int vertices,submeshes,boneCount; }
        [Serializable] class MaterialManifest { public MatRow[] materials; }
        [Serializable] class MatRow { public string key,name,shaderName; public FloatRow[] floats,ints; public ColorRow[] colors; public TexRow[] textures; public string[] validKeywords; public int renderQueue; public bool doubleSidedGI,instancing; }
        [Serializable] class FloatRow { public string key; public float value; }
        [Serializable] class ColorRow { public string key; public float[] value; }
        [Serializable] class TexRow { public string slot,key,file; public float[] scale,offset; }
        [Serializable] class BuildResult { public int sceneIndex,objects,meshRenderers,staticBatches,skinnedRenderers,primitiveColliders,meshColliders,lights,unresolvedRenderers,unresolvedSkin,unresolvedColliders,missingMaterialSlots; public int lightmapBindings,lightmapSkipped,lightmapAssets; public string scenePath; public List<string> warnings=new List<string>(); }
        [Serializable] class LightingRoot { public LightingScene[] scenes; }
        [Serializable] class LightingScene { public int sceneIndex; public LightMapRow[] maps; public RenderSettingsRow renderSettings; }
        [Serializable] class LightMapRow { public string colorFile,directionFile,shadowFile; }
        [Serializable] class RenderSettingsRow { public bool fog; public int fogMode,ambientMode; public float fogDensity,fogStart,fogEnd,ambientIntensity; public float[] fogColor,ambientSky,ambientEquator,ambientGround,subtractiveShadowColor; public string skyboxKey; }
        [Serializable] class TextureManifest { public TextureRow[] textures; }
        [Serializable] class TextureRow { public string key,file,alphaFile; }
        static Dictionary<string,TextureRow> textureRows;
        static LightingRoot lighting;
        static int currentMapCount;
        static Dictionary<string,MeshRow> meshRows;
        static Dictionary<string,MatRow> matRows;
        static Dictionary<string,Mesh> meshCache;
        static Dictionary<string,Material> matCache;
        static Material missing;
        static string Safe(string s)=>Regex.Replace(s??"",@"[^A-Za-z0-9_-]","_");
        static Vector2 V2(float[] a,Vector2 d)=>a!=null&&a.Length==2?new Vector2(a[0],a[1]):d;
        static Vector3 V3(float[] a,Vector3 d)=>a!=null&&a.Length==3?new Vector3(a[0],a[1],a[2]):d;
        static Quaternion Q(float[] a)=>a!=null&&a.Length==4?new Quaternion(a[0],a[1],a[2],a[3]):Quaternion.identity;
        static Color C(float[] a)=>a!=null&&a.Length==4?new Color(a[0],a[1],a[2],a[3]):Color.white;
        static T Read<T>(string p)=>JsonUtility.FromJson<T>(File.ReadAllText(p));
        // Stage37.1: entry points for other tools (same creation logic as the scene build, unchanged).
        public static Mesh EnsureMeshForTools(string key){if(meshRows==null)Prepare();return GetMesh(key);}
        public static Material EnsureMaterialForTools(string key){if(matRows==null)Prepare();if(string.IsNullOrEmpty(key)||!matRows.ContainsKey(key))return null;return GetMaterial(key,new BuildResult());}
        // Stage37.1: materials that must carry their original APK asset name (looked up by name at edit time, e.g. by UIEffect).
        public static readonly Dictionary<string,string> MaterialAliases=new Dictionary<string,string>{
            {"sharedassets0.assets:406","Assets/ParkProject/Stage356_Generated/Materials/UI-Effect-HSV.mat"},
            {"sharedassets0.assets:407","Assets/ParkProject/Stage356_Generated/Materials/UI-Effect-Shiny.mat"}};
        static void Prepare() {
            foreach(var p in new[]{O,O+"/Meshes",O+"/Materials",O+"/Scenes",O+"/Reports",O+"/NormalMaps",O+"/Lightmaps"})Directory.CreateDirectory(p);
            AssetDatabase.Refresh();
            lighting=Read<LightingRoot>("Assets/ParkProject/Recovery356/SceneLighting.json");textureRows=Read<TextureManifest>(R+"/TextureManifest.json").textures.ToDictionary(x=>x.key);
            meshRows=Read<MeshManifest>(R+"/MeshManifest.json").meshes.ToDictionary(x=>x.key);
            matRows=Read<MaterialManifest>(R+"/MaterialManifest.json").materials.ToDictionary(x=>x.key);
            meshCache=new Dictionary<string,Mesh>();matCache=new Dictionary<string,Material>();
            string miss=O+"/Materials/UNRESOLVED.mat";missing=AssetDatabase.LoadAssetAtPath<Material>(miss);
            if(!missing){missing=new Material(Shader.Find("Standard"));missing.name="UNRESOLVED original material";missing.color=Color.magenta;AssetDatabase.CreateAsset(missing,miss);}
        }
        [MenuItem("Park Project/Stage 35.6/Build PARK inspection scene")]
        public static void Park(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;Prepare();Build(3);AssetDatabase.SaveAssets();}
        [MenuItem("Park Project/Stage 35.6/Build ALL 12 inspection scenes")]
        public static void All(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;BuildAllBatch();}
        // Command line: -batchmode -quit -projectPath ... -executeMethod ParkProject.EditorTools.ParkStage356SceneImporter.BuildAllBatch
        public static void BuildAllBatch(){Prepare();try{for(int i=0;i<12;i++){if(!Application.isBatchMode)EditorUtility.DisplayProgressBar("Stage35.6", "Inspection scene "+i,i/12f);Build(i);}}finally{if(!Application.isBatchMode)EditorUtility.ClearProgressBar();AssetDatabase.SaveAssets();AssetDatabase.Refresh();}}
        static Vector3 Read3(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        static Vector2 Read2(BinaryReader r)=>new Vector2(r.ReadSingle(),r.ReadSingle());
        static Vector4 Read4(BinaryReader r)=>new Vector4(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        static Mesh ReadMesh(MeshRow row) {
            string path=O+"/Meshes/"+Safe(row.key)+".asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing)return existing;
            var m=new Mesh{name=row.name,indexFormat=IndexFormat.UInt32};
            using(var r=new BinaryReader(File.OpenRead(R+"/Meshes/"+row.file))){
                if(new string(r.ReadChars(4))!="PM35")throw new InvalidDataException("Bad mesh signature");
                int n=r.ReadInt32(),sub=r.ReadInt32(),flags=r.ReadInt32();if(n!=row.vertices||sub!=row.submeshes)throw new InvalidDataException("Mesh manifest mismatch");
                var vs=new Vector3[n];for(int i=0;i<n;i++)vs[i]=Read3(r);m.vertices=vs;
                if((flags&1)!=0){var a=new Vector3[n];for(int i=0;i<n;i++)a[i]=Read3(r);m.normals=a;}
                if((flags&2)!=0){var a=new Vector4[n];for(int i=0;i<n;i++)a[i]=Read4(r);m.tangents=a;}
                if((flags&4)!=0){var a=new Vector2[n];for(int i=0;i<n;i++)a[i]=Read2(r);m.uv=a;}
                if((flags&8)!=0){var a=new Vector2[n];for(int i=0;i<n;i++)a[i]=Read2(r);m.uv2=a;}
                m.subMeshCount=sub;for(int j=0;j<sub;j++){int cnt=r.ReadInt32();var ix=new int[cnt];for(int i=0;i<cnt;i++)ix[i]=r.ReadInt32();m.SetTriangles(ix,j,false);}
                if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Trailing mesh bytes");
                if(m.normals.Length!=n)m.RecalculateNormals();m.RecalculateBounds();
            }
            if(!string.IsNullOrEmpty(row.skinFile))using(var r=new BinaryReader(File.OpenRead(R+"/Meshes/"+row.skinFile))){
                if(new string(r.ReadChars(4))!="PS35")throw new InvalidDataException("Skin signature");int n=r.ReadInt32(),nb=r.ReadInt32();if(n!=m.vertexCount||nb!=row.boneCount)throw new InvalidDataException("Skin manifest mismatch");
                var bind=new Matrix4x4[nb];for(int i=0;i<nb;i++){var x=new Matrix4x4();for(int y=0;y<4;y++)for(int z=0;z<4;z++)x[y,z]=r.ReadSingle();bind[i]=x;}
                var bw=new BoneWeight[n];for(int i=0;i<n;i++){bw[i].boneIndex0=r.ReadInt32();bw[i].boneIndex1=r.ReadInt32();bw[i].boneIndex2=r.ReadInt32();bw[i].boneIndex3=r.ReadInt32();}for(int i=0;i<n;i++){bw[i].weight0=r.ReadSingle();bw[i].weight1=r.ReadSingle();bw[i].weight2=r.ReadSingle();bw[i].weight3=r.ReadSingle();}m.bindposes=bind;m.boneWeights=bw;
            }
            AssetDatabase.CreateAsset(m,path);return m;
        }
        static Mesh GetMesh(string k){if(string.IsNullOrEmpty(k)||!meshRows.ContainsKey(k))return null;if(!meshCache.TryGetValue(k,out var m)){m=ReadMesh(meshRows[k]);meshCache[k]=m;}return m;}
        // Unity player static batching stores the combined mesh in scene space when staticBatchRoot is null.
        // Reconstruct a compact per-renderer submesh slice, converting back to the original local transform.
        static Mesh Slice(Mesh source,Transform t,int first,int count,string assetName){
            string path=O+"/Meshes/"+assetName+".asset";var previous=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(previous)return previous;
            var p=source.vertices;var n=source.normals;var tang=source.tangents;var uv=source.uv;var uv2=source.uv2;var local=t.worldToLocalMatrix;var normal=t.localToWorldMatrix.transpose;
            var map=new Dictionary<int,int>();var vs=new List<Vector3>();var ns=new List<Vector3>();var ts=new List<Vector4>();var us=new List<Vector2>();var u2s=new List<Vector2>();var indices=new List<int[]>();
            for(int s=first;s<first+count;s++){var ix=source.GetTriangles(s);for(int j=0;j<ix.Length;j++){int orig=ix[j];if(!map.TryGetValue(orig,out int next)){next=vs.Count;map[orig]=next;vs.Add(local.MultiplyPoint3x4(p[orig]));if(n.Length==p.Length)ns.Add(normal.MultiplyVector(n[orig]).normalized);if(tang.Length==p.Length){Vector4 q=tang[orig];Vector3 v=local.MultiplyVector(new Vector3(q.x,q.y,q.z)).normalized;ts.Add(new Vector4(v.x,v.y,v.z,q.w*(t.localToWorldMatrix.determinant<0?-1:1)));}if(uv.Length==p.Length)us.Add(uv[orig]);if(uv2.Length==p.Length)u2s.Add(uv2[orig]);}ix[j]=next;}indices.Add(ix);}
            var m=new Mesh{name=source.name+" / source submeshes "+first+".."+(first+count-1),indexFormat=IndexFormat.UInt32};m.SetVertices(vs);if(ns.Count==vs.Count)m.SetNormals(ns);if(ts.Count==vs.Count)m.SetTangents(ts);if(us.Count==vs.Count)m.SetUVs(0,us);if(u2s.Count==vs.Count)m.SetUVs(1,u2s);m.subMeshCount=count;for(int i=0;i<count;i++)m.SetTriangles(indices[i],i,false);m.RecalculateBounds();if(ns.Count!=vs.Count)m.RecalculateNormals();AssetDatabase.CreateAsset(m,path);return m;
        }
        static Texture2D Texture(TexRow x){
            if(string.IsNullOrEmpty(x.file))return null;string path=R+"/Textures/"+x.file;
            if(textureRows.TryGetValue(x.key??"",out var tx)&&!string.IsNullOrEmpty(tx.alphaFile))path=R+"/"+tx.alphaFile;
            if(x.slot=="_BumpMap"||x.slot=="_DetailNormalMap"){
                string np=O+"/NormalMaps/"+x.file; if(!File.Exists(np)){File.Copy(path,np);AssetDatabase.ImportAsset(np,ImportAssetOptions.ForceSynchronousImport);}
                var importer=AssetImporter.GetAtPath(np) as TextureImporter;if(importer!=null&&importer.textureType!=TextureImporterType.NormalMap){importer.textureType=TextureImporterType.NormalMap;importer.SaveAndReimport();}path=np;
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        static Material GetMaterial(string key,BuildResult report){
            if(string.IsNullOrEmpty(key)||!matRows.TryGetValue(key,out var row)){report.missingMaterialSlots++;return missing;}
            if(matCache.TryGetValue(key,out var hit))return hit;
            string p=O+"/Materials/"+Safe(key)+".mat";if(MaterialAliases.TryGetValue(key,out var alias))p=alias;var material=AssetDatabase.LoadAssetAtPath<Material>(p);if(material){matCache[key]=material;return material;}
            string original=row.shaderName??"";string candidate=ParkStage370MaterialPolicy.Candidate(original);
            Shader shader=Shader.Find(candidate);if(!shader){report.warnings.Add("Unavailable shader: "+row.key+" "+candidate);shader=Shader.Find("Standard");}
            if(!shader)throw new InvalidDataException("No fallback Standard shader");
            material=new Material(shader){name=row.name+(shader.name==original?" [source shader name]":" [source properties; shader approximation]")};
            foreach(var x in row.floats??Array.Empty<FloatRow>())if(material.HasProperty(x.key))material.SetFloat(x.key,x.value);
            foreach(var x in row.ints??Array.Empty<FloatRow>())if(material.HasProperty(x.key))material.SetInt(x.key,(int)x.value);
            foreach(var x in row.colors??Array.Empty<ColorRow>())if(material.HasProperty(x.key)&&x.value?.Length==4)material.SetColor(x.key,C(x.value));
            var mode=(row.floats??Array.Empty<FloatRow>()).FirstOrDefault(x=>x.key=="_Mode");if(mode!=null)ParkStage370MaterialPolicy.ApplyStandardMode(material,original,(int)mode.value);
            if(material.HasProperty("_UseTint"))material.SetFloat("_UseTint",original=="EG/Diffuse"||original=="EG/Cutout"?0:1);
            if(material.HasProperty("_UseCutout"))material.SetFloat("_UseCutout",original=="EG/Cutout"?1:0);
            foreach(var x in row.textures??Array.Empty<TexRow>())if(material.HasProperty(x.slot)){
                var tex=Texture(x);if(tex){material.SetTexture(x.slot,tex);material.SetTextureScale(x.slot,V2(x.scale,Vector2.one));material.SetTextureOffset(x.slot,V2(x.offset,Vector2.zero));if(x.slot=="_BumpMap"){material.EnableKeyword("_NORMALMAP");if(material.HasProperty("_HasBump"))material.SetFloat("_HasBump",1);}if(x.slot=="_GlossMap"&&material.HasProperty("_HasGlossMap"))material.SetFloat("_HasGlossMap",1);}
            }
            foreach(var kw in row.validKeywords??Array.Empty<string>())material.EnableKeyword(kw);
            if(row.renderQueue>=0&&row.renderQueue<=5000)material.renderQueue=row.renderQueue;material.doubleSidedGI=row.doubleSidedGI;material.enableInstancing=row.instancing;
            // Stage37.1: shaders restored from the APK get exactly the APK values (original XYZ _BumpMap texels, no extra keywords).
            if(ParkStage371OriginalShaders.IsRestored(original)&&shader.name==original)ParkStage371OriginalShaders.ApplyApkValues(material,shader,Safe(row.key));
            if(MaterialAliases.ContainsKey(key))material.name=row.name;AssetDatabase.CreateAsset(material,p);matCache[key]=material;return material;
        }
        static Material[] Materials(Comp c,BuildResult report){return (c.materials??Array.Empty<string>()).Select(x=>GetMaterial(x,report)).ToArray();}
        static string TailId(string r){if(string.IsNullOrEmpty(r))return "";return r.Substring(r.LastIndexOf(':')+1);}
        // Original atlas pixels are decoded to PNG; the source mobile HDR encoding is not verified.
        static Texture2D LoadLightmap(string file){
            if(string.IsNullOrEmpty(file))return null;
            string original=R+"/Textures/"+file; string path=O+"/Lightmaps/"+file;
            if(!File.Exists(path)){File.Copy(original,path);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);}
            var ti=AssetImporter.GetAtPath(path) as TextureImporter;
            if(ti!=null && (ti.sRGBTexture || ti.textureCompression!=TextureImporterCompression.Uncompressed || ti.mipmapEnabled)){
                ti.sRGBTexture=false;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.mipmapEnabled=false;ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        static void ApplySceneLighting(int index,BuildResult result){
            var entry=lighting.scenes.Single(x=>x.sceneIndex==index); var p=entry.renderSettings;
            RenderSettings.fog=p.fog;RenderSettings.fogMode=(FogMode)p.fogMode;RenderSettings.fogColor=C(p.fogColor);
            RenderSettings.fogDensity=Mathf.Max(0,p.fogDensity);RenderSettings.fogStartDistance=p.fogStart;RenderSettings.fogEndDistance=p.fogEnd;
            if(p.ambientMode==0||p.ambientMode==1||p.ambientMode==3||p.ambientMode==4)RenderSettings.ambientMode=(AmbientMode)p.ambientMode;
            RenderSettings.ambientSkyColor=C(p.ambientSky);RenderSettings.ambientEquatorColor=C(p.ambientEquator);RenderSettings.ambientGroundColor=C(p.ambientGround);RenderSettings.ambientIntensity=Mathf.Max(0,p.ambientIntensity);RenderSettings.subtractiveShadowColor=C(p.subtractiveShadowColor);
            if(!string.IsNullOrEmpty(p.skyboxKey)&&matRows.ContainsKey(p.skyboxKey))RenderSettings.skybox=GetMaterial(p.skyboxKey,result);else RenderSettings.skybox=null;
            var maps=entry.maps??Array.Empty<LightMapRow>(); var decoded=new LightmapData[maps.Length];bool directional=false;
            for(int i=0;i<maps.Length;i++){
                var x=maps[i];var color=LoadLightmap(x.colorFile);var dir=LoadLightmap(x.directionFile);var shadow=LoadLightmap(x.shadowFile);
                decoded[i]=new LightmapData{lightmapColor=color,lightmapDir=dir,shadowMask=shadow};directional|=dir!=null;if(color)result.lightmapAssets++;
            }
            LightmapSettings.lightmapsMode=directional?LightmapsMode.CombinedDirectional:LightmapsMode.NonDirectional;
            LightmapSettings.lightmaps=decoded;currentMapCount=maps.Length;
        }
        static void BindLightmap(Renderer renderer,Mesh mesh,Comp c,BuildResult result){
            if(c.lightmapIndex<0 || c.lightmapIndex>=currentMapCount)return;
            if(!mesh || mesh.uv2.Length!=mesh.vertexCount || !LightmapSettings.lightmaps[c.lightmapIndex].lightmapColor){result.lightmapSkipped++;return;}
            // Player static batching may bake the scale/offset into UV2. Inspect in Unity before treating as exact.
            if(c.submeshCount==0 && (c.lightmapST==null||c.lightmapST.Length!=4)){result.lightmapSkipped++;return;}
            renderer.lightmapIndex=c.lightmapIndex;
            renderer.lightmapScaleOffset=c.submeshCount>0?new Vector4(1,1,0,0):new Vector4(c.lightmapST[0],c.lightmapST[1],c.lightmapST[2],c.lightmapST[3]);result.lightmapBindings++;
        }
        static void Build(int index){
            var files=Directory.GetFiles(B,"Scene_"+index.ToString("00")+"_*.json");if(files.Length!=1)throw new IOException("Hierarchy missing");var h=Read<Hierarchy>(files[0]);var b=Read<Bindings>(R+"/Bindings/Bindings_"+index.ToString("00")+".json");var refs=b.nodes.ToDictionary(x=>x.pathId);if(h.nodes.Length!=h.totalGameObjects||h.nodes.Length!=refs.Count)throw new InvalidDataException("Object count mismatch");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var result=new BuildResult{sceneIndex=index,objects=h.nodes.Length};var gos=new Dictionary<string,GameObject>();var transforms=new Dictionary<string,Transform>();ApplySceneLighting(index,result);
            foreach(var n in h.nodes){var go=n.rectTransform?new GameObject(n.name,typeof(RectTransform)):new GameObject(n.name);go.SetActive(false);go.layer=Mathf.Clamp(refs[n.pathId].layer,0,31);gos.Add(n.pathId,go);transforms.Add(n.transformPathId,go.transform);var sr=go.AddComponent<Stage35SourceReference>();sr.sceneIndex=index;sr.sceneName=h.sceneName;sr.originalGameObjectPathId=n.pathId;sr.originalTransformPathId=n.transformPathId;sr.originalComponentReferences=n.componentReferences;sr.originalComponentCount=n.componentCount;sr.originalActiveSelf=n.activeSelf;sr.originalRectTransform=n.rectTransform;}
            foreach(var n in h.nodes){var go=gos[n.pathId];if(n.parentPathId!="0"&&!string.IsNullOrEmpty(n.parentPathId))go.transform.SetParent(gos[n.parentPathId].transform,false);go.transform.localPosition=V3(n.localPosition,Vector3.zero);go.transform.localRotation=Q(n.localRotation);go.transform.localScale=V3(n.localScale,Vector3.one);if(go.transform is RectTransform rt){var c=refs[n.pathId].components.FirstOrDefault(x=>x.classId==224);if(c!=null){rt.anchorMin=V2(c.anchorMin,Vector2.zero);rt.anchorMax=V2(c.anchorMax,Vector2.one);rt.pivot=V2(c.pivot,new Vector2(.5f,.5f));rt.sizeDelta=V2(c.sizeDelta,Vector2.zero);rt.anchoredPosition=V2(c.anchoredPosition,Vector2.zero);}}}
            foreach(var n in b.nodes){var go=gos[n.pathId];var cs=n.components;var mf=cs.FirstOrDefault(x=>x.classId==33);var mr=cs.FirstOrDefault(x=>x.classId==23);
                if(mr!=null){var m=mf!=null?GetMesh(mf.mesh):null;if(m){if(mr.submeshCount>0){if(Mathf.Abs(go.transform.localToWorldMatrix.determinant)<1e-15f||mr.firstSubmesh+mr.submeshCount>m.subMeshCount||!string.IsNullOrEmpty(mr.staticRoot)||!meshRows[mf.mesh].name.StartsWith("Combined Mesh (root: scene)")){m=null;}else{m=Slice(m,go.transform,mr.firstSubmesh,mr.submeshCount,"scene"+index+"_go"+Safe(n.pathId));result.staticBatches++;}}if(m){go.AddComponent<MeshFilter>().sharedMesh=m;var r=go.AddComponent<MeshRenderer>();r.sharedMaterials=Materials(mr,result);r.enabled=mr.enabled;BindLightmap(r,m,mr,result);result.meshRenderers++;}}if(!m){result.unresolvedRenderers++;result.warnings.Add("MeshRenderer "+n.pathId+" has no verified mesh/batch slice");}}
                foreach(var c in cs){if(c.classId==137){var m=GetMesh(c.skinnedMesh);if(m&&c.boneReferences!=null&&c.boneReferences.Length==m.bindposes.Length&&c.boneReferences.All(x=>transforms.ContainsKey(TailId(x)))){var r=go.AddComponent<SkinnedMeshRenderer>();r.sharedMesh=m;r.bones=c.boneReferences.Select(x=>transforms[TailId(x)]).ToArray();if(transforms.TryGetValue(TailId(c.rootBone),out var root))r.rootBone=root;r.localBounds=new Bounds(V3(c.localBoundsCenter,Vector3.zero),2*V3(c.localBoundsExtents,Vector3.one));r.sharedMaterials=Materials(c,result);r.enabled=c.enabled;BindLightmap(r,m,c,result);result.skinnedRenderers++;}else{result.unresolvedSkin++;result.warnings.Add("SkinnedRenderer "+n.pathId+" has missing original bones");}}
                    else if(c.classId==65&&c.size?.Length==3&&c.center?.Length==3&&c.size.All(x=>x>=0)){var x=go.AddComponent<BoxCollider>();x.size=V3(c.size,Vector3.one);x.center=V3(c.center,Vector3.zero);x.isTrigger=c.isTrigger;x.enabled=c.enabled;result.primitiveColliders++;}
                    else if(c.classId==135&&c.radius>=0&&c.center?.Length==3){var x=go.AddComponent<SphereCollider>();x.radius=c.radius;x.center=V3(c.center,Vector3.zero);x.isTrigger=c.isTrigger;x.enabled=c.enabled;result.primitiveColliders++;}
                    else if(c.classId==136&&c.radius>=0&&c.height>=0&&c.direction>=0&&c.direction<=2&&c.center?.Length==3){var x=go.AddComponent<CapsuleCollider>();x.radius=c.radius;x.height=c.height;x.direction=c.direction;x.center=V3(c.center,Vector3.zero);x.isTrigger=c.isTrigger;x.enabled=c.enabled;result.primitiveColliders++;}
                    else if(c.classId==64){var m=GetMesh(c.mesh);if(m&&(!c.isTrigger||c.convex)){var x=go.AddComponent<MeshCollider>();x.sharedMesh=m;x.convex=c.convex;x.isTrigger=c.isTrigger;x.enabled=c.enabled;result.meshColliders++;}else result.unresolvedColliders++;}
                    else if(c.classId==108&&c.color?.Length==4&&c.lightType>=0&&c.lightType<=4&&c.range>=0&&c.intensity>=0){var l=go.AddComponent<Light>();l.type=(LightType)c.lightType;l.color=C(c.color);l.intensity=c.intensity;l.range=c.range;if(l.type==LightType.Spot){l.spotAngle=Mathf.Clamp(c.spotAngle,1,179);l.innerSpotAngle=Mathf.Clamp(c.innerSpotAngle,0,l.spotAngle);}if(c.shadowType>=0&&c.shadowType<=2)l.shadows=(LightShadows)c.shadowType;l.shadowStrength=Mathf.Clamp01(c.shadowStrength);l.shadowBias=Mathf.Clamp(c.shadowBias,0,2);l.shadowNormalBias=Mathf.Clamp(c.shadowNormalBias,0,3);l.shadowNearPlane=Mathf.Max(.01f,c.shadowNearPlane);l.enabled=c.enabled;result.lights++;}
                }
            }
            foreach(var n in h.nodes)gos[n.pathId].SetActive(n.activeSelf);
            string path=O+"/Scenes/"+index.ToString("00")+"_"+Safe(h.sceneName)+"_Inspection.unity";if(!EditorSceneManager.SaveScene(scene,path))throw new IOException("Scene save failed: "+path);result.scenePath=path;File.WriteAllText(O+"/Reports/"+index.ToString("00")+"_ImportReport.json",JsonUtility.ToJson(result,true));Debug.Log("Stage35.6 "+h.sceneName+" objects="+result.objects+" meshes="+result.meshRenderers+" unresolved="+result.unresolvedRenderers+" skin="+result.skinnedRenderers+"; no gameplay restored; lighting preview only");
        }
    }
}
#endif
