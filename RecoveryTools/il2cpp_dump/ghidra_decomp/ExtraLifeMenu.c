// Ghidra 11.4.2 decompilation of IL2CPP class ExtraLifeMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ExtraLifeMenu$$Start  @ VA 0xE77CC8 (file offset 0xE73CC8)
// il2cpp signature: void ExtraLifeMenu__Start (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__Start(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a44b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a44b = 1;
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



// ===== ExtraLifeMenu$$OnYesClick  @ VA 0xE77DB0 (file offset 0xE73DB0)
// il2cpp signature: void ExtraLifeMenu__OnYesClick (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnYesClick(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  System_Threading_CancellationTokenSource_c *pSVar2;
  long lVar3;
  long *plVar4;
  
  if ((bRam000000000205a44c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7861);
    bRam000000000205a44c = 1;
    method = extraout_x1;
  }
  if (*(int *)((long)&_SettingsManager_TypeInfo[2].fields.video + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)((long)&_SettingsManager_TypeInfo[2].fields.video + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  pSVar2 = (_SettingsManager_TypeInfo[2].fields.super.m_CancellationTokenSource)->klass;
  if ((pSVar2 != (System_Threading_CancellationTokenSource_c *)0x0) &&
     (lVar3 = *(long *)&(pSVar2->_1).this_arg.bits, lVar3 != 0)) {
    if (*(char *)(lVar3 + 0x18) != '\0') {
      routine = ExtraLifeMenu__OnAddExtraLifeCoroutine(_SettingsManager_TypeInfo,method);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      plVar4 = (long *)pIVar1[2].monitor;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (plVar4 != (long *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00e77ef0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(*plVar4 + 0x1b8))
                  (plVar4,*(undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb0),
                   _StringLiteral_7861,*(undefined8 *)(*plVar4 + 0x1c0));
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraLifeMenu$$OnAddExtraLife  @ VA 0xE77EF8 (file offset 0xE73EF8)
// il2cpp signature: void ExtraLifeMenu__OnAddExtraLife (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnAddExtraLife(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = ExtraLifeMenu__OnAddExtraLifeCoroutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== ExtraLifeMenu$$OnNoClick  @ VA 0xE77F18 (file offset 0xE73F18)
// il2cpp signature: void ExtraLifeMenu__OnNoClick (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnNoClick(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a44d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a44d = 1;
    method = extraout_x1;
  }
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
  if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
      (GeneralProgressManager_o *)0x0) {
    GeneralProgressManager__AddOpenedEnding
              ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),7,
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
    __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar2 != 0) && (__this_00 != (EventManager_o *)0x0)) {
      uStack_24 = 0;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_00,*(System_String_o **)(lVar2 + 0xa8),eventParam,in_x4);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if ((lVar2 != 0) &&
         ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
        EventManager__SendEvent
                  ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                   *(System_String_o **)(lVar2 + 0x78),(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar1 != (Il2CppObject *)0x0) &&
           ((LevelManager_o *)pIVar1[5].monitor != (LevelManager_o *)0x0)) {
          LevelManager__StartFinalScene((LevelManager_o *)pIVar1[5].monitor,(MethodInfo *)0x0);
          pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar1 != (Il2CppObject *)0x0) &&
             ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
            PlayerManager__Remove((PlayerManager_o *)pIVar1[3].monitor,method_00);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtraLifeMenu$$OnApplicationQuit  @ VA 0xE78124 (file offset 0xE74124)
// il2cpp signature: void ExtraLifeMenu__OnApplicationQuit (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnApplicationQuit(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== ExtraLifeMenu$$OnEnable  @ VA 0xE78130 (file offset 0xE74130)
// il2cpp signature: void ExtraLifeMenu__OnEnable (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnEnable(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  System_Action_o *pSVar2;
  long lVar3;
  UnityEngine_UI_Image_o *__this_00;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a44e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnAddExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnConnectionError__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a44e = 1;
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
          pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb0);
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



// ===== ExtraLifeMenu$$OnDisable  @ VA 0xE783B4 (file offset 0xE743B4)
// il2cpp signature: void ExtraLifeMenu__OnDisable (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnDisable(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a44f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnAddExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ExtraLifeMenu_OnConnectionError__);
    bRam000000000205a44f = 1;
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
    pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb0);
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



// ===== ExtraLifeMenu$$OnAddExtraLifeCoroutine  @ VA 0xE785A4 (file offset 0xE745A4)
// il2cpp signature: System_Collections_IEnumerator_o* ExtraLifeMenu__OnAddExtraLifeCoroutine (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ExtraLifeMenu__OnAddExtraLifeCoroutine(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a450 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13_TypeInfo);
    bRam000000000205a450 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$.ctor  @ VA 0xE785FC (file offset 0xE745FC)
// il2cpp signature: void ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13___ctor (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13___ctor
               (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ExtraLifeMenu$$OnConnectionError  @ VA 0xE78624 (file offset 0xE74624)
// il2cpp signature: void ExtraLifeMenu__OnConnectionError (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu__OnConnectionError(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = ExtraLifeMenu__ShowError(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== ExtraLifeMenu$$ShowError  @ VA 0xE78644 (file offset 0xE74644)
// il2cpp signature: System_Collections_IEnumerator_o* ExtraLifeMenu__ShowError (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ExtraLifeMenu__ShowError(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a451 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ExtraLifeMenu_<ShowError>d__15_TypeInfo);
    bRam000000000205a451 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ExtraLifeMenu_<ShowError>d__15_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ExtraLifeMenu.<ShowError>d__15$$.ctor  @ VA 0xE786A4 (file offset 0xE746A4)
// il2cpp signature: void ExtraLifeMenu__ShowError_d__15___ctor (ExtraLifeMenu__ShowError_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<ShowError>d__15___ctor
               (ExtraLifeMenu__ShowError_d__15_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ExtraLifeMenu$$.ctor  @ VA 0xE786CC (file offset 0xE746CC)
// il2cpp signature: void ExtraLifeMenu___ctor (ExtraLifeMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu___ctor(ExtraLifeMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$System.IDisposable.Dispose  @ VA 0xE786D4 (file offset 0xE746D4)
// il2cpp signature: void ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13__System_IDisposable_Dispose (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13__System_IDisposable_Dispose
               (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$MoveNext  @ VA 0xE786D8 (file offset 0xE746D8)
// il2cpp signature: bool ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13__MoveNext (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13__MoveNext
               (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  Player_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo_F25B98 *in_x4;
  long lVar3;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_34;
  
  if ((bRam000000000205a452 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a452 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_01,0.1,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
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
    lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar3 != 0) && (__this_02 != (EventManager_o *)0x0)) {
      uStack_34 = 0;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_02,*(System_String_o **)(lVar3 + 0xa8),eventParam,in_x4);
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
      if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
         (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
        *(undefined1 *)(lVar3 + 0x26) = 1;
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((pIVar2[3].monitor != (void *)0x0 &&
            (__this_00 = *(Player_o **)((long)pIVar2[3].monitor + 0x18),
            __this_00 != (Player_o *)0x0)))) {
          Player__Die(__this_00,(MethodInfo *)0x0);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
          if ((lVar3 != 0) &&
             ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
            EventManager__SendEvent
                      ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                       *(System_String_o **)(lVar3 + 0x20),(MethodInfo *)0x0);
            goto LAB_00e7892c;
          }
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e7892c:
  return iVar1 == 0;
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7894C (file offset 0xE7494C)
// il2cpp signature: Il2CppObject* ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE78954 (file offset 0xE74954)
// il2cpp signature: void ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13__System_Collections_IEnumerator_Reset (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13__System_Collections_IEnumerator_Reset
               (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ExtraLifeMenu.<OnAddExtraLifeCoroutine>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE7898C (file offset 0xE7498C)
// il2cpp signature: Il2CppObject* ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13__System_Collections_IEnumerator_get_Current (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraLifeMenu_<OnAddExtraLifeCoroutine>d__13__System_Collections_IEnumerator_get_Current
          (ExtraLifeMenu__OnAddExtraLifeCoroutine_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ExtraLifeMenu.<ShowError>d__15$$System.IDisposable.Dispose  @ VA 0xE78994 (file offset 0xE74994)
// il2cpp signature: void ExtraLifeMenu__ShowError_d__15__System_IDisposable_Dispose (ExtraLifeMenu__ShowError_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<ShowError>d__15__System_IDisposable_Dispose
               (ExtraLifeMenu__ShowError_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== ExtraLifeMenu.<ShowError>d__15$$MoveNext  @ VA 0xE78998 (file offset 0xE74998)
// il2cpp signature: bool ExtraLifeMenu__ShowError_d__15__MoveNext (ExtraLifeMenu__ShowError_d__15_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ExtraLifeMenu_<ShowError>d__15__MoveNext
               (ExtraLifeMenu__ShowError_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  ExtraLifeMenu_o *pEVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a453 & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata
                       (&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a453 = 1;
  }
  __this_00 = auVar3._0_8_;
  iVar1 = (__this->fields).__1__state;
  pEVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pEVar2 == (ExtraLifeMenu_o *)0x0) ||
       (__this_00 = (pEVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    {
LAB_00e78a64:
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
    if ((pEVar2 == (ExtraLifeMenu_o *)0x0) ||
       (__this_00 = (pEVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e78a64;
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== ExtraLifeMenu.<ShowError>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE78A68 (file offset 0xE74A68)
// il2cpp signature: Il2CppObject* ExtraLifeMenu__ShowError_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (ExtraLifeMenu__ShowError_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraLifeMenu_<ShowError>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ExtraLifeMenu__ShowError_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ExtraLifeMenu.<ShowError>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE78A70 (file offset 0xE74A70)
// il2cpp signature: void ExtraLifeMenu__ShowError_d__15__System_Collections_IEnumerator_Reset (ExtraLifeMenu__ShowError_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtraLifeMenu_<ShowError>d__15__System_Collections_IEnumerator_Reset
               (ExtraLifeMenu__ShowError_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_ExtraLifeMenu_<ShowError>d__15_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ExtraLifeMenu.<ShowError>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE78AA8 (file offset 0xE74AA8)
// il2cpp signature: Il2CppObject* ExtraLifeMenu__ShowError_d__15__System_Collections_IEnumerator_get_Current (ExtraLifeMenu__ShowError_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ExtraLifeMenu_<ShowError>d__15__System_Collections_IEnumerator_get_Current
          (ExtraLifeMenu__ShowError_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


