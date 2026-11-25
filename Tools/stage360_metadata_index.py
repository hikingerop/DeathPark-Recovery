#!/usr/bin/env python3
"""Index metadata v31 declarations, not native method bodies. Validate ECMA tokens and table ownership."""
import argparse,collections,csv,hashlib,json,pathlib,struct,zipfile

def main():
 p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--scripts',required=True);p.add_argument('--out',required=True);a=p.parse_args();out=pathlib.Path(a.out)
 with zipfile.ZipFile(a.apk) as z:b=z.read(next(n for n in z.namelist() if n.endswith('/global-metadata.dat')))
 assert struct.unpack_from('<II',b)==(0xfab11baf,31)
 def table(header,sz):
  off,n=struct.unpack_from('<II',b,header);assert n%sz==0 and off+n<=len(b);return [off+i for i in range(0,n,sz)]
 soff,slen=struct.unpack_from('<II',b,24)
 def s(i):
  assert 0<=i<slen;return b[soff+i:b.index(0,soff+i,soff+slen)].decode('utf8')
 types=[];methods=[];fields=[];images=[];params=[]
 for i in table(160,88):
  vals=struct.unpack_from('<II5iI8i8H2I',b,i);name,ns,byval,decl,parent,element,generic,flags,fs,ms,*_=vals
  counts=vals[16:24];tok=vals[25];assert tok>>24==2
  types.append(dict(name=s(name),namespace=s(ns),typeIndex=byval,parentTypeIndex=parent,declaringTypeIndex=decl,fieldStart=fs,methodStart=ms,methodCount=counts[0],fieldCount=counts[2],token=tok))
 for i in table(48,36):
  name,decl,ret,retToken,ps,generic,tok,flags,iflags,slot,pc=struct.unpack_from('<I5iI4H',b,i);assert tok>>24==6 and 0<=decl<len(types)
  methods.append(dict(name=s(name),owner=decl,returnTypeIndex=ret,parameterStart=ps,parameterCount=pc,token=tok,flags=flags))
 for i in table(96,12):
  name,t,tok=struct.unpack_from('<IiI',b,i);assert tok>>24==4;fields.append(dict(name=s(name),typeIndex=t,token=tok))
 for i in table(88,12):
  name,tok,t=struct.unpack_from('<IIi',b,i);assert tok>>24==8;params.append(dict(name=s(name),typeIndex=t,token=tok))
 owners={}
 for i in table(168,40):
  name,asm,start,count=struct.unpack_from('<IiiI',b,i);im=s(name);assert 0<=start<=len(types) and start+count<=len(types)
  images.append(dict(name=im,typeStart=start,typeCount=count))
  for k in range(start,start+count):assert k not in owners;owners[k]=im.removesuffix('.dll')
 assert len(owners)==len(types)
 for i,t in enumerate(types):
  fs,fc,ms,mc=t['fieldStart'],t['fieldCount'],t['methodStart'],t['methodCount'];assert not fc or 0<=fs<=len(fields)-fc;assert not mc or 0<=ms<=len(methods)-mc and all(x['owner']==i for x in methods[ms:ms+mc]);t['assembly']=owners[i]
 byval={x['typeIndex']:x['namespace']+'.'+x['name'] if x['namespace'] else x['name'] for x in types};byname=collections.defaultdict(list)
 for i,t in enumerate(types):byname[t['assembly'],t['namespace'],t['name']].append(i)
 scripts=list(csv.DictReader(open(a.scripts,encoding='utf-8-sig')));selected={};links=[];unmatched=collections.Counter()
 for r in scripts:
  k=(r['assembly'],r['namespace'],r['class']);matches=byname[k]
  if len(matches)!=1:unmatched['|'.join(k)]+=1;continue
  i=matches[0];t=types[i];links.append(dict(scene=int(r['scene']),gameObject=r['gameobject'],component=r['component'],typeDefinitionIndex=i))
  if i in selected:continue
  fs,fc,ms,mc=t['fieldStart'],t['fieldCount'],t['methodStart'],t['methodCount'];ff=[];mm=[]
  for v in fields[fs:fs+fc] if fc else []:ff.append(dict(v,typeName=byval.get(v['typeIndex'],'')))
  for m in methods[ms:ms+mc] if mc else []:
   pc,ps=m['parameterCount'],m['parameterStart'];assert not pc or 0<=ps<=len(params)-pc
   mm.append(dict(m,returnTypeName=byval.get(m['returnTypeIndex'],''),parameters=[dict(x,typeName=byval.get(x['typeIndex'],'')) for x in params[ps:ps+pc]] if pc else []))
  selected[i]=dict(t,definitionIndex=i,parentTypeName=byval.get(t['parentTypeIndex'],''),fields=ff,methods=mm)
 r=dict(metadataVersion=31,sha256=hashlib.sha256(b).hexdigest(),totalTypeDefinitions=len(types),totalMethodDefinitions=len(methods),totalFieldDefinitions=len(fields),images=len(images),sceneScriptInstances=len(scripts),matchedInstances=len(links),matchedTypes=len(selected),matchedMethods=sum(len(x['methods']) for x in selected.values()),matchedFields=sum(len(x['fields']) for x in selected.values()),unmatched=dict(unmatched),limitations=['Declarations only; no native method body, exact serialized field layout, or gameplay implementation. Type indexes that are not direct type-definition references are left unnamed.'])
 (out/'Reports/Stage360_Metadata_Summary.json').write_text(json.dumps(r,indent=2));(out/'Reports/Stage360_SceneScriptDeclarations.json').write_text(json.dumps(dict(types=list(selected.values()),links=links),ensure_ascii=False,separators=(',',':')));print(r)
if __name__=='__main__':main()
