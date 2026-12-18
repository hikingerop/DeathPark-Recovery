# Decode Unity source-generated MonoScript tables (file paths + type names) from global-metadata.dat
# using the <PrivateImplementationDetails> RVA-data offsets printed by Il2CppDumper in dump.cs.
import re, struct, json, sys
META='/home/user/park/apk/apkdata/assets/bin/Data/Managed/Metadata/global-metadata.dat'
DUMP='/home/user/park/tools/libcheck/dump/dump.cs'
OUT='/home/user/park/reports/libraries/apk_monoscript_files.json'
d=open(META,'rb').read()
txt=open(DUMP,encoding='utf-8').read()
# image ranges by TypeDefIndex
imgs=[(m.group(2),int(m.group(3))) for m in re.finditer(r'^// Image (\d+): (\S+) - (\d+)$',txt,re.M)]
imgs.sort(key=lambda x:x[1])
def image_of(tdi):
    r=None
    for n,s in imgs:
        if s<=tdi: r=n
    return r
def dec_files(b):
    i=0; out=[]
    while i<len(b):
        if i+8>len(b): return None
        cnt,ln=struct.unpack_from('>ii',b,i); i+=8
        if ln<=0 or ln>1000 or cnt<0 or cnt>1000: return None
        s=b[i:i+ln]; i+=ln
        try: s=s.decode('utf-8')
        except: return None
        out.append({'path':s,'typeCount':cnt})
    return out
def dec_types(b):
    i=0; out=[]
    while i<len(b):
        if i+5>len(b): return None
        flag=b[i]; ln=struct.unpack_from('>i',b,i+1)[0]; i+=5
        if ln<=0 or ln>1000: return None
        s=b[i:i+ln]; i+=ln
        try: s=s.decode('utf-8')
        except: return None
        if '|' not in s: return None
        out.append({'type':s,'flag':flag})
    return out
res={}
for m in re.finditer(r'internal sealed class <PrivateImplementationDetails> // TypeDefIndex: (\d+)\n\{\n(.*?)\n\}',txt,re.S):
    tdi=int(m.group(1)); img=image_of(tdi)
    for fm in re.finditer(r'__StaticArrayInitTypeSize=(\d+) \w+ /\*Metadata offset 0x([0-9A-F]+)\*/',m.group(2)):
        size=int(fm.group(1)); off=int(fm.group(2),16)
        b=d[off:off+size]
        f=dec_files(b)
        if f: res.setdefault(img,{})['files']=f; continue
        t=dec_types(b)
        if t: res.setdefault(img,{})['types']=t
# attach types to files in order
for img,v in res.items():
    if 'files' in v and 'types' in v:
        it=iter(v['types']); 
        for f in v['files']:
            f['types']=[next(it)['type'] for _ in range(f['typeCount'])]
        del v['types']
json.dump(res,open(OUT,'w'),indent=1)
for img,v in sorted(res.items()):
    print(img, len(v.get('files',[])))
