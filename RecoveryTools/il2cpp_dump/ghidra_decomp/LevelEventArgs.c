// Ghidra 11.4.2 decompilation of IL2CPP class LevelEventArgs from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LevelEventArgs$$.ctor  @ VA 0xE6B2DC (file offset 0xE672DC)
// il2cpp signature: void LevelEventArgs___ctor (LevelEventArgs_o* __this, PlayerLevel_o* level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelEventArgs___ctor(LevelEventArgs_o *__this,PlayerLevel_o *level,MethodInfo *method)

{
  if ((bRam000000000205a3c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd518);
    bRam000000000205a3c2 = 1;
  }
  if (*(int *)(_DAT_01edd518 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_EventArgs___ctor((System_EventArgs_o *)__this,(MethodInfo *)0x0);
  (__this->fields).playerLevel = level;
  return;
}


