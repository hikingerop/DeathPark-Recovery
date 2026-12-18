// Ghidra 11.4.2 decompilation of IL2CPP class PauseMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PauseMenu$$Start  @ VA 0xE80610 (file offset 0xE7C610)
// il2cpp signature: void PauseMenu__Start (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__Start(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Events_UnityAction_o *pUVar2;
  UnityEngine_Events_UnityAction_T0__o *pUVar3;
  Il2CppObject *pIVar4;
  UnityEngine_UI_Toggle_o *pUVar5;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  UnityEngine_UI_Button_o *pUVar6;
  UnityEngine_UI_Slider_o *pUVar7;
  UnityEngine_Events_UnityEvent_o *pUVar8;
  UnityEngine_UI_Slider_SliderEvent_o *__this_00;
  UnityEngine_UI_Toggle_ToggleEvent_o *__this_01;
  
  if ((bRam000000000205a4a1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnImageEffectsChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnMainMenuClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnNoAdsClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPrivacyPolicyClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnResumeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_SensitivityChange__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda838);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda870);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<float>_AddListener__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
    bRam000000000205a4a1 = 1;
  }
  pUVar1 = (__this->fields).question;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar6 = (__this->fields).yes;
    if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
      pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
      pUVar2 = (UnityEngine_Events_UnityAction_o *)
               il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
      UnityEngine_Events_UnityAction___ctor();
      if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
        UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar2,(MethodInfo *)0x0);
        pUVar6 = (__this->fields).no;
        if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
          pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
          pUVar2 = (UnityEngine_Events_UnityAction_o *)
                   il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
          UnityEngine_Events_UnityAction___ctor();
          if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
            UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar2,(MethodInfo *)0x0);
            pUVar6 = (__this->fields).mainMenu;
            if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
              pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
              pUVar2 = (UnityEngine_Events_UnityAction_o *)
                       il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
              UnityEngine_Events_UnityAction___ctor();
              if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar2,(MethodInfo *)0x0);
                pUVar6 = (__this->fields).resume;
                if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
                  pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
                  pUVar2 = (UnityEngine_Events_UnityAction_o *)
                           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                  UnityEngine_Events_UnityAction___ctor();
                  if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                    UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar2,(MethodInfo *)0x0);
                    pUVar6 = (__this->fields).privacyPolicy;
                    if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
                      pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
                      pUVar2 = (UnityEngine_Events_UnityAction_o *)
                               il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                      UnityEngine_Events_UnityAction___ctor();
                      if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                        UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar2,(MethodInfo *)0x0);
                        pUVar7 = (__this->fields).slider;
                        if (pUVar7 != (UnityEngine_UI_Slider_o *)0x0) {
                          __this_00 = (pUVar7->fields).m_OnValueChanged;
                          pUVar3 = (UnityEngine_Events_UnityAction_T0__o *)
                                   il2cpp_codegen_object_new(_DAT_01eda870);
                          UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
                          if (__this_00 != (UnityEngine_UI_Slider_SliderEvent_o *)0x0) {
                            UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                                      ((UnityEngine_Events_UnityEvent_T0__o *)__this_00,pUVar3,
                                       _Method_UnityEngine_Events_UnityEvent<float>_AddListener__);
                            pUVar6 = (__this->fields).noAds;
                            if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
                              pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick
                              ;
                              pUVar2 = (UnityEngine_Events_UnityAction_o *)
                                       il2cpp_codegen_object_new
                                                 (_UnityEngine_Events_UnityAction_TypeInfo);
                              UnityEngine_Events_UnityAction___ctor();
                              if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                UnityEngine_Events_UnityEvent__AddListener
                                          (pUVar8,pUVar2,(MethodInfo *)0x0);
                                pIVar4 = Singleton<object>__get_Instance
                                                   (_Method_Singleton<GameManager>_get_Instance__);
                                if (pIVar4 != (Il2CppObject *)0x0) {
                                  pUVar5 = (__this->fields).imageEffects;
                                  if (*(char *)((long)&pIVar4[2].klass + 1) == '\0') {
                                    if ((pUVar5 == (UnityEngine_UI_Toggle_o *)0x0) ||
                                       (pUVar1 = UnityEngine_Component__get_gameObject
                                                           ((UnityEngine_Component_o *)pUVar5,
                                                            (MethodInfo *)0x0),
                                       pUVar1 == (UnityEngine_GameObject_o *)0x0))
                                    goto LAB_00e80a24;
                                    UnityEngine_GameObject__SetActive
                                              (pUVar1,false,(MethodInfo *)0x0);
                                    method_00 = extraout_x1_00;
                                  }
                                  else {
                                    if ((pUVar5 == (UnityEngine_UI_Toggle_o *)0x0) ||
                                       (pUVar1 = UnityEngine_Component__get_gameObject
                                                           ((UnityEngine_Component_o *)pUVar5,
                                                            (MethodInfo *)0x0),
                                       pUVar1 == (UnityEngine_GameObject_o *)0x0))
                                    goto LAB_00e80a24;
                                    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0)
                                    ;
                                    pUVar5 = (__this->fields).imageEffects;
                                    if (pUVar5 == (UnityEngine_UI_Toggle_o *)0x0) goto LAB_00e80a24;
                                    __this_01 = (pUVar5->fields).onValueChanged;
                                    pUVar3 = (UnityEngine_Events_UnityAction_T0__o *)
                                             il2cpp_codegen_object_new(_DAT_01eda838);
                                    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor
                                              ();
                                    if (__this_01 == (UnityEngine_UI_Toggle_ToggleEvent_o *)0x0)
                                    goto LAB_00e80a24;
                                    UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                                              ((UnityEngine_Events_UnityEvent_T0__o *)__this_01,
                                               pUVar3,
                                               _Method_UnityEngine_Events_UnityEvent<bool>_AddListener__
                                              );
                                    method_00 = extraout_x1;
                                  }
                                  pUVar7 = (__this->fields).slider;
                                  if (_SettingsManager_TypeInfo[3].fields.
                                      _TimeShowLoading_k__BackingField == 0.0) {
                                    il2cpp_codegen_runtime_class_init();
                                    method_00 = extraout_x1_01;
                                  }
                                  if (cRam000000000205a0c9 == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata
                                              (&SettingsManager_TypeInfo);
                                    cRam000000000205a0c9 = '\x01';
                                    method_00 = extraout_x1_02;
                                  }
                                  if (_SettingsManager_TypeInfo[3].fields.
                                      _TimeShowLoading_k__BackingField == 0.0) {
                                    il2cpp_codegen_runtime_class_init();
                                    method_00 = extraout_x1_03;
                                  }
                                  if (((_SettingsManager_TypeInfo[2].fields.
                                       _PaidSettings_k__BackingField)->klass !=
                                       (PaidSettings_c *)0x0) &&
                                     (SettingsManager__get_SensitivityHor
                                                (_SettingsManager_TypeInfo,method_00),
                                     pUVar7 != (UnityEngine_UI_Slider_o *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00e80a20. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                    (*(pUVar7->klass->vtable)._47_set_value.methodPtr)
                                              (pUVar7,(pUVar7->klass->vtable)._47_set_value.method);
                                    return;
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e80a24:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnImageEffectsChanged  @ VA 0xE80A28 (file offset 0xE7CA28)
// il2cpp signature: void PauseMenu__OnImageEffectsChanged (PauseMenu_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnImageEffectsChanged(PauseMenu_o *__this,bool value,MethodInfo *method)

{
  long lVar1;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a4a2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4a2 = 1;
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
    *(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x10) = value;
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
      EventManager__SendEvent(__this_00,*(System_String_o **)(lVar1 + 0xb0),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnApplicationQuit  @ VA 0xE80B6C (file offset 0xE7CB6C)
// il2cpp signature: void PauseMenu__OnApplicationQuit (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnApplicationQuit(PauseMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== PauseMenu$$OnEnable  @ VA 0xE80B78 (file offset 0xE7CB78)
// il2cpp signature: void PauseMenu__OnEnable (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnEnable(PauseMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Toggle_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  Il2CppObject *pIVar4;
  System_String_o *pSVar5;
  System_Action_Product__o *value;
  IapManager_OnSuccessPurchase_o *value_00;
  IapManager_OnFailedPurchase_o *value_01;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *method_01;
  long lVar6;
  UnityEngine_UI_Text_o *pUVar7;
  PaidSettings_o *__this_00;
  Il2CppClass *pIVar8;
  
  if ((bRam000000000205a4a3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPaidSettingChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPurchaseNonConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4a3 = 1;
  }
  pUVar2 = (__this->fields).enemyCheckbox;
  if (pUVar2 == (UnityEngine_UI_Toggle_o *)0x0) goto LAB_00e81074;
  pUVar3 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538);
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
     (lVar6 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar6 == 0)) goto LAB_00e81074;
  if (*(char *)(lVar6 + 0x25) == '\0') {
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
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
       (lVar6 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar6 == 0))
    goto LAB_00e81074;
    bVar1 = *(char *)(lVar6 + 0x19) != '\0';
  }
  else {
    bVar1 = false;
  }
  if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e81074;
  UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
  pUVar2 = (__this->fields).enemyCheckbox;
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
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
     (pUVar2 == (UnityEngine_UI_Toggle_o *)0x0)) goto LAB_00e81074;
  UnityEngine_UI_Toggle__set_isOn
            (pUVar2,*(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1f),
             (MethodInfo *)0x0);
  pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar4 == (Il2CppObject *)0x0) || (pIVar4[8].klass == (Il2CppClass *)0x0)) goto LAB_00e81074;
  pSVar5 = TargetManager__GetNextTarget((TargetManager_o *)pIVar4[8].klass,method_00);
  pUVar7 = (__this->fields).targetMessage;
  if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf848);
  }
  if (cRam000000000205a0cf == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    cRam000000000205a0cf = '\x01';
  }
  if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) == (MessageManager_o *)0x0) ||
     (pSVar5 = MessageManager__GetMessageByPhraseName
                         ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),pSVar5,
                          (MethodInfo *)0x0), pUVar7 == (UnityEngine_UI_Text_o *)0x0))
  goto LAB_00e81074;
  (*(pUVar7->klass->vtable)._75_set_text.methodPtr)
            (pUVar7,pSVar5,(pUVar7->klass->vtable)._75_set_text.method);
  pUVar2 = (__this->fields).imageEffects;
  if ((pUVar2 == (UnityEngine_UI_Toggle_o *)0x0) ||
     (pUVar3 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
     pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e81074;
  bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
  method_01 = extraout_x1;
  if (bVar1) {
    pUVar2 = (__this->fields).imageEffects;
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
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
       (pUVar2 == (UnityEngine_UI_Toggle_o *)0x0)) goto LAB_00e81074;
    UnityEngine_UI_Toggle__set_isOn
              (pUVar2,*(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x10),
               (MethodInfo *)0x0);
    method_01 = extraout_x1_00;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_01 = extraout_x1_01;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method_01 = extraout_x1_02;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_01 = extraout_x1_03;
  }
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
     (lVar6 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar6 == 0))
  goto LAB_00e81074;
  if (*(char *)(lVar6 + 0x18) == '\0') {
    pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar4 == (Il2CppObject *)0x0) goto LAB_00e81074;
    method_01 = extraout_x1_04;
    if (*(char *)((long)&pIVar4[2].klass + 4) != '\0') goto LAB_00e80f28;
  }
  else {
LAB_00e80f28:
    PauseMenu__DisableNoAds(__this,method_01);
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
    __this_00 = *(PaidSettings_o **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38);
    value = (System_Action_Product__o *)il2cpp_codegen_object_new(_DAT_01ed5dd0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (PaidSettings_o *)0x0) {
      PaidSettings__add_OnPaidSettingChanged(__this_00,value,(MethodInfo *)0x0);
      pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar4 != (Il2CppObject *)0x0) {
        pIVar8 = pIVar4[3].klass;
        value_00 = (IapManager_OnSuccessPurchase_o *)
                   il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
        IapManager_OnSuccessPurchase___ctor();
        if (pIVar8 != (Il2CppClass *)0x0) {
          IapManager__add_OnPurchaseNonConsumable((IapManager_o *)pIVar8,value_00,(MethodInfo *)0x0)
          ;
          pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if (pIVar4 != (Il2CppObject *)0x0) {
            pIVar8 = pIVar4[3].klass;
            value_01 = (IapManager_OnFailedPurchase_o *)
                       il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
            IapManager_OnFailedPurchase___ctor();
            if (pIVar8 != (Il2CppClass *)0x0) {
              IapManager__add_PurchaseFailed((IapManager_o *)pIVar8,value_01,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e81074:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$DisableNoAds  @ VA 0xE81078 (file offset 0xE7D078)
// il2cpp signature: void PauseMenu__DisableNoAds (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__DisableNoAds(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_UI_Button_ButtonClickedEvent_o *__this_01;
  MethodInfo *method_00;
  
  pUVar1 = (__this->fields).noAds;
  if ((pUVar1 != (UnityEngine_UI_Button_o *)0x0) &&
     (__this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).noAds;
    if ((pUVar1 != (UnityEngine_UI_Button_o *)0x0) &&
       (__this_01 = (pUVar1->fields).m_OnClick,
       __this_01 != (UnityEngine_UI_Button_ButtonClickedEvent_o *)0x0)) {
      UnityEngine_Events_UnityEventBase__RemoveAllListeners
                ((UnityEngine_Events_UnityEventBase_o *)__this_01,(MethodInfo *)0x0);
      PauseMenu__RaiseCheckbox(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnDisable  @ VA 0xE810C8 (file offset 0xE7D0C8)
// il2cpp signature: void PauseMenu__OnDisable (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnDisable(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  System_Action_Product__o *value;
  Il2CppObject *pIVar1;
  IapManager_OnSuccessPurchase_o *value_00;
  IapManager_OnFailedPurchase_o *value_01;
  long lVar2;
  EventManager_o *__this_01;
  PaidSettings_o *__this_02;
  Il2CppClass *pIVar3;
  
  if ((bRam000000000205a4a4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPaidSettingChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PauseMenu_OnPurchaseNonConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4a4 = 1;
  }
  __this_00 = (__this->fields).question;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    if ((__this->fields)._isQuitting != false) {
      return;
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
      __this_02 = *(PaidSettings_o **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38);
      value = (System_Action_Product__o *)il2cpp_codegen_object_new(_DAT_01ed5dd0);
      System_Action<__Il2CppFullySharedGenericType>___ctor();
      if (__this_02 != (PaidSettings_o *)0x0) {
        PaidSettings__remove_OnPaidSettingChanged(__this_02,value,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar1 != (Il2CppObject *)0x0) {
          pIVar3 = pIVar1[3].klass;
          value_00 = (IapManager_OnSuccessPurchase_o *)
                     il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
          IapManager_OnSuccessPurchase___ctor();
          if (pIVar3 != (Il2CppClass *)0x0) {
            IapManager__remove_OnPurchaseNonConsumable
                      ((IapManager_o *)pIVar3,value_00,(MethodInfo *)0x0);
            pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if (pIVar1 != (Il2CppObject *)0x0) {
              pIVar3 = pIVar1[3].klass;
              value_01 = (IapManager_OnFailedPurchase_o *)
                         il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
              IapManager_OnFailedPurchase___ctor();
              if (pIVar3 != (Il2CppClass *)0x0) {
                IapManager__remove_PurchaseFailed((IapManager_o *)pIVar3,value_01,(MethodInfo *)0x0)
                ;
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
                __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
                }
                lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                if ((lVar2 != 0) && (__this_01 != (EventManager_o *)0x0)) {
                  EventManager__SendEvent
                            (__this_01,*(System_String_o **)(lVar2 + 0xb8),(MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnYesClick  @ VA 0xE81378 (file offset 0xE7D378)
// il2cpp signature: void PauseMenu__OnYesClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnYesClick(PauseMenu_o *__this,MethodInfo *method)

{
  GameManager_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a4a5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4a5 = 1;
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
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (__this_01 != (EventManager_o *)0x0)) {
    uStack_24 = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_01,*(System_String_o **)(lVar1 + 0x90),eventParam,in_x4);
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar1 != 0) &&
       ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
      EventManager__SendEvent
                ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                 *(System_String_o **)(lVar1 + 0xf0),(MethodInfo *)0x0);
      __this_00 = (GameManager_o *)
                  Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (__this_00 != (GameManager_o *)0x0) {
        GameManager__RestartGame(__this_00,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnNoClick  @ VA 0xE814F4 (file offset 0xE7D4F4)
// il2cpp signature: void PauseMenu__OnNoClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnNoClick(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).question;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnMainMenuClick  @ VA 0xE81510 (file offset 0xE7D510)
// il2cpp signature: void PauseMenu__OnMainMenuClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnMainMenuClick(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).question;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnResumeClick  @ VA 0xE8152C (file offset 0xE7D52C)
// il2cpp signature: void PauseMenu__OnResumeClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnResumeClick(PauseMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_14;
  
  if ((bRam000000000205a4a6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a4a6 = 1;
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
    uStack_14 = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffec;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(lVar1 + 0x90),eventParam,in_x4);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnPrivacyPolicyClick  @ VA 0xE81620 (file offset 0xE7D620)
// il2cpp signature: void PauseMenu__OnPrivacyPolicyClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnPrivacyPolicyClick(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  
  pUVar1 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).appodealMenu;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$SensitivityChange  @ VA 0xE8165C (file offset 0xE7D65C)
// il2cpp signature: void PauseMenu__SensitivityChange (PauseMenu_o* __this, float value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__SensitivityChange(PauseMenu_o *__this,float value,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a4a7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8128);
    bRam000000000205a4a7 = 1;
    method = extraout_x1;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    SettingsManager__set_SensitivityHor(_SettingsManager_TypeInfo,value,method);
    if ((__this->fields)._sensitivityChange == false) {
      UnityEngine_Analytics_Analytics__CustomEvent(_StringLiteral_8128,(MethodInfo *)0x0);
      (__this->fields)._sensitivityChange = true;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnNoAdsClick  @ VA 0xE81734 (file offset 0xE7D734)
// il2cpp signature: void PauseMenu__OnNoAdsClick (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnNoAdsClick(PauseMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a4a8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6676);
    bRam000000000205a4a8 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].klass != (Il2CppClass *)0x0)) {
    IapManager__BuyProduct((IapManager_o *)pIVar1[3].klass,0,(MethodInfo *)0x0);
    UnityEngine_Analytics_Analytics__CustomEvent(_StringLiteral_6676,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnPaidSettingChanged  @ VA 0xE817B0 (file offset 0xE7D7B0)
// il2cpp signature: void PauseMenu__OnPaidSettingChanged (PauseMenu_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnPaidSettingChanged(PauseMenu_o *__this,int32_t product,MethodInfo *method)

{
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  
  method_00 = (MethodInfo *)(ulong)(uint)product;
  if ((bRam000000000205a4a9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4a9 = 1;
    method_00 = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method_00 = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_02;
  }
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
     (lVar1 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar1 != 0)) {
    if (*(char *)(lVar1 + 0x18) != '\0') {
      PauseMenu__DisableNoAds(__this,method_00);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$OnPurchaseNonConsumable  @ VA 0xE81864 (file offset 0xE7D864)
// il2cpp signature: void PauseMenu__OnPurchaseNonConsumable (PauseMenu_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnPurchaseNonConsumable(PauseMenu_o *__this,int32_t product,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  
  if (product == 0) {
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
    if (bVar1) {
      routine = PauseMenu__ShowWindow
                          ((PauseMenu_o *)(ulong)bVar1,(__this->fields).successWindow,method);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
  }
  return;
}



// ===== PauseMenu$$ShowWindow  @ VA 0xE818B0 (file offset 0xE7D8B0)
// il2cpp signature: System_Collections_IEnumerator_o* PauseMenu__ShowWindow (PauseMenu_o* __this, UnityEngine_GameObject_o* window, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
PauseMenu__ShowWindow(PauseMenu_o *__this,UnityEngine_GameObject_o *window,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a4aa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&PauseMenu_<ShowWindow>d__32_TypeInfo);
    bRam000000000205a4aa = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_PauseMenu_<ShowWindow>d__32_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)window;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== PauseMenu$$OnPurchaseFailed  @ VA 0xE81910 (file offset 0xE7D910)
// il2cpp signature: void PauseMenu__OnPurchaseFailed (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__OnPurchaseFailed(PauseMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *in_x2;
  
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
  if (bVar1) {
    routine = PauseMenu__ShowWindow((PauseMenu_o *)(ulong)bVar1,(__this->fields).errorWindow,in_x2);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PauseMenu.<ShowWindow>d__32$$.ctor  @ VA 0xE81958 (file offset 0xE7D958)
// il2cpp signature: void PauseMenu__ShowWindow_d__32___ctor (PauseMenu__ShowWindow_d__32_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu_<ShowWindow>d__32___ctor
               (PauseMenu__ShowWindow_d__32_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== PauseMenu$$RaiseCheckbox  @ VA 0xE81980 (file offset 0xE7D980)
// il2cpp signature: void PauseMenu__RaiseCheckbox (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu__RaiseCheckbox(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Toggle_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_Transform_o *__this_02;
  UnityEngine_UI_Button_o *__this_03;
  UnityEngine_Vector3_o value;
  
  __this_00 = (__this->fields).enemyCheckbox;
  if (__this_00 != (UnityEngine_UI_Toggle_o *)0x0) {
    __this_01 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    __this_03 = (__this->fields).noAds;
    if (((__this_03 != (UnityEngine_UI_Button_o *)0x0) &&
        (__this_02 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0),
        __this_02 != (UnityEngine_Transform_o *)0x0)) &&
       (value = UnityEngine_Transform__get_position(__this_02,(MethodInfo *)0x0),
       __this_01 != (UnityEngine_Transform_o *)0x0)) {
      UnityEngine_Transform__set_position(__this_01,value,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu$$.ctor  @ VA 0xE819D4 (file offset 0xE7D9D4)
// il2cpp signature: void PauseMenu___ctor (PauseMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu___ctor(PauseMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== PauseMenu.<ShowWindow>d__32$$System.IDisposable.Dispose  @ VA 0xE819DC (file offset 0xE7D9DC)
// il2cpp signature: void PauseMenu__ShowWindow_d__32__System_IDisposable_Dispose (PauseMenu__ShowWindow_d__32_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu_<ShowWindow>d__32__System_IDisposable_Dispose
               (PauseMenu__ShowWindow_d__32_o *__this,MethodInfo *method)

{
  return;
}



// ===== PauseMenu.<ShowWindow>d__32$$MoveNext  @ VA 0xE819E0 (file offset 0xE7D9E0)
// il2cpp signature: bool PauseMenu__ShowWindow_d__32__MoveNext (PauseMenu__ShowWindow_d__32_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PauseMenu_<ShowWindow>d__32__MoveNext(PauseMenu__ShowWindow_d__32_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  float time;
  
  if ((bRam000000000205a4ab & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a4ab = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      pUVar2 = (__this->fields).window;
      (__this->fields).__1__state = -1;
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e81b10;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    }
LAB_00e81af4:
    return iVar1 == 0;
  }
  pUVar2 = (__this->fields).window;
  (__this->fields).__1__state = -1;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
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
      time = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x20);
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,time,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e81af4;
    }
  }
LAB_00e81b10:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PauseMenu.<ShowWindow>d__32$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE81B14 (file offset 0xE7DB14)
// il2cpp signature: Il2CppObject* PauseMenu__ShowWindow_d__32__System_Collections_Generic_IEnumerator_System_Object__get_Current (PauseMenu__ShowWindow_d__32_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PauseMenu_<ShowWindow>d__32__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (PauseMenu__ShowWindow_d__32_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== PauseMenu.<ShowWindow>d__32$$System.Collections.IEnumerator.Reset  @ VA 0xE81B1C (file offset 0xE7DB1C)
// il2cpp signature: void PauseMenu__ShowWindow_d__32__System_Collections_IEnumerator_Reset (PauseMenu__ShowWindow_d__32_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PauseMenu_<ShowWindow>d__32__System_Collections_IEnumerator_Reset
               (PauseMenu__ShowWindow_d__32_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_PauseMenu_<ShowWindow>d__32_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== PauseMenu.<ShowWindow>d__32$$System.Collections.IEnumerator.get_Current  @ VA 0xE81B54 (file offset 0xE7DB54)
// il2cpp signature: Il2CppObject* PauseMenu__ShowWindow_d__32__System_Collections_IEnumerator_get_Current (PauseMenu__ShowWindow_d__32_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PauseMenu_<ShowWindow>d__32__System_Collections_IEnumerator_get_Current
          (PauseMenu__ShowWindow_d__32_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


