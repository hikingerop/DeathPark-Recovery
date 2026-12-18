// Ghidra 11.4.2 decompilation of IL2CPP class FinalScene from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FinalScene$$Start  @ VA 0xE1A308 (file offset 0xE16308)
// il2cpp signature: void FinalScene__Start (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__Start(FinalScene_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  UnityEngine_Events_UnityAction_o *call;
  System_Action_PlayableDirector__o *pSVar3;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar4;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Events_UnityEvent_o *__this_01;
  UnityEngine_Playables_PlayableDirector_o *pUVar5;
  UnityEngine_Object_o *pUVar6;
  UnityEngine_GameObject_o *pUVar7;
  
  if ((bRam000000000205a020 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalScene_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalScene_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a020 = 1;
    method = extraout_x1;
  }
  pUVar4 = (__this->fields).skip;
  if (pUVar4 != (UnityEngine_UI_Button_o *)0x0) {
    __this_01 = (UnityEngine_Events_UnityEvent_o *)(pUVar4->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_01 == (UnityEngine_Events_UnityEvent_o *)0x0) goto LAB_00e1a588;
    UnityEngine_Events_UnityEvent__AddListener(__this_01,call,(MethodInfo *)0x0);
  }
  pUVar5 = (__this->fields).director;
  pSVar3 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (pUVar5 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(pUVar5,pSVar3,(MethodInfo *)0x0);
    pUVar5 = (__this->fields).directorPenny;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pUVar5,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    if (bVar1) {
      pUVar5 = (__this->fields).directorPenny;
      pSVar3 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
      System_Action<__Il2CppFullySharedGenericType>___ctor();
      if (pUVar5 == (UnityEngine_Playables_PlayableDirector_o *)0x0) goto LAB_00e1a588;
      UnityEngine_Playables_PlayableDirector__add_stopped(pUVar5,pSVar3,(MethodInfo *)0x0);
    }
    pUVar6 = (UnityEngine_Object_o *)(__this->fields).clown;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality(pUVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar6 = (UnityEngine_Object_o *)(__this->fields).penny;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        (pUVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (bVar1) {
        pUVar7 = (__this->fields).penny;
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
        if (((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
             (SettingsManager_o *)0x0) &&
           (iVar2 = SettingsManager__get_CurrentEnemySkin
                              ((SettingsManager_o *)
                               **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),(MethodInfo *)0x0
                              ), pUVar7 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(pUVar7,iVar2 == 2,(MethodInfo *)0x0);
          pUVar7 = (__this->fields).penny;
          if (pUVar7 != (UnityEngine_GameObject_o *)0x0) {
            __this_00 = (__this->fields).clown;
            bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar7,(MethodInfo *)0x0);
            if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive
                        (__this_00,(bool)((bVar1 ^ 0xffU) & 1),(MethodInfo *)0x0);
              return;
            }
          }
        }
        goto LAB_00e1a588;
      }
    }
    return;
  }
LAB_00e1a588:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$CutsceneStopped  @ VA 0xE1A58C (file offset 0xE1658C)
// il2cpp signature: void FinalScene__CutsceneStopped (FinalScene_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__CutsceneStopped
               (FinalScene_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  UnityEngine_Playables_PlayableDirector_o *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_00;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_01;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_02;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_03;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_04;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_05;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *pEVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  int32_t iStack_24;
  
  if ((bRam000000000205a021 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<FinalType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a021 = 1;
    obj = extraout_x1;
  }
  if ((uint)(__this->fields).type < 2) {
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,obj);
      obj = extraout_x1_00;
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
      obj = extraout_x1_01;
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,obj);
      obj = extraout_x1_02;
    }
    pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,obj);
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar1 != 0) && (pEVar2 != (EventManager_o *)0x0)) {
      iStack_24 = (__this->fields).type;
      eventParam.monitor = _Method_EventManager_SendEvent<FinalType>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (pEVar2,*(System_String_o **)(lVar1 + 0x88),eventParam,in_x4);
      return;
    }
  }
  else {
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,obj);
      obj = extraout_x1_03;
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
      obj = extraout_x1_04;
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,obj);
      obj = extraout_x1_05;
    }
    pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,obj);
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar1 != 0) && (pEVar2 != (EventManager_o *)0x0)) {
      EventManager__SendEvent(pEVar2,*(System_String_o **)(lVar1 + 0x80),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$OnApplicationQuit  @ VA 0xE1A724 (file offset 0xE16724)
// il2cpp signature: void FinalScene__OnApplicationQuit (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__OnApplicationQuit(FinalScene_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== FinalScene$$OnEnable  @ VA 0xE1A730 (file offset 0xE16730)
// il2cpp signature: void FinalScene__OnEnable (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__OnEnable(FinalScene_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a022 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalScene_OnStartFinalScene__);
    bRam000000000205a022 = 1;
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0x78);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$OnDisable  @ VA 0xE1A85C (file offset 0xE1685C)
// il2cpp signature: void FinalScene__OnDisable (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__OnDisable(FinalScene_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a023 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FinalScene_OnStartFinalScene__);
    bRam000000000205a023 = 1;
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0x78);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$OnSkipClick  @ VA 0xE1A9A0 (file offset 0xE169A0)
// il2cpp signature: void FinalScene__OnSkipClick (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__OnSkipClick(FinalScene_o *__this,MethodInfo *method)

{
  UnityEngine_Playables_PlayableAsset_o *pUVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  double dVar2;
  
  __this_00 = (__this->fields).director;
  if ((__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
     (pUVar1 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                         (__this_00,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_Playables_PlayableAsset_o *)0x0)) {
    dVar2 = (double)(*(pUVar1->klass->vtable)._7_get_duration.methodPtr)
                              (pUVar1,(pUVar1->klass->vtable)._7_get_duration.method);
    UnityEngine_Playables_PlayableDirector__set_time
              (__this_00,dVar2 + -0.009999999776482582,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$OnStartFinalScene  @ VA 0xE1A9E8 (file offset 0xE169E8)
// il2cpp signature: void FinalScene__OnStartFinalScene (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene__OnStartFinalScene(FinalScene_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *pIVar3;
  UnityEngine_Playables_PlayableDirector_o *pUVar4;
  
  if ((bRam000000000205a024 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a024 = 1;
  }
  pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar3 != (Il2CppObject *)0x0) &&
     ((MusicManager_o *)pIVar3[6].monitor != (MusicManager_o *)0x0)) {
    MusicManager__StopPlaying((MusicManager_o *)pIVar3[6].monitor,(MethodInfo *)0x0);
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
    if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) ==
        (SettingsManager_o *)0x0) goto LAB_00e1aaf0;
    iVar2 = SettingsManager__get_CurrentEnemySkin
                      ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                       (MethodInfo *)0x0);
    if (iVar2 == 2) {
      pUVar4 = (__this->fields).directorPenny;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)pUVar4,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar1) {
        pUVar4 = (__this->fields).directorPenny;
        if (pUVar4 == (UnityEngine_Playables_PlayableDirector_o *)0x0) goto LAB_00e1aaf0;
        goto LAB_00e1aafc;
      }
    }
    pUVar4 = (__this->fields).director;
    if (pUVar4 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
LAB_00e1aafc:
      UnityEngine_Playables_PlayableDirector__Play(pUVar4,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e1aaf0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FinalScene$$.ctor  @ VA 0xE1AB0C (file offset 0xE16B0C)
// il2cpp signature: void FinalScene___ctor (FinalScene_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FinalScene___ctor(FinalScene_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


