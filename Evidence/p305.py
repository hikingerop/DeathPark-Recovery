import zipfile,struct,re,collections,json, pathlib, hashlib
Z=zipfile.ZipFile('/mnt/data/com.eg.deathpark_209_rs (1).apk'); pre='assets/bin/Data/'
def parse(name):
 ns=Z.namelist(); parts=sorted((int(n.rsplit('split',1)[1]),n) for n in ns if n.startswith(pre+name+'.split'))
 d=b''.join(Z.read(n) for _,n in parts) if parts else Z.read(pre+name)
 meta,sz,offset=struct.unpack_from('>IQQ',d,20); assert sz==len(d); p=d.index(0,48)+1; platform,tt,nt=struct.unpack_from('<i?i',d,p);p+=9;assert not tt
 types=[]
 for _ in range(nt):
  cid,strip,script=struct.unpack_from('<i?h',d,p);p+=7;types.append(cid);p+=16+(16 if cid==114 else 0)
 n,=struct.unpack_from('<i',d,p);p+=4;out={}
 for _ in range(n):
  p=(p+3)&~3;pid,rel,size,idx=struct.unpack_from('<qQIi',d,p);p+=24;out[pid]=(types[idx],d[offset+rel:offset+rel+size])
 return out,d[p:offset]
if __name__=='__main__':
 for name in ['sharedassets0.assets','sharedassets3.assets','level3']:
  o,tail=parse(name);print(name,'tail strings',re.findall(rb'[ -~]{5,}',tail)[-25:])
  for pid,(c,b) in o.items():
   if c==21 or (name=='sharedassets0.assets' and pid==554) or (name=='level3' and c in (157,104,23)):
    print(pid,c,len(b),b[:256].hex(' '),re.findall(rb'[ -~]{4,}',b)[:20]);
    if c==21 or c==23:break
class R:
 def __init__(self,b):self.b=b;self.p=0
 def v(self,fmt):
  a=struct.unpack_from('<'+fmt,self.b,self.p);self.p+=struct.calcsize('<'+fmt);return a[0] if len(a)==1 else a
 def align(self):self.p=(self.p+3)&~3
 def count(self):
  n=self.v('i');assert 0<=n<=10000,(self.p,n);return n
 def s(self):
  n=self.count();a=self.b[self.p:self.p+n];assert len(a)==n;self.p+=n;self.align();return a.decode('utf8')
 def arr(self,f):return [f() for _ in range(self.count())]
def material(b):
 r=R(b);a={'name':r.s(),'shader':r.v('iq'),'validKeywords':r.arr(r.s),'invalidKeywords':r.arr(r.s),'lightmapFlags':r.v('I'),'instancing':bool(r.v('B')),'doubleSidedGI':bool(r.v('B'))};r.align();a['renderQueue']=r.v('i');a['tags']=r.arr(lambda:{'key':r.s(),'value':r.s()});a['disabledPasses']=r.arr(r.s)
 a['textures']=r.arr(lambda:{'key':r.s(),'reference':r.v('iq'),'scale':r.v('ff'),'offset':r.v('ff')});a['ints']=r.arr(lambda:{'key':r.s(),'value':r.v('i')});a['floats']=r.arr(lambda:{'key':r.s(),'value':r.v('f')});a['colors']=r.arr(lambda:{'key':r.s(),'value':r.v('ffff')});a['tail']=b[r.p:].hex();return a
