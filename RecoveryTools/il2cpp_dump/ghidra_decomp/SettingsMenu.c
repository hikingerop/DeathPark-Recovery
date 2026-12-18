// Ghidra 11.4.2 decompilation of IL2CPP class SettingsMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SettingsMenu$$Start  @ VA 0xE832C8 (file offset 0xE7F2C8)
// il2cpp signature: void SettingsMenu__Start (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__Start(SettingsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  UnityEngine_Events_UnityAction_T0__o *pUVar2;
  Il2CppObject *pIVar3;
  UnityEngine_UI_Toggle_o *pUVar4;
  UnityEngine_GameObject_o *pUVar5;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  UnityEngine_UI_Button_o *pUVar6;
  UnityEngine_UI_Dropdown_o *pUVar7;
  UnityEngine_Events_UnityEvent_o *pUVar8;
  UnityEngine_UI_Dropdown_DropdownEvent_o *pUVar9;
  UnityEngine_UI_Toggle_ToggleEvent_o *__this_00;
  
  if ((bRam000000000205a4bc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnBackClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnContinueClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnDifficultyChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnImageEffectsChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnLanguageChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SettingsMenu_OnQualityChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda838);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda858);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
    bRam000000000205a4bc = 1;
    method = extraout_x1;
  }
  pUVar6 = (__this->fields).Back;
  if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar1,(MethodInfo *)0x0);
      pUVar6 = (__this->fields).Continue;
      if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar8 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar8 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar8,pUVar1,(MethodInfo *)0x0);
          pUVar7 = (__this->fields).Quality;
          if (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0) {
            pUVar9 = (pUVar7->fields).m_OnValueChanged;
            pUVar2 = (UnityEngine_Events_UnityAction_T0__o *)
                     il2cpp_codegen_object_new(_DAT_01eda858);
            UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
            if (pUVar9 != (UnityEngine_UI_Dropdown_DropdownEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                        ((UnityEngine_Events_UnityEvent_T0__o *)pUVar9,pUVar2,
                         _Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
              pUVar7 = (__this->fields).Difficulty;
              if (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0) {
                pUVar9 = (pUVar7->fields).m_OnValueChanged;
                pUVar2 = (UnityEngine_Events_UnityAction_T0__o *)
                         il2cpp_codegen_object_new(_DAT_01eda858);
                UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
                if (pUVar9 != (UnityEngine_UI_Dropdown_DropdownEvent_o *)0x0) {
                  UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                            ((UnityEngine_Events_UnityEvent_T0__o *)pUVar9,pUVar2,
                             _Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
                  pUVar7 = (__this->fields).Language;
                  if (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0) {
                    pUVar9 = (pUVar7->fields).m_OnValueChanged;
                    pUVar2 = (UnityEngine_Events_UnityAction_T0__o *)
                             il2cpp_codegen_object_new(_DAT_01eda858);
                    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
                    if (pUVar9 != (UnityEngine_UI_Dropdown_DropdownEvent_o *)0x0) {
                      UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                                ((UnityEngine_Events_UnityEvent_T0__o *)pUVar9,pUVar2,
                                 _Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
                      pIVar3 = Singleton<object>__get_Instance
                                         (_Method_Singleton<GameManager>_get_Instance__);
                      if (pIVar3 != (Il2CppObject *)0x0) {
                        pUVar4 = (__this->fields).ImageEffects;
                        if (*(char *)((long)&pIVar3[2].klass + 1) == '\0') {
                          if ((pUVar4 != (UnityEngine_UI_Toggle_o *)0x0) &&
                             (pUVar5 = UnityEngine_Component__get_gameObject
                                                 ((UnityEngine_Component_o *)pUVar4,
                                                  (MethodInfo *)0x0),
                             pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
                            UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
                            method_00 = extraout_x1_01;
LAB_00e83598:
                            SettingsMenu__Init(__this,method_00);
                            return;
                          }
                        }
                        else if ((pUVar4 != (UnityEngine_UI_Toggle_o *)0x0) &&
                                (pUVar5 = UnityEngine_Component__get_gameObject
                                                    ((UnityEngine_Component_o *)pUVar4,
                                                     (MethodInfo *)0x0),
                                pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
                          UnityEngine_GameObject__SetActive(pUVar5,true,(MethodInfo *)0x0);
                          pUVar4 = (__this->fields).ImageEffects;
                          if (pUVar4 != (UnityEngine_UI_Toggle_o *)0x0) {
                            __this_00 = (pUVar4->fields).onValueChanged;
                            pUVar2 = (UnityEngine_Events_UnityAction_T0__o *)
                                     il2cpp_codegen_object_new(_DAT_01eda838);
                            UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
                            if (__this_00 != (UnityEngine_UI_Toggle_ToggleEvent_o *)0x0) {
                              UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                                        ((UnityEngine_Events_UnityEvent_T0__o *)__this_00,pUVar2,
                                         _Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
                              method_00 = extraout_x1_00;
                              goto LAB_00e83598;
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$Init  @ VA 0xE835B0 (file offset 0xE7F5B0)
// il2cpp signature: void SettingsMenu__Init (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__Init(SettingsMenu_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  int32_t value;
  UnityEngine_UI_Toggle_o *pUVar4;
  UnityEngine_GameObject_o *__this_00;
  Il2CppObject *pIVar5;
  System_String_o *pSVar6;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  UnityEngine_UI_Dropdown_o *pUVar7;
  UnityEngine_UI_Text_o *pUVar8;
  int32_t iStack_24;
  
  if ((bRam000000000205a4bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4bd = 1;
    method = extraout_x1;
  }
  lVar2 = _SettingsManager_TypeInfo;
  pUVar7 = (__this->fields).Quality;
  iStack_24 = 0;
  iVar1 = *(int *)(_SettingsManager_TypeInfo + 0xe4);
  (__this->fields)._isInit = true;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,method);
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
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
     (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0)) {
    UnityEngine_UI_Dropdown__set_value
              (pUVar7,*(int32_t *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x14),
               (MethodInfo *)0x0);
    pUVar7 = (__this->fields).Language;
    value = SettingsMenu__GetLanguageValue(__this,method_00);
    if (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0) {
      UnityEngine_UI_Dropdown__set_value(pUVar7,value,(MethodInfo *)0x0);
      pUVar7 = (__this->fields).Difficulty;
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
         (pUVar7 != (UnityEngine_UI_Dropdown_o *)0x0)) {
        UnityEngine_UI_Dropdown__set_value
                  (pUVar7,*(int32_t *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18),
                   (MethodInfo *)0x0);
        pUVar4 = (__this->fields).ImageEffects;
        if ((pUVar4 != (UnityEngine_UI_Toggle_o *)0x0) &&
           (__this_00 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
           __this_00 != (UnityEngine_GameObject_o *)0x0)) {
          bVar3 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
          if (bVar3) {
            pUVar4 = (__this->fields).ImageEffects;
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
               (pUVar4 == (UnityEngine_UI_Toggle_o *)0x0)) goto LAB_00e837c8;
            UnityEngine_UI_Toggle__set_isOn
                      (pUVar4,*(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x10),
                       (MethodInfo *)0x0);
          }
          pUVar8 = (__this->fields).Coins;
          pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar5 != (Il2CppObject *)0x0) &&
             ((GoldManager_o *)pIVar5[8].monitor != (GoldManager_o *)0x0)) {
            iStack_24 = GoldManager__GetFullBalance
                                  ((GoldManager_o *)pIVar5[8].monitor,(MethodInfo *)0x0);
            pSVar6 = System_Int32__ToString((int32_t)&iStack_24,(MethodInfo *)0x0);
            if (pUVar8 != (UnityEngine_UI_Text_o *)0x0) {
              (*(pUVar8->klass->vtable)._75_set_text.methodPtr)
                        (pUVar8,pSVar6,(pUVar8->klass->vtable)._75_set_text.method);
              (__this->fields)._isInit = false;
              return;
            }
          }
        }
      }
    }
  }
LAB_00e837c8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$GetLanguageValue  @ VA 0xE837CC (file offset 0xE7F7CC)
// il2cpp signature: int32_t SettingsMenu__GetLanguageValue (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsMenu__GetLanguageValue(SettingsMenu_o *__this,MethodInfo *method)

{
  System_String_o *a;
  bool bVar1;
  System_Collections_Generic_List_string__o *__this_00;
  void *pvVar2;
  void *extraout_x1;
  void *extraout_x1_00;
  int index;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  System_String_o *pSStack_48;
  
  if ((bRam000000000205a4be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Item__);
    bRam000000000205a4be = 1;
  }
  __this_00 = (__this->fields)._languages;
  if (__this_00 != (System_Collections_Generic_List_string__o *)0x0) {
    index = 0;
    do {
      if ((__this_00->fields)._size <= index) {
        return 0;
      }
      UVar3 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                        ((System_Collections_Generic_List_T__o *)__this_00,index,
                         (MethodInfo_10161CC *)&stack0xffffffffffffffb8);
      a = pSStack_48;
      pvVar2 = UVar3.monitor;
      if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edf250,pvVar2);
        pvVar2 = extraout_x1;
      }
      if (cRam000000000205a4fc == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
        cRam000000000205a4fc = '\x01';
        pvVar2 = extraout_x1_00;
      }
      if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edf250,pvVar2);
      }
      bVar1 = System_String__op_Equality
                        (a,*(System_String_o **)(*(long *)(_DAT_01edf250 + 0xb8) + 0x28),
                         (MethodInfo *)0x0);
      if (bVar1) {
        return index;
      }
      __this_00 = (__this->fields)._languages;
      index = index + 1;
    } while (__this_00 != (System_Collections_Generic_List_string__o *)0x0);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnBackClick  @ VA 0xE838E0 (file offset 0xE7F8E0)
// il2cpp signature: void SettingsMenu__OnBackClick (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnBackClick(SettingsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  
  pUVar1 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).PrevMenu;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnContinueClick  @ VA 0xE8391C (file offset 0xE7F91C)
// il2cpp signature: void SettingsMenu__OnContinueClick (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnContinueClick(SettingsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  
  pUVar1 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).NextMenu;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnQualityChanged  @ VA 0xE83958 (file offset 0xE7F958)
// il2cpp signature: void SettingsMenu__OnQualityChanged (SettingsMenu_o* __this, int32_t index, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnQualityChanged(SettingsMenu_o *__this,int32_t index,MethodInfo *method)

{
  char cVar1;
  long lVar2;
  MenuAudio_o *__this_00;
  MethodInfo *method_00;
  UnityEngine_UI_Toggle_o *__this_01;
  
  if ((bRam000000000205a4bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4bf = 1;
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
  cVar1 = cRam000000000205a0c9;
  lVar2 = _SettingsManager_TypeInfo;
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    __this_01 = (__this->fields).ImageEffects;
    *(int32_t *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x14) = index;
    if (cVar1 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      lVar2 = _SettingsManager_TypeInfo;
    }
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar2 = _SettingsManager_TypeInfo;
    }
    if ((**(long **)(lVar2 + 0xb8) != 0) && (__this_01 != (UnityEngine_UI_Toggle_o *)0x0)) {
      UnityEngine_UI_Toggle__set_isOn
                (__this_01,*(int *)(**(long **)(lVar2 + 0xb8) + 0x14) == 2,(MethodInfo *)0x0);
      if ((__this->fields)._isInit != false) {
        return;
      }
      __this_00 = (__this->fields).MenuAudio;
      if (__this_00 != (MenuAudio_o *)0x0) {
        MenuAudio__MenuSmallButtonSound(__this_00,method_00);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnLanguageChanged  @ VA 0xE83A74 (file offset 0xE7FA74)
// il2cpp signature: void SettingsMenu__OnLanguageChanged (SettingsMenu_o* __this, int32_t index, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnLanguageChanged(SettingsMenu_o *__this,int32_t index,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *__this_00;
  MenuAudio_o *__this_01;
  MethodInfo *method_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  System_String_o *pSStack_28;
  
  if ((bRam000000000205a4c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Item__);
    bRam000000000205a4c0 = 1;
  }
  __this_00 = (__this->fields)._languages;
  if (__this_00 != (System_Collections_Generic_List_string__o *)0x0) {
    UVar1 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                      ((System_Collections_Generic_List_T__o *)__this_00,index,
                       (MethodInfo_10161CC *)&stack0xffffffffffffffd8);
    if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf250,UVar1.monitor);
    }
    Lean_Localization_LeanLocalization__set_CurrentLanguage(pSStack_28,(MethodInfo *)0x0);
    if ((__this->fields)._isInit == false) {
      __this_01 = (__this->fields).MenuAudio;
      if (__this_01 == (MenuAudio_o *)0x0) goto LAB_00e83b20;
      MenuAudio__MenuSmallButtonSound(__this_01,method_00);
    }
    return;
  }
LAB_00e83b20:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnDifficultyChanged  @ VA 0xE83B24 (file offset 0xE7FB24)
// il2cpp signature: void SettingsMenu__OnDifficultyChanged (SettingsMenu_o* __this, int32_t index, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnDifficultyChanged(SettingsMenu_o *__this,int32_t index,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *__this_00;
  System_String_o *pSVar1;
  Il2CppObject *pIVar2;
  MenuAudio_o *__this_01;
  MethodInfo *method_00;
  UnityEngine_UI_Text_o *pUVar3;
  Lean_Localization_LeanLocalizedText_o *__this_02;
  int32_t iStack_34;
  System_String_o *pSStack_28;
  
  if ((bRam000000000205a4c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6458);
    bRam000000000205a4c1 = 1;
  }
  iStack_34 = 0;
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
    __this_00 = (__this->fields)._difficulties;
    *(int32_t *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) = index;
    if (__this_00 != (System_Collections_Generic_List_string__o *)0x0) {
      __this_02 = (__this->fields).Description;
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                ((System_Collections_Generic_List_T__o *)__this_00,index,
                 (MethodInfo_10161CC *)&stack0xffffffffffffffd8);
      pSVar1 = System_String__Concat(_StringLiteral_6458,pSStack_28,(MethodInfo *)0x0);
      if (__this_02 != (Lean_Localization_LeanLocalizedText_o *)0x0) {
        Lean_Localization_LeanLocalizedBehaviour__set_TranslationName
                  ((Lean_Localization_LeanLocalizedBehaviour_o *)__this_02,pSVar1,(MethodInfo *)0x0)
        ;
        pUVar3 = (__this->fields).Coins;
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((GoldManager_o *)pIVar2[8].monitor != (GoldManager_o *)0x0)) {
          iStack_34 = GoldManager__GetFullBalance
                                ((GoldManager_o *)pIVar2[8].monitor,(MethodInfo *)0x0);
          pSVar1 = System_Int32__ToString((int32_t)&iStack_34,(MethodInfo *)0x0);
          if (pUVar3 != (UnityEngine_UI_Text_o *)0x0) {
            (*(pUVar3->klass->vtable)._75_set_text.methodPtr)
                      (pUVar3,pSVar1,(pUVar3->klass->vtable)._75_set_text.method);
            if ((__this->fields)._isInit == false) {
              __this_01 = (__this->fields).MenuAudio;
              if (__this_01 == (MenuAudio_o *)0x0) goto LAB_00e83cac;
              MenuAudio__MenuSmallButtonSound(__this_01,method_00);
            }
            return;
          }
        }
      }
    }
  }
LAB_00e83cac:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$OnImageEffectsChanged  @ VA 0xE83CB0 (file offset 0xE7FCB0)
// il2cpp signature: void SettingsMenu__OnImageEffectsChanged (SettingsMenu_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu__OnImageEffectsChanged(SettingsMenu_o *__this,bool value,MethodInfo *method)

{
  bool_conflict bVar1;
  MenuAudio_o *__this_00;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  method_00 = (MethodInfo *)(ulong)value;
  if ((bRam000000000205a4c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4c2 = 1;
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
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    bVar1 = (__this->fields)._isInit;
    *(bool *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x10) = value;
    if (bVar1 != false) {
      return;
    }
    __this_00 = (__this->fields).MenuAudio;
    if (__this_00 != (MenuAudio_o *)0x0) {
      MenuAudio__MenuSmallButtonSound(__this_00,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsMenu$$.ctor  @ VA 0xE83D78 (file offset 0xE7FD78)
// il2cpp signature: void SettingsMenu___ctor (SettingsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsMenu___ctor(SettingsMenu_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  System_Collections_Generic_List_string__o *pSVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4c3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9380);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9743);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7429);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4680);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8720);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8713);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6837);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7950);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5857);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5896);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5028);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4797);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4076);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5343);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3181);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5091);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2136);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4429);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4870);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4322);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4199);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7436);
    bRam000000000205a4c3 = 1;
    method = extraout_x1;
  }
  pSVar2 = (System_Collections_Generic_List_string__o *)
           il2cpp_codegen_object_new(_DAT_01ed9380,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)pSVar2,
             _Method_System_Collections_Generic_List<string>__ctor__);
  if (pSVar2 != (System_Collections_Generic_List_string__o *)0x0) {
    func_0x00e271f8(pSVar2,_StringLiteral_4870,_Method_System_Collections_Generic_List<string>_Add__
                   );
    func_0x00e271f8(pSVar2,_StringLiteral_4076,_Method_System_Collections_Generic_List<string>_Add__
                   );
    func_0x00e271f8(pSVar2,_StringLiteral_6837,_Method_System_Collections_Generic_List<string>_Add__
                   );
    func_0x00e271f8(pSVar2,_StringLiteral_5028,_Method_System_Collections_Generic_List<string>_Add__
                   );
    func_0x00e271f8(pSVar2,_StringLiteral_4429,_Method_System_Collections_Generic_List<string>_Add__
                   );
    uVar1 = _DAT_01ed9380;
    (__this->fields)._difficulties = pSVar2;
    pSVar2 = (System_Collections_Generic_List_string__o *)il2cpp_codegen_object_new(uVar1);
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
              ((System_Collections_Generic_List_T__o *)pSVar2,
               _Method_System_Collections_Generic_List<string>__ctor__);
    if (pSVar2 != (System_Collections_Generic_List_string__o *)0x0) {
      func_0x00e271f8(pSVar2,_StringLiteral_4199,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_7950,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_5091,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_7436,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_4680,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_4797,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_4322,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_3181,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_5343,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_8720,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_9743,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_5896,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_8713,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_2136,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_5857,
                      _Method_System_Collections_Generic_List<string>_Add__);
      func_0x00e271f8(pSVar2,_StringLiteral_7429,
                      _Method_System_Collections_Generic_List<string>_Add__);
      (__this->fields)._languages = pSVar2;
      UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


