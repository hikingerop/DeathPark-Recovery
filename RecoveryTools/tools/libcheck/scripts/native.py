"""Native (ARM64) analysis of libil2cpp.so: per-method string literal / metadata usage references and direct callees.
Function extents come from .eh_frame (FDE pc_begin/pc_range); GOT slots are resolved through .rela.dyn;
metadata-usage variable addresses come from Il2CppDumper's script.json."""
import struct, json, os, pickle, bisect
SO='/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so'
SCRIPT='/home/user/park/tools/libcheck/dump/script.json'
CACHE='/home/user/park/tools/libcheck/work/native_cache.pkl'
class Native:
    def __init__(self):
        self.d=open(SO,'rb').read()
        d=self.d
        phoff=struct.unpack_from('<Q',d,0x20)[0]; phnum=struct.unpack_from('<H',d,0x38)[0]
        self.segs=[]; dyn=None
        for i in range(phnum):
            p_type,p_flags,p_offset,p_vaddr,p_paddr,p_filesz,p_memsz,p_align=struct.unpack_from('<IIQQQQQQ',d,phoff+i*56)
            if p_type==1: self.segs.append((p_vaddr,p_offset,p_filesz,p_memsz))
            if p_type==2: dyn=(p_vaddr,p_offset,p_filesz)
        tags={}
        for i in range(0,dyn[2],16):
            t,v=struct.unpack_from('<qQ',d,dyn[1]+i)
            if t==0: break
            tags.setdefault(t,v)
        self.reloc={}
        symtab=self.off(tags[6]); strtab=self.off(tags[5])
        def symval(idx):
            return struct.unpack_from('<Q',d,symtab+idx*24+8)[0]
        for base,sz in ((tags[7],tags[8]),(tags[0x17],tags[2])):
            o=self.off(base)
            for r_off,r_info,r_add in struct.iter_unpack('<QQq',d[o:o+sz]):
                typ=r_info&0xffffffff; sym=r_info>>32
                if typ==1027: self.reloc[r_off]=r_add
                elif typ in (1025,257,1026):
                    v=symval(sym)
                    if v: self.reloc[r_off]=v+(r_add if typ!=1026 else 0)
        self.funcs=self._eh_frame()
        self.fstarts=[f[0] for f in self.funcs]
        s=json.load(open(SCRIPT))
        self.strvar={x['Address']:x['Value'] for x in s['ScriptString']}
        self.metavar={x['Address']:x['Name'] for x in s['ScriptMetadata']}
        self.methvar={x['Address']:x['Name'] for x in s['ScriptMetadataMethod']}
    def off(self,va):
        for v,o,fs,ms in self.segs:
            if v<=va<v+fs: return o+va-v
        raise KeyError(hex(va))
    def u32(self,va): return struct.unpack_from('<I',self.d,self.off(va))[0]
    def _eh_frame(self):
        d=self.d
        # locate .eh_frame_hdr via section headers
        shoff=struct.unpack_from('<Q',d,0x28)[0]; shnum,shstrndx=struct.unpack_from('<HH',d,0x3c)
        secs={}
        sh=[struct.unpack_from('<IIQQQQIIQQ',d,shoff+i*64) for i in range(shnum)]
        so=sh[shstrndx][4]
        for s in sh:
            n=d[so+s[0]:d.index(b'\0',so+s[0])].decode(); secs[n]=s
        hdr=secs['.eh_frame_hdr']; hva=hdr[3]; ho=hdr[4]
        ver,ptr_enc,cnt_enc,tab_enc=d[ho:ho+4]
        assert ver==1 and tab_enc==0x3b, (ver,ptr_enc,cnt_enc,tab_enc)
        p=ho+4
        p+=4  # eh_frame_ptr (sdata4 pcrel)
        assert cnt_enc==0x03
        fde_count=struct.unpack_from('<I',d,p)[0]; p+=4
        cies={}
        out=[]
        def uleb(o):
            r=0;s=0
            while True:
                b=d[o];o+=1;r|=(b&0x7f)<<s;s+=7
                if b<0x80: return r,o
        def sleb(o):
            r=0;s=0
            while True:
                b=d[o];o+=1;r|=(b&0x7f)<<s;s+=7
                if b<0x80:
                    if b&0x40: r-=1<<s
                    return r,o
        def cie_enc(co):
            if co in cies: return cies[co]
            length=struct.unpack_from('<I',d,co)[0]; o=co+8
            ver=d[o];o+=1
            e=d.index(b'\0',o); aug=d[o:e].decode(); o=e+1
            _,o=uleb(o); _,o=sleb(o)
            if ver==1: o+=1
            else: _,o=uleb(o)
            enc=0
            if aug.startswith('z'):
                _,o=uleb(o)
                for ch in aug[1:]:
                    if ch=='R': enc=d[o];o+=1
                    elif ch=='L': o+=1
                    elif ch=='P':
                        pe=d[o];o+=1
                        o+= {0x0b:4,0x1b:4,0x9b:4,0x03:4,0x00:8,0x04:8}.get(pe&0x7f|0 if False else pe,4) if (pe&0x0f) in (0x03,0x0b) else 8
                    elif ch=='S' or ch=='B': pass
            cies[co]=enc; return enc
        eh=secs['.eh_frame']; eva=eh[3]; eo=eh[4]
        for i in range(fde_count):
            iloc,faddr=struct.unpack_from('<ii',d,p+i*8)
            fva=hva+faddr; fo=eo+(fva-eva)
            length=struct.unpack_from('<I',d,fo)[0]
            cptr=struct.unpack_from('<I',d,fo+4)[0]
            co=fo+4-cptr
            enc=cie_enc(co)
            assert enc==0x1b, hex(enc)
            pcb=struct.unpack_from('<i',d,fo+8)[0]+fva+8
            rng=struct.unpack_from('<i',d,fo+12)[0]
            out.append((pcb,pcb+rng))
        out.sort()
        return out
    def func_range(self,va):
        i=bisect.bisect_right(self.fstarts,va)-1
        if i>=0 and self.funcs[i][0]<=va<self.funcs[i][1]: return self.funcs[i]
        return None
    def analyze(self,va):
        """Return dict(strings=[...], types=[...], methods=[...], callees=[...], size=n) for function at va."""
        r=self.func_range(va)
        if r is None or r[0]!=va: return None
        start,end=r
        o=self.off(start); n=(end-start)//4
        words=struct.unpack_from('<%dI'%n,self.d,o)
        regs={}
        addrs=[]; callees=[]
        def step(w,pc):
            # returns True if handled as data-flow instruction
            if (w&0x9F000000)==0x90000000:  # ADRP
                rd=w&31; immlo=(w>>29)&3; immhi=(w>>5)&0x7FFFF
                imm=(immhi<<2)|immlo
                if imm&(1<<20): imm-=1<<21
                regs[rd]=(pc&~0xFFF)+(imm<<12); return True
            if (w&0xFF800000)==0x91000000:  # ADD imm 64
                rd=w&31; rn=(w>>5)&31; sh=(w>>22)&1; imm=(w>>10)&0xFFF
                if rn in regs:
                    a=regs[rn]+(imm<<(12*sh)); addrs.append(a); regs[rd]=a
                else: regs.pop(rd,None)
                return True
            if (w&0xFFC00000)==0xF9400000:  # LDR x, [xn,#imm] 64
                rt=w&31; rn=(w>>5)&31; imm=((w>>10)&0xFFF)*8
                if rn in regs:
                    a=regs[rn]+imm; addrs.append(a)
                    if a in self.reloc: regs[rt]=self.reloc[a]; addrs.append(self.reloc[a])
                    else: regs.pop(rt,None)
                else: regs.pop(rt,None)
                return True
            return False
        for i,w in enumerate(words):
            pc=start+i*4
            if (w&0xFC000000)==0x14000000:  # B: follow erratum-843419 / range-extension veneers outside the function
                imm=w&0x3FFFFFF
                if imm&(1<<25): imm-=1<<26
                tgt=pc+imm*4
                if not (start<=tgt<end):
                    # erratum-843419 veneer: <one data-flow insn>; B pc+4
                    try:
                        v0=self.u32(tgt); v1=self.u32(tgt+4)
                        bimm=v1&0x3FFFFFF
                        if bimm&(1<<25): bimm-=1<<26
                        if (v1&0xFC000000)==0x14000000 and tgt+4+bimm*4==pc+4:
                            step(v0,tgt)
                    except KeyError: pass
                continue
            if step(w,pc): continue
            if (w&0xFC000000)==0x94000000:  # BL
                imm=w&0x3FFFFFF
                if imm&(1<<25): imm-=1<<26
                callees.append(pc+imm*4)
                for r_ in list(regs):
                    if r_<=18 or r_==30: del regs[r_]
                continue
            if (w&0xFFFFFC1F)==0xD63F0000:  # BLR
                for r_ in list(regs):
                    if r_<=18 or r_==30: del regs[r_]
                continue
            if ((w>>26)&7)==5: continue  # other branches / system: no GPR write tracked
            if ((w>>25)&5)==4:  # loads and stores
                if (w>>22)&1:  # load
                    regs.pop(w&31,None)
                    if ((w>>27)&7)==5: regs.pop((w>>10)&31,None)  # load pair
                continue
            regs.pop(w&31,None)  # data processing: destination register
        strs=[];tys=[];mts=[]
        seen=set()
        for a in addrs:
            if a in seen: continue
            seen.add(a)
            if a in self.strvar: strs.append(self.strvar[a])
            elif a in self.metavar: tys.append(self.metavar[a])
            elif a in self.methvar: mts.append(self.methvar[a])
        return {'strings':strs,'meta':tys,'methodrefs':mts,'callees':callees,'size':end-start}
_N=None
def get():
    global _N
    if _N is None:
        _N=Native()
    return _N
if __name__=='__main__':
    import sys
    N=get()
    print(len(N.funcs),'functions;',len(N.reloc),'relocs;',len(N.strvar),'string vars')
    for a in sys.argv[1:]:
        print(json.dumps(N.analyze(int(a,16)),indent=1)[:3000])
