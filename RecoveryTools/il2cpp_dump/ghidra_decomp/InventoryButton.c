// Ghidra 11.4.2 decompilation of IL2CPP class InventoryButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryButton$$OnPointerDown  @ VA 0xE4D7E4 (file offset 0xE497E4)
// il2cpp signature: void InventoryButton__OnPointerDown (InventoryButton_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryButton__OnPointerDown
               (InventoryButton_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  UnityEngine_EventSystems_PointerEventData_o *extraout_x1;
  UnityEngine_EventSystems_PointerEventData_o *extraout_x1_00;
  UnityEngine_EventSystems_PointerEventData_o *extraout_x1_01;
  UnityEngine_EventSystems_PointerEventData_o *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  System_Action_o *pSVar1;
  long lVar2;
  EventManager_o *__this_01;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a2a7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a2a7 = 1;
    eventData = extraout_x1;
  }
  pSVar1 = (__this->fields).onSwipe;
  if (pSVar1 != (System_Action_o *)0x0) {
    (*(code *)(pSVar1->fields).super.super.invoke_impl)
              ((pSVar1->fields).super.super.method_code,(pSVar1->fields).super.super.method);
    eventData = extraout_x1_00;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,eventData);
    eventData = extraout_x1_01;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    eventData = extraout_x1_02;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,eventData);
  }
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar2 != 0) {
    eventName = *(System_String_o **)(lVar2 + 0xf8);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_object_new(_DAT_01eddd38);
    Events_EventsParams_Game_HapticVibration___ctor
              ((Events_EventsParams_Game_HapticVibration_o *)__this_00,4,0.0,(MethodInfo *)0x0);
    if (__this_01 != (EventManager_o *)0x0) {
      eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
      eventParam.klass = __this_00;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>(__this_01,eventName,eventParam,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryButton$$.ctor  @ VA 0xE4D920 (file offset 0xE49920)
// il2cpp signature: void InventoryButton___ctor (InventoryButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryButton___ctor(InventoryButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


