#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Opt-in experiment; deliberately does NOT edit original Stage33.0 scene or source records.
public static class ParkStage34GraphicsRecovery
{
    const string Base = "Assets/ParkProject";
    const string SourceScene = Base + "/Scenes/Stage33_0_SourceObjectLab.unity";
    const string TargetScene = Base + "/Scenes/Stage34_0_SourceGraphicsLab.unity";
    const string MaterialPath = Base + "/Generated/Graphics34/Material_124_EGNormalSpecular.mat";
    const string SourceMaterialPath = Base + "/Generated/Graphics307/material_124.mat";
    const string ShaderName = "ParkProject/Stage34/EGNormalSpecularApprox";

    [Serializable] class Audit
    {
        public string stage = "34.0";
        public string sourceScene = SourceScene;
        public string resultScene = TargetScene;
        public int profileIndex = 124;
        public string sourceShader = "EG/Normal Specular";
        public bool originalNormalResolved = false;
        public bool originalGlossResolved = false;
        public int replacedRendererMaterialSlots;
        public bool previewShaderSupported;
        public bool sourceScenePreserved = true;
        public string note = "Experimental source-informed BlinnPhong approximation; not original shader source, not Android validated.";
    }
    static float Float(ParkStage305Materials.Profile profile, string key, float fallback)
    {
        if (profile.floats != null)
            foreach (var f in profile.floats) if (f.key == key) return f.value;
        return fallback;
    }
    static Color ColorValue(ParkStage305Materials.Profile profile, string key, Color fallback)
    {
        if (profile.colors != null)
            foreach (var c in profile.colors)
                if (c.key == key && c.value != null && c.value.Length == 4)
                    return new Color(c.value[0], c.value[1], c.value[2], c.value[3]);
        return fallback;
    }
    [MenuItem("Park Project/Stage 34/Build isolated graphics scene")]
    public static void BuildIsolatedScene()
    {
        if (!File.Exists(SourceScene))
            throw new FileNotFoundException("First run Park Project > Build Stage 33.0 Unity Scenes", SourceScene);
        var profiles = JsonUtility.FromJson<ParkStage305Materials.ProfileSet>(
            File.ReadAllText(Base + "/Metadata/stage305_material_profiles.json"));
        if (profiles == null || profiles.materials == null || profiles.materials.Length != 143)
            throw new InvalidDataException("Source material profiles do not match Stage33.1");
        ParkStage305Materials.Profile p = null;
        foreach (var candidate in profiles.materials)
            if (candidate.index == 124) p = candidate;
        if (p == null || p.sourceName != "ventilation" || p.sourceShader != "EG/Normal Specular")
            throw new InvalidDataException("Original source material #124 does not match expected identity");
        var shader = Shader.Find(ShaderName);
        var baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(SourceMaterialPath);
        if (shader == null || baseMaterial == null)
            throw new InvalidOperationException("Stage34 shader or Stage307 material missing; rebuild Stage33.0 scenes first");

        // Known original texture slots _BumpMap and _GlossMap both have pathId 0.
        // Never substitute another texture just to create a shinier appearance.
        var material = new Material(shader) { name = "Stage34_124_Ventilation_Approximation" };
        material.SetTexture("_MainTex", baseMaterial.GetTexture("_MainTex"));
        material.SetTextureScale("_MainTex", Vector2.one);
        material.SetTextureOffset("_MainTex", Vector2.zero);
        material.SetColor("_Color", ColorValue(p, "_Color", Color.white));
        material.SetColor("_SpecColor", ColorValue(p, "_SpecColor", Color.gray));
        material.SetFloat("_Shininess", Float(p, "_Shininess", 0.534f));
        material.SetFloat("_Gloss", Float(p, "_Gloss", 2f));
        material.SetFloat("_GlossMapScale", Float(p, "_GlossMapScale", 0.574f));
        material.SetFloat("_BumpScale", Float(p, "_BumpScale", 1f));
        material.SetFloat("_HasBump", 0f);
        material.SetFloat("_HasGlossMap", 0f);
        material.SetFloat("_Cull", 2f);
        material.doubleSidedGI = p.doubleSidedGI;
        material.enableInstancing = p.instancing;
        material.renderQueue = p.renderQueue >= 0 ? p.renderQueue : 2000;
        Directory.CreateDirectory(Base + "/Generated/Graphics34");
        AssetDatabase.Refresh();
        var existing = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (existing == null) AssetDatabase.CreateAsset(material, MaterialPath);
        else { EditorUtility.CopySerialized(material, existing); UnityEngine.Object.DestroyImmediate(material); material = existing; EditorUtility.SetDirty(material); }
        AssetDatabase.SaveAssets();

        // Save-as-copy, never touch the original Stage33 scene on disk.
        Scene scene = EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
        Directory.CreateDirectory(Base + "/Scenes");
        if (!EditorSceneManager.SaveScene(scene, TargetScene, true))
            throw new IOException("Cannot create an isolated Stage34 scene copy");
        scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
        int replaced = 0;
        foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var mats = renderer.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null && AssetDatabase.GetAssetPath(mats[i]) == SourceMaterialPath)
                {
                    mats[i] = material;
                    replaced++;
                    changed = true;
                }
            }
            if (changed) renderer.sharedMaterials = mats;
        }
        if (replaced == 0)
            throw new InvalidDataException("No source material #124 slots in Stage33 scene; Stage34 preview not applied");
        // Stage320 comparison's 'baseline' must point at Stage34, or F11 would revert the material.
        foreach (var comp in UnityEngine.Object.FindObjectsByType<ParkStage320Comparison>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (comp.specularSlots == null) continue;
            foreach (var slot in comp.specularSlots)
                if (slot != null && slot.baseline != null && AssetDatabase.GetAssetPath(slot.baseline) == SourceMaterialPath)
                    slot.baseline = material;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new IOException("Stage34 scene save failed");
        var prev = EditorBuildSettings.scenes;
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(TargetScene, false)); // Preview is opt-in; do not change active Android scene.
        foreach (var s in prev) if (s.path != TargetScene) scenes.Add(s);
        EditorBuildSettings.scenes = scenes.ToArray();
        Directory.CreateDirectory("Validation");
        File.WriteAllText("Validation/Stage34_EditorAudit.json", JsonUtility.ToJson(new Audit {
            replacedRendererMaterialSlots = replaced, previewShaderSupported = shader.isSupported }, true));
        Debug.Log("Stage34 isolated graphics scene created, material slots replaced=" + replaced + ". Original Stage33 preserved. Android rendering NOT verified.");
    }
}
#endif
