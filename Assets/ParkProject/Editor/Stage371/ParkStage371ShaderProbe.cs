// Stage37.1 shader probe: compiles shaders through the editor's own shader compiler for one platform and dumps
// the compiler's reflection (constant buffers, texture bindings, vertex inputs) and the produced program text.
// Read-only: it writes only under Logs/Stage371_ShaderProbe.
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

namespace ParkProject.EditorTools
{
    public static class ParkStage371ShaderProbe
    {
        static string Arg(string name, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        // -probeShaders "A;B" -probeKeywords "K1 K2|K3" (variants separated by |) -probePlatform OpenGLCore|GLES3x
        public static void RunBatch()
        {
            string outDir = Path.GetFullPath("Logs/Stage371_ShaderProbe");
            Directory.CreateDirectory(outDir);
            var platform = (ShaderCompilerPlatform)Enum.Parse(typeof(ShaderCompilerPlatform), Arg("-probePlatform", "OpenGLCore"));
            var shaders = Arg("-probeShaders", "").Split(';').Where(s => s.Length > 0).ToArray();
            var variants = Arg("-probeKeywords", "").Split('|').Select(v => v.Split(' ').Where(k => k.Length > 0).ToArray()).ToArray();
            var log = new StringBuilder();
            foreach (var name in shaders)
            {
                var shader = Shader.Find(name);
                log.AppendLine("=== " + name + " found=" + (shader != null));
                if (!shader) continue;
                foreach (var m in ShaderUtil.GetShaderMessages(shader))
                    log.AppendLine("  message " + m.severity + " " + m.platform + " line " + m.line + ": " + m.message + " " + m.messageDetails);
                var data = ShaderUtil.GetShaderData(shader);
                for (int si = 0; si < data.SubshaderCount; si++)
                {
                    var sub = data.GetSubshader(si);
                    for (int pi = 0; pi < sub.PassCount; pi++)
                    {
                        var pass = sub.GetPass(pi);
                        foreach (var kw in variants)
                        {
                            foreach (var stage in new[] { ShaderType.Vertex, ShaderType.Fragment })
                            {
                                var r = pass.CompileVariant(stage, kw, platform, BuildTarget.StandaloneLinux64);
                                string tag = $"{name.Replace('/', '_')}_s{si}p{pi}_{stage}_{string.Join("_", kw)}";
                                log.AppendLine($"-- {tag} success={r.Success}");
                                foreach (var m in r.Messages) log.AppendLine("   msg " + m.severity + " line " + m.line + ": " + m.message + " " + m.messageDetails);
                                if (r.ConstantBuffers != null)
                                    foreach (var cb in r.ConstantBuffers)
                                    {
                                        log.AppendLine($"   cbuffer {cb.Name} size {cb.Size}");
                                        foreach (var f in cb.Fields)
                                            log.AppendLine($"     {f.Name} idx {f.Index} {f.ConstantType} {f.DataType} {f.Rows}x{f.Columns} arr {f.ArraySize}");
                                    }
                                if (r.TextureBindings != null)
                                    foreach (var t in r.TextureBindings)
                                        log.AppendLine($"   texture {t.Name} idx {t.Index} sampler {t.SamplerIndex} dim {t.Dim} arr {t.ArraySize}");
                                if (r.Attributes != null) log.AppendLine("   attributes " + string.Join(",", r.Attributes));
                                if (r.ShaderData != null) File.WriteAllBytes(Path.Combine(outDir, tag + ".bin"), r.ShaderData);
                                var pre = pass.PreprocessVariant(stage, kw, platform, BuildTarget.StandaloneLinux64, true);
                                if (pre.Success) File.WriteAllText(Path.Combine(outDir, tag + ".pre.txt"), pre.PreprocessedCode);
                                else foreach (var m in pre.Messages) log.AppendLine("   preprocess msg " + m.message);
                            }
                        }
                    }
                }
            }
            File.WriteAllText(Path.Combine(outDir, "probe.txt"), log.ToString());
            Debug.Log("[Stage371ShaderProbe]\n" + log);
        }
    }
}
