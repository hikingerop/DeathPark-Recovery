# compact view of a readable decompilation: drop local declarations, metadata-init blocks, class-init checks
import sys,re
t=open(sys.argv[1],encoding='utf-8').read()
out=[]
lines=t.split('\n')
i=0
in_decl=False
while i<len(lines):
    l=lines[i]
    s=l.strip()
    if s.startswith('/* WARNING: Unknown calling') or s.startswith('/* WARNING: Globals starting') or s.startswith('/* WARNING: Subroutine does not return'):
        i+=1; continue
    if s=='{' and i>0 and lines[i-1].strip().endswith(')') and not lines[i-1].startswith(' '):
        out.append(l); in_decl=True; i+=1; continue
    if in_decl:
        if s=='' : in_decl=False; i+=1; continue
        if re.match(r'^[\w<>,\s\*\[\]~]+;$', s): i+=1; continue
        in_decl=False
    # metadata init blocks
    m=re.match(r'^(\s*)if \(\((bRam|cRam)[0-9a-f]+ (& 1\) == 0|== .\\0.)\) \{$', l)
    if m:
        j=i+1; ok=True
        while j<len(lines) and lines[j].strip()!='}':
            if not (lines[j].strip().startswith('il2cpp_codegen_initialize_runtime_metadata') or re.match(r'^\s*(bRam|cRam)[0-9a-f]+ = ', lines[j]) or lines[j].strip().startswith('(&') or lines[j].strip().startswith('method') or lines[j].strip().startswith('p') and ' = extraout' in lines[j] or ' = extraout' in lines[j] or lines[j].strip().startswith('Method_') or lines[j].strip().startswith('&') or lines[j].strip()==');'):
                ok=False; break
            j+=1
        if ok: i=j+1; continue
    m=re.match(r'^(\s*)if \(\*\(int \*\)\(_[\w~<>,\.]+ \+ 0xe4\) == 0\) \{$', l)
    if m and i+2<len(lines) and 'il2cpp_codegen_runtime_class_init' in lines[i+1]:
        j=i+1
        while lines[j].strip()!='}': j+=1
        i=j+1; continue
    out.append(l); i+=1
print('\n'.join(x for x in out))
