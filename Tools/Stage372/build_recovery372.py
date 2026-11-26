# Stage37.2 builder: writes Assets/ParkProject/Recovery372 from the APK and from verified AssetRipper output.
#  - Animation (clips, controllers, avatars), AudioMixer, NavMeshData, LightProbes, the 7 empty meshes: AssetRipper YAML whose
#    content was verified against the APK (verify_*.py); every GUID is rewritten: assets imported here get a deterministic
#    GUID (md5 of the APK key), references to assets that already exist in the project (materials, textures, audio) point
#    to those, unresolvable script references are cleared and listed.
#  - Dense animation curves: AssetRipper writes flat tangents at every dense sample; the runtime evaluates dense curves
#    by linear interpolation, so in/out slopes are set to the linear slope between samples (values stay bit-exact).
#  - AudioMixer: exposed parameter names recovered from the APK (CRC32 match against IL2CPP string literals).
#  - Cubemaps: native Cubemap YAML written directly from the APK object (exact ASTC bytes), not AssetRipper's PNG.
#  - Fonts: TrueType data from the APK (m_FontData, byte-exact) with importer settings from the Font object.
#  - Sprites, Timeline, PostProcessing: exact type-tree data (JSON) for the Unity builder (ParkStage372Assets.cs).
# Usage: python3 -I build_recovery372.py <apk work> <AR Assets> <ar_map.json> <shared_mb.json> <census.json> <project root>
import sys, os, re, json, hashlib, shutil, struct, zlib, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import UnityPy
from ar_yaml import split_docs, load_docs, f32

work, ar_assets, map_path, mb_path, census_path, proj = sys.argv[1:7]
ONLY = set(sys.argv[7][5:].split(",")) if len(sys.argv) > 7 and sys.argv[7].startswith("only=") else None   # rewrite just these assets
OUT = "Assets/ParkProject/Recovery372"
amap = json.load(open(map_path)); census = json.load(open(census_path))
shared = json.load(open(mb_path))
P = lambda *a: os.path.join(proj, *a)
def newguid(key): return hashlib.md5(("ParkProject.Recovery372:" + key).encode()).hexdigest()
def safe(s): return re.sub(r"[^A-Za-z0-9_\-]", "_", s or "")
def fname(name, key): return f"{safe(name)[:60]}__{safe(key)}"
index = {}       # APK key -> entry
report = collections.defaultdict(lambda: collections.Counter())
notes = collections.defaultdict(list)

# ---- existing project assets (keys -> (guid, fileID, path))
def meta_guid(path):
    m = os.path.exists(path + ".meta") and re.search(r"^guid: ([0-9a-f]{32})", open(path + ".meta").read(), re.M)
    return m.group(1) if m else None
project = {}
for r in json.load(open(P("Assets/ParkProject/Recovery351/TextureManifest.json")))["textures"]:
    p = f"Assets/ParkProject/Recovery351/Textures/{r['file']}"
    if os.path.exists(P(p)): project[r["key"]] = (meta_guid(P(p)), 2800000, p, "Texture2D")
for r in json.load(open(P("Assets/ParkProject/Recovery351/MaterialManifest.json")))["materials"]:
    p = f"Assets/ParkProject/Stage356_Generated/Materials/{safe(r['key'])}.mat"
    project[r["key"]] = (meta_guid(P(p)) if os.path.exists(P(p)) else None, 2100000, p, "Material")
for r in json.load(open(P("Assets/ParkProject/Recovery360/AudioIntegration.json")))["clips"]:
    if os.path.exists(P(r["file"])): project[r["key"]] = (meta_guid(P(r["file"])), 8300000, r["file"], "AudioClip")
for r in json.load(open(P("Assets/ParkProject/Recovery351/MeshManifest.json")))["meshes"]:
    p = f"Assets/ParkProject/Stage356_Generated/Meshes/{safe(r['key'])}.asset"
    project[r["key"]] = (meta_guid(P(p)) if os.path.exists(P(p)) else None, 4300000, p, "Mesh")
def pkey(k):  # census/AR keys -> project manifest keys
    f, pid = k.rsplit(":", 1)
    if f in ("unity default resources", "unity_builtin_extra"): return f"Resources/{f}:{pid}"
    return k

# ---- MonoScript table (for script references in curves)
scripts = {}
for o in UnityPy.load(f"{work}/globalgamemanagers.assets").objects:
    if o.type.name == "MonoScript":
        m = o.read(); scripts[f"globalgamemanagers.assets:{o.path_id}"] = f"{m.m_Namespace}.{m.m_ClassName}".strip(".") + f" ({m.m_AssemblyName})"

# package MonoScripts (exact package versions per library report): class full name -> (guid, file)
package_scripts = {}
import glob
for cs in glob.glob(P("Library/PackageCache/com.unity.ugui@*/Runtime/**/*.cs"), recursive=True) + glob.glob(P("Library/PackageCache/com.unity.timeline@*/Runtime/**/*.cs"), recursive=True) + glob.glob(P("Assets/ParkProject/GameCode/**/*.cs"), recursive=True):
    src = open(cs, encoding="utf-8", errors="replace").read()
    ns = re.search(r"^\s*namespace\s+([\w.]+)", src, re.M)
    cls = os.path.splitext(os.path.basename(cs))[0]
    if re.search(r"\bclass\s+" + re.escape(cls) + r"\b", src) and os.path.exists(cs + ".meta"):
        package_scripts[(ns.group(1) + "." if ns else "") + cls] = (meta_guid(cs), os.path.relpath(cs, proj))

# ---- 1. AssetRipper-derived YAML assets
FOLDER = {"AnimationClip": "Animation/Clips", "AnimatorController": "Animation/Controllers", "Avatar": "Animation/Avatars",
          "AudioMixerController": "Audio", "NavMeshData": "SceneData/NavMesh", "LightProbes": "SceneData/LightProbes", "Mesh": "SceneData/Meshes"}
EXT = {"AnimationClip": ".anim", "AnimatorController": ".controller", "Avatar": ".asset", "AudioMixerController": ".mixer",
       "NavMeshData": ".asset", "LightProbes": ".asset", "Mesh": ".asset"}
NEED_MESH = {"sharedassets2.assets:93", "sharedassets3.assets:351", "sharedassets3.assets:290", "sharedassets3.assets:282", "sharedassets3.assets:304", "sharedassets3.assets:268", "sharedassets6.assets:32"}
ar_guid_new = {}  # AR guid -> (new guid, path)
plan = []
for key, r in amap["objects"].items():
    t = r["type"]
    if t not in FOLDER or not r.get("file"): continue
    if t == "Mesh" and key not in NEED_MESH: continue
    path = f"{OUT}/{FOLDER[t]}/{fname(r['name'], key)}{EXT[t]}"
    g = newguid(key)
    if r["guid"] in ar_guid_new and t not in ("AudioMixerController",):
        # two APK objects with identical content may share one AssetRipper file only if the mapper had to; keep both
        pass
    ar_guid_new.setdefault(r["guid"], (g, path))
    plan.append((key, r, path, g))
# AR guid of mapped duplicates: each APK key has its own file, references from controllers use the AR file's guid
PPTR = re.compile(r"\{fileID: (-?\d+), guid: ([0-9a-f]{32}), type: (\d+)\}")
unresolved_refs = collections.Counter()
def remap(text, owner):
    def rep(m):
        fid, g, typ = m.group(1), m.group(2), m.group(3)
        if g in ar_guid_new: return f"{{fileID: {fid}, guid: {ar_guid_new[g][0]}, type: {typ}}}"
        apk = amap["refs"].get(f"{g}:{fid}")
        if apk and pkey(apk) in project and project[pkey(apk)][0]:
            pg, pf, pp, pt = project[pkey(apk)]
            index.setdefault(apk, {"type": pt, "path": pp, "guid": pg, "fileID": pf, "source": "existing project asset (Recovery351/356/360)", "exists": True})
            return f"{{fileID: {pf}, guid: {pg}, type: {2 if pt in ('Material', 'Mesh') else 3}}}"
        if apk and apk in scripts:
            cls = scripts[apk].split(" ")[0]
            if cls in package_scripts:
                notes["scriptReferencesToPackage"].append({"asset": owner, "script": scripts[apk], "file": package_scripts[cls][1]})
                return f"{{fileID: 11500000, guid: {package_scripts[cls][0]}, type: 3}}"
            notes["scriptReferencesCleared"].append({"asset": owner, "script": scripts[apk], "apkKey": apk})
            return "{fileID: 0}"
        unresolved_refs[(owner, apk or g)] += 1
        notes["unresolvedReferences"].append({"asset": owner, "arRef": f"{g}:{fid}", "apkKey": apk})
        return "{fileID: 0}"
    return PPTR.sub(rep, text)

_objs = {}
def apk_obj(key):
    f, pid = key.rsplit(":", 1)
    if f not in _objs:
        env = UnityPy.load(f"{work}/{f}" if os.path.exists(f"{work}/{f}") else f"{work}/apkdata/assets/bin/Data/{f}")
        _objs[f] = {o.path_id: o for o in env.objects}
    return _objs[f][int(pid)]

def dense_curve_ids(key):
    """AR float-curve identities (attribute, path, classID) that hold dense-clip data in the APK clip."""
    d = apk_obj(key).read_typetree()
    cd = d["m_MuscleClip"]["m_Clip"]["data"]; S = cd["m_StreamedClip"]["curveCount"] + cd["m_StreamedClip"].get("discreteCurveCount", 0); D = cd["m_DenseClip"]["m_CurveCount"]
    if not D: return set(), set()
    ids, vec = set(), set(); ci = 0
    for b in d["m_ClipBindingConstant"]["genericBindings"]:
        dim = (4 if b["attribute"] == 2 else 3) if b["typeID"] == 4 else 1
        if S <= ci < S + D:
            if b["typeID"] == 4: vec.add((b["attribute"], b["path"]))
            else: ids.add((b["typeID"], b["customType"], b["attribute"], b["path"]))
        ci += dim
    return ids, vec

def fix_dense(text, key, muscle_ok=True):
    ids, vec = dense_curve_ids(key)
    if not ids and not vec: return text, 0
    if vec: notes["denseTransformCurvesNotPatched"].append(key)
    lines = text.split("\n"); out_n = 0
    # locate m_FloatCurves entries
    try: start = lines.index("  m_FloatCurves:")
    except ValueError: return text, 0
    i = start + 1; entries = []
    cur = None
    while i < len(lines) and (lines[i].startswith("  - ") or lines[i].startswith("    ")):
        l = lines[i]
        if l == "  - serializedVersion: 2": cur = {"keys": [], "start": i}; entries.append(cur)
        elif l.startswith("      - serializedVersion: 3"): cur["keys"].append({})
        elif l.startswith("        time: "): cur["keys"][-1]["time"] = (i, l[14:])
        elif l.startswith("        value: "): cur["keys"][-1]["value"] = (i, l[15:])
        elif l.startswith("        inSlope: "): cur["keys"][-1]["in"] = i
        elif l.startswith("        outSlope: "): cur["keys"][-1]["out"] = i
        elif l.startswith("    attribute: "): cur["attribute"] = l[15:]
        elif l.startswith("    path: "): cur["path"] = l[10:]
        elif l.startswith("    path:"): cur["path"] = ""
        elif l.startswith("    classID: "): cur["classID"] = int(l[13:])
        i += 1
    dense_all = {x[1:] for x in ids}
    for e in entries:
        # dense float curves are recognised by the converter pattern: a key at every dense frame with zero slopes;
        # identify through the APK binding: muscle curves by name order is not needed - every curve whose keys are all
        # flat and evenly spaced at the dense sample rate and that belongs to a dense binding class/path.
        crc_path = zlib.crc32((e.get("path") or "").encode()) & 0xFFFFFFFF
        cand = [x for x in ids if x[0] == e.get("classID") and x[3] == crc_path and (x[1] == 8 or (zlib.crc32((e.get("attribute") or "").encode()) & 0xFFFFFFFF) == x[2])]
        if not cand: continue
        if all(x[1] == 8 for x in cand):
            e["muscle"] = True
        e["dense"] = True
    return lines, entries

def patch_dense(text, key, dense_names):
    """dense_names: set of (attribute, path, classID) for curves that come from the dense clip."""
    lines = text.split("\n")
    try: start = lines.index("  m_FloatCurves:")
    except ValueError: return text, 0
    i = start + 1; entries = []; cur = None
    while i < len(lines) and (lines[i].startswith("  - ") or lines[i].startswith("    ")):
        l = lines[i]
        if l == "  - serializedVersion: 2": cur = {"keys": []}; entries.append(cur)
        elif l.startswith("      - serializedVersion: 3"): cur["keys"].append({})
        elif l.startswith("        time: "): cur["keys"][-1]["time"] = float(f32(l[14:]))
        elif l.startswith("        value: "): cur["keys"][-1]["value"] = float(f32(l[15:]))
        elif l.startswith("        inSlope: "): cur["keys"][-1]["in"] = i
        elif l.startswith("        outSlope: "): cur["keys"][-1]["out"] = i
        elif l.startswith("    attribute: "): cur["attribute"] = l[15:]
        elif l.startswith("    path:"): cur["path"] = l[9:].strip()
        elif l.startswith("    classID: "): cur["classID"] = int(l[13:])
        i += 1
    n = 0
    for e in entries:
        if (e.get("attribute"), e.get("path", ""), e.get("classID")) not in dense_names: continue
        ks = e["keys"]
        for j in range(len(ks) - 1):
            dt = ks[j + 1]["time"] - ks[j]["time"]
            s = f32((ks[j + 1]["value"] - ks[j]["value"]) / dt) if dt else 0.0
            lines[ks[j]["out"]] = f"        outSlope: {repr(s)}"
            lines[ks[j + 1]["in"]] = f"        inSlope: {repr(s)}"
        n += 1
    return "\n".join(lines), n

def dense_names_for(key, ar_path):
    """(attribute, path, classID) of AR float curves fed by the APK dense clip, found by aligning the AR clip with the
    APK layout exactly as verify_animation.py does (muscle curves by the attribute table index, others by CRC32)."""
    import yaml
    from ar_yaml import main_doc
    d = apk_obj(key).read_typetree()
    cd = d["m_MuscleClip"]["m_Clip"]["data"]; S = cd["m_StreamedClip"]["curveCount"] + cd["m_StreamedClip"].get("discreteCurveCount", 0); D = cd["m_DenseClip"]["m_CurveCount"]
    if not D: return set()
    ar = main_doc(ar_path)
    dn = cd["m_DenseClip"]; n = dn["m_FrameCount"]
    floats = ar.get("m_FloatCurves") or []
    res = set(); ci = 0
    for b in d["m_ClipBindingConstant"]["genericBindings"]:
        dim = (4 if b["attribute"] == 2 else 3) if b["typeID"] == 4 else 1
        if S <= ci < S + D and b["typeID"] != 4:
            col = ci - S
            vals = [dn["m_SampleArray"][fi * D + col] for fi in range(n)]
            # the AR curve with identical class/path whose key values equal this dense column bit-exactly
            for c in floats:
                if int(c["classID"]) != b["typeID"] or (zlib.crc32((c["path"] or "").encode()) & 0xFFFFFFFF) != b["path"]: continue
                if b["customType"] != 8 and (zlib.crc32((c["attribute"] or "").encode()) & 0xFFFFFFFF) != b["attribute"]: continue
                ks = c["curve"]["m_Curve"]
                if len(ks) == n and all(struct.pack("<f", f32(k["value"])) == struct.pack("<f", f32(v)) for k, v in zip(ks, vals)):
                    res.add((c["attribute"], c["path"] or "", int(c["classID"])))
        ci += dim
    return res

for key, r, path, g in plan:
    if ONLY is not None and key not in ONLY: continue
    src = os.path.join(ar_assets, r["file"]); dst = P(path)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    text = open(src, encoding="utf-8").read()
    if r["type"] == "AnimationClip":
        # AssetRipper always writes m_Mirror: 0; the APK muscle clip stores the flag
        mirror = int(apk_obj(key).read_typetree()["m_MuscleClip"]["m_Mirror"])
        if f"    m_Mirror: {mirror}" not in text:
            text = text.replace("    m_Mirror: 0\n", f"    m_Mirror: {mirror}\n", 1); notes["clipMirrorFromApk"].append(key)
        dn = dense_names_for(key, src)
        if dn:
            text, n = patch_dense(text, key, dn); report["AnimationClip"]["denseCurvesLinearised"] += n
            notes["denseClips"].append({"key": key, "curves": n})
    if r["type"] == "AudioMixerController":
        # exposed parameter names: AssetRipper writes CRC-equivalent placeholders; the real names are recovered from the APK
        meta = open(f"{work}/apkdata/assets/bin/Data/Managed/Metadata/global-metadata.dat", "rb").read()
        for m in re.finditer(r"    name: (\S+)", text):
            want = zlib.crc32(m.group(1).encode())
            hits = sorted({s.decode() for s in re.findall(rb"[A-Za-z][A-Za-z0-9_]{2,40}", meta) for s in [s] if zlib.crc32(s) == want})
            if not hits:   # identifiers inside longer literal runs: test every substring of every run
                for run in re.findall(rb"[A-Za-z0-9_]{3,}", meta):
                    for a in range(len(run)):
                        for b in range(a + 3, min(len(run), a + 40) + 1):
                            if zlib.crc32(run[a:b]) == want: hits.append(run[a:b].decode())
                hits = sorted(set(hits))
            if len(hits) == 1:
                text = text.replace(m.group(0), f"    name: {hits[0]}"); notes["mixerExposedNames"].append({"placeholder": m.group(1), "name": hits[0], "crc32": want})
            else: notes["mixerExposedNamesUnresolved"].append({"placeholder": m.group(1), "candidates": hits})
    if r["type"] == "AnimationClip" and "path: path_0x" in text:
        # AssetRipper could not name a binding path; search every relative path of the APK scene hierarchies (ground truth)
        for m_ in set(re.findall(r"path: (path_0x([0-9A-F]+)_\w*)", text)):
            want = int(m_[1], 16); found = set()
            for gt in sorted(glob.glob(P("Reports/Stage371_GroundTruth/GroundTruth_*.json"))):
                g_ = json.load(open(gt))["gameObjects"]
                for pid_ in g_:
                    chain = []; cur = pid_
                    while cur != "0" and cur in g_: chain.insert(0, g_[cur]["name"]); cur = g_[cur]["parent"]
                    for a_ in range(len(chain)):
                        sub = "/".join(chain[a_ + 1:])
                        if sub and zlib.crc32(sub.encode()) == want: found.add(sub)
            if len(found) == 1:
                name_ = found.pop(); text = text.replace("path: " + m_[0], "path: " + name_)
                notes["clipPathsResolvedFromScenes"].append({"clip": key, "hash": m_[1], "path": name_})
            else: notes["clipPathsUnresolved"].append({"clip": key, "hash": m_[1], "candidates": sorted(found)})
    text = remap(text, path)
    open(dst, "w", encoding="utf-8").write(text)
    meta = open(src + ".meta").read()
    meta = re.sub(r"^guid: [0-9a-f]{32}", f"guid: {g}", meta, flags=re.M)
    meta = re.sub(r"^timeCreated: \d+\n", "", meta, flags=re.M)
    open(dst + ".meta", "w").write(meta)
    index[key] = {"type": r["type"], "name": r["name"], "path": path, "guid": g, "fileID": r["fileID"], "source": "AssetRipper 2.0.0 (verified)"}
    report[r["type"]]["files"] += 1

if ONLY is not None:
    print("rewrote", sorted(ONLY), "unresolved now:", notes.get("unresolvedReferences")); sys.exit(0)

# mixer sub-objects (groups, snapshots): same file, fileID from the AssetRipper document
mixer_key = next(k for k, r in amap["objects"].items() if r["type"] == "AudioMixerController")
for key, r in amap["objects"].items():
    if r["type"] in ("AudioMixerGroupController", "AudioMixerSnapshotController"):
        index[key] = {"type": r["type"], "name": r["name"], "path": index[mixer_key]["path"], "guid": index[mixer_key]["guid"], "fileID": r["fileID"], "source": "AssetRipper 2.0.0 (verified)"}

# ---- 2. Cubemaps: native YAML from the APK object
def yval(v):
    if isinstance(v, bool): return str(int(v))
    if isinstance(v, float): return repr(f32(v)) if v == v else "NaN"
    return str(v)
for key, r in amap["objects"].items():
    if r["type"] != "Cubemap": continue
    d = apk_obj(key).read_typetree(check_read=True)
    path = f"{OUT}/SceneData/Cubemaps/{fname(d['m_Name'], key)}.asset"; g = newguid(key)
    img = bytes(d["image data"])
    L = ["%YAML 1.1", "%TAG !u! tag:unity3d.com,2011:", "--- !u!89 &8900000", "Cubemap:", "  serializedVersion: 3", "  m_ObjectHideFlags: 0",
         "  m_CorrespondingSourceObject: {fileID: 0}", "  m_PrefabInstance: {fileID: 0}", "  m_PrefabAsset: {fileID: 0}", f"  m_Name: {d['m_Name']}"]
    h = d.get("m_ImageContentsHash")
    if h is not None: L += ["  m_ImageContentsHash:", "    serializedVersion: 2", "    Hash: " + bytes(h[f"bytes[{i}]"] for i in range(16)).hex()]
    for k in ("m_IsAlphaChannelOptional", "m_Width", "m_Height", "m_CompleteImageSize", "m_MipsStripped", "m_TextureFormat", "m_MipCount", "m_IsReadable",
              "m_IsPreProcessed", "m_IgnoreMipmapLimit", "m_MipmapLimitGroupName", "m_StreamingMipmaps", "m_StreamingMipmapsPriority", "m_VTOnly",
              "m_AlphaIsTransparency", "m_ImageCount", "m_TextureDimension"):
        if k in d: L.append(f"  {k}: {yval(d[k])}")
    ts = d["m_TextureSettings"]
    L += ["  m_TextureSettings:", "    serializedVersion: 2"] + [f"    {k}: {yval(v)}" for k, v in ts.items()]
    for k in ("m_LightmapFormat", "m_ColorSpace"): L.append(f"  {k}: {yval(d[k])}")
    L += ["  m_PlatformBlob: ", f"  image data: {len(img)}", f"  _typelessdata: {img.hex()}",
          "  m_StreamData:", "    serializedVersion: 2", "    offset: 0", "    size: 0", "    path: ", "  m_SourceTextures: []", ""]
    assert d["m_StreamData"]["size"] == 0 and len(img) == d["m_CompleteImageSize"] * d["m_ImageCount"] or len(img) > 0
    os.makedirs(P(os.path.dirname(path)), exist_ok=True)
    open(P(path), "w", encoding="utf-8").write("\n".join(L))
    open(P(path) + ".meta", "w").write(f"fileFormatVersion: 2\nguid: {g}\nNativeFormatImporter:\n  externalObjects: {{}}\n  mainObjectFileID: 8900000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n")
    index[key] = {"type": "Cubemap", "name": d["m_Name"], "path": path, "guid": g, "fileID": 8900000, "source": "APK object (native YAML, exact image bytes)",
                  "format": d["m_TextureFormat"], "size": [d["m_Width"], d["m_Height"]], "mips": d["m_MipCount"], "sha256": hashlib.sha256(img).hexdigest()}
    report["Cubemap"]["files"] += 1

# ---- 3. Fonts referenced by the scenes (TrueType bytes from the APK)
font_keys = {f"{r[6]}:{r[7]}" for r in census["refs"] if census["targets"].get(f"{r[6]}:{r[7]}", {}).get("type") == "Font"}
for key in sorted(font_keys):
    if key.startswith("unity default resources"):
        index[key] = {"type": "Font", "name": "LegacyRuntime", "builtin": "LegacyRuntime.ttf", "fileID": int(key.rsplit(":", 1)[1]), "source": "Unity built-in resource (same object the build copied)"}
        continue
    d = apk_obj(key).read_typetree(check_read=True)
    data = bytes(d["m_FontData"])
    path = f"{OUT}/UI/Fonts/{safe(d['m_Name'])}.ttf"; g = newguid(key)
    os.makedirs(P(os.path.dirname(path)), exist_ok=True)
    open(P(path), "wb").write(data)
    names = "\n".join(f"  - {n}" for n in d["m_FontNames"]) or "  []"
    open(P(path) + ".meta", "w").write(f"""fileFormatVersion: 2
guid: {g}
TrueTypeFontImporter:
  externalObjects: {{}}
  serializedVersion: 4
  fontSize: {d['m_FontSize']:g}
  forceTextureCase: -2
  characterSpacing: {d['m_CharacterSpacing']}
  characterPadding: {d['m_CharacterPadding']}
  includeFontData: 1
  fontNames:
{names}
  fallbackFontReferences: []
  customCharacters: 
  fontRenderingMode: {d['m_FontRenderingMode']}
  ascentCalculationMode: 1
  useLegacyBoundsCalculation: {int(d.get('m_UseLegacyBoundsCalculation', 0))}
  shouldRoundAdvanceValue: {int(d.get('m_ShouldRoundAdvanceValue', 1))}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""")
    index[key] = {"type": "Font", "name": d["m_Name"], "path": path, "guid": g, "fileID": 12800000, "source": "APK Font.m_FontData (byte-exact TTF)",
                  "sha256": hashlib.sha256(data).hexdigest(), "fontNames": d["m_FontNames"], "fontSize": d["m_FontSize"], "lineSpacing": d["m_LineSpacing"],
                  "renderingMode": d["m_FontRenderingMode"], "characterSpacing": d["m_CharacterSpacing"], "characterPadding": d["m_CharacterPadding"]}
    report["Font"]["files"] += 1

# ---- 4. Sprites: exact APK data; atlas-packed sprites get the render data of their atlas entry (runtime binding)
def jsonable(v):
    if isinstance(v, dict): return {k: jsonable(x) for k, x in v.items()}
    if isinstance(v, (list, tuple)): return [jsonable(x) for x in v]
    if isinstance(v, (bytes, bytearray)): return {"hex": bytes(v).hex()}
    if isinstance(v, float) and v != v: return "NaN"
    return v
sprite_keys = {f"{r[6]}:{r[7]}" for r in census["refs"] if census["targets"].get(f"{r[6]}:{r[7]}", {}).get("type") == "Sprite"}
# game ScriptableObject assets (ItemData, HintInfo, Sound, PerkInfo, ...): MonoBehaviours without a GameObject in sharedassets
gamedata = []
def _walk_refs(v, exts, f, out):
    if isinstance(v, dict):
        if set(v) == {"m_FileID", "m_PathID"}:
            if v["m_PathID"]:
                fid = v["m_FileID"]
                if fid == 0: out.add(f"{f}:{v['m_PathID']}")
                elif fid <= len(exts):
                    e = exts[fid - 1]; e = "unity default resources" if "unity default resources" in e else "unity_builtin_extra" if "unity_builtin_extra" in e else os.path.basename(e)
                    out.add(f"{e}:{v['m_PathID']}")
            return
        for x in v.values(): _walk_refs(x, exts, f, out)
    elif isinstance(v, list):
        for x in v: _walk_refs(x, exts, f, out)
for f, v in shared["files"].items():
    for m in v["monoBehaviours"]:
        if m.get("gameObject") != "0" or m.get("assembly") != "Assembly-CSharp" or "data" not in m: continue
        key = f"{f}:{m['pathId']}"
        gamedata.append({"key": key, "class": f"{m['namespace']}.{m['class']}".strip("."), "name": m["name"], "hideFlags": m.get("hideFlags", 0),
                         "externals": v["externals"], "data": m["data"],
                         "path": f"{OUT}/GameData/{safe(m['class'])}/{fname(m['name'], key)}.asset"})
        refs = set(); _walk_refs(m["data"], v["externals"], f, refs)
        for rk in refs:
            o = None
            try:
                o = apk_obj(rk) if rk.split(":")[0].endswith(".assets") else None
            except (StopIteration, KeyError): o = None
            if o is not None and o.type.name == "Sprite": sprite_keys.add(rk)
atlases = {}
sprites = []
for key in sorted(sprite_keys):
    f, pid = key.rsplit(":", 1)
    o = apk_obj(key); d = o.read_typetree(check_read=True)
    sf = o.assets_file; exts = [e.path for e in sf.externals]
    def ext_key(pp):
        if pp["m_PathID"] == 0: return None
        if pp["m_FileID"] == 0: return f"{f}:{pp['m_PathID']}"
        e = exts[pp["m_FileID"] - 1]
        e = "unity default resources" if "unity default resources" in e else "unity_builtin_extra" if "unity_builtin_extra" in e else os.path.basename(e)
        return f"{e}:{pp['m_PathID']}"
    row = {"key": key, "name": d["m_Name"], "data": jsonable(d)}
    rk = d["m_RenderDataKey"]
    guid_txt = "".join(f"{rk[0][f'data[{i}]']:08x}"[::-1] for i in range(4))
    if guid_txt == "0000000000000000f000000000000000":
        # copy of a built-in UI sprite (unity default resources): use the built-in object itself
        index[key] = {"type": "Sprite", "name": d["m_Name"], "builtinFileID": rk[1], "source": "Unity built-in UI sprite (build copy, m_RenderDataKey -> built-in fileID)"}
        report["Sprite"]["builtin"] += 1; continue
    atlas_key = ext_key(d["m_SpriteAtlas"])
    if atlas_key:
        if atlas_key not in atlases:
            a = apk_obj(atlas_key).read_typetree(check_read=True); atlases[atlas_key] = a
        a = atlases[atlas_key]
        entry = None
        for (k1, k2), rd in a["m_RenderDataMap"]:
            if k1 == rk[0] and k2 == rk[1]: entry = rd; break
        if entry is None: notes["spriteAtlasEntryMissing"].append(key); continue
        row["atlas"] = atlas_key; row["boundRD"] = jsonable(entry)
        tex = ext_key(entry["texture"]); row["textureKey"] = tex
        # atlas render data stores texture/rects/settings; geometry stays in the sprite's own m_RD
    else:
        row["textureKey"] = ext_key(d["m_RD"]["texture"])
    tk = pkey(row["textureKey"]) if row["textureKey"] else None
    row["texturePath"] = project.get(tk, (None, None, None))[2] if tk else None
    if tk and tk not in project: notes["spriteTextureMissing"].append({"sprite": key, "texture": tk})
    row["path"] = f"{OUT}/UI/Sprites/{fname(d['m_Name'], key)}.asset"
    sprites.append(row)
    index[key] = {"type": "Sprite", "name": d["m_Name"], "path": row["path"], "fileID": 21300000, "source": "APK Sprite (+ atlas render data), built by ParkStage372Assets", "atlas": atlas_key, "texture": tk}
    report["Sprite"]["data"] += 1
for ak, a in atlases.items():
    index[ak] = {"type": "SpriteAtlas", "name": a["m_Name"], "tag": a["m_Tag"], "packedSprites": len(a["m_PackedSprites"]),
                 "source": "APK SpriteAtlas; its render data is bound into each packed sprite asset (no .spriteatlas: source textures are not in the APK)"}
os.makedirs(P(f"{OUT}/UI"), exist_ok=True)
json.dump({"sprites": sprites}, open(P(f"{OUT}/UI/SpriteData.json"), "w"), ensure_ascii=False)

# ---- 5. Timeline and PostProcessing data (exact IL2CPP type-tree reads)
tl = {"timelines": []}; pp = {"objects": []}
for f, v in shared["files"].items():
    mbs = {m["pathId"]: m for m in v["monoBehaviours"]}
    exts = v["externals"]
    for m in v["monoBehaviours"]:
        if m.get("class") == "TimelineAsset":
            members = [m]; stack = [m]; seen = {m["pathId"]}
            # tracks are owned through m_Parent; clip assets through TrackAsset.m_Clips[].m_Asset; markers inline
            owned = [x for x in v["monoBehaviours"] if x.get("assembly") == "Unity.Timeline" and x["pathId"] not in seen]
            changed = True
            while changed:
                changed = False
                for x in owned:
                    if x["pathId"] in seen: continue
                    par = (x.get("data") or {}).get("m_Parent", {})
                    refs_me = par and par.get("m_FileID") == 0 and str(par.get("m_PathID")) in seen
                    for y in list(members):
                        for c in (y.get("data") or {}).get("m_Clips", []) or []:
                            a = c.get("m_Asset", {})
                            if a.get("m_FileID") == 0 and str(a.get("m_PathID")) == x["pathId"]: refs_me = True
                    if refs_me: members.append(x); seen.add(x["pathId"]); changed = True
            tl["timelines"].append({"key": f"{f}:{m['pathId']}", "name": m["name"], "file": f, "externals": exts,
                                    "path": f"{OUT}/Timeline/{fname(m['name'], f + ':' + m['pathId'])}.playable",
                                    "objects": [{"pathId": x["pathId"], "class": f"{x['namespace']}.{x['class']}", "name": x["name"], "hideFlags": x.get("hideFlags", 0), "data": x["data"]} for x in members]})
        if m.get("assembly") == "Unity.Postprocessing.Runtime" and m.get("class") in ("PostProcessProfile", "PostProcessResources", "Bloom", "Grain", "ChromaticAberration") or (m.get("assembly") == "Unity.Postprocessing.Runtime" and m.get("gameObject") == "0"):
            pp["objects"].append({"key": f"{f}:{m['pathId']}", "class": f"{m['namespace']}.{m['class']}", "name": m["name"], "hideFlags": m.get("hideFlags", 0), "data": m["data"], "externals": exts})
owned_count = collections.Counter()
for t in tl["timelines"]:
    for x in t["objects"]:
        owned_count[x["pathId"] + t["file"]] += 1
        index[f"{t['file']}:{x['pathId']}"] = {"type": "TimelineAsset" if x is t["objects"][0] else "TimelineSubAsset", "class": x["class"], "name": x["name"], "path": t["path"],
                                              "source": "APK MonoBehaviour (IL2CPP type tree), built by ParkStage372Assets with com.unity.timeline 1.8.12"}
os.makedirs(P(f"{OUT}/Timeline"), exist_ok=True); os.makedirs(P(f"{OUT}/PostProcessing"), exist_ok=True)
json.dump(tl, open(P(f"{OUT}/Timeline/TimelineData.json"), "w"), ensure_ascii=False)
for x in pp["objects"]:
    if x["class"].endswith("PostProcessResources"):
        index[x["key"]] = {"type": "PostProcessResources", "name": x["name"], "packageAsset": "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset",
                           "source": "build copy of the package's PostProcessResources (com.unity.postprocessing 3.5.4)"}
    elif x["class"].endswith("PostProcessProfile"):
        index[x["key"]] = {"type": "PostProcessProfile", "name": x["name"], "path": f"{OUT}/PostProcessing/{safe(x['name'])}.asset", "source": "APK MonoBehaviour (IL2CPP type tree), built by ParkStage372Assets"}
    else:
        index[x["key"]] = {"type": "PostProcessEffectSettings", "class": x["class"], "name": x["name"], "source": "sub-asset of the profile"}
json.dump(pp, open(P(f"{OUT}/PostProcessing/PostProcessData.json"), "w"), ensure_ascii=False)

# ---- 6. Other refs from scene MonoBehaviours (UI index): materials, textures, audio, existing project assets
for r in census["refs"]:
    k = f"{r[6]}:{r[7]}"
    if k in index or r[1] != "MonoBehaviour": continue
    t = census["targets"].get(k, {}).get("type")
    pk = pkey(k)
    if pk in project:
        g, fid, p, pt = project[pk]
        index[k] = {"type": pt, "name": census["targets"][k].get("name"), "path": p, "guid": g, "fileID": fid, "source": "existing project asset (Recovery351/356/360)", "exists": g is not None}
    elif t == "Shader":
        index[k] = {"type": "Shader", "name": census["targets"][k].get("name"), "source": "shader (handled by the shader stage)"}
    else:
        index[k] = {"type": t, "name": census["targets"][k].get("name"), "source": "not imported in Stage37.2", "pending": True}

# ---- 5b. Game ScriptableObject data (built by ParkStage372Build when the class exists in the project)
os.makedirs(P(f"{OUT}/GameData"), exist_ok=True)
json.dump({"objects": gamedata}, open(P(f"{OUT}/GameData/GameData.json"), "w"), ensure_ascii=False)
for g_ in gamedata:
    index[g_["key"]] = {"type": "ScriptableObject", "class": g_["class"], "name": g_["name"], "path": g_["path"], "fileID": 11400000,
                        "source": "APK MonoBehaviour asset (IL2CPP type tree), built by ParkStage372Build when the class exists"}
    report["GameData"][g_["class"]] += 1

# ---- 6b. Project assets referenced by the Timeline / PostProcessing data (audio clips, textures, ...)
def walk_pptr(v, exts, f, out):
    if isinstance(v, dict):
        if set(v) == {"m_FileID", "m_PathID"}:
            if v["m_PathID"]:
                fid = v["m_FileID"]
                if fid == 0: out.add(f"{f}:{v['m_PathID']}")
                elif fid <= len(exts):
                    e = exts[fid - 1]; e = "unity default resources" if "unity default resources" in e else "unity_builtin_extra" if "unity_builtin_extra" in e else os.path.basename(e)
                    out.add(f"{e}:{v['m_PathID']}")
            return
        for x in v.values(): walk_pptr(x, exts, f, out)
    elif isinstance(v, list):
        for x in v: walk_pptr(x, exts, f, out)
refd = set()
for t in tl["timelines"]:
    for x in t["objects"]: walk_pptr(x["data"], t["externals"], t["file"], refd)
for x in pp["objects"]: walk_pptr(x["data"], x["externals"], x["key"].rsplit(":", 1)[0], refd)
for x in gamedata: walk_pptr(x["data"], x["externals"], x["key"].rsplit(":", 1)[0], refd)
for k in sorted(refd):
    if k in index: continue
    pk = pkey(k)
    if pk in project:
        g, fid, p_, pt = project[pk]
        index[k] = {"type": pt, "path": p_, "guid": g, "fileID": fid, "source": "existing project asset (Recovery351/356/360)", "exists": g is not None}
    else: notes["timelinePpRefsNotInProject"].append(k)

# ---- 7. Occlusion culling data (index only)
for i, s in census["levelSettings"].items():
    oc = s.get("OcclusionCullingSettings")
    if oc and oc.get("m_PVSDataLen"):
        index[f"level{i}:OcclusionCullingSettings"] = {"type": "OcclusionCullingData", "pvsBytes": oc["m_PVSDataLen"], "staticRenderers": len(oc.get("m_StaticRenderers", [])),
                                                       "portals": len(oc.get("m_Portals", [])), "path": f"{OUT}/SceneData/Occlusion/Occlusion_{int(i):02d}.json", "source": "APK level file (PVS bytes)"}

json.dump({"generatedBy": "Tools/Stage372/build_recovery372.py", "count": len(index), "assets": index}, open(P(f"{OUT}/AssetIndex.json"), "w"), indent=1, ensure_ascii=False)
json.dump({"report": {k: dict(v) for k, v in report.items()}, "notes": notes}, open(P("Reports/Stage372_Build.json"), "w"), indent=1, ensure_ascii=False)
print(json.dumps({k: dict(v) for k, v in report.items()}, ensure_ascii=False))
print({k: len(v) for k, v in notes.items()})
