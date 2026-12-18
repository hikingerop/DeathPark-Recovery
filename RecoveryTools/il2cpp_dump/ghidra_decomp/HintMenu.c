// Ghidra 11.4.2 decompilation of IL2CPP class HintMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HintMenu$$Start  @ VA 0xE7C85C (file offset 0xE7885C)
// il2cpp signature: void HintMenu__Start (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__Start(HintMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a478 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnResumeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a478 = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).yes;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).no;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
          pUVar2 = (__this->fields).resume;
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
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnYesClick  @ VA 0xE7C994 (file offset 0xE78994)
// il2cpp signature: void HintMenu__OnYesClick (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnYesClick(HintMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  long *plVar3;
  
  if ((bRam000000000205a479 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7860);
    bRam000000000205a479 = 1;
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
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar2 != 0)) {
    if (*(char *)(lVar2 + 0x18) != '\0') {
      HintMenu__OnShowHint(__this,method);
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      plVar3 = (long *)pIVar1[2].monitor;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar2 != 0) && (plVar3 != (long *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00e7cac8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(*plVar3 + 0x1b8))
                  (plVar3,*(undefined8 *)(lVar2 + 200),_StringLiteral_7860,
                   *(undefined8 *)(*plVar3 + 0x1c0));
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnShowHint  @ VA 0xE7CAD0 (file offset 0xE78AD0)
// il2cpp signature: void HintMenu__OnShowHint (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnShowHint(HintMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  Il2CppObject *pIVar1;
  Hint_o *pHVar2;
  System_String_o *pSVar3;
  HintInfo_o *pHVar4;
  UnityEngine_UI_Text_o *pUVar5;
  
  if ((bRam000000000205a47e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a47e = 1;
  }
  __this_00 = (__this->fields).question;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
      pHVar2 = HintManager__NextHint((HintManager_o *)pIVar1[7].monitor,(MethodInfo *)0x0);
      pUVar5 = (__this->fields).hintText;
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
      if ((((pHVar2 != (Hint_o *)0x0) &&
           (pHVar4 = (pHVar2->fields).hintInfo, pHVar4 != (HintInfo_o *)0x0)) &&
          ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0))
         && (pSVar3 = MessageManager__GetMessageByPhraseName
                                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
                                 (pHVar4->fields).hintLocalisation,(MethodInfo *)0x0),
            pUVar5 != (UnityEngine_UI_Text_o *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00e7cbe4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (*(pUVar5->klass->vtable)._75_set_text.methodPtr)
                  (pUVar5,pSVar3,(pUVar5->klass->vtable)._75_set_text.method);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnNoClick  @ VA 0xE7CBEC (file offset 0xE78BEC)
// il2cpp signature: void HintMenu__OnNoClick (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnNoClick(HintMenu_o *__this,MethodInfo *method)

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
  
  if ((bRam000000000205a47a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a47a = 1;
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
              (__this_00,*(System_String_o **)(lVar1 + 0x98),eventParam,in_x4);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnResumeClick  @ VA 0xE7CCE0 (file offset 0xE78CE0)
// il2cpp signature: void HintMenu__OnResumeClick (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnResumeClick(HintMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  undefined1 auStack_38 [8];
  
  if ((bRam000000000205a47b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a47b = 1;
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
    auStack_38[0] = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_38;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(lVar1 + 0x98),eventParam,in_x4);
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
      auStack_38[4] = 0;
      eventParam_00.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam_00.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_38 + 4);
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                 *(System_String_o **)(lVar1 + 0xe0),eventParam_00,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnApplicationQuit  @ VA 0xE7CE44 (file offset 0xE78E44)
// il2cpp signature: void HintMenu__OnApplicationQuit (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnApplicationQuit(HintMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== HintMenu$$OnEnable  @ VA 0xE7CE50 (file offset 0xE78E50)
// il2cpp signature: void HintMenu__OnEnable (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnEnable(HintMenu_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Action_o *pSVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar4;
  UnityEngine_UI_Image_o *__this_00;
  EventManager_o *pEVar5;
  System_String_o *pSVar6;
  
  if ((bRam000000000205a47c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnConnectionError__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnShowHint__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a47c = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
    if (*(char *)(lVar4 + 0x27) != '\0') {
      HintMenu__OnShowHint(__this,method);
      return;
    }
    pUVar1 = (__this->fields).hintText;
    if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar1->klass->vtable)._75_set_text.methodPtr)
                (pUVar1,**(undefined8 **)(lRam00000000020673c8 + 0xb8),
                 (pUVar1->klass->vtable)._75_set_text.method);
      pUVar2 = (__this->fields).question;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        pUVar2 = (__this->fields).connectionError;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          __this_00 = (__this->fields).video;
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
          if (((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
              (lVar4 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar4 != 0))
             && (__this_00 != (UnityEngine_UI_Image_o *)0x0)) {
            UnityEngine_Behaviour__set_enabled
                      ((UnityEngine_Behaviour_o *)__this_00,*(char *)(lVar4 + 0x18) == '\0',
                       (MethodInfo *)0x0);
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
            pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
            }
            lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
            if (lVar4 != 0) {
              pSVar6 = *(System_String_o **)(lVar4 + 200);
              pSVar3 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
              System_Action___ctor();
              if (pEVar5 != (EventManager_o *)0x0) {
                EventManager__StartListening(pEVar5,pSVar6,pSVar3,(MethodInfo *)0x0);
                if (cRam000000000205a0cb == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                  cRam000000000205a0cb = '\x01';
                }
                if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                if (lVar4 != 0) {
                  pSVar6 = *(System_String_o **)(lVar4 + 0xd0);
                  pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                  pSVar3 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                  System_Action___ctor();
                  if (pEVar5 != (EventManager_o *)0x0) {
                    EventManager__StartListening(pEVar5,pSVar6,pSVar3,(MethodInfo *)0x0);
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnDisable  @ VA 0xE7D190 (file offset 0xE79190)
// il2cpp signature: void HintMenu__OnDisable (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnDisable(HintMenu_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a47d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnConnectionError__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintMenu_OnShowHint__);
    bRam000000000205a47d = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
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
  pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar2 != 0) {
    pSVar4 = *(System_String_o **)(lVar2 + 200);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StopListening(pEVar3,pSVar4,pSVar1,(MethodInfo *)0x0);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0xd0);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar3,pSVar4,pSVar1,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintMenu$$OnConnectionError  @ VA 0xE7D380 (file offset 0xE79380)
// il2cpp signature: void HintMenu__OnConnectionError (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu__OnConnectionError(HintMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = HintMenu__ShowError(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== HintMenu$$ShowError  @ VA 0xE7D3A0 (file offset 0xE793A0)
// il2cpp signature: System_Collections_IEnumerator_o* HintMenu__ShowError (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * HintMenu__ShowError(HintMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a47f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HintMenu_<ShowError>d__20_TypeInfo);
    bRam000000000205a47f = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_HintMenu_<ShowError>d__20_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HintMenu.<ShowError>d__20$$.ctor  @ VA 0xE7D400 (file offset 0xE79400)
// il2cpp signature: void HintMenu__ShowError_d__20___ctor (HintMenu__ShowError_d__20_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu_<ShowError>d__20___ctor
               (HintMenu__ShowError_d__20_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HintMenu$$.ctor  @ VA 0xE7D428 (file offset 0xE79428)
// il2cpp signature: void HintMenu___ctor (HintMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu___ctor(HintMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HintMenu.<ShowError>d__20$$System.IDisposable.Dispose  @ VA 0xE7D430 (file offset 0xE79430)
// il2cpp signature: void HintMenu__ShowError_d__20__System_IDisposable_Dispose (HintMenu__ShowError_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu_<ShowError>d__20__System_IDisposable_Dispose
               (HintMenu__ShowError_d__20_o *__this,MethodInfo *method)

{
  return;
}



// ===== HintMenu.<ShowError>d__20$$MoveNext  @ VA 0xE7D434 (file offset 0xE79434)
// il2cpp signature: bool HintMenu__ShowError_d__20__MoveNext (HintMenu__ShowError_d__20_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HintMenu_<ShowError>d__20__MoveNext(HintMenu__ShowError_d__20_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  HintMenu_o *pHVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a480 & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata
                       (&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a480 = 1;
  }
  __this_00 = auVar3._0_8_;
  iVar1 = (__this->fields).__1__state;
  pHVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pHVar2 == (HintMenu_o *)0x0) ||
       (__this_00 = (pHVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    {
LAB_00e7d500:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00,auVar3._8_8_);
    }
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_01,3.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if ((pHVar2 == (HintMenu_o *)0x0) ||
       (__this_00 = (pHVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e7d500;
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== HintMenu.<ShowError>d__20$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7D504 (file offset 0xE79504)
// il2cpp signature: Il2CppObject* HintMenu__ShowError_d__20__System_Collections_Generic_IEnumerator_System_Object__get_Current (HintMenu__ShowError_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HintMenu_<ShowError>d__20__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HintMenu__ShowError_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HintMenu.<ShowError>d__20$$System.Collections.IEnumerator.Reset  @ VA 0xE7D50C (file offset 0xE7950C)
// il2cpp signature: void HintMenu__ShowError_d__20__System_Collections_IEnumerator_Reset (HintMenu__ShowError_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintMenu_<ShowError>d__20__System_Collections_IEnumerator_Reset
               (HintMenu__ShowError_d__20_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HintMenu_<ShowError>d__20_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HintMenu.<ShowError>d__20$$System.Collections.IEnumerator.get_Current  @ VA 0xE7D544 (file offset 0xE79544)
// il2cpp signature: Il2CppObject* HintMenu__ShowError_d__20__System_Collections_IEnumerator_get_Current (HintMenu__ShowError_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HintMenu_<ShowError>d__20__System_Collections_IEnumerator_get_Current
          (HintMenu__ShowError_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


