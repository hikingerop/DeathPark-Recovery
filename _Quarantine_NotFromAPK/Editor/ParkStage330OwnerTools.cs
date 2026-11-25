#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Source ownership is evidence only. Main rendering remains batched and unmodified.
// The extraction tool creates independent editable prefabs on demand, without touching the playable scene.
public sealed class ParkStage330OwnerTools : EditorWindow {
    const string Base="Assets/ParkProject";
    const string Reference=Base+"/Scenes/Stage31_4_SourceReference.unity";
    const string Output=Base+"/Generated/SourceObjects330";
    [Serializable] public class Owner { public int renderer,gameObject,transform,lightmapIndex,triangles;public bool staticBatch,active; }
    [Serializable] class Catalog { public Owner[] owners; }
    [Serializable] class Report { public int total,matched,ambiguous,unmatched,uniqueOwners,renderers;public string note; }
    sealed class Part {public MeshFilter mf;public MeshRenderer mr;public int sub;public int[] owners;public bool baked;}
    int ownerId; Vector2 scroll; string status="Generate Stage 33.0, open its playable scene, select a merged mesh or enter a source renderer ID.";
    [MenuItem("Park Project/Stage 33.0/Source Object Tools")]
    public static void Open(){GetWindow<ParkStage330OwnerTools>("Source object tools");}
    static Catalog ReadCatalog(){var c=JsonUtility.FromJson<Catalog>(File.ReadAllText(Base+"/Metadata/stage330_renderer_owners.json"));if(c==null||c.owners==null)throw new InvalidDataException("Missing ownership catalog");return c;}
    static Dictionary<(int,int),int[]> ReadOwners(){
        var map=new Dictionary<(int,int),int[]>();using(var r=new BinaryReader(File.OpenRead(Base+"/Source/stage330_triangle_owners.bytes"))){
            if(r.ReadUInt32()!=0x30333350u)throw new InvalidDataException("P330 magic");int count=r.ReadInt32();if(count<=0||count>200)throw new InvalidDataException("P330 records");
            for(int n=0;n<count;n++){int m=r.ReadInt32(),p=r.ReadInt32(),len=r.ReadInt32();if(m<0||p<0||len<0||len>270360)throw new InvalidDataException("P330 dimensions");var a=new int[len];for(int i=0;i<len;i++)a[i]=r.ReadInt32();map.Add((m,p),a);}
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("P330 trailing data");}
        return map;
    }
    static Dictionary<(int,int),HashSet<int>> ReadPatch(){
        var map=new Dictionary<(int,int),HashSet<int>>();using(var r=new BinaryReader(File.OpenRead(Base+"/Source/stage309_uv2_patch.bytes"))){
            if(r.ReadUInt32()!=0x39303350u||r.ReadInt32()!=97)throw new InvalidDataException("P309 header");
            for(int n=0;n<97;n++){int m=r.ReadInt32(),p=r.ReadInt32(),nv=r.ReadInt32(),nt=r.ReadInt32();if(nv<0||nt<0)throw new InvalidDataException("P309 dimensions");r.BaseStream.Seek(8L*nv,SeekOrigin.Current);var a=new HashSet<int>();for(int i=0;i<nt;i++)if(!a.Add(r.ReadInt32()))throw new InvalidDataException("Duplicate P309 index");if(m!=77)map.Add((m,p),a);}
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("P309 trailing data");}
        return map;
    }
    static byte[] ReadSourceBin(ParkProjectUnityStage304Builder.Descriptor d){
        byte[] raw=File.ReadAllBytes(Base+"/Source/Level3_Recovered_Geometry.glb");
        using(var h=System.Security.Cryptography.SHA256.Create())if(!string.Equals(BitConverter.ToString(h.ComputeHash(raw)).Replace("-",""),d.sourceGLBSHA256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Source GLB hash mismatch");
        int json=BitConverter.ToInt32(raw,12),size=BitConverter.ToInt32(raw,20+json);if(size!=raw.Length-28-json)throw new InvalidDataException("Source BIN length");var bin=new byte[size];Buffer.BlockCopy(raw,28+json,bin,0,size);return bin;
    }
    static int Offset(ParkProjectUnityStage304Builder.Descriptor d,int id){var a=d.accessors[id];return checked(d.bufferViews[a.bufferView].byteOffset+a.byteOffset);}
    static void VerifyTriangleOrder(ParkProjectUnityStage304Builder.Descriptor d,byte[] bin,ParkProjectUnityStage304Builder.Primitive p,Mesh mesh,int sub,int[] sourceOrdinals){
        var ix=mesh.GetTriangles(sub);var pos=mesh.vertices;var uv=mesh.uv;int ioff=Offset(d,p.indicesAccessor),poff=Offset(d,p.positionAccessor),uoff=p.uvAccessor>=0?Offset(d,p.uvAccessor):-1;
        for(int t=0;t<sourceOrdinals.Length;t++)for(int c=0;c<3;c++){
            int original=checked((int)BitConverter.ToUInt32(bin,ioff+4*(3*sourceOrdinals[t]+(c==0?0:3-c))));int v=ix[3*t+c];int at=poff+12*original;
            var expected=new Vector3(BitConverter.ToSingle(bin,at),BitConverter.ToSingle(bin,at+4),-BitConverter.ToSingle(bin,at+8));
            var tex=uoff<0?Vector2.zero:new Vector2(BitConverter.ToSingle(bin,uoff+8*original),1f-BitConverter.ToSingle(bin,uoff+8*original+4));
            if((pos[v]-expected).sqrMagnitude>1e-12f||(uv[v]-tex).sqrMagnitude>1e-12f)throw new InvalidDataException("Triangle positions or UV order differ from source GLB: "+mesh.name+" / "+sub+" / "+t);
        }
    }
    static List<Part> Parts(){
        var group=GameObject.Find("Geometry_RenderFixed");var binding=UnityEngine.Object.FindFirstObjectByType<ParkStage306Lightmap>();if(group==null||binding==null)throw new InvalidOperationException("Open generated Stage 32.0 or 33.0 playable scene first");
        var d=JsonUtility.FromJson<ParkProjectUnityStage304Builder.Descriptor>(File.ReadAllText(Base+"/Metadata/glb_unity_import_descriptor.json"));var bin=ReadSourceBin(d);var map=ReadOwners();var patch=ReadPatch();var result=new List<Part>();var bound=new HashSet<MeshRenderer>(binding.bakedRenderers);
        foreach(var n in d.nodes){if(n.meshIndex<0)continue;var root=group.transform.Find(n.name);if(root==null)throw new InvalidDataException("Missing node "+n.name);
            var all=root.GetComponentsInChildren<MeshFilter>(true);foreach(var mf in all){var mr=mf.GetComponent<MeshRenderer>();if(mr==null||mf.sharedMesh==null)throw new InvalidDataException("Missing mesh renderer");bool baked=bound.Contains(mr);
                for(int p=0;p<d.meshes[n.meshIndex].primitives.Length;p++){var ids=map[(n.meshIndex,p)];patch.TryGetValue((n.meshIndex,p),out var set);
                    var selected=new List<int>();var ordinals=new List<int>();for(int i=0;i<ids.Length;i++){bool isBaked=set!=null&&set.Contains(i);if(isBaked==baked){selected.Add(ids[i]);ordinals.Add(i);}}
                    if(mf.sharedMesh.subMeshCount!=d.meshes[n.meshIndex].primitives.Length||mf.sharedMesh.GetIndexCount(p)!=3L*selected.Count)throw new InvalidDataException("Ownership/mesh triangle order mismatch "+mf.name+"/"+p);
                    VerifyTriangleOrder(d,bin,d.meshes[n.meshIndex].primitives[p],mf.sharedMesh,p,ordinals.ToArray());
                    result.Add(new Part{mf=mf,mr=mr,sub=p,owners=selected.ToArray(),baked=baked});
                }
            }
        }
        return result;
    }
    [MenuItem("Park Project/Stage 33.0/Validate Active Scene Ownership")]
    public static void ValidateActiveScene(){
        var c=ReadCatalog();var expected=c.owners.ToDictionary(x=>x.renderer,x=>x.triangles);var actual=new Dictionary<int,int>();var parts=Parts();var report=new Report{renderers=parts.Select(x=>x.mr).Distinct().Count()};
        foreach(var p in parts)foreach(int id in p.owners){report.total++;if(id>0){report.matched++;actual.TryGetValue(id,out int k);actual[id]=k+1;}else if(id<0)report.ambiguous++;else report.unmatched++;}
        if(report.total!=270360||actual.Count!=expected.Count||actual.Any(x=>!expected.TryGetValue(x.Key,out int v)||v!=x.Value))throw new InvalidDataException("Ownership inventory mismatch");report.uniqueOwners=actual.Count;report.note="Triangle positions, UV0, winding order and owner counts checked in generated scene; not a visual test.";Directory.CreateDirectory("Validation");File.WriteAllText("Validation/Stage330_EditorAudit.json",JsonUtility.ToJson(report,true));Debug.Log("Stage330 ownership audit: "+JsonUtility.ToJson(report));
    }
    void OnGUI(){
        EditorGUILayout.HelpBox("Extracted prefabs retain world-space vertices, material slots and UV channels. The original scene stays unchanged. Lightmap indexes are scene-specific and are not assigned to prefabs.",MessageType.Info);
        ownerId=EditorGUILayout.IntField("Source MeshRenderer ID",ownerId);
        if(GUILayout.Button("Inspect selected render object"))Run(()=>{var go=Selection.activeGameObject;if(go==null)throw new InvalidOperationException("Select a render object");var parts=Parts().Where(x=>x.mf.gameObject==go||x.mf.transform.IsChildOf(go.transform)).ToArray();var ids=parts.SelectMany(x=>x.owners).ToArray();var grouped=ids.Where(x=>x>0).GroupBy(x=>x).OrderByDescending(x=>x.Count()).ToArray();status=$"Triangles: {ids.Length}; unique owners: {grouped.Length}; ambiguous: {ids.Count(x=>x<0)}; unmatched: {ids.Count(x=>x==0)}\n"+string.Join("\n",grouped.Select(x=>$"{x.Key}: {x.Count()} triangles"));});
        if(GUILayout.Button("Find original transform in reference scene"))Run(()=>{var row=ReadCatalog().owners.Single(x=>x.renderer==ownerId);var scene=SceneManager.GetSceneByPath(Reference);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(Reference,OpenSceneMode.Additive);var tr=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(x=>x.name.StartsWith("Source_"+row.transform+"_GO_"+row.gameObject,StringComparison.Ordinal));Selection.activeGameObject=tr.gameObject;EditorGUIUtility.PingObject(tr.gameObject);status=$"Renderer {row.renderer}, GameObject {row.gameObject}, Transform {row.transform}";});
        if(GUILayout.Button("Extract editable prefab (does not alter map)"))Run(()=>Extract(ownerId));
        scroll=EditorGUILayout.BeginScrollView(scroll);EditorGUILayout.SelectableLabel(status,EditorStyles.wordWrappedLabel,GUILayout.ExpandHeight(true));EditorGUILayout.EndScrollView();
    }
    void Run(Action a){try{a();}catch(Exception e){status=e.Message;Debug.LogException(e);}}
    static T[] Select<T>(T[] src,List<int> used){var result=new T[used.Count];for(int i=0;i<used.Count;i++)result[i]=src[used[i]];return result;}
    void Extract(int id){
        var row=ReadCatalog().owners.Single(x=>x.renderer==id);var parts=Parts().Where(x=>Array.IndexOf(x.owners,id)>=0).ToArray();if(parts.Sum(x=>x.owners.Count(v=>v==id))!=row.triangles)throw new InvalidDataException("Extraction count mismatch");
        // Exact matched triangles are from identity merged nodes, never animated/transformed GLB nodes.
        foreach(var p in parts){var m=p.mf.transform.localToWorldMatrix;for(int i=0;i<16;i++)if(Mathf.Abs(m[i]-Matrix4x4.identity[i])>1e-5f)throw new InvalidDataException("Nonidentity geometry; extraction aborted");}
        string dir=Output+"/Renderer_"+id;Directory.CreateDirectory(dir);AssetDatabase.Refresh();var root=new GameObject("SourceRenderer_"+id+"_GO_"+row.gameObject);try{
            int k=0;foreach(var p in parts){var src=p.mf.sharedMesh;var original=src.GetTriangles(p.sub);var used=new List<int>();var remap=new Dictionary<int,int>();var ix=new List<int>();for(int t=0;t<p.owners.Length;t++){if(p.owners[t]!=id)continue;for(int j=0;j<3;j++){int v=original[3*t+j];if(!remap.TryGetValue(v,out int q)){q=used.Count;used.Add(v);remap.Add(v,q);}ix.Add(q);}}
                var mesh=new Mesh{name="SourceRenderer_"+id+"_Part_"+k,indexFormat=used.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};mesh.vertices=Select(src.vertices,used);mesh.normals=Select(src.normals,used);mesh.tangents=Select(src.tangents,used);mesh.uv=Select(src.uv,used);if(src.uv2.Length==src.vertexCount)mesh.uv2=Select(src.uv2,used);mesh.SetTriangles(ix,0);mesh.RecalculateBounds();mesh=ParkStage320Assets.Store(mesh,dir+"/part_"+k+".asset");
                var go=new GameObject("Part_"+k+(p.baked?"_UV2":"_Fallback"));go.transform.SetParent(root.transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=p.mr.sharedMaterials[p.sub];mr.shadowCastingMode=p.mr.shadowCastingMode;mr.receiveShadows=p.mr.receiveShadows;mr.lightmapIndex=-1;k++;
            }
            string path=dir+"/SourceRenderer_"+id+".prefab";var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);if(prefab==null)throw new IOException("Prefab save failed");AssetDatabase.SaveAssets();Selection.activeObject=prefab;EditorGUIUtility.PingObject(prefab);status=$"Extracted {row.triangles} triangles into {parts.Length} parts: {path}. Source Transform {row.transform}.";
        }finally{DestroyImmediate(root);}
    }
}
#endif
