import sys, glob, os, json
sys.path.insert(0,'/home/user/park/tools/libcheck/scripts')
import pcompile as pc, apicompare as ac
PKG='/opt/unity/6000.0.66f2/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.ugui'
W='/home/user/park/tools/libcheck/work/ugui'
src=sorted(glob.glob(PKG+'/Runtime/UGUI/**/*.cs',recursive=True))
print(len(src),'files; symbols used:',pc.symbols_used(src))
defs=['PACKAGE_PHYSICS','PACKAGE_PHYSICS2D','PACKAGE_TILEMAP','PACKAGE_ANIMATION','PACKAGE_UITOOLKIT']
if len(sys.argv)>1: defs=[d for d in defs if d not in sys.argv[1].split(',')]
dll,errs,used=pc.compile('UnityEngine.UI',src,W,defines=defs,analyzers=True)
print(dll, errs[:10])
pc.apidump(dll,W+'/cand_api.json')
pc.apidump('/home/user/park/tools/libcheck/dump/DummyDll/UnityEngine.UI.dll',W+'/apk_api.json')
R,A,C=ac.compare(W+'/apk_api.json',W+'/cand_api.json')
print(json.dumps(ac.summary(R),indent=1))
json.dump(R,open(W+'/compare.json','w'),indent=1)
for m in R['mismatches'][:60]: print(m)
import native, strcheck
S=strcheck.check(A,C,native.get())
json.dump(S,open(W+'/strings.json','w'),indent=1)
print({k:v for k,v in S.items() if k!='details'})
for d in S['details'][:20]: print(d)
