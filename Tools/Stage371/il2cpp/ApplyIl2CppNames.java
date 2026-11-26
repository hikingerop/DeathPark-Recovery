// Apply Il2CppDumper script.json names: functions (ScriptMethod), metadata slots (ScriptMetadata,
// ScriptMetadataMethod) and string literal slots (ScriptString -> StringLiteral_<n>).
// Usage (headless): -postScript ApplyIl2CppNames.java /path/to/script.json
//@category IL2CPP
import com.google.gson.*;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.SourceType;
import ghidra.program.model.symbol.SymbolTable;
import java.io.FileReader;

public class ApplyIl2CppNames extends GhidraScript {
    private static String clean(String n) {
        return n.replace(' ', '-');
    }

    @Override
    protected void run() throws Exception {
        String path = getScriptArgs()[0];
        JsonObject root;
        try (FileReader r = new FileReader(path)) {
            root = JsonParser.parseReader(r).getAsJsonObject();
        }
        SymbolTable st = currentProgram.getSymbolTable();
        int tx = currentProgram.startTransaction("apply il2cpp names");
        boolean ok = false;
        try {
            int n = 0;
            for (JsonElement e : root.getAsJsonArray("ScriptMetadata")) {
                JsonObject o = e.getAsJsonObject();
                Address a = toAddr(o.get("Address").getAsLong());
                st.createLabel(a, clean(o.get("Name").getAsString()), SourceType.USER_DEFINED);
                n++;
            }
            println("ScriptMetadata labels: " + n);
            n = 0;
            for (JsonElement e : root.getAsJsonArray("ScriptMetadataMethod")) {
                JsonObject o = e.getAsJsonObject();
                Address a = toAddr(o.get("Address").getAsLong());
                st.createLabel(a, clean(o.get("Name").getAsString()), SourceType.USER_DEFINED);
                n++;
            }
            println("ScriptMetadataMethod labels: " + n);
            n = 0;
            int idx = 0;
            for (JsonElement e : root.getAsJsonArray("ScriptString")) {
                JsonObject o = e.getAsJsonObject();
                Address a = toAddr(o.get("Address").getAsLong());
                st.createLabel(a, "StringLiteral_" + idx, SourceType.USER_DEFINED);
                idx++;
                n++;
            }
            println("ScriptString labels: " + n);
            n = 0;
            int created = 0;
            for (JsonElement e : root.getAsJsonArray("ScriptMethod")) {
                JsonObject o = e.getAsJsonObject();
                long addr = o.get("Address").getAsLong();
                if (addr == 0) continue;
                Address a = toAddr(addr);
                String name = clean(o.get("Name").getAsString());
                Function f = getFunctionAt(a);
                if (f == null) {
                    try {
                        f = createFunction(a, name);
                        if (f != null) created++;
                    } catch (Exception ex) {
                        f = null;
                    }
                    if (f == null) st.createLabel(a, name, SourceType.USER_DEFINED);
                } else {
                    st.createLabel(a, name, SourceType.USER_DEFINED);
                }
                n++;
                if (n % 5000 == 0) println("methods: " + n + " created " + created);
            }
            println("ScriptMethod: " + n + " functions created: " + created);
            ok = true;
        } finally {
            currentProgram.endTransaction(tx, ok);
        }
    }
}
