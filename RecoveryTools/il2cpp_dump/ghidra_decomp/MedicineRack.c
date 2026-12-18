// Ghidra 11.4.2 decompilation of IL2CPP class MedicineRack from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MedicineRack$$Operate  @ VA 0xE338D8 (file offset 0xE2F8D8)
// il2cpp signature: void MedicineRack__Operate (MedicineRack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRack__Operate(MedicineRack_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *method_00;
  UnityEngine_Transform_o *objectToMove;
  UnityEngine_Transform_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  Il2CppClass *__this_00;
  UnityEngine_Vector3_o a;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o UVar5;
  
  if ((bRam000000000205a17a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8202);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15799);
    bRam000000000205a17a = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_15799,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    method_00 = (MethodInfo *)
                UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_8202,
                         (UnityEngine_GameObject_o *)method_00,false,(MethodInfo *)0x0);
      objectToMove = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
        a = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
          UVar3 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
          pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
            UVar4 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
            pUVar2 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
            if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
              UVar5 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
              UVar5.fields.z = UVar5.fields.z + 1.1;
              UVar5.fields.y = UVar4.fields.y;
              UVar5.fields.x = UVar3.fields.x;
              routine = MedicineRack__MoveFromTo
                                  (__this,objectToMove,a,UVar5,(__this->fields).speed,method_00);
              UnityEngine_MonoBehaviour__StartCoroutine
                        ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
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



// ===== MedicineRack$$MoveFromTo  @ VA 0xE33A84 (file offset 0xE2FA84)
// il2cpp signature: System_Collections_IEnumerator_o* MedicineRack__MoveFromTo (MedicineRack_o* __this, UnityEngine_Transform_o* objectToMove, UnityEngine_Vector3_o a, UnityEngine_Vector3_o b, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MedicineRack__MoveFromTo
          (MedicineRack_o *__this,UnityEngine_Transform_o *objectToMove,UnityEngine_Vector3_o a,
          UnityEngine_Vector3_o b,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a17b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineRack_<MoveFromTo>d__2_TypeInfo);
    bRam000000000205a17b = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_MedicineRack_<MoveFromTo>d__2_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[4].klass = (Il2CppClass *)objectToMove;
  __this_00[4].monitor = __this;
  *(float *)&__this_00[2].monitor = a.fields.y;
  *(float *)((long)&__this_00[2].monitor + 4) = a.fields.z;
  *(float *)&__this_00[3].klass = b.fields.x;
  *(float *)((long)&__this_00[3].klass + 4) = b.fields.y;
  *(float *)&__this_00[3].monitor = b.fields.z;
  *(float *)&__this_00[2].klass = speed;
  *(float *)((long)&__this_00[2].klass + 4) = a.fields.x;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MedicineRack.<MoveFromTo>d__2$$.ctor  @ VA 0xE33B3C (file offset 0xE2FB3C)
// il2cpp signature: void MedicineRack__MoveFromTo_d__2___ctor (MedicineRack__MoveFromTo_d__2_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRack_<MoveFromTo>d__2___ctor
               (MedicineRack__MoveFromTo_d__2_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MedicineRack$$.ctor  @ VA 0xE33B64 (file offset 0xE2FB64)
// il2cpp signature: void MedicineRack___ctor (MedicineRack_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRack___ctor(MedicineRack_o *__this,MethodInfo *method)

{
  (__this->fields).speed = 0.6;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MedicineRack.<MoveFromTo>d__2$$System.IDisposable.Dispose  @ VA 0xE33B78 (file offset 0xE2FB78)
// il2cpp signature: void MedicineRack__MoveFromTo_d__2__System_IDisposable_Dispose (MedicineRack__MoveFromTo_d__2_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRack_<MoveFromTo>d__2__System_IDisposable_Dispose
               (MedicineRack__MoveFromTo_d__2_o *__this,MethodInfo *method)

{
  return;
}



// ===== MedicineRack.<MoveFromTo>d__2$$MoveNext  @ VA 0xE33B7C (file offset 0xE2FB7C)
// il2cpp signature: bool MedicineRack__MoveFromTo_d__2__MoveNext (MedicineRack__MoveFromTo_d__2_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineRack_<MoveFromTo>d__2__MoveNext
               (MedicineRack__MoveFromTo_d__2_o *__this,MethodInfo *method)

{
  int iVar1;
  char cVar2;
  UnityEngine_Transform_o *pUVar3;
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  MedicineRack_o *obj;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  float fVar12;
  float fVar13;
  float fVar14;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a17c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForFixedUpdate_TypeInfo);
    bRam000000000205a17c = 1;
    method = extraout_x1;
  }
  cVar2 = cRam000000000205a0d2;
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 1) {
    fVar12 = (__this->fields)._t_5__3;
    obj = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (1.0 < fVar12) {
      pUVar3 = (__this->fields).objectToMove;
      if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_localPosition
                  (pUVar3,(UnityEngine_Vector3_o)(__this->fields).b.fields,(MethodInfo *)0x0);
        if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_Object__Destroy((UnityEngine_Object_o *)obj,(MethodInfo *)0x0);
        return false;
      }
      goto LAB_00e33d6c;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    fVar8 = (__this->fields).speed;
    fVar9 = (__this->fields).a.fields.x;
    fVar10 = (__this->fields).a.fields.y;
    fVar11 = (__this->fields).a.fields.z;
    fVar12 = (__this->fields).b.fields.x;
    fVar13 = (__this->fields).b.fields.y;
    fVar14 = (__this->fields).b.fields.z;
    (__this->fields).__1__state = -1;
    if (cVar2 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8,method);
      cRam000000000205a0d2 = '\x01';
    }
    fVar9 = fVar9 - fVar12;
    fVar10 = fVar10 - fVar13;
    fVar11 = fVar11 - fVar14;
    if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    fVar13 = UnityEngine_Time__get_fixedDeltaTime((MethodInfo *)0x0);
    (__this->fields)._t_5__3 = 0.0;
    fVar12 = 0.0;
    (__this->fields)._step_5__2 =
         (fVar8 / SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar11 * fVar11)) * fVar13;
  }
  pUVar3 = (__this->fields).objectToMove;
  fVar12 = fVar12 + (__this->fields)._step_5__2;
  (__this->fields)._t_5__3 = fVar12;
  if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
    uVar6 = (__this->fields).b.fields.x;
    uVar7 = (__this->fields).b.fields.y;
    fVar8 = 1.0;
    if (fVar12 <= 1.0) {
      fVar8 = fVar12;
    }
    uVar4 = (__this->fields).a.fields.x;
    uVar5 = (__this->fields).a.fields.y;
    fVar9 = 0.0;
    if (0.0 <= fVar12) {
      fVar9 = fVar8;
    }
    fVar12 = (__this->fields).a.fields.z;
    value.fields.x = (float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar9;
    value.fields.z = fVar12 + fVar9 * ((__this->fields).b.fields.z - fVar12);
    value.fields.y = (float)uVar5 + ((float)uVar7 - (float)uVar5) * fVar9;
    UnityEngine_Transform__set_localPosition(pUVar3,value,(MethodInfo *)0x0);
    __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_UnityEngine_WaitForFixedUpdate_TypeInfo);
    UnityEngine_WaitForFixedUpdate___ctor
              ((UnityEngine_WaitForFixedUpdate_o *)__this_00,(MethodInfo *)0x0);
    (__this->fields).__2__current = __this_00;
    (__this->fields).__1__state = 1;
    return true;
  }
LAB_00e33d6c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineRack.<MoveFromTo>d__2$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE33D70 (file offset 0xE2FD70)
// il2cpp signature: Il2CppObject* MedicineRack__MoveFromTo_d__2__System_Collections_Generic_IEnumerator_System_Object__get_Current (MedicineRack__MoveFromTo_d__2_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineRack_<MoveFromTo>d__2__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MedicineRack__MoveFromTo_d__2_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MedicineRack.<MoveFromTo>d__2$$System.Collections.IEnumerator.Reset  @ VA 0xE33D78 (file offset 0xE2FD78)
// il2cpp signature: void MedicineRack__MoveFromTo_d__2__System_Collections_IEnumerator_Reset (MedicineRack__MoveFromTo_d__2_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRack_<MoveFromTo>d__2__System_Collections_IEnumerator_Reset
               (MedicineRack__MoveFromTo_d__2_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_MedicineRack_<MoveFromTo>d__2_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MedicineRack.<MoveFromTo>d__2$$System.Collections.IEnumerator.get_Current  @ VA 0xE33DB0 (file offset 0xE2FDB0)
// il2cpp signature: Il2CppObject* MedicineRack__MoveFromTo_d__2__System_Collections_IEnumerator_get_Current (MedicineRack__MoveFromTo_d__2_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineRack_<MoveFromTo>d__2__System_Collections_IEnumerator_get_Current
          (MedicineRack__MoveFromTo_d__2_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


