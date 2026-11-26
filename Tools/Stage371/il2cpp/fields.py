# print type declarations (fields + method list) from Il2CppDumper dump.cs: fields.py [-m] Class [Class...]
# Class may be "Ns.Name" or "Name"; nested types use "Outer.<Inner>".
import sys
args=sys.argv[1:]; methods = False
if args and args[0]=='-m': methods=True; args=args[1:]
lines=open('/home/user/park/il2cpp_dump/il2cppdumper/dump.cs', encoding='utf-8').read().split('\n')
starts=[]
ns=''
for i,l in enumerate(lines):
    if l.startswith('// Namespace: '): ns=l[14:].strip()
    if ('class ' in l or 'struct ' in l or 'enum ' in l or 'interface ' in l) and '// TypeDefIndex' in l and not l.startswith('\t'):
        starts.append((i,ns,l))
for c in args:
    for i,ns,l in starts:
        decl=l.split('//')[0]
        toks=decl.replace(':',' : ').split()
        kw=[k for k in ('class','struct','enum','interface') if k in toks]
        if not kw: continue
        name=toks[toks.index(kw[0])+1]
        full=(ns+'.'+name) if ns else name
        if c in (name, full):
            print('== ['+ns+']', l.strip())
            j=i+1
            while not lines[j].startswith('}'):
                s=lines[j].strip()
                if s.startswith('// Methods') and not methods: break
                if s and not s.startswith('// RVA') and s != '{': print('   ', s)
                j+=1
