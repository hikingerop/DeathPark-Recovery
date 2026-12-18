// Ghidra 11.4.2 decompilation of IL2CPP class EnemyEars from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyEars$$Start  @ VA 0xE1F77C (file offset 0xE1B77C)
// il2cpp signature: void EnemyEars__Start (EnemyEars_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars__Start(EnemyEars_o *__this,MethodInfo *method)

{
  Enemy_o *pEStack_28;
  
  if ((bRam000000000205a059 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Enemy>__);
    bRam000000000205a059 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._enemy = pEStack_28;
  return;
}



// ===== EnemyEars$$OnTriggerEnter  @ VA 0xE1F7DC (file offset 0xE1B7DC)
// il2cpp signature: void EnemyEars__OnTriggerEnter (EnemyEars_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars__OnTriggerEnter
               (EnemyEars_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar2;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a05a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7411);
    bRam000000000205a05a = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7411,(MethodInfo *)0x0);
    if (bVar1) {
      method_00 = (MethodInfo *)(__this->fields)._coroutine;
      if (method_00 != (MethodInfo *)0x0) {
        UnityEngine_MonoBehaviour__StopCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,(UnityEngine_Coroutine_o *)method_00,
                   (MethodInfo *)0x0);
        method_00 = extraout_x1;
      }
      routine = EnemyEars__HearsTime(__this,method_00);
      pUVar2 = UnityEngine_MonoBehaviour__StartCoroutine
                         ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      (__this->fields)._coroutine = pUVar2;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyEars$$HearsTime  @ VA 0xE1F874 (file offset 0xE1B874)
// il2cpp signature: System_Collections_IEnumerator_o* EnemyEars__HearsTime (EnemyEars_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * EnemyEars__HearsTime(EnemyEars_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a05b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EnemyEars_<HearsTime>d__5_TypeInfo);
    bRam000000000205a05b = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_EnemyEars_<HearsTime>d__5_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EnemyEars.<HearsTime>d__5$$.ctor  @ VA 0xE1F8D4 (file offset 0xE1B8D4)
// il2cpp signature: void EnemyEars__HearsTime_d__5___ctor (EnemyEars__HearsTime_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars_<HearsTime>d__5___ctor
               (EnemyEars__HearsTime_d__5_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== EnemyEars$$HearsPlayer  @ VA 0xE1F8FC (file offset 0xE1B8FC)
// il2cpp signature: bool EnemyEars__HearsPlayer (EnemyEars_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyEars__HearsPlayer(EnemyEars_o *__this,MethodInfo *method)

{
  return (__this->fields)._isHearing;
}



// ===== EnemyEars$$.ctor  @ VA 0xE1F904 (file offset 0xE1B904)
// il2cpp signature: void EnemyEars___ctor (EnemyEars_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars___ctor(EnemyEars_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnemyEars.<HearsTime>d__5$$System.IDisposable.Dispose  @ VA 0xE1F90C (file offset 0xE1B90C)
// il2cpp signature: void EnemyEars__HearsTime_d__5__System_IDisposable_Dispose (EnemyEars__HearsTime_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars_<HearsTime>d__5__System_IDisposable_Dispose
               (EnemyEars__HearsTime_d__5_o *__this,MethodInfo *method)

{
  return;
}



// ===== EnemyEars.<HearsTime>d__5$$MoveNext  @ VA 0xE1F910 (file offset 0xE1B910)
// il2cpp signature: bool EnemyEars__HearsTime_d__5__MoveNext (EnemyEars__HearsTime_d__5_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyEars_<HearsTime>d__5__MoveNext(EnemyEars__HearsTime_d__5_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  EnemyEars_o *pEVar2;
  
  if ((bRam000000000205a05c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a05c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pEVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if (pEVar2 == (EnemyEars_o *)0x0) {
LAB_00e1f9bc:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    (pEVar2->fields)._isHearing = true;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (pEVar2 == (EnemyEars_o *)0x0) goto LAB_00e1f9bc;
    (pEVar2->fields)._isHearing = false;
  }
  return iVar1 == 0;
}



// ===== EnemyEars.<HearsTime>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE1F9C0 (file offset 0xE1B9C0)
// il2cpp signature: Il2CppObject* EnemyEars__HearsTime_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (EnemyEars__HearsTime_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyEars_<HearsTime>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (EnemyEars__HearsTime_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnemyEars.<HearsTime>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE1F9C8 (file offset 0xE1B9C8)
// il2cpp signature: void EnemyEars__HearsTime_d__5__System_Collections_IEnumerator_Reset (EnemyEars__HearsTime_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyEars_<HearsTime>d__5__System_Collections_IEnumerator_Reset
               (EnemyEars__HearsTime_d__5_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_EnemyEars_<HearsTime>d__5_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EnemyEars.<HearsTime>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE1FA00 (file offset 0xE1BA00)
// il2cpp signature: Il2CppObject* EnemyEars__HearsTime_d__5__System_Collections_IEnumerator_get_Current (EnemyEars__HearsTime_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyEars_<HearsTime>d__5__System_Collections_IEnumerator_get_Current
          (EnemyEars__HearsTime_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


