"""Make Ghidra IL2CPP decompilations readable and write them as Reports/Stage371_GameCode/<Class>.txt.
 - StringLiteral_N   -> the literal text from Il2CppDumper's script.json (ScriptString order)
 - scrambled TypeInfo slots (DAT_01ed4038..DAT_01ee07e0) -> TypeInfo~<inferred name> (see
   scrambled_typeinfo_inferred.json and MANUAL below; '~' marks an inferred, not decoded, name)
 - un-named IL2CPP codegen helper thunks -> descriptive names (identified in TOOLCHAIN.txt)
Usage: python3 -I postprocess_decomp.py <ghidra_decomp_dir> <script.json> <inferred.json> <out_dir> <Class>...
"""
import sys, os, re, json

src, script, inferred, out = sys.argv[1:5]
classes = sys.argv[5:]
d = json.load(open(script))
strings = [x['Value'] for x in d['ScriptString']]
inf = json.load(open(inferred))

# slots not covered by the automatic rules, identified from the code that uses them (see TOOLCHAIN.txt)
MANUAL = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'manual_typeinfo_slots.json')))

HELPERS = {
    'func_0x00d216ec': 'il2cpp_codegen_isinst',
    'func_0x00d21b94': 'il2cpp_codegen_raise_invalid_cast_exception',
    'func_0x00d587cc': 'il2cpp_Interlocked_CompareExchange',
    'func_0x00d216d8': 'il2cpp_codegen_raise_exception',
    'func_0x00d215d8': 'il2cpp_codegen_get_instance_field_address',
    'func_0x00d215d4': 'il2cpp_codegen_nop_d215d4',
    'func_0x00d215dc': 'il2cpp_codegen_write_instance_field_data',
    'func_0x01d1c5e0': 'plt_memcpy_like_1d1c5e0',
    'func_0x01d1c670': '__stack_chk_fail',
    'func_0x00d58bd8': 'il2cpp_codegen_generic_class_init_d58bd8',
    'func_0x00d58f0c': 'il2cpp_codegen_get_interface_invoke_data',
    'func_0x00d21658': 'il2cpp_codegen_array_new',
    'func_0x00e271f8': 'List_T_Add_inline_copy',
    'func_0x00e6d65c': 'MessageManager_get_Instance_inline_copy',
    'func_0x00e6d6ac': 'ProgressManager_get_Instance_inline_copy',
    'func_0x00e52d2c': 'EventManager_get_Instance_inline_copy',
    'func_0x00e3c5b0': 'UnityEngine_Color32_op_Implicit_Color_inline_copy',
}


def slotname(addr):
    k = hex(addr)
    if k in MANUAL: return 'TypeInfo~' + MANUAL[k]['name'].replace(' ', '')
    if k in inf: return 'TypeInfo~' + inf[k]['name'].replace(' ', '')
    return None


def fix(text):
    text = re.sub(r'(_?)StringLiteral_(\d+)', lambda m: ('STR' if m.group(1) else '&STR') + '(' + json.dumps(strings[int(m.group(2))], ensure_ascii=False) + ')', text)
    text = text.replace('&&STR(', '&STR(')

    def dat(m):
        a = int(m.group(2), 16)
        if 0x1ED4038 <= a < 0x1EE07E8:
            n = slotname(a)
            if n: return m.group(1) + n
        return m.group(0)
    text = re.sub(r'(_?)DAT_([0-9a-f]{8})', dat, text)
    for k, v in HELPERS.items():
        text = text.replace(k, v)
    return text


os.makedirs(out, exist_ok=True)
for c in classes:
    fn = c.replace('<', '_').replace('>', '_')
    t = open(os.path.join(src, fn + '.c'), encoding='utf-8').read()
    t = fix(t)
    # index of methods with native addresses
    idx = re.findall(r'^// ===== (.*?)  @ VA (0x[0-9A-F]+) \(file offset (0x[0-9A-F]+)\)', t, re.M)
    head = ['// Stage37.1 game code recovery: decompiled pseudo-code of ' + c,
            '// Source: libil2cpp.so (arm64-v8a) from the APK + global-metadata.dat v31. Decompiler: Ghidra 11.4.2 headless,',
            '// names/signatures: Il2CppDumper 6.7.46 script.json. VA = virtual address in libil2cpp.so (Il2CppDumper "RVA");',
            '// Cpp2IL prints the file offset (VA - 0x4000) as its "RVA". STR("...") = string literal; TypeInfo~X = TypeInfo slot',
            '// whose value is scrambled in the APK file and whose type was inferred from the code (see TOOLCHAIN.txt).',
            '//', '// Methods:']
    head += ['//   %s  VA %s  file offset %s' % (n, va, off) for n, va, off in idx]
    open(os.path.join(out, fn + '.txt'), 'w', encoding='utf-8').write('\n'.join(head) + '\n\n' + t)
    print(c, len(idx), 'methods')
