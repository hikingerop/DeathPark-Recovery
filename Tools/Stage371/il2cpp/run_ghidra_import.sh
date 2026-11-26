#!/usr/bin/env bash
# Re-create the Ghidra project for libil2cpp.so: import without auto-analysis, parse the fixed il2cpp header,
# apply Il2CppDumper names, mark IL2CPP runtime helpers.  ~1 minute, ~3 GB RAM.
set -euo pipefail
T=/home/user/park/tools; D=/home/user/park/il2cpp_dump/il2cppdumper
rm -rf "$T/ghidra_proj"; mkdir -p "$T/ghidra_proj"
"$T/ghidra/ghidra_11.4.2_PUBLIC/support/analyzeHeadless" "$T/ghidra_proj" park \
  -import /home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so -noanalysis -loader ElfLoader -loader-imagebase 0 \
  -max-cpu 2 -scriptPath "$T/ghidra_scripts" \
  -postScript ParseIl2CppHeader.java "$D/il2cpp_ghidra.h" \
  -postScript ApplyIl2CppNames.java "$D/script.json" \
  -postScript MarkIl2CppRuntime.java > "$T/ghidra_import.log" 2>&1
grep -E "Parsed header|ScriptMethod:|Import succeeded" "$T/ghidra_import.log"
