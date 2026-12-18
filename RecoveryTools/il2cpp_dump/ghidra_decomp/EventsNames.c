// Ghidra 11.4.2 decompilation of IL2CPP class EventsNames from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EventsNames$$.cctor  @ VA 0xE15C68 (file offset 0xE11C68)
// il2cpp signature: void EventsNames___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventsNames___cctor(MethodInfo *method)

{
  undefined8 uVar1;
  undefined1 auVar2 [16];
  
  if ((bRam0000000002059ff8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddae0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee01d8);
    il2cpp_codegen_initialize_runtime_metadata(&UIEventsNames_TypeInfo);
    bRam0000000002059ff8 = 1;
  }
  auVar2 = il2cpp_codegen_object_new(_DAT_01ee01d8);
  PlayerEventsNames___ctor(auVar2._0_8_,auVar2._8_8_);
  **(undefined8 **)(_DAT_01edd5d8 + 0xb8) = auVar2._0_8_;
  auVar2 = il2cpp_codegen_object_new(_UIEventsNames_TypeInfo);
  UIEventsNames___ctor(auVar2._0_8_,auVar2._8_8_);
  uVar1 = _DAT_01eddae0;
  *(UIEventsNames_o **)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8) = auVar2._0_8_;
  auVar2 = il2cpp_codegen_object_new(uVar1);
  GameEventsNames___ctor(auVar2._0_8_,auVar2._8_8_);
  *(GameEventsNames_o **)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10) = auVar2._0_8_;
  return;
}


