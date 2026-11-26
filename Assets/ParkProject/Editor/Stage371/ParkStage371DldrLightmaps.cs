// Stage37.1: original lightmap atlases as Texture2D assets that carry the APK bytes unchanged.
// Input: Stage371_Generated/LightmapsDLDR/Source/*.bytes + LightmapsDLDR.json (Tools/Stage371/export_lightmaps_dldr.py):
// the APK Texture2D image data (ASTC, full mip chain) and its metadata. Output: one .asset per lightmap with the same
// format, size, mip count, sampler settings and m_LightmapFormat = 1 (DoubleLDR), so Unity supplies the same
// unity_Lightmap texels and unity_Lightmap_HDR decode values as on the device. The restored APK shaders decode
// lightmaps as double-LDR and need this; the Radiance .hdr copies are re-encoded by the Standalone importer as RGBM.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371DldrLightmaps
    {
        public const string Dir = "Assets/ParkProject/Stage371_Generated/LightmapsDLDR";
        const string Src = Dir + "/Source";

        [Serializable] class Root { public Row[] lightmaps; }
        [Serializable] class Row { public string key, name, apkName, sha256; public int width, height, mipCount, textureFormat, lightmapFormat, colorSpace, filterMode, aniso, wrapU, wrapV, bytes; public float mipBias; }

        [MenuItem("Park Project/Stage 37.1/Build Original DLDR Lightmaps")]
        public static void Build()
        {
            var root = JsonUtility.FromJson<Root>(File.ReadAllText(Src + "/LightmapsDLDR.json"));
            foreach (var row in root.lightmaps)
            {
                byte[] data = File.ReadAllBytes($"{Src}/{row.name}.bytes");
                if (data.Length != row.bytes) throw new InvalidDataException(row.name + ": byte count");
                using (var sha = System.Security.Cryptography.SHA256.Create())
                    if (BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant() != row.sha256) throw new InvalidDataException(row.name + ": sha256");
                var tex = new Texture2D(row.width, row.height, (TextureFormat)row.textureFormat, row.mipCount, row.colorSpace == 0);
                tex.LoadRawTextureData(data);
                tex.Apply(false, false);
                tex.name = row.apkName;
                tex.filterMode = (FilterMode)row.filterMode;
                tex.anisoLevel = row.aniso;
                tex.mipMapBias = row.mipBias;
                tex.wrapModeU = (TextureWrapMode)row.wrapU;
                tex.wrapModeV = (TextureWrapMode)row.wrapV;
                string path = $"{Dir}/{row.name}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (existing) { EditorUtility.CopySerialized(tex, existing); UnityEngine.Object.DestroyImmediate(tex); tex = existing; }
                else AssetDatabase.CreateAsset(tex, path);
                var so = new SerializedObject(tex);
                so.FindProperty("m_LightmapFormat").intValue = row.lightmapFormat;
                so.FindProperty("m_IsReadable").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(tex);
                Debug.Log($"[Stage371DLDR] {path}: {row.width}x{row.height} {(TextureFormat)row.textureFormat} mips {tex.mipmapCount} lightmapFormat {so.FindProperty("m_LightmapFormat").intValue}");
            }
            AssetDatabase.SaveAssets();
        }

        public static void BuildBatch()
        {
            try { Build(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // The DLDR asset for a lightmap file name of the Stage35.6 decode (e.g. texture_sharedassets2_assets_47.png), or null.
        public static Texture2D Load(string file) =>
            string.IsNullOrEmpty(file) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>($"{Dir}/{Path.GetFileNameWithoutExtension(file)}.asset");
    }
}
