#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ParkStage311Audit
{
    [MenuItem("Park Project/Validate Stage 31.1 Active Scene")]
    public static void ValidateActiveScene(){
        var group=GameObject.Find("Geometry_RenderFixed");if(group==null)throw new InvalidDataException("Source geometry missing");
        long total=0,baked=0;int renderers=0;
        var binding=UnityEngine.Object.FindFirstObjectByType<ParkStage306Lightmap>();if(binding==null||binding.atlas==null)throw new InvalidDataException("Lightmap binding missing");
        var bound=new System.Collections.Generic.HashSet<MeshRenderer>(binding.bakedRenderers);
        foreach(var mf in group.GetComponentsInChildren<MeshFilter>(true)){
            var mesh=mf.sharedMesh;var mr=mf.GetComponent<MeshRenderer>();if(mesh==null||mr==null||mr.sharedMaterials.Length!=mesh.subMeshCount)throw new InvalidDataException("Mesh/material mismatch "+mf.name);
            foreach(var material in mr.sharedMaterials)if(material==null||material.shader==null)throw new InvalidDataException("Missing material/shader "+mf.name);
            renderers++;long tris=0;for(int i=0;i<mesh.subMeshCount;i++){if(mesh.GetTopology(i)!=MeshTopology.Triangles||mesh.GetIndexCount(i)%3!=0)throw new InvalidDataException("Topology mismatch");tris+=mesh.GetIndexCount(i)/3;}
            total+=tris;if(bound.Contains(mr)){if(mesh.uv2.Length!=mesh.vertexCount)throw new InvalidDataException("UV2 mismatch");baked+=tris;}
        }
        if(total!=270360||baked!=192040)throw new InvalidDataException("Triangle audit: "+total+" / "+baked);
        Debug.Log("Stage31.1 scene audit passed: "+total+" triangles; "+baked+" bound; "+renderers+" renderers. Not a visual or Android test.");
    }
}
#endif
