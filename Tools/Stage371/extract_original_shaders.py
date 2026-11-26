#!/usr/bin/env python3
"""Stage37.1: restore the game's own (non-built-in) shaders from the APK as ShaderLab files with the original GLSL.

For every target Shader object this tool reads, with UnityPy, from the joined APK asset files:
  * m_ParsedForm  -> Properties (names, descriptions, attributes, flags, defaults), SubShader tags and LOD, every Pass
                     (name, tags, render state: cull, ztest, zwrite, zclip, blend, blendop, colormask, offset,
                     alphatomask, conservative, stencil), Fallback, CustomEditor;
  * the GLES3x platform blob (platform 9, LZ4 blocks) -> the kShaderGpuProgramGLES3 program text of every variant
                     of every pass (the vertex slot holds both stages, as #ifdef VERTEX / #ifdef FRAGMENT sections).
It writes one .shader per target. Each pass is a GLSLPROGRAM block that contains every original variant byte-for-byte,
each inside one '#if <exact keyword set>' branch. The only text that does not come from the APK is listed in the
file header: comments, '#pragma multi_compile' lines that declare the keywords seen in the variants, and the
'#if/#elif/#else/#error/#endif' lines that select a variant. Nothing inside a variant is changed.

Usage:
  python3 -I Tools/Stage371/extract_original_shaders.py <apkDir> <outShaderDir> <manifestJson>
  python3 -I Tools/Stage371/extract_original_shaders.py --check <apkDir> <outShaderDir> <manifestJson>
     (--check regenerates in memory and fails if any committed file differs)
  python3 -I Tools/Stage371/extract_original_shaders.py --reference <apkDir> <editorProbeDir>
     (verification only: the APK's GLES3 Mobile/Diffuse, renamed, to compare with the editor's built-in compile)
"""
import hashlib
import itertools
import json
import os
import struct
import sys

import lz4.block
import UnityPy

TOOL_VERSION = 1
GLES3X_PLATFORM = 9            # ShaderCompilerPlatform.GLES3Plus
GPU_PROGRAM_GLES3 = 4          # ShaderGpuProgramType.GLES3
PROGRAM_BLOB_VERSION = 202012090
# Every INSTANCING_ON stage text starts with this guard. The editor's GL runtime rewrites each occurrence of the
# name after the first #ifndef/#define pair of a source with the instance array size, so a source that holds more
# than one copy of the guard breaks (#ifndef 2). The generator therefore moves the (identical) guard out of every
# variant to the top of its stage section, once. This is the only change made to the original program text.
INSTANCING_SIZE = "UNITY_RUNTIME_INSTANCING_ARRAY_SIZE"
INSTANCING_GUARD = "#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE\n\t#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2\n#endif\n"

# Verification only: a Unity built-in shader whose GLES3 code from the APK can be rendered next to the editor's own
# compile of the same built-in source (same Unity version). Written by --reference into an Editor folder, renamed.
REFERENCE_TARGETS = [
    ("sharedassets2.assets", 123, "Mobile/Diffuse", "APK_Mobile_Diffuse.shader", "Hidden/Stage371/APK Mobile Diffuse"),
]

# The scene materials reference these Shader objects (resolved from every APK Material's m_Shader PPtr).
TARGETS = [
    ("globalgamemanagers.assets", 4, "Mobile/DiffuseX", "Mobile_DiffuseX.shader"),
    ("sharedassets0.assets", 953, "EG/Diffuse", "EG_Diffuse.shader"),
    ("sharedassets2.assets", 129, "EG/Diffuse Color", "EG_Diffuse_Color.shader"),
    ("sharedassets2.assets", 127, "EG/Cutout", "EG_Cutout.shader"),
    ("sharedassets2.assets", 128, "EG/Normal Specular", "EG_Normal_Specular.shader"),
    ("sharedassets4.assets", 275, "EG/Specular", "EG_Specular.shader"),
]

CULL = {0: "Off", 1: "Front", 2: "Back"}
COMPARE = {0: "Disabled", 1: "Never", 2: "Less", 3: "Equal", 4: "LEqual", 5: "Greater", 6: "NotEqual", 7: "GEqual", 8: "Always"}
BLEND = {0: "Zero", 1: "One", 2: "DstColor", 3: "SrcColor", 4: "OneMinusDstColor", 5: "SrcAlpha", 6: "OneMinusSrcColor",
         7: "DstAlpha", 8: "OneMinusDstAlpha", 9: "SrcAlphaSaturate", 10: "OneMinusSrcAlpha"}
BLENDOP = {0: "Add", 1: "Sub", 2: "RevSub", 3: "Min", 4: "Max"}
STENCILOP = {0: "Keep", 1: "Zero", 2: "Replace", 3: "IncrSat", 4: "DecrSat", 5: "Invert", 6: "IncrWrap", 7: "DecrWrap"}
PROP_TYPE = {0: "Color", 1: "Vector", 2: "Float", 3: "Range", 4: "Texture", 5: "Int"}
TEX_DIM = {1: "Any", 2: "2D", 3: "3D", 4: "Cube", 5: "2DArray", 6: "CubeArray"}
PROP_FLAGS = [(1, "HideInInspector"), (2, "PerRendererData"), (4, "NoScaleOffset"), (8, "Normal"), (16, "HDR"),
              (32, "Gamma"), (64, "NonModifiableTextureData"), (128, "MainTexture"), (256, "MainColor")]


def f32(x):
    """Shortest decimal text that parses back to the same float32."""
    want = struct.pack("<f", x)
    for p in range(1, 12):
        s = f"{x:.{p}g}"
        if struct.pack("<f", float(s)) == want:
            return s
    raise ValueError(x)


def q(s):
    if '"' in s:
        raise ValueError("quote in ShaderLab string: " + s)
    return '"' + s + '"'


def sha256(b):
    return hashlib.sha256(b).hexdigest()


def load_shader(apk, file, path_id):
    path = os.path.join(apk, file)
    env = UnityPy.load(path)
    for o in env.objects:
        if o.path_id == path_id:
            assert o.type.name == "Shader", (file, path_id, o.type.name)
            return o.read_typetree(), sha256(open(path, "rb").read()), o.assets_file.unity_version
    raise KeyError((file, path_id))


def platform_segments(t, platform):
    pi = list(t["platforms"]).index(platform)
    blob = bytes(t["compressedBlob"])
    segs = []
    for off, cl, dl in zip(t["offsets"][pi], t["compressedLengths"][pi], t["decompressedLengths"][pi]):
        seg = lz4.block.decompress(blob[off:off + cl], uncompressed_size=dl)
        assert len(seg) == dl
        segs.append(seg)
    return segs


def blob_entries(seg):
    n = struct.unpack_from("<I", seg, 0)[0]
    return [struct.unpack_from("<III", seg, 4 + 12 * i) for i in range(n)]


def read_program(b):
    """kShaderGpuProgram entry (blob version 202012090): version, type, 16 bytes of stats, keywords, code bytes."""
    version, ptype = struct.unpack_from("<ii", b, 0)
    assert version == PROGRAM_BLOB_VERSION, version
    p = 0x18
    nk = struct.unpack_from("<i", b, p)[0]
    p += 4
    kws = []
    for _ in range(nk):
        n = struct.unpack_from("<i", b, p)[0]
        p += 4
        kws.append(b[p:p + n].decode("ascii"))
        p = (p + n + 3) & ~3
    n = struct.unpack_from("<i", b, p)[0]
    p += 4
    code = b[p:p + n]
    assert len(code) == n
    return ptype, kws, code


def split_stages(text):
    """An hlslcc GLES3 program is exactly '#ifdef VERTEX\n' V '\n#endif\n#ifdef FRAGMENT\n' F '\n#endif\n'.
    Returns (V, F); asserts the split is exact (byte-for-byte reassembly) and both bodies are #if-balanced."""
    head, mid, tail = "#ifdef VERTEX\n", "\n#endif\n#ifdef FRAGMENT\n", "\n#endif\n"
    assert text.startswith(head) and text.endswith(tail) and text.count(mid) == 1, "unexpected program layout"
    v, f = text[len(head):-len(tail)].split(mid)
    assert head + v + mid + f + tail == text
    for body in (v, f):
        depth = 0
        for line in body.split("\n"):
            ls = line.strip()
            if ls.startswith(("#if ", "#ifdef ", "#ifndef ")):
                depth += 1
            elif ls.startswith("#endif"):
                depth -= 1
                assert depth >= 0
        assert depth == 0, "stage body is not #if-balanced"
    return v, f


def join_stages(v, f):
    return "#ifdef VERTEX\n" + v + "\n#endif\n#ifdef FRAGMENT\n" + f + "\n#endif\n"


def state_value(field, names):
    """A serialized ShaderLab state value: a constant, or a [_Property] reference."""
    if field["name"] != "<noninit>":
        return "[" + field["name"] + "]"
    return names[int(field["val"])] if names is not None else f32(field["val"])


def color_mask(field):
    if field["name"] != "<noninit>":
        return "[" + field["name"] + "]"
    v = int(field["val"])
    if v == 0:
        return "0"
    return "".join(c for bit, c in ((8, "R"), (4, "G"), (2, "B"), (1, "A")) if v & bit)


def emit_properties(props):
    out = ["Properties {"]
    for p in props:
        attrs = list(p["m_Attributes"])
        for bit, name in PROP_FLAGS:
            if p["m_Flags"] & bit:
                attrs.append(name)
        unknown = p["m_Flags"] & ~sum(b for b, _ in PROP_FLAGS)
        assert unknown == 0, p
        prefix = "".join(f"[{a}]" for a in attrs)
        d = [p[f"m_DefValue[{i}]"] for i in range(4)]
        t = p["m_Type"]
        if t == 0:
            decl, val = "Color", "(" + ",".join(f32(x) for x in d) + ")"
        elif t == 1:
            decl, val = "Vector", "(" + ",".join(f32(x) for x in d) + ")"
        elif t == 2:
            decl, val = "Float", f32(d[0])
        elif t == 3:
            decl, val = f"Range({f32(d[1])}, {f32(d[2])})", f32(d[0])
        elif t == 4:
            decl, val = TEX_DIM[p["m_DefTexture"]["m_TexDim"]], q(p["m_DefTexture"]["m_DefaultName"]) + " {}"
        elif t == 5:
            decl, val = "Int", f32(d[0])
        else:
            raise ValueError(p)
        out.append(f" {prefix}{p['m_Name']} ({q(p['m_Description'])}, {decl}) = {val}")
    out.append("}")
    return out


def emit_tags(tags, indent):
    if not tags:
        return []
    return [indent + "Tags { " + " ".join(f"{q(k)}={q(v)}" for k, v in tags) + " }"]


def emit_state(st, indent):
    out = []
    out.append(f"{indent}Cull {state_value(st['culling'], CULL)}")
    out.append(f"{indent}ZTest {state_value(st['zTest'], COMPARE)}")
    out.append(f"{indent}ZWrite {state_value(st['zWrite'], {0: 'Off', 1: 'On'})}")
    out.append(f"{indent}ZClip {state_value(st['zClip'], {0: 'False', 1: 'True'})}")
    if st["conservative"]["val"] != 0 or st["conservative"]["name"] != "<noninit>":
        out.append(f"{indent}Conservative {state_value(st['conservative'], {0: 'False', 1: 'True'})}")
    rts = [st[f"rtBlend{i}"] for i in range(8)]
    targets = range(8) if st["rtSeparateBlend"] else [None]
    for i in targets:
        b = rts[i or 0]
        rt = "" if i is None else f"{i} "
        out.append(f"{indent}Blend {rt}{state_value(b['srcBlend'], BLEND)} {state_value(b['destBlend'], BLEND)}, "
                   f"{state_value(b['srcBlendAlpha'], BLEND)} {state_value(b['destBlendAlpha'], BLEND)}")
        out.append(f"{indent}BlendOp {rt}{state_value(b['blendOp'], BLENDOP)}, {state_value(b['blendOpAlpha'], BLENDOP)}")
        out.append(f"{indent}ColorMask {color_mask(b['colMask'])}{'' if i is None else ' ' + str(i)}")
    if not st["rtSeparateBlend"]:
        # Without per-target blending only rtBlend0 is declared; targets 1..7 keep the serialized defaults. Prove it.
        default_rt = {"srcBlend": 1.0, "destBlend": 0.0, "srcBlendAlpha": 1.0, "destBlendAlpha": 0.0, "blendOp": 0.0, "blendOpAlpha": 0.0, "colMask": 15.0}
        for i in range(1, 8):
            assert rts[i] == rts[0] or ({k: v["val"] for k, v in rts[i].items()} == default_rt and all(v["name"] == "<noninit>" for v in rts[i].values())), ("rtBlend", i)
    out.append(f"{indent}Offset {state_value(st['offsetFactor'], None)}, {state_value(st['offsetUnits'], None)}")
    out.append(f"{indent}AlphaToMask {state_value(st['alphaToMask'], {0: 'Off', 1: 'On'})}")
    # Stencil: the serialized default (ref 0, masks 255, Always/Keep) is what a pass without a Stencil block stores.
    default_op = {"pass": 0.0, "fail": 0.0, "zFail": 0.0, "comp": 8.0}
    ops = {k: st[k] for k in ("stencilOp", "stencilOpFront", "stencilOpBack")}
    is_default = (st["stencilRef"] == {"val": 0.0, "name": "<noninit>"} and st["stencilReadMask"] == {"val": 255.0, "name": "<noninit>"}
                  and st["stencilWriteMask"] == {"val": 255.0, "name": "<noninit>"}
                  and all({k: v["val"] for k, v in o.items()} == default_op and all(v["name"] == "<noninit>" for v in o.values()) for o in ops.values()))
    if not is_default:
        out.append(f"{indent}Stencil {{")
        out.append(f"{indent} Ref {state_value(st['stencilRef'], None)}")
        out.append(f"{indent} ReadMask {state_value(st['stencilReadMask'], None)}")
        out.append(f"{indent} WriteMask {state_value(st['stencilWriteMask'], None)}")
        for key, suffix in (("stencilOpFront", "Front"), ("stencilOpBack", "Back")):
            o = ops[key]
            out.append(f"{indent} Comp{suffix} {state_value(o['comp'], COMPARE)}")
            out.append(f"{indent} Pass{suffix} {state_value(o['pass'], STENCILOP)}")
            out.append(f"{indent} Fail{suffix} {state_value(o['fail'], STENCILOP)}")
            out.append(f"{indent} ZFail{suffix} {state_value(o['zFail'], STENCILOP)}")
        out.append(f"{indent}}}")
    assert st["fogMode"] == -1, "legacy fixed-function fog state is not supported"
    assert st["lighting"] is False, "legacy fixed-function lighting state is not supported"
    return out


def keyword_pragmas(variants):
    """#pragma multi_compile lines that declare exactly the keywords that occur in the pass's variants.
    A keyword present in every variant is declared alone (always on). A set of keywords of which every variant has
    exactly one is declared as one group without '__'. Every other keyword is declared as '__ KEYWORD'."""
    sets = [frozenset(v) for v in variants]
    allk = sorted(set().union(*sets))
    always = [k for k in allk if all(k in s for s in sets)]
    rest = [k for k in allk if k not in always]
    groups = []
    remaining = list(rest)
    while True:
        best = None
        for r in range(len(remaining), 1, -1):
            for combo in itertools.combinations(remaining, r):
                c = set(combo)
                if all(len(s & c) == 1 for s in sets):
                    best = combo
                    break
            if best:
                break
        if not best:
            break
        groups.append(list(best))
        remaining = [k for k in remaining if k not in best]
    lines = [f"#pragma multi_compile {k}" for k in always]
    lines += ["#pragma multi_compile " + " ".join(g) for g in groups]
    lines += [f"#pragma multi_compile __ {k}" for k in remaining]
    declared = always + [k for g in groups for k in g] + remaining
    return lines, declared


def variant_condition(kws, declared):
    on = set(kws)
    return " && ".join(("defined(" if k in on else "!defined(") + k + ")" for k in declared)


def build(apk, file, path_id, expect_name, shader_name=None):
    t, file_sha, unity_version = load_shader(apk, file, path_id)
    pf = t["m_ParsedForm"]
    assert pf["m_Name"] == expect_name, (pf["m_Name"], expect_name)
    segs = platform_segments(t, GLES3X_PLATFORM)
    assert len(segs) == 1, "multi-segment GLES3 blobs are not handled"
    seg = segs[0]
    entries = blob_entries(seg)
    keyword_names = pf["m_KeywordNames"]
    manifest = {"shader": expect_name, "sourceFile": file, "sourceFileSha256": file_sha, "pathId": path_id,
                "unityVersion": unity_version, "gles3BlobSha256": sha256(seg), "gles3BlobEntries": len(entries),
                "fallback": pf["m_FallbackName"], "passes": []}

    lines = []
    lines.append(f"// Restored from the APK by Tools/Stage371/extract_original_shaders.py (v{TOOL_VERSION}). Regenerate, do not edit.")
    lines.append(f"// Source: {file} path_id {path_id}, Shader {q(expect_name)}, built with Unity {unity_version}.")
    lines.append(f"// GLES3x platform blob (LZ4-decompressed) sha256 {sha256(seg)}.")
    lines.append("// From m_ParsedForm: Properties, SubShader Tags/LOD, every Pass (Name, Tags, render state), Fallback.")
    lines.append("// From the GLES3 programs: every variant's GLSL text, byte-for-byte. An hlslcc GLES3 program is")
    lines.append("// '#ifdef VERTEX' <vertex text> '#endif' '#ifdef FRAGMENT' <fragment text> '#endif'; the editor's GLSLPROGRAM")
    lines.append("// compiler lifts those two sections out of their context, so each pass has one '#ifdef VERTEX' and one")
    lines.append("// '#ifdef FRAGMENT' section and, inside each, one '#if' branch per variant holding that variant's stage text.")
    lines.append("// Not from the APK: these comments, the '#pragma multi_compile' lines (they declare the keywords seen in")
    lines.append("// the variants), and the '#ifdef/#if/#elif/#else/#error/#endif' lines that select the stage and variant.")
    lines.append("// One change to program text: in INSTANCING_ON variants the 3-line UNITY_RUNTIME_INSTANCING_ARRAY_SIZE guard")
    lines.append("// (identical in all of them) is moved to the top of its stage section, because the editor GL runtime rewrites")
    lines.append("// every use of that name after the first #ifndef/#define pair in a source. The manifest records each move.")
    if shader_name:
        lines.append(f"// VERIFICATION REFERENCE ONLY: renamed to {q(shader_name)} so it can be compared with the editor's built-in {q(expect_name)}.")
    lines.append(f"Shader {q(shader_name or expect_name)} {{")
    lines += emit_properties(pf["m_PropInfo"]["m_Props"])
    for si, ss in enumerate(pf["m_SubShaders"]):
        lines.append("SubShader {")
        lines += emit_tags(ss["m_Tags"]["tags"], " ")
        lines.append(f" LOD {ss['m_LOD']}")
        for pi, ps in enumerate(ss["m_Passes"]):
            assert ps["m_Type"] == 0, "only normal passes are handled"
            st = ps["m_State"]
            assert st["m_LOD"] == ss["m_LOD"]
            assert ps["m_ProgramMask"] == 6, ps["m_ProgramMask"]  # vertex + fragment
            for stage in ("progGeometry", "progHull", "progDomain", "progRayTracing", "progFragment"):
                assert all(len(x) == 0 for x in ps[stage]["m_PlayerSubPrograms"]), stage
            tiers = ps["progVertex"]["m_PlayerSubPrograms"]
            key = lambda lst: [(x["m_BlobIndex"], x["m_GpuProgramType"], tuple(x["m_KeywordIndices"])) for x in lst]
            nonempty = [tl for tl in tiers if tl]
            assert all(key(tl) == key(nonempty[0]) for tl in nonempty), "graphics tiers differ"
            gles = [x for x in nonempty[0] if x["m_GpuProgramType"] == GPU_PROGRAM_GLES3]
            variants = []
            for sp in gles:
                off, ln, segi = entries[sp["m_BlobIndex"]]
                assert segi == 0
                ptype, kws, code = read_program(seg[off:off + ln])
                assert ptype == GPU_PROGRAM_GLES3
                assert sorted(kws) == sorted(keyword_names[i] for i in sp["m_KeywordIndices"])
                text = code.decode("ascii")
                assert "ENDGLSL" not in text and "#pragma" not in text
                assert text.startswith("#ifdef VERTEX\n") and "\n#ifdef FRAGMENT\n" in text
                variants.append((sorted(kws), text, sp["m_BlobIndex"]))
            assert len({tuple(k) for k, _, _ in variants}) == len(variants), "duplicate keyword set"
            pragmas, declared = keyword_pragmas([k for k, _, _ in variants])
            lines.append(" Pass {")
            lines.append(f"  Name {q(st['m_Name'])}")
            lines += emit_tags(st["m_Tags"]["tags"], "  ")
            lines += emit_state(st, "  ")
            lines.append("GLSLPROGRAM")
            lines += pragmas
            pinfo = {"pass": pi, "name": st["m_Name"], "tags": st["m_Tags"]["tags"], "pragmas": pragmas, "variants": []}
            split = [list(split_stages(text)) for _, text, _ in variants]
            hoisted = [False, False]
            edits = [[] for _ in variants]
            for vi in range(len(variants)):
                for si in range(2):
                    body = split[vi][si]
                    if INSTANCING_SIZE not in body:
                        continue
                    assert body.count(INSTANCING_GUARD) == 1, "instancing guard not in the expected form"
                    off = body.index(INSTANCING_GUARD)
                    body = body[:off] + body[off + len(INSTANCING_GUARD):]
                    # what is left uses the name only as the array size of instancing uniform blocks
                    assert body.count(INSTANCING_SIZE) == body.count("[" + INSTANCING_SIZE + "];"), "unexpected use of " + INSTANCING_SIZE
                    split[vi][si] = body
                    hoisted[si] = True
                    edits[vi].append({"stage": ("vertex", "fragment")[si], "offset": off,
                                      "edit": "3-line UNITY_RUNTIME_INSTANCING_ARRAY_SIZE guard moved to the top of the stage section"})
            for stage_index, stage in enumerate(("VERTEX", "FRAGMENT")):
                lines.append(f"#ifdef {stage}")
                if hoisted[stage_index]:
                    lines.append("// Instancing array-size guard, identical in every INSTANCING_ON variant, moved here once (see header).")
                    lines.append(INSTANCING_GUARD.rstrip("\n"))
                for vi, (kws, text, blob_index) in enumerate(variants):
                    lines.append(("#if " if vi == 0 else "#elif ") + variant_condition(kws, declared))
                    lines.append(f"// variant {vi} {stage.lower()}: GLES3 blob entry {blob_index}, keywords: {' '.join(kws) or '(none)'}")
                    lines.append(split[vi][stage_index])
                lines.append("#else")
                lines.append(f"#error \"{expect_name} pass {pi}: the APK has no GLES3 variant for this keyword combination\"")
                lines.append("#endif")
                lines.append("#endif")
            for vi, (kws, text, blob_index) in enumerate(variants):
                pinfo["variants"].append({"keywords": kws, "blobIndex": blob_index, "bytes": len(text.encode("ascii")),
                                          "sha256": sha256(text.encode("ascii")), "edits": edits[vi]})
            lines.append("ENDGLSL")
            lines.append(" }")
            manifest["passes"].append(pinfo)
        lines.append("}")
    if pf["m_FallbackName"]:
        lines.append(f"Fallback {q(pf['m_FallbackName'])}")
    if pf["m_CustomEditorName"]:
        lines.append(f"CustomEditor {q(pf['m_CustomEditorName'])}")
    lines.append("}")
    return "\n".join(lines) + "\n", manifest


def extract_variant_texts(shader_text):
    """Rebuild every variant's program text from a generated file (for the self-check): collect each variant's vertex
    and fragment bodies (a body ends at the next '#elif'/'#else' at preprocessor depth 0) and join them back."""
    bodies, cur, depth = {}, None, 0
    for line in shader_text.split("\n"):
        if line.startswith("// variant ") and ": GLES3 blob entry " in line:
            head = line.split(":")[0].split()  # ['//', 'variant', N, stage]
            cur, depth = [], 0
            bodies[(len([k for k in bodies if k[1] == head[3]]), head[3])] = cur
            continue
        if cur is None:
            continue
        ls = line.strip()
        if ls.startswith(("#if ", "#ifdef ", "#ifndef ")):
            depth += 1
        elif ls.startswith("#endif"):
            depth -= 1
        elif depth == 0 and (ls.startswith("#elif ") or ls == "#else"):
            cur = None
            continue
        cur.append(line)
    out, i = [], 0
    while (i, "vertex") in bodies:
        out.append(["\n".join(bodies[(i, "vertex")]), "\n".join(bodies[(i, "fragment")])])
        i += 1
    return out


def main(argv):
    if argv[:1] == ["--reference"]:
        apk, outdir = argv[1:]
        for file, pid, name, fname, rename in REFERENCE_TARGETS:
            text, man = build(apk, file, pid, name, rename)
            with open(os.path.join(outdir, fname), "w", encoding="ascii", newline="\n") as f:
                f.write(text)
            print(f"reference {name} -> {fname} as {rename}")
        return 0
    check = argv[:1] == ["--check"]
    if check:
        argv = argv[1:]
    apk, outdir, manifest_path = argv
    manifests, failures = [], []
    for file, pid, name, fname in TARGETS:
        text, man = build(apk, file, pid, name)
        man["file"] = fname
        # self-check: every variant body in the file is byte-identical to the APK program text
        bodies = extract_variant_texts(text)
        flat = [v for p in man["passes"] for v in p["variants"]]
        assert len(bodies) == len(flat), (name, len(bodies), len(flat))
        for stages, v in zip(bodies, flat):
            for e in v["edits"]:  # undo the recorded moves, then the text must be the APK program byte-for-byte
                si = ("vertex", "fragment").index(e["stage"])
                stages[si] = stages[si][:e["offset"]] + INSTANCING_GUARD + stages[si][e["offset"]:]
            assert sha256(join_stages(*stages).encode("ascii")) == v["sha256"], name + ": variant text not verbatim"
        man["fileSha256"] = sha256(text.encode("ascii"))
        manifests.append(man)
        path = os.path.join(outdir, fname)
        if check:
            if not os.path.exists(path) or open(path, encoding="ascii").read() != text:
                failures.append(path)
        else:
            os.makedirs(outdir, exist_ok=True)
            with open(path, "w", encoding="ascii", newline="\n") as f:
                f.write(text)
        print(f"{name}: {sum(len(p['variants']) for p in man['passes'])} GLES3 variants in {len(man['passes'])} passes -> {fname}")
    doc = json.dumps({"tool": "Tools/Stage371/extract_original_shaders.py", "toolVersion": TOOL_VERSION, "shaders": manifests}, indent=1) + "\n"
    if check:
        if not os.path.exists(manifest_path) or open(manifest_path).read() != doc:
            failures.append(manifest_path)
        if failures:
            print("CHECK FAILED: differs from a fresh extraction:", *failures)
            return 1
        print("CHECK OK: committed shaders equal a fresh extraction from the APK")
        return 0
    os.makedirs(os.path.dirname(manifest_path), exist_ok=True)
    with open(manifest_path, "w") as f:
        f.write(doc)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
