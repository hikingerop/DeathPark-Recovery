// Ghidra 11.4.2 decompilation of IL2CPP class LegendMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LegendMenu$$Start  @ VA 0xE7D54C (file offset 0xE7954C)
// il2cpp signature: void LegendMenu__Start (LegendMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu__Start(LegendMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_Events_UnityAction_o *call;
  Il2CppObject *pIVar2;
  PlayerLevel_o *__this_00;
  UnityEngine_Events_UnityAction_T0__o *call_00;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar3;
  long lVar4;
  UnityEngine_UI_Toggle_o *pUVar5;
  UnityEngine_Events_UnityEvent_o *__this_01;
  LevelManager_o *__this_02;
  EventManager_o *__this_03;
  UnityEngine_UI_Toggle_ToggleEvent_o *__this_04;
  PerkInfo_array *pPVar6;
  
  if ((bRam000000000205a481 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LegendMenu_OnPerkToggleChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LegendMenu_OnStartGameClick__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee01e8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda838);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
    bRam000000000205a481 = 1;
    method = extraout_x1;
  }
  pUVar3 = (__this->fields).StartGame;
  if (pUVar3 != (UnityEngine_UI_Button_o *)0x0) {
    __this_01 = (UnityEngine_Events_UnityEvent_o *)(pUVar3->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_01 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_01,call,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar2 != (Il2CppObject *)0x0) {
        __this_02 = (LevelManager_o *)pIVar2[5].monitor;
        __this_00 = (PlayerLevel_o *)il2cpp_codegen_object_new(_DAT_01ee01e8);
        PlayerLevel___ctor(__this_00,4,0,(MethodInfo *)0x0);
        if (__this_02 != (LevelManager_o *)0x0) {
          LevelManager__LoadPlayerLevelAsync(__this_02,__this_00,(MethodInfo *)0x0);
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
          __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
          if ((lVar4 != 0) && (__this_03 != (EventManager_o *)0x0)) {
            EventManager__SendEvent(__this_03,*(System_String_o **)(lVar4 + 0x10),(MethodInfo *)0x0)
            ;
            pPVar6 = (__this->fields).perkList;
            if (pPVar6 != (PerkInfo_array *)0x0) {
              uVar1 = (uint)pPVar6->max_length;
              if (0 < (int)uVar1) {
                lVar4 = 0;
                do {
                  if (uVar1 <= (uint)lVar4) {
                    /* WARNING: Subroutine does not return */
                    il2cpp_codegen_raise_index_out_of_range_exception();
                  }
                  if ((pPVar6->m_Items[lVar4] == (PerkInfo_o *)0x0) ||
                     (pUVar5 = (pPVar6->m_Items[lVar4]->fields).toogle,
                     pUVar5 == (UnityEngine_UI_Toggle_o *)0x0)) goto LAB_00e7d7bc;
                  __this_04 = (pUVar5->fields).onValueChanged;
                  call_00 = (UnityEngine_Events_UnityAction_T0__o *)
                            il2cpp_codegen_object_new(_DAT_01eda838);
                  UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
                  if (__this_04 == (UnityEngine_UI_Toggle_ToggleEvent_o *)0x0) goto LAB_00e7d7bc;
                  UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                            ((UnityEngine_Events_UnityEvent_T0__o *)__this_04,call_00,
                             _Method_UnityEngine_Events_UnityEvent<bool>_AddListener__);
                  uVar1 = (uint)pPVar6->max_length;
                  lVar4 = lVar4 + 1;
                } while ((int)lVar4 < (int)uVar1);
              }
              return;
            }
          }
        }
      }
    }
  }
LAB_00e7d7bc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LegendMenu$$OnEnable  @ VA 0xE7D7C4 (file offset 0xE797C4)
// il2cpp signature: void LegendMenu__OnEnable (LegendMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu__OnEnable(LegendMenu_o *__this,MethodInfo *method)

{
  LegendMenu__SetPerkList(__this,method);
  return;
}



// ===== LegendMenu$$SetPerkList  @ VA 0xE7D7C8 (file offset 0xE797C8)
// il2cpp signature: void LegendMenu__SetPerkList (LegendMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu__SetPerkList(LegendMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  long lVar2;
  bool bVar3;
  int32_t iVar4;
  UnityEngine_UI_Text_o *pUVar5;
  UnityEngine_GameObject_o *__this_00;
  System_String_o *pSVar6;
  UnityEngine_UI_Toggle_o *pUVar7;
  UnityEngine_UI_Image_o *pUVar8;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo_FC7D64 *in_x3;
  PerkInfo_o *pPVar9;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  MessageManager_o *__this_02;
  PerkInfo_array *pPVar10;
  uint uVar11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined4 uStack_6c;
  undefined4 uStack_68;
  int32_t iStack_64;
  
  if ((bRam000000000205a483 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8208);
    bRam000000000205a483 = 1;
    method = extraout_x1;
  }
  lVar2 = _DAT_01eddb00;
  uStack_6c = 0;
  (__this->fields)._isInit = true;
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,method);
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
  if ((**(long **)(_DAT_01eddb00 + 0xb8) != 0) &&
     (__this_01 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                   (**(long **)(_DAT_01eddb00 + 0xb8) + 0x30),
     __this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
    iVar4 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                      (__this_01,
                       _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__);
    if (iVar4 != 0) {
      pPVar10 = (__this->fields).perkList;
      if (pPVar10 == (PerkInfo_array *)0x0) goto LAB_00e7da9c;
      uVar1 = (uint)pPVar10->max_length;
      if (0 < (int)uVar1) {
        uVar11 = 0;
        do {
          if (uVar1 <= uVar11) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pPVar9 = pPVar10->m_Items[(int)uVar11];
          if (pPVar9 == (PerkInfo_o *)0x0) goto LAB_00e7da9c;
          iStack_64 = (pPVar9->fields).perkType;
          key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
          key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      &stack0xffffffffffffff9c;
          bVar3 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                            (__this_01,key,(MethodInfo_FC8ACC *)in_x3);
          if (bVar3) {
            pUVar5 = (pPVar9->fields).level;
            if ((pUVar5 == (UnityEngine_UI_Text_o *)0x0) ||
               (__this_00 = UnityEngine_Component__get_gameObject
                                      ((UnityEngine_Component_o *)pUVar5,(MethodInfo *)0x0),
               __this_00 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e7da9c;
            UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
            pUVar5 = (pPVar9->fields).level;
            if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a0cf == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
              cRam000000000205a0cf = '\x01';
            }
            if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            iStack_64 = (pPVar9->fields).perkType;
            __this_02 = (MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8);
            key_00.monitor = &uStack_68;
            key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                           &stack0xffffffffffffff9c;
            in_x3 = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                      (__this_01,key_00,
                       _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
            uStack_6c = uStack_68;
            pSVar6 = System_Int32__ToString((int32_t)&uStack_6c,(MethodInfo *)0x0);
            pSVar6 = System_String__Concat(_StringLiteral_8208,pSVar6,(MethodInfo *)0x0);
            if ((__this_02 == (MessageManager_o *)0x0) ||
               (pSVar6 = MessageManager__GetMessageByPhraseName(__this_02,pSVar6,(MethodInfo *)0x0),
               pUVar5 == (UnityEngine_UI_Text_o *)0x0)) goto LAB_00e7da9c;
            (*(pUVar5->klass->vtable)._75_set_text.methodPtr)
                      (pUVar5,pSVar6,(pUVar5->klass->vtable)._75_set_text.method);
            pUVar7 = (pPVar9->fields).toogle;
            if (pUVar7 == (UnityEngine_UI_Toggle_o *)0x0) goto LAB_00e7da9c;
            UnityEngine_UI_Selectable__set_interactable
                      ((UnityEngine_UI_Selectable_o *)pUVar7,true,(MethodInfo *)0x0);
            pUVar7 = (pPVar9->fields).toogle;
            if (pUVar7 == (UnityEngine_UI_Toggle_o *)0x0) goto LAB_00e7da9c;
            UnityEngine_UI_Toggle__set_isOn(pUVar7,true,(MethodInfo *)0x0);
            pUVar8 = (pPVar9->fields).toggleBack;
            if (pUVar8 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e7da9c;
            (*(pUVar8->klass->vtable)._23_set_color.methodPtr)
                      (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pUVar8,
                       (pUVar8->klass->vtable)._23_set_color.method);
          }
          uVar1 = (uint)pPVar10->max_length;
          uVar11 = uVar11 + 1;
        } while ((int)uVar11 < (int)uVar1);
      }
      (__this->fields)._isInit = false;
    }
    return;
  }
LAB_00e7da9c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LegendMenu$$OnStartGameClick  @ VA 0xE7DAA4 (file offset 0xE79AA4)
// il2cpp signature: void LegendMenu__OnStartGameClick (LegendMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu__OnStartGameClick(LegendMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  UnityEngine_GameObject_o *pUVar3;
  LoadingMenu_o *__this_00;
  Il2CppObject *pIVar4;
  GameManager_o *__this_01;
  System_String_o *pSVar5;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  MethodInfo *method_01;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  long lVar6;
  UnityEngine_UI_Toggle_o *pUVar7;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar8;
  PerkInfo_o *pPVar9;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_02;
  PerkInfo_array *pPVar10;
  uint uVar11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_01;
  System_Enum_c *pSStack_80;
  void *pvStack_78;
  undefined4 uStack_70;
  
  if ((bRam000000000205a482 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd0f8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4776);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12282);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13421);
    bRam000000000205a482 = 1;
  }
  pUVar3 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
    __this_00 = (__this->fields).Loading;
    if ((__this_00 != (LoadingMenu_o *)0x0) &&
       (pUVar3 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
      method_00 = extraout_x1;
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_00;
      }
      if (cRam000000000205a0ca == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
        cRam000000000205a0ca = '\x01';
        method_00 = extraout_x1_01;
      }
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_02;
      }
      if ((ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8) != (ProgressManager_o *)0x0)
      {
        ProgressManager__Init
                  ((ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8),method_00);
        pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar4 != (Il2CppObject *)0x0) && (pIVar4[4].klass != (Il2CppClass *)0x0)) {
          InventoryManager__Clear((InventoryManager_o *)pIVar4[4].klass,(MethodInfo *)0x0);
          pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar4 != (Il2CppObject *)0x0) &&
             ((HintManager_o *)pIVar4[7].monitor != (HintManager_o *)0x0)) {
            HintManager__Init((HintManager_o *)pIVar4[7].monitor,(MethodInfo *)0x0);
            pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar4 != (Il2CppObject *)0x0) && (pIVar4[8].klass != (Il2CppClass *)0x0)) {
              TargetManager__Init((TargetManager_o *)pIVar4[8].klass,method_01);
              __this_01 = (GameManager_o *)
                          Singleton<object>__get_Instance
                                    (_Method_Singleton<GameManager>_get_Instance__);
              if (__this_01 != (GameManager_o *)0x0) {
                GameManager__StopMenuRewarded(__this_01,(MethodInfo *)0x0);
                pPVar10 = (__this->fields).perkList;
                if (pPVar10 != (PerkInfo_array *)0x0) {
                  uVar1 = (uint)pPVar10->max_length;
                  if (0 < (int)uVar1) {
                    uVar11 = 0;
                    do {
                      if (uVar1 <= uVar11) {
                    /* WARNING: Subroutine does not return */
                        il2cpp_codegen_raise_index_out_of_range_exception();
                      }
                      pPVar9 = pPVar10->m_Items[(int)uVar11];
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
                      if (((**(long **)(_DAT_01eddb00 + 0xb8) == 0) || (pPVar9 == (PerkInfo_o *)0x0)
                          ) || (pUVar7 = (pPVar9->fields).toogle,
                               pUVar7 == (UnityEngine_UI_Toggle_o *)0x0)) goto LAB_00e7df48;
                      if ((pUVar7->fields).m_IsOn != false) {
                        pSVar8 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                                  (**(long **)(_DAT_01eddb00 + 0xb8) + 0x30);
                        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        if (cRam000000000205a0ca == '\0') {
                          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
                          cRam000000000205a0ca = '\x01';
                        }
                        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
                            (lVar6 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar6 == 0
                            )) || (pSVar8 == (System_Collections_Generic_Dictionary_TKey__TValue__o
                                              *)0x0)) goto LAB_00e7df48;
                        iVar2 = (pPVar9->fields).perkType;
                        __this_02 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                                     (lVar6 + 0x28);
                        pSStack_80 = (System_Enum_c *)CONCAT44(pSStack_80._4_4_,iVar2);
                        key.monitor = &stack0xffffffffffffff9c;
                        key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                    &stack0xffffffffffffff80;
                        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                                  (pSVar8,key,
                                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__
                                  );
                        if (__this_02 ==
                            (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)
                        goto LAB_00e7df48;
                        pSStack_80 = (System_Enum_c *)CONCAT44(pSStack_80._4_4_,iVar2);
                        key_00.monitor = &stack0xffffffffffffff9c;
                        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                       &stack0xffffffffffffff80;
                        value.monitor = in_x4;
                        value.klass = 
                        _Method_System_Collections_Generic_Dictionary<PerkType,_int>_Add__;
                        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                                  (__this_02,key_00,value,in_x5);
                      }
                      uVar1 = (uint)pPVar10->max_length;
                      uVar11 = uVar11 + 1;
                    } while ((int)uVar11 < (int)uVar1);
                  }
                  pSVar8 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                           il2cpp_codegen_object_new(_DAT_01ed6b68);
                  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                            (pSVar8,
                             _Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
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
                    uStack_70 = *(undefined4 *)
                                 (**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
                    pSStack_80 = _DAT_01edd0f8;
                    pvStack_78 = (void *)0xffffffffffffffff;
                    pSVar5 = System_Enum__ToString
                                       ((System_Enum_o *)&stack0xffffffffffffff80,(MethodInfo *)0x0)
                    ;
                    if (pSVar8 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
                      key_01.monitor = pSVar5;
                      key_01.klass = _StringLiteral_12282;
                      value_00.monitor = in_x4;
                      value_00.klass =
                           _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
                      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                                (pSVar8,key_01,value_00,in_x5);
                      if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (cRam000000000205a4fc == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
                        cRam000000000205a4fc = '\x01';
                      }
                      if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      key_02.monitor = *(void **)(*(long *)(_DAT_01edf250 + 0xb8) + 0x28);
                      key_02.klass = _StringLiteral_13421;
                      value_01.monitor = in_x4;
                      value_01.klass =
                           _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
                      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                                (pSVar8,key_02,value_01,in_x5);
                      UnityEngine_Analytics_Analytics__CustomEvent
                                (_StringLiteral_4776,
                                 (System_Collections_Generic_IDictionary_string__object__o *)pSVar8,
                                 (MethodInfo *)0x0);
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
LAB_00e7df48:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LegendMenu$$OnPerkToggleChanged  @ VA 0xE7DF50 (file offset 0xE79F50)
// il2cpp signature: void LegendMenu__OnPerkToggleChanged (LegendMenu_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu__OnPerkToggleChanged(LegendMenu_o *__this,bool value,MethodInfo *method)

{
  MenuAudio_o *__this_00;
  
  if ((__this->fields)._isInit != false) {
    return;
  }
  __this_00 = (__this->fields).MenuAudio;
  if (__this_00 != (MenuAudio_o *)0x0) {
    MenuAudio__MenuSmallButtonSound(__this_00,(MethodInfo *)(ulong)value);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LegendMenu$$.ctor  @ VA 0xE7DF70 (file offset 0xE79F70)
// il2cpp signature: void LegendMenu___ctor (LegendMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LegendMenu___ctor(LegendMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


