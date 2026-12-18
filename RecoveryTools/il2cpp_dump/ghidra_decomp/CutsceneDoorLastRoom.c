// Ghidra 11.4.2 decompilation of IL2CPP class CutsceneDoorLastRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CutsceneDoorLastRoom$$Start  @ VA 0xE2FC68 (file offset 0xE2BC68)
// il2cpp signature: void CutsceneDoorLastRoom__Start (CutsceneDoorLastRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom__Start(CutsceneDoorLastRoom_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Action_PlayableDirector__o *value;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Transform_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_Playables_PlayableDirector_o *pUStack_28;
  
  if ((bRam000000000205a145 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CutsceneDoorLastRoom_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<PlayableDirector>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6012);
    bRam000000000205a145 = 1;
  }
  pUVar2 = (__this->fields).timeline;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    uVar1 = _DAT_01ed5da0;
    (__this->fields)._director = pUStack_28;
    value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(uVar1,UVar4.monitor);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pUStack_28 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__add_stopped(pUStack_28,value,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_GameObject__FindGameObjectWithTag(_StringLiteral_6012,(MethodInfo *)0x0);
      if (((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
          (pUVar3 = UnityEngine_GameObject__get_transform(pUVar2,(MethodInfo *)0x0),
          pUVar3 != (UnityEngine_Transform_o *)0x0)) &&
         (__this_00 = UnityEngine_Transform__GetChild(pUVar3,0,(MethodInfo *)0x0),
         __this_00 != (UnityEngine_Transform_o *)0x0)) {
        pUVar2 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
        (__this->fields)._roomLast = pUVar2;
        pUVar3 = UnityEngine_Transform__GetChild(pUVar3,1,(MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
          pUVar2 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0);
          (__this->fields)._lastDoor = pUVar2;
          if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CutsceneDoorLastRoom$$Operate  @ VA 0xE2FDA8 (file offset 0xE2BDA8)
// il2cpp signature: void CutsceneDoorLastRoom__Operate (CutsceneDoorLastRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom__Operate(CutsceneDoorLastRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Material_o *__this_01;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a146 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_11133);
    bRam000000000205a146 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,false,(MethodInfo *)0x0);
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
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar2 != 0) && (__this_02 != (EventManager_o *)0x0)) {
      uStack_24 = 0;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_02,*(System_String_o **)(lVar2 + 0x90),eventParam,in_x4);
      __this_00 = (__this->fields)._director;
      if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
        UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
        routine = CutsceneDoorLastRoom__ShowRoom(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        __this_01 = UnityEngine_RenderSettings__get_skybox((MethodInfo *)0x0);
        if (__this_01 != (UnityEngine_Material_o *)0x0) {
          UnityEngine_Material__SetFloat(__this_01,_StringLiteral_11133,-90.0,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CutsceneDoorLastRoom$$ShowRoom  @ VA 0xE2FF38 (file offset 0xE2BF38)
// il2cpp signature: System_Collections_IEnumerator_o* CutsceneDoorLastRoom__ShowRoom (CutsceneDoorLastRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
CutsceneDoorLastRoom__ShowRoom(CutsceneDoorLastRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a148 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CutsceneDoorLastRoom_<ShowRoom>d__11_TypeInfo);
    bRam000000000205a148 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_CutsceneDoorLastRoom_<ShowRoom>d__11_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== CutsceneDoorLastRoom$$CutsceneStopped  @ VA 0xE2FF98 (file offset 0xE2BF98)
// il2cpp signature: void CutsceneDoorLastRoom__CutsceneStopped (CutsceneDoorLastRoom_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom__CutsceneStopped
               (CutsceneDoorLastRoom_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Camera_o *pUVar3;
  PlayerManager_o *__this_00;
  
  if ((bRam000000000205a147 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a147 = 1;
  }
  pUVar1 = (__this->fields)._lastDoor;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       (pUVar3 = (__this->fields).cutCamera, pUVar3 != (UnityEngine_Camera_o *)0x0)) {
      __this_00 = (PlayerManager_o *)pIVar2[3].monitor;
      pUVar1 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0);
      if (__this_00 != (PlayerManager_o *)0x0) {
        PlayerManager__MoveToObject(__this_00,pUVar1,(MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
          PlayerManager__SetActive((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).cutCamera;
          if (pUVar3 != (UnityEngine_Camera_o *)0x0) {
            UnityEngine_Behaviour__set_enabled
                      ((UnityEngine_Behaviour_o *)pUVar3,false,(MethodInfo *)0x0);
            pUVar1 = (__this->fields).lastScene;
            if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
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



// ===== CutsceneDoorLastRoom$$Unlock  @ VA 0xE3006C (file offset 0xE2C06C)
// il2cpp signature: void CutsceneDoorLastRoom__Unlock (CutsceneDoorLastRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom__Unlock(CutsceneDoorLastRoom_o *__this,MethodInfo *method)

{
  (__this->fields).Locked = false;
  return;
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$.ctor  @ VA 0xE30074 (file offset 0xE2C074)
// il2cpp signature: void CutsceneDoorLastRoom__ShowRoom_d__11___ctor (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom_<ShowRoom>d__11___ctor
               (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== CutsceneDoorLastRoom$$.ctor  @ VA 0xE3009C (file offset 0xE2C09C)
// il2cpp signature: void CutsceneDoorLastRoom___ctor (CutsceneDoorLastRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom___ctor(CutsceneDoorLastRoom_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$System.IDisposable.Dispose  @ VA 0xE300A4 (file offset 0xE2C0A4)
// il2cpp signature: void CutsceneDoorLastRoom__ShowRoom_d__11__System_IDisposable_Dispose (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom_<ShowRoom>d__11__System_IDisposable_Dispose
               (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,MethodInfo *method)

{
  return;
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$MoveNext  @ VA 0xE300A8 (file offset 0xE2C0A8)
// il2cpp signature: bool CutsceneDoorLastRoom__ShowRoom_d__11__MoveNext (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CutsceneDoorLastRoom_<ShowRoom>d__11__MoveNext
               (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *pUVar2;
  UnityEngine_Camera_o *__this_00;
  CutsceneDoorLastRoom_o *pCVar3;
  undefined1 auVar4 [16];
  
  auVar4._8_8_ = method;
  auVar4._0_8_ = __this;
  if ((bRam000000000205a149 & 1) == 0) {
    auVar4 = il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a149 = 1;
  }
  __this_00 = auVar4._0_8_;
  iVar1 = (__this->fields).__1__state;
  pCVar3 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if ((pCVar3 == (CutsceneDoorLastRoom_o *)0x0) ||
       (__this_00 = (pCVar3->fields).cutCamera, __this_00 == (UnityEngine_Camera_o *)0x0))
    goto LAB_00e301b0;
    UnityEngine_Camera__set_clearFlags(__this_00,1,(MethodInfo *)0x0);
  }
  else {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((pCVar3 != (CutsceneDoorLastRoom_o *)0x0) &&
         (__this_00 = (UnityEngine_Camera_o *)(pCVar3->fields)._roomLast,
         __this_00 != (UnityEngine_Camera_o *)0x0)) {
        UnityEngine_GameObject__SetActive
                  ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
        pUVar2 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar2,0.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar2;
        (__this->fields).__1__state = 2;
        return true;
      }
LAB_00e301b0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00,auVar4._8_8_);
    }
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pUVar2 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar2,1.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar2;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
  return false;
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE301B4 (file offset 0xE2C1B4)
// il2cpp signature: Il2CppObject* CutsceneDoorLastRoom__ShowRoom_d__11__System_Collections_Generic_IEnumerator_System_Object__get_Current (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoorLastRoom_<ShowRoom>d__11__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$System.Collections.IEnumerator.Reset  @ VA 0xE301BC (file offset 0xE2C1BC)
// il2cpp signature: void CutsceneDoorLastRoom__ShowRoom_d__11__System_Collections_IEnumerator_Reset (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CutsceneDoorLastRoom_<ShowRoom>d__11__System_Collections_IEnumerator_Reset
               (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_CutsceneDoorLastRoom_<ShowRoom>d__11_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== CutsceneDoorLastRoom.<ShowRoom>d__11$$System.Collections.IEnumerator.get_Current  @ VA 0xE301F4 (file offset 0xE2C1F4)
// il2cpp signature: Il2CppObject* CutsceneDoorLastRoom__ShowRoom_d__11__System_Collections_IEnumerator_get_Current (CutsceneDoorLastRoom__ShowRoom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CutsceneDoorLastRoom_<ShowRoom>d__11__System_Collections_IEnumerator_get_Current
          (CutsceneDoorLastRoom__ShowRoom_d__11_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


