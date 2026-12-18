// Ghidra 11.4.2 decompilation of IL2CPP class EnemyCheckbox from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyCheckbox$$Start  @ VA 0xE4CB58 (file offset 0xE48B58)
// il2cpp signature: void EnemyCheckbox__Start (EnemyCheckbox_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCheckbox__Start(EnemyCheckbox_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_T0__o *call;
  UnityEngine_UI_Toggle_ToggleEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Toggle_o *pUStack_28;
  
  if ((bRam000000000205a29c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Toggle>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnemyCheckbox_OnValueChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda838);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
    bRam000000000205a29c = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._checkbox = pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Toggle_o *)0x0) {
    __this_00 = (pUStack_28->fields).onValueChanged;
    call = (UnityEngine_Events_UnityAction_T0__o *)
           il2cpp_codegen_object_new(_DAT_01eda838,UVar1.monitor);
    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (UnityEngine_UI_Toggle_ToggleEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                ((UnityEngine_Events_UnityEvent_T0__o *)__this_00,call,
                 _Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyCheckbox$$OnValueChanged  @ VA 0xE4CC30 (file offset 0xE48C30)
// il2cpp signature: void EnemyCheckbox__OnValueChanged (EnemyCheckbox_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCheckbox__OnValueChanged(EnemyCheckbox_o *__this,bool value,MethodInfo *method)

{
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a29d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a29d = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    *(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1f) = value;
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
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar1 != 0) && (__this_00 != (EventManager_o *)0x0)) {
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      uStack_24 = value;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_00,*(System_String_o **)(lVar1 + 0xa0),eventParam,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyCheckbox$$.ctor  @ VA 0xE4CD9C (file offset 0xE48D9C)
// il2cpp signature: void EnemyCheckbox___ctor (EnemyCheckbox_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCheckbox___ctor(EnemyCheckbox_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


