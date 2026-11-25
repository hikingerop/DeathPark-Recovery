#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
public static class ParkStage320Builder {
    const string Dir="Assets/ParkProject/Generated/Compact320";
    [Serializable] class Report {public int renderers;public long triangles,bakedTriangles,verticesBefore,verticesAfter;public bool editorSceneAuditPassed;public string unityVersion;public string note;}
    static T[] Select<T>(T[] source,List<int> used){var result=new T[used.Count];for(int i=0;i<used.Count;i++)result[i]=source[used[i]];return result;}
    static Mesh Compact(Mesh original) {
        int n=original.vertexCount;var remap=new int[n];for(int i=0;i<n;i++)remap[i]=-1;
        var used=new List<int>();var sub=new int[original.subMeshCount][];
        for(int j=0;j<sub.Length;j++){
            if(original.GetTopology(j)!=MeshTopology.Triangles)throw new InvalidDataException("Unsupported topology");
            var ix=original.GetTriangles(j);sub[j]=ix;
            for(int k=0;k<ix.Length;k++){int old=ix[k];if(old<0||old>=n)throw new InvalidDataException("Index bounds");if(remap[old]<0){remap[old]=used.Count;used.Add(old);}ix[k]=remap[old];}
        }
        if(used.Count==0)throw new InvalidDataException("Empty compact mesh");
        // The baseline GLB importer only supplies POSITION/NORMAL/TANGENT/UV0 and optional UV2.
        if(original.blendShapeCount!=0||original.bindposes.Length!=0||original.colors.Length!=0)throw new InvalidDataException("Unexpected extra vertex data");
        for(int ch=2;ch<8;ch++)if(original.HasVertexAttribute((VertexAttribute)((int)VertexAttribute.TexCoord0+ch)))throw new InvalidDataException("Unexpected UV channel");
        var normals=original.normals;var tangents=original.tangents;var uv=original.uv;var uv2=original.uv2;
        if(normals.Length!=n||tangents.Length!=n||uv.Length!=n||(uv2.Length!=0&&uv2.Length!=n))throw new InvalidDataException("Vertex channel count");
        var m=new Mesh{name=original.name+"_Compact320",indexFormat=used.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
        m.vertices=Select(original.vertices,used);m.normals=Select(normals,used);m.tangents=Select(tangents,used);m.uv=Select(uv,used);if(uv2.Length==n)m.uv2=Select(uv2,used);
        m.subMeshCount=sub.Length;for(int j=0;j<sub.Length;j++)m.SetTriangles(sub[j],j,false);m.RecalculateBounds();return m;
    }
    public static void Apply(){
        var group=GameObject.Find("Geometry_RenderFixed");if(group==null)throw new InvalidDataException("Missing geometry");
        Directory.CreateDirectory(Dir);AssetDatabase.Refresh();var report=new Report{unityVersion=Application.unityVersion};
        var binding=UnityEngine.Object.FindFirstObjectByType<ParkStage306Lightmap>();if(binding==null||binding.atlas==null)throw new InvalidDataException("Missing lightmap");
        var bound=new HashSet<MeshRenderer>(binding.bakedRenderers);
        var compare=new GameObject("Stage320_Comparison").AddComponent<ParkStage320Comparison>();compare.binding=binding;compare.view=Camera.main;
        var slots=new List<ParkStage320Comparison.Slot>();var source124=AssetDatabase.LoadAssetAtPath<Material>("Assets/ParkProject/Generated/Graphics307/material_124.mat");
        var shader=Shader.Find("ParkProject/Stage312/NormalSpecularApproximation");if(shader==null||source124==null)throw new InvalidDataException("Specular preview assets missing");
        var spec=new Material(shader){name="Stage312_OptionalSpecular124"};spec.SetTexture("_MainTex",source124.GetTexture("_MainTex"));spec.SetFloat("_Shininess",.53399998f);spec.SetFloat("_Gloss",2f);compare.experimentalSpecular=ParkStage320Assets.Store(spec,Dir+"/Specular124.mat");
        foreach(var mf in group.GetComponentsInChildren<MeshFilter>(true)){
            var old=mf.sharedMesh;var rr=mf.GetComponent<MeshRenderer>();if(old==null||rr==null||rr.sharedMaterials.Length!=old.subMeshCount)throw new InvalidDataException("Renderer mismatch");
            report.verticesBefore+=old.vertexCount;var next=Compact(old);report.verticesAfter+=next.vertexCount;
            for(int j=0;j<old.subMeshCount;j++){
                if(old.GetIndexCount(j)!=next.GetIndexCount(j))throw new InvalidDataException("Triangle count changed");
                long tris=next.GetIndexCount(j)/3;report.triangles+=tris;if(bound.Contains(rr))report.bakedTriangles+=tris;
                if(rr.sharedMaterials[j]==source124)slots.Add(new ParkStage320Comparison.Slot{renderer=rr,index=j,baseline=source124});
            }
            mf.sharedMesh=ParkStage320Assets.Store(next,Dir+"/Mesh_"+report.renderers.ToString("D3")+".asset");report.renderers++;
        }
        compare.specularSlots=slots.ToArray();if(slots.Count==0)throw new InvalidDataException("Source material 124 not found in scene");
        var player=UnityEngine.Object.FindFirstObjectByType<ParkSimpleWalkController>();if(player==null)throw new InvalidDataException("Missing test player");
        var footsteps=player.gameObject.AddComponent<ParkStage320Footsteps>();var audio=player.GetComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0;audio.volume=.537f;
        var names=new[]{"Concrete","Mud","Wood","Metal","Trash"};var amounts=new[]{5,5,4,5,3};footsteps.banks=new ParkStage320Footsteps.Bank[names.Length];
        for(int i=0;i<names.Length;i++){var clips=new AudioClip[amounts[i]];for(int j=0;j<clips.Length;j++){string path="Assets/ParkProject/Audio/Procedural/"+names[i]+"_Step_"+(j+1).ToString("D2")+".wav";clips[j]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);if(clips[j]==null)throw new FileNotFoundException("Procedural WAV missing",path);}footsteps.banks[i]=new ParkStage320Footsteps.Bank{name=names[i],clips=clips};}
        if(report.triangles!=270360||report.bakedTriangles!=192040||report.verticesBefore!=3028769||report.verticesAfter!=438210)throw new InvalidDataException("Stage320 mesh audit mismatch: "+JsonUtility.ToJson(report));
        ParkStage311Audit.ValidateActiveScene();report.editorSceneAuditPassed=true;report.note="Editor counts and references only, not a visual or Android benchmark";
        Directory.CreateDirectory("Validation");File.WriteAllText("Validation/Stage320_EditorAudit.json",JsonUtility.ToJson(report,true));
        var scene=EditorSceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Stage320 save failed");
    }
}
#endif
