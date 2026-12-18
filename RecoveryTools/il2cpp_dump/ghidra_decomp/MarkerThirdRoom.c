// Ghidra 11.4.2 decompilation of IL2CPP class MarkerThirdRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MarkerThirdRoom$$OnTriggerEnter  @ VA 0xE3DC20 (file offset 0xE39C20)
// il2cpp signature: void MarkerThirdRoom__OnTriggerEnter (MarkerThirdRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom__OnTriggerEnter
               (MarkerThirdRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15774);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1f9 = 1;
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
      routine = MarkerThirdRoom__ShowGraffity(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MarkerThirdRoom$$ShowGraffity  @ VA 0xE3DCEC (file offset 0xE39CEC)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerThirdRoom__ShowGraffity (MarkerThirdRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerThirdRoom__ShowGraffity(MarkerThirdRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerThirdRoom_<ShowGraffity>d__27_TypeInfo);
    bRam000000000205a1fb = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerThirdRoom_<ShowGraffity>d__27_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerThirdRoom$$OnTriggerExit  @ VA 0xE3DD4C (file offset 0xE39D4C)
// il2cpp signature: void MarkerThirdRoom__OnTriggerExit (MarkerThirdRoom_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom__OnTriggerExit
               (MarkerThirdRoom_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1fa = 1;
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



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$.ctor  @ VA 0xE3DDF4 (file offset 0xE39DF4)
// il2cpp signature: void MarkerThirdRoom__ShowGraffity_d__27___ctor (MarkerThirdRoom__ShowGraffity_d__27_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<ShowGraffity>d__27___ctor
               (MarkerThirdRoom__ShowGraffity_d__27_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerThirdRoom$$CheckCeilingVisible  @ VA 0xE3DE1C (file offset 0xE39E1C)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerThirdRoom__CheckCeilingVisible (MarkerThirdRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerThirdRoom__CheckCeilingVisible(MarkerThirdRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerThirdRoom_<CheckCeilingVisible>d__28_TypeInfo)
    ;
    bRam000000000205a1fc = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerThirdRoom_<CheckCeilingVisible>d__28_TypeInfo,method)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$.ctor  @ VA 0xE3DE7C (file offset 0xE39E7C)
// il2cpp signature: void MarkerThirdRoom__CheckCeilingVisible_d__28___ctor (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<CheckCeilingVisible>d__28___ctor
               (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerThirdRoom$$Screamer3Room  @ VA 0xE3DEA4 (file offset 0xE39EA4)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerThirdRoom__Screamer3Room (MarkerThirdRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerThirdRoom__Screamer3Room(MarkerThirdRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerThirdRoom_<Screamer3Room>d__29_TypeInfo);
    bRam000000000205a1fd = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerThirdRoom_<Screamer3Room>d__29_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$.ctor  @ VA 0xE3DF04 (file offset 0xE39F04)
// il2cpp signature: void MarkerThirdRoom__Screamer3Room_d__29___ctor (MarkerThirdRoom__Screamer3Room_d__29_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<Screamer3Room>d__29___ctor
               (MarkerThirdRoom__Screamer3Room_d__29_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerThirdRoom$$RoomReset  @ VA 0xE3DF2C (file offset 0xE39F2C)
// il2cpp signature: System_Collections_IEnumerator_o* MarkerThirdRoom__RoomReset (MarkerThirdRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MarkerThirdRoom__RoomReset(MarkerThirdRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MarkerThirdRoom_<RoomReset>d__30_TypeInfo);
    bRam000000000205a1fe = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MarkerThirdRoom_<RoomReset>d__30_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$.ctor  @ VA 0xE3DF8C (file offset 0xE39F8C)
// il2cpp signature: void MarkerThirdRoom__RoomReset_d__30___ctor (MarkerThirdRoom__RoomReset_d__30_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<RoomReset>d__30___ctor
               (MarkerThirdRoom__RoomReset_d__30_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MarkerThirdRoom$$СheckVisible  @ VA 0xE3DFB4 (file offset 0xE39FB4)
// il2cpp signature: bool MarkerThirdRoom___heckVisible (MarkerThirdRoom_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerThirdRoom__СheckVisible
               (MarkerThirdRoom_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a1ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1ff = 1;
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



// ===== MarkerThirdRoom$$.ctor  @ VA 0xE3E014 (file offset 0xE3A014)
// il2cpp signature: void MarkerThirdRoom___ctor (MarkerThirdRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom___ctor(MarkerThirdRoom_o *__this,MethodInfo *method)

{
  (__this->fields).scriptIsWorking = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$System.IDisposable.Dispose  @ VA 0xE3E024 (file offset 0xE3A024)
// il2cpp signature: void MarkerThirdRoom__CheckCeilingVisible_d__28__System_IDisposable_Dispose (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<CheckCeilingVisible>d__28__System_IDisposable_Dispose
               (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$MoveNext  @ VA 0xE3E028 (file offset 0xE3A028)
// il2cpp signature: bool MarkerThirdRoom__CheckCeilingVisible_d__28__MoveNext (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerThirdRoom_<CheckCeilingVisible>d__28__MoveNext
               (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,MethodInfo *method)

{
  bool bVar1;
  MarkerThirdRoom_o *__this_00;
  System_Collections_IEnumerator_o *pSVar2;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  MarkerThirdRoom_o *__this_01;
  
  __this_00 = (MarkerThirdRoom_o *)__this;
  if ((bRam000000000205a200 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15763);
    __this_00 = (MarkerThirdRoom_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9493)
    ;
    bRam000000000205a200 = 1;
  }
  if ((uint)(__this->fields).__1__state < 2) {
    __this_01 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_01 == (MarkerThirdRoom_o *)0x0) {
LAB_00e3e158:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((__this_01->fields).scriptIsWorking != false) {
      bVar1 = MarkerThirdRoom__СheckVisible
                        (__this_00,(__this_01->fields).graffityCeilingPlace,in_x2);
      if (!bVar1) {
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
      pSVar2 = MarkerThirdRoom__Screamer3Room(__this_01,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar2,(MethodInfo *)0x0);
      pSVar2 = MarkerThirdRoom__RoomReset(__this_01,method_01);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar2,(MethodInfo *)0x0);
      (__this_01->fields).scriptIsWorking = false;
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15763,(MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) ||
         ((HintManager_o *)pIVar3[7].monitor == (HintManager_o *)0x0)) goto LAB_00e3e158;
      HintManager__Done((HintManager_o *)pIVar3[7].monitor,_StringLiteral_9493,(MethodInfo *)0x0);
    }
  }
  return false;
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3E15C (file offset 0xE3A15C)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__CheckCeilingVisible_d__28__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<CheckCeilingVisible>d__28__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$System.Collections.IEnumerator.Reset  @ VA 0xE3E164 (file offset 0xE3A164)
// il2cpp signature: void MarkerThirdRoom__CheckCeilingVisible_d__28__System_Collections_IEnumerator_Reset (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<CheckCeilingVisible>d__28__System_Collections_IEnumerator_Reset
               (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerThirdRoom_<CheckCeilingVisible>d__28_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerThirdRoom.<CheckCeilingVisible>d__28$$System.Collections.IEnumerator.get_Current  @ VA 0xE3E19C (file offset 0xE3A19C)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__CheckCeilingVisible_d__28__System_Collections_IEnumerator_get_Current (MarkerThirdRoom__CheckCeilingVisible_d__28_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<CheckCeilingVisible>d__28__System_Collections_IEnumerator_get_Current
          (MarkerThirdRoom__CheckCeilingVisible_d__28_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$System.IDisposable.Dispose  @ VA 0xE3E1A4 (file offset 0xE3A1A4)
// il2cpp signature: void MarkerThirdRoom__RoomReset_d__30__System_IDisposable_Dispose (MarkerThirdRoom__RoomReset_d__30_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<RoomReset>d__30__System_IDisposable_Dispose
               (MarkerThirdRoom__RoomReset_d__30_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$MoveNext  @ VA 0xE3E1A8 (file offset 0xE3A1A8)
// il2cpp signature: bool MarkerThirdRoom__RoomReset_d__30__MoveNext (MarkerThirdRoom__RoomReset_d__30_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerThirdRoom_<RoomReset>d__30__MoveNext
               (MarkerThirdRoom__RoomReset_d__30_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  TriggerOnEnter_o *pTVar2;
  MarkerThirdRoom_o *__this_00;
  Door_o *pDStack_18;
  
  if ((bRam000000000205a201 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15780);
    bRam000000000205a201 = 1;
  }
  if ((uint)(__this->fields).__1__state < 2) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((__this_00 != (MarkerThirdRoom_o *)0x0) &&
       (pTVar2 = (__this_00->fields).nextRoomTrigger, pTVar2 != (TriggerOnEnter_o *)0x0)) {
      if ((pTVar2->fields).roomIsActive == false) {
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
      pUVar1 = (__this_00->fields).doorOnEnter;
      if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
        pUVar1 = (__this_00->fields).doorOnEnter;
        if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
           (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
           pDStack_18 != (Door_o *)0x0)) {
          Door__ResetState(pDStack_18,(MethodInfo *)0x0);
          pUVar1 = (__this_00->fields).wallOnEnter;
          if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
             (pUVar1 = UnityEngine_GameObject__get_gameObject(pUVar1,(MethodInfo *)0x0),
             pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
            UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
            pUVar1 = (__this_00->fields).graffityWall;
            if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
               (pUVar1 = UnityEngine_GameObject__get_gameObject(pUVar1,(MethodInfo *)0x0),
               pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
              UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
              pUVar1 = (__this_00->fields).graffityCeiling;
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
                    (__this_00->fields).wallOnExitOff = true;
                    (__this_00->fields).scriptIsWorking = false;
                    (__this_00->fields).playerInMarker = false;
                    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    UnityEngine_Debug__Log(_StringLiteral_15780,(MethodInfo *)0x0);
                    pUVar1 = UnityEngine_Component__get_gameObject
                                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
                      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
                      pTVar2 = (__this_00->fields).thisRoomTrigger;
                      if (pTVar2 != (TriggerOnEnter_o *)0x0) {
                        (pTVar2->fields).roomIsActive = true;
                        (pTVar2->fields).roomThreeAgain = true;
                        pUVar1 = (__this_00->fields).room3;
                        if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
                           (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                      (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
                           pDStack_18 != (Door_o *)0x0)) {
                          UnityEngine_Renderer__set_material
                                    ((UnityEngine_Renderer_o *)pDStack_18,
                                     (__this_00->fields).defaultMaterial,(MethodInfo *)0x0);
                          pUVar1 = (__this_00->fields).wallOnEnter;
                          if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
                             (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                        (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
                             pDStack_18 != (Door_o *)0x0)) {
                            UnityEngine_Renderer__set_material
                                      ((UnityEngine_Renderer_o *)pDStack_18,
                                       (__this_00->fields).defaultMaterial,(MethodInfo *)0x0);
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
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return false;
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3E3DC (file offset 0xE3A3DC)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__RoomReset_d__30__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerThirdRoom__RoomReset_d__30_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<RoomReset>d__30__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerThirdRoom__RoomReset_d__30_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$System.Collections.IEnumerator.Reset  @ VA 0xE3E3E4 (file offset 0xE3A3E4)
// il2cpp signature: void MarkerThirdRoom__RoomReset_d__30__System_Collections_IEnumerator_Reset (MarkerThirdRoom__RoomReset_d__30_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<RoomReset>d__30__System_Collections_IEnumerator_Reset
               (MarkerThirdRoom__RoomReset_d__30_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_MarkerThirdRoom_<RoomReset>d__30_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerThirdRoom.<RoomReset>d__30$$System.Collections.IEnumerator.get_Current  @ VA 0xE3E41C (file offset 0xE3A41C)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__RoomReset_d__30__System_Collections_IEnumerator_get_Current (MarkerThirdRoom__RoomReset_d__30_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<RoomReset>d__30__System_Collections_IEnumerator_get_Current
          (MarkerThirdRoom__RoomReset_d__30_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$System.IDisposable.Dispose  @ VA 0xE3E424 (file offset 0xE3A424)
// il2cpp signature: void MarkerThirdRoom__Screamer3Room_d__29__System_IDisposable_Dispose (MarkerThirdRoom__Screamer3Room_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<Screamer3Room>d__29__System_IDisposable_Dispose
               (MarkerThirdRoom__Screamer3Room_d__29_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$MoveNext  @ VA 0xE3E428 (file offset 0xE3A428)
// il2cpp signature: bool MarkerThirdRoom__Screamer3Room_d__29__MoveNext (MarkerThirdRoom__Screamer3Room_d__29_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerThirdRoom_<Screamer3Room>d__29__MoveNext
               (MarkerThirdRoom__Screamer3Room_d__29_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Material_o *pUVar4;
  UnityEngine_WaitForSeconds_o *__this_00;
  Il2CppObject *pIVar5;
  int32_t iVar6;
  MarkerThirdRoom_o *pMVar7;
  UnityEngine_Behaviour_o *pUStack_28;
  
  if ((bRam000000000205a202 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Levitate>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6017);
    bRam000000000205a202 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  bVar2 = false;
  if (iVar1 == 2) {
    iVar6 = -1;
  }
  else {
    pMVar7 = (__this->fields).__4__this;
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((pMVar7 == (MarkerThirdRoom_o *)0x0) ||
         (pUVar3 = (pMVar7->fields).graffityWall, pUVar3 == (UnityEngine_GameObject_o *)0x0))
      goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).graffityCeiling;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
      pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar5 == (Il2CppObject *)0x0) || (pIVar5[7].klass == (Il2CppClass *)0x0))
      goto LAB_00e3e8a0;
      SoundManager__Play((SoundManager_o *)pIVar5[7].klass,_StringLiteral_6017,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).wallOnExit;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)0x0;
      (pMVar7->fields).wallOnExitOff = true;
      iVar6 = 2;
    }
    else {
      if (iVar1 != 0) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (((pMVar7 == (MarkerThirdRoom_o *)0x0) ||
          (pUVar3 = (pMVar7->fields).object1, pUVar3 == (UnityEngine_GameObject_o *)0x0)) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) {
LAB_00e3e8a0:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      UnityEngine_Behaviour__set_enabled(pUStack_28,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object2;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Behaviour__set_enabled(pUStack_28,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object3;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Behaviour__set_enabled(pUStack_28,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object4;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Behaviour__set_enabled(pUStack_28,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object1;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__set_useGravity
                ((UnityEngine_Rigidbody_o *)pUStack_28,true,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object2;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__set_useGravity
                ((UnityEngine_Rigidbody_o *)pUStack_28,true,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object3;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__set_useGravity
                ((UnityEngine_Rigidbody_o *)pUStack_28,true,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object4;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__set_useGravity
                ((UnityEngine_Rigidbody_o *)pUStack_28,true,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object1;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__AddForce
                ((UnityEngine_Rigidbody_o *)pUStack_28,0.0,-20.0,0.0,1,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object2;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__AddForce
                ((UnityEngine_Rigidbody_o *)pUStack_28,0.0,-20.0,0.0,1,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object3;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__AddForce
                ((UnityEngine_Rigidbody_o *)pUStack_28,0.0,-20.0,0.0,1,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).object4;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Rigidbody__AddForce
                ((UnityEngine_Rigidbody_o *)pUStack_28,0.0,-20.0,0.0,1,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).room3;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      pUVar4 = UnityEngine_Renderer__get_material
                         ((UnityEngine_Renderer_o *)pUStack_28,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).room3;
      (pMVar7->fields).defaultMaterial = pUVar4;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Renderer__set_material
                ((UnityEngine_Renderer_o *)pUStack_28,(pMVar7->fields).blackMaterial,
                 (MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).wallOnEnter;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) goto LAB_00e3e8a0;
      UnityEngine_Renderer__set_material
                ((UnityEngine_Renderer_o *)pUStack_28,(pMVar7->fields).blackMaterial,
                 (MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).hit;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).skull1;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).skull2;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).skull3;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      pUVar3 = (pMVar7->fields).skull4;
      if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3e8a0;
      UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,0.3,(MethodInfo *)0x0);
      iVar6 = 1;
    }
    bVar2 = true;
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
  }
  (__this->fields).__1__state = iVar6;
  return bVar2;
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3E8A4 (file offset 0xE3A8A4)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__Screamer3Room_d__29__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerThirdRoom__Screamer3Room_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<Screamer3Room>d__29__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerThirdRoom__Screamer3Room_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$System.Collections.IEnumerator.Reset  @ VA 0xE3E8AC (file offset 0xE3A8AC)
// il2cpp signature: void MarkerThirdRoom__Screamer3Room_d__29__System_Collections_IEnumerator_Reset (MarkerThirdRoom__Screamer3Room_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<Screamer3Room>d__29__System_Collections_IEnumerator_Reset
               (MarkerThirdRoom__Screamer3Room_d__29_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerThirdRoom_<Screamer3Room>d__29_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerThirdRoom.<Screamer3Room>d__29$$System.Collections.IEnumerator.get_Current  @ VA 0xE3E8E4 (file offset 0xE3A8E4)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__Screamer3Room_d__29__System_Collections_IEnumerator_get_Current (MarkerThirdRoom__Screamer3Room_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<Screamer3Room>d__29__System_Collections_IEnumerator_get_Current
          (MarkerThirdRoom__Screamer3Room_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$System.IDisposable.Dispose  @ VA 0xE3E8EC (file offset 0xE3A8EC)
// il2cpp signature: void MarkerThirdRoom__ShowGraffity_d__27__System_IDisposable_Dispose (MarkerThirdRoom__ShowGraffity_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<ShowGraffity>d__27__System_IDisposable_Dispose
               (MarkerThirdRoom__ShowGraffity_d__27_o *__this,MethodInfo *method)

{
  return;
}



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$MoveNext  @ VA 0xE3E8F0 (file offset 0xE3A8F0)
// il2cpp signature: bool MarkerThirdRoom__ShowGraffity_d__27__MoveNext (MarkerThirdRoom__ShowGraffity_d__27_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MarkerThirdRoom_<ShowGraffity>d__27__MoveNext
               (MarkerThirdRoom__ShowGraffity_d__27_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_GameObject_o *pUVar2;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MethodInfo *method_01;
  MarkerThirdRoom_o *__this_00;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a203 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15761);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15727);
    bRam000000000205a203 = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_00 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (__this_00 == (MarkerThirdRoom_o *)0x0) goto LAB_00e3ea94;
  if ((__this_00->fields).wallOnExitOff != false) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,auVar3._8_8_);
    }
    UnityEngine_Debug__Log(_StringLiteral_15761,(MethodInfo *)0x0);
    return false;
  }
  if ((__this_00->fields).playerInMarker == false) {
    pUVar2 = (__this_00->fields).wallOnExit;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e3ea94:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    method_01 = (MethodInfo *)0x0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (__this_00->fields).graffityWall;
    (__this_00->fields).wallOnExitOff = false;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3ea94;
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if ((!bVar1) ||
       (bVar1 = MarkerThirdRoom__СheckVisible
                          ((MarkerThirdRoom_o *)(ulong)bVar1,(__this_00->fields).graffityWall,
                           method_01), bVar1)) goto LAB_00e3ea84;
    pUVar2 = (__this_00->fields).graffityWall;
    if ((pUVar2 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3ea94;
    bVar1 = false;
  }
  else {
    bVar1 = MarkerThirdRoom__СheckVisible(auVar3._0_8_,(__this_00->fields).graffityWallPlace,in_x2)
    ;
    pUVar2 = (__this_00->fields).graffityWall;
    if (bVar1) {
      bVar1 = MarkerThirdRoom__СheckVisible((MarkerThirdRoom_o *)(ulong)bVar1,pUVar2,in_x2);
      if (bVar1) {
        pUVar2 = (__this_00->fields).graffityWall;
        if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3ea94;
        bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
        if (bVar1) {
          if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UnityEngine_Debug__Log(_StringLiteral_15727,(MethodInfo *)0x0);
          routine = MarkerThirdRoom__CheckCeilingVisible(__this_00,method_00);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
        }
      }
      goto LAB_00e3ea84;
    }
    if ((pUVar2 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar2 = UnityEngine_GameObject__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3ea94;
    bVar1 = true;
  }
  UnityEngine_GameObject__SetActive(pUVar2,bVar1,(MethodInfo *)0x0);
LAB_00e3ea84:
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3EA98 (file offset 0xE3AA98)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__ShowGraffity_d__27__System_Collections_Generic_IEnumerator_System_Object__get_Current (MarkerThirdRoom__ShowGraffity_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<ShowGraffity>d__27__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MarkerThirdRoom__ShowGraffity_d__27_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$System.Collections.IEnumerator.Reset  @ VA 0xE3EAA0 (file offset 0xE3AAA0)
// il2cpp signature: void MarkerThirdRoom__ShowGraffity_d__27__System_Collections_IEnumerator_Reset (MarkerThirdRoom__ShowGraffity_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MarkerThirdRoom_<ShowGraffity>d__27__System_Collections_IEnumerator_Reset
               (MarkerThirdRoom__ShowGraffity_d__27_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MarkerThirdRoom_<ShowGraffity>d__27_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MarkerThirdRoom.<ShowGraffity>d__27$$System.Collections.IEnumerator.get_Current  @ VA 0xE3EAD8 (file offset 0xE3AAD8)
// il2cpp signature: Il2CppObject* MarkerThirdRoom__ShowGraffity_d__27__System_Collections_IEnumerator_get_Current (MarkerThirdRoom__ShowGraffity_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MarkerThirdRoom_<ShowGraffity>d__27__System_Collections_IEnumerator_get_Current
          (MarkerThirdRoom__ShowGraffity_d__27_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


