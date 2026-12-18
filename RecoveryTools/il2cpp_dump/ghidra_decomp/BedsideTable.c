// Ghidra 11.4.2 decompilation of IL2CPP class BedsideTable from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BedsideTable$$Start  @ VA 0xE274B4 (file offset 0xE234B4)
// il2cpp signature: void BedsideTable__Start (BedsideTable_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable__Start(BedsideTable_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  MethodInfo *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a0d5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BedsideTable_CutsceneStopped__);
    bRam000000000205a0d5 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  __this_00 = (__this->fields)._director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BedsideTable$$Operate  @ VA 0xE276F8 (file offset 0xE236F8)
// il2cpp signature: bool BedsideTable__Operate (BedsideTable_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BedsideTable__Operate(BedsideTable_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  BedsideTable_o *__this_01;
  System_Collections_IEnumerator_o *routine;
  InventoryCell_o *extraout_x1;
  MethodInfo *method_00;
  System_Boolean_array *pSVar3;
  Il2CppClass *__this_02;
  
  if ((bRam000000000205a0d6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15803);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1993);
    bRam000000000205a0d6 = 1;
    item = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,item);
  }
  UnityEngine_Debug__Log(_StringLiteral_15803,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_02 = pIVar1[5].klass;
    pUVar2 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_02 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_1993,pUVar2,false,
                         (MethodInfo *)0x0);
      pUVar2 = (__this->fields).objectToShow;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar1 != (Il2CppObject *)0x0) &&
           ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
          PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,false,(MethodInfo *)0x0);
          pSVar3 = (__this->fields).super.usedList;
          if (pSVar3 != (System_Boolean_array *)0x0) {
            if ((int)pSVar3->max_length == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            __this_00 = (__this->fields)._director;
            pSVar3->m_Items[0] = true;
            if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
              UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
              routine = BedsideTable__LoadEndScene(__this_01,method_00);
              UnityEngine_MonoBehaviour__StartCoroutine
                        ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
              return true;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BedsideTable$$LoadEndScene  @ VA 0xE27844 (file offset 0xE23844)
// il2cpp signature: System_Collections_IEnumerator_o* BedsideTable__LoadEndScene (BedsideTable_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BedsideTable__LoadEndScene(BedsideTable_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0d8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BedsideTable_<LoadEndScene>d__6_TypeInfo);
    bRam000000000205a0d8 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BedsideTable_<LoadEndScene>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BedsideTable$$CutsceneStopped  @ VA 0xE2789C (file offset 0xE2389C)
// il2cpp signature: void BedsideTable__CutsceneStopped (BedsideTable_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable__CutsceneStopped
               (BedsideTable_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_00;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_01;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1_02;
  long lVar2;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a0d7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a0d7 = 1;
    obj = extraout_x1;
  }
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,obj);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar2 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar2 + 0x78),(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((LevelManager_o *)pIVar1[5].monitor != (LevelManager_o *)0x0)) {
      LevelManager__StartFinalScene((LevelManager_o *)pIVar1[5].monitor,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BedsideTable.<LoadEndScene>d__6$$.ctor  @ VA 0xE279A0 (file offset 0xE239A0)
// il2cpp signature: void BedsideTable__LoadEndScene_d__6___ctor (BedsideTable__LoadEndScene_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable_<LoadEndScene>d__6___ctor
               (BedsideTable__LoadEndScene_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BedsideTable$$.ctor  @ VA 0xE279C8 (file offset 0xE239C8)
// il2cpp signature: void BedsideTable___ctor (BedsideTable_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable___ctor(BedsideTable_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0d9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0d9 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BedsideTable.<LoadEndScene>d__6$$System.IDisposable.Dispose  @ VA 0xE27A38 (file offset 0xE23A38)
// il2cpp signature: void BedsideTable__LoadEndScene_d__6__System_IDisposable_Dispose (BedsideTable__LoadEndScene_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable_<LoadEndScene>d__6__System_IDisposable_Dispose
               (BedsideTable__LoadEndScene_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== BedsideTable.<LoadEndScene>d__6$$MoveNext  @ VA 0xE27A3C (file offset 0xE23A3C)
// il2cpp signature: bool BedsideTable__LoadEndScene_d__6__MoveNext (BedsideTable__LoadEndScene_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BedsideTable_<LoadEndScene>d__6__MoveNext
               (BedsideTable__LoadEndScene_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  Il2CppObject *pIVar3;
  LevelManager_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  int32_t level;
  MethodInfo *extraout_x1;
  long lVar4;
  
  if ((bRam000000000205a0da & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a0da = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_01,7.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
    goto LAB_00e27f30;
  }
  if (iVar1 != 1) goto LAB_00e27f30;
  (__this->fields).__1__state = -1;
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
  if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
      (GeneralProgressManager_o *)0x0) goto LAB_00e27f48;
  bVar2 = GeneralProgressManager__IsCompletedGame
                    ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),0,
                     (MethodInfo *)0x0);
  if (bVar2) {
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
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e27f48;
    if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) != 1) goto LAB_00e27be8;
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
       (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 == 0)) goto LAB_00e27f48;
    if (*(char *)(lVar4 + 0x24) != '\0') goto LAB_00e27be8;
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
    if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
        (GeneralProgressManager_o *)0x0) goto LAB_00e27f48;
    GeneralProgressManager__AddOpenedEnding
              ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),9,
               (MethodInfo *)0x0);
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 == (Il2CppObject *)0x0) ||
       (__this_00 = (LevelManager_o *)pIVar3[5].monitor, __this_00 == (LevelManager_o *)0x0))
    goto LAB_00e27f48;
    level = 9;
  }
  else {
LAB_00e27be8:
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
    if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
        (GeneralProgressManager_o *)0x0) goto LAB_00e27f48;
    bVar2 = GeneralProgressManager__get_AllJacks
                      ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),
                       (MethodInfo *)0x0);
    if (bVar2) {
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
      if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e27f48;
      if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 3) {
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
        if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
            (GeneralProgressManager_o *)0x0) goto LAB_00e27f48;
        GeneralProgressManager__AddOpenedEnding
                  ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),8,
                   (MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 == (Il2CppObject *)0x0) ||
           (__this_00 = (LevelManager_o *)pIVar3[5].monitor, __this_00 == (LevelManager_o *)0x0))
        goto LAB_00e27f48;
        level = 8;
        goto LAB_00e27f28;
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
    if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
       (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 == 0)) goto LAB_00e27f48;
    if (*(char *)(lVar4 + 0x24) == '\0') {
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
      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
          (GeneralProgressManager_o *)0x0) goto LAB_00e27f48;
      GeneralProgressManager__AddOpenedEnding
                ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),6,
                 (MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) ||
         (__this_00 = (LevelManager_o *)pIVar3[5].monitor, __this_00 == (LevelManager_o *)0x0))
      goto LAB_00e27f48;
      level = 6;
    }
    else {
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
      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
          (GeneralProgressManager_o *)0x0) {
LAB_00e27f48:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      GeneralProgressManager__AddOpenedEnding
                ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),5,
                 (MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) ||
         (__this_00 = (LevelManager_o *)pIVar3[5].monitor, __this_00 == (LevelManager_o *)0x0))
      goto LAB_00e27f48;
      level = 5;
    }
  }
LAB_00e27f28:
  LevelManager__LoadFinalSceneAsync(__this_00,level,(MethodInfo *)0x0);
LAB_00e27f30:
  return iVar1 == 0;
}



// ===== BedsideTable.<LoadEndScene>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE27F4C (file offset 0xE23F4C)
// il2cpp signature: Il2CppObject* BedsideTable__LoadEndScene_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (BedsideTable__LoadEndScene_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BedsideTable_<LoadEndScene>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BedsideTable__LoadEndScene_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BedsideTable.<LoadEndScene>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE27F54 (file offset 0xE23F54)
// il2cpp signature: void BedsideTable__LoadEndScene_d__6__System_Collections_IEnumerator_Reset (BedsideTable__LoadEndScene_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedsideTable_<LoadEndScene>d__6__System_Collections_IEnumerator_Reset
               (BedsideTable__LoadEndScene_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_BedsideTable_<LoadEndScene>d__6_System_Collections_IEnumerator_Reset__)
  ;
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BedsideTable.<LoadEndScene>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE27F8C (file offset 0xE23F8C)
// il2cpp signature: Il2CppObject* BedsideTable__LoadEndScene_d__6__System_Collections_IEnumerator_get_Current (BedsideTable__LoadEndScene_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BedsideTable_<LoadEndScene>d__6__System_Collections_IEnumerator_get_Current
          (BedsideTable__LoadEndScene_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


