// Ghidra 11.4.2 decompilation of IL2CPP class LabyrinthChase from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LabyrinthChase$$Start  @ VA 0xE1E358 (file offset 0xE1A358)
// il2cpp signature: void LabyrinthChase__Start (LabyrinthChase_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase__Start(LabyrinthChase_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  MethodInfo *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a04b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LabyrinthChase_CutsceneStopped__);
    bRam000000000205a04b = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LabyrinthChase$$OnTriggerEnter  @ VA 0xE1E3E8 (file offset 0xE1A3E8)
// il2cpp signature: void LabyrinthChase__OnTriggerEnter (LabyrinthChase_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase__OnTriggerEnter
               (LabyrinthChase_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  Enemy_o *pEVar3;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a04c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8084);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a04c = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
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
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActiveOnlyCamera
                  ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
          pEVar3 = EnemyManager__CreateForCutscene
                             ((EnemyManager_o *)pIVar2[4].monitor,1,0,(MethodInfo *)0x0);
          __this_00 = (__this->fields).director;
          (__this->fields)._enemy = pEVar3;
          if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
            UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
            routine = LabyrinthChase__ClownScream(__this,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
            pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[7].klass != (Il2CppClass *)0x0)) {
              SoundManager__Play((SoundManager_o *)pIVar2[7].klass,_StringLiteral_8084,
                                 (MethodInfo *)0x0);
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



// ===== LabyrinthChase$$ClownScream  @ VA 0xE1E580 (file offset 0xE1A580)
// il2cpp signature: System_Collections_IEnumerator_o* LabyrinthChase__ClownScream (LabyrinthChase_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LabyrinthChase__ClownScream(LabyrinthChase_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a04e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LabyrinthChase_<ClownScream>d__6_TypeInfo);
    bRam000000000205a04e = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LabyrinthChase_<ClownScream>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LabyrinthChase$$CutsceneStopped  @ VA 0xE1E5E0 (file offset 0xE1A5E0)
// il2cpp signature: void LabyrinthChase__CutsceneStopped (LabyrinthChase_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase__CutsceneStopped
               (LabyrinthChase_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a04d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3161);
    bRam000000000205a04d = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__RotateOnClown
              ((PlayerManager_o *)pIVar1[3].monitor,(__this->fields)._enemy,0.0,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((MusicManager_o *)pIVar1[6].monitor != (MusicManager_o *)0x0)) {
        MusicManager__Play((MusicManager_o *)pIVar1[6].monitor,_StringLiteral_3161,false,
                           (MethodInfo *)0x0);
        __this_00 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LabyrinthChase.<ClownScream>d__6$$.ctor  @ VA 0xE1E6B8 (file offset 0xE1A6B8)
// il2cpp signature: void LabyrinthChase__ClownScream_d__6___ctor (LabyrinthChase__ClownScream_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase_<ClownScream>d__6___ctor
               (LabyrinthChase__ClownScream_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LabyrinthChase$$.ctor  @ VA 0xE1E6E0 (file offset 0xE1A6E0)
// il2cpp signature: void LabyrinthChase___ctor (LabyrinthChase_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase___ctor(LabyrinthChase_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LabyrinthChase.<ClownScream>d__6$$System.IDisposable.Dispose  @ VA 0xE1E6E8 (file offset 0xE1A6E8)
// il2cpp signature: void LabyrinthChase__ClownScream_d__6__System_IDisposable_Dispose (LabyrinthChase__ClownScream_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase_<ClownScream>d__6__System_IDisposable_Dispose
               (LabyrinthChase__ClownScream_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== LabyrinthChase.<ClownScream>d__6$$MoveNext  @ VA 0xE1E6EC (file offset 0xE1A6EC)
// il2cpp signature: bool LabyrinthChase__ClownScream_d__6__MoveNext (LabyrinthChase__ClownScream_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LabyrinthChase_<ClownScream>d__6__MoveNext
               (LabyrinthChase__ClownScream_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  Il2CppObject *pIVar3;
  UnityEngine_WaitForSeconds_o *pUVar4;
  LabyrinthEnemyState_o *newState;
  CameraShake_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo_F25B98 *in_x4;
  int32_t iVar5;
  LabyrinthChase_o *pLVar6;
  Enemy_o *pEVar7;
  long lVar8;
  StateMachine_Enemy__o *__this_01;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_14;
  
  if ((bRam000000000205a04f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a04f = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pUVar4 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar4,2.1,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar4;
      (__this->fields).__1__state = 1;
      return true;
    }
    if (iVar1 != 1) {
      return false;
    }
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) &&
       ((EnemyManager_o *)pIVar3[4].monitor != (EnemyManager_o *)0x0)) {
      EnemyManager__Scream((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
      pUVar4 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar4,1.0,(MethodInfo *)0x0);
      iVar5 = 2;
      (__this->fields).__2__current = (Il2CppObject *)pUVar4;
LAB_00e1e978:
      (__this->fields).__1__state = iVar5;
      return true;
    }
  }
  else {
    pLVar6 = (__this->fields).__4__this;
    if (iVar1 == 2) {
      (__this->fields).__1__state = -1;
      if ((pLVar6 != (LabyrinthChase_o *)0x0) &&
         (__this_00 = (pLVar6->fields).cameraShake, __this_00 != (CameraShake_o *)0x0)) {
        CameraShake__ShakeCamera(__this_00,0.07,1.4,method);
        pUVar4 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar4,1.8,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar4;
        iVar5 = 3;
        goto LAB_00e1e978;
      }
    }
    else {
      if (iVar1 != 3) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if ((pLVar6 != (LabyrinthChase_o *)0x0) &&
         (pEVar7 = (pLVar6->fields)._enemy, pEVar7 != (Enemy_o *)0x0)) {
        __this_01 = (pEVar7->fields)._StateMachine_k__BackingField;
        newState = LabyrinthEnemyState__get_Instanse((MethodInfo *)0x0);
        if (__this_01 != (StateMachine_Enemy__o *)0x0) {
          StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                    ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                     _Method_StateMachine<Enemy>_ChangeState__);
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 != (Il2CppObject *)0x0) &&
             ((EnemyManager_o *)pIVar3[4].monitor != (EnemyManager_o *)0x0)) {
            bVar2 = EnemyManager__Off((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
            if (bVar2) {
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
              lVar8 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
              if ((lVar8 == 0) || (__this_02 == (EventManager_o *)0x0)) goto LAB_00e1e98c;
              uStack_14 = 0;
              eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
              eventParam.klass =
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                   &stack0xffffffffffffffec;
              EventManager__SendEvent<__Il2CppFullySharedGenericType>
                        (__this_02,*(System_String_o **)(lVar8 + 0xa0),eventParam,in_x4);
            }
            return false;
          }
        }
      }
    }
  }
LAB_00e1e98c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LabyrinthChase.<ClownScream>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE1E9F4 (file offset 0xE1A9F4)
// il2cpp signature: Il2CppObject* LabyrinthChase__ClownScream_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (LabyrinthChase__ClownScream_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LabyrinthChase_<ClownScream>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LabyrinthChase__ClownScream_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LabyrinthChase.<ClownScream>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE1E9FC (file offset 0xE1A9FC)
// il2cpp signature: void LabyrinthChase__ClownScream_d__6__System_Collections_IEnumerator_Reset (LabyrinthChase__ClownScream_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthChase_<ClownScream>d__6__System_Collections_IEnumerator_Reset
               (LabyrinthChase__ClownScream_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_LabyrinthChase_<ClownScream>d__6_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LabyrinthChase.<ClownScream>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE1EA34 (file offset 0xE1AA34)
// il2cpp signature: Il2CppObject* LabyrinthChase__ClownScream_d__6__System_Collections_IEnumerator_get_Current (LabyrinthChase__ClownScream_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LabyrinthChase_<ClownScream>d__6__System_Collections_IEnumerator_get_Current
          (LabyrinthChase__ClownScream_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


