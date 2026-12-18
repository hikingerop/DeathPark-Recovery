// Ghidra 11.4.2 decompilation of IL2CPP class MarkerFirstRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MarkerFirstRoom$$OnTriggerEnter  @ VA 0xE3BEE8 (file offset 0xE37EE8)
// il2cpp signature: void MarkerFirstRoom__OnTriggerEnter (MarkerFirstRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom__OnTriggerEnter
               (MarkerFirstRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1d8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15774);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1d8 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15774,(MethodInfo *)0x0);
      (__this->fields).playerInMarker = true;
      if ((__this->fields).firstRoomAgain == false) {
        routine = MarkerFirstRoom__ShowGraffity(__this,method_00);
      }
      else {
        routine = MarkerFirstRoom__CheckDoorVisible(__this,method_00);
      }
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFirstRoom$$ShowGraffity  @ VA 0xE3BFC4 (file offset 0xE37FC4)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFirstRoom__ShowGraffity (MarkerFirstRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFirstRoom__ShowGraffity(MarkerFirstRoom_o *__this,MethodInfo *method)

{
  MarkerFirstRoom__ShowGraffity_d__15_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1da & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFirstRoom_<ShowGraffity>d__15_TypeInfo);
    bRam000000000205a1da = 1;
    method = extraout_x1;
  }
  __this_00 = (MarkerFirstRoom__ShowGraffity_d__15_o *)
              il2cpp_codegen_object_new(_MarkerFirstRoom_<ShowGraffity>d__15_TypeInfo,method);
  MarkerFirstRoom_<ShowGraffity>d__15___ctor(__this_00,0,(MethodInfo *)0x0);
  if (__this_00 != (MarkerFirstRoom__ShowGraffity_d__15_o *)0x0) {
    (__this_00->fields).__4__this = __this;
    return (System_Collections_IEnumerator_o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFirstRoom$$CheckDoorVisible  @ VA 0xE3C02C (file offset 0xE3802C)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFirstRoom__CheckDoorVisible (MarkerFirstRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFirstRoom__CheckDoorVisible(MarkerFirstRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1db & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFirstRoom_<CheckDoorVisible>d__16_TypeInfo);
    bRam000000000205a1db = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerFirstRoom_<CheckDoorVisible>d__16_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerFirstRoom$$OnTriggerExit  @ VA 0xE3C08C (file offset 0xE3808C)
// il2cpp signature: void MarkerFirstRoom__OnTriggerExit (MarkerFirstRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom__OnTriggerExit
               (MarkerFirstRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1d9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1d9 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15758,(MethodInfo *)0x0);
      (__this->fields).playerInMarker = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$.ctor  @ VA 0xE3C134 (file offset 0xE38134)
// il2cpp signature: void MarkerFirstRoom__CheckDoorVisible_d__16___ctor (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<CheckDoorVisible>d__16___ctor
               (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFirstRoom$$RoomReset  @ VA 0xE3C15C (file offset 0xE3815C)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFirstRoom__RoomReset (MarkerFirstRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFirstRoom__RoomReset(MarkerFirstRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1dc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFirstRoom_<RoomReset>d__17_TypeInfo);
    bRam000000000205a1dc = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerFirstRoom_<RoomReset>d__17_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerFirstRoom.<RoomReset>d__17$$.ctor  @ VA 0xE3C1BC (file offset 0xE381BC)
// il2cpp signature: void MarkerFirstRoom__RoomReset_d__17___ctor (MarkerFirstRoom__RoomReset_d__17_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<RoomReset>d__17___ctor
               (MarkerFirstRoom__RoomReset_d__17_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFirstRoom$$СheckVisible  @ VA 0xE3C1E4 (file offset 0xE381E4)
// il2cpp signature: bool MarkerFirstRoom___heckVisible (MarkerFirstRoom_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFirstRoom__СheckVisible
               (MarkerFirstRoom_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a1dd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1dd = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
    bVar1 = PlayerManager__СheckVisible
                      ((PlayerManager_o *)pIVar2[3].monitor,target,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFirstRoom$$.ctor  @ VA 0xE3C244 (file offset 0xE38244)
// il2cpp signature: void MarkerFirstRoom___ctor (MarkerFirstRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom___ctor(MarkerFirstRoom_o *__this,MethodInfo *method)

{
  (__this->fields).scriptIsWorking = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$System.IDisposable.Dispose  @ VA 0xE3C254 (file offset 0xE38254)
// il2cpp signature: void MarkerFirstRoom__CheckDoorVisible_d__16__System_IDisposable_Dispose (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<CheckDoorVisible>d__16__System_IDisposable_Dispose
               (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$MoveNext  @ VA 0xE3C258 (file offset 0xE38258)
// il2cpp signature: bool MarkerFirstRoom__CheckDoorVisible_d__16__MoveNext (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFirstRoom_<CheckDoorVisible>d__16__MoveNext
               (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  bool bVar1;
  MarkerFirstRoom_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar2;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MarkerFirstRoom_o *__this_02;
  
  __this_00 = (MarkerFirstRoom_o *)__this;
  if ((bRam000000000205a1de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4605);
    __this_00 = (MarkerFirstRoom_o *)
                il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15764);
    bRam000000000205a1de = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_02 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (__this_02 != (MarkerFirstRoom_o *)0x0) {
    if ((__this_02->fields).scriptIsWorking == false) {
      return false;
    }
    if ((__this_02->fields).playerInMarker == false) {
      return false;
    }
    bVar1 = MarkerFirstRoom__СheckVisible(__this_00,(__this_02->fields).doorOnExit,in_x2);
    if (!bVar1) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    __this_01 = (__this_02->fields).graffity;
    (__this_02->fields).doorOnExitIsVisible = true;
    if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
      (__this_02->fields).scriptIsWorking = false;
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15764,(MethodInfo *)0x0);
      routine = MarkerFirstRoom__RoomReset(__this_02,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_02,routine,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((HintManager_o *)pIVar2[7].monitor != (HintManager_o *)0x0)) {
        HintManager__Done((HintManager_o *)pIVar2[7].monitor,_StringLiteral_4605,(MethodInfo *)0x0);
        return false;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3C398 (file offset 0xE38398)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__CheckDoorVisible_d__16__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<CheckDoorVisible>d__16__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$System.Collections.IEnumerator.Reset  @ VA 0xE3C3A0 (file offset 0xE383A0)
// il2cpp signature: void MarkerFirstRoom__CheckDoorVisible_d__16__System_Collections_IEnumerator_Reset (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<CheckDoorVisible>d__16__System_Collections_IEnumerator_Reset
               (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerFirstRoom_<CheckDoorVisible>d__16_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFirstRoom.<CheckDoorVisible>d__16$$System.Collections.IEnumerator.get_Current  @ VA 0xE3C3D8 (file offset 0xE383D8)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__CheckDoorVisible_d__16__System_Collections_IEnumerator_get_Current (MarkerFirstRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<CheckDoorVisible>d__16__System_Collections_IEnumerator_get_Current
          (MarkerFirstRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFirstRoom.<RoomReset>d__17$$System.IDisposable.Dispose  @ VA 0xE3C3E0 (file offset 0xE383E0)
// il2cpp signature: void MarkerFirstRoom__RoomReset_d__17__System_IDisposable_Dispose (MarkerFirstRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<RoomReset>d__17__System_IDisposable_Dispose
               (MarkerFirstRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFirstRoom.<RoomReset>d__17$$MoveNext  @ VA 0xE3C3E4 (file offset 0xE383E4)
// il2cpp signature: bool MarkerFirstRoom__RoomReset_d__17__MoveNext (MarkerFirstRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFirstRoom_<RoomReset>d__17__MoveNext
               (MarkerFirstRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  TriggerOnEnter_o *pTVar2;
  MarkerFirstRoom_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Door_o *pDStack_18;
  
  if ((bRam000000000205a1df & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15778);
    bRam000000000205a1df = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_00 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_00 != (MarkerFirstRoom_o *)0x0) &&
     (pTVar2 = (__this_00->fields).nextRoomTrigger, pTVar2 != (TriggerOnEnter_o *)0x0)) {
    if ((pTVar2->fields).roomIsActive == false) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    pUVar1 = (__this_00->fields).graffity;
    if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
       (pUVar1 = UnityEngine_GameObject__get_gameObject(pUVar1,(MethodInfo *)0x0),
       pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
      pUVar1 = (__this_00->fields).wallOnExit;
      if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
         (pUVar1 = UnityEngine_GameObject__get_gameObject(pUVar1,(MethodInfo *)0x0),
         pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
        pUVar1 = (__this_00->fields).doorOnExit;
        if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
          pUVar1 = (__this_00->fields).doorOnExit;
          if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
            UVar3 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                              (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
            if (pDStack_18 != (Door_o *)0x0) {
              Door__ResetState(pDStack_18,(MethodInfo *)UVar3.monitor);
              pTVar2 = (__this_00->fields).thisRoomTrigger;
              (__this_00->fields).playerInMarker = false;
              (__this_00->fields).wallOnExitOff = false;
              (__this_00->fields).doorOnExitIsVisible = false;
              (__this_00->fields).scriptIsWorking = true;
              if (pTVar2 != (TriggerOnEnter_o *)0x0) {
                (pTVar2->fields).roomEnabled = false;
                if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                UnityEngine_Debug__Log(_StringLiteral_15778,(MethodInfo *)0x0);
                pUVar1 = UnityEngine_Component__get_gameObject
                                   ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
                  UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
                  (__this_00->fields).firstRoomAgain = true;
                  return false;
                }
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



// ===== MarkerFirstRoom.<RoomReset>d__17$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3C568 (file offset 0xE38568)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__RoomReset_d__17__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFirstRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<RoomReset>d__17__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFirstRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFirstRoom.<RoomReset>d__17$$System.Collections.IEnumerator.Reset  @ VA 0xE3C570 (file offset 0xE38570)
// il2cpp signature: void MarkerFirstRoom__RoomReset_d__17__System_Collections_IEnumerator_Reset (MarkerFirstRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<RoomReset>d__17__System_Collections_IEnumerator_Reset
               (MarkerFirstRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_MarkerFirstRoom_<RoomReset>d__17_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFirstRoom.<RoomReset>d__17$$System.Collections.IEnumerator.get_Current  @ VA 0xE3C5A8 (file offset 0xE385A8)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__RoomReset_d__17__System_Collections_IEnumerator_get_Current (MarkerFirstRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<RoomReset>d__17__System_Collections_IEnumerator_get_Current
          (MarkerFirstRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$.ctor  @ VA 0xE3C8A0 (file offset 0xE388A0)
// il2cpp signature: void MarkerFirstRoom__ShowGraffity_d__15___ctor (MarkerFirstRoom__ShowGraffity_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<ShowGraffity>d__15___ctor
               (MarkerFirstRoom__ShowGraffity_d__15_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$System.IDisposable.Dispose  @ VA 0xE3C8C8 (file offset 0xE388C8)
// il2cpp signature: void MarkerFirstRoom__ShowGraffity_d__15__System_IDisposable_Dispose (MarkerFirstRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<ShowGraffity>d__15__System_IDisposable_Dispose
               (MarkerFirstRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$MoveNext  @ VA 0xE3C8CC (file offset 0xE388CC)
// il2cpp signature: bool MarkerFirstRoom__ShowGraffity_d__15__MoveNext (MarkerFirstRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFirstRoom_<ShowGraffity>d__15__MoveNext
               (MarkerFirstRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MarkerFirstRoom_o *__this_00;
  
  if ((bRam000000000205a1e8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15761);
    bRam000000000205a1e8 = 1;
    method = extraout_x1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_00 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (__this_00 == (MarkerFirstRoom_o *)0x0) goto LAB_00e3ca70;
  if ((__this_00->fields).doorOnExitIsVisible != false) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15761,(MethodInfo *)0x0);
    return false;
  }
  if ((__this_00->fields).playerInMarker == false) {
    pUVar2 = (__this_00->fields).wallOnExit;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e3ca70:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (__this_00->fields).graffity;
    (__this_00->fields).wallOnExitOff = false;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3ca70;
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if ((!bVar1) ||
       (bVar1 = MarkerFirstRoom__СheckVisible
                          (__this_00,(__this_00->fields).graffityPlace,(MethodInfo *)0x0), bVar1))
    goto LAB_00e3ca60;
    pUVar2 = (__this_00->fields).graffity;
    if ((pUVar2 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3ca70;
    bVar1 = false;
  }
  else {
    bVar1 = MarkerFirstRoom__СheckVisible
                      (__this_00,(__this_00->fields).graffityPlace,(MethodInfo *)0x0);
    pUVar2 = (__this_00->fields).graffity;
    if (bVar1) {
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3ca70;
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
      if ((bVar1) &&
         (bVar1 = MarkerFirstRoom__СheckVisible
                            (__this_00,(__this_00->fields).graffity,(MethodInfo *)0x0), bVar1)) {
        pUVar2 = (__this_00->fields).wallOnExit;
        if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3ca70;
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        (__this_00->fields).wallOnExitOff = true;
        routine = MarkerFirstRoom__CheckDoorVisible(__this_00,(MethodInfo *)0x0);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
      }
      goto LAB_00e3ca60;
    }
    if ((pUVar2 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3ca70;
    bVar1 = true;
  }
  UnityEngine_GameObject__SetActive(pUVar2,bVar1,(MethodInfo *)0x0);
LAB_00e3ca60:
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3CA74 (file offset 0xE38A74)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__ShowGraffity_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFirstRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<ShowGraffity>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFirstRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE3CA7C (file offset 0xE38A7C)
// il2cpp signature: void MarkerFirstRoom__ShowGraffity_d__15__System_Collections_IEnumerator_Reset (MarkerFirstRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFirstRoom_<ShowGraffity>d__15__System_Collections_IEnumerator_Reset
               (MarkerFirstRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerFirstRoom_<ShowGraffity>d__15_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFirstRoom.<ShowGraffity>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE3CAB4 (file offset 0xE38AB4)
// il2cpp signature: Il2CppObject* MarkerFirstRoom__ShowGraffity_d__15__System_Collections_IEnumerator_get_Current (MarkerFirstRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFirstRoom_<ShowGraffity>d__15__System_Collections_IEnumerator_get_Current
          (MarkerFirstRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


