#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Stage 30.4 Unity recovery importer. No external glTF importer dependency; Unity PPv2 package required.
// Source geometry and textures are preserved; generated assets live only under Generated/.
public static class ParkProjectUnityStage304Builder
{
    const string Base = "Assets/ParkProject";
    const string SrcGLB = Base + "/Source/Level3_Recovered_Geometry.glb";
    const string DescPath = Base + "/Metadata/glb_unity_import_descriptor.json";
    const string Generated = Base + "/Generated";
    const string ScenePath = Base + "/Scenes";

    [Serializable] public class Descriptor
    {
        public string sourceGLBSHA256;
        public Node[] nodes;
        public MeshDef[] meshes;
        public MaterialDef[] materials;
        public Accessor[] accessors;
        public BufferView[] bufferViews;
    }
    [Serializable] public class Node { public string name; public int meshIndex; public float[] matrix; }
    [Serializable] public class MeshDef { public string name; public Primitive[] primitives; }
    [Serializable] public class Primitive { public int positionAccessor, normalAccessor, uvAccessor, indicesAccessor, materialIndex, mode; }
    [Serializable] public class MaterialDef
    {
        public string name, alphaMode, originalShader;
        public float[] baseColor, emission;
        public float normalScale;
        public float roughness, metallic, alphaCutoff;
        public int imageIndex, normalImageIndex;
        public bool doubleSided;
    }
    [Serializable] public class Accessor { public int bufferView, byteOffset, componentType, count; public string type; }
    [Serializable] public class BufferView { public int byteOffset, byteLength; }
    [Serializable] public class LightCatalog { public LightData[] lights; }
    [Serializable] public class LightData
    {
        public string light_id, hierarchy;
        public float[] position, direction, color;
        public float intensity, range, spot_angle, inner_spot_angle;
    }

    [MenuItem("Park Project/Build Stage 33.0 Unity Scenes")]
    public static void BuildScenes()
    {
        try
        {
            ValidateInputs();
            if (GraphicsSettings.currentRenderPipeline != null) throw new InvalidOperationException("Built-in Render Pipeline required");
            Directory.CreateDirectory(Generated + "/Meshes");
            Directory.CreateDirectory(Generated + "/Materials");
            Directory.CreateDirectory(ScenePath);
            AssetDatabase.Refresh();

            var desc = JsonUtility.FromJson<Descriptor>(File.ReadAllText(DescPath));
            if (desc == null || desc.nodes == null || desc.meshes == null || desc.materials == null)
                throw new InvalidDataException("Import descriptor cannot be parsed.");
            if (desc.nodes.Length != 131 || desc.meshes.Length != 131 || desc.materials.Length != 144)
                throw new InvalidDataException("Unexpected source inventory; stop rather than import a mismatched GLB.");
            string actualHash = ComputeHash(SrcGLB);
            if (!string.Equals(actualHash, desc.sourceGLBSHA256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("GLB SHA256 mismatch; import descriptor is not for this source.");

            byte[] bin = ReadBinChunk(SrcGLB);
            Mesh[] meshes = BuildMeshes(desc, bin);
            Material[] materials = BuildMaterials(desc);

            BuildSceneVariant(desc, meshes, materials, false,
                ScenePath + "/Stage30_4_Baseline.unity");
            BuildSceneVariant(desc, meshes, materials, true,
                ScenePath + "/Stage30_4_Experimental_Lab.unity");
            var sourceMaterials = ParkStage305Materials.Build(materials, desc);
            BuildSceneVariant(desc, meshes, sourceMaterials, true, ScenePath + "/Stage30_5_SourceMaterials.unity", true);
            BuildSceneVariant(desc, meshes, sourceMaterials, true, ScenePath + "/Stage30_6_LightmapLab.unity", true);
            ParkStage306Builder.Apply(desc);
            var graphics307 = ParkStage307Graphics.Load();
            var materials307 = ParkStage307Graphics.BuildMaterials(sourceMaterials, desc, graphics307);
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage30_7_GraphicsLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap307");
            ParkStage307Graphics.ApplySky(graphics307);
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage30_8_EnvironmentLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap308", true);
            ParkStage307Graphics.ApplySky(graphics307);
            ParkStage308Builder.Apply();
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage30_9_PackedUVLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap309", false, true);
            ParkStage307Graphics.ApplySky(graphics307);
            ParkStage308Builder.Apply();
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage31_0_SourceLightLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap310", false, true);
            ParkStage307Graphics.ApplySky(graphics307);
            ParkStage308Builder.Apply();
            ParkStage310Builder.Apply(false);
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage31_1_AttractionLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap311", false, true);
            ParkStage307Graphics.ApplySky(graphics307);
            ParkStage308Builder.Apply();
            ParkStage310Builder.Apply(true);
            ParkStage311Audit.ValidateActiveScene();
            ParkStage314Reference.Build();
            BuildSceneVariant(desc, meshes, materials307, true, ScenePath + "/Stage32_0_DeepRecoveryLab.unity", true);
            ParkStage306Builder.Apply(desc, graphics307.lightmap, Generated + "/Lightmap320", false, true);
            ParkStage307Graphics.ApplySky(graphics307);
            ParkStage308Builder.Apply();
            ParkStage310Builder.Apply(true);
            ParkStage320Builder.Apply();
            // Stage330 uses the exact same optimized geometry; keep Stage320 as a comparison scene.
            var scene330 = EditorSceneManager.GetActiveScene();
            if(!EditorSceneManager.SaveScene(scene330, ScenePath + "/Stage33_0_SourceObjectLab.unity", true)) throw new IOException("Stage330 scene copy failed");
            EditorSceneManager.OpenScene(ScenePath + "/Stage33_0_SourceObjectLab.unity", OpenSceneMode.Single);
            ParkStage330OwnerTools.ValidateActiveScene();
            EditorBuildSettings.scenes = new [] { new EditorBuildSettingsScene(ScenePath + "/Stage33_0_SourceObjectLab.unity", true), new EditorBuildSettingsScene(ScenePath + "/Stage32_0_DeepRecoveryLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage31_1_AttractionLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage31_0_SourceLightLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_9_PackedUVLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_8_EnvironmentLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_7_GraphicsLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_6_LightmapLab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_5_SourceMaterials.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_4_Experimental_Lab.unity", false), new EditorBuildSettingsScene(ScenePath + "/Stage30_4_Baseline.unity", false) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Park Project Stage 33.0] Unity baseline + experimental scenes generated. No game runtime or Android verification is implied.");
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Park Project", "Stage 33.0 scenes generated (experimental; see Validation report).", "OK");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Park Project import failed", e.Message, "OK");
            throw;
        }
    }

    static void ValidateInputs()
    {
        foreach (string p in new[] { SrcGLB, DescPath, Base + "/Metadata/source_spot_lights.json",
                                   Base + "/Source/level3_static_faces.bin" })
            if (!File.Exists(p)) throw new FileNotFoundException("Required source missing", p);
    }

    static string ComputeHash(string path)
    {
        using (var h = SHA256.Create())
        using (var f = File.OpenRead(path))
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
    }

    static byte[] ReadBinChunk(string file)
    {
        using (var stream = File.OpenRead(file))
        using (var reader = new BinaryReader(stream))
        {
            if (reader.ReadUInt32() != 0x46546C67 || reader.ReadUInt32() != 2)
                throw new InvalidDataException("GLB magic/version mismatch");
            int declaredSize = reader.ReadInt32();
            if (declaredSize != stream.Length)
                throw new InvalidDataException("GLB length mismatch");
            int jsonSize = reader.ReadInt32();
            if (reader.ReadUInt32() != 0x4E4F534A)
                throw new InvalidDataException("GLB JSON chunk missing");
            stream.Position += jsonSize;
            int binSize = reader.ReadInt32();
            if (reader.ReadUInt32() != 0x004E4942 || binSize <= 0)
                throw new InvalidDataException("GLB BIN chunk missing");
            byte[] result = reader.ReadBytes(binSize);
            if (result.Length != binSize)
                throw new EndOfStreamException("Incomplete GLB BIN chunk");
            return result;
        }
    }

    static int Offset(Descriptor d, int accessorIndex, int componentBytes)
    {
        if (accessorIndex < 0 || accessorIndex >= d.accessors.Length)
            throw new IndexOutOfRangeException("GLB accessor index invalid: " + accessorIndex);
        var a = d.accessors[accessorIndex];
        if (a.bufferView < 0 || a.bufferView >= d.bufferViews.Length)
            throw new IndexOutOfRangeException("GLB bufferView invalid: " + a.bufferView);
        return checked(d.bufferViews[a.bufferView].byteOffset + a.byteOffset);
    }

    static Vector3[] ReadPositions(Descriptor d, byte[] bin, int id)
    {
        var a = d.accessors[id];
        if (a.type != "VEC3" || a.componentType != 5126)
            throw new InvalidDataException("Only float32 positions supported: accessor " + id);
        int pos = Offset(d, id, 4);
        if ((long)pos + 12L * a.count > bin.Length) throw new EndOfStreamException("Position accessor OOB");
        var vertices = new Vector3[a.count];
        for (int i = 0; i < a.count; i++)
        {
            int j = pos + i * 12;
            // glTF right-handed -> Unity left-handed; source Unity X/Y preserved, Z restored.
            vertices[i] = new Vector3(BitConverter.ToSingle(bin, j), BitConverter.ToSingle(bin, j + 4), -BitConverter.ToSingle(bin, j + 8));
        }
        return vertices;
    }

    static Vector2[] ReadUVs(Descriptor d, byte[] bin, int id, int vertexCount)
    {
        var uv = new Vector2[vertexCount];
        if (id < 0) return uv;
        var a = d.accessors[id];
        if (a.type != "VEC2" || a.componentType != 5126 || a.count != vertexCount)
            throw new InvalidDataException("Invalid TEXCOORD_0 accessor " + id);
        int pos = Offset(d, id, 4);
        if ((long)pos + 8L * a.count > bin.Length) throw new EndOfStreamException("UV accessor OOB");
        for (int i = 0; i < vertexCount; ++i)
            uv[i] = new Vector2(BitConverter.ToSingle(bin, pos + i * 8), 1f - BitConverter.ToSingle(bin, pos + i * 8 + 4));
        return uv;
    }

    static int[] ReadIndices(Descriptor d, byte[] bin, int id)
    {
        var a = d.accessors[id];
        if (a.type != "SCALAR" || a.componentType != 5125 || a.count % 3 != 0)
            throw new InvalidDataException("Expected uint32 triangular index accessor " + id);
        int pos = Offset(d, id, 4);
        if ((long)pos + 4L * a.count > bin.Length) throw new EndOfStreamException("Index accessor OOB");
        var ret = new int[a.count];
        for (int i = 0; i < ret.Length; ++i) ret[i] = checked((int)BitConverter.ToUInt32(bin, pos + 4 * i));
        return ret;
    }

    static Mesh[] BuildMeshes(Descriptor desc, byte[] bin)
    {
        var output = new Mesh[desc.meshes.Length];
        for (int index = 0; index < output.Length; ++index)
        {
            var definition = desc.meshes[index];
            var allVertices = new List<Vector3>();
            var allUVs = new List<Vector2>();
            var allNormals = new List<Vector3>();
            var subTriangles = new List<int[]>();
            foreach (Primitive p in definition.primitives)
            {
                if (p.mode != 4) throw new NotSupportedException("Non-TRIANGLES primitive in mesh " + index);
                var v = ReadPositions(desc, bin, p.positionAccessor);
                var uv = ReadUVs(desc, bin, p.uvAccessor, v.Length);
                int[] ind = ReadIndices(desc, bin, p.indicesAccessor);
                int vertexOffset = allVertices.Count;
                allVertices.AddRange(v);
                allUVs.AddRange(uv);
                var normals = ReadPositions(desc, bin, p.normalAccessor);
                if(normals.Length != v.Length) throw new InvalidDataException("Normal count mismatch");
                allNormals.AddRange(normals);
                for (int i = 0; i < ind.Length; i += 3)
                {
                    if (ind[i] >= v.Length || ind[i + 1] >= v.Length || ind[i + 2] >= v.Length)
                        throw new InvalidDataException("Out-of-range mesh index for source mesh " + index);
                    // Handedness reflection changes the winding order.
                    int tmp = ind[i + 1]; ind[i + 1] = ind[i + 2]; ind[i + 2] = tmp;
                }
                for (int i = 0; i < ind.Length; ++i) ind[i] += vertexOffset;
                subTriangles.Add(ind);
            }
            var mesh = new Mesh();
            mesh.name = "SourceMesh_" + index.ToString("D3") + "_" + definition.name;
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(allVertices);
            mesh.SetUVs(0, allUVs);
            mesh.subMeshCount = subTriangles.Count;
            for (int i = 0; i < subTriangles.Count; ++i) mesh.SetTriangles(subTriangles[i], i, false);
            mesh.RecalculateBounds();
            mesh.SetNormals(allNormals);
            mesh.RecalculateTangents();
            string path = Generated + "/Meshes/mesh_" + index.ToString("D3") + ".asset";
            output[index] = ParkStage320Assets.Store(mesh, path);
        }
        Debug.Log("[Park Project] Converted " + output.Length + " mesh resources (source GLB untouched).");
        return output;
    }

    static Material[] BuildMaterials(Descriptor desc)
    {
        var materials = new Material[desc.materials.Length];
        // Normal textures in glTF source: treat as linear-space normal maps, not diffuse PNGs.
        foreach (MaterialDef md in desc.materials)
        {
            if (md.normalImageIndex < 0) continue;
            string normalPath = Base + "/Textures/image_" + md.normalImageIndex.ToString("D3") + ".png";
            var texImporter = AssetImporter.GetAtPath(normalPath) as TextureImporter;
            if (texImporter != null && texImporter.textureType != TextureImporterType.NormalMap)
            {
                texImporter.textureType = TextureImporterType.NormalMap;
                texImporter.SaveAndReimport();
            }
        }
        for (int i = 0; i < materials.Length; ++i)
        {
            MaterialDef md = desc.materials[i];
            Shader shader = Shader.Find(md.doubleSided ? "ParkProject/TwoSidedOpaque" : md.originalShader == "Standard (Specular setup)" ? "Standard (Specular setup)" : "Standard");
            if (shader == null) throw new InvalidOperationException("Unity Built-in Standard shader unavailable. Set Built-in Render Pipeline before importing.");
            var mat = new Material(shader) { name = md.name };
            float[] rgba = md.baseColor;
            if (rgba != null && rgba.Length == 4) mat.color = new Color(rgba[0], rgba[1], rgba[2], rgba[3]);
            mat.SetFloat("_Glossiness", Mathf.Clamp01(1f - md.roughness));
            mat.SetFloat("_Metallic", Mathf.Clamp01(md.metallic));
            if (md.imageIndex >= 0)
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Base + "/Textures/image_" + md.imageIndex.ToString("D3") + ".png");
                if (texture == null) throw new FileNotFoundException("Source PNG failed import: " + md.imageIndex);
                mat.SetTexture("_MainTex", texture);
            }
            if (md.normalImageIndex >= 0)
            {
                var norm = AssetDatabase.LoadAssetAtPath<Texture2D>(Base + "/Textures/image_" + md.normalImageIndex.ToString("D3") + ".png");
                if (norm == null) throw new FileNotFoundException("Source normal PNG failed import: " + md.normalImageIndex);
                mat.SetTexture("_BumpMap", norm);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (md.emission != null && md.emission.Any(v => v > 0f)) {
                mat.SetColor("_EmissionColor", new Color(md.emission[0], md.emission[1], md.emission[2], 1));
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            if (mat.HasProperty("_BumpScale")) mat.SetFloat("_BumpScale", md.normalScale);
            if (md.alphaMode == "MASK")
            {
                mat.SetOverrideTag("RenderType", "TransparentCutout");
                mat.SetFloat("_Mode", 1);
                mat.SetFloat("_Cutoff", md.alphaCutoff);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.renderQueue = (int)RenderQueue.AlphaTest;
            }
            else if (md.alphaMode == "BLEND")
            {
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_Mode", 3);
                mat.SetInt("_SrcBlend", (int)BlendMode.One);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            if (md.doubleSided) mat.SetInt("_Cull", (int)CullMode.Off);
            string path = Generated + "/Materials/material_" + i.ToString("D3") + ".mat";
            materials[i] = ParkStage320Assets.Store(mat, path);
        }

        return materials;
    }

    static void BuildSceneVariant(Descriptor desc, Mesh[] meshes, Material[] mats, bool experimental, string scenePath, bool sourceDirt = false)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var origin = new GameObject("Level3_SourceGeometry_ZHandednessRestored");
        origin.isStatic = true;
        var group = new GameObject("Geometry_RenderFixed");
        group.transform.SetParent(origin.transform, false);

        for (int i = 0; i < desc.nodes.Length; ++i)
        {
            Node n = desc.nodes[i];
            var go = new GameObject(n.name);
            go.transform.SetParent(group.transform, false);
            go.isStatic = true;
            if (n.matrix != null && n.matrix.Length == 16) ApplyGltfMatrix(go.transform, n.matrix);
            if (n.meshIndex < 0) continue;
            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = meshes[n.meshIndex];
            var renderer = go.AddComponent<MeshRenderer>();
            Primitive[] prim = desc.meshes[n.meshIndex].primitives;
            var slots = new Material[prim.Length];
            for (int j = 0; j < prim.Length; ++j)
                slots[j] = prim[j].materialIndex >= 0 && prim[j].materialIndex < mats.Length
                    ? mats[prim[j].materialIndex] : mats[0];
            renderer.sharedMaterials = slots;
        }

        var collisions = new GameObject("Stage29_1_StaticCollision_SourceDerived");
        collisions.transform.SetParent(origin.transform, false);
        CreateCollider(collisions.transform, "level3_static_faces.bin", "MainFloorAndObstacles");
        CreateCollider(collisions.transform, "level3_additional_walkable_faces.bin", "AdditionalWalkable");
        CreateCollider(collisions.transform, "level3_stair_ramps_faces.bin", "StairRamps");

        var lightsRoot = new GameObject("SourceLightCatalog_OriginalPositions_ExperimentalRendering");
        lightsRoot.transform.SetParent(origin.transform, false);
        var lights = BuildSourceLights(lightsRoot.transform);
        var lightController = lightsRoot.AddComponent<ParkLightBudget>();
        lightController.sourceLights = lights;
        lightController.maxActive = 8;

        // Stage 29.1 corrected spawn is deliberately retained (not claimed original).
        var player = new GameObject("Stage29_1_PlayerSpawn_Corrected");
        player.transform.position = new Vector3(35.014489f, 0.25f, -1.2f);
        player.transform.rotation = Quaternion.Euler(0f, 105.3f, 0f);
        var character = player.AddComponent<CharacterController>();
        character.height = 1.65f; character.radius = 0.30f; character.center = new Vector3(0, 0.825f, 0);
        player.AddComponent<ParkSimpleWalkController>();
        var cameraGo = new GameObject("ComparisonCamera");
        cameraGo.transform.SetParent(player.transform, false);
        cameraGo.transform.localPosition = new Vector3(0f, 1.52f, 0f);
        cameraGo.tag = "MainCamera";
        var camera = cameraGo.AddComponent<Camera>();
        camera.nearClipPlane = 0.06f;
        camera.farClipPlane = 140f; // lab setting; actual original clip plane unresolved
        camera.fieldOfView = 65f;   // lab setting; actual source Camera FOV unresolved
        camera.clearFlags = CameraClearFlags.Skybox;
        cameraGo.AddComponent<AudioListener>();
        player.GetComponent<ParkSimpleWalkController>().viewCamera = camera;
        lightController.viewer = camera.transform;

        // Both variants share geometry, lighting and saved-scene fog state.
        RenderSettings.fog = false;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 15f;
        RenderSettings.fogEndDistance = 25f;
        RenderSettings.fogColor = new Color(.411764711f,.372549027f,.235294119f);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.009433985f,.008473191f,.005206492f);
        RenderSettings.ambientEquatorColor = new Color(.114f,.125f,.133000001f);
        RenderSettings.ambientGroundColor = new Color(.046999998f,.043000001f,.035f);
        camera.allowHDR = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = RenderSettings.ambientSkyColor;
        lightController.SetRecoveryLighting(true);
        ParkStage304PostFX.Configure(camera, experimental, sourceDirt);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, scenePath))
            throw new IOException("Failed to save scene: " + scenePath);
        Debug.Log("[Park Project] Saved " + scenePath + " with " + desc.nodes.Count(n => n.meshIndex >= 0) + " geometry placements.");
    }

    static void ApplyGltfMatrix(Transform tr, float[] a)
    {
        // glTF matrices are column-major. Handedness conjugation F*M*F, F = diag(1,1,-1,1).
        Matrix4x4 m = new Matrix4x4();
        for (int col = 0; col < 4; ++col)
            for (int row = 0; row < 4; ++row)
            {
                float v = a[col * 4 + row];
                if (row == 2) v = -v;
                if (col == 2) v = -v;
                m[row, col] = v;
            }
        Vector3 right = new Vector3(m.m00, m.m10, m.m20);
        Vector3 up = new Vector3(m.m01, m.m11, m.m21);
        Vector3 forward = new Vector3(m.m02, m.m12, m.m22);
        Vector3 scale = new Vector3(right.magnitude, up.magnitude, forward.magnitude);
        if (scale.x < 1e-7 || scale.y < 1e-7 || scale.z < 1e-7)
            throw new InvalidDataException("Degenerate glTF node transform");
        right /= scale.x; up /= scale.y; forward /= scale.z;
        if (Vector3.Dot(Vector3.Cross(right, up), forward) < 0f)
        {
            scale.z = -scale.z;
            forward = -forward;
        }
        tr.localPosition = new Vector3(m.m03, m.m13, m.m23);
        tr.localRotation = Quaternion.LookRotation(forward, up);
        tr.localScale = scale;
        // Original 1347 transforms include a small number of non-orthogonal matrices;
        // Unity Transform TRS cannot express shear. Metadata retains exact source matrices.
    }

    static void CreateCollider(Transform parent, string file, string label)
    {
        string path = Base + "/Source/" + file;
        byte[] raw = File.ReadAllBytes(path);
        if (raw.Length % 36 != 0) throw new InvalidDataException("Collision faces length invalid: " + file);
        int n = raw.Length / 12;
        var vertices = new Vector3[n];
        var indices = new int[n];
        for (int i = 0; i < n; ++i)
        {
            int pos = i * 12;
            vertices[i] = new Vector3(BitConverter.ToSingle(raw, pos), BitConverter.ToSingle(raw, pos + 4), BitConverter.ToSingle(raw, pos + 8));
            indices[i] = i;
        }
        var mesh = new Mesh { name = "Stage29_1_Collision_" + label, indexFormat = IndexFormat.UInt32 };
        mesh.vertices = vertices;
        mesh.triangles = indices;
        mesh.RecalculateBounds();
        string asset = Generated + "/Meshes/collision_" + label + ".asset";
        mesh = ParkStage320Assets.Store(mesh, asset);
        var go = new GameObject(label);
        go.transform.SetParent(parent, false);
        go.isStatic = true;
        var collider = go.AddComponent<MeshCollider>();
        collider.sharedMesh = mesh;
        collider.convex = false;
    }

    static Light[] BuildSourceLights(Transform parent)
    {
        string text = File.ReadAllText(Base + "/Metadata/source_spot_lights.json");
        LightCatalog catalog = JsonUtility.FromJson<LightCatalog>(text);
        if (catalog == null || catalog.lights == null || catalog.lights.Length != 45)
            throw new InvalidDataException("Expected 45 original light positions");
        var lights = new List<Light>();
        foreach (LightData x in catalog.lights)
        {
            if (x.position == null || x.position.Length != 3 || x.direction == null || x.direction.Length != 3)
                throw new InvalidDataException("Incomplete source light " + x.light_id);
            var go = new GameObject("ORIGINAL_Light_" + x.light_id);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x.position[0], x.position[1], x.position[2]);
            var direction = new Vector3(x.direction[0], x.direction[1], x.direction[2]);
            go.transform.rotation = Quaternion.LookRotation(direction.sqrMagnitude > 1e-8f ? direction : Vector3.down);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.shadows = LightShadows.None; // Android experiment, not original light shadow status
            light.range = x.range;
            light.spotAngle = x.spot_angle;
            light.intensity = x.intensity;
            light.color = (x.color != null && x.color.Length >= 3)
                ? new Color(x.color[0], x.color[1], x.color[2]) : Color.white;
            light.enabled = false; // Runtime budget enables only the nearest 8.
            lights.Add(light);
        }
        return lights.ToArray();
    }
}
#endif
