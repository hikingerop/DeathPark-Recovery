// Ghidra 11.4.2 decompilation of IL2CPP class MainMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MainMenu$$Start  @ VA 0xE7E330 (file offset 0xE7A330)
// il2cpp signature: void MainMenu__Start (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__Start(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *pUVar3;
  System_Collections_IEnumerator_o *routine;
  long *plVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  UnityEngine_UI_Button_o *pUVar5;
  UnityEngine_Events_UnityEvent_o *pUVar6;
  
  if ((bRam000000000205a488 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnDonateClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnFacebookClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnInstagramClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnLogoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnNewGameClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnNewGameNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnNewGameYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnNoAdsClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnOfferClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnOurGamesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnRateUsClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnShopClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnVersionClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnVkClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnYoutubeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a488 = 1;
    method = extraout_x1;
  }
  pUVar5 = (__this->fields).version;
  if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar6,pUVar1,(MethodInfo *)0x0);
      pUVar5 = (__this->fields).logo;
      if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar6,pUVar1,(MethodInfo *)0x0);
          pUVar5 = (__this->fields).newGame;
          if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
            pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
            pUVar1 = (UnityEngine_Events_UnityAction_o *)
                     il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
            UnityEngine_Events_UnityAction___ctor();
            if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent__AddListener(pUVar6,pUVar1,(MethodInfo *)0x0);
              pUVar5 = (__this->fields).facebook;
              if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
                pUVar1 = (UnityEngine_Events_UnityAction_o *)
                         il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                UnityEngine_Events_UnityAction___ctor();
                if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                  UnityEngine_Events_UnityEvent__AddListener(pUVar6,pUVar1,(MethodInfo *)0x0);
                  pUVar5 = (__this->fields).vk;
                  if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                    pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
                    pUVar1 = (UnityEngine_Events_UnityAction_o *)
                             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                    UnityEngine_Events_UnityAction___ctor();
                    if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                      UnityEngine_Events_UnityEvent__AddListener(pUVar6,pUVar1,(MethodInfo *)0x0);
                      pUVar5 = (__this->fields).instagram;
                      if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                        pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
                        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo)
                        ;
                        UnityEngine_Events_UnityAction___ctor();
                        if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                          UnityEngine_Events_UnityEvent__AddListener
                                    (pUVar6,pUVar1,(MethodInfo *)0x0);
                          pUVar5 = (__this->fields).youtube;
                          if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                            pUVar6 = (UnityEngine_Events_UnityEvent_o *)(pUVar5->fields).m_OnClick;
                            pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                     il2cpp_codegen_object_new
                                               (_UnityEngine_Events_UnityAction_TypeInfo);
                            UnityEngine_Events_UnityAction___ctor();
                            if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                              UnityEngine_Events_UnityEvent__AddListener
                                        (pUVar6,pUVar1,(MethodInfo *)0x0);
                              pUVar5 = (__this->fields).newGameYes;
                              if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                         (pUVar5->fields).m_OnClick;
                                pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                         il2cpp_codegen_object_new
                                                   (_UnityEngine_Events_UnityAction_TypeInfo);
                                UnityEngine_Events_UnityAction___ctor();
                                if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                  UnityEngine_Events_UnityEvent__AddListener
                                            (pUVar6,pUVar1,(MethodInfo *)0x0);
                                  pUVar5 = (__this->fields).newGameNo;
                                  if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                    pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                             (pUVar5->fields).m_OnClick;
                                    pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                             il2cpp_codegen_object_new
                                                       (_UnityEngine_Events_UnityAction_TypeInfo);
                                    UnityEngine_Events_UnityAction___ctor();
                                    if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                      UnityEngine_Events_UnityEvent__AddListener
                                                (pUVar6,pUVar1,(MethodInfo *)0x0);
                                      pUVar5 = (__this->fields).noAds;
                                      if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                        pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                 (pUVar5->fields).m_OnClick;
                                        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                 il2cpp_codegen_object_new
                                                           (_UnityEngine_Events_UnityAction_TypeInfo
                                                           );
                                        UnityEngine_Events_UnityAction___ctor();
                                        if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                          UnityEngine_Events_UnityEvent__AddListener
                                                    (pUVar6,pUVar1,(MethodInfo *)0x0);
                                          pUVar5 = (__this->fields).donate;
                                          if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                            pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                     (pUVar5->fields).m_OnClick;
                                            pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                     il2cpp_codegen_object_new
                                                               (
                                                  _UnityEngine_Events_UnityAction_TypeInfo);
                                            UnityEngine_Events_UnityAction___ctor();
                                            if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                              UnityEngine_Events_UnityEvent__AddListener
                                                        (pUVar6,pUVar1,(MethodInfo *)0x0);
                                              pUVar5 = (__this->fields).offerButton;
                                              if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                                pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                         (pUVar5->fields).m_OnClick;
                                                pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                         il2cpp_codegen_object_new
                                                                   (
                                                  _UnityEngine_Events_UnityAction_TypeInfo);
                                                UnityEngine_Events_UnityAction___ctor();
                                                if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)0x0
                                                   ) {
                                                  UnityEngine_Events_UnityEvent__AddListener
                                                            (pUVar6,pUVar1,(MethodInfo *)0x0);
                                                  pUVar5 = (__this->fields).ourGames;
                                                  if (pUVar5 != (UnityEngine_UI_Button_o *)0x0) {
                                                    pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                             (pUVar5->fields).m_OnClick;
                                                    pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                             il2cpp_codegen_object_new
                                                                       (
                                                  _UnityEngine_Events_UnityAction_TypeInfo);
                                                  UnityEngine_Events_UnityAction___ctor();
                                                  if (pUVar6 != (UnityEngine_Events_UnityEvent_o *)
                                                                0x0) {
                                                    UnityEngine_Events_UnityEvent__AddListener
                                                              (pUVar6,pUVar1,(MethodInfo *)0x0);
                                                    pIVar2 = Singleton<object>__get_Instance
                                                                       (
                                                  _Method_Singleton<GameManager>_get_Instance__);
                                                  if (pIVar2 != (Il2CppObject *)0x0) {
                                                    pUVar5 = (__this->fields).rateUs;
                                                    if (*(char *)((long)&pIVar2[2].klass + 3) ==
                                                        '\0') {
                                                      if (pUVar5 == (UnityEngine_UI_Button_o *)0x0)
                                                      goto LAB_00e7e8f4;
                                                      pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                               (pUVar5->fields).m_OnClick;
                                                      pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                               il2cpp_codegen_object_new
                                                                         (
                                                  _UnityEngine_Events_UnityAction_TypeInfo);
                                                  UnityEngine_Events_UnityAction___ctor();
                                                  if (pUVar6 == (UnityEngine_Events_UnityEvent_o *)
                                                                0x0) goto LAB_00e7e8f4;
                                                  UnityEngine_Events_UnityEvent__AddListener
                                                            (pUVar6,pUVar1,(MethodInfo *)0x0);
                                                  }
                                                  else {
                                                    if ((pUVar5 == (UnityEngine_UI_Button_o *)0x0)
                                                       || (pUVar3 = 
                                                  UnityEngine_Component__get_gameObject
                                                            ((UnityEngine_Component_o *)pUVar5,
                                                             (MethodInfo *)0x0),
                                                  pUVar3 == (UnityEngine_GameObject_o *)0x0))
                                                  goto LAB_00e7e8f4;
                                                  UnityEngine_GameObject__SetActive
                                                            (pUVar3,false,(MethodInfo *)0x0);
                                                  }
                                                  pIVar2 = Singleton<object>__get_Instance
                                                                     (
                                                  _Method_Singleton<GameManager>_get_Instance__);
                                                  if (pIVar2 != (Il2CppObject *)0x0) {
                                                    pUVar5 = (__this->fields).shop;
                                                    if (*(char *)((long)&pIVar2[2].klass + 4) ==
                                                        '\0') {
                                                      if (pUVar5 == (UnityEngine_UI_Button_o *)0x0)
                                                      goto LAB_00e7e8f4;
                                                      pUVar6 = (UnityEngine_Events_UnityEvent_o *)
                                                               (pUVar5->fields).m_OnClick;
                                                      pUVar1 = (UnityEngine_Events_UnityAction_o *)
                                                               il2cpp_codegen_object_new
                                                                         (
                                                  _UnityEngine_Events_UnityAction_TypeInfo);
                                                  UnityEngine_Events_UnityAction___ctor();
                                                  if (pUVar6 == (UnityEngine_Events_UnityEvent_o *)
                                                                0x0) goto LAB_00e7e8f4;
                                                  UnityEngine_Events_UnityEvent__AddListener
                                                            (pUVar6,pUVar1,(MethodInfo *)0x0);
                                                  method_00 = extraout_x1_01;
                                                  }
                                                  else {
                                                    if ((pUVar5 == (UnityEngine_UI_Button_o *)0x0)
                                                       || (pUVar3 = 
                                                  UnityEngine_Component__get_gameObject
                                                            ((UnityEngine_Component_o *)pUVar5,
                                                             (MethodInfo *)0x0),
                                                  pUVar3 == (UnityEngine_GameObject_o *)0x0))
                                                  goto LAB_00e7e8f4;
                                                  UnityEngine_GameObject__SetActive
                                                            (pUVar3,false,(MethodInfo *)0x0);
                                                  method_00 = extraout_x1_00;
                                                  }
                                                  routine = MainMenu__UpdateContinueButton
                                                                      (__this,method_00);
                                                  UnityEngine_MonoBehaviour__StartCoroutine
                                                            ((UnityEngine_MonoBehaviour_o *)__this,
                                                             routine,(MethodInfo *)0x0);
                                                  pUVar3 = (__this->fields).newGameConfirm;
                                                  if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                                    UnityEngine_GameObject__SetActive
                                                              (pUVar3,false,(MethodInfo *)0x0);
                                                    pIVar2 = Singleton<object>__get_Instance
                                                                       (
                                                  _Method_Singleton<GameManager>_get_Instance__);
                                                  if ((pIVar2 != (Il2CppObject *)0x0) &&
                                                     (plVar4 = (long *)pIVar2[2].monitor,
                                                     plVar4 != (long *)0x0)) {
                                                    (**(code **)(*plVar4 + 0x1a8))
                                                              (plVar4,*(undefined8 *)
                                                                       (*plVar4 + 0x1b0));
                                                    MainMenu__ShowAdsConfirm(__this,method_01);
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
LAB_00e7e8f4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$UpdateContinueButton  @ VA 0xE7E8F8 (file offset 0xE7A8F8)
// il2cpp signature: System_Collections_IEnumerator_o* MainMenu__UpdateContinueButton (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MainMenu__UpdateContinueButton(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a49d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MainMenu_<UpdateContinueButton>d__56_TypeInfo);
    bRam000000000205a49d = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MainMenu_<UpdateContinueButton>d__56_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MainMenu$$ShowAdsConfirm  @ VA 0xE7E958 (file offset 0xE7A958)
// il2cpp signature: void MainMenu__ShowAdsConfirm (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__ShowAdsConfirm(MainMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *method_00;
  PaidSettings_c *pPVar4;
  long lVar5;
  
  if ((bRam000000000205a489 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a489 = 1;
  }
  bVar1 = InternetChecker__IsConnection((MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  method_00 = extraout_x1;
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method_00 = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_02;
  }
  pPVar4 = (_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass;
  if ((pPVar4 != (PaidSettings_c *)0x0) &&
     (lVar5 = *(long *)&(pPVar4->_1).this_arg.bits, lVar5 != 0)) {
    if (*(char *)(lVar5 + 0x18) != '\0') {
      return;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_03;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      method_00 = extraout_x1_04;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_05;
    }
    if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
        (PaidSettings_c *)0x0) {
      iVar2 = SettingsManager__get_LaunchCount(_SettingsManager_TypeInfo,method_00);
      if (iVar2 != 2) {
        return;
      }
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar3 != (Il2CppObject *)0x0) {
        if (*(char *)((long)&pIVar3[10].klass + 4) != '\0') {
          return;
        }
        __this_00 = (__this->fields).adsConfirmMenu;
        if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnVersionClick  @ VA 0xE7EAA0 (file offset 0xE7AAA0)
// il2cpp signature: void MainMenu__OnVersionClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnVersionClick(MainMenu_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a48a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a48a = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields)._count + 1;
  (__this->fields)._count = iVar1;
  if (iVar1 == 0x1e) {
    if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
      method = extraout_x1_00;
    }
    if (cRam000000000205a0d0 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
      cRam000000000205a0d0 = '\x01';
      method = extraout_x1_01;
    }
    if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    }
    if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
        (GeneralProgressManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    GeneralProgressManager__AddCoins
              ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),20000,
               (MethodInfo *)0x0);
    (__this->fields)._count = 0;
  }
  return;
}



// ===== MainMenu$$OnApplicationQuit  @ VA 0xE7EB58 (file offset 0xE7AB58)
// il2cpp signature: void MainMenu__OnApplicationQuit (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnApplicationQuit(MainMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== MainMenu$$OnEnable  @ VA 0xE7EB64 (file offset 0xE7AB64)
// il2cpp signature: void MainMenu__OnEnable (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnEnable(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  System_Action_Product__o *value;
  IapManager_OnSuccessPurchase_o *pIVar2;
  IapManager_OnFailedPurchase_o *value_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *method_00;
  long lVar3;
  PaidSettings_o *__this_00;
  Il2CppClass *pIVar4;
  
  if ((bRam000000000205a48b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPaidSettingChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseNonConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a48b = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
     (lVar3 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar3 == 0))
  goto LAB_00e7ee1c;
  if (*(char *)(lVar3 + 0x18) == '\0') {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 == (Il2CppObject *)0x0) goto LAB_00e7ee1c;
    method = extraout_x1_03;
    if (*(char *)((long)&pIVar1[2].klass + 4) != '\0') goto LAB_00e7ec78;
  }
  else {
LAB_00e7ec78:
    MainMenu__DisableNoAds(__this,method);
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
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar1 != (Il2CppObject *)0x0) {
        pIVar4 = pIVar1[3].klass;
        pIVar2 = (IapManager_OnSuccessPurchase_o *)
                 il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
        IapManager_OnSuccessPurchase___ctor();
        if (pIVar4 != (Il2CppClass *)0x0) {
          IapManager__add_OnPurchaseConsumable((IapManager_o *)pIVar4,pIVar2,(MethodInfo *)0x0);
          pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if (pIVar1 != (Il2CppObject *)0x0) {
            pIVar4 = pIVar1[3].klass;
            pIVar2 = (IapManager_OnSuccessPurchase_o *)
                     il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
            IapManager_OnSuccessPurchase___ctor();
            if (pIVar4 != (Il2CppClass *)0x0) {
              IapManager__add_OnPurchaseNonConsumable
                        ((IapManager_o *)pIVar4,pIVar2,(MethodInfo *)0x0);
              pIVar1 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar1 != (Il2CppObject *)0x0) {
                pIVar4 = pIVar1[3].klass;
                value_00 = (IapManager_OnFailedPurchase_o *)
                           il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
                IapManager_OnFailedPurchase___ctor();
                if (pIVar4 != (Il2CppClass *)0x0) {
                  IapManager__add_PurchaseFailed((IapManager_o *)pIVar4,value_00,(MethodInfo *)0x0);
                  routine = MainMenu__StartSpecialOffer(__this,method_00);
                  UnityEngine_MonoBehaviour__StartCoroutine
                            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e7ee1c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$DisableNoAds  @ VA 0xE7EE20 (file offset 0xE7AE20)
// il2cpp signature: void MainMenu__DisableNoAds (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__DisableNoAds(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_UI_Button_ButtonClickedEvent_o *__this_01;
  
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
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$StartSpecialOffer  @ VA 0xE7EE68 (file offset 0xE7AE68)
// il2cpp signature: System_Collections_IEnumerator_o* MainMenu__StartSpecialOffer (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MainMenu__StartSpecialOffer(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a48d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MainMenu_<StartSpecialOffer>d__34_TypeInfo);
    bRam000000000205a48d = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MainMenu_<StartSpecialOffer>d__34_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MainMenu$$OnDisable  @ VA 0xE7EEC8 (file offset 0xE7AEC8)
// il2cpp signature: void MainMenu__OnDisable (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnDisable(MainMenu_o *__this,MethodInfo *method)

{
  System_Action_Product__o *value;
  Il2CppObject *pIVar1;
  IapManager_OnSuccessPurchase_o *pIVar2;
  IapManager_OnFailedPurchase_o *value_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  PaidSettings_o *__this_00;
  Il2CppClass *pIVar3;
  
  if ((bRam000000000205a48c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPaidSettingChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnPurchaseNonConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a48c = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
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
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    __this_00 = *(PaidSettings_o **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38);
    value = (System_Action_Product__o *)il2cpp_codegen_object_new(_DAT_01ed5dd0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (PaidSettings_o *)0x0) {
      PaidSettings__remove_OnPaidSettingChanged(__this_00,value,(MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar1 != (Il2CppObject *)0x0) {
        pIVar3 = pIVar1[3].klass;
        pIVar2 = (IapManager_OnSuccessPurchase_o *)
                 il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
        IapManager_OnSuccessPurchase___ctor();
        if (pIVar3 != (Il2CppClass *)0x0) {
          IapManager__remove_OnPurchaseConsumable((IapManager_o *)pIVar3,pIVar2,(MethodInfo *)0x0);
          pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if (pIVar1 != (Il2CppObject *)0x0) {
            pIVar3 = pIVar1[3].klass;
            pIVar2 = (IapManager_OnSuccessPurchase_o *)
                     il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
            IapManager_OnSuccessPurchase___ctor();
            if (pIVar3 != (Il2CppClass *)0x0) {
              IapManager__remove_OnPurchaseNonConsumable
                        ((IapManager_o *)pIVar3,pIVar2,(MethodInfo *)0x0);
              pIVar1 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar1 != (Il2CppObject *)0x0) {
                pIVar3 = pIVar1[3].klass;
                value_00 = (IapManager_OnFailedPurchase_o *)
                           il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
                IapManager_OnFailedPurchase___ctor();
                if (pIVar3 != (Il2CppClass *)0x0) {
                  IapManager__remove_PurchaseFailed
                            ((IapManager_o *)pIVar3,value_00,(MethodInfo *)0x0);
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



// ===== MainMenu.<StartSpecialOffer>d__34$$.ctor  @ VA 0xE7F10C (file offset 0xE7B10C)
// il2cpp signature: void MainMenu__StartSpecialOffer_d__34___ctor (MainMenu__StartSpecialOffer_d__34_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<StartSpecialOffer>d__34___ctor
               (MainMenu__StartSpecialOffer_d__34_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MainMenu$$FormatTimer  @ VA 0xE7F134 (file offset 0xE7B134)
// il2cpp signature: System_String_o* MainMenu__FormatTimer (MainMenu_o* __this, System_TimeSpan_o time, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
MainMenu__FormatTimer(MainMenu_o *__this,System_TimeSpan_o time,MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  System_String_o *pSVar3;
  System_String_o *pSVar4;
  System_String_o *pSVar5;
  System_String_array *values;
  int32_t iStack_3c;
  System_TimeSpan_Fields SStack_38;
  
  SStack_38 = time.fields._ticks;
  if ((bRam000000000205a48e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb1d8);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeSpan_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1540);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1026);
    bRam000000000205a48e = 1;
  }
  iStack_3c = 0;
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar3 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar3 = System_String__Concat(_StringLiteral_1026,pSVar3,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar3 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar4 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar4 = System_String__Concat(_StringLiteral_1026,pSVar4,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar4 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar5 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar5 = System_String__Concat(_StringLiteral_1026,pSVar5,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar5 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  values = (System_String_array *)il2cpp_codegen_array_new(_DAT_01edb1d8,5);
  if (values != (System_String_array *)0x0) {
    uVar1 = (uint)values->max_length;
    if ((uVar1 != 0) && (values->m_Items[0] = pSVar3, uVar1 != 1)) {
      values->m_Items[1] = _StringLiteral_1540;
      if ((2 < uVar1) &&
         ((values->m_Items[2] = pSVar4, uVar1 != 3 &&
          (values->m_Items[3] = _StringLiteral_1540, 4 < uVar1)))) {
        values->m_Items[4] = pSVar5;
        pSVar3 = System_String__Concat(values,(MethodInfo *)0x0);
        return pSVar3;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnLogoClick  @ VA 0xE7F3E4 (file offset 0xE7B3E4)
// il2cpp signature: void MainMenu__OnLogoClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnLogoClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a48f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13038);
    bRam000000000205a48f = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
  }
  UnityEngine_Application__OpenURL(_StringLiteral_13038,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu$$OnContinueClick  @ VA 0xE7F44C (file offset 0xE7B44C)
// il2cpp signature: void MainMenu__OnContinueClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnContinueClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a490 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a490 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
      (SaveLoadManager_o *)0x0) {
    SaveLoadManager__Load
              ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnNewGameClick  @ VA 0xE7F4DC (file offset 0xE7B4DC)
// il2cpp signature: void MainMenu__OnNewGameClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnNewGameClick(MainMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a491 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a491 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
  }
  if (**(long **)(_SaveLoadManager_TypeInfo + 0xb8) != 0) {
    bVar1 = System_IO_File__Exists
                      (*(System_String_o **)(**(long **)(_SaveLoadManager_TypeInfo + 0xb8) + 0x10),
                       (MethodInfo *)0x0);
    if (bVar1) {
      pUVar2 = (__this->fields).newGameConfirm;
    }
    else {
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7f5b4;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).nextMenu;
    }
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e7f5b4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnNewGameYesClick  @ VA 0xE7F5B8 (file offset 0xE7B5B8)
// il2cpp signature: void MainMenu__OnNewGameYesClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnNewGameYesClick(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *pUVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a492 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a492 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
      (SaveLoadManager_o *)0x0) {
    SaveLoadManager__Delete
              ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),method);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[9].klass != (Il2CppClass *)0x0)) &&
       (pUVar2 = (__this->fields).newGameConfirm, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        pUVar2 = (__this->fields).nextMenu;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnNewGameNoClick  @ VA 0xE7F6B8 (file offset 0xE7B6B8)
// il2cpp signature: void MainMenu__OnNewGameNoClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnNewGameNoClick(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).newGameConfirm;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnNoAdsClick  @ VA 0xE7F6D4 (file offset 0xE7B6D4)
// il2cpp signature: void MainMenu__OnNoAdsClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnNoAdsClick(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a493 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6676);
    bRam000000000205a493 = 1;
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



// ===== MainMenu$$OnDonateClick  @ VA 0xE7F750 (file offset 0xE7B750)
// il2cpp signature: void MainMenu__OnDonateClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnDonateClick(MainMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a494 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a494 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].klass != (Il2CppClass *)0x0)) {
    IapManager__BuyProduct((IapManager_o *)pIVar1[3].klass,0xc,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnOfferClick  @ VA 0xE7F7AC (file offset 0xE7B7AC)
// il2cpp signature: void MainMenu__OnOfferClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnOfferClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a495 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a495 = 1;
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
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar1 + 0x118),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnOurGamesClick  @ VA 0xE7F880 (file offset 0xE7B880)
// il2cpp signature: void MainMenu__OnOurGamesClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnOurGamesClick(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).ourGamesMenu;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnRateUsClick  @ VA 0xE7F89C (file offset 0xE7B89C)
// il2cpp signature: void MainMenu__OnRateUsClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnRateUsClick(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).rateUsMenu;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnFacebookClick  @ VA 0xE7F8B8 (file offset 0xE7B8B8)
// il2cpp signature: void MainMenu__OnFacebookClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnFacebookClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a496 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13055);
    bRam000000000205a496 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
  }
  UnityEngine_Application__OpenURL(_StringLiteral_13055,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu$$OnVkClick  @ VA 0xE7F920 (file offset 0xE7B920)
// il2cpp signature: void MainMenu__OnVkClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnVkClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a497 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13053);
    bRam000000000205a497 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
  }
  UnityEngine_Application__OpenURL(_StringLiteral_13053,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu$$OnInstagramClick  @ VA 0xE7F988 (file offset 0xE7B988)
// il2cpp signature: void MainMenu__OnInstagramClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnInstagramClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a498 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13057);
    bRam000000000205a498 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
  }
  UnityEngine_Application__OpenURL(_StringLiteral_13057,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu$$OnYoutubeClick  @ VA 0xE7F9F0 (file offset 0xE7B9F0)
// il2cpp signature: void MainMenu__OnYoutubeClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnYoutubeClick(MainMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a499 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13059);
    bRam000000000205a499 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
  }
  UnityEngine_Application__OpenURL(_StringLiteral_13059,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu$$OnShopClick  @ VA 0xE7FA58 (file offset 0xE7BA58)
// il2cpp signature: void MainMenu__OnShopClick (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnShopClick(MainMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  ShopMenu_o *__this_00;
  long lVar3;
  EventManager_o *__this_01;
  ShopMenu_o *pSVar4;
  
  if ((bRam000000000205a49a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7082);
    bRam000000000205a49a = 1;
  }
  bVar1 = InternetChecker__IsConnection((MethodInfo *)0x0);
  if (bVar1) {
    pUVar2 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      pSVar4 = (__this->fields).shopMenu;
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pSVar4 != (ShopMenu_o *)0x0) {
        __this_00 = (__this->fields).shopMenu;
        (pSVar4->fields).prevMenu = pUVar2;
        if ((__this_00 != (ShopMenu_o *)0x0) &&
           (pUVar2 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
           pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
          UnityEngine_Analytics_Analytics__CustomEvent(_StringLiteral_7082,(MethodInfo *)0x0);
          return;
        }
      }
    }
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
    __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar3 != 0) && (__this_01 != (EventManager_o *)0x0)) {
      EventManager__SendEvent(__this_01,*(System_String_o **)(lVar3 + 0xd0),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnPaidSettingChanged  @ VA 0xE7FBBC (file offset 0xE7BBBC)
// il2cpp signature: void MainMenu__OnPaidSettingChanged (MainMenu_o* __this, int32_t obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnPaidSettingChanged(MainMenu_o *__this,int32_t obj,MethodInfo *method)

{
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  
  method_00 = (MethodInfo *)(ulong)(uint)obj;
  if ((bRam000000000205a49b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a49b = 1;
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
      MainMenu__DisableNoAds(__this,method_00);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnPurchaseConsumable  @ VA 0xE7FC70 (file offset 0xE7BC70)
// il2cpp signature: void MainMenu__OnPurchaseConsumable (MainMenu_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnPurchaseConsumable(MainMenu_o *__this,int32_t product,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
  if (bVar1) {
    routine = MainMenu__ShowWindow((MainMenu_o *)(ulong)bVar1,(__this->fields).successDonate,method)
    ;
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== MainMenu$$ShowWindow  @ VA 0xE7FCB8 (file offset 0xE7BCB8)
// il2cpp signature: System_Collections_IEnumerator_o* MainMenu__ShowWindow (MainMenu_o* __this, UnityEngine_GameObject_o* window, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MainMenu__ShowWindow(MainMenu_o *__this,UnityEngine_GameObject_o *window,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a49c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MainMenu_<ShowWindow>d__55_TypeInfo);
    bRam000000000205a49c = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_MainMenu_<ShowWindow>d__55_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)window;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MainMenu$$OnPurchaseNonConsumable  @ VA 0xE7FD18 (file offset 0xE7BD18)
// il2cpp signature: void MainMenu__OnPurchaseNonConsumable (MainMenu_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnPurchaseNonConsumable(MainMenu_o *__this,int32_t product,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_UI_Button_o *__this_00;
  
  if (product != 0xd) {
    if (product == 0) {
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7fd90;
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
      if (bVar1) {
        routine = MainMenu__ShowWindow
                            ((MainMenu_o *)(ulong)bVar1,(__this->fields).successWindow,method);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        return;
      }
    }
    return;
  }
  __this_00 = (__this->fields).offerButton;
  if ((__this_00 != (UnityEngine_UI_Button_o *)0x0) &&
     (pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    return;
  }
LAB_00e7fd90:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu$$OnPurchaseFailed  @ VA 0xE7FD94 (file offset 0xE7BD94)
// il2cpp signature: void MainMenu__OnPurchaseFailed (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu__OnPurchaseFailed(MainMenu_o *__this,MethodInfo *method)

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
    routine = MainMenu__ShowWindow((MainMenu_o *)(ulong)bVar1,(__this->fields).errorWindow,in_x2);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== MainMenu.<ShowWindow>d__55$$.ctor  @ VA 0xE7FDDC (file offset 0xE7BDDC)
// il2cpp signature: void MainMenu__ShowWindow_d__55___ctor (MainMenu__ShowWindow_d__55_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<ShowWindow>d__55___ctor
               (MainMenu__ShowWindow_d__55_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MainMenu.<UpdateContinueButton>d__56$$.ctor  @ VA 0xE7FE04 (file offset 0xE7BE04)
// il2cpp signature: void MainMenu__UpdateContinueButton_d__56___ctor (MainMenu__UpdateContinueButton_d__56_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<UpdateContinueButton>d__56___ctor
               (MainMenu__UpdateContinueButton_d__56_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MainMenu$$.ctor  @ VA 0xE7FE2C (file offset 0xE7BE2C)
// il2cpp signature: void MainMenu___ctor (MainMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu___ctor(MainMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MainMenu.<ShowWindow>d__55$$System.IDisposable.Dispose  @ VA 0xE7FE34 (file offset 0xE7BE34)
// il2cpp signature: void MainMenu__ShowWindow_d__55__System_IDisposable_Dispose (MainMenu__ShowWindow_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<ShowWindow>d__55__System_IDisposable_Dispose
               (MainMenu__ShowWindow_d__55_o *__this,MethodInfo *method)

{
  return;
}



// ===== MainMenu.<ShowWindow>d__55$$MoveNext  @ VA 0xE7FE38 (file offset 0xE7BE38)
// il2cpp signature: bool MainMenu__ShowWindow_d__55__MoveNext (MainMenu__ShowWindow_d__55_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MainMenu_<ShowWindow>d__55__MoveNext(MainMenu__ShowWindow_d__55_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  float seconds;
  
  if ((bRam000000000205a49e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a49e = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      pUVar2 = (__this->fields).window;
      (__this->fields).__1__state = -1;
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7ff68;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    }
LAB_00e7ff4c:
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
      seconds = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x20);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e7ff4c;
    }
  }
LAB_00e7ff68:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu.<ShowWindow>d__55$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7FF6C (file offset 0xE7BF6C)
// il2cpp signature: Il2CppObject* MainMenu__ShowWindow_d__55__System_Collections_Generic_IEnumerator_System_Object__get_Current (MainMenu__ShowWindow_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<ShowWindow>d__55__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MainMenu__ShowWindow_d__55_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MainMenu.<ShowWindow>d__55$$System.Collections.IEnumerator.Reset  @ VA 0xE7FF74 (file offset 0xE7BF74)
// il2cpp signature: void MainMenu__ShowWindow_d__55__System_Collections_IEnumerator_Reset (MainMenu__ShowWindow_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<ShowWindow>d__55__System_Collections_IEnumerator_Reset
               (MainMenu__ShowWindow_d__55_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_MainMenu_<ShowWindow>d__55_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MainMenu.<ShowWindow>d__55$$System.Collections.IEnumerator.get_Current  @ VA 0xE7FFAC (file offset 0xE7BFAC)
// il2cpp signature: Il2CppObject* MainMenu__ShowWindow_d__55__System_Collections_IEnumerator_get_Current (MainMenu__ShowWindow_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<ShowWindow>d__55__System_Collections_IEnumerator_get_Current
          (MainMenu__ShowWindow_d__55_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MainMenu.<StartSpecialOffer>d__34$$System.IDisposable.Dispose  @ VA 0xE7FFB4 (file offset 0xE7BFB4)
// il2cpp signature: void MainMenu__StartSpecialOffer_d__34__System_IDisposable_Dispose (MainMenu__StartSpecialOffer_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<StartSpecialOffer>d__34__System_IDisposable_Dispose
               (MainMenu__StartSpecialOffer_d__34_o *__this,MethodInfo *method)

{
  return;
}



// ===== MainMenu.<StartSpecialOffer>d__34$$MoveNext  @ VA 0xE7FFB8 (file offset 0xE7BFB8)
// il2cpp signature: bool MainMenu__StartSpecialOffer_d__34__MoveNext (MainMenu__StartSpecialOffer_d__34_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MainMenu_<StartSpecialOffer>d__34__MoveNext
               (MainMenu__StartSpecialOffer_d__34_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_UI_Button_o *pUVar3;
  UnityEngine_GameObject_o *pUVar4;
  System_DateTime_o SVar5;
  Il2CppObject *pIVar6;
  System_DateTime_o t2;
  System_TimeSpan_o time;
  System_String_o *pSVar7;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *pMVar8;
  System_DateTime_o *__this_01;
  UnityEngine_UI_Text_o *pUVar9;
  MainMenu_o *pMVar10;
  System_DateTime_Fields SStack_38;
  
  if ((bRam000000000205a49f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a49f = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pMVar10 = (__this->fields).__4__this;
  SStack_38._dateData = 0;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (((pMVar10 == (MainMenu_o *)0x0) ||
        (pUVar3 = (pMVar10->fields).offerButton, pUVar3 == (UnityEngine_UI_Button_o *)0x0)) ||
       (pUVar4 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e8030c;
    UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
    pMVar8 = extraout_x1;
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      pMVar8 = extraout_x1_00;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      pMVar8 = extraout_x1_01;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      pMVar8 = extraout_x1_02;
    }
    if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass ==
        (PaidSettings_c *)0x0) goto LAB_00e8030c;
    SVar5 = SettingsManager__GetStartSpecialOffer(_SettingsManager_TypeInfo,pMVar8);
    SStack_38 = SVar5.fields._dateData;
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
    }
    pMVar8 = (MethodInfo *)0x0;
    bVar2 = System_DateTime__op_Equality
                      (SVar5,(System_DateTime_o)
                             ((System_DateTime_Fields *)(*(long *)(_DAT_01edcde0 + 0xb8) + 0x10))->
                             _dateData,(MethodInfo *)0x0);
    if (bVar2) {
      if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      SVar5 = System_DateTime__get_Now((MethodInfo *)0x0);
      SStack_38 = SVar5.fields._dateData;
      if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
        il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo);
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass ==
          (PaidSettings_c *)0x0) goto LAB_00e8030c;
      SettingsManager__SetStartSpecialOffer(_SettingsManager_TypeInfo,SVar5,pMVar8);
    }
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    SVar5 = System_DateTime__AddHours((System_DateTime_o)&SStack_38,24.0,(MethodInfo *)0x0);
    (__this->fields)._endOffer_5__2.fields._dateData = (uint64_t)SVar5.fields._dateData;
    pIVar6 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar6 == (Il2CppObject *)0x0) || (pIVar6[3].klass == (Il2CppClass *)0x0))
    goto LAB_00e8030c;
    bVar2 = IapManager__CheckBuyState((IapManager_o *)pIVar6[3].klass,0xd,(MethodInfo *)0x0);
    if (bVar2) {
      return false;
    }
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    SVar5 = System_DateTime__get_Now((MethodInfo *)0x0);
    bVar2 = System_DateTime__op_GreaterThan
                      (SVar5,(System_DateTime_o)(__this->fields)._endOffer_5__2.fields._dateData,
                       (MethodInfo *)0x0);
    if (bVar2) {
      return false;
    }
    pUVar3 = (pMVar10->fields).offerButton;
    if ((pUVar3 == (UnityEngine_UI_Button_o *)0x0) ||
       (pUVar4 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e8030c;
    UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
  }
  __this_01 = &(__this->fields)._endOffer_5__2;
  SVar5.fields._dateData = (System_DateTime_Fields)(__this_01->fields)._dateData;
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  t2 = System_DateTime__get_Now((MethodInfo *)0x0);
  bVar2 = System_DateTime__op_GreaterThan(SVar5,t2,(MethodInfo *)0x0);
  if (bVar2) {
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    SVar5 = System_DateTime__get_Now((MethodInfo *)0x0);
    pMVar8 = (MethodInfo *)0x0;
    time = System_DateTime__Subtract((System_DateTime_o)__this_01,SVar5,(MethodInfo *)0x0);
    if (pMVar10 != (MainMenu_o *)0x0) {
      pUVar9 = (pMVar10->fields).offerTimer;
      pSVar7 = MainMenu__FormatTimer
                         ((MainMenu_o *)time.fields._ticks,(System_TimeSpan_o)time.fields._ticks,
                          pMVar8);
      if (pUVar9 != (UnityEngine_UI_Text_o *)0x0) {
        (*(pUVar9->klass->vtable)._75_set_text.methodPtr)
                  (pUVar9,pSVar7,(pUVar9->klass->vtable)._75_set_text.method);
        __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
        UnityEngine_WaitForSecondsRealtime___ctor(__this_00,1.0,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
  }
  else if (((pMVar10 != (MainMenu_o *)0x0) &&
           (pUVar3 = (pMVar10->fields).offerButton, pUVar3 != (UnityEngine_UI_Button_o *)0x0)) &&
          (pUVar4 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
          pUVar4 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
    return false;
  }
LAB_00e8030c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenu.<StartSpecialOffer>d__34$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE80310 (file offset 0xE7C310)
// il2cpp signature: Il2CppObject* MainMenu__StartSpecialOffer_d__34__System_Collections_Generic_IEnumerator_System_Object__get_Current (MainMenu__StartSpecialOffer_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<StartSpecialOffer>d__34__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MainMenu__StartSpecialOffer_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MainMenu.<StartSpecialOffer>d__34$$System.Collections.IEnumerator.Reset  @ VA 0xE80318 (file offset 0xE7C318)
// il2cpp signature: void MainMenu__StartSpecialOffer_d__34__System_Collections_IEnumerator_Reset (MainMenu__StartSpecialOffer_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<StartSpecialOffer>d__34__System_Collections_IEnumerator_Reset
               (MainMenu__StartSpecialOffer_d__34_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MainMenu_<StartSpecialOffer>d__34_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MainMenu.<StartSpecialOffer>d__34$$System.Collections.IEnumerator.get_Current  @ VA 0xE80350 (file offset 0xE7C350)
// il2cpp signature: Il2CppObject* MainMenu__StartSpecialOffer_d__34__System_Collections_IEnumerator_get_Current (MainMenu__StartSpecialOffer_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<StartSpecialOffer>d__34__System_Collections_IEnumerator_get_Current
          (MainMenu__StartSpecialOffer_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MainMenu.<UpdateContinueButton>d__56$$System.IDisposable.Dispose  @ VA 0xE80358 (file offset 0xE7C358)
// il2cpp signature: void MainMenu__UpdateContinueButton_d__56__System_IDisposable_Dispose (MainMenu__UpdateContinueButton_d__56_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<UpdateContinueButton>d__56__System_IDisposable_Dispose
               (MainMenu__UpdateContinueButton_d__56_o *__this,MethodInfo *method)

{
  return;
}



// ===== MainMenu.<UpdateContinueButton>d__56$$MoveNext  @ VA 0xE8035C (file offset 0xE7C35C)
// il2cpp signature: bool MainMenu__UpdateContinueButton_d__56__MoveNext (MainMenu__UpdateContinueButton_d__56_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MainMenu_<UpdateContinueButton>d__56__MoveNext
               (MainMenu__UpdateContinueButton_d__56_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *__this_01;
  MainMenu_o *pMVar3;
  undefined1 auVar4 [16];
  UnityEngine_UI_ColorBlock_o UStack_140;
  UnityEngine_UI_ColorBlock_o UStack_e0;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a4a0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc590);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenu_OnContinueClick__);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a4a0 = 1;
  }
  uStack_40 = 0;
  uStack_78 = 0;
  uStack_80 = 0;
  uStack_68 = 0;
  uStack_70 = 0;
  uStack_58 = 0;
  uStack_60 = 0;
  uStack_48 = 0;
  uStack_50 = 0;
  if ((uint)(__this->fields).__1__state < 2) {
    pMVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pMVar3 != (MainMenu_o *)0x0) &&
       (pUVar2 = (pMVar3->fields).continueGame, pUVar2 != (UnityEngine_UI_Button_o *)0x0)) {
      func_0x01d1c5e0(&uStack_80,&(pUVar2->fields).super.m_Colors.fields.m_HighlightedColor,0x48);
      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a2d4 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
        cRam000000000205a2d4 = '\x01';
      }
      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_SaveLoadManager_TypeInfo + 0xb8) != 0) {
        bVar1 = System_IO_File__Exists
                          (*(System_String_o **)
                            (**(long **)(_SaveLoadManager_TypeInfo + 0xb8) + 0x10),(MethodInfo *)0x0
                          );
        if (bVar1) {
          pUVar2 = (pMVar3->fields).continueGame;
          if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
            __this_01 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
            call = (UnityEngine_Events_UnityAction_o *)
                   il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
            UnityEngine_Events_UnityAction___ctor();
            if (__this_01 != (UnityEngine_Events_UnityEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent__AddListener(__this_01,call,(MethodInfo *)0x0);
              if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              pUVar2 = (pMVar3->fields).continueGame;
              if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
                UnityEngine_UI_Selectable__set_interactable
                          ((UnityEngine_UI_Selectable_o *)pUVar2,true,(MethodInfo *)0x0);
                pUVar2 = (pMVar3->fields).continueGame;
                if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
                  auVar4 = NEON_fmov(0x3f800000,4);
                  UStack_e0.fields.m_NormalColor.fields._8_8_ = auVar4._8_8_;
                  UStack_e0.fields.m_NormalColor.fields._0_8_ = auVar4._0_8_;
                  func_0x01d1c5e0(&UStack_e0.fields.m_HighlightedColor,&uStack_80,0x48);
                  UnityEngine_UI_Selectable__set_colors
                            ((UnityEngine_UI_Selectable_o *)pUVar2,&UStack_e0,(MethodInfo *)0x0);
                  return false;
                    /* WARNING: Read-only address (ram,0x0062cb90) is written */
                }
              }
            }
          }
        }
        else {
          if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          pUVar2 = (pMVar3->fields).continueGame;
          if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
            UnityEngine_UI_Selectable__set_interactable
                      ((UnityEngine_UI_Selectable_o *)pUVar2,false,(MethodInfo *)0x0);
            pUVar2 = (pMVar3->fields).continueGame;
            if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
              UStack_140.fields.m_NormalColor.fields._8_8_ = UNK_0062cb90._8_8_;
              UStack_140.fields.m_NormalColor.fields._0_8_ = UNK_0062cb90._0_8_;
              func_0x01d1c5e0(&UStack_140.fields.m_HighlightedColor,&uStack_80,0x48);
              UnityEngine_UI_Selectable__set_colors
                        ((UnityEngine_UI_Selectable_o *)pUVar2,&UStack_140,(MethodInfo *)0x0);
              __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                          il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
              UnityEngine_WaitForSecondsRealtime___ctor(__this_00,1.0,(MethodInfo *)0x0);
              (__this->fields).__2__current = (Il2CppObject *)__this_00;
              (__this->fields).__1__state = 1;
              return true;
            }
          }
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
                    /* WARNING: Read-only address (ram,0x0062cb90) is written */
  return false;
}



// ===== MainMenu.<UpdateContinueButton>d__56$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE805C8 (file offset 0xE7C5C8)
// il2cpp signature: Il2CppObject* MainMenu__UpdateContinueButton_d__56__System_Collections_Generic_IEnumerator_System_Object__get_Current (MainMenu__UpdateContinueButton_d__56_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<UpdateContinueButton>d__56__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MainMenu__UpdateContinueButton_d__56_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MainMenu.<UpdateContinueButton>d__56$$System.Collections.IEnumerator.Reset  @ VA 0xE805D0 (file offset 0xE7C5D0)
// il2cpp signature: void MainMenu__UpdateContinueButton_d__56__System_Collections_IEnumerator_Reset (MainMenu__UpdateContinueButton_d__56_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenu_<UpdateContinueButton>d__56__System_Collections_IEnumerator_Reset
               (MainMenu__UpdateContinueButton_d__56_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MainMenu_<UpdateContinueButton>d__56_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MainMenu.<UpdateContinueButton>d__56$$System.Collections.IEnumerator.get_Current  @ VA 0xE80608 (file offset 0xE7C608)
// il2cpp signature: Il2CppObject* MainMenu__UpdateContinueButton_d__56__System_Collections_IEnumerator_get_Current (MainMenu__UpdateContinueButton_d__56_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MainMenu_<UpdateContinueButton>d__56__System_Collections_IEnumerator_get_Current
          (MainMenu__UpdateContinueButton_d__56_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


