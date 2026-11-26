// Decompile all methods of the given IL2CPP classes (including nested compiler-generated types).
// Applies the Il2CppDumper signatures (script.json) to each target function and to its direct callees first.
// Usage (headless, -process): -postScript DecompileIl2CppClasses.java <script.json> <outDir> <Class1> [<Class2> ...]
// A class argument "Foo" selects functions named "Foo$$*" and "Foo.<...>*$$*" (nested types).
//@category IL2CPP
import com.google.gson.*;
import ghidra.app.cmd.function.ApplyFunctionSignatureCmd;
import ghidra.app.decompiler.*;
import ghidra.app.script.GhidraScript;
import ghidra.app.util.cparser.C.CParserUtils;
import ghidra.program.model.address.Address;
import ghidra.program.model.data.FunctionDefinitionDataType;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import java.io.*;
import java.util.*;

public class DecompileIl2CppClasses extends GhidraScript {
    private final Map<Long, String> sigByAddr = new HashMap<>();
    private final Map<Long, String> nameByAddr = new HashMap<>();
    private final Set<Long> applied = new HashSet<>();

    private void applySig(Function f) {
        long a = f.getEntryPoint().getOffset();
        if (applied.contains(a)) return;
        applied.add(a);
        String sig = sigByAddr.get(a);
        if (sig == null) return;
        try {
            FunctionDefinitionDataType fd = CParserUtils.parseSignature((ghidra.app.services.DataTypeManagerService) null, currentProgram, sig, false);
            if (fd == null) return;
            ApplyFunctionSignatureCmd cmd = new ApplyFunctionSignatureCmd(f.getEntryPoint(), fd, SourceType.USER_DEFINED);
            cmd.applyTo(currentProgram, monitor);
            // keep the il2cpp-style name
            String n = nameByAddr.get(a);
            if (n != null) f.setName(n.replace(' ', '-'), SourceType.USER_DEFINED);
        } catch (Exception e) {
            println("sig fail @" + Long.toHexString(a) + ": " + sig + " : " + e.getMessage());
        }
    }

    // Walk the flow from the entry; an unconditional branch into the entry of another known function is an
    // il2cpp tail call: mark it CALL_RETURN so that the callee is not merged into this function's body.
    private void markTailCalls(Address entry) {
        Listing listing = currentProgram.getListing();
        Deque<Address> work = new ArrayDeque<>();
        Set<Address> seen = new HashSet<>();
        work.push(entry);
        while (!work.isEmpty()) {
            Address a = work.pop();
            if (!seen.add(a)) continue;
            Instruction ins = listing.getInstructionAt(a);
            if (ins == null) continue;
            ghidra.program.model.symbol.FlowType ft = ins.getFlowType();
            Address[] flows = ins.getFlows();
            if (ft.isJump() && ft.isUnConditional() && flows.length == 1 && !flows[0].equals(entry)
                    && getFunctionAt(flows[0]) != null) {
                ins.setFlowOverride(ghidra.program.model.listing.FlowOverride.CALL_RETURN);
                continue;
            }
            if (ft.isJump() || ft.isConditional()) {
                for (Address t : flows) work.push(t);
            }
            Address fall = ins.getFallThrough();
            if (fall != null) work.push(fall);
        }
    }

    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        String json = args[0];
        File outDir = new File(args[1]);
        outDir.mkdirs();
        List<String> classes = new ArrayList<>(Arrays.asList(args).subList(2, args.length));
        JsonObject root;
        try (FileReader r = new FileReader(json)) {
            root = JsonParser.parseReader(r).getAsJsonObject();
        }
        Map<String, List<long[]>> byClass = new LinkedHashMap<>();
        List<Object[]> methods = new ArrayList<>();
        for (JsonElement e : root.getAsJsonArray("ScriptMethod")) {
            JsonObject o = e.getAsJsonObject();
            long a = o.get("Address").getAsLong();
            String n = o.get("Name").getAsString();
            sigByAddr.putIfAbsent(a, o.get("Signature").getAsString());
            nameByAddr.putIfAbsent(a, n);
            methods.add(new Object[] { a, n, o.get("Signature").getAsString() });
        }
        int tx = currentProgram.startTransaction("decompile classes");
        try {
            DecompInterface di = new DecompInterface();
            DecompileOptions opts = new DecompileOptions();
            di.setOptions(opts);
            di.toggleCCode(true);
            di.toggleSyntaxTree(true);
            di.setSimplificationStyle("decompile");
            di.openProgram(currentProgram);
            for (String cls : classes) {
                List<Object[]> sel = new ArrayList<>();
                for (Object[] m : methods) {
                    String n = (String) m[1];
                    if (n.startsWith(cls + "$$") || n.startsWith(cls + ".<")) sel.add(m);
                }
                sel.sort(Comparator.comparingLong(m -> (Long) m[0]));
                // apply signatures to targets and to direct callees
                for (Object[] m : sel) {
                    Address ea = toAddr((Long) m[0]);
                    disassemble(ea);
                    Function f = getFunctionAt(ea);
                    if (f == null) continue;
                    markTailCalls(ea);
                    ghidra.app.cmd.function.CreateFunctionCmd.fixupFunctionBody(currentProgram, f, monitor);
                    applySig(f);
                    for (Function c : f.getCalledFunctions(monitor)) applySig(c);
                }
                String fileName = cls.replace('<', '_').replace('>', '_');
                try (PrintWriter pw = new PrintWriter(new OutputStreamWriter(new FileOutputStream(new File(outDir, fileName + ".c")), "UTF-8"))) {
                    pw.println("// Ghidra 11.4.2 decompilation of IL2CPP class " + cls + " from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json");
                    for (Object[] m : sel) {
                        long a = (Long) m[0];
                        Function f = getFunctionAt(toAddr(a));
                        pw.println();
                        pw.println("// ===== " + m[1] + "  @ VA 0x" + Long.toHexString(a).toUpperCase() + " (file offset 0x" + Long.toHexString(a - 0x4000).toUpperCase() + ")");
                        pw.println("// il2cpp signature: " + m[2]);
                        if (f == null) { pw.println("// (no function)"); continue; }
                        DecompileResults res = di.decompileFunction(f, 120, monitor);
                        if (res == null || !res.decompileCompleted()) {
                            pw.println("// decompile failed: " + (res == null ? "null" : res.getErrorMessage()));
                            continue;
                        }
                        pw.println(res.getDecompiledFunction().getC());
                    }
                }
                println("decompiled " + cls + ": " + sel.size() + " methods");
            }
            di.dispose();
        } finally {
            currentProgram.endTransaction(tx, true);
        }
    }
}
