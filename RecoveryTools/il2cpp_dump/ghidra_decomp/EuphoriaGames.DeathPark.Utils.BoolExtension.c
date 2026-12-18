// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.BoolExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.BoolExtension$$ToFlagString  @ VA 0xEB0980 (file offset 0xEAC980)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_BoolExtension__ToFlagString (bool value, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_BoolExtension__ToFlagString
          (bool value,System_String_o *name,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if ((bRam000000000205a6e4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_350);
    bRam000000000205a6e4 = 1;
  }
  if (value) {
    return name;
  }
  pSVar1 = System_String__Concat(_StringLiteral_350,name,(MethodInfo *)0x0);
  return pSVar1;
}


