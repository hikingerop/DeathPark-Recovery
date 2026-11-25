// Stage37.1 shader verification renders. Builds a throw-away scene in memory (nothing is saved), puts one sphere per
// item on its own floor tile (same material on both), and renders the row under several lighting setups:
//   realtime  : directional light with soft shadows, trilight SH ambient, linear fog  -> FORWARDBASE (+SHADOWS_SCREEN, FOG_LINEAR, LIGHTPROBE_SH)
//   lightmap  : the same, every renderer lightmapped with an original lightmap atlas   -> FORWARDBASE LIGHTMAP_ON
//   pointlight: directional light off; point light + spot light, both with shadows    -> FORWARDADD POINT/SPOT + SHADOWS_CUBE/SHADOWS_DEPTH
//   vertexlit : four not-important point lights + directional light                   -> FORWARDBASE VERTEXLIGHT_ON
// Items (-renderItems "label=spec;..."):
//   shader:<name>           a fresh material of that shader, _MainTex = -renderTexture
//   mat:<asset path>        an existing material asset, unchanged
//   mat:<asset path>|<name> an in-memory copy of that material with its shader replaced
// -noScreenSpaceShadows renders the way the APK's mobile code expects (see ParkStage371SettingsGuard).
// Writes PNGs and per-item mean colours to Logs/Stage371_ShaderRender/<label>/. Project settings are restored.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace ParkProject.EditorTools
{
    public static class ParkStage371ShaderRender
    {
        const int W = 1280, H = 560;
        static string Arg(string name, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }
        static bool Flag(string name) => Environment.GetCommandLineArgs().Contains(name);
        static string F(float v) => v.ToString("0.0000", CultureInfo.InvariantCulture);

        public static void RunBatch()
        {
            try { using (new ParkStage371SettingsGuard()) Run(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void Run()
        {
            if (Flag("-noScreenSpaceShadows")) ParkStage371SettingsGuard.DisableScreenSpaceShadows();
            string label = Arg("-renderLabel", "default");
            string outDir = Path.GetFullPath("Logs/Stage371_ShaderRender/" + label);
            Directory.CreateDirectory(outDir);
            var items = Arg("-renderItems", "").Split(';').Where(s => s.Contains("=")).Select(s => s.Split(new[] { '=' }, 2)).ToList();
            var setups = Arg("-renderSetups", "realtime;lightmap;pointlight;vertexlit").Split(';');

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Arg("-renderTexture", ""));
            var lightmap = AssetDatabase.LoadAssetAtPath<Texture2D>(Arg("-renderLightmap", ""));
            var camGo = new GameObject("Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.renderingPath = RenderingPath.Forward;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.2f, 0.25f, 0.3f, 1);
            cam.fieldOfView = 30;
            cam.aspect = (float)W / H; // the render target's aspect, also for WorldToViewportPoint in Stats
            float spacing = 1.4f;
            float width = (items.Count - 1) * spacing;
            camGo.transform.position = new Vector3(width / 2, 2.2f, -4.6f - items.Count * 0.55f);
            camGo.transform.LookAt(new Vector3(width / 2, 0.35f, 0));
            cam.farClipPlane = 60;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.45f, 0.5f, 0.6f);
            RenderSettings.ambientEquatorColor = new Color(0.35f, 0.3f, 0.25f);
            RenderSettings.ambientGroundColor = new Color(0.15f, 0.1f, 0.08f);
            RenderSettings.ambientIntensity = 1;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.6f, 0.2f, 0.2f);
            RenderSettings.fogStartDistance = 4;
            RenderSettings.fogEndDistance = 30;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
            QualitySettings.shadowDistance = 40;
            QualitySettings.pixelLightCount = 4;
            QualitySettings.shadowCascades = 1;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.color = new Color(1f, 0.95f, 0.85f); sun.intensity = 1.0f;
            sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(50, -30, 0);
            sun.renderMode = LightRenderMode.ForcePixel;
            RenderSettings.sun = sun;
            var point = new GameObject("Point").AddComponent<Light>();
            point.type = LightType.Point; point.color = new Color(1f, 0.6f, 0.3f); point.intensity = 2.0f; point.range = 6;
            point.shadows = LightShadows.Hard; point.renderMode = LightRenderMode.ForcePixel;
            point.transform.position = new Vector3(width * 0.25f, 1.6f, -1.2f);
            var spot = new GameObject("Spot").AddComponent<Light>();
            spot.type = LightType.Spot; spot.color = new Color(0.3f, 0.6f, 1f); spot.intensity = 2.0f; spot.range = 10; spot.spotAngle = 70;
            spot.shadows = LightShadows.Soft; spot.renderMode = LightRenderMode.ForcePixel;
            spot.transform.position = new Vector3(width * 0.75f, 3f, -1.5f); spot.transform.LookAt(new Vector3(width * 0.75f, 0, 0.3f));
            var vertexLights = new List<Light>();
            for (int i = 0; i < 4; i++)
            {
                var l = new GameObject("VertexLight" + i).AddComponent<Light>();
                l.type = LightType.Point; l.renderMode = LightRenderMode.ForceVertex; l.range = 5; l.intensity = 1.5f;
                l.color = Color.HSVToRGB(i / 4f, 0.7f, 1f);
                l.transform.position = new Vector3(i * width / 3f, 1.2f, -1.0f);
                vertexLights.Add(l);
            }

            var renderers = new List<Renderer>();
            var names = new List<string>();
            var shaderNames = new List<string>();
            Mesh sphereMesh = WithUV2(Resources.GetBuiltinResource<Mesh>("New-Sphere.fbx"));
            Mesh quadMesh = WithUV2(Resources.GetBuiltinResource<Mesh>("Quad.fbx"));
            for (int i = 0; i < items.Count; i++)
            {
                string name = items[i][0], src = items[i][1];
                Material mat = MakeMaterial(src, tex);
                if (!mat) { Debug.LogError("[Stage371Render] cannot make material for " + src); continue; }
                if (Flag("-renderNoInstancing") && mat.enableInstancing) { mat = new Material(mat) { enableInstancing = false }; }
                var go = new GameObject(name);
                go.transform.position = new Vector3(i * spacing, 0.55f, 0);
                go.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On;
                var floor = new GameObject(name + "_floor");
                floor.transform.position = new Vector3(i * spacing, 0, 0.2f);
                floor.transform.rotation = Quaternion.Euler(90, 0, 0);
                floor.transform.localScale = new Vector3(spacing * 0.98f, 2.2f, 1);
                floor.AddComponent<MeshFilter>().sharedMesh = quadMesh;
                var fr = floor.AddComponent<MeshRenderer>(); fr.sharedMaterial = mat;
                renderers.Add(mr); renderers.Add(fr); names.Add(name); shaderNames.Add(mat.shader.name);
            }

            var report = new StringBuilder("{\"label\":\"" + label + "\",\"screenSpaceShadows\":" + (Flag("-noScreenSpaceShadows") ? "false" : "true")
                + ",\"items\":[" + string.Join(",", names.Select((n, i) => "{\"name\":\"" + n + "\",\"shader\":\"" + shaderNames[i] + "\"}")) + "],\"setups\":{\n");
            bool firstSetup = true;
            foreach (var setup in setups)
            {
                sun.enabled = setup != "pointlight";
                point.enabled = spot.enabled = setup == "pointlight";
                foreach (var l in vertexLights) l.enabled = setup == "vertexlit";
                RenderSettings.fog = setup == "realtime";
                bool lm = setup == "lightmap" && lightmap;
                LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
                LightmapSettings.lightmaps = lm ? new[] { new LightmapData { lightmapColor = lightmap } } : new LightmapData[0];
                for (int i = 0; i < renderers.Count; i++)
                {
                    renderers[i].lightmapIndex = lm ? 0 : -1;
                    renderers[i].lightmapScaleOffset = new Vector4(0.25f, 0.25f, 0.25f * (i % 4), 0.25f * ((i / 4) % 4));
                }
                var pixels = Render(cam, Path.Combine(outDir, setup + ".png"));
                if (!firstSetup) report.Append(",\n");
                firstSetup = false;
                report.Append(" \"").Append(setup).Append("\":[");
                for (int i = 0; i < names.Count; i++)
                {
                    if (i > 0) report.Append(',');
                    report.Append("{\"name\":\"").Append(names[i]).Append("\",\"sphere\":").Append(Stats(cam, pixels, renderers[2 * i]))
                          .Append(",\"floor\":").Append(Stats(cam, pixels, renderers[2 * i + 1])).Append('}');
                }
                report.Append(']');
            }
            report.Append("\n},\"graphicsDevice\":\"").Append(SystemInfo.graphicsDeviceType).Append(' ').Append(SystemInfo.graphicsDeviceVersion.Replace("\"", "'"))
                  .Append("\",\"renderer\":\"").Append(SystemInfo.graphicsDeviceName.Replace("\"", "'")).Append("\"}\n");
            File.WriteAllText(Path.Combine(outDir, "report.json"), report.ToString());
            Debug.Log("[Stage371Render] wrote " + outDir);
        }

        static Material MakeMaterial(string src, Texture2D tex)
        {
            if (src.StartsWith("shader:"))
            {
                var sh = Shader.Find(src.Substring(7));
                if (!sh) return null;
                var m = new Material(sh);
                if (tex && m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
                if (m.HasProperty("_Color")) m.SetColor("_Color", new Color(0.9f, 0.85f, 0.7f, 1));
                return m;
            }
            if (src.StartsWith("mat:"))
            {
                string[] parts = src.Substring(4).Split('|');
                var asset = AssetDatabase.LoadAssetAtPath<Material>(parts[0]);
                if (!asset) return null;
                if (parts.Length == 1) return asset;
                var sh = Shader.Find(parts[1]);
                if (!sh) return null;
                var copy = new Material(asset) { shader = sh };
                return copy;
            }
            return null;
        }

        static Mesh WithUV2(Mesh src)
        {
            var m = UnityEngine.Object.Instantiate(src);
            m.uv2 = m.uv;
            return m;
        }

        static Color32[] Render(Camera cam, string file)
        {
            var rt = new RenderTexture(W, H, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(W, H, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            t.Apply();
            File.WriteAllBytes(file, t.EncodeToPNG());
            var px = t.GetPixels32();
            RenderTexture.active = null;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(t);
            return px;
        }

        // Mean colour over a square around the projected centre of a renderer's bounds (viewport -> render target pixels).
        static string Stats(Camera cam, Color32[] px, Renderer r)
        {
            var b = r.bounds;
            Vector3 vc = cam.WorldToViewportPoint(b.center);
            var c = new Vector2(vc.x * W, vc.y * H);
            float rad = 0;
            foreach (var s in new[] { Vector3.right, Vector3.up, Vector3.forward })
            {
                var v = cam.WorldToViewportPoint(b.center + Vector3.Scale(s, b.extents));
                rad = Mathf.Max(rad, Vector2.Distance(c, new Vector2(v.x * W, v.y * H)));
            }
            int r0 = Mathf.Max(2, (int)(rad * 0.35f));
            double sr = 0, sg = 0, sb = 0; int n = 0;
            for (int y = (int)c.y - r0; y <= (int)c.y + r0; y++)
                for (int x = (int)c.x - r0; x <= (int)c.x + r0; x++)
                {
                    if (x < 0 || y < 0 || x >= W || y >= H) continue;
                    var p = px[y * W + x]; sr += p.r; sg += p.g; sb += p.b; n++;
                }
            if (n == 0) return "null";
            return "[" + F((float)(sr / n / 255)) + "," + F((float)(sg / n / 255)) + "," + F((float)(sb / n / 255)) + "]";
        }
    }
}
