// Ghidra 11.4.2 decompilation of IL2CPP class LeverEventArgs from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LeverEventArgs$$.ctor  @ VA 0xE33670 (file offset 0xE2F670)
// il2cpp signature: void LeverEventArgs___ctor (LeverEventArgs_o* __this, int32_t leverType, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LeverEventArgs___ctor(LeverEventArgs_o *__this,int32_t leverType,MethodInfo *method)

{
  if ((bRam000000000205a179 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd518);
    bRam000000000205a179 = 1;
  }
  if (*(int *)(_DAT_01edd518 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_EventArgs___ctor((System_EventArgs_o *)__this,(MethodInfo *)0x0);
  (__this->fields).LeverType = leverType;
  return;
}


