# print string references (adrp+add pairs) inside a function range: strrefs.py <hexaddr> <ninstr>
import sys, capstone
f=open('/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so','rb').read()
md=capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
def v2o(v):
    if 0xc48410<=v<0x1d22a40: return v-0x4000
    if 0x1d22a40<=v<0x1e7fbc0: return v-0x8000
    if 0x1e7fbc0<=v: return v-0xc000
    return v
addr=int(sys.argv[1],16); n=int(sys.argv[2])
regs={}
for i in md.disasm(f[v2o(addr):v2o(addr)+n*4], addr):
    line=f"{i.address:#x} {i.mnemonic} {i.op_str}"
    if i.mnemonic=='adrp':
        r,imm=i.op_str.split(', #'); regs[r]=int(imm,16)
    elif i.mnemonic=='add' and '#' in i.op_str:
        p=i.op_str.split(', ')
        if len(p)==3 and p[1] in regs:
            t=regs[p[1]]+int(p[2].lstrip('#'),16)
            o=v2o(t)
            s=f[o:o+60].split(b'\0')[0]
            line+=f"   ; {t:#x} {s!r}"
    print(line)
