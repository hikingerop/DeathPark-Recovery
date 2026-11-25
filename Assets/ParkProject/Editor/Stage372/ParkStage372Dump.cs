// Stage37.2: read-only dump of the imported Recovery372 assets as Unity sees them (sprites, fonts, clips, controllers,
// avatars, mixer, navmesh, light probes, cubemaps, meshes, timelines, post-processing), for comparison with the APK by
// Tools/Stage372/verify_unity_dump.py. Also writes Unity's own HumanTrait muscle names.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Audio;

namespace ParkProject.EditorTools
{
    public static class ParkStage372Dump
    {
        const string Root = "Assets/ParkProject/Recovery372";
        static string F(float v) => float.IsNaN(v) ? "\"NaN\"" : float.IsInfinity(v) ? (v > 0 ? "\"Infinity\"" : "\"-Infinity\"") : v.ToString("R", CultureInfo.InvariantCulture);
        static string S(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"";
        static string V2(Vector2 v) => $"[{F(v.x)},{F(v.y)}]";
        static string V4(Vector4 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)},{F(v.w)}]";
        static string R(Rect r) => $"[{F(r.x)},{F(r.y)},{F(r.width)},{F(r.height)}]";

        public static void RunBatch()
        {
            try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static IEnumerable<string> Assets(string filter, string sub) =>
            AssetDatabase.FindAssets(filter, new[] { Root + "/" + sub }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p);

        public static void Run()
        {
            var sb = new StringBuilder("{\n");
            sb.Append("\"muscleNames\":[").Append(string.Join(",", HumanTrait.MuscleName.Select(S))).Append("],\n");
            // sprites
            sb.Append("\"sprites\":{");
            bool first = true;
            foreach (var p in Assets("t:Sprite", "UI/Sprites"))
            {
                var s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                if (!first) sb.Append(",\n"); first = false;
                if (!s) { sb.Append(S(p)).Append(":null"); continue; }
                string tr; try { tr = R(s.textureRect); } catch (Exception e) { tr = S("ERR " + e.Message); }
                sb.Append(S(p)).Append(":{\"name\":").Append(S(s.name)).Append(",\"rect\":").Append(R(s.rect)).Append(",\"pivot\":").Append(V2(s.pivot))
                  .Append(",\"border\":").Append(V4(s.border)).Append(",\"ppu\":").Append(F(s.pixelsPerUnit)).Append(",\"packed\":").Append(s.packed ? "true" : "false")
                  .Append(",\"packingMode\":").Append((int)s.packingMode).Append(",\"texture\":").Append(S(s.texture ? AssetDatabase.GetAssetPath(s.texture) : null))
                  .Append(",\"textureRect\":").Append(tr).Append(",\"textureRectOffset\":").Append(V2(s.textureRectOffset))
                  .Append(",\"vertices\":").Append(s.vertices.Length).Append(",\"triangles\":").Append(s.triangles.Length)
                  .Append(",\"outerUV\":").Append(V4(UnityEngine.Sprites.DataUtility.GetOuterUV(s))).Append(",\"innerUV\":").Append(V4(UnityEngine.Sprites.DataUtility.GetInnerUV(s)))
                  .Append(",\"padding\":").Append(V4(UnityEngine.Sprites.DataUtility.GetPadding(s))).Append(",\"physicsShapes\":").Append(s.GetPhysicsShapeCount()).Append('}');
            }
            sb.Append("},\n\"fonts\":{");
            first = true;
            foreach (var p in Assets("t:Font", "UI/Fonts"))
            {
                var f = AssetDatabase.LoadAssetAtPath<Font>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(":{\"name\":").Append(S(f.name)).Append(",\"fontNames\":[").Append(string.Join(",", f.fontNames.Select(S))).Append("],\"fontSize\":").Append(f.fontSize)
                  .Append(",\"lineHeight\":").Append(f.lineHeight).Append(",\"dynamic\":").Append(f.dynamic ? "true" : "false").Append('}');
            }
            var builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            sb.Append("},\n\"builtinFont\":{\"name\":").Append(S(builtin ? builtin.name : null)).Append(",\"fileID\":");
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(builtin, out string bg, out long bl); sb.Append(bl).Append(",\"guid\":").Append(S(bg)).Append("},\n");
            sb.Append("\"builtinSprites\":{");
            first = true;
            foreach (var n in new[] { "UI/Skin/UISprite.psd", "UI/Skin/Background.psd", "UI/Skin/InputFieldBackground.psd", "UI/Skin/Checkmark.psd", "UI/Skin/DropdownArrow.psd", "UI/Skin/UIMask.psd", "UI/Skin/Knob.psd" })
            {
                var s = AssetDatabase.GetBuiltinExtraResource<Sprite>(n);
                if (!first) sb.Append(",\n"); first = false;
                long id = 0; string g = null; if (s) AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s, out g, out id);
                sb.Append(S(n)).Append(s ? $":{{\"name\":{S(s.name)},\"fileID\":{id},\"guid\":{S(g)},\"rect\":{R(s.rect)},\"border\":{V4(s.border)},\"ppu\":{F(s.pixelsPerUnit)},\"pivot\":{V2(s.pivot)}}}" : ":null");
            }
            // clips
            sb.Append("},\n\"clips\":{");
            first = true;
            foreach (var p in Assets("t:AnimationClip", "Animation/Clips"))
            {
                var c = AssetDatabase.LoadAssetAtPath<AnimationClip>(p);
                if (!first) sb.Append(",\n"); first = false;
                if (!c) { sb.Append(S(p)).Append(":null"); continue; }
                var b = AnimationUtility.GetCurveBindings(c); var ob = AnimationUtility.GetObjectReferenceCurveBindings(c);
                var st = AnimationUtility.GetAnimationClipSettings(c);
                int keys = b.Sum(x => AnimationUtility.GetEditorCurve(c, x)?.length ?? 0);
                sb.Append(S(p)).Append(":{\"name\":").Append(S(c.name)).Append(",\"length\":").Append(F(c.length)).Append(",\"frameRate\":").Append(F(c.frameRate))
                  .Append(",\"legacy\":").Append(c.legacy ? "true" : "false").Append(",\"human\":").Append(c.humanMotion ? "true" : "false").Append(",\"empty\":").Append(c.empty ? "true" : "false")
                  .Append(",\"wrap\":").Append((int)c.wrapMode).Append(",\"events\":").Append(AnimationUtility.GetAnimationEvents(c).Length)
                  .Append(",\"bindings\":").Append(b.Length).Append(",\"pptrBindings\":").Append(ob.Length).Append(",\"keys\":").Append(keys)
                  .Append(",\"loop\":").Append(st.loopTime ? "true" : "false").Append(",\"start\":").Append(F(st.startTime)).Append(",\"stop\":").Append(F(st.stopTime))
                  .Append(",\"missingScripts\":").Append(b.Count(x => x.type == typeof(MonoBehaviour))).Append('}');
            }
            sb.Append("},\n\"controllers\":{");
            first = true;
            foreach (var p in Assets("t:AnimatorController", "Animation/Controllers"))
            {
                var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(p);
                if (!first) sb.Append(",\n"); first = false;
                var states = c.layers.SelectMany(l => l.stateMachine.states).ToArray();
                sb.Append(S(p)).Append(":{\"name\":").Append(S(c.name)).Append(",\"layers\":").Append(c.layers.Length)
                  .Append(",\"parameters\":[").Append(string.Join(",", c.parameters.Select(x => S(x.name + ":" + x.type)))).Append("]")
                  .Append(",\"states\":[").Append(string.Join(",", states.Select(x => S(x.state.name + "|" + (x.state.motion ? AssetDatabase.GetAssetPath(x.state.motion) : "") + "|" + x.state.transitions.Length)))).Append("]")
                  .Append(",\"anyTransitions\":").Append(c.layers.Sum(l => l.stateMachine.anyStateTransitions.Length)).Append(",\"clips\":").Append(c.animationClips.Length).Append('}');
            }
            sb.Append("},\n\"avatars\":{");
            first = true;
            foreach (var p in Assets("t:Avatar", "Animation/Avatars"))
            {
                var a = AssetDatabase.LoadAssetAtPath<Avatar>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(a ? $":{{\"name\":{S(a.name)},\"valid\":{(a.isValid ? "true" : "false")},\"human\":{(a.isHuman ? "true" : "false")},\"humanBones\":{a.humanDescription.human?.Length ?? 0},\"skeleton\":{a.humanDescription.skeleton?.Length ?? 0}}}" : ":null");
            }
            sb.Append("},\n\"mixer\":");
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(Assets("t:AudioMixer", "Audio").FirstOrDefault() ?? "");
            if (mixer)
            {
                var groups = mixer.FindMatchingGroups("");
                sb.Append("{\"name\":").Append(S(mixer.name)).Append(",\"groups\":[");
                sb.Append(string.Join(",", groups.Select(g => { var so = new SerializedObject(g); return S(g.name + "|" + so.FindProperty("m_GroupID")?.stringValue); })));
                var snaps = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(mixer)).OfType<AudioMixerSnapshot>().ToArray();
                sb.Append("],\"snapshots\":[").Append(string.Join(",", snaps.Select(x => S(x.name)))).Append("]");
                float sv = 0; bool okS = mixer.GetFloat("SoundVolume", out sv); float mv = 0; bool okM = mixer.GetFloat("MusicVolume", out mv);
                sb.Append(",\"SoundVolume\":").Append(okS ? F(sv) : "null").Append(",\"MusicVolume\":").Append(okM ? F(mv) : "null").Append('}');
            }
            else sb.Append("null");
            sb.Append(",\n\"navmesh\":{");
            first = true;
            foreach (var p in Assets("t:NavMeshData", "SceneData/NavMesh"))
            {
                var n = AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(n ? $":{{\"bounds\":\"{n.sourceBounds}\"}}" : ":null");
            }
            sb.Append("},\n\"lightProbes\":{");
            first = true;
            foreach (var p in Assets("t:LightProbes", "SceneData/LightProbes"))
            {
                var n = AssetDatabase.LoadAssetAtPath<LightProbes>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(n ? $":{{\"count\":{n.count},\"cells\":{n.cellCount}}}" : ":null");
            }
            sb.Append("},\n\"cubemaps\":{");
            first = true;
            foreach (var p in Assets("t:Cubemap", "SceneData/Cubemaps"))
            {
                var n = AssetDatabase.LoadAssetAtPath<Cubemap>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(n ? $":{{\"size\":{n.width},\"format\":\"{n.format}\",\"mips\":{n.mipmapCount}}}" : ":null");
            }
            sb.Append("},\n\"meshes\":{");
            first = true;
            foreach (var p in Assets("t:Mesh", "SceneData/Meshes"))
            {
                var n = AssetDatabase.LoadAssetAtPath<Mesh>(p);
                if (!first) sb.Append(",\n"); first = false;
                sb.Append(S(p)).Append(n ? $":{{\"name\":{S(n.name)},\"vertices\":{n.vertexCount},\"submeshes\":{n.subMeshCount}}}" : ":null");
            }
            sb.Append("}\n}\n");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/Stage372_Dump.json", sb.ToString());
            Debug.Log("[Stage372Dump] written");
        }
    }
}
