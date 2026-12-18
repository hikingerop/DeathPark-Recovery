// Ghidra 11.4.2 decompilation of IL2CPP class WeaponButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WeaponButton$$Start  @ VA 0xE5B388 (file offset 0xE57388)
// il2cpp signature: void WeaponButton__Start (WeaponButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponButton__Start(WeaponButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a310 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponButton_OnButtonClick__);
    bRam000000000205a310 = 1;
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



// ===== WeaponButton$$OnButtonClick  @ VA 0xE5B44C (file offset 0xE5744C)
// il2cpp signature: void WeaponButton__OnButtonClick (WeaponButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponButton__OnButtonClick(WeaponButton_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *method_00;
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
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_01;
  undefined1 auStack_48 [8];
  
  if ((bRam000000000205a311 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<WeaponType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a311 = 1;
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
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar2 != (EventManager_o *)0x0)) {
    auStack_48._0_4_ = (__this->fields).weaponType;
    eventParam.monitor = _Method_EventManager_SendEvent<WeaponType>__;
    eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_48;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (pEVar2,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 200),eventParam,
               in_x4);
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
      method_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  il2cpp_codegen_object_new(_DAT_01eddd38);
      Events_EventsParams_Game_HapticVibration___ctor
                ((Events_EventsParams_Game_HapticVibration_o *)method_00,4,0.0,(MethodInfo *)0x0);
      if (pEVar2 != (EventManager_o *)0x0) {
        eventParam_00.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
        eventParam_00.klass = method_00;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (pEVar2,eventName,eventParam_00,in_x4);
        if ((__this->fields).isMeleeWeapon == false) {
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
          pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if ((lVar1 == 0) || (pEVar2 == (EventManager_o *)0x0)) goto LAB_00e5b724;
          auStack_48[4] = 1;
          eventParam_01.monitor = _Method_EventManager_SendEvent<bool>__;
          eventParam_01.klass =
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (pEVar2,*(System_String_o **)(lVar1 + 0x40),eventParam_01,in_x4);
        }
        else {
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
          pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (pEVar2 == (EventManager_o *)0x0))
          goto LAB_00e5b724;
          EventManager__SendEvent
                    (pEVar2,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xc0),
                     (MethodInfo *)method_00);
        }
        return;
      }
    }
  }
LAB_00e5b724:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponButton$$SetShellsCount  @ VA 0xE5B728 (file offset 0xE57728)
// il2cpp signature: void WeaponButton__SetShellsCount (WeaponButton_o* __this, int32_t count, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponButton__SetShellsCount(WeaponButton_o *__this,int32_t count,MethodInfo *method)

{
  System_String_o *pSVar1;
  UnityEngine_UI_Text_o *pUVar2;
  int32_t iStack_14;
  
  pUVar2 = (__this->fields).shellsCount;
  iStack_14 = count;
  pSVar1 = System_Int32__ToString((int32_t)&iStack_14,(MethodInfo *)0x0);
  if (pUVar2 != (UnityEngine_UI_Text_o *)0x0) {
    (*(pUVar2->klass->vtable)._75_set_text.methodPtr)
              (pUVar2,pSVar1,(pUVar2->klass->vtable)._75_set_text.method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponButton$$.ctor  @ VA 0xE5B770 (file offset 0xE57770)
// il2cpp signature: void WeaponButton___ctor (WeaponButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponButton___ctor(WeaponButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


