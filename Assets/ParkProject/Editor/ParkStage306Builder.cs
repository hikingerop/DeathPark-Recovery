#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ParkStage306Builder
{
    const string Base = "Assets/ParkProject";
    sealed class Patch { public Vector2[] uv; public HashSet<int> triangles; }
    public static void Apply(ParkProjectUnityStage304Builder.Descriptor desc, string atlasPath = null, string generatedDir = null, bool stage308 = false, bool stage309 = false)
    {
        var path = atlasPath ?? Base + "/Textures/Stage306_Lightmap.png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidDataException("Missing lightmap texture importer");
        importer.textureType = TextureImporterType.Lightmap;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (atlas == null || atlas.width != 1024 || atlas.height != 1024) throw new InvalidDataException("Atlas size mismatch");
        var patches = new Dictionary<int, Dictionary<int, Patch>>();
        using (var r = new BinaryReader(File.OpenRead(Base + (stage309 ? "/Source/stage309_uv2_patch.bytes" : stage308 ? "/Source/stage308_uv2_patch.bytes" : "/Source/stage306_uv2_patch.bytes"))))
        {
            if (r.ReadUInt32() != (stage309 ? 0x39303350u : stage308 ? 0x38303350u : 0x36303350u)) throw new InvalidDataException("UV2 patch magic");
            int count = r.ReadInt32();
            if (count != (stage309 ? 97 : 93)) throw new InvalidDataException("UV2 patch count");
            for (int k = 0; k < count; k++)
            {
                int mi = r.ReadInt32(), pi = r.ReadInt32(), nv = r.ReadInt32(), nt = r.ReadInt32();
                if (mi < 0 || mi >= desc.meshes.Length || pi < 0 || pi >= desc.meshes[mi].primitives.Length) throw new InvalidDataException("Patch mesh/primitive index");
                var p = desc.meshes[mi].primitives[pi];
                if (nv != desc.accessors[p.positionAccessor].count || nt < 1 || nt > desc.accessors[p.indicesAccessor].count / 3) throw new InvalidDataException("Patch dimensions");
                var uv = new Vector2[nv];
                for (int j = 0; j < nv; j++)
                {
                    uv[j] = new Vector2(r.ReadSingle(), r.ReadSingle());
                    if (float.IsNaN(uv[j].x) || float.IsNaN(uv[j].y) || float.IsInfinity(uv[j].x) || float.IsInfinity(uv[j].y)) throw new InvalidDataException("Invalid UV2");
                }
                var tris = new HashSet<int>();
                for (int j = 0; j < nt; j++) { int t = r.ReadInt32(); if (t < 0 || t >= desc.accessors[p.indicesAccessor].count / 3 || !tris.Add(t)) throw new InvalidDataException("Invalid triangle ordinal"); }
                if (!patches.TryGetValue(mi, out var perMesh)) patches.Add(mi, perMesh = new Dictionary<int, Patch>());
                perMesh.Add(pi, new Patch { uv = uv, triangles = tris });
            }
            if (r.BaseStream.Position != r.BaseStream.Length) throw new InvalidDataException("Trailing patch bytes");
        }
        // Stage309 included mesh 77, but its GLB node has no mesh reference.
        // Keep source patch bytes as evidence; exclude exactly the unplaced 48 triangles from scene assignment.
        if (stage309) {
            if (Array.Exists(desc.nodes, n => n.meshIndex == 77) || !patches.TryGetValue(77, out var unused) || unused.Count != 1 || !unused.TryGetValue(0, out var unusedPatch) || unusedPatch.triangles.Count != 48)
                throw new InvalidDataException("Unexpected Stage309 unplaced mesh mapping");
            patches.Remove(77);
        }
        var group = GameObject.Find("Geometry_RenderFixed");
        if (group == null || group.transform.childCount != desc.nodes.Length) throw new InvalidDataException("Scene node count");
        string dir = generatedDir ?? Base + "/Generated/Lightmap306";
        Directory.CreateDirectory(dir); AssetDatabase.Refresh();
        var baked = new List<MeshRenderer>();
        var seen = new HashSet<int>();
        int assigned = 0;
        for (int i = 0; i < desc.nodes.Length; i++)
        {
            var node = desc.nodes[i];
            if (!patches.TryGetValue(node.meshIndex, out var perMesh)) continue;
            if (node.matrix != null && node.matrix.Length > 0) throw new InvalidDataException("Unexpected transform on merged source mesh");
            if (!seen.Add(node.meshIndex)) throw new InvalidDataException("Unexpected duplicate patched mesh instance");
            var go = group.transform.GetChild(i).gameObject;
            var filter = go.GetComponent<MeshFilter>(); var renderer = go.GetComponent<MeshRenderer>();
            if (filter == null || renderer == null || go.name != node.name) throw new InvalidDataException("Scene source mapping");
            var original = filter.sharedMesh;
            var lit = UnityEngine.Object.Instantiate(original); var rest = UnityEngine.Object.Instantiate(original);
            var uv = new Vector2[original.vertexCount];
            int offset = 0, remaining = 0;
            for (int j = 0; j < original.subMeshCount; j++)
            {
                int nv = desc.accessors[desc.meshes[node.meshIndex].primitives[j].positionAccessor].count;
                int[] indices = original.GetTriangles(j); var a = new List<int>(); var b = new List<int>();
                perMesh.TryGetValue(j, out var patch);
                if (patch != null) Array.Copy(patch.uv, 0, uv, offset, nv);
                for (int k = 0; k < indices.Length; k += 3)
                {
                    bool match = patch != null && patch.triangles.Contains(k / 3);
                    var dest = match ? a : b;
                    dest.Add(indices[k]); dest.Add(indices[k+1]); dest.Add(indices[k+2]);
                }
                lit.SetTriangles(a, j, false); rest.SetTriangles(b, j, false);
                assigned += a.Count / 3; remaining += b.Count / 3; offset += nv;
            }
            if (offset != original.vertexCount) throw new InvalidDataException("Vertex layout differs from Stage305 importer");
            lit.uv2 = uv;
            lit.RecalculateBounds();
            lit = SaveMesh(lit, dir + "/baked_" + node.meshIndex.ToString("D3") + ".asset");
            go.isStatic = false;
            if (remaining == 0)
            {
                UnityEngine.Object.DestroyImmediate(rest); filter.sharedMesh = lit; baked.Add(renderer);
            }
            else
            {
                rest.RecalculateBounds(); rest = SaveMesh(rest, dir + "/fallback_" + node.meshIndex.ToString("D3") + ".asset"); filter.sharedMesh = rest;
                var child = new GameObject("RecoveredUV2"); child.transform.SetParent(go.transform, false);
                child.AddComponent<MeshFilter>().sharedMesh = lit;
                var rr = child.AddComponent<MeshRenderer>(); rr.sharedMaterials = renderer.sharedMaterials;
                rr.shadowCastingMode = renderer.shadowCastingMode; rr.receiveShadows = renderer.receiveShadows;
                baked.Add(rr);
            }
        }
        if (seen.Count != patches.Count || assigned != (stage309 ? 192040 : stage308 ? 174233 : 163255)) throw new InvalidDataException("Assigned triangle count differs from offline verification: " + assigned);
        var binding = new GameObject("Stage306_ExperimentalLightmap").AddComponent<ParkStage306Lightmap>();
        binding.atlas = atlas; binding.bakedRenderers = baked.ToArray(); binding.Apply();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        if (!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene())) throw new IOException("Save Stage306 scene failed");
        Debug.Log("Stage306: " + assigned + " matched triangles assigned atlas UV2. Visual correctness still requires comparison.");
    }
    static Mesh SaveMesh(Mesh mesh, string path)
    {
        return ParkStage320Assets.Store(mesh,path);
    }
}
#endif
