#!/usr/bin/env bash
# Decompile IL2CPP classes into /home/user/park/il2cpp_dump/ghidra_decomp/<Class>.c
# Usage: run_ghidra_decompile.sh Class1 [Class2 ...]   (or: run_ghidra_decompile.sh @listfile)
set -euo pipefail
T=/home/user/park/tools
args=("$@")
if [[ ${1:-} == @* ]]; then mapfile -t args < "${1:1}"; fi
"$T/ghidra/ghidra_11.4.2_PUBLIC/support/analyzeHeadless" "$T/ghidra_proj" park -process libil2cpp.so -noanalysis \
  -max-cpu 2 -scriptPath "$T/ghidra_scripts" \
  -postScript DecompileIl2CppClasses.java /home/user/park/il2cpp_dump/il2cppdumper/script.json \
  /home/user/park/il2cpp_dump/ghidra_decomp "${args[@]}" > "$T/ghidra_decomp.log" 2>&1
grep -cE "decompiled " "$T/ghidra_decomp.log" || true
