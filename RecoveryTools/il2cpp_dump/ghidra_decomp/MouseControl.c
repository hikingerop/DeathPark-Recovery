// Ghidra 11.4.2 decompilation of IL2CPP class MouseControl from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MouseControl$$Start  @ VA 0xE58DA0 (file offset 0xE54DA0)
// il2cpp signature: void MouseControl__Start (MouseControl_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MouseControl__Start(MouseControl_o *__this,MethodInfo *method)

{
  UnityEngine_Cursor__set_lockState(1,(MethodInfo *)0x0);
  UnityEngine_Cursor__set_visible(false,(MethodInfo *)0x0);
  return;
}



// ===== MouseControl$$Update  @ VA 0xE58DC0 (file offset 0xE54DC0)
// il2cpp signature: void MouseControl__Update (MouseControl_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MouseControl__Update(MouseControl_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *in_x2;
  long lVar2;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a2fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a2fa = 1;
  }
  bVar1 = UnityEngine_Input__GetMouseButtonDown(0,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_00 != (EventManager_o *)0x0)) {
    EventManager__SendEvent
              (__this_00,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x28),in_x2);
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar2 != 0) &&
       ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
      EventManager__SendEvent
                ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                 *(System_String_o **)(lVar2 + 0x38),in_x2);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MouseControl$$.ctor  @ VA 0xE58F0C (file offset 0xE54F0C)
// il2cpp signature: void MouseControl___ctor (MouseControl_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MouseControl___ctor(MouseControl_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


