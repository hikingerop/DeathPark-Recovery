# list metadata (TypeInfo/Method/STR) initialised per method in a readable decompilation
import sys,re
t=open(sys.argv[1],encoding='utf-8').read()
for blk in re.split(r'\n// ===== ', t)[1:]:
    name=blk.split('  @')[0]
    items=re.findall(r'il2cpp_codegen_initialize_runtime_metadata(?:_b)?\s*\(\s*&?\s*(.*?)\);', blk, re.S)
    items=[re.sub(r'\s+','',i) for i in items]
    seen=[]
    for i in items:
        if i not in seen: seen.append(i)
    if seen: print(name+':', ', '.join(seen))
