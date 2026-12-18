// Ghidra 11.4.2 decompilation of IL2CPP class WinMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WinMenu$$Start  @ VA 0xE848A0 (file offset 0xE808A0)
// il2cpp signature: void WinMenu__Start (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu__Start(WinMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a4cb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WinMenu_OnDonateClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WinMenu_OnEndingClose__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WinMenu_OnRateUsClick__);
    bRam000000000205a4cb = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).rateUs;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).endingClose;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar3 == (UnityEngine_Events_UnityEvent_o *)0x0) goto LAB_00e849d4;
        UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      }
      pUVar2 = (__this->fields).donate;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e849d4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WinMenu$$OnEnable  @ VA 0xE849D8 (file offset 0xE809D8)
// il2cpp signature: void WinMenu__OnEnable (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu__OnEnable(WinMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  GeneralProgressManager_o *__this_01;
  
  if ((bRam000000000205a4cc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4cc = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_02;
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 0) {
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
      }
      if (cRam000000000205a0d0 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
        cRam000000000205a0d0 = '\x01';
      }
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
          (GeneralProgressManager_o *)0x0) goto LAB_00e84ba8;
      bVar1 = GeneralProgressManager__IsCompletedGame
                        ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),0,
                         (MethodInfo *)0x0);
      if ((!bVar1) &&
         (__this_00 = (__this->fields).additionalEnding,
         __this_00 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      }
    }
    if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0d0 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
      cRam000000000205a0d0 = '\x01';
    }
    if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_01 = (GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo);
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
       (__this_01 != (GeneralProgressManager_o *)0x0)) {
      GeneralProgressManager__AddCompletedGame
                (__this_01,*(int32_t *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18),
                 (MethodInfo *)0x0);
      return;
    }
  }
LAB_00e84ba8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WinMenu$$OnRateUsClick  @ VA 0xE84BAC (file offset 0xE80BAC)
// il2cpp signature: void WinMenu__OnRateUsClick (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu__OnRateUsClick(WinMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a4cd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a4cd = 1;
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
  if ((lVar1 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar1 + 0xb0),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WinMenu$$OnDonateClick  @ VA 0xE84C80 (file offset 0xE80C80)
// il2cpp signature: void WinMenu__OnDonateClick (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu__OnDonateClick(WinMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4ce & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3598);
    bRam000000000205a4ce = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).donateMenu;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    UnityEngine_Analytics_Analytics__CustomEvent(_StringLiteral_3598,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== WinMenu$$OnEndingClose  @ VA 0xE84CE0 (file offset 0xE80CE0)
// il2cpp signature: void WinMenu__OnEndingClose (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu__OnEndingClose(WinMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).additionalEnding;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WinMenu$$.ctor  @ VA 0xE84CFC (file offset 0xE80CFC)
// il2cpp signature: void WinMenu___ctor (WinMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WinMenu___ctor(WinMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


