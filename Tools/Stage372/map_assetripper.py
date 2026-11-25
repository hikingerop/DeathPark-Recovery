# Stage37.2: exact mapping between APK objects ("<file>:<pathId>") and the files of an AssetRipper Unity-project export.
# AssetRipper assigns random GUIDs, so the mapping is rebuilt from content: for each APK object, AssetRipper's own
# per-object YAML (local web API, references written as raw {m_FileID, m_PathID}) is compared with every exported
# YAML document of the same class after references are masked; the bodies must be byte-identical. The reference
# lists of each matched pair are then aligned 1:1, which maps every AssetRipper GUID/fileID that occurs in a matched
# document back to the APK object it stands for (textures, audio clips, scripts, ...).
# Binary exports (.ttf, .png cubemaps) are matched by bytes/pixels fetched from the same API.
# Usage: python3 -I map_assetripper.py <port> <apk work dir> <AR ExportedProject/Assets> <out json> [types...]
import sys, os, re, json, collections, urllib.parse, urllib.request, html, hashlib
import UnityPy

port, work, ar_assets, out = sys.argv[1:5]
want_types = set(sys.argv[5:]) or {"AnimationClip", "Avatar", "AnimatorController", "Sprite", "Font", "AudioMixerController",
    "AudioMixerGroupController", "AudioMixerSnapshotController", "Cubemap", "NavMeshData", "LightProbes", "Mesh"}
BASE = f"http://127.0.0.1:{port}"
DATA = f"{work}/apkdata/assets/bin/Data"

def get(url):
    with urllib.request.urlopen(url, timeout=600) as r: return r.read()

# AssetRipper collection index by name
root = get(BASE + "/Bundles/View?Path=" + urllib.parse.quote('{"P":[]}')).decode()
cols = {}
for q, name in re.findall(r'href="/Collections/View\?Path=([^"]+)"[^>]*>([^<]*)<', root):
    cols[html.unescape(name)] = json.loads(html.unescape(urllib.parse.unquote(q)))["I"]

def asset_url(kind, col, pid, extra=""):
    q = urllib.parse.quote(json.dumps({"C": {"B": {"P": []}, "I": col}, "D": pid}, separators=(",", ":")))
    return f"{BASE}/Assets/{kind}?Path={q}{extra}"

PPTR_RAW = re.compile(r"\{m_FileID: (-?\d+), m_PathID: (-?\d+)(?:, m_TargetClassID: (-?\d+))?\}")
PPTR_EXP = re.compile(r"\{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: (\d+))?\}")
DOC = re.compile(r"^--- !u!(\d+) &(-?\d+)( stripped)?$", re.M)

def split_docs(text):
    docs = []; ms = list(DOC.finditer(text))
    for i, m in enumerate(ms):
        body = text[m.end() + 1: ms[i + 1].start() if i + 1 < len(ms) else len(text)]
        docs.append((int(m.group(1)), int(m.group(2)), body))
    return docs

def norm(body): return PPTR_EXP.sub("<R>", PPTR_RAW.sub("<R>", body))

# ---- exported YAML index: (classID, m_Name) -> [(relpath, anchor, body)]
meta_guid = {}
exp_index = collections.defaultdict(list)
YAML_EXT = (".anim", ".controller", ".asset", ".mixer", ".playable", ".mat", ".prefab", ".overrideController", ".mask", ".spriteatlas", ".lighting")
for dp, dn, fn in os.walk(ar_assets):
    for f in fn:
        p = os.path.join(dp, f); rel = os.path.relpath(p, ar_assets)
        if f.endswith(".meta"):
            m = re.search(r"^guid: ([0-9a-f]{32})", open(p, encoding="utf-8", errors="replace").read(), re.M)
            if m: meta_guid[rel[:-5]] = m.group(1)
            continue
        if not f.endswith(YAML_EXT): continue
        text = open(p, encoding="utf-8").read()
        if not text.startswith("%YAML"): continue
        for cid, anchor, body in split_docs(text):
            m = re.search(r"^  m_Name: (.*)$", body, re.M)
            exp_index[(cid, m.group(1) if m else None)].append((rel, anchor, body))
guid_file = {g: r for r, g in meta_guid.items()}
print("exported YAML docs:", sum(len(v) for v in exp_index.values()), flush=True)

# ---- APK objects to map
files = [f"sharedassets{i}.assets" for i in range(12)] + ["globalgamemanagers.assets"] + [f"level{i}" for i in range(12)]
hashfiles = [f for f in os.listdir(DATA) if re.fullmatch(r"[0-9a-f]{32}", f)]
def load(f):
    p = f"{work}/{f}" if os.path.exists(f"{work}/{f}") else f"{DATA}/{f}"
    return UnityPy.load(p)
CLASS_ID = {"AnimationClip": 74, "Avatar": 90, "AnimatorController": 91, "Sprite": 213, "Font": 128, "AudioMixerController": 241,
            "AudioMixerGroupController": 243, "AudioMixerSnapshotController": 245, "Cubemap": 89, "NavMeshData": 238, "LightProbes": 258,
            "Mesh": 43, "MonoBehaviour": 114, "Texture2D": 28}
result = {"collections": cols, "objects": {}, "refs": {}, "unmatched": [], "ambiguous": []}
used = collections.Counter()   # (rel, anchor) assignments, to keep one-to-one where possible
ref_map = {}                   # "guid:fileID" -> apk key
externals = {}

def dep_name(f, idx):
    if idx == 0: return f
    e = externals[f]
    if idx - 1 < len(e):
        p = e[idx - 1]
        if "unity default resources" in p: return "unity default resources"
        if "unity_builtin_extra" in p: return "unity_builtin_extra"
        return os.path.basename(p)
    return f"?dep{idx}"

for f in files + hashfiles:
    if f not in cols: continue
    env = load(f)
    sf = [x for x in env.files.values()][0]
    externals[f] = [e.path for e in sf.externals]
    for o in env.objects:
        t = o.type.name
        if t not in want_types: continue
        if t in ("MonoBehaviour", "Texture2D", "Mesh") and f.startswith("level"): continue
        key = f"{f}:{o.path_id}"
        cid = CLASS_ID[t]
        if t in ("Font", "Cubemap", "Texture2D"):
            result["objects"][key] = {"type": t, "pending": "binary"}; continue
        try:
            raw = get(asset_url("Yaml", cols[f], o.path_id)).decode("utf-8")
        except Exception as e:
            result["unmatched"].append({"key": key, "type": t, "why": "yaml fetch: " + str(e)[:100]}); continue
        docs = split_docs(raw)
        if not docs:
            result["unmatched"].append({"key": key, "type": t, "why": "no yaml: " + raw[:120]}); continue
        _, _, body = docs[0]
        m = re.search(r"^  m_Name: (.*)$", body, re.M); name = m.group(1) if m else None
        nb = norm(body)
        cands = [c for c in exp_index.get((cid, name), []) if norm(c[2]) == nb]
        if not cands:
            result["unmatched"].append({"key": key, "type": t, "name": name, "why": "no identical exported document"}); continue
        def aligned(ebody):
            raws = PPTR_RAW.findall(body); exps = PPTR_EXP.findall(ebody)
            if len(raws) != len(exps): return None
            return [(f"{eg}:{ef}", f"{dep_name(f, int(rf))}:{rp}") for (rf, rp, rc), (ef, eg, et) in zip(raws, exps) if int(rp) != 0 and eg]
        # a candidate is acceptable only if its references agree with every reference mapping already proven
        ok = [c for c in cands if aligned(c[2]) is not None and all(ref_map.get(k, v) == v for k, v in aligned(c[2]))]
        if not ok:
            result["unmatched"].append({"key": key, "type": t, "name": name, "why": "identical body but inconsistent references"}); continue
        ok.sort(key=lambda c: used[(c[0], c[1])])
        if len(ok) > 1: result["ambiguous"].append({"key": key, "name": name, "candidates": [f"{c[0]}#{c[1]}" for c in ok]})
        rel, anchor, ebody = ok[0]; used[(rel, anchor)] += 1
        result["objects"][key] = {"type": t, "name": name, "file": rel, "fileID": anchor, "guid": meta_guid.get(rel), "identicalCandidates": len(ok)}
        for k, v in aligned(ebody):
            ref_map[k] = v
    print(f, len(result["objects"]), "unmatched", len(result["unmatched"]), flush=True)

# ---- binary assets: fonts (bytes), cubemaps/textures (pixels through the same tool)
for key, row in list(result["objects"].items()):
    if row.get("pending") != "binary": continue
    f, pid = key.rsplit(":", 1); pid = int(pid)
    if row["type"] == "Font":
        data = get(asset_url("Font", cols[f], pid))
        h = hashlib.sha256(data).hexdigest()
        cands = [r for r in meta_guid if r.endswith(".ttf") and hashlib.sha256(open(os.path.join(ar_assets, r), "rb").read()).hexdigest() == h]
        row.update({"sha256": h, "file": cands[0] if cands else None, "guid": meta_guid.get(cands[0]) if cands else None, "identicalCandidates": len(cands), "fileID": 12800000})
    elif row["type"] == "Cubemap":
        data = get(asset_url("Image", cols[f], pid, "&Extension=png"))
        h = hashlib.sha256(data).hexdigest()
        cands = [r for r in meta_guid if r.startswith("Cubemap/") and r.endswith(".png") and hashlib.sha256(open(os.path.join(ar_assets, r), "rb").read()).hexdigest() == h]
        row.update({"pngSha256": h, "file": cands[0] if cands else None, "guid": meta_guid.get(cands[0]) if cands else None, "identicalCandidates": len(cands), "fileID": 8900000})
    row.pop("pending", None)
result["refs"] = ref_map
result["guidFiles"] = guid_file
json.dump(result, open(out, "w"), ensure_ascii=False, indent=0)
c = collections.Counter(r["type"] for r in result["objects"].values())
print("mapped:", dict(c)); print("unmatched:", collections.Counter(u["type"] for u in result["unmatched"])); print("ambiguous (identical content):", len(result["ambiguous"]))
print("refs:", len(ref_map), "conflicts:", len(result.get("refConflicts", [])))
