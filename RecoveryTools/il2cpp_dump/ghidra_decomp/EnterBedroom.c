// Ghidra 11.4.2 decompilation of IL2CPP class EnterBedroom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnterBedroom$$Start  @ VA 0xE1D014 (file offset 0xE19014)
// il2cpp signature: void EnterBedroom__Start (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__Start(EnterBedroom_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  UnityEngine_Events_UnityEvent_o *__this_01;
  
  if ((bRam000000000205a03e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnterBedroom_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnterBedroom_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a03e = 1;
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



// ===== EnterBedroom$$OnApplicationQuit  @ VA 0xE1D108 (file offset 0xE19108)
// il2cpp signature: void EnterBedroom__OnApplicationQuit (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__OnApplicationQuit(EnterBedroom_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== EnterBedroom$$OnEnable  @ VA 0xE1D114 (file offset 0xE19114)
// il2cpp signature: void EnterBedroom__OnEnable (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__OnEnable(EnterBedroom_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a03f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnterBedroom_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a03f = 1;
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
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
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



// ===== EnterBedroom$$OnDisable  @ VA 0xE1D240 (file offset 0xE19240)
// il2cpp signature: void EnterBedroom__OnDisable (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__OnDisable(EnterBedroom_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a040 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnterBedroom_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a040 = 1;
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
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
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



// ===== EnterBedroom$$OnPlayerHiding  @ VA 0xE1D384 (file offset 0xE19384)
// il2cpp signature: void EnterBedroom__OnPlayerHiding (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__OnPlayerHiding(EnterBedroom_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  Enemy_o *pEVar2;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  long lVar4;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a041 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a041 = 1;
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
     (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
    if (*(char *)(lVar4 + 0x1c) != '\0') {
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
      pEVar2 = EnemyManager__CreateForCutscene
                         ((EnemyManager_o *)pIVar1[4].monitor,(__this->fields).startPoint,0,
                          (MethodInfo *)0x0);
      (__this->fields)._enemy = pEVar2;
      routine = EnterBedroom__MoveClown(__this,method_00);
      pUVar3 = UnityEngine_MonoBehaviour__StartCoroutine
                         ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      __this_00 = (__this->fields).director;
      (__this->fields)._moveClown = pUVar3;
      if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
        UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBedroom$$MoveClown  @ VA 0xE1D49C (file offset 0xE1949C)
// il2cpp signature: System_Collections_IEnumerator_o* EnterBedroom__MoveClown (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EnterBedroom__MoveClown(EnterBedroom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a042 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EnterBedroom_<MoveClown>d__14_TypeInfo);
    bRam000000000205a042 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_EnterBedroom_<MoveClown>d__14_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EnterBedroom.<MoveClown>d__14$$.ctor  @ VA 0xE1D4FC (file offset 0xE194FC)
// il2cpp signature: void EnterBedroom__MoveClown_d__14___ctor (EnterBedroom__MoveClown_d__14_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom_<MoveClown>d__14___ctor
               (EnterBedroom__MoveClown_d__14_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== EnterBedroom$$CutsceneStopped  @ VA 0xE1D524 (file offset 0xE19524)
// il2cpp signature: void EnterBedroom__CutsceneStopped (EnterBedroom_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__CutsceneStopped
               (EnterBedroom_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar1;
  long lVar2;
  
  if ((bRam000000000205a043 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5078);
    bRam000000000205a043 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
    EnemyManager__Remove((EnemyManager_o *)pIVar1[4].monitor,(MethodInfo *)0x0);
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
    method_00 = _Method_Singleton<GameManager>_get_Instance__;
    if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      *(undefined1 *)(lVar2 + 0x1c) = 1;
      pIVar1 = Singleton<object>__get_Instance(method_00);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
        HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_5078,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBedroom$$OnSkipClick  @ VA 0xE1D624 (file offset 0xE19624)
// il2cpp signature: void EnterBedroom__OnSkipClick (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom__OnSkipClick(EnterBedroom_o *__this,MethodInfo *method)

{
  UnityEngine_Playables_PlayableAsset_o *pUVar1;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Coroutine_o *routine;
  UnityEngine_Playables_PlayableDirector_o *__this_02;
  double value;
  
  routine = (__this->fields)._moveClown;
  if (routine == (UnityEngine_Coroutine_o *)0x0) {
    return;
  }
  UnityEngine_MonoBehaviour__StopCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  __this_02 = (__this->fields).director;
  if ((__this_02 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
     (pUVar1 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                         (__this_02,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_Playables_PlayableAsset_o *)0x0)) {
    value = (double)(*(pUVar1->klass->vtable)._7_get_duration.methodPtr)
                              (pUVar1,(pUVar1->klass->vtable)._7_get_duration.method);
    UnityEngine_Playables_PlayableDirector__set_time(__this_02,value,(MethodInfo *)0x0);
    __this_00 = (__this->fields).skip;
    if ((__this_00 != (UnityEngine_UI_Button_o *)0x0) &&
       (__this_01 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       __this_01 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBedroom$$.ctor  @ VA 0xE1D6A8 (file offset 0xE196A8)
// il2cpp signature: void EnterBedroom___ctor (EnterBedroom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom___ctor(EnterBedroom_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnterBedroom.<MoveClown>d__14$$System.IDisposable.Dispose  @ VA 0xE1D6B0 (file offset 0xE196B0)
// il2cpp signature: void EnterBedroom__MoveClown_d__14__System_IDisposable_Dispose (EnterBedroom__MoveClown_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom_<MoveClown>d__14__System_IDisposable_Dispose
               (EnterBedroom__MoveClown_d__14_o *__this,MethodInfo *method)

{
  return;
}



// ===== EnterBedroom.<MoveClown>d__14$$MoveNext  @ VA 0xE1D6B4 (file offset 0xE196B4)
// il2cpp signature: bool EnterBedroom__MoveClown_d__14__MoveNext (EnterBedroom__MoveClown_d__14_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnterBedroom_<MoveClown>d__14__MoveNext
               (EnterBedroom__MoveClown_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  Enemy_o *pEVar3;
  UnityEngine_Animator_o *pUVar4;
  UnityEngine_Transform_o *pUVar5;
  UnityEngine_WaitForSeconds_o *pUVar6;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_01;
  int32_t iVar7;
  EnterBedroom_o *pEVar8;
  UnityEngine_Vector3_o UVar9;
  UnityEngine_Behaviour_o *pUStack_28;
  
  if ((bRam000000000205a044 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AnimatorClownSpeedController>__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2771);
    bRam000000000205a044 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pEVar8 = (__this->fields).__4__this;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pUVar6 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar6,1.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar6;
      (__this->fields).__1__state = 1;
      return true;
    }
    if (iVar1 != 1) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((pEVar8 == (EnterBedroom_o *)0x0) ||
       (pEVar3 = (pEVar8->fields)._enemy, pEVar3 == (Enemy_o *)0x0)) goto LAB_00e1d8b4;
    Enemy__SetSpeed(pEVar3,(pEVar8->fields).clownSpeed,method);
    pEVar3 = (pEVar8->fields)._enemy;
    if ((pEVar3 == (Enemy_o *)0x0) ||
       (pUVar4 = (pEVar3->fields).animator, pUVar4 == (UnityEngine_Animator_o *)0x0))
    goto LAB_00e1d8b4;
    UnityEngine_Animator__SetBool(pUVar4,_StringLiteral_2771,false,(MethodInfo *)0x0);
    pEVar3 = (pEVar8->fields)._enemy;
    if ((pEVar3 == (Enemy_o *)0x0) ||
       (UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)pEVar3,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8),
       pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e1d8b4;
    UnityEngine_Behaviour__set_enabled(pUStack_28,false,(MethodInfo *)0x0);
    pEVar3 = (pEVar8->fields)._enemy;
    if ((pEVar3 == (Enemy_o *)0x0) ||
       (pUVar4 = (pEVar3->fields).animator, pUVar4 == (UnityEngine_Animator_o *)0x0))
    goto LAB_00e1d8b4;
    UnityEngine_Animator__set_speed(pUVar4,(pEVar8->fields).animatorSpeed,(MethodInfo *)0x0);
    pUVar5 = (pEVar8->fields).endPoint;
    if (pUVar5 == (UnityEngine_Transform_o *)0x0) goto LAB_00e1d8b4;
    pEVar3 = (pEVar8->fields)._enemy;
    UVar9 = UnityEngine_Transform__get_position(pUVar5,(MethodInfo *)0x0);
    if (pEVar3 == (Enemy_o *)0x0) goto LAB_00e1d8b4;
    Enemy__SetDestination(pEVar3,UVar9,method_00);
    method = extraout_x1_00;
  }
  else {
    if (iVar1 != 2) {
      if (iVar1 != 3) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if ((pEVar8 != (EnterBedroom_o *)0x0) &&
         (pUVar5 = (pEVar8->fields).startPoint, pUVar5 != (UnityEngine_Transform_o *)0x0)) {
        pEVar3 = (pEVar8->fields)._enemy;
        UVar9 = UnityEngine_Transform__get_position(pUVar5,(MethodInfo *)0x0);
        if (pEVar3 != (Enemy_o *)0x0) {
          Enemy__SetDestination(pEVar3,UVar9,method_01);
          return false;
        }
      }
      goto LAB_00e1d8b4;
    }
    (__this->fields).__1__state = -1;
    if (pEVar8 == (EnterBedroom_o *)0x0) goto LAB_00e1d8b4;
  }
  pEVar3 = (pEVar8->fields)._enemy;
  if (pEVar3 != (Enemy_o *)0x0) {
    bVar2 = Enemy__get_IsDestination(pEVar3,method);
    if (bVar2) {
      pUVar6 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar6,0.5,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar6;
      iVar7 = 3;
    }
    else {
      iVar7 = 2;
      (__this->fields).__2__current = (Il2CppObject *)0x0;
    }
    (__this->fields).__1__state = iVar7;
    return true;
  }
LAB_00e1d8b4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBedroom.<MoveClown>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE1D9BC (file offset 0xE199BC)
// il2cpp signature: Il2CppObject* EnterBedroom__MoveClown_d__14__System_Collections_Generic_IEnumerator_System_Object__get_Current (EnterBedroom__MoveClown_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnterBedroom_<MoveClown>d__14__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (EnterBedroom__MoveClown_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnterBedroom.<MoveClown>d__14$$System.Collections.IEnumerator.Reset  @ VA 0xE1D9C4 (file offset 0xE199C4)
// il2cpp signature: void EnterBedroom__MoveClown_d__14__System_Collections_IEnumerator_Reset (EnterBedroom__MoveClown_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBedroom_<MoveClown>d__14__System_Collections_IEnumerator_Reset
               (EnterBedroom__MoveClown_d__14_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_EnterBedroom_<MoveClown>d__14_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EnterBedroom.<MoveClown>d__14$$System.Collections.IEnumerator.get_Current  @ VA 0xE1D9FC (file offset 0xE199FC)
// il2cpp signature: Il2CppObject* EnterBedroom__MoveClown_d__14__System_Collections_IEnumerator_get_Current (EnterBedroom__MoveClown_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnterBedroom_<MoveClown>d__14__System_Collections_IEnumerator_get_Current
          (EnterBedroom__MoveClown_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


