# Export serialized field values of every MonoBehaviour in level0..level11 (and globalgamemanagers.assets),
# using type trees generated from IL2CPP metadata (global-metadata.dat + libil2cpp.so).
# Every object is read with a strict byte check: a read that does not consume the object exactly is reported as failed.
# Usage: python3 -I export_monobehaviours.py <apk work dir> <out dir>
import sys, os, json, collections
import UnityPy
from UnityPy.helpers.TypeTreeGenerator import TypeTreeGenerator

work, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
class FixedGenerator(TypeTreeGenerator):
    # The generated base node m_Enabled lacks kAlignBytes (0x4000); Unity serializes MonoBehaviour.m_Enabled
    # as UInt8 followed by 4-byte alignment. The node list is rebuilt with the flag before the tree is built.
    def get_nodes_up(self, assembly, fullname):
        from UnityPy.helpers.TypeTreeNode import TypeTreeNode
        key = (assembly, fullname)
        if key in self.cache:
            return self.cache[key]
        asm = assembly if assembly.endswith(".dll") else assembly + ".dll"
        base = self.get_nodes(asm, fullname)
        nodes = []
        for n in base:
            flag = n.m_MetaFlag
            if n.m_Level == 1 and n.m_Name == "m_Enabled":
                flag |= 0x4000
            nodes.append(TypeTreeNode(n.m_Level, n.m_Type, n.m_Name, 0, 0, m_MetaFlag=flag))
        node = TypeTreeNode.from_list(nodes)
        self.cache[key] = node
        return node

gen = FixedGenerator("6000.0.66f2", "AssetStudio")
gen.load_il2cpp(open(f"{work}/apkdata/lib/arm64-v8a/libil2cpp.so", "rb").read(),
                open(f"{work}/apkdata/assets/bin/Data/Managed/Metadata/global-metadata.dat", "rb").read())

def jsonable(v):
    if isinstance(v, dict): return {k: jsonable(x) for k, x in v.items()}
    if isinstance(v, (list, tuple)): return [jsonable(x) for x in v]
    if isinstance(v, (bytes, bytearray)): return {"bytes": len(v)}
    return v

# MonoScript table (all scene scripts live in globalgamemanagers.assets)
scripts = {}
for o in UnityPy.load(f"{work}/globalgamemanagers.assets").objects:
    if o.type.name == "MonoScript":
        m = o.read()
        scripts[o.path_id] = (m.m_AssemblyName, m.m_Namespace, m.m_ClassName)

summary = {}
files = [f"level{i}" for i in range(12)]
for fname in files:
    env = UnityPy.load(f"{work}/{fname}", f"{work}/globalgamemanagers.assets")
    env.typetree_generator = gen
    rows = []; stats = collections.Counter()
    for o in env.objects:
        if o.type.name != "MonoBehaviour" or o.assets_file.name != fname: continue
        row = {"pathId": str(o.path_id)}
        try:
            d = o.read_typetree(check_read=True)
        except Exception as e:
            stats["readFailed"] += 1; row["error"] = "read: " + str(e)[:120]
            try:
                d = o.read_typetree(check_read=False)
            except Exception:
                rows.append(row); continue
        sp = d["m_Script"]
        exts = o.assets_file.externals
        ext = exts[sp["m_FileID"] - 1].path if 0 < sp["m_FileID"] <= len(exts) else f"fileID{sp['m_FileID']}"
        asm, ns, cls = scripts.get(sp["m_PathID"], ("?", "?", "?")) if "globalgamemanagers" in ext else ("?", "?", ext)
        row.update({"gameObject": str(d["m_GameObject"]["m_PathID"]), "assembly": asm, "namespace": ns, "class": cls,
                    "enabled": bool(d.get("m_Enabled", 1)),
                    "data": jsonable({k: v for k, v in d.items() if k not in ("m_GameObject", "m_Enabled", "m_Script", "m_Name", "m_EditorHideFlags", "m_EditorClassIdentifier")})})
        if "error" not in row: stats["ok"] += 1
        rows.append(row)
    idx = int(fname[5:])
    json.dump({"sceneIndex": idx, "monoBehaviours": rows}, open(f"{out}/MonoBehaviours_{idx:02d}.json", "w"), ensure_ascii=False)
    summary[fname] = dict(stats)
    print(fname, dict(stats), flush=True)
json.dump(summary, open(f"{out}/MonoBehaviours_summary.json", "w"), indent=1)
