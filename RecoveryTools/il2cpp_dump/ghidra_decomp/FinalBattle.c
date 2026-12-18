// Ghidra 11.4.2 decompilation of IL2CPP class FinalBattle from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FinalBattle$$OnApplicationQuit  @ VA 0xE16990 (file offset 0xE12990)
// il2cpp signature: void FinalBattle__OnApplicationQuit (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__OnApplicationQuit(FinalBattle_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== FinalBattle$$OnEnable  @ VA 0xE1699C (file offset 0xE1299C)
// il2cpp signature: void FinalBattle__OnEnable (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__OnEnable(FinalBattle_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam0000000002059ffc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_StartFinalBattle__);
    bRam0000000002059ffc = 1;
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StartListening<InventoryCell>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x70);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar2,pSVar3,listener_00,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle$$OnDisable  @ VA 0xE16B8C (file offset 0xE12B8C)
// il2cpp signature: void FinalBattle__OnDisable (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__OnDisable(FinalBattle_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam0000000002059ffd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_StartFinalBattle__);
    bRam0000000002059ffd = 1;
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StopListening<InventoryCell>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x70);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar2,pSVar3,listener_00,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle$$StartFinalBattle  @ VA 0xE16D98 (file offset 0xE12D98)
// il2cpp signature: void FinalBattle__StartFinalBattle (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__StartFinalBattle(FinalBattle_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  long lVar4;
  
  if ((bRam0000000002059ffe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam0000000002059ffe = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
    bVar1 = EnemyManager__Off((EnemyManager_o *)pIVar2[4].monitor,(MethodInfo *)0x0);
    if (bVar1) {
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
      if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 0) {
        return;
      }
      __this_00 = (__this->fields).chain;
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
        if (bVar1) {
          return;
        }
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
          PlayerManager__SetActiveOnlyCamera
                    ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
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
          if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
             (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
            *(undefined1 *)(lVar4 + 0x25) = 1;
            routine = FinalBattle__SceneController(__this,method_00);
            pUVar3 = UnityEngine_MonoBehaviour__StartCoroutine
                               ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
            (__this->fields)._startScene = pUVar3;
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle$$SceneController  @ VA 0xE16F34 (file offset 0xE12F34)
// il2cpp signature: System_Collections_IEnumerator_o* FinalBattle__SceneController (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
FinalBattle__SceneController(FinalBattle_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a001 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FinalBattle_<SceneController>d__24_TypeInfo);
    bRam000000000205a001 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_FinalBattle_<SceneController>d__24_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== FinalBattle$$Start  @ VA 0xE16F94 (file offset 0xE12F94)
// il2cpp signature: void FinalBattle__Start (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__Start(FinalBattle_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  UnityEngine_Events_UnityEvent_o *__this_01;
  
  if ((bRam0000000002059fff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalBattle_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam0000000002059fff = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).skip;
    if (pUVar1 != (UnityEngine_UI_Button_o *)0x0) {
      __this_01 = (UnityEngine_Events_UnityEvent_o *)(pUVar1->fields).m_OnClick;
      call = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
      UnityEngine_Events_UnityAction___ctor();
      if (__this_01 != (UnityEngine_Events_UnityEvent_o *)0x0) {
        UnityEngine_Events_UnityEvent__AddListener(__this_01,call,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle$$OnAfterTakeItem  @ VA 0xE17088 (file offset 0xE13088)
// il2cpp signature: void FinalBattle__OnAfterTakeItem (FinalBattle_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__OnAfterTakeItem(FinalBattle_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  MethodInfo *method_00;
  
  if ((bRam000000000205a000 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8757);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15801);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3141);
    bRam000000000205a000 = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((item->fields).name,_StringLiteral_3141,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15801,(MethodInfo *)0x0);
    FinalBattle__StartFinalBattle(__this,method_00);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
      TargetManager__Done((TargetManager_o *)pIVar2[8].klass,_StringLiteral_8757,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle.<SceneController>d__24$$.ctor  @ VA 0xE17184 (file offset 0xE13184)
// il2cpp signature: void FinalBattle__SceneController_d__24___ctor (FinalBattle__SceneController_d__24_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SceneController>d__24___ctor
               (FinalBattle__SceneController_d__24_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== FinalBattle$$SpikesUp  @ VA 0xE171AC (file offset 0xE131AC)
// il2cpp signature: System_Collections_IEnumerator_o* FinalBattle__SpikesUp (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * FinalBattle__SpikesUp(FinalBattle_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a002 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FinalBattle_<SpikesUp>d__25_TypeInfo);
    bRam000000000205a002 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_FinalBattle_<SpikesUp>d__25_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== FinalBattle.<SpikesUp>d__25$$.ctor  @ VA 0xE1720C (file offset 0xE1320C)
// il2cpp signature: void FinalBattle__SpikesUp_d__25___ctor (FinalBattle__SpikesUp_d__25_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SpikesUp>d__25___ctor
               (FinalBattle__SpikesUp_d__25_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== FinalBattle$$CreateEnemy  @ VA 0xE17234 (file offset 0xE13234)
// il2cpp signature: void FinalBattle__CreateEnemy (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__CreateEnemy(FinalBattle_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Component_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Renderer_o *pUStack_28;
  
  if ((bRam000000000205a003 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a003 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
    EnemyManager__CreateForCutscene((EnemyManager_o *)pIVar1[4].monitor,4,5,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((pIVar1[4].monitor != (void *)0x0 &&
        (__this_00 = *(UnityEngine_Component_o **)((long)pIVar1[4].monitor + 0x18),
        __this_00 != (UnityEngine_Component_o *)0x0)))) {
      __this_01 = UnityEngine_Component__get_gameObject(__this_00,(MethodInfo *)0x0);
      (__this->fields)._enemy = __this_01;
      if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__GetComponentInChildren<__Il2CppFullySharedGenericType>
                  (__this_01,(MethodInfo_F2A240 *)&stack0xffffffffffffffd8);
        if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
          UnityEngine_Renderer__set_lightProbeUsage(pUStack_28,0,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle$$CutsceneStopped  @ VA 0xE17304 (file offset 0xE13304)
// il2cpp signature: void FinalBattle__CutsceneStopped (FinalBattle_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__CutsceneStopped
               (FinalBattle_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = FinalBattle__AfterCutscene(__this,(MethodInfo *)obj);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== FinalBattle$$AfterCutscene  @ VA 0xE17324 (file offset 0xE13324)
// il2cpp signature: System_Collections_IEnumerator_o* FinalBattle__AfterCutscene (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
FinalBattle__AfterCutscene(FinalBattle_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a004 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FinalBattle_<AfterCutscene>d__28_TypeInfo);
    bRam000000000205a004 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_FinalBattle_<AfterCutscene>d__28_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== FinalBattle.<AfterCutscene>d__28$$.ctor  @ VA 0xE17384 (file offset 0xE13384)
// il2cpp signature: void FinalBattle__AfterCutscene_d__28___ctor (FinalBattle__AfterCutscene_d__28_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<AfterCutscene>d__28___ctor
               (FinalBattle__AfterCutscene_d__28_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== FinalBattle$$OnSkipClick  @ VA 0xE173AC (file offset 0xE133AC)
// il2cpp signature: void FinalBattle__OnSkipClick (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle__OnSkipClick(FinalBattle_o *__this,MethodInfo *method)

{
  bool bVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar2;
  UnityEngine_Coroutine_o *routine;
  MethodInfo *method_00;
  UnityEngine_UI_Button_c *pUVar3;
  UnityEngine_Playables_PlayableDirector_o *__this_01;
  UnityEngine_Object_o *x;
  UnityEngine_UI_Selectable_o *__this_02;
  double value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Enemy_o *pEStack_28;
  
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
  if ((bRam000000000205a005 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Enemy>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_initialize_runtime_metadata
                          (&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a005 = 1;
  }
  __this_01 = (__this->fields).director;
  (__this->fields)._isSkip = true;
  if ((__this_01 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
     (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  UnityEngine_Playables_PlayableDirector__get_playableAsset
                            (__this_01,(MethodInfo *)0x0),
     __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
    pUVar3 = (UnityEngine_UI_Button_c *)(__this_00->_1).image;
    value = (double)(*(pUVar3->vtable)._7_OnDisable.methodPtr)
                              (__this_00,(pUVar3->vtable)._7_OnDisable.method);
    UnityEngine_Playables_PlayableDirector__set_time(__this_01,value,(MethodInfo *)0x0);
    routine = (__this->fields)._startScene;
    if (routine != (UnityEngine_Coroutine_o *)0x0) {
      UnityEngine_MonoBehaviour__StopCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    }
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this->fields).tentBright;
    if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      UnityEngine_GameObject__SetActive
                ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  (__this->fields).tentDark;
      if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        UnityEngine_GameObject__SetActive
                  ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
        __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    (__this->fields).projector;
        if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
          UnityEngine_GameObject__SetActive
                    ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
          x = (UnityEngine_Object_o *)(__this->fields)._enemy;
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          bVar1 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
          if (bVar1) {
            FinalBattle__CreateEnemy(__this,method_00);
          }
          pUVar2 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                   Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          __this_00 = pUVar2;
          if ((pUVar2 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
             (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          (__this->fields)._enemy,
             __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
            __this_02 = *(UnityEngine_UI_Selectable_o **)&(pUVar2->_1).this_arg.bits;
            UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                              ((UnityEngine_GameObject_o *)__this_00,
                               (MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
            __this_00 = UVar4.klass;
            if (__this_02 != (UnityEngine_UI_Selectable_o *)0x0) {
              PlayerManager__RotateOnClown
                        ((PlayerManager_o *)__this_02,pEStack_28,0.0,(MethodInfo *)0x0);
              __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          Singleton<object>__get_Instance
                                    (_Method_Singleton<GameManager>_get_Instance__);
              if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
                 (__this_00 = *(Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)
                               &(__this_00->_1).this_arg.bits,
                 __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
                PlayerManager__SetActiveOnlyCamera
                          ((PlayerManager_o *)__this_00,true,(MethodInfo *)0x0);
                __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                            (__this->fields).skip;
                if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
                   (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                UnityEngine_Component__get_gameObject
                                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
                   __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
                  UnityEngine_GameObject__SetActive
                            ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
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
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== FinalBattle$$.ctor  @ VA 0xE17558 (file offset 0xE13558)
// il2cpp signature: void FinalBattle___ctor (FinalBattle_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle___ctor(FinalBattle_o *__this,MethodInfo *method)

{
  (__this->fields).spikesDuration = 5.0;
  (__this->fields).spikesDistance = 2.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== FinalBattle.<AfterCutscene>d__28$$System.IDisposable.Dispose  @ VA 0xE1756C (file offset 0xE1356C)
// il2cpp signature: void FinalBattle__AfterCutscene_d__28__System_IDisposable_Dispose (FinalBattle__AfterCutscene_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<AfterCutscene>d__28__System_IDisposable_Dispose
               (FinalBattle__AfterCutscene_d__28_o *__this,MethodInfo *method)

{
  return;
}



// ===== FinalBattle.<AfterCutscene>d__28$$MoveNext  @ VA 0xE17570 (file offset 0xE13570)
// il2cpp signature: bool FinalBattle__AfterCutscene_d__28__MoveNext (FinalBattle__AfterCutscene_d__28_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FinalBattle_<AfterCutscene>d__28__MoveNext
               (FinalBattle__AfterCutscene_d__28_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *pUVar3;
  BattleController_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  FinalBattle_o *__this_02;
  Il2CppClass *__this_03;
  PlayerManager_o *__this_04;
  Enemy_o *pEStack_38;
  
  if ((bRam000000000205a006 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Enemy>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7519);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4549);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15759);
    bRam000000000205a006 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15759,(MethodInfo *)0x0);
    if (__this_02 == (FinalBattle_o *)0x0) goto LAB_00e177d0;
    if ((__this_02->fields)._isSkip == false) {
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         (pUVar3 = (__this_02->fields)._enemy, pUVar3 == (UnityEngine_GameObject_o *)0x0))
      goto LAB_00e177d0;
      __this_04 = (PlayerManager_o *)pIVar2[3].monitor;
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
      if (__this_04 == (PlayerManager_o *)0x0) goto LAB_00e177d0;
      PlayerManager__RotateOnClown(__this_04,pEStack_38,0.0,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e177d0;
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
    }
    pUVar3 = (__this_02->fields).blackScreen;
    if (pUVar3 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e177d0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_01,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (__this_02 != (FinalBattle_o *)0x0)) {
      __this_03 = pIVar2[5].klass;
      pUVar3 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
      if (__this_03 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_03,_StringLiteral_7519,pUVar3,false,
                           (MethodInfo *)0x0);
        pUVar3 = (__this_02->fields).projector;
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
          pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar2 != (Il2CppObject *)0x0) &&
             ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
            EnemyManager__Remove((EnemyManager_o *)pIVar2[4].monitor,(MethodInfo *)0x0);
            pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar2 != (Il2CppObject *)0x0) &&
               ((MusicManager_o *)pIVar2[6].monitor != (MusicManager_o *)0x0)) {
              MusicManager__Play((MusicManager_o *)pIVar2[6].monitor,_StringLiteral_4549,false,
                                 (MethodInfo *)0x0);
              __this_00 = (__this_02->fields).battleController;
              if (__this_00 != (BattleController_o *)0x0) {
                BattleController__StartBattle(__this_00,method_00);
                (__this_02->fields)._isSkip = false;
                goto LAB_00e177b4;
              }
            }
          }
        }
      }
    }
    goto LAB_00e177d0;
  }
LAB_00e177b4:
  return iVar1 == 0;
}



// ===== FinalBattle.<AfterCutscene>d__28$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE177D4 (file offset 0xE137D4)
// il2cpp signature: Il2CppObject* FinalBattle__AfterCutscene_d__28__System_Collections_Generic_IEnumerator_System_Object__get_Current (FinalBattle__AfterCutscene_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<AfterCutscene>d__28__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (FinalBattle__AfterCutscene_d__28_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FinalBattle.<AfterCutscene>d__28$$System.Collections.IEnumerator.Reset  @ VA 0xE177DC (file offset 0xE137DC)
// il2cpp signature: void FinalBattle__AfterCutscene_d__28__System_Collections_IEnumerator_Reset (FinalBattle__AfterCutscene_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<AfterCutscene>d__28__System_Collections_IEnumerator_Reset
               (FinalBattle__AfterCutscene_d__28_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_FinalBattle_<AfterCutscene>d__28_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== FinalBattle.<AfterCutscene>d__28$$System.Collections.IEnumerator.get_Current  @ VA 0xE17814 (file offset 0xE13814)
// il2cpp signature: Il2CppObject* FinalBattle__AfterCutscene_d__28__System_Collections_IEnumerator_get_Current (FinalBattle__AfterCutscene_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<AfterCutscene>d__28__System_Collections_IEnumerator_get_Current
          (FinalBattle__AfterCutscene_d__28_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FinalBattle.<SceneController>d__24$$System.IDisposable.Dispose  @ VA 0xE1781C (file offset 0xE1381C)
// il2cpp signature: void FinalBattle__SceneController_d__24__System_IDisposable_Dispose (FinalBattle__SceneController_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SceneController>d__24__System_IDisposable_Dispose
               (FinalBattle__SceneController_d__24_o *__this,MethodInfo *method)

{
  return;
}



// ===== FinalBattle.<SceneController>d__24$$MoveNext  @ VA 0xE17820 (file offset 0xE13820)
// il2cpp signature: bool FinalBattle__SceneController_d__24__MoveNext (FinalBattle__SceneController_d__24_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FinalBattle_<SceneController>d__24__MoveNext
               (FinalBattle__SceneController_d__24_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *pUVar4;
  UnityEngine_WaitForSeconds_o *__this_00;
  UnityEngine_Playables_PlayableDirector_o *__this_01;
  System_Collections_IEnumerator_o *routine;
  CameraShake_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  int32_t iVar5;
  FinalBattle_o *__this_03;
  Il2CppClass *pIVar6;
  Door_o *pDStack_28;
  
  if ((bRam000000000205a007 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7519);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4550);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7520);
    bRam000000000205a007 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_03 = (__this->fields).__4__this;
  bVar2 = false;
  if (iVar1 < 3) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((((pIVar3 == (Il2CppObject *)0x0) ||
           ((MusicManager_o *)pIVar3[6].monitor == (MusicManager_o *)0x0)) ||
          (MusicManager__Play((MusicManager_o *)pIVar3[6].monitor,_StringLiteral_4550,false,
                              (MethodInfo *)0x0), __this_03 == (FinalBattle_o *)0x0)) ||
         ((pUVar4 = (__this_03->fields).door, pUVar4 == (UnityEngine_GameObject_o *)0x0 ||
          (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                     (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
          pDStack_28 == (Door_o *)0x0)))) {
LAB_00e17bb4:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      Door__ResetState(pDStack_28,(MethodInfo *)0x0);
      __this_01 = (__this_03->fields).director;
      if (__this_01 == (UnityEngine_Playables_PlayableDirector_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_Playables_PlayableDirector__Play(__this_01,(MethodInfo *)0x0);
      routine = FinalBattle__SpikesUp(__this_03,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_03,routine,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,4.0,(MethodInfo *)0x0);
      iVar5 = 1;
    }
    else if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) || (__this_03 == (FinalBattle_o *)0x0)) goto LAB_00e17bb4;
      pIVar6 = pIVar3[5].klass;
      pUVar4 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
      if (pIVar6 == (Il2CppClass *)0x0) goto LAB_00e17bb4;
      AudioManager__Play((AudioManager_o *)pIVar6,_StringLiteral_7519,pUVar4,false,(MethodInfo *)0x0
                        );
      pUVar4 = (__this_03->fields).tentBright;
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
      pUVar4 = (__this_03->fields).tentDark;
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
      FinalBattle__CreateEnemy(__this_03,method_01);
      pUVar4 = (__this_03->fields).blackScreen;
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
      pUVar4 = (__this_03->fields).pedestal;
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,3.0,(MethodInfo *)0x0);
      iVar5 = 2;
    }
    else {
      if (iVar1 != 2) {
        return false;
      }
      (__this->fields).__1__state = -1;
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) || (__this_03 == (FinalBattle_o *)0x0)) goto LAB_00e17bb4;
      pIVar6 = pIVar3[5].klass;
      pUVar4 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
      if (pIVar6 == (Il2CppClass *)0x0) goto LAB_00e17bb4;
      AudioManager__Play((AudioManager_o *)pIVar6,_StringLiteral_7520,pUVar4,false,(MethodInfo *)0x0
                        );
      pUVar4 = (__this_03->fields).projector;
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e17bb4;
      UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,10.0,(MethodInfo *)0x0);
      iVar5 = 3;
    }
  }
  else if (iVar1 == 3) {
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 == (Il2CppObject *)0x0) ||
       ((EnemyManager_o *)pIVar3[4].monitor == (EnemyManager_o *)0x0)) goto LAB_00e17bb4;
    EnemyManager__Scream((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_00,1.0,(MethodInfo *)0x0);
    iVar5 = 4;
  }
  else {
    if (iVar1 != 4) {
      if (iVar1 != 5) {
        return false;
      }
      iVar5 = -1;
      goto LAB_00e17ba0;
    }
    (__this->fields).__1__state = -1;
    if ((__this_03 == (FinalBattle_o *)0x0) ||
       (__this_02 = (__this_03->fields).cameraShake, __this_02 == (CameraShake_o *)0x0))
    goto LAB_00e17bb4;
    CameraShake__ShakeCamera(__this_02,0.07,1.4,method);
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_00,1.4,(MethodInfo *)0x0);
    iVar5 = 5;
  }
  bVar2 = true;
  (__this->fields).__2__current = (Il2CppObject *)__this_00;
LAB_00e17ba0:
  (__this->fields).__1__state = iVar5;
  return bVar2;
}



// ===== FinalBattle.<SceneController>d__24$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE17BB8 (file offset 0xE13BB8)
// il2cpp signature: Il2CppObject* FinalBattle__SceneController_d__24__System_Collections_Generic_IEnumerator_System_Object__get_Current (FinalBattle__SceneController_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<SceneController>d__24__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (FinalBattle__SceneController_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FinalBattle.<SceneController>d__24$$System.Collections.IEnumerator.Reset  @ VA 0xE17BC0 (file offset 0xE13BC0)
// il2cpp signature: void FinalBattle__SceneController_d__24__System_Collections_IEnumerator_Reset (FinalBattle__SceneController_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SceneController>d__24__System_Collections_IEnumerator_Reset
               (FinalBattle__SceneController_d__24_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_FinalBattle_<SceneController>d__24_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== FinalBattle.<SceneController>d__24$$System.Collections.IEnumerator.get_Current  @ VA 0xE17BF8 (file offset 0xE13BF8)
// il2cpp signature: Il2CppObject* FinalBattle__SceneController_d__24__System_Collections_IEnumerator_get_Current (FinalBattle__SceneController_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<SceneController>d__24__System_Collections_IEnumerator_get_Current
          (FinalBattle__SceneController_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FinalBattle.<SpikesUp>d__25$$System.IDisposable.Dispose  @ VA 0xE17C00 (file offset 0xE13C00)
// il2cpp signature: void FinalBattle__SpikesUp_d__25__System_IDisposable_Dispose (FinalBattle__SpikesUp_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SpikesUp>d__25__System_IDisposable_Dispose
               (FinalBattle__SpikesUp_d__25_o *__this,MethodInfo *method)

{
  return;
}



// ===== FinalBattle.<SpikesUp>d__25$$MoveNext  @ VA 0xE17C04 (file offset 0xE13C04)
// il2cpp signature: bool FinalBattle__SpikesUp_d__25__MoveNext (FinalBattle__SpikesUp_d__25_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FinalBattle_<SpikesUp>d__25__MoveNext(FinalBattle__SpikesUp_d__25_o *__this,MethodInfo *method)

{
  UnityEngine_Vector3_o *pUVar1;
  int iVar2;
  UnityEngine_Vector3_Fields a;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  Il2CppObject *pIVar5;
  MethodInfo *extraout_x1;
  long lVar6;
  FinalBattle_o *pFVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  UnityEngine_Vector3_o UVar12;
  
  if ((bRam000000000205a008 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15800);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4523);
    bRam000000000205a008 = 1;
    method = extraout_x1;
  }
  iVar2 = (__this->fields).__1__state;
  pFVar7 = (__this->fields).__4__this;
  if (iVar2 == 1) {
    (__this->fields).__1__state = -1;
    if (pFVar7 == (FinalBattle_o *)0x0) goto LAB_00e17e0c;
  }
  else {
    if (iVar2 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15800,(MethodInfo *)0x0);
    (__this->fields)._elapsed_5__2 = 0.0;
    if (((pFVar7 == (FinalBattle_o *)0x0) ||
        (pUVar3 = (pFVar7->fields).spikes, pUVar3 == (UnityEngine_GameObject_o *)0x0)) ||
       (pUVar4 = UnityEngine_GameObject__get_transform(pUVar3,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e17e0c;
    UVar12 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
    (__this->fields)._defaultPosition_5__3.fields.x = UVar12.fields.x;
    (__this->fields)._defaultPosition_5__3.fields.y = UVar12.fields.y;
    (__this->fields)._defaultPosition_5__3.fields.z = UVar12.fields.z;
    pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar5 == (Il2CppObject *)0x0) || (pIVar5[5].klass == (Il2CppClass *)0x0))
    goto LAB_00e17e0c;
    AudioManager__Play((AudioManager_o *)pIVar5[5].klass,_StringLiteral_4523,(pFVar7->fields).spikes
                       ,false,(MethodInfo *)0x0);
  }
  if ((pFVar7->fields).spikesDuration <= (__this->fields)._elapsed_5__2) {
    return false;
  }
  pUVar3 = (pFVar7->fields).spikes;
  if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
    pUVar4 = UnityEngine_GameObject__get_transform(pUVar3,(MethodInfo *)0x0);
    pUVar1 = &(__this->fields)._defaultPosition_5__3;
    fVar9 = (pUVar1->fields).x;
    fVar10 = (__this->fields)._defaultPosition_5__3.fields.y;
    fVar11 = (__this->fields)._defaultPosition_5__3.fields.z;
    a = pUVar1->fields;
    if (cRam000000000205a0ce == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    fVar8 = (pFVar7->fields).spikesDistance;
    lVar6 = *(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8);
    UVar12.fields.x = fVar9 + *(float *)(lVar6 + 0x18) * fVar8;
    UVar12.fields.y = fVar10 + *(float *)(lVar6 + 0x1c) * fVar8;
    UVar12.fields.z = fVar11 + *(float *)(lVar6 + 0x20) * fVar8;
    UVar12 = UnityEngine_Vector3__Slerp
                       (a,UVar12,(__this->fields)._elapsed_5__2 / (pFVar7->fields).spikesDuration,
                        (MethodInfo *)0x0);
    if (pUVar4 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_position(pUVar4,UVar12,(MethodInfo *)0x0);
      fVar10 = (__this->fields)._elapsed_5__2;
      fVar9 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      (__this->fields)._elapsed_5__2 = fVar10 + fVar9;
      return true;
    }
  }
LAB_00e17e0c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalBattle.<SpikesUp>d__25$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE17E10 (file offset 0xE13E10)
// il2cpp signature: Il2CppObject* FinalBattle__SpikesUp_d__25__System_Collections_Generic_IEnumerator_System_Object__get_Current (FinalBattle__SpikesUp_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<SpikesUp>d__25__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (FinalBattle__SpikesUp_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FinalBattle.<SpikesUp>d__25$$System.Collections.IEnumerator.Reset  @ VA 0xE17E18 (file offset 0xE13E18)
// il2cpp signature: void FinalBattle__SpikesUp_d__25__System_Collections_IEnumerator_Reset (FinalBattle__SpikesUp_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalBattle_<SpikesUp>d__25__System_Collections_IEnumerator_Reset
               (FinalBattle__SpikesUp_d__25_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_FinalBattle_<SpikesUp>d__25_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== FinalBattle.<SpikesUp>d__25$$System.Collections.IEnumerator.get_Current  @ VA 0xE17E50 (file offset 0xE13E50)
// il2cpp signature: Il2CppObject* FinalBattle__SpikesUp_d__25__System_Collections_IEnumerator_get_Current (FinalBattle__SpikesUp_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FinalBattle_<SpikesUp>d__25__System_Collections_IEnumerator_get_Current
          (FinalBattle__SpikesUp_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


