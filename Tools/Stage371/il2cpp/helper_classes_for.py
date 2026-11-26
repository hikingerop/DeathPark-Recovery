# List Assembly-CSharp classes (TypeDefIndex 6512..7343) whose methods are called (bl / tail b) by the methods of the given classes.
# Usage: helper_classes_for.py <class list file> -> prints helper class names (not already in the list)
import sys, json, re, capstone, collections
lst=[l.strip() for l in open(sys.argv[1]) if l.strip()]
d=json.load(open('/home/user/park/il2cpp_dump/il2cppdumper/script.json'))
ms=sorted((x['Address'],x['Name']) for x in d['ScriptMethod'] if x['Address'])
name_at={a:n for a,n in ms}
# Assembly-CSharp type names from dump.cs
acs=set(); ns=''
for l in open('/home/user/park/il2cpp_dump/il2cppdumper/dump.cs',encoding='utf-8'):
    if l.startswith('// Namespace: '): ns=l[14:].strip()
    m=re.search(r'\b(?:class|struct|interface|enum) (\S+?)(?= :| //|$).*// TypeDefIndex: (\d+)', l)
    if m and not l.startswith('\t'):
        idx=int(m.group(2))
        if 6512<=idx<7344:
            n=m.group(1).split('.')[0] if ns=='' else m.group(1)
            base=re.sub(r'<.*','',m.group(1).split('.')[0])
            full=(ns+'.'+base) if ns else base
            acs.add(full)
f=open('/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so','rb').read()
md=capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
sel=set(lst)
def owner(n):
    c=n.split('$$')[0]
    c=re.sub(r'\.<.*','',c)       # nested compiler-generated
    c=re.sub(r'<.*','',c)          # generic args
    return c
called=collections.Counter()
for i,(a,n) in enumerate(ms):
    if owner(n) not in sel: continue
    end=ms[i+1][0] if i+1<len(ms) else a+0x400
    for ins in md.disasm(f[a-0x4000:min(end,a+0x8000)-0x4000], a):
        if ins.mnemonic in ('bl','b'):
            try: t=int(ins.op_str.lstrip('#'),16)
            except ValueError: continue
            if t in name_at:
                c=owner(name_at[t])
                if c in acs and c not in sel: called[c]+=1
for c,k in sorted(called.items()): print(c)
