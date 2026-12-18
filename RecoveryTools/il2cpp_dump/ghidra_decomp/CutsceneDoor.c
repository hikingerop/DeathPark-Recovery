// Ghidra 11.4.2 decompilation of IL2CPP class CutsceneDoor from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CutsceneDoor$$Awake  @ VA 0xE2F1C0 (file offset 0xE2B1C0)
// il2cpp signature: void CutsceneDoor__Awake (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor__Awake(CutsceneDoor_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a13e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CutsceneDoor_CutsceneStopped__);
    bRam000000000205a13e = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    routine = CutsceneDoor__CheckLocked(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CutsceneDoor$$CheckLocked  @ VA 0xE2F268 (file offset 0xE2B268)
// il2cpp signature: System_Collections_IEnumerator_o* CutsceneDoor__CheckLocked (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
CutsceneDoor__CheckLocked(CutsceneDoor_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a13f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CutsceneDoor_<CheckLocked>d__6_TypeInfo);
    bRam000000000205a13f = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_CutsceneDoor_<CheckLocked>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== CutsceneDoor.<CheckLocked>d__6$$.ctor  @ VA 0xE2F2C8 (file offset 0xE2B2C8)
// il2cpp signature: void CutsceneDoor__CheckLocked_d__6___ctor (CutsceneDoor__CheckLocked_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<CheckLocked>d__6___ctor
               (CutsceneDoor__CheckLocked_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== CutsceneDoor$$Operate  @ VA 0xE2F2F0 (file offset 0xE2B2F0)
// il2cpp signature: void CutsceneDoor__Operate (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor__Operate(CutsceneDoor_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *x;
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  CutsceneDoor_o *__this_01;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  long lVar3;
  Il2CppClass *__this_02;
  EventManager_o *__this_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  undefined1 uStack_38;
  undefined7 uStack_37;
  
  if ((bRam000000000205a140 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<OcclusionPortal>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4765);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3986);
    bRam000000000205a140 = 1;
    method = extraout_x1;
  }
  if ((__this->fields).Locked == false) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
      LevelManager__StartLevelAsync((LevelManager_o *)pIVar2[5].monitor,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActive((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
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
        lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
        if ((lVar3 != 0) && (__this_03 != (EventManager_o *)0x0)) {
          uStack_38 = 1;
          UVar4.monitor = _Method_EventManager_SendEvent<bool>__;
          UVar4.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                        &stack0xffffffffffffffc8;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (__this_03,*(System_String_o **)(lVar3 + 0x90),UVar4,in_x4);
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
                       *(System_String_o **)(lVar3 + 0xb8),(MethodInfo *)0x0);
            if (cRam000000000205a0cb == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
              cRam000000000205a0cb = '\x01';
            }
            if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
            if ((lVar3 != 0) &&
               ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0))
            {
              EventManager__SendEvent
                        ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                         *(System_String_o **)(lVar3 + 0xc0),(MethodInfo *)0x0);
              UVar4 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                                ((UnityEngine_Component_o *)__this,
                                 (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
              x = (UnityEngine_Object_o *)CONCAT71(uStack_37,uStack_38);
              if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar4.monitor);
              }
              bVar1 = UnityEngine_Object__op_Inequality
                                (x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
              if (bVar1) {
                UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                          ((UnityEngine_Component_o *)__this,
                           (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
                if ((UnityEngine_OcclusionPortal_o *)CONCAT71(uStack_37,uStack_38) ==
                    (UnityEngine_OcclusionPortal_o *)0x0) goto LAB_00e2f684;
                UnityEngine_OcclusionPortal__set_open
                          ((UnityEngine_OcclusionPortal_o *)CONCAT71(uStack_37,uStack_38),true,
                           (MethodInfo *)0x0);
              }
              __this_00 = (__this->fields).director;
              if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
                UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
                routine = CutsceneDoor__PlayExitSound(__this_01,method_00);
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
  else {
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf848,method);
      method = extraout_x1_00;
    }
    if (cRam000000000205a0cf == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
      cRam000000000205a0cf = '\x01';
      method = extraout_x1_01;
    }
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf848,method);
    }
    if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
      MessageManager__ShowMessageWithDuration
                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_4765,
                 (MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar2 != (Il2CppObject *)0x0) {
        __this_02 = pIVar2[5].klass;
        sourceObject = UnityEngine_Component__get_gameObject
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_02 != (Il2CppClass *)0x0) {
          AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_3986,sourceObject,false,
                             (MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e2f684:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CutsceneDoor$$PlayExitSound  @ VA 0xE2F688 (file offset 0xE2B688)
// il2cpp signature: System_Collections_IEnumerator_o* CutsceneDoor__PlayExitSound (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
CutsceneDoor__PlayExitSound(CutsceneDoor_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a142 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CutsceneDoor_<PlayExitSound>d__10_TypeInfo);
    bRam000000000205a142 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_CutsceneDoor_<PlayExitSound>d__10_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== CutsceneDoor$$CutsceneStopped  @ VA 0xE2F6E0 (file offset 0xE2B6E0)
// il2cpp signature: void CutsceneDoor__CutsceneStopped (CutsceneDoor_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor__CutsceneStopped
               (CutsceneDoor_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Camera_o *pUVar4;
  long lVar5;
  EventManager_o *__this_00;
  PlayerManager_o *__this_01;
  
  if ((bRam000000000205a141 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8742);
    bRam000000000205a141 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     (pUVar4 = (__this->fields).cutCamera, pUVar4 != (UnityEngine_Camera_o *)0x0)) {
    __this_01 = (PlayerManager_o *)pIVar2[3].monitor;
    pUVar3 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0);
    if (__this_01 != (PlayerManager_o *)0x0) {
      PlayerManager__MoveToObject(__this_01,pUVar3,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActive((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
        pUVar4 = (__this->fields).cutCamera;
        if (pUVar4 != (UnityEngine_Camera_o *)0x0) {
          UnityEngine_Behaviour__set_enabled
                    ((UnityEngine_Behaviour_o *)pUVar4,false,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).room;
          if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
            pUVar3 = (__this->fields).barier;
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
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
              if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
                  (SettingsManager_o *)0x0) {
                bVar1 = SettingsManager__get_RateUsNever
                                  ((SettingsManager_o *)
                                   **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                                   (MethodInfo *)0x0);
                if (!bVar1) {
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
                  if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
                     (lVar5 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar5 == 0))
                  goto LAB_00e2f9ec;
                  if (*(char *)(lVar5 + 0x27) != '\0') {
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
                    lVar5 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                    if ((lVar5 == 0) || (__this_00 == (EventManager_o *)0x0)) goto LAB_00e2f9ec;
                    EventManager__SendEvent
                              (__this_00,*(System_String_o **)(lVar5 + 0xb0),(MethodInfo *)0x0);
                  }
                }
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
                   (lVar5 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar5 != 0)) {
                  if (*(char *)(lVar5 + 0x27) == '\0') {
                    return;
                  }
                  pIVar2 = Singleton<object>__get_Instance
                                     (_Method_Singleton<GameManager>_get_Instance__);
                  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
                    TargetManager__Done((TargetManager_o *)pIVar2[8].klass,_StringLiteral_8742,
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
LAB_00e2f9ec:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CutsceneDoor$$Unlock  @ VA 0xE2F9F0 (file offset 0xE2B9F0)
// il2cpp signature: void CutsceneDoor__Unlock (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor__Unlock(CutsceneDoor_o *__this,MethodInfo *method)

{
  (__this->fields).Locked = false;
  return;
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$.ctor  @ VA 0xE2F9F8 (file offset 0xE2B9F8)
// il2cpp signature: void CutsceneDoor__PlayExitSound_d__10___ctor (CutsceneDoor__PlayExitSound_d__10_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<PlayExitSound>d__10___ctor
               (CutsceneDoor__PlayExitSound_d__10_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== CutsceneDoor$$.ctor  @ VA 0xE2FA20 (file offset 0xE2BA20)
// il2cpp signature: void CutsceneDoor___ctor (CutsceneDoor_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor___ctor(CutsceneDoor_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CutsceneDoor.<CheckLocked>d__6$$System.IDisposable.Dispose  @ VA 0xE2FA28 (file offset 0xE2BA28)
// il2cpp signature: void CutsceneDoor__CheckLocked_d__6__System_IDisposable_Dispose (CutsceneDoor__CheckLocked_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<CheckLocked>d__6__System_IDisposable_Dispose
               (CutsceneDoor__CheckLocked_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== CutsceneDoor.<CheckLocked>d__6$$MoveNext  @ VA 0xE2FA2C (file offset 0xE2BA2C)
// il2cpp signature: bool CutsceneDoor__CheckLocked_d__6__MoveNext (CutsceneDoor__CheckLocked_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CutsceneDoor_<CheckLocked>d__6__MoveNext
               (CutsceneDoor__CheckLocked_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  CutsceneDoor_o *pCVar3;
  
  if ((bRam000000000205a143 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a143 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pCVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (pCVar3 != (CutsceneDoor_o *)0x0) {
      if ((pCVar3->fields).Locked != false) goto LAB_00e2fae0;
      pUVar2 = (pCVar3->fields).room;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        pUVar2 = (pCVar3->fields).barier;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
          goto LAB_00e2fae0;
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e2fae0:
  return iVar1 == 0;
}



// ===== CutsceneDoor.<CheckLocked>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2FAF8 (file offset 0xE2BAF8)
// il2cpp signature: Il2CppObject* CutsceneDoor__CheckLocked_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (CutsceneDoor__CheckLocked_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoor_<CheckLocked>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (CutsceneDoor__CheckLocked_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CutsceneDoor.<CheckLocked>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE2FB00 (file offset 0xE2BB00)
// il2cpp signature: void CutsceneDoor__CheckLocked_d__6__System_Collections_IEnumerator_Reset (CutsceneDoor__CheckLocked_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<CheckLocked>d__6__System_Collections_IEnumerator_Reset
               (CutsceneDoor__CheckLocked_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_CutsceneDoor_<CheckLocked>d__6_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== CutsceneDoor.<CheckLocked>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE2FB38 (file offset 0xE2BB38)
// il2cpp signature: Il2CppObject* CutsceneDoor__CheckLocked_d__6__System_Collections_IEnumerator_get_Current (CutsceneDoor__CheckLocked_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoor_<CheckLocked>d__6__System_Collections_IEnumerator_get_Current
          (CutsceneDoor__CheckLocked_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$System.IDisposable.Dispose  @ VA 0xE2FB40 (file offset 0xE2BB40)
// il2cpp signature: void CutsceneDoor__PlayExitSound_d__10__System_IDisposable_Dispose (CutsceneDoor__PlayExitSound_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<PlayExitSound>d__10__System_IDisposable_Dispose
               (CutsceneDoor__PlayExitSound_d__10_o *__this,MethodInfo *method)

{
  return;
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$MoveNext  @ VA 0xE2FB44 (file offset 0xE2BB44)
// il2cpp signature: bool CutsceneDoor__PlayExitSound_d__10__MoveNext (CutsceneDoor__PlayExitSound_d__10_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CutsceneDoor_<PlayExitSound>d__10__MoveNext
               (CutsceneDoor__PlayExitSound_d__10_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a144 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4358);
    bRam000000000205a144 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[7].klass == (Il2CppClass *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SoundManager__Play((SoundManager_o *)pIVar2[7].klass,_StringLiteral_4358,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2FC20 (file offset 0xE2BC20)
// il2cpp signature: Il2CppObject* CutsceneDoor__PlayExitSound_d__10__System_Collections_Generic_IEnumerator_System_Object__get_Current (CutsceneDoor__PlayExitSound_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoor_<PlayExitSound>d__10__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (CutsceneDoor__PlayExitSound_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$System.Collections.IEnumerator.Reset  @ VA 0xE2FC28 (file offset 0xE2BC28)
// il2cpp signature: void CutsceneDoor__PlayExitSound_d__10__System_Collections_IEnumerator_Reset (CutsceneDoor__PlayExitSound_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoor_<PlayExitSound>d__10__System_Collections_IEnumerator_Reset
               (CutsceneDoor__PlayExitSound_d__10_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_CutsceneDoor_<PlayExitSound>d__10_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== CutsceneDoor.<PlayExitSound>d__10$$System.Collections.IEnumerator.get_Current  @ VA 0xE2FC60 (file offset 0xE2BC60)
// il2cpp signature: Il2CppObject* CutsceneDoor__PlayExitSound_d__10__System_Collections_IEnumerator_get_Current (CutsceneDoor__PlayExitSound_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoor_<PlayExitSound>d__10__System_Collections_IEnumerator_get_Current
          (CutsceneDoor__PlayExitSound_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


