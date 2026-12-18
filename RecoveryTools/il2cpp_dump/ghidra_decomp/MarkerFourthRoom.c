// Ghidra 11.4.2 decompilation of IL2CPP class MarkerFourthRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MarkerFourthRoom$$OnTriggerEnter  @ VA 0xE3EBB4 (file offset 0xE3ABB4)
// il2cpp signature: void MarkerFourthRoom__OnTriggerEnter (MarkerFourthRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom__OnTriggerEnter
               (MarkerFourthRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a206 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15774);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a206 = 1;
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
      routine = MarkerFourthRoom__ShowGraffity(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFourthRoom$$ShowGraffity  @ VA 0xE3EC80 (file offset 0xE3AC80)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFourthRoom__ShowGraffity (MarkerFourthRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFourthRoom__ShowGraffity(MarkerFourthRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a208 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFourthRoom_<ShowGraffity>d__23_TypeInfo);
    bRam000000000205a208 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerFourthRoom_<ShowGraffity>d__23_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerFourthRoom$$OnTriggerExit  @ VA 0xE3ECE0 (file offset 0xE3ACE0)
// il2cpp signature: void MarkerFourthRoom__OnTriggerExit (MarkerFourthRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom__OnTriggerExit
               (MarkerFourthRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a207 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a207 = 1;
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



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$.ctor  @ VA 0xE3ED88 (file offset 0xE3AD88)
// il2cpp signature: void MarkerFourthRoom__ShowGraffity_d__23___ctor (MarkerFourthRoom__ShowGraffity_d__23_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<ShowGraffity>d__23___ctor
               (MarkerFourthRoom__ShowGraffity_d__23_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFourthRoom$$CheckDoorVisible  @ VA 0xE3EDB0 (file offset 0xE3ADB0)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFourthRoom__CheckDoorVisible (MarkerFourthRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFourthRoom__CheckDoorVisible(MarkerFourthRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a209 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFourthRoom_<CheckDoorVisible>d__24_TypeInfo);
    bRam000000000205a209 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerFourthRoom_<CheckDoorVisible>d__24_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$.ctor  @ VA 0xE3EE10 (file offset 0xE3AE10)
// il2cpp signature: void MarkerFourthRoom__CheckDoorVisible_d__24___ctor (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<CheckDoorVisible>d__24___ctor
               (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFourthRoom$$RoomReset  @ VA 0xE3EE38 (file offset 0xE3AE38)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerFourthRoom__RoomReset (MarkerFourthRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerFourthRoom__RoomReset(MarkerFourthRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a20a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerFourthRoom_<RoomReset>d__25_TypeInfo);
    bRam000000000205a20a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerFourthRoom_<RoomReset>d__25_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$.ctor  @ VA 0xE3EE98 (file offset 0xE3AE98)
// il2cpp signature: void MarkerFourthRoom__RoomReset_d__25___ctor (MarkerFourthRoom__RoomReset_d__25_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<RoomReset>d__25___ctor
               (MarkerFourthRoom__RoomReset_d__25_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerFourthRoom$$СheckVisible  @ VA 0xE3EEC0 (file offset 0xE3AEC0)
// il2cpp signature: bool MarkerFourthRoom___heckVisible (MarkerFourthRoom_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFourthRoom__СheckVisible
               (MarkerFourthRoom_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a20b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a20b = 1;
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



// ===== MarkerFourthRoom$$.ctor  @ VA 0xE3EF20 (file offset 0xE3AF20)
// il2cpp signature: void MarkerFourthRoom___ctor (MarkerFourthRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom___ctor(MarkerFourthRoom_o *__this,MethodInfo *method)

{
  (__this->fields).scriptIsWorking = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$System.IDisposable.Dispose  @ VA 0xE3EF30 (file offset 0xE3AF30)
// il2cpp signature: void MarkerFourthRoom__CheckDoorVisible_d__24__System_IDisposable_Dispose (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<CheckDoorVisible>d__24__System_IDisposable_Dispose
               (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$MoveNext  @ VA 0xE3EF34 (file offset 0xE3AF34)
// il2cpp signature: bool MarkerFourthRoom__CheckDoorVisible_d__24__MoveNext (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFourthRoom_<CheckDoorVisible>d__24__MoveNext
               (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppClass *__this_00;
  UnityEngine_GameObject_o *gameObject;
  System_Collections_IEnumerator_o *pSVar2;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  MethodInfo *in_x3;
  long lVar3;
  MarkerFourthRoom_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_Quaternion_o UVar5;
  UnityEngine_Quaternion_o UVar6;
  UnityEngine_Quaternion_o UVar7;
  Il2CppMethodPointer pIStack_18;
  
  __this_00 = (Il2CppClass *)__this;
  if ((bRam000000000205a20c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<HoleToExitBack>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15767);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15768);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4668);
    __this_00 = (Il2CppClass *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15813);
    bRam000000000205a20c = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_01 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (__this_01 != (MarkerFourthRoom_o *)0x0) {
    if ((__this_01->fields).scriptIsWorking == false) {
      return false;
    }
    bVar1 = MarkerFourthRoom__СheckVisible
                      ((MarkerFourthRoom_o *)__this_00,(__this_01->fields).hallToExitBack,in_x2);
    if (bVar1) {
      __this_00 = (Il2CppClass *)(__this_01->fields).hallToExitBack;
      if ((__this_00 != (Il2CppClass *)0x0) &&
         (__this_00 = (Il2CppClass *)
                      UnityEngine_GameObject__get_gameObject
                                ((UnityEngine_GameObject_o *)__this_00,(MethodInfo *)0x0),
         __this_00 != (Il2CppClass *)0x0)) {
        UnityEngine_GameObject__SetActive
                  ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
        __this_00 = (Il2CppClass *)(__this_01->fields).roomOne;
        (__this_01->fields).doorOnExitIsVisible = true;
        if (__this_00 != (Il2CppClass *)0x0) {
          UnityEngine_GameObject__SetActive
                    ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
          __this_00 = (Il2CppClass *)(__this_01->fields).coridorToSecondRoom;
          if (__this_00 != (Il2CppClass *)0x0) {
            UnityEngine_GameObject__SetActive
                      ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
            __this_00 = (Il2CppClass *)
                        Singleton<object>__get_Instance
                                  (_Method_Singleton<GameManager>_get_Instance__);
            if (((__this_00 != (Il2CppClass *)0x0) &&
                (lVar3 = *(long *)&(((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                    __this_00)->_1).this_arg.bits, lVar3 != 0)) &&
               (__this_00 = *(Il2CppClass **)(lVar3 + 0x18), __this_00 != (Il2CppClass *)0x0)) {
              gameObject = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
              Teleport__LocalMove(gameObject,(__this_01->fields).fourthRoom,
                                  (__this_01->fields).firstRoom,in_x3);
              if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              UnityEngine_Debug__Log(_StringLiteral_15813,(MethodInfo *)0x0);
              __this_00 = (Il2CppClass *)
                          Singleton<object>__get_Instance
                                    (_Method_Singleton<GameManager>_get_Instance__);
              if (((__this_00 != (Il2CppClass *)0x0) &&
                  (lVar3 = *(long *)&(((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                      __this_00)->_1).this_arg.bits, lVar3 != 0)) &&
                 ((__this_00 = *(Il2CppClass **)(lVar3 + 0x18), __this_00 != (Il2CppClass *)0x0 &&
                  (__this_00 = (Il2CppClass *)
                               UnityEngine_Component__get_transform
                                         ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
                  __this_00 != (Il2CppClass *)0x0)))) {
                UVar5 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                UVar6 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                UVar7 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                UnityEngine_Transform__Rotate
                          ((UnityEngine_Transform_o *)__this_00,UVar5.fields.x,
                           UVar6.fields.y + -90.0,UVar7.fields.z,(MethodInfo *)0x0);
                __this_00 = (Il2CppClass *)(__this_01->fields).doorFirstRoom;
                if (__this_00 != (Il2CppClass *)0x0) {
                  Door__ResetState((Door_o *)__this_00,(MethodInfo *)0x0);
                  __this_00 = (Il2CppClass *)(__this_01->fields).graffity;
                  if (__this_00 != (Il2CppClass *)0x0) {
                    UnityEngine_GameObject__SetActive
                              ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
                    __this_00 = (Il2CppClass *)(__this_01->fields).graffityHint;
                    if (__this_00 != (Il2CppClass *)0x0) {
                      UnityEngine_GameObject__SetActive
                                ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
                      UnityEngine_Debug__Log(_StringLiteral_15768,(MethodInfo *)0x0);
                      (__this_01->fields)._cycleCounter = (__this_01->fields)._cycleCounter + 1;
                      pSVar2 = MarkerFourthRoom__RoomReset(__this_01,method_00);
                      UnityEngine_MonoBehaviour__StartCoroutine
                                ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar2,(MethodInfo *)0x0);
                      (__this_01->fields).scriptIsWorking = false;
                      return false;
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    else {
      __this_00 = (Il2CppClass *)(__this_01->fields).triggerToExitBack;
      if (__this_00 != (Il2CppClass *)0x0) {
        UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                          ((UnityEngine_GameObject_o *)__this_00,
                           (MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
        __this_00 = (Il2CppClass *)UVar4.klass;
        if (pIStack_18 != (Il2CppMethodPointer)0x0) {
          if (pIStack_18[0x20] == (Il2CppMethodPointer)0x0) {
            (__this->fields).__2__current = (Il2CppObject *)0x0;
            (__this->fields).__1__state = 1;
            return true;
          }
          if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edce48,UVar4.monitor);
          }
          UnityEngine_Debug__Log(_StringLiteral_15767,(MethodInfo *)0x0);
          pSVar2 = MarkerFourthRoom__RoomReset(__this_01,method_01);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar2,(MethodInfo *)0x0);
          (__this_01->fields).scriptIsWorking = false;
          __this_00 = (Il2CppClass *)
                      Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__)
          ;
          if ((__this_00 != (Il2CppClass *)0x0) &&
             (__this_00 = (((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this_00)->_1
                          ).klass, __this_00 != (Il2CppClass *)0x0)) {
            HintManager__Done((HintManager_o *)__this_00,_StringLiteral_4668,(MethodInfo *)0x0);
            return false;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3F43C (file offset 0xE3B43C)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__CheckDoorVisible_d__24__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<CheckDoorVisible>d__24__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$System.Collections.IEnumerator.Reset  @ VA 0xE3F444 (file offset 0xE3B444)
// il2cpp signature: void MarkerFourthRoom__CheckDoorVisible_d__24__System_Collections_IEnumerator_Reset (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<CheckDoorVisible>d__24__System_Collections_IEnumerator_Reset
               (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerFourthRoom_<CheckDoorVisible>d__24_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFourthRoom.<CheckDoorVisible>d__24$$System.Collections.IEnumerator.get_Current  @ VA 0xE3F47C (file offset 0xE3B47C)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__CheckDoorVisible_d__24__System_Collections_IEnumerator_get_Current (MarkerFourthRoom__CheckDoorVisible_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<CheckDoorVisible>d__24__System_Collections_IEnumerator_get_Current
          (MarkerFourthRoom__CheckDoorVisible_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$System.IDisposable.Dispose  @ VA 0xE3F484 (file offset 0xE3B484)
// il2cpp signature: void MarkerFourthRoom__RoomReset_d__25__System_IDisposable_Dispose (MarkerFourthRoom__RoomReset_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<RoomReset>d__25__System_IDisposable_Dispose
               (MarkerFourthRoom__RoomReset_d__25_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$MoveNext  @ VA 0xE3F488 (file offset 0xE3B488)
// il2cpp signature: bool MarkerFourthRoom__RoomReset_d__25__MoveNext (MarkerFourthRoom__RoomReset_d__25_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFourthRoom_<RoomReset>d__25__MoveNext
               (MarkerFourthRoom__RoomReset_d__25_o *__this,MethodInfo *method)

{
  long lVar1;
  UnityEngine_GameObject_o *pUVar2;
  TriggerOnEnter_o *pTVar3;
  TriggerOnEnterFive_o *pTVar4;
  MarkerFourthRoom_o *__this_00;
  Door_o *pDStack_18;
  
  if ((bRam000000000205a20d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15781);
    bRam000000000205a20d = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_00 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_00 != (MarkerFourthRoom_o *)0x0) &&
     (pTVar3 = (__this_00->fields).triggerOnEnterTwo, pTVar3 != (TriggerOnEnter_o *)0x0)) {
    if ((pTVar3->fields).roomIsActive == false) {
      pTVar4 = (__this_00->fields).triggerOnEnterFive;
      if (pTVar4 == (TriggerOnEnterFive_o *)0x0) goto LAB_00e3f66c;
      if ((pTVar4->fields).roomIsActive == false) {
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
    pUVar2 = (__this_00->fields).doorOnEnter;
    if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
       (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      pUVar2 = (__this_00->fields).doorOnEnter;
      if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
         pDStack_18 != (Door_o *)0x0)) {
        Door__ResetState(pDStack_18,(MethodInfo *)0x0);
        pUVar2 = (__this_00->fields).wallOnEnter;
        if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
           (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
           pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          pUVar2 = (__this_00->fields).graffity;
          if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
             (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
             pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
            UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
            pUVar2 = (__this_00->fields).graffityHint;
            if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
               (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
               pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
              UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
              pUVar2 = (__this_00->fields).wallOnExit;
              if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
                 (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
                 pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
                UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
                pUVar2 = (__this_00->fields).hallToExitBack;
                if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
                   (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
                   pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
                  UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
                  (__this_00->fields).playerInMarker = false;
                  (__this_00->fields).wallOnExitOff = false;
                  (__this_00->fields).doorOnExitIsVisible = false;
                  lVar1 = _DAT_01edce48;
                  (__this_00->fields).scriptIsWorking = true;
                  if (*(int *)(lVar1 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  UnityEngine_Debug__Log(_StringLiteral_15781,(MethodInfo *)0x0);
                  pUVar2 = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
                    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
                    return false;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e3f66c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3F670 (file offset 0xE3B670)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__RoomReset_d__25__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFourthRoom__RoomReset_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<RoomReset>d__25__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFourthRoom__RoomReset_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$System.Collections.IEnumerator.Reset  @ VA 0xE3F678 (file offset 0xE3B678)
// il2cpp signature: void MarkerFourthRoom__RoomReset_d__25__System_Collections_IEnumerator_Reset (MarkerFourthRoom__RoomReset_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<RoomReset>d__25__System_Collections_IEnumerator_Reset
               (MarkerFourthRoom__RoomReset_d__25_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerFourthRoom_<RoomReset>d__25_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFourthRoom.<RoomReset>d__25$$System.Collections.IEnumerator.get_Current  @ VA 0xE3F6B0 (file offset 0xE3B6B0)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__RoomReset_d__25__System_Collections_IEnumerator_get_Current (MarkerFourthRoom__RoomReset_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<RoomReset>d__25__System_Collections_IEnumerator_get_Current
          (MarkerFourthRoom__RoomReset_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$System.IDisposable.Dispose  @ VA 0xE3F6B8 (file offset 0xE3B6B8)
// il2cpp signature: void MarkerFourthRoom__ShowGraffity_d__23__System_IDisposable_Dispose (MarkerFourthRoom__ShowGraffity_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<ShowGraffity>d__23__System_IDisposable_Dispose
               (MarkerFourthRoom__ShowGraffity_d__23_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$MoveNext  @ VA 0xE3F6BC (file offset 0xE3B6BC)
// il2cpp signature: bool MarkerFourthRoom__ShowGraffity_d__23__MoveNext (MarkerFourthRoom__ShowGraffity_d__23_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerFourthRoom_<ShowGraffity>d__23__MoveNext
               (MarkerFourthRoom__ShowGraffity_d__23_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MarkerFourthRoom_o *__this_00;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a20e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15761);
    bRam000000000205a20e = 1;
  }
  if ((uint)(__this->fields).__1__state < 2) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_00 == (MarkerFourthRoom_o *)0x0) goto LAB_00e3f81c;
    if ((__this_00->fields).doorOnExitIsVisible == false) {
      if ((__this_00->fields).playerInMarker == false) goto LAB_00e3f80c;
      bVar1 = MarkerFourthRoom__СheckVisible(auVar3._0_8_,(__this_00->fields).graffityPlace,in_x2);
      pUVar2 = (__this_00->fields).graffity;
      if (bVar1) {
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
          if ((bVar1) &&
             (bVar1 = MarkerFourthRoom__СheckVisible
                                ((MarkerFourthRoom_o *)(ulong)bVar1,(__this_00->fields).graffity,
                                 in_x2), bVar1)) {
            pUVar2 = (__this_00->fields).wallOnExit;
            if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3f81c;
            UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
            (__this_00->fields).wallOnExitOff = true;
            routine = MarkerFourthRoom__CheckDoorVisible(__this_00,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
          }
LAB_00e3f80c:
          (__this->fields).__2__current = (Il2CppObject *)0x0;
          (__this->fields).__1__state = 1;
          return true;
        }
      }
      else if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
              (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
              pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        if (0 < (__this_00->fields)._cycleCounter) {
          pUVar2 = (__this_00->fields).graffityHint;
          if ((pUVar2 == (UnityEngine_GameObject_o *)0x0) ||
             (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
             pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3f81c;
          UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        }
        goto LAB_00e3f80c;
      }
LAB_00e3f81c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,auVar3._8_8_);
    }
    UnityEngine_Debug__Log(_StringLiteral_15761,(MethodInfo *)0x0);
  }
  return false;
}



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3F820 (file offset 0xE3B820)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__ShowGraffity_d__23__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerFourthRoom__ShowGraffity_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<ShowGraffity>d__23__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerFourthRoom__ShowGraffity_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$System.Collections.IEnumerator.Reset  @ VA 0xE3F828 (file offset 0xE3B828)
// il2cpp signature: void MarkerFourthRoom__ShowGraffity_d__23__System_Collections_IEnumerator_Reset (MarkerFourthRoom__ShowGraffity_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerFourthRoom_<ShowGraffity>d__23__System_Collections_IEnumerator_Reset
               (MarkerFourthRoom__ShowGraffity_d__23_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerFourthRoom_<ShowGraffity>d__23_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerFourthRoom.<ShowGraffity>d__23$$System.Collections.IEnumerator.get_Current  @ VA 0xE3F860 (file offset 0xE3B860)
// il2cpp signature: Il2CppObject* MarkerFourthRoom__ShowGraffity_d__23__System_Collections_IEnumerator_get_Current (MarkerFourthRoom__ShowGraffity_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerFourthRoom_<ShowGraffity>d__23__System_Collections_IEnumerator_get_Current
          (MarkerFourthRoom__ShowGraffity_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


