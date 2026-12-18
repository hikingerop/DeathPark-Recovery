// Name the IL2CPP codegen runtime helper thunks found in this libil2cpp.so (identified by what they call /
// the exception names they construct, see Reports/Stage371_GameCode/TOOLCHAIN.txt) and mark the raise helpers
// as non-returning, so that disassembly and decompilation do not fall through into the next function.
// Usage (headless): -postScript MarkIl2CppRuntime.java
//@category IL2CPP
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.SourceType;

public class MarkIl2CppRuntime extends GhidraScript {
    private void mark(long a, String name, boolean noReturn) throws Exception {
        Address ad = toAddr(a);
        Function f = getFunctionAt(ad);
        if (f == null) {
            disassemble(ad);
            f = createFunction(ad, name);
        }
        if (f == null) { println("could not create " + name); return; }
        f.setName(name, SourceType.USER_DEFINED);
        f.setNoReturn(noReturn);
        println("marked " + name + " @" + ad + (noReturn ? " (noreturn)" : ""));
    }

    @Override
    protected void run() throws Exception {
        int tx = currentProgram.startTransaction("mark il2cpp runtime");
        try {
            mark(0xd215b4L, "il2cpp_codegen_initialize_runtime_metadata", false);
            mark(0xd215c8L, "il2cpp_codegen_initialize_runtime_metadata_b", false);
            mark(0xd216e8L, "il2cpp_codegen_runtime_class_init", false);
            mark(0xd21804L, "il2cpp_codegen_object_new", false);
            mark(0xd21578L, "il2cpp_codegen_resolve_icall", false);
            mark(0xd2180cL, "il2cpp_codegen_raise_exception_d684f8", true);
            mark(0xd21814L, "il2cpp_codegen_raise_null_reference_exception", true);
            mark(0xd2181cL, "il2cpp_codegen_raise_index_out_of_range_exception", true);
            mark(0xd68568L, "il2cpp_vm_Exception_RaiseNullReferenceException", true);
            mark(0xd685b4L, "il2cpp_vm_Exception_RaiseIndexOutOfRangeException", true);
            mark(0xd684f8L, "il2cpp_vm_Exception_Raise_d684f8", true);
            mark(0xd216d8L, "il2cpp_codegen_raise_exception", true);
            mark(0xd21b94L, "il2cpp_codegen_raise_invalid_cast_exception", true);
            mark(0xd216ecL, "il2cpp_codegen_isinst", false);
            mark(0xd587ccL, "il2cpp_Interlocked_CompareExchange", false);
            mark(0xd215d8L, "il2cpp_codegen_get_instance_field_address", false);
            mark(0xd215dcL, "il2cpp_codegen_write_instance_field_data", false);
            mark(0xd58f0cL, "il2cpp_codegen_get_interface_invoke_data", false);
            mark(0xd21658L, "il2cpp_codegen_array_new", false);
            mark(0x1d1c670L, "__stack_chk_fail", true);
        } finally {
            currentProgram.endTransaction(tx, true);
        }
    }
}
