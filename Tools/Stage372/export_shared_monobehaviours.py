# Stage37.2: export serialized field values of every MonoBehaviour (ScriptableObject assets: Timeline, PostProcessing,
# game data, ...) in sharedassets0..11.assets, using IL2CPP-generated type trees (same method as Stage37.1
# export_monobehaviours.py, including the m_Enabled alignment fix). Every object is read with a strict byte check.
# Usage: python3 -I export_shared_monobehaviours.py <apk work dir> <out json>
import sys, os, json, collections
import UnityPy
from UnityPy.helpers.TypeTreeGenerator import TypeTreeGenerator
from UnityPy.helpers.TypeTreeNode import TypeTreeNode

work, out = sys.argv[1], sys.argv[2]

class FixedGenerator(TypeTreeGenerator):
    def get_nodes_up(self, assembly, fullname):
        key = (assembly, fullname)
        if key in self.cache:
            return self.cache[key]
        asm = assembly if assembly.endswith(".dll") else assembly + ".dll"
        nodes = []
        for n in self.get_nodes(asm, fullname):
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
    if isinstance(v, (bytes, bytearray)): return {"bytesHex": v.hex()} if len(v) <= 4096 else {"bytesLen": len(v)}
    if isinstance(v, float) and v != v: return "NaN"
    return v

scripts = {}
for o in UnityPy.load(f"{work}/globalgamemanagers.assets").objects:
    if o.type.name == "MonoScript":
        m = o.read()
        scripts[o.path_id] = (m.m_AssemblyName, m.m_Namespace, m.m_ClassName)

result = {"files": {}}
for i in range(12):
    fname = f"sharedassets{i}.assets"
    env = UnityPy.load(f"{work}/{fname}", f"{work}/globalgamemanagers.assets")
    env.typetree_generator = gen
    sf = env.files[fname] if fname in env.files else next(f for f in env.files.values() if getattr(f, "name", "") == fname)
    exts = [e.path for e in sf.externals]
    rows = []; stats = collections.Counter()
    for o in env.objects:
        if o.type.name != "MonoBehaviour" or o.assets_file.name != fname: continue
        row = {"pathId": str(o.path_id)}
        try:
            d = o.read_typetree(check_read=True)
        except Exception as e:
            stats["readFailed"] += 1; row["error"] = "read: " + str(e)[:160]
            try: d = o.read_typetree(check_read=False)
            except Exception:
                rows.append(row); continue
        sp = d["m_Script"]
        ext = exts[sp["m_FileID"] - 1] if 0 < sp["m_FileID"] <= len(exts) else f"fileID{sp['m_FileID']}"
        asm, ns, cls = scripts.get(sp["m_PathID"], ("?", "?", "?")) if "globalgamemanagers" in ext else ("?", "?", ext)
        row.update({"name": d.get("m_Name", ""), "gameObject": str(d["m_GameObject"]["m_PathID"]), "assembly": asm, "namespace": ns, "class": cls,
                    "enabled": bool(d.get("m_Enabled", 1)), "hideFlags": d.get("m_ObjectHideFlags", 0),
                    "data": jsonable({k: v for k, v in d.items() if k not in ("m_GameObject", "m_Enabled", "m_Script", "m_Name", "m_ObjectHideFlags", "m_EditorHideFlags", "m_EditorClassIdentifier")})})
        if "error" not in row: stats["ok"] += 1
        rows.append(row)
    result["files"][fname] = {"externals": exts, "monoBehaviours": rows, "stats": dict(stats)}
    print(fname, dict(stats), flush=True)
json.dump(result, open(out, "w"), ensure_ascii=False)
