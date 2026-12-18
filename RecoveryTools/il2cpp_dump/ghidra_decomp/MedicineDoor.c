// Ghidra 11.4.2 decompilation of IL2CPP class MedicineDoor from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MedicineDoor$$Start  @ VA 0xE2A9F4 (file offset 0xE269F4)
// il2cpp signature: void MedicineDoor__Start (MedicineDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor__Start(MedicineDoor_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  char cVar4;
  UnityEngine_Transform_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  float fVar5;
  float fVar6;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  float fVar8;
  undefined8 uVar10;
  undefined1 auVar11 [16];
  float fVar12;
  undefined1 auVar14 [16];
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  float fVar17;
  float fVar18;
  undefined1 auVar19 [16];
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar20;
  UnityEngine_Quaternion_o UVar21;
  float fVar7;
  float fVar9;
  float fVar13;
  
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UVar20 = UnityEngine_Transform__get_rotation(__this_00,(MethodInfo *)0x0);
    cVar4 = cRam000000000205a0ce;
    fVar17 = UVar20.fields.w;
    fVar12 = UVar20.fields.z;
    fVar8 = UVar20.fields.y;
    fVar6 = UVar20.fields.x;
    *(float *)&(__this->fields).super.field_0x64 = fVar6;
    (__this->fields)._from.fields.x = fVar8;
    (__this->fields)._from.fields.y = fVar12;
    (__this->fields)._from.fields.z = fVar17;
    if (cVar4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    uVar10 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18);
    euler.fields.x = (float)uVar10 * -90.0 * 0.017453292;
    euler.fields.z =
         *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x20) * -90.0 * 0.017453292;
    euler.fields.y = (float)((ulong)uVar10 >> 0x20) * -90.0 * 0.017453292;
    UVar21 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
    fVar18 = UVar21.fields.w;
    fVar13 = UVar21.fields.z;
    fVar9 = UVar21.fields.y;
    fVar7 = UVar21.fields.x;
    auVar19._4_4_ = fVar18;
    auVar19._0_4_ = fVar18;
    auVar19._8_4_ = fVar18;
    auVar19._12_4_ = fVar18;
    auVar11._4_4_ = fVar18;
    auVar11._0_4_ = fVar7;
    auVar11._8_4_ = extraout_var;
    auVar11._12_4_ = extraout_var_00;
    auVar19 = NEON_ext(auVar19,auVar11,4,1);
    auVar14._4_4_ = fVar18;
    auVar14._0_4_ = fVar7;
    auVar14._8_4_ = fVar13;
    auVar14._12_4_ = extraout_var_00;
    auVar16._4_4_ = fVar18;
    auVar16._0_4_ = fVar7;
    auVar16._8_4_ = fVar13;
    auVar16._12_4_ = extraout_var_00;
    auVar14 = NEON_ext(auVar14,auVar16,4,1);
    fVar5 = auVar14._4_4_;
    uVar10 = UVar20.fields._4_8_;
    auVar1._8_4_ = fVar6;
    auVar1._0_8_ = uVar10;
    auVar1._12_4_ = fVar8;
    auVar2._8_4_ = fVar6;
    auVar2._0_8_ = uVar10;
    auVar2._12_4_ = fVar8;
    auVar11 = NEON_ext(auVar1,auVar2,0xc,1);
    auVar15._4_4_ = fVar9;
    auVar15._0_4_ = fVar5;
    auVar15._8_4_ = fVar5;
    auVar15._12_4_ = auVar14._12_4_;
    auVar3._8_4_ = fVar6;
    auVar3._0_8_ = uVar10;
    auVar3._12_4_ = fVar8;
    auVar11 = NEON_ext(auVar11,auVar3,8,1);
    auVar16 = NEON_rev64(auVar15,4);
    (__this->fields)._to.fields.y =
         (fVar17 * fVar13 + fVar12 * auVar19._8_4_ + fVar6 * fVar9) - auVar11._8_4_ * auVar16._8_4_;
    (__this->fields)._to.fields.z =
         ((fVar17 * fVar18 - fVar6 * auVar19._12_4_) - fVar8 * fVar9) -
         auVar11._12_4_ * auVar16._12_4_;
    *(ulong *)&(__this->fields)._from.fields.w =
         CONCAT44((fVar8 * fVar18 + fVar17 * fVar9 + fVar12 * auVar14._12_4_) -
                  auVar11._4_4_ * auVar16._4_4_,
                  (fVar17 * fVar7 + fVar6 * auVar19._0_4_ + fVar8 * fVar5) -
                  auVar11._0_4_ * auVar16._0_4_);
    routine = MedicineDoor__CheckStateDoor(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineDoor$$CheckStateDoor  @ VA 0xE2AB70 (file offset 0xE26B70)
// il2cpp signature: System_Collections_IEnumerator_o* MedicineDoor__CheckStateDoor (MedicineDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MedicineDoor__CheckStateDoor(MedicineDoor_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a106 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineDoor_<CheckStateDoor>d__5_TypeInfo);
    bRam000000000205a106 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MedicineDoor_<CheckStateDoor>d__5_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$.ctor  @ VA 0xE2ABD0 (file offset 0xE26BD0)
// il2cpp signature: void MedicineDoor__CheckStateDoor_d__5___ctor (MedicineDoor__CheckStateDoor_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<CheckStateDoor>d__5___ctor
               (MedicineDoor__CheckStateDoor_d__5_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MedicineDoor$$Operate  @ VA 0xE2ABF8 (file offset 0xE26BF8)
// il2cpp signature: bool MedicineDoor__Operate (MedicineDoor_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineDoor__Operate(MedicineDoor_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a107 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3549);
    bRam000000000205a107 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_3549,sourceObject,false,
                         (MethodInfo *)0x0);
      routine = MedicineDoor__Rotate(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      pSVar2 = (__this->fields).super.usedList;
      if (pSVar2 != (System_Boolean_array *)0x0) {
        if ((int)pSVar2->max_length != 0) {
          pSVar2->m_Items[0] = true;
          return true;
        }
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineDoor$$Rotate  @ VA 0xE2ACC0 (file offset 0xE26CC0)
// il2cpp signature: System_Collections_IEnumerator_o* MedicineDoor__Rotate (MedicineDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * MedicineDoor__Rotate(MedicineDoor_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a108 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineDoor_<Rotate>d__7_TypeInfo);
    bRam000000000205a108 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_MedicineDoor_<Rotate>d__7_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MedicineDoor.<Rotate>d__7$$.ctor  @ VA 0xE2AD20 (file offset 0xE26D20)
// il2cpp signature: void MedicineDoor__Rotate_d__7___ctor (MedicineDoor__Rotate_d__7_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<Rotate>d__7___ctor
               (MedicineDoor__Rotate_d__7_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MedicineDoor$$.ctor  @ VA 0xE2AD48 (file offset 0xE26D48)
// il2cpp signature: void MedicineDoor___ctor (MedicineDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor___ctor(MedicineDoor_o *__this,MethodInfo *method)

{
  long lVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a109 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a109 = 1;
    method = extraout_x1;
  }
  lVar1 = _DAT_01eded50;
  (__this->fields).speed = 1.0;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MedicineDoor.<>c$$.cctor  @ VA 0xE2ADB0 (file offset 0xE26DB0)
// il2cpp signature: void MedicineDoor___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a10a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineDoor_<>c_TypeInfo);
    bRam000000000205a10a = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_MedicineDoor_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_MedicineDoor_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== MedicineDoor.<>c$$.ctor  @ VA 0xE2AE0C (file offset 0xE26E0C)
// il2cpp signature: void MedicineDoor___c___ctor (MedicineDoor___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<>c___ctor(MedicineDoor___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MedicineDoor.<>c$$<CheckStateDoor>b__5_0  @ VA 0xE2AE14 (file offset 0xE26E14)
// il2cpp signature: bool MedicineDoor___c___CheckStateDoor_b__5_0 (MedicineDoor___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineDoor_<>c__<CheckStateDoor>b__5_0(MedicineDoor___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$System.IDisposable.Dispose  @ VA 0xE2AE1C (file offset 0xE26E1C)
// il2cpp signature: void MedicineDoor__CheckStateDoor_d__5__System_IDisposable_Dispose (MedicineDoor__CheckStateDoor_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<CheckStateDoor>d__5__System_IDisposable_Dispose
               (MedicineDoor__CheckStateDoor_d__5_o *__this,MethodInfo *method)

{
  return;
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$MoveNext  @ VA 0xE2AE20 (file offset 0xE26E20)
// il2cpp signature: bool MedicineDoor__CheckStateDoor_d__5__MoveNext (MedicineDoor__CheckStateDoor_d__5_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineDoor_<CheckStateDoor>d__5__MoveNext
               (MedicineDoor__CheckStateDoor_d__5_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_WaitForSeconds_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MedicineDoor_o *__this_03;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a10b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MedicineDoor_<>c_<CheckStateDoor>b__5_0__);
    il2cpp_codegen_initialize_runtime_metadata(&MedicineDoor_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a10b = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_02 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_02,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_02;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    __this_03 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_03 == (MedicineDoor_o *)0x0) {
LAB_00e2afc4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    source = (__this_03->fields).super.usedList;
    if (*(int *)(_MedicineDoor_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method = extraout_x1_00;
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(_MedicineDoor_<>c_TypeInfo + 0xb8) + 8)
    ;
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_MedicineDoor_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_01;
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878,method);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_MedicineDoor_<>c_TypeInfo + 0xb8) + 8) =
           predicate;
    }
    bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       _Method_System_Linq_Enumerable_All<bool>__);
    if (bVar2) {
      __this_00 = (__this_03->fields).sleepingPills;
      if (__this_00 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e2afc4;
      bVar2 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
      if (bVar2) {
        __this_01 = UnityEngine_Component__get_transform
                              ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
        if (__this_01 == (UnityEngine_Transform_o *)0x0) goto LAB_00e2afc4;
        UnityEngine_Transform__set_rotation
                  (__this_01,
                   (UnityEngine_Quaternion_o)
                   *(UnityEngine_Quaternion_Fields *)&(__this_03->fields)._from.fields.w,
                   (MethodInfo *)0x0);
      }
    }
  }
  return iVar1 == 0;
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2AFC8 (file offset 0xE26FC8)
// il2cpp signature: Il2CppObject* MedicineDoor__CheckStateDoor_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (MedicineDoor__CheckStateDoor_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineDoor_<CheckStateDoor>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MedicineDoor__CheckStateDoor_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE2AFD0 (file offset 0xE26FD0)
// il2cpp signature: void MedicineDoor__CheckStateDoor_d__5__System_Collections_IEnumerator_Reset (MedicineDoor__CheckStateDoor_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<CheckStateDoor>d__5__System_Collections_IEnumerator_Reset
               (MedicineDoor__CheckStateDoor_d__5_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MedicineDoor_<CheckStateDoor>d__5_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MedicineDoor.<CheckStateDoor>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE2B008 (file offset 0xE27008)
// il2cpp signature: Il2CppObject* MedicineDoor__CheckStateDoor_d__5__System_Collections_IEnumerator_get_Current (MedicineDoor__CheckStateDoor_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineDoor_<CheckStateDoor>d__5__System_Collections_IEnumerator_get_Current
          (MedicineDoor__CheckStateDoor_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MedicineDoor.<Rotate>d__7$$System.IDisposable.Dispose  @ VA 0xE2B010 (file offset 0xE27010)
// il2cpp signature: void MedicineDoor__Rotate_d__7__System_IDisposable_Dispose (MedicineDoor__Rotate_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<Rotate>d__7__System_IDisposable_Dispose
               (MedicineDoor__Rotate_d__7_o *__this,MethodInfo *method)

{
  return;
}



// ===== MedicineDoor.<Rotate>d__7$$MoveNext  @ VA 0xE2B014 (file offset 0xE27014)
// il2cpp signature: bool MedicineDoor__Rotate_d__7__MoveNext (MedicineDoor__Rotate_d__7_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineDoor_<Rotate>d__7__MoveNext(MedicineDoor__Rotate_d__7_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Transform_o *__this_00;
  MedicineDoor_o *__this_01;
  float fVar2;
  float fVar3;
  UnityEngine_Quaternion_o value;
  
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 != 1) {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields)._elapsed_5__2 = 0.0;
  }
  (__this->fields).__1__state = -1;
  if (__this_01 != (MedicineDoor_o *)0x0) {
    fVar2 = (__this->fields)._elapsed_5__2;
    fVar3 = (__this_01->fields).speed;
    __this_00 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (fVar2 < fVar3) {
      value = UnityEngine_Quaternion__Slerp
                        (*(UnityEngine_Quaternion_Fields *)&(__this_01->fields).super.field_0x64,
                         *(UnityEngine_Quaternion_Fields *)&(__this_01->fields)._from.fields.w,
                         (__this->fields)._elapsed_5__2 / (__this_01->fields).speed,
                         (MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_rotation(__this_00,value,(MethodInfo *)0x0);
        fVar3 = (__this->fields)._elapsed_5__2;
        fVar2 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        (__this->fields)._elapsed_5__2 = fVar3 + fVar2;
        return true;
      }
    }
    else if (__this_00 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation
                (__this_00,
                 (UnityEngine_Quaternion_o)
                 *(UnityEngine_Quaternion_Fields *)&(__this_01->fields)._from.fields.w,
                 (MethodInfo *)0x0);
      return false;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineDoor.<Rotate>d__7$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2B104 (file offset 0xE27104)
// il2cpp signature: Il2CppObject* MedicineDoor__Rotate_d__7__System_Collections_Generic_IEnumerator_System_Object__get_Current (MedicineDoor__Rotate_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineDoor_<Rotate>d__7__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MedicineDoor__Rotate_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MedicineDoor.<Rotate>d__7$$System.Collections.IEnumerator.Reset  @ VA 0xE2B10C (file offset 0xE2710C)
// il2cpp signature: void MedicineDoor__Rotate_d__7__System_Collections_IEnumerator_Reset (MedicineDoor__Rotate_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineDoor_<Rotate>d__7__System_Collections_IEnumerator_Reset
               (MedicineDoor__Rotate_d__7_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_MedicineDoor_<Rotate>d__7_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MedicineDoor.<Rotate>d__7$$System.Collections.IEnumerator.get_Current  @ VA 0xE2B144 (file offset 0xE27144)
// il2cpp signature: Il2CppObject* MedicineDoor__Rotate_d__7__System_Collections_IEnumerator_get_Current (MedicineDoor__Rotate_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineDoor_<Rotate>d__7__System_Collections_IEnumerator_get_Current
          (MedicineDoor__Rotate_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


