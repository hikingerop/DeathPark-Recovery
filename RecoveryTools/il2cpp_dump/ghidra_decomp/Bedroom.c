// Ghidra 11.4.2 decompilation of IL2CPP class Bedroom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Bedroom$$Start  @ VA 0xE18518 (file offset 0xE14518)
// il2cpp signature: void Bedroom__Start (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__Start(Bedroom_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *pSVar1;
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  long lVar3;
  UnityEngine_Playables_PlayableDirector_o *pUVar4;
  UnityEngine_Events_UnityEvent_o *__this_00;
  
  if ((bRam000000000205a00f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a00f = 1;
    method = extraout_x1;
  }
  pUVar4 = (__this->fields).wakeUp;
  pSVar1 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (pUVar4 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(pUVar4,pSVar1,(MethodInfo *)0x0);
    pUVar4 = (__this->fields).wakeUpAfterDead;
    pSVar1 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pUVar4 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__add_stopped(pUVar4,pSVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).skip;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        call = (UnityEngine_Events_UnityAction_o *)
               il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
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
            if (*(char *)(lVar3 + 0x1c) != '\0') {
              return;
            }
            pUVar4 = (__this->fields).wakeUp;
            if (pUVar4 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
              UnityEngine_Playables_PlayableDirector__Play(pUVar4,(MethodInfo *)0x0);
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



// ===== Bedroom$$CutsceneStopped  @ VA 0xE186D4 (file offset 0xE146D4)
// il2cpp signature: void Bedroom__CutsceneStopped (Bedroom_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__CutsceneStopped
               (Bedroom_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,MethodInfo *method)

{
  Bedroom_o *pBVar1;
  bool bVar2;
  Il2CppObject *pIVar3;
  long *plVar4;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *extraout_x1_06;
  MethodInfo *extraout_x1_07;
  MethodInfo *extraout_x1_08;
  MethodInfo *extraout_x1_09;
  MethodInfo *extraout_x1_10;
  MethodInfo *extraout_x1_11;
  MethodInfo *extraout_x1_12;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_13;
  MethodInfo *extraout_x1_14;
  MethodInfo *extraout_x1_15;
  MethodInfo_F25B98 *in_x4;
  long lVar5;
  System_Threading_CancellationTokenSource_c *pSVar6;
  void *pvVar7;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  EventManager_o *pEVar8;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_64;
  
  if ((bRam000000000205a010 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_<>c_<CutsceneStopped>b__8_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Bedroom_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5419);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8744);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5426);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8743);
    bRam000000000205a010 = 1;
  }
  UnityEngine_Time__set_fixedDeltaTime(0.02,(MethodInfo *)0x0);
  if ((__this->fields)._isSkip == false) {
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar3[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e18d18;
    PlayerManager__SetActive((PlayerManager_o *)pIVar3[3].monitor,true,(MethodInfo *)0x0);
  }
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
  pEVar8 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar5 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar5 != 0) && (pEVar8 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(pEVar8,*(System_String_o **)(lVar5 + 0xb8),(MethodInfo *)0x0);
    method_00 = extraout_x1;
    if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_00;
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
      method_00 = extraout_x1_01;
    }
    if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_02;
    }
    pSVar6 = (_DAT_01ee0538[2].fields.super.m_CancellationTokenSource)->klass;
    if ((pSVar6 != (System_Threading_CancellationTokenSource_c *)0x0) &&
       (pvVar7 = (pSVar6->_1).this_arg.data, pvVar7 != (void *)0x0)) {
      if (*(char *)((long)pvVar7 + 0x1c) == '\0') {
        if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
          method_00 = extraout_x1_04;
        }
        if (cRam000000000205a0c9 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
          cRam000000000205a0c9 = '\x01';
          method_00 = extraout_x1_05;
        }
        if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
          method_00 = extraout_x1_06;
        }
        if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
           (lVar5 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar5 == 0))
        goto LAB_00e18d18;
        if (*(char *)(lVar5 + 0x18) == '\0') {
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 == (Il2CppObject *)0x0) ||
             ((Settings_RemoteSettingsManager_o *)pIVar3[9].monitor ==
              (Settings_RemoteSettingsManager_o *)0x0)) goto LAB_00e18d18;
          bVar2 = Settings_RemoteSettingsManager__get_IsActiveStartAds
                            ((Settings_RemoteSettingsManager_o *)pIVar3[9].monitor,(MethodInfo *)0x0
                            );
          method_00 = extraout_x1_07;
          if (bVar2) {
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 == (Il2CppObject *)0x0) ||
               (plVar4 = (long *)pIVar3[2].monitor, plVar4 == (long *)0x0)) goto LAB_00e18d18;
            (**(code **)(*plVar4 + 0x188))
                      (plVar4,_StringLiteral_5426,*(undefined8 *)(*plVar4 + 400));
            method_00 = extraout_x1_08;
          }
        }
        if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
          method_00 = extraout_x1_09;
        }
        if (cRam000000000205a0c9 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
          cRam000000000205a0c9 = '\x01';
          method_00 = extraout_x1_10;
        }
        if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
          method_00 = extraout_x1_11;
        }
        if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e18d18;
        if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 0) {
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 == (Il2CppObject *)0x0) ||
             (plVar4 = (long *)pIVar3[2].monitor, plVar4 == (long *)0x0)) goto LAB_00e18d18;
          (**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
          method_00 = extraout_x1_12;
        }
      }
      else {
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 == (Il2CppObject *)0x0) ||
           (plVar4 = (long *)pIVar3[2].monitor, plVar4 == (long *)0x0)) goto LAB_00e18d18;
        (**(code **)(*plVar4 + 0x188))(plVar4,_StringLiteral_5419,*(undefined8 *)(*plVar4 + 400));
        method_00 = extraout_x1_03;
      }
      pBVar1 = _DAT_01ee0538;
      (__this->fields)._isSkip = false;
      if (*(int *)((long)&pBVar1[2].fields.wakeUpAfterDead + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_13;
      }
      if (cRam000000000205a0ca == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
        cRam000000000205a0ca = '\x01';
        method_00 = extraout_x1_14;
      }
      if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_15;
      }
      pSVar6 = (_DAT_01ee0538[2].fields.super.m_CancellationTokenSource)->klass;
      if ((pSVar6 != (System_Threading_CancellationTokenSource_c *)0x0) &&
         (pvVar7 = (pSVar6->_1).this_arg.data, pvVar7 != (void *)0x0)) {
        if (*(char *)((long)pvVar7 + 0x1c) == '\0') {
          routine = Bedroom__ShowHints(_DAT_01ee0538,method_00);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        }
        if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (cRam000000000205a0ca == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
          cRam000000000205a0ca = '\x01';
        }
        if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar6 = (_DAT_01ee0538[2].fields.super.m_CancellationTokenSource)->klass;
        if ((pSVar6 != (System_Threading_CancellationTokenSource_c *)0x0) &&
           (pvVar7 = (pSVar6->_1).this_arg.data, pvVar7 != (void *)0x0)) {
          if (*(char *)((long)pvVar7 + 0x25) != '\0') {
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[8].klass == (Il2CppClass *)0x0))
            goto LAB_00e18d18;
            TargetManager__Done((TargetManager_o *)pIVar3[8].klass,_StringLiteral_8743,
                                (MethodInfo *)0x0);
          }
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[4].klass != (Il2CppClass *)0x0)) {
            source = (System_Collections_Generic_IEnumerable_TSource__o *)
                     ((pIVar3[4].klass)->_1).byval_arg.data;
            if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            predicate = *(System_Func_TSource__bool__o **)
                         (*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 8);
            if (predicate == (System_Func_TSource__bool__o *)0x0) {
              if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
              System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
              *(System_Func_TSource__bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 8) =
                   predicate;
            }
            bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                              (source,predicate,_Method_System_Linq_Enumerable_Any<InventoryCell>__)
            ;
            if (bVar2) {
              pIVar3 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if ((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[8].klass == (Il2CppClass *)0x0))
              goto LAB_00e18d18;
              TargetManager__Done((TargetManager_o *)pIVar3[8].klass,_StringLiteral_8744,
                                  (MethodInfo *)0x0);
            }
            if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a0ca == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
              cRam000000000205a0ca = '\x01';
            }
            if (*(int *)((long)&_DAT_01ee0538[2].fields.wakeUpAfterDead + 4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar5 = _DAT_01edd5a0;
            pSVar6 = (_DAT_01ee0538[2].fields.super.m_CancellationTokenSource)->klass;
            if ((pSVar6 != (System_Threading_CancellationTokenSource_c *)0x0) &&
               (pvVar7 = (pSVar6->_1).this_arg.data, pvVar7 != (void *)0x0)) {
              *(undefined1 *)((long)pvVar7 + 0x25) = 0;
              if (*(int *)(lVar5 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              pEVar8 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
              if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
              }
              lVar5 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
              if ((lVar5 != 0) && (pEVar8 != (EventManager_o *)0x0)) {
                uStack_64 = 0;
                eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
                eventParam.klass =
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff9c;
                EventManager__SendEvent<__Il2CppFullySharedGenericType>
                          (pEVar8,*(System_String_o **)(lVar5 + 0x40),eventParam,in_x4);
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e18d18:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom$$ShowHints  @ VA 0xE18D1C (file offset 0xE14D1C)
// il2cpp signature: System_Collections_IEnumerator_o* Bedroom__ShowHints (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Bedroom__ShowHints(Bedroom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a011 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Bedroom_<ShowHints>d__9_TypeInfo);
    bRam000000000205a011 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Bedroom_<ShowHints>d__9_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Bedroom.<ShowHints>d__9$$.ctor  @ VA 0xE18D74 (file offset 0xE14D74)
// il2cpp signature: void Bedroom__ShowHints_d__9___ctor (Bedroom__ShowHints_d__9_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom_<ShowHints>d__9___ctor
               (Bedroom__ShowHints_d__9_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Bedroom$$OnApplicationQuit  @ VA 0xE18D9C (file offset 0xE14D9C)
// il2cpp signature: void Bedroom__OnApplicationQuit (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnApplicationQuit(Bedroom_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== Bedroom$$OnEnable  @ VA 0xE18DA8 (file offset 0xE14DA8)
// il2cpp signature: void Bedroom__OnEnable (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnEnable(Bedroom_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a012 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_OnActivate__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_OnWakeUpAfterDead__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a012 = 1;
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
  pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar2 != 0) {
    pSVar4 = *(System_String_o **)(lVar2 + 0x18);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StartListening(pEVar3,pSVar4,pSVar1,(MethodInfo *)0x0);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x20);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar3,pSVar4,pSVar1,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom$$OnDisable  @ VA 0xE18F78 (file offset 0xE14F78)
// il2cpp signature: void Bedroom__OnDisable (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnDisable(Bedroom_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a013 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_OnActivate__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_OnWakeUpAfterDead__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a013 = 1;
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
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar2 != 0) {
    pSVar4 = *(System_String_o **)(lVar2 + 0x18);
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
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x20);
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



// ===== Bedroom$$OnActivate  @ VA 0xE19168 (file offset 0xE15168)
// il2cpp signature: void Bedroom__OnActivate (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnActivate(Bedroom_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_14;
  
  if ((bRam000000000205a014 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a014 = 1;
  }
  pUVar1 = (__this->fields).room;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).barrier;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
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
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if ((lVar2 != 0) && (__this_00 != (EventManager_o *)0x0)) {
        uStack_14 = 0;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass =
             (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffec;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (__this_00,*(System_String_o **)(lVar2 + 0x90),eventParam,in_x4);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom$$OnWakeUpAfterDead  @ VA 0xE19288 (file offset 0xE15288)
// il2cpp signature: void Bedroom__OnWakeUpAfterDead (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnWakeUpAfterDead(Bedroom_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a015 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a015 = 1;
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
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar2 != 0) && (__this_01 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_01,*(System_String_o **)(lVar2 + 0x98),(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,false,(MethodInfo *)0x0);
      __this_00 = (__this->fields).wakeUpAfterDead;
      if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
        UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom$$OnSkipClick  @ VA 0xE193A4 (file offset 0xE153A4)
// il2cpp signature: void Bedroom__OnSkipClick (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom__OnSkipClick(Bedroom_o *__this,MethodInfo *method)

{
  UnityEngine_Playables_PlayableAsset_o *pUVar1;
  Il2CppObject *pIVar2;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  long lVar3;
  UnityEngine_Playables_PlayableDirector_o *pUVar4;
  double dVar5;
  
  if ((bRam000000000205a016 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a016 = 1;
    method = extraout_x1;
  }
  lVar3 = _DAT_01ee0538;
  (__this->fields)._isSkip = true;
  if (*(int *)(lVar3 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar3,method);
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
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    if (*(char *)(lVar3 + 0x1c) == '\0') {
      pUVar4 = (__this->fields).wakeUp;
      if ((pUVar4 == (UnityEngine_Playables_PlayableDirector_o *)0x0) ||
         (pUVar1 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                             (pUVar4,(MethodInfo *)0x0),
         pUVar1 == (UnityEngine_Playables_PlayableAsset_o *)0x0)) goto LAB_00e19518;
      dVar5 = (double)(*(pUVar1->klass->vtable)._7_get_duration.methodPtr)
                                (pUVar1,(pUVar1->klass->vtable)._7_get_duration.method);
      UnityEngine_Playables_PlayableDirector__set_time(pUVar4,dVar5,(MethodInfo *)0x0);
      pUVar4 = (__this->fields).wakeUp;
    }
    else {
      pUVar4 = (__this->fields).wakeUpAfterDead;
      if ((pUVar4 == (UnityEngine_Playables_PlayableDirector_o *)0x0) ||
         (pUVar1 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                             (pUVar4,(MethodInfo *)0x0),
         pUVar1 == (UnityEngine_Playables_PlayableAsset_o *)0x0)) goto LAB_00e19518;
      dVar5 = (double)(*(pUVar1->klass->vtable)._7_get_duration.methodPtr)
                                (pUVar1,(pUVar1->klass->vtable)._7_get_duration.method);
      UnityEngine_Playables_PlayableDirector__set_time(pUVar4,dVar5,(MethodInfo *)0x0);
      pUVar4 = (__this->fields).wakeUpAfterDead;
    }
    if (pUVar4 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__Evaluate(pUVar4,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActive((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
        __this_00 = (__this->fields).skip;
        if ((__this_00 != (UnityEngine_UI_Button_o *)0x0) &&
           (__this_01 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
           __this_01 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e19518:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom$$.ctor  @ VA 0xE1951C (file offset 0xE1551C)
// il2cpp signature: void Bedroom___ctor (Bedroom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom___ctor(Bedroom_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Bedroom.<>c$$.cctor  @ VA 0xE19524 (file offset 0xE15524)
// il2cpp signature: void Bedroom___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a017 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Bedroom_<>c_TypeInfo);
    bRam000000000205a017 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Bedroom_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Bedroom_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Bedroom.<>c$$.ctor  @ VA 0xE19580 (file offset 0xE15580)
// il2cpp signature: void Bedroom___c___ctor (Bedroom___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom_<>c___ctor(Bedroom___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Bedroom.<>c$$<CutsceneStopped>b__8_0  @ VA 0xE19588 (file offset 0xE15588)
// il2cpp signature: bool Bedroom___c___CutsceneStopped_b__8_0 (Bedroom___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bedroom_<>c__<CutsceneStopped>b__8_0
               (Bedroom___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a018 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8282);
    __this = (Bedroom___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6402);
    bRam000000000205a018 = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_8282,(MethodInfo *)0x0);
    if (bVar1) {
      return true;
    }
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_6402,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== Bedroom.<>c$$<ShowHints>b__9_0  @ VA 0xE19614 (file offset 0xE15614)
// il2cpp signature: bool Bedroom___c___ShowHints_b__9_0 (Bedroom___c_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bedroom_<>c__<ShowHints>b__9_0(Bedroom___c_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  long lVar2;
  
  if ((bRam000000000205a019 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a019 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
     (lVar2 = *(long *)((long)pIVar1[3].monitor + 0x18), lVar2 != 0)) {
    return (bool)*(undefined1 *)(lVar2 + 0xb1);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom.<>c$$<ShowHints>b__9_1  @ VA 0xE19674 (file offset 0xE15674)
// il2cpp signature: bool Bedroom___c___ShowHints_b__9_1 (Bedroom___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bedroom_<>c__<ShowHints>b__9_1(Bedroom___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a01a & 1) == 0) {
    __this = (Bedroom___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5958);
    bRam000000000205a01a = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_5958,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== Bedroom.<>c$$<ShowHints>b__9_2  @ VA 0xE196C8 (file offset 0xE156C8)
// il2cpp signature: bool Bedroom___c___ShowHints_b__9_2 (Bedroom___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bedroom_<>c__<ShowHints>b__9_2(Bedroom___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a01b & 1) == 0) {
    __this = (Bedroom___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5958);
    bRam000000000205a01b = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_5958,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== Bedroom.<ShowHints>d__9$$System.IDisposable.Dispose  @ VA 0xE1971C (file offset 0xE1571C)
// il2cpp signature: void Bedroom__ShowHints_d__9__System_IDisposable_Dispose (Bedroom__ShowHints_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom_<ShowHints>d__9__System_IDisposable_Dispose
               (Bedroom__ShowHints_d__9_o *__this,MethodInfo *method)

{
  return;
}



// ===== Bedroom.<ShowHints>d__9$$MoveNext  @ VA 0xE19720 (file offset 0xE15720)
// il2cpp signature: bool Bedroom__ShowHints_d__9__MoveNext (Bedroom__ShowHints_d__9_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bedroom_<ShowHints>d__9__MoveNext(Bedroom__ShowHints_d__9_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitWhile_o *__this_00;
  Il2CppObject *pIVar3;
  MethodInfo *extraout_x1;
  int32_t iVar4;
  long lVar5;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar6;
  System_Func_TSource__bool__o *pSVar7;
  System_Func_bool__o *predicate;
  
  if ((bRam000000000205a01c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed73d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_<>c_<ShowHints>b__9_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_<>c_<ShowHints>b__9_1__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bedroom_<>c_<ShowHints>b__9_2__);
    il2cpp_codegen_initialize_runtime_metadata(&Bedroom_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitWhile_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6835);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2577);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2575);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2576);
    bRam000000000205a01c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 < 4) {
    if (iVar1 - 1U < 2) {
      (__this->fields).__1__state = -1;
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[3].monitor != (void *)0x0)) &&
         (lVar5 = *(long *)((long)pIVar3[3].monitor + 0x18), lVar5 != 0)) {
        if (*(char *)(lVar5 + 0xb1) == '\0') {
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
          goto LAB_00e19dcc;
          if (*(char *)(lVar5 + 0x1c) == '\0') {
            bVar2 = UnityEngine_AudioListener__get_pause((MethodInfo *)0x0);
            if (!bVar2) {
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
              if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) ==
                  (MessageManager_o *)0x0) goto LAB_00e19dcc;
              MessageManager__ShowMessage
                        ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
                         _StringLiteral_2576,(MethodInfo *)0x0);
            }
            __this_00 = (UnityEngine_WaitWhile_o *)0x0;
            iVar4 = 2;
            goto LAB_00e19db0;
          }
        }
        if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = *(System_Func_bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x10);
        if (predicate == (System_Func_bool__o *)0x0) {
          if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = (System_Func_bool__o *)il2cpp_codegen_object_new(_DAT_01ed73d8);
          System_Func<__Il2CppFullySharedGenericType>___ctor();
          *(System_Func_bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x10) = predicate;
        }
        __this_00 = (UnityEngine_WaitWhile_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitWhile_TypeInfo);
        UnityEngine_WaitWhile___ctor(__this_00,predicate,(MethodInfo *)0x0);
        iVar4 = 3;
        goto LAB_00e19db0;
      }
    }
    else {
      if (iVar1 != 0) {
        if (iVar1 != 3) {
          return false;
        }
        (__this->fields).__1__state = -1;
        __this_00 = (UnityEngine_WaitWhile_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
        UnityEngine_WaitForSeconds___ctor
                  ((UnityEngine_WaitForSeconds_o *)__this_00,1.0,(MethodInfo *)0x0);
        iVar4 = 4;
LAB_00e19db0:
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = iVar4;
        return true;
      }
      (__this->fields).__1__state = -1;
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[8].klass != (Il2CppClass *)0x0)) {
        TargetManager__Done((TargetManager_o *)pIVar3[8].klass,_StringLiteral_6835,(MethodInfo *)0x0
                           );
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
          bVar2 = SettingsManager__get_HintTraining
                            ((SettingsManager_o *)
                             **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),(MethodInfo *)0x0);
          if (bVar2) {
            return false;
          }
          __this_00 = (UnityEngine_WaitWhile_o *)
                      il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
          UnityEngine_WaitForSeconds___ctor
                    ((UnityEngine_WaitForSeconds_o *)__this_00,1.0,(MethodInfo *)0x0);
          iVar4 = 1;
          goto LAB_00e19db0;
        }
      }
    }
  }
  else if (iVar1 - 4U < 2) {
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[4].klass != (Il2CppClass *)0x0)) {
      pSVar6 = (System_Collections_Generic_IEnumerable_TSource__o *)
               ((pIVar3[4].klass)->_1).byval_arg.data;
      if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar7 = *(System_Func_TSource__bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x18);
      if (pSVar7 == (System_Func_TSource__bool__o *)0x0) {
        if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar7 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x18) = pSVar7;
      }
      bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        (pSVar6,pSVar7,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
      if (bVar2) {
        __this_00 = (UnityEngine_WaitWhile_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor
                  ((UnityEngine_WaitForSeconds_o *)__this_00,1.0,(MethodInfo *)0x0);
        iVar4 = 6;
        goto LAB_00e19db0;
      }
      bVar2 = UnityEngine_AudioListener__get_pause((MethodInfo *)0x0);
      if (!bVar2) {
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
        if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) == (MessageManager_o *)0x0)
        goto LAB_00e19dcc;
        MessageManager__ShowMessage
                  ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_2575,
                   (MethodInfo *)0x0);
      }
      __this_00 = (UnityEngine_WaitWhile_o *)0x0;
      iVar4 = 5;
      goto LAB_00e19db0;
    }
  }
  else {
    if (1 < iVar1 - 6U) {
      return false;
    }
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[4].klass != (Il2CppClass *)0x0)) {
      pSVar6 = (System_Collections_Generic_IEnumerable_TSource__o *)
               ((pIVar3[4].klass)->_1).byval_arg.data;
      if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar7 = *(System_Func_TSource__bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x20);
      if (pSVar7 == (System_Func_TSource__bool__o *)0x0) {
        if (*(int *)(_Bedroom_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar7 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__bool__o **)(*(long *)(_Bedroom_<>c_TypeInfo + 0xb8) + 0x20) = pSVar7;
      }
      bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        (pSVar6,pSVar7,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
      if (!bVar2) {
        return false;
      }
      bVar2 = UnityEngine_AudioListener__get_pause((MethodInfo *)0x0);
      if (!bVar2) {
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
        if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) == (MessageManager_o *)0x0)
        goto LAB_00e19dcc;
        MessageManager__ShowMessage
                  ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_2577,
                   (MethodInfo *)0x0);
      }
      __this_00 = (UnityEngine_WaitWhile_o *)0x0;
      iVar4 = 7;
      goto LAB_00e19db0;
    }
  }
LAB_00e19dcc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bedroom.<ShowHints>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE19DD0 (file offset 0xE15DD0)
// il2cpp signature: Il2CppObject* Bedroom__ShowHints_d__9__System_Collections_Generic_IEnumerator_System_Object__get_Current (Bedroom__ShowHints_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Bedroom_<ShowHints>d__9__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Bedroom__ShowHints_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Bedroom.<ShowHints>d__9$$System.Collections.IEnumerator.Reset  @ VA 0xE19DD8 (file offset 0xE15DD8)
// il2cpp signature: void Bedroom__ShowHints_d__9__System_Collections_IEnumerator_Reset (Bedroom__ShowHints_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bedroom_<ShowHints>d__9__System_Collections_IEnumerator_Reset
               (Bedroom__ShowHints_d__9_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Bedroom_<ShowHints>d__9_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Bedroom.<ShowHints>d__9$$System.Collections.IEnumerator.get_Current  @ VA 0xE19E10 (file offset 0xE15E10)
// il2cpp signature: Il2CppObject* Bedroom__ShowHints_d__9__System_Collections_IEnumerator_get_Current (Bedroom__ShowHints_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Bedroom_<ShowHints>d__9__System_Collections_IEnumerator_get_Current
          (Bedroom__ShowHints_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


