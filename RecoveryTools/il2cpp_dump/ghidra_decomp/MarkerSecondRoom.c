// Ghidra 11.4.2 decompilation of IL2CPP class MarkerSecondRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MarkerSecondRoom$$OnTriggerEnter  @ VA 0xE3D224 (file offset 0xE39224)
// il2cpp signature: void MarkerSecondRoom__OnTriggerEnter (MarkerSecondRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom__OnTriggerEnter
               (MarkerSecondRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15774);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1f0 = 1;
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
      routine = MarkerSecondRoom__ShowGraffity(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerSecondRoom$$ShowGraffity  @ VA 0xE3D2F0 (file offset 0xE392F0)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerSecondRoom__ShowGraffity (MarkerSecondRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerSecondRoom__ShowGraffity(MarkerSecondRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerSecondRoom_<ShowGraffity>d__15_TypeInfo);
    bRam000000000205a1f2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerSecondRoom_<ShowGraffity>d__15_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerSecondRoom$$OnTriggerExit  @ VA 0xE3D350 (file offset 0xE39350)
// il2cpp signature: void MarkerSecondRoom__OnTriggerExit (MarkerSecondRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom__OnTriggerExit
               (MarkerSecondRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1f1 = 1;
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



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$.ctor  @ VA 0xE3D3F8 (file offset 0xE393F8)
// il2cpp signature: void MarkerSecondRoom__ShowGraffity_d__15___ctor (MarkerSecondRoom__ShowGraffity_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<ShowGraffity>d__15___ctor
               (MarkerSecondRoom__ShowGraffity_d__15_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerSecondRoom$$CheckDoorVisible  @ VA 0xE3D420 (file offset 0xE39420)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerSecondRoom__CheckDoorVisible (MarkerSecondRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerSecondRoom__CheckDoorVisible(MarkerSecondRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerSecondRoom_<CheckDoorVisible>d__16_TypeInfo);
    bRam000000000205a1f3 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerSecondRoom_<CheckDoorVisible>d__16_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$.ctor  @ VA 0xE3D480 (file offset 0xE39480)
// il2cpp signature: void MarkerSecondRoom__CheckDoorVisible_d__16___ctor (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<CheckDoorVisible>d__16___ctor
               (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerSecondRoom$$RoomReset  @ VA 0xE3D4A8 (file offset 0xE394A8)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerSecondRoom__RoomReset (MarkerSecondRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerSecondRoom__RoomReset(MarkerSecondRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1f4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerSecondRoom_<RoomReset>d__17_TypeInfo);
    bRam000000000205a1f4 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerSecondRoom_<RoomReset>d__17_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$.ctor  @ VA 0xE3D508 (file offset 0xE39508)
// il2cpp signature: void MarkerSecondRoom__RoomReset_d__17___ctor (MarkerSecondRoom__RoomReset_d__17_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<RoomReset>d__17___ctor
               (MarkerSecondRoom__RoomReset_d__17_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerSecondRoom$$СheckVisible  @ VA 0xE3D530 (file offset 0xE39530)
// il2cpp signature: bool MarkerSecondRoom___heckVisible (MarkerSecondRoom_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerSecondRoom__СheckVisible
               (MarkerSecondRoom_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a1f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1f5 = 1;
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



// ===== MarkerSecondRoom$$.ctor  @ VA 0xE3D590 (file offset 0xE39590)
// il2cpp signature: void MarkerSecondRoom___ctor (MarkerSecondRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom___ctor(MarkerSecondRoom_o *__this,MethodInfo *method)

{
  (__this->fields).scriptIsWorking = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$System.IDisposable.Dispose  @ VA 0xE3D5A0 (file offset 0xE395A0)
// il2cpp signature: void MarkerSecondRoom__CheckDoorVisible_d__16__System_IDisposable_Dispose (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<CheckDoorVisible>d__16__System_IDisposable_Dispose
               (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$MoveNext  @ VA 0xE3D5A4 (file offset 0xE395A4)
// il2cpp signature: bool MarkerSecondRoom__CheckDoorVisible_d__16__MoveNext (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerSecondRoom_<CheckDoorVisible>d__16__MoveNext
               (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppClass *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  Player_o *pPVar2;
  MarkerSecondRoom_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Il2CppMethodPointer pIStack_18;
  
  __this_00 = (Il2CppClass *)__this;
  if ((bRam000000000205a1f6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8105);
    __this_00 = (Il2CppClass *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15764);
    bRam000000000205a1f6 = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_01 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (__this_01 != (MarkerSecondRoom_o *)0x0) {
    if ((__this_01->fields).scriptIsWorking == false) {
      return false;
    }
    if ((__this_01->fields).playerInMarker == false) {
      return false;
    }
    pPVar2 = (__this_01->fields).player;
    if (pPVar2 != (Player_o *)0x0) {
      if ((pPVar2->fields)._IsSitting_k__BackingField == false) {
        return false;
      }
      bVar1 = MarkerSecondRoom__СheckVisible
                        ((MarkerSecondRoom_o *)__this_00,(__this_01->fields).doorOnExit,in_x2);
      if (!bVar1) {
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
      __this_00 = (Il2CppClass *)(__this_01->fields).doorOnExit;
      (__this_01->fields).doorOnExitIsVisible = true;
      if (__this_00 != (Il2CppClass *)0x0) {
        UVar3 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                          ((UnityEngine_GameObject_o *)__this_00,
                           (MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
        __this_00 = (Il2CppClass *)UVar3.klass;
        if (pIStack_18 != (Il2CppMethodPointer)0x0) {
          __this_00 = (Il2CppClass *)(__this_01->fields).graffity;
          pIStack_18[0x38] = (code)0x0;
          if (__this_00 != (Il2CppClass *)0x0) {
            UnityEngine_GameObject__SetActive
                      ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
            if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            UnityEngine_Debug__Log(_StringLiteral_15764,(MethodInfo *)0x0);
            routine = MarkerSecondRoom__RoomReset(__this_01,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this_01,routine,(MethodInfo *)0x0);
            (__this_01->fields).scriptIsWorking = false;
            __this_00 = (Il2CppClass *)
                        Singleton<object>__get_Instance
                                  (_Method_Singleton<GameManager>_get_Instance__);
            if ((__this_00 != (Il2CppClass *)0x0) &&
               (__this_00 = (((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this_00)->
                            _1).klass, __this_00 != (Il2CppClass *)0x0)) {
              HintManager__Done((HintManager_o *)__this_00,_StringLiteral_8105,(MethodInfo *)0x0);
              return false;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3D728 (file offset 0xE39728)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__CheckDoorVisible_d__16__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<CheckDoorVisible>d__16__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$System.Collections.IEnumerator.Reset  @ VA 0xE3D730 (file offset 0xE39730)
// il2cpp signature: void MarkerSecondRoom__CheckDoorVisible_d__16__System_Collections_IEnumerator_Reset (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<CheckDoorVisible>d__16__System_Collections_IEnumerator_Reset
               (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerSecondRoom_<CheckDoorVisible>d__16_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerSecondRoom.<CheckDoorVisible>d__16$$System.Collections.IEnumerator.get_Current  @ VA 0xE3D768 (file offset 0xE39768)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__CheckDoorVisible_d__16__System_Collections_IEnumerator_get_Current (MarkerSecondRoom__CheckDoorVisible_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<CheckDoorVisible>d__16__System_Collections_IEnumerator_get_Current
          (MarkerSecondRoom__CheckDoorVisible_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$System.IDisposable.Dispose  @ VA 0xE3D770 (file offset 0xE39770)
// il2cpp signature: void MarkerSecondRoom__RoomReset_d__17__System_IDisposable_Dispose (MarkerSecondRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<RoomReset>d__17__System_IDisposable_Dispose
               (MarkerSecondRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$MoveNext  @ VA 0xE3D774 (file offset 0xE39774)
// il2cpp signature: bool MarkerSecondRoom__RoomReset_d__17__MoveNext (MarkerSecondRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerSecondRoom_<RoomReset>d__17__MoveNext
               (MarkerSecondRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  long lVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  TriggerOnEnter_o *pTVar2;
  MarkerSecondRoom_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_18;
  
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
  if ((bRam000000000205a1f7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15779);
    bRam000000000205a1f7 = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_01 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_01 != (MarkerSecondRoom_o *)0x0) &&
     (pTVar2 = (__this_01->fields).nextRoomTrigger, pTVar2 != (TriggerOnEnter_o *)0x0)) {
    if (((pTVar2->fields).roomIsActive == false) || ((pTVar2->fields).PlayerInTheRoom == false)) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this_01->fields).doorOnEnter;
    if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      UnityEngine_GameObject__SetActive
                ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  (__this_01->fields).doorOnEnter;
      if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_GameObject_o *)__this_00,
                     (MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8), __this_00 = pUStack_18,
         pUStack_18 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
        Door__ResetState((Door_o *)pUStack_18,(MethodInfo *)0x0);
        __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    (__this_01->fields).wallOnEnter;
        if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
           (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                        UnityEngine_GameObject__get_gameObject
                                  ((UnityEngine_GameObject_o *)__this_00,(MethodInfo *)0x0),
           __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
          UnityEngine_GameObject__SetActive
                    ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
          __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      (__this_01->fields).graffity;
          if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
             (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          UnityEngine_GameObject__get_gameObject
                                    ((UnityEngine_GameObject_o *)__this_00,(MethodInfo *)0x0),
             __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
            UnityEngine_GameObject__SetActive
                      ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
            __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                        (__this_01->fields).wallOnExit;
            if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
               (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                            UnityEngine_GameObject__get_gameObject
                                      ((UnityEngine_GameObject_o *)__this_00,(MethodInfo *)0x0),
               __this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
              UnityEngine_GameObject__SetActive
                        ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
              __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          (__this_01->fields).doorOnExit;
              if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                UnityEngine_GameObject__SetActive
                          ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
                __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                            (__this_01->fields).doorOnExit;
                if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                  UVar3 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                    ((UnityEngine_GameObject_o *)__this_00,
                                     (MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
                  __this_00 = UVar3.klass;
                  if (pUStack_18 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                    *(undefined1 *)&(pUStack_18->_1).this_arg.bits = 1;
                    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                (__this_01->fields).doorOnExit;
                    if ((__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
                       && (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                     ((UnityEngine_GameObject_o *)__this_00,
                                      (MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
                          __this_00 = pUStack_18,
                          pUStack_18 !=
                          (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
                      Door__ResetState((Door_o *)pUStack_18,(MethodInfo *)0x0);
                      lVar1 = _DAT_01edce48;
                      (__this_01->fields).playerInMarker = false;
                      (__this_01->fields).wallOnExitOff = false;
                      (__this_01->fields).doorOnExitIsVisible = false;
                      (__this_01->fields).scriptIsWorking = true;
                      if (*(int *)(lVar1 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      UnityEngine_Debug__Log(_StringLiteral_15779,(MethodInfo *)0x0);
                      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                  UnityEngine_Component__get_gameObject
                                            ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0)
                      ;
                      if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0
                         ) {
                        UnityEngine_GameObject__SetActive
                                  ((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0);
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
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3D95C (file offset 0xE3995C)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__RoomReset_d__17__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerSecondRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<RoomReset>d__17__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerSecondRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$System.Collections.IEnumerator.Reset  @ VA 0xE3D964 (file offset 0xE39964)
// il2cpp signature: void MarkerSecondRoom__RoomReset_d__17__System_Collections_IEnumerator_Reset (MarkerSecondRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<RoomReset>d__17__System_Collections_IEnumerator_Reset
               (MarkerSecondRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerSecondRoom_<RoomReset>d__17_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerSecondRoom.<RoomReset>d__17$$System.Collections.IEnumerator.get_Current  @ VA 0xE3D99C (file offset 0xE3999C)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__RoomReset_d__17__System_Collections_IEnumerator_get_Current (MarkerSecondRoom__RoomReset_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<RoomReset>d__17__System_Collections_IEnumerator_get_Current
          (MarkerSecondRoom__RoomReset_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$System.IDisposable.Dispose  @ VA 0xE3D9A4 (file offset 0xE399A4)
// il2cpp signature: void MarkerSecondRoom__ShowGraffity_d__15__System_IDisposable_Dispose (MarkerSecondRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<ShowGraffity>d__15__System_IDisposable_Dispose
               (MarkerSecondRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$MoveNext  @ VA 0xE3D9A8 (file offset 0xE399A8)
// il2cpp signature: bool MarkerSecondRoom__ShowGraffity_d__15__MoveNext (MarkerSecondRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerSecondRoom_<ShowGraffity>d__15__MoveNext
               (MarkerSecondRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  MarkerSecondRoom_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MethodInfo *method_01;
  UnityEngine_GameObject_o *pUVar4;
  Player_o *pPVar5;
  long lVar6;
  MarkerSecondRoom_o *__this_01;
  
  __this_00 = (MarkerSecondRoom_o *)__this;
  if ((bRam000000000205a1f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    __this_00 = (MarkerSecondRoom_o *)
                il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15761);
    bRam000000000205a1f8 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_01 == (MarkerSecondRoom_o *)0x0) goto LAB_00e3dbd4;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    __this_00 = (MarkerSecondRoom_o *)
                Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((__this_00 == (MarkerSecondRoom_o *)0x0) ||
        (pUVar4 = (__this_00->fields).doorOnExit, pUVar4 == (UnityEngine_GameObject_o *)0x0)) ||
       (__this_01 == (MarkerSecondRoom_o *)0x0)) goto LAB_00e3dbd4;
    (__this_01->fields).player = (Player_o *)pUVar4[1].klass;
  }
  if ((__this_01->fields).doorOnExitIsVisible != false) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15761,(MethodInfo *)0x0);
    return false;
  }
  if ((__this_01->fields).playerInMarker == false) {
    pUVar4 = (__this_01->fields).wallOnExit;
    if (pUVar4 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e3dbd4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    method_01 = (MethodInfo *)0x0;
    UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
    pUVar4 = (__this_01->fields).graffity;
    (__this_01->fields).wallOnExitOff = false;
    if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3dbd4;
    bVar2 = UnityEngine_GameObject__get_activeSelf(pUVar4,(MethodInfo *)0x0);
    if ((!bVar2) ||
       (bVar2 = MarkerSecondRoom__СheckVisible
                          ((MarkerSecondRoom_o *)(ulong)bVar2,(__this_01->fields).graffityPlace,
                           method_01), bVar2)) goto LAB_00e3dbbc;
    pUVar4 = (__this_01->fields).graffity;
    if ((pUVar4 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar4 = UnityEngine_GameObject__get_gameObject(pUVar4,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3dbd4;
    bVar2 = false;
  }
  else {
    bVar2 = MarkerSecondRoom__СheckVisible(__this_00,(__this_01->fields).graffityPlace,in_x2);
    pUVar4 = (__this_01->fields).graffity;
    if (bVar2) {
      if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3dbd4;
      bVar2 = UnityEngine_GameObject__get_activeSelf(pUVar4,(MethodInfo *)0x0);
      if ((bVar2) &&
         (bVar2 = MarkerSecondRoom__СheckVisible
                            ((MarkerSecondRoom_o *)(ulong)bVar2,(__this_01->fields).graffity,in_x2),
         bVar2)) {
        pPVar5 = (__this_01->fields).player;
        if (pPVar5 == (Player_o *)0x0) goto LAB_00e3dbd4;
        if ((pPVar5->fields)._IsSitting_k__BackingField != false) {
          pUVar4 = (__this_01->fields).wallOnExit;
          if (pUVar4 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
            (__this_01->fields).wallOnExitOff = true;
            routine = MarkerSecondRoom__CheckDoorVisible(__this_01,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this_01,routine,(MethodInfo *)0x0);
            goto LAB_00e3dbbc;
          }
          goto LAB_00e3dbd4;
        }
      }
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[3].monitor == (void *)0x0)) ||
         (lVar6 = *(long *)((long)pIVar3[3].monitor + 0x18), lVar6 == 0)) goto LAB_00e3dbd4;
      if ((*(char *)(lVar6 + 0xb0) == '\0') || ((__this_01->fields).wallOnExitOff == false)) {
        pUVar4 = (__this_01->fields).wallOnExit;
        if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3dbd4;
        UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
        (__this_01->fields).wallOnExitOff = false;
      }
      goto LAB_00e3dbbc;
    }
    if ((pUVar4 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar4 = UnityEngine_GameObject__get_gameObject(pUVar4,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3dbd4;
    bVar2 = true;
  }
  UnityEngine_GameObject__SetActive(pUVar4,bVar2,(MethodInfo *)0x0);
LAB_00e3dbbc:
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3DBD8 (file offset 0xE39BD8)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__ShowGraffity_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerSecondRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<ShowGraffity>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerSecondRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE3DBE0 (file offset 0xE39BE0)
// il2cpp signature: void MarkerSecondRoom__ShowGraffity_d__15__System_Collections_IEnumerator_Reset (MarkerSecondRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerSecondRoom_<ShowGraffity>d__15__System_Collections_IEnumerator_Reset
               (MarkerSecondRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerSecondRoom_<ShowGraffity>d__15_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerSecondRoom.<ShowGraffity>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE3DC18 (file offset 0xE39C18)
// il2cpp signature: Il2CppObject* MarkerSecondRoom__ShowGraffity_d__15__System_Collections_IEnumerator_get_Current (MarkerSecondRoom__ShowGraffity_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerSecondRoom_<ShowGraffity>d__15__System_Collections_IEnumerator_get_Current
          (MarkerSecondRoom__ShowGraffity_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


