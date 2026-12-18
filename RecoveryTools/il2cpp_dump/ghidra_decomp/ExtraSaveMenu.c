// Ghidra 11.4.2 decompilation of IL2CPP class ExtraSaveMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ExtraSaveMenu$$Start  @ VA 0xE78AB0 (file offset 0xE74AB0)
// il2cpp signature: void ExtraSaveMenu__Start (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__Start(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a454 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a454 = 1;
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
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraSaveMenu$$OnYesClick  @ VA 0xE78B98 (file offset 0xE74B98)
// il2cpp signature: void ExtraSaveMenu__OnYesClick (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnYesClick(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  long *plVar3;
  
  if ((bRam000000000205a455 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7862);
    bRam000000000205a455 = 1;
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
      ExtraSaveMenu__OnAddExtraSave(__this,method);
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      plVar3 = (long *)pIVar1[2].monitor;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (plVar3 != (long *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00e78ccc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(*plVar3 + 0x1b8))
                  (plVar3,*(undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb8),
                   _StringLiteral_7862,*(undefined8 *)(*plVar3 + 0x1c0));
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraSaveMenu$$OnAddExtraSave  @ VA 0xE78CD4 (file offset 0xE74CD4)
// il2cpp signature: void ExtraSaveMenu__OnAddExtraSave (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnAddExtraSave(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a459 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a459 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar1 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar1 != 0)) {
    *(int *)(lVar1 + 0x14) = *(int *)(lVar1 + 0x14) + 1;
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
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
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar1 != 0) && (__this_01 != (EventManager_o *)0x0)) {
        uStack_24 = 1;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass =
             (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (__this_01,*(System_String_o **)(lVar1 + 0xa0),eventParam,in_x4);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraSaveMenu$$OnNoClick  @ VA 0xE78E6C (file offset 0xE74E6C)
// il2cpp signature: void ExtraSaveMenu__OnNoClick (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnNoClick(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a456 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a456 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,true,in_x2);
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      UnityEngine_Time__set_timeScale(1.0,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraSaveMenu$$OnApplicationQuit  @ VA 0xE78EF0 (file offset 0xE74EF0)
// il2cpp signature: void ExtraSaveMenu__OnApplicationQuit (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnApplicationQuit(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== ExtraSaveMenu$$OnEnable  @ VA 0xE78EFC (file offset 0xE74EFC)
// il2cpp signature: void ExtraSaveMenu__OnEnable (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnEnable(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  System_Action_o *pSVar2;
  long lVar3;
  UnityEngine_UI_Image_o *__this_00;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a457 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnAddExtraSave__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnConnectionError__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a457 = 1;
  }
  pUVar1 = (__this->fields).question;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).connectionError;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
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
          (lVar3 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar3 != 0)) &&
         (__this_00 != (UnityEngine_UI_Image_o *)0x0)) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)__this_00,*(char *)(lVar3 + 0x18) == '\0',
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
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
          pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb8);
          pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
          System_Action___ctor();
          if (pEVar4 != (EventManager_o *)0x0) {
            EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
            if (cRam000000000205a0cb == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
              cRam000000000205a0cb = '\x01';
            }
            if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
            if (lVar3 != 0) {
              pSVar5 = *(System_String_o **)(lVar3 + 0xd0);
              pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
              pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
              System_Action___ctor();
              if (pEVar4 != (EventManager_o *)0x0) {
                EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                return;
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



// ===== ExtraSaveMenu$$OnDisable  @ VA 0xE79180 (file offset 0xE75180)
// il2cpp signature: void ExtraSaveMenu__OnDisable (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnDisable(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a458 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnAddExtraSave__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraSaveMenu_OnConnectionError__);
    bRam000000000205a458 = 1;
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
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb8);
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



// ===== ExtraSaveMenu$$OnConnectionError  @ VA 0xE79370 (file offset 0xE75370)
// il2cpp signature: void ExtraSaveMenu__OnConnectionError (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu__OnConnectionError(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = ExtraSaveMenu__ShowError(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== ExtraSaveMenu$$ShowError  @ VA 0xE79390 (file offset 0xE75390)
// il2cpp signature: System_Collections_IEnumerator_o* ExtraSaveMenu__ShowError (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ExtraSaveMenu__ShowError(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a45a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ExtraSaveMenu_<ShowError>d__14_TypeInfo);
    bRam000000000205a45a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ExtraSaveMenu_<ShowError>d__14_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ExtraSaveMenu.<ShowError>d__14$$.ctor  @ VA 0xE793F0 (file offset 0xE753F0)
// il2cpp signature: void ExtraSaveMenu__ShowError_d__14___ctor (ExtraSaveMenu__ShowError_d__14_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu_<ShowError>d__14___ctor
               (ExtraSaveMenu__ShowError_d__14_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ExtraSaveMenu$$.ctor  @ VA 0xE79418 (file offset 0xE75418)
// il2cpp signature: void ExtraSaveMenu___ctor (ExtraSaveMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu___ctor(ExtraSaveMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ExtraSaveMenu.<ShowError>d__14$$System.IDisposable.Dispose  @ VA 0xE79420 (file offset 0xE75420)
// il2cpp signature: void ExtraSaveMenu__ShowError_d__14__System_IDisposable_Dispose (ExtraSaveMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu_<ShowError>d__14__System_IDisposable_Dispose
               (ExtraSaveMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return;
}



// ===== ExtraSaveMenu.<ShowError>d__14$$MoveNext  @ VA 0xE79424 (file offset 0xE75424)
// il2cpp signature: bool ExtraSaveMenu__ShowError_d__14__MoveNext (ExtraSaveMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ExtraSaveMenu_<ShowError>d__14__MoveNext
               (ExtraSaveMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  ExtraSaveMenu_o *pEVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a45b & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata
                       (&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a45b = 1;
  }
  __this_00 = auVar3._0_8_;
  iVar1 = (__this->fields).__1__state;
  pEVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pEVar2 == (ExtraSaveMenu_o *)0x0) ||
       (__this_00 = (pEVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    {
LAB_00e794f0:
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
    if ((pEVar2 == (ExtraSaveMenu_o *)0x0) ||
       (__this_00 = (pEVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e794f0;
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== ExtraSaveMenu.<ShowError>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE794F4 (file offset 0xE754F4)
// il2cpp signature: Il2CppObject* ExtraSaveMenu__ShowError_d__14__System_Collections_Generic_IEnumerator_System_Object__get_Current (ExtraSaveMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraSaveMenu_<ShowError>d__14__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ExtraSaveMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ExtraSaveMenu.<ShowError>d__14$$System.Collections.IEnumerator.Reset  @ VA 0xE794FC (file offset 0xE754FC)
// il2cpp signature: void ExtraSaveMenu__ShowError_d__14__System_Collections_IEnumerator_Reset (ExtraSaveMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraSaveMenu_<ShowError>d__14__System_Collections_IEnumerator_Reset
               (ExtraSaveMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_ExtraSaveMenu_<ShowError>d__14_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ExtraSaveMenu.<ShowError>d__14$$System.Collections.IEnumerator.get_Current  @ VA 0xE79534 (file offset 0xE75534)
// il2cpp signature: Il2CppObject* ExtraSaveMenu__ShowError_d__14__System_Collections_IEnumerator_get_Current (ExtraSaveMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraSaveMenu_<ShowError>d__14__System_Collections_IEnumerator_get_Current
          (ExtraSaveMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


