// Parse the Il2CppDumper-generated header (converted for Ghidra) into the program's data type manager.
// Usage (headless): -postScript ParseIl2CppHeader.java /path/to/il2cpp_ghidra.h
//@category IL2CPP
import ghidra.app.script.GhidraScript;
import ghidra.app.util.cparser.C.CParser;
import ghidra.program.model.data.DataTypeManager;
import java.io.FileInputStream;

public class ParseIl2CppHeader extends GhidraScript {
    @Override
    protected void run() throws Exception {
        String path = getScriptArgs()[0];
        DataTypeManager dtm = currentProgram.getDataTypeManager();
        int tx = currentProgram.startTransaction("parse il2cpp header");
        boolean ok = false;
        try {
            CParser parser = new CParser(dtm, true, null);
            long t0 = System.currentTimeMillis();
            try (FileInputStream in = new FileInputStream(path)) {
                parser.parse(in);
            }
            println("Parsed header in " + (System.currentTimeMillis() - t0) + " ms; messages: " + parser.getParseMessages());
            ok = true;
        } finally {
            currentProgram.endTransaction(tx, ok);
        }
    }
}
