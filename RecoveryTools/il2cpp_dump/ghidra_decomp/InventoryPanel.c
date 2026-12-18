// Ghidra 11.4.2 decompilation of IL2CPP class InventoryPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryPanel$$Start  @ VA 0xE5441C (file offset 0xE5041C)
// il2cpp signature: void InventoryPanel__Start (InventoryPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryPanel__Start(InventoryPanel_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a2da & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryPanel_ChangeVisibleInventoryPanel__)
    ;
    bRam000000000205a2da = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0x20);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    method_00 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryPanel$$ChangeVisibleInventoryPanel  @ VA 0xE54678 (file offset 0xE50678)
// il2cpp signature: void InventoryPanel__ChangeVisibleInventoryPanel (InventoryPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryPanel__ChangeVisibleInventoryPanel(InventoryPanel_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  (__this->fields)._isInventoryPanelVisible =
       (bool_conflict)((__this->fields)._isInventoryPanelVisible ^ 1);
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive
              (__this_00,(__this->fields)._isInventoryPanelVisible,(MethodInfo *)0x0);
    UnityEngine_Cursor__set_lockState
              ((__this->fields)._isInventoryPanelVisible ^ 1,(MethodInfo *)0x0);
    UnityEngine_Cursor__set_visible((__this->fields)._isInventoryPanelVisible,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryPanel$$.ctor  @ VA 0xE546C8 (file offset 0xE506C8)
// il2cpp signature: void InventoryPanel___ctor (InventoryPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryPanel___ctor(InventoryPanel_o *__this,MethodInfo *method)

{
  (__this->fields)._isInventoryPanelVisible = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


