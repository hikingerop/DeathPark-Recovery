// Ghidra 11.4.2 decompilation of IL2CPP class InventoryEventArgs from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryEventArgs$$.ctor  @ VA 0xE374A8 (file offset 0xE334A8)
// il2cpp signature: void InventoryEventArgs___ctor (InventoryEventArgs_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryEventArgs___ctor
               (InventoryEventArgs_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  if ((bRam000000000205a1a1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd518);
    bRam000000000205a1a1 = 1;
  }
  if (*(int *)(_DAT_01edd518 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_EventArgs___ctor((System_EventArgs_o *)__this,(MethodInfo *)0x0);
  (__this->fields).Item = item;
  return;
}


