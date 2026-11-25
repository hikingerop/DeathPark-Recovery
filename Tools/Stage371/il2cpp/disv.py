# disassemble at real VA with segment-aware mapping; resolve adrp+ldr GOT loads via relocations
import sys, capstone, struct, subprocess, json, os, pickle
SO='/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so'
f=open(SO,'rb').read()
def v2o(v):
    if 0xc48410<=v<0x1d22a40: return v-0x4000
    if 0x1d22a40<=v<0x1e7fbc0: return v-0x8000
    if 0x1e7fbc0<=v: return v-0xc000
    return v
cache='/home/user/park/tools/il2cpp_scripts/relocs.pkl'
if not os.path.exists(cache):
    from elftools.elf.elffile import ELFFile
    e=ELFFile(open(SO,'rb'))
    rel={}
    for s in e.iter_sections():
        if s.name in ('.rela.dyn','.rela.plt'):
            syms=e.get_section_by_name('.dynsym')
            for r in s.iter_relocations():
                t=r['r_info_type']; 
                if t==1027: rel[r['r_offset']]=r['r_addend']
                else:
                    sym=syms.get_symbol(r['r_info_sym'])
                    rel[r['r_offset']]=('sym',sym.name, t)
    pickle.dump(rel,open(cache,'wb'))
rel=pickle.load(open(cache,'rb'))
names={}
d=json.load(open('/home/user/park/il2cpp_dump/il2cppdumper/script.json'))
for x in d['ScriptMetadata']: names[x['Address']]=x['Name']
for x in d['ScriptMetadataMethod']: names[x['Address']]=x['Name']
for i,x in enumerate(d['ScriptString']): names[x['Address']]='StringLiteral_%d %r'%(i,x['Value'][:40])
for x in d['ScriptMethod']: names.setdefault(x['Address'], x['Name'])
md=capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
addr=int(sys.argv[1],16); n=int(sys.argv[2])
regs={}
for i in md.disasm(f[v2o(addr):v2o(addr)+n*4], addr):
    line=f"{i.address:#x} {i.mnemonic} {i.op_str}"
    ops=i.op_str.split(', ')
    if i.mnemonic=='adrp':
        regs[ops[0]]=int(ops[1].lstrip('#'),16)
    elif i.mnemonic in('ldr','add') and len(ops)>=2 and any(o.lstrip('[') in regs for o in ops[1:2]):
        base=ops[1].lstrip('[')
        m=[o for o in ops[2:] if o.startswith('#')]
        off=int(m[0].strip('#]!'),16) if m else 0
        t=regs[base]+off
        if i.mnemonic=='ldr':
            if t in rel:
                tgt=rel[t]
                line+=f"   ; GOT {t:#x} -> {tgt if isinstance(tgt,tuple) else hex(tgt)} {names.get(tgt,'') if not isinstance(tgt,tuple) else ''}"
            else:
                line+=f"   ; [{t:#x}] {names.get(t,'')}"
        else:
            line+=f"   ; ={t:#x} {names.get(t,'')}"
    elif i.mnemonic in ('bl','b'):
        t=int(ops[0].lstrip('#'),16); line+=f"   ; {names.get(t,'')}"
    print(line)
