# Recover string-literal field initialisers of a constructor: register tracking of literal loads and stores to [this,#off]
# Usage: ctor_string_fields.py <VA hex> <len hex>
import sys, json, struct, capstone, pickle
SO='/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so'
f=open(SO,'rb').read()
rel=pickle.load(open('/home/user/park/tools/il2cpp_scripts/relocs.pkl','rb'))
d=json.load(open('/home/user/park/il2cpp_dump/il2cppdumper/script.json'))
lit={x['Address']:x['Value'] for x in d['ScriptString']}
md=capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
a=int(sys.argv[1],16); n=int(sys.argv[2],16)
page={}; slot={}; val={}; this={'x0'}
out={}
for i in md.disasm(f[a-0x4000:a-0x4000+n], a):
    ops=i.op_str.replace('[','').replace(']','').replace('!','').split(', ')
    m=i.mnemonic
    if m=='adrp': page[ops[0]]=int(ops[1].lstrip('#'),16); continue
    if m=='mov' and len(ops)==2 and ops[1] in this: this.add(ops[0]); continue
    if m=='ldr' and len(ops)>=3 and ops[1] in page and ops[2].startswith('#'):
        t=page[ops[1]]+int(ops[2].lstrip('#'),16)
        if t in rel and isinstance(rel[t],int): slot[ops[0]]=rel[t]
        else: slot[ops[0]]=t
        continue
    if m=='ldr' and len(ops)==2 and ops[1] in slot:
        s=slot[ops[1]]
        if s in lit: val[ops[0]]=lit[s]
        continue
    if m in ('str','stp') and ops[-2 if ops[-1].startswith('#') else -1] in this:
        base_i=-2 if ops[-1].startswith('#') else -1
        off=int(ops[-1].lstrip('#'),16) if ops[-1].startswith('#') else 0
        regs=ops[:base_i]
        for k,r in enumerate(regs):
            if r in val: out[off+8*k]=val[r]
for k in sorted(out): print(hex(k), out[k])
