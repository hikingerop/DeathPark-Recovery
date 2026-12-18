// Ghidra 11.4.2 decompilation of IL2CPP class CancelAttackButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CancelAttackButton$$Start  @ VA 0xE4C678 (file offset 0xE48678)
// il2cpp signature: void CancelAttackButton__Start (CancelAttackButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CancelAttackButton__Start(CancelAttackButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a298 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_CancelAttackButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a298 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._button = pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUStack_28->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar1.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CancelAttackButton$$OnClick  @ VA 0xE4C73C (file offset 0xE4873C)
// il2cpp signature: void CancelAttackButton__OnClick (CancelAttackButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CancelAttackButton__OnClick(CancelAttackButton_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  undefined1 uStack_24;
  
  if ((bRam000000000205a299 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a299 = 1;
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (pEVar2 != (EventManager_o *)0x0)) {
    uStack_24 = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (pEVar2,*(System_String_o **)(lVar1 + 0x40),eventParam,in_x4);
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if (lVar1 != 0) {
      eventName = *(System_String_o **)(lVar1 + 0xf8);
      pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  il2cpp_codegen_object_new(_DAT_01eddd38);
      Events_EventsParams_Game_HapticVibration___ctor
                ((Events_EventsParams_Game_HapticVibration_o *)__this_00,4,0.0,(MethodInfo *)0x0);
      if (pEVar2 != (EventManager_o *)0x0) {
        eventParam_00.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
        eventParam_00.klass = __this_00;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (pEVar2,eventName,eventParam_00,in_x4);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CancelAttackButton$$.ctor  @ VA 0xE4C8E0 (file offset 0xE488E0)
// il2cpp signature: void CancelAttackButton___ctor (CancelAttackButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CancelAttackButton___ctor(CancelAttackButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


