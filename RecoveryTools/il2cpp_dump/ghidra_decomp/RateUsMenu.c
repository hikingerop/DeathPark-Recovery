// Ghidra 11.4.2 decompilation of IL2CPP class RateUsMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RateUsMenu$$get_Player  @ VA 0xE81B5C (file offset 0xE7DB5C)
// il2cpp signature: Player_o* RateUsMenu__get_Player (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * RateUsMenu__get_Player(RateUsMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a4ac & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4ac = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    return *(Player_o **)((long)pIVar1[3].monitor + 0x18);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$Start  @ VA 0xE81BB4 (file offset 0xE7DBB4)
// il2cpp signature: void RateUsMenu__Start (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__Start(RateUsMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  undefined8 uVar2;
  UnityEngine_Events_UnityAction_o *pUVar3;
  System_Delegate_o *pSVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar5;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar6;
  UnityEngine_Events_UnityEvent_o *pUVar7;
  System_Action_int__o *pSVar8;
  undefined8 uVar9;
  RateStar_array *pRVar10;
  uint uVar11;
  RateStar_o *pRVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  UnityEngine_UI_Text_o *pUStack_48;
  
  if ((bRam000000000205a4ad & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d28);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_RateUsMenu_OnLaterClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_RateUsMenu_OnNeverClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_RateUsMenu_OnRateClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_RateUsMenu_OnStarClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a4ad = 1;
    method = extraout_x1;
  }
  pUVar6 = (__this->fields).never;
  if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar7 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
    pUVar3 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar7 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar7,pUVar3,(MethodInfo *)0x0);
      pUVar6 = (__this->fields).later;
      if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar7 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
        pUVar3 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar7 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar7,pUVar3,(MethodInfo *)0x0);
          pUVar6 = (__this->fields).rate;
          if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
            pUVar7 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
            pUVar3 = (UnityEngine_Events_UnityAction_o *)
                     il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
            UnityEngine_Events_UnityAction___ctor();
            if (pUVar7 != (UnityEngine_Events_UnityEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent__AddListener(pUVar7,pUVar3,(MethodInfo *)0x0);
              pUVar6 = (__this->fields).rate;
              if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
                UnityEngine_UI_Selectable__set_interactable
                          ((UnityEngine_UI_Selectable_o *)pUVar6,false,(MethodInfo *)0x0);
                pUVar6 = (__this->fields).rate;
                if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
                  UVar13 = UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                                     ((UnityEngine_Component_o *)pUVar6,
                                      (MethodInfo_F0B99C *)&stack0xffffffffffffffb8);
                  pUVar5 = UVar13.klass;
                  pRVar10 = (__this->fields).stars;
                  (__this->fields)._rateText = pUStack_48;
                  if (pRVar10 != (RateStar_array *)0x0) {
                    uVar1 = (uint)pRVar10->max_length;
                    if (0 < (int)uVar1) {
                      uVar11 = 0;
                      do {
                        if (uVar1 <= uVar11) {
                    /* WARNING: Subroutine does not return */
                          il2cpp_codegen_raise_index_out_of_range_exception(pUVar5);
                        }
                        pRVar12 = pRVar10->m_Items[(int)uVar11];
                        if (pRVar12 == (RateStar_o *)0x0) goto LAB_00e81e0c;
                        pSVar8 = (pRVar12->fields).OnStarClick;
                        pSVar4 = (System_Delegate_o *)il2cpp_codegen_object_new(_DAT_01ed5d28);
                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                        pSVar4 = System_Delegate__Combine
                                           ((System_Delegate_o *)pSVar8,pSVar4,(MethodInfo *)0x0);
                        uVar9 = _DAT_01ed5d28;
                        if (pSVar4 == (System_Delegate_o *)0x0) {
                          (pRVar12->fields).OnStarClick = (System_Action_int__o *)0x0;
                          pUVar5 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
                        }
                        else {
                          pSVar8 = (System_Action_int__o *)
                                   il2cpp_codegen_isinst(pSVar4,_DAT_01ed5d28);
                          uVar2 = _DAT_01ed5d28;
                          if (pSVar8 == (System_Action_int__o *)0x0) {
LAB_00e81e10:
                    /* WARNING: Subroutine does not return */
                            il2cpp_codegen_raise_invalid_cast_exception(pSVar4,uVar9);
                          }
                          (pRVar12->fields).OnStarClick = pSVar8;
                          pUVar5 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                   il2cpp_codegen_isinst(pSVar4,uVar2);
                          uVar9 = uVar2;
                          if (pUVar5 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                        0x0) goto LAB_00e81e10;
                        }
                        uVar1 = (uint)pRVar10->max_length;
                        uVar11 = uVar11 + 1;
                      } while ((int)uVar11 < (int)uVar1);
                    }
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
LAB_00e81e0c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$OnEnable  @ VA 0xE81E20 (file offset 0xE7DE20)
// il2cpp signature: void RateUsMenu__OnEnable (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnEnable(RateUsMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  RateUsMenu_o *__this_00;
  Player_o *x;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  MethodInfo *method_01;
  RateStar_array *pRVar4;
  long lVar5;
  
  if ((bRam000000000205a4ae & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4ae = 1;
  }
  UnityEngine_Time__set_timeScale(0.0,(MethodInfo *)0x0);
  x = RateUsMenu__get_Player(__this_00,method_00);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  method_01 = (MethodInfo *)0x0;
  bVar2 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar2) {
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar3[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e81f10;
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar3[3].monitor,false,method_01);
  }
  pRVar4 = (__this->fields).stars;
  if (pRVar4 != (RateStar_array *)0x0) {
    uVar1 = (uint)pRVar4->max_length;
    if (0 < (int)uVar1) {
      lVar5 = 0;
      do {
        if (uVar1 <= (uint)lVar5) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        if (pRVar4->m_Items[lVar5] == (RateStar_o *)0x0) goto LAB_00e81f10;
        RateStar__SetDefault(pRVar4->m_Items[lVar5],(MethodInfo *)0x0);
        uVar1 = (uint)pRVar4->max_length;
        lVar5 = lVar5 + 1;
      } while ((int)lVar5 < (int)uVar1);
    }
    return;
  }
LAB_00e81f10:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$OnDisable  @ VA 0xE81F18 (file offset 0xE7DF18)
// il2cpp signature: void RateUsMenu__OnDisable (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnDisable(RateUsMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_UI_Text_o *pUVar2;
  RateUsMenu_o *__this_01;
  Player_o *x;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  MethodInfo *pMVar4;
  
  if ((bRam000000000205a4af & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4af = 1;
  }
  UnityEngine_Time__set_timeScale(1.0,(MethodInfo *)0x0);
  __this_00 = (__this->fields).rate;
  if (__this_00 != (UnityEngine_UI_Button_o *)0x0) {
    pMVar4 = (MethodInfo *)0x0;
    UnityEngine_UI_Selectable__set_interactable
              ((UnityEngine_UI_Selectable_o *)__this_00,false,(MethodInfo *)0x0);
    pUVar2 = (__this->fields)._rateText;
    if (pUVar2 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar2->klass->vtable)._23_set_color.methodPtr)
                (0x3f000000,0x3f000000,0x3f000000,0x3f800000,pUVar2,
                 (pUVar2->klass->vtable)._23_set_color.method);
      RateUsMenu__SetVisibleReview(__this,false,pMVar4);
      x = RateUsMenu__get_Player(__this_01,method_00);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
      }
      pMVar4 = (MethodInfo *)0x0;
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (!bVar1) {
        return;
      }
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar3[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar3[3].monitor,true,pMVar4);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$SetVisibleReview  @ VA 0xE82018 (file offset 0xE7E018)
// il2cpp signature: void RateUsMenu__SetVisibleReview (RateUsMenu_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__SetVisibleReview(RateUsMenu_o *__this,bool isVisible,MethodInfo *method)

{
  bool value;
  uint uVar1;
  UnityEngine_GameObject_o *pUVar2;
  RateStar_array *pRVar3;
  long lVar4;
  
  pUVar2 = (__this->fields).title;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    value = !isVisible;
    UnityEngine_GameObject__SetActive(pUVar2,value,(MethodInfo *)0x0);
    pUVar2 = (__this->fields).description;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,value,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).review;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,isVisible,(MethodInfo *)0x0);
        pRVar3 = (__this->fields).stars;
        if (pRVar3 != (RateStar_array *)0x0) {
          uVar1 = (uint)pRVar3->max_length;
          if (0 < (int)uVar1) {
            lVar4 = 0;
            do {
              if (uVar1 <= (uint)lVar4) {
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_index_out_of_range_exception();
              }
              if ((pRVar3->m_Items[lVar4] == (RateStar_o *)0x0) ||
                 (pUVar2 = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)pRVar3->m_Items[lVar4],
                                      (MethodInfo *)0x0), pUVar2 == (UnityEngine_GameObject_o *)0x0)
                 ) goto LAB_00e820d0;
              UnityEngine_GameObject__SetActive(pUVar2,value,(MethodInfo *)0x0);
              uVar1 = (uint)pRVar3->max_length;
              lVar4 = lVar4 + 1;
            } while ((int)lVar4 < (int)uVar1);
          }
          return;
        }
      }
    }
  }
LAB_00e820d0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$OnNeverClick  @ VA 0xE820D8 (file offset 0xE7E0D8)
// il2cpp signature: void RateUsMenu__OnNeverClick (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnNeverClick(RateUsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a4b0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4b0 = 1;
    method = extraout_x1;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    SettingsManager__set_RateUsNever(_SettingsManager_TypeInfo,true,in_x2);
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$OnLaterClick  @ VA 0xE8218C (file offset 0xE7E18C)
// il2cpp signature: void RateUsMenu__OnLaterClick (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnLaterClick(RateUsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$OnRateClick  @ VA 0xE821B0 (file offset 0xE7E1B0)
// il2cpp signature: void RateUsMenu__OnRateClick (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnRateClick(RateUsMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *pSVar2;
  RateUsMenu_o *__this_00;
  Player_o *x;
  UnityEngine_GameObject_o *pUVar3;
  System_Collections_IEnumerator_o *routine;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar4;
  Il2CppObject *pIVar5;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  void *pvVar6;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  MethodInfo *method_02;
  MethodInfo_F25B98 *in_x4;
  MethodInfo_FC8078 *in_x5;
  long lVar7;
  long *plVar8;
  EventManager_o *__this_02;
  Il2CppClass *pIVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  int32_t iStack_28;
  undefined1 uStack_24;
  
  if ((bRam000000000205a4b1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentsInChildren<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14228);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7642);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13597);
    bRam000000000205a4b1 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._rating == 5) {
    if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edba30,method);
    }
    pSVar2 = UnityEngine_Application__get_identifier((MethodInfo *)0x0);
    pSVar2 = System_String__Concat(_StringLiteral_13597,pSVar2,(MethodInfo *)0x0);
    Helpers_Consts_Urls__OpenGamePage(pSVar2,(MethodInfo *)0x0);
    x = RateUsMenu__get_Player(__this_00,method_00);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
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
      __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      lVar7 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar7 == 0) || (__this_02 == (EventManager_o *)0x0)) goto LAB_00e82574;
      uStack_24 = 1;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_02,*(System_String_o **)(lVar7 + 0x90),eventParam,in_x4);
    }
    pUVar3 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e82574;
    method_02 = (MethodInfo *)0x0;
    UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
  }
  else {
    pUVar3 = (__this->fields).review;
    if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e82574;
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
    if (!bVar1) {
      RateUsMenu__SetVisibleReview(__this,true,in_x2);
      return;
    }
    RateUsMenu__SetVisibleReview(__this,false,in_x2);
    routine = RateUsMenu__ShowThanks(__this,method_01);
    method_02 = (MethodInfo *)0x0;
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    pUVar3 = (__this->fields).review;
    if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e82574;
    pUVar4 = UnityEngine_GameObject__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                       (pUVar3,_Method_UnityEngine_GameObject_GetComponentsInChildren<Text>__);
    pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar5 == (Il2CppObject *)0x0) ||
       (pUVar4 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0))
    goto LAB_00e82574;
    if ((pUVar4->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    plVar8 = (long *)pUVar4->m_Items[0].monitor;
    if ((plVar8 == (long *)0x0) ||
       (pIVar9 = pIVar5[9].klass,
       (**(code **)(*plVar8 + 0x5d8))(plVar8,*(undefined8 *)(*plVar8 + 0x5e0)),
       pIVar9 == (Il2CppClass *)0x0)) goto LAB_00e82574;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    SettingsManager__set_RateUsNever(_SettingsManager_TypeInfo,true,method_02);
    __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                il2cpp_codegen_object_new(_DAT_01ed6b68);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              (__this_01,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    iStack_28 = (__this->fields)._rating;
    pvVar6 = (void *)func_0x00d216f0(uRam0000000002067380,&iStack_28);
    if (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
      key.monitor = pvVar6;
      key.klass = _StringLiteral_14228;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                (__this_01,key,value,in_x5);
      UnityEngine_Analytics_Analytics__CustomEvent
                (_StringLiteral_7642,
                 (System_Collections_Generic_IDictionary_string__object__o *)__this_01,
                 (MethodInfo *)0x0);
      return;
    }
  }
LAB_00e82574:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu$$ShowThanks  @ VA 0xE8257C (file offset 0xE7E57C)
// il2cpp signature: System_Collections_IEnumerator_o* RateUsMenu__ShowThanks (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * RateUsMenu__ShowThanks(RateUsMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4b2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&RateUsMenu_<ShowThanks>d__20_TypeInfo);
    bRam000000000205a4b2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_RateUsMenu_<ShowThanks>d__20_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== RateUsMenu$$OnStarClick  @ VA 0xE825DC (file offset 0xE7E5DC)
// il2cpp signature: void RateUsMenu__OnStarClick (RateUsMenu_o* __this, int32_t rating, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu__OnStarClick(RateUsMenu_o *__this,int32_t rating,MethodInfo *method)

{
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_UI_Text_o *pUVar1;
  
  __this_00 = (__this->fields).rate;
  (__this->fields)._rating = rating;
  if (__this_00 != (UnityEngine_UI_Button_o *)0x0) {
    UnityEngine_UI_Selectable__set_interactable
              ((UnityEngine_UI_Selectable_o *)__this_00,true,(MethodInfo *)0x0);
    pUVar1 = (__this->fields)._rateText;
    if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e82624. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(pUVar1->klass->vtable)._23_set_color.methodPtr)
                (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pUVar1,
                 (pUVar1->klass->vtable)._23_set_color.method);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu.<ShowThanks>d__20$$.ctor  @ VA 0xE8262C (file offset 0xE7E62C)
// il2cpp signature: void RateUsMenu__ShowThanks_d__20___ctor (RateUsMenu__ShowThanks_d__20_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu_<ShowThanks>d__20___ctor
               (RateUsMenu__ShowThanks_d__20_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== RateUsMenu$$.ctor  @ VA 0xE82654 (file offset 0xE7E654)
// il2cpp signature: void RateUsMenu___ctor (RateUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu___ctor(RateUsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== RateUsMenu.<ShowThanks>d__20$$System.IDisposable.Dispose  @ VA 0xE8265C (file offset 0xE7E65C)
// il2cpp signature: void RateUsMenu__ShowThanks_d__20__System_IDisposable_Dispose (RateUsMenu__ShowThanks_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu_<ShowThanks>d__20__System_IDisposable_Dispose
               (RateUsMenu__ShowThanks_d__20_o *__this,MethodInfo *method)

{
  return;
}



// ===== RateUsMenu.<ShowThanks>d__20$$MoveNext  @ VA 0xE82660 (file offset 0xE7E660)
// il2cpp signature: bool RateUsMenu__ShowThanks_d__20__MoveNext (RateUsMenu__ShowThanks_d__20_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool RateUsMenu_<ShowThanks>d__20__MoveNext
               (RateUsMenu__ShowThanks_d__20_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  RateUsMenu_o *__this_01;
  float time;
  
  if ((bRam000000000205a4b3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a4b3 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((__this_01 != (RateUsMenu_o *)0x0) &&
       (pUVar2 = (__this_01->fields).thanks, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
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
        goto LAB_00e8279c;
      }
    }
  }
  else {
    if (iVar1 != 1) {
LAB_00e8279c:
      return iVar1 == 0;
    }
    (__this->fields).__1__state = -1;
    if ((__this_01 != (RateUsMenu_o *)0x0) &&
       (pUVar2 = (__this_01->fields).thanks, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        goto LAB_00e8279c;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateUsMenu.<ShowThanks>d__20$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE827BC (file offset 0xE7E7BC)
// il2cpp signature: Il2CppObject* RateUsMenu__ShowThanks_d__20__System_Collections_Generic_IEnumerator_System_Object__get_Current (RateUsMenu__ShowThanks_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
RateUsMenu_<ShowThanks>d__20__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (RateUsMenu__ShowThanks_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== RateUsMenu.<ShowThanks>d__20$$System.Collections.IEnumerator.Reset  @ VA 0xE827C4 (file offset 0xE7E7C4)
// il2cpp signature: void RateUsMenu__ShowThanks_d__20__System_Collections_IEnumerator_Reset (RateUsMenu__ShowThanks_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateUsMenu_<ShowThanks>d__20__System_Collections_IEnumerator_Reset
               (RateUsMenu__ShowThanks_d__20_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_RateUsMenu_<ShowThanks>d__20_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== RateUsMenu.<ShowThanks>d__20$$System.Collections.IEnumerator.get_Current  @ VA 0xE827FC (file offset 0xE7E7FC)
// il2cpp signature: Il2CppObject* RateUsMenu__ShowThanks_d__20__System_Collections_IEnumerator_get_Current (RateUsMenu__ShowThanks_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
RateUsMenu_<ShowThanks>d__20__System_Collections_IEnumerator_get_Current
          (RateUsMenu__ShowThanks_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


