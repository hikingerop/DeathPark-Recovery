// Ghidra 11.4.2 decompilation of IL2CPP class DoorBase from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DoorBase$$Rotate  @ VA 0xE30AA4 (file offset 0xE2CAA4)
// il2cpp signature: System_Collections_IEnumerator_o* DoorBase__Rotate (DoorBase_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
DoorBase__Rotate(DoorBase_o *__this,Door_o *door,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a153 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DoorBase_<Rotate>d__3_TypeInfo);
    bRam000000000205a153 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_DoorBase_<Rotate>d__3_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)door;
  __this_00[2].monitor = __this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== DoorBase.<Rotate>d__3$$.ctor  @ VA 0xE30B10 (file offset 0xE2CB10)
// il2cpp signature: void DoorBase__Rotate_d__3___ctor (DoorBase__Rotate_d__3_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<Rotate>d__3___ctor
               (DoorBase__Rotate_d__3_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== DoorBase$$CloseDoorOcclusion  @ VA 0xE30B38 (file offset 0xE2CB38)
// il2cpp signature: System_Collections_IEnumerator_o* DoorBase__CloseDoorOcclusion (DoorBase_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
DoorBase__CloseDoorOcclusion(DoorBase_o *__this,Door_o *door,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a154 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DoorBase_<CloseDoorOcclusion>d__4_TypeInfo);
    bRam000000000205a154 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_DoorBase_<CloseDoorOcclusion>d__4_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)door;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$.ctor  @ VA 0xE30B98 (file offset 0xE2CB98)
// il2cpp signature: void DoorBase__CloseDoorOcclusion_d__4___ctor (DoorBase__CloseDoorOcclusion_d__4_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<CloseDoorOcclusion>d__4___ctor
               (DoorBase__CloseDoorOcclusion_d__4_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== DoorBase$$.ctor  @ VA 0xE30BC0 (file offset 0xE2CBC0)
// il2cpp signature: void DoorBase___ctor (DoorBase_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase___ctor(DoorBase_o *__this,MethodInfo *method)

{
  MethodInfo_1061248 *method_00;
  
  if ((bRam000000000205a155 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Door>__ctor__);
    bRam000000000205a155 = 1;
  }
  method_00 = _Method_State<Door>__ctor__;
  (__this->fields)._duration = 0.5;
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,method_00);
  return;
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$System.IDisposable.Dispose  @ VA 0xE30C10 (file offset 0xE2CC10)
// il2cpp signature: void DoorBase__CloseDoorOcclusion_d__4__System_IDisposable_Dispose (DoorBase__CloseDoorOcclusion_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<CloseDoorOcclusion>d__4__System_IDisposable_Dispose
               (DoorBase__CloseDoorOcclusion_d__4_o *__this,MethodInfo *method)

{
  return;
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$MoveNext  @ VA 0xE30C14 (file offset 0xE2CC14)
// il2cpp signature: bool DoorBase__CloseDoorOcclusion_d__4__MoveNext (DoorBase__CloseDoorOcclusion_d__4_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorBase_<CloseDoorOcclusion>d__4__MoveNext
               (DoorBase__CloseDoorOcclusion_d__4_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Object_o *x;
  bool bVar2;
  Door_o *pDVar3;
  UnityEngine_GameObject_o *pUVar4;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *extraout_x1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a156 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<OcclusionPortal>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a156 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_00,0.5,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pDVar3 = (__this->fields).door;
    (__this->fields).__1__state = -1;
    if ((pDVar3 != (Door_o *)0x0) &&
       (pUVar4 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)pDVar3,(MethodInfo *)0x0),
       pUVar4 != (UnityEngine_GameObject_o *)0x0)) {
      UVar5 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                        (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      x = pUStack_28;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar5.monitor);
      }
      bVar2 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (!bVar2) goto LAB_00e30d38;
      pDVar3 = (__this->fields).door;
      if ((pDVar3 != (Door_o *)0x0) &&
         (pUVar4 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pDVar3,(MethodInfo *)0x0),
         pUVar4 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
        if (pUStack_28 != (UnityEngine_Object_o *)0x0) {
          UnityEngine_OcclusionPortal__set_open
                    ((UnityEngine_OcclusionPortal_o *)pUStack_28,false,(MethodInfo *)0x0);
          goto LAB_00e30d38;
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e30d38:
  return iVar1 == 0;
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE30D54 (file offset 0xE2CD54)
// il2cpp signature: Il2CppObject* DoorBase__CloseDoorOcclusion_d__4__System_Collections_Generic_IEnumerator_System_Object__get_Current (DoorBase__CloseDoorOcclusion_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorBase_<CloseDoorOcclusion>d__4__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (DoorBase__CloseDoorOcclusion_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$System.Collections.IEnumerator.Reset  @ VA 0xE30D5C (file offset 0xE2CD5C)
// il2cpp signature: void DoorBase__CloseDoorOcclusion_d__4__System_Collections_IEnumerator_Reset (DoorBase__CloseDoorOcclusion_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<CloseDoorOcclusion>d__4__System_Collections_IEnumerator_Reset
               (DoorBase__CloseDoorOcclusion_d__4_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_DoorBase_<CloseDoorOcclusion>d__4_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== DoorBase.<CloseDoorOcclusion>d__4$$System.Collections.IEnumerator.get_Current  @ VA 0xE30D94 (file offset 0xE2CD94)
// il2cpp signature: Il2CppObject* DoorBase__CloseDoorOcclusion_d__4__System_Collections_IEnumerator_get_Current (DoorBase__CloseDoorOcclusion_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorBase_<CloseDoorOcclusion>d__4__System_Collections_IEnumerator_get_Current
          (DoorBase__CloseDoorOcclusion_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorBase.<Rotate>d__3$$System.IDisposable.Dispose  @ VA 0xE30D9C (file offset 0xE2CD9C)
// il2cpp signature: void DoorBase__Rotate_d__3__System_IDisposable_Dispose (DoorBase__Rotate_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<Rotate>d__3__System_IDisposable_Dispose
               (DoorBase__Rotate_d__3_o *__this,MethodInfo *method)

{
  return;
}



// ===== DoorBase.<Rotate>d__3$$MoveNext  @ VA 0xE30DA0 (file offset 0xE2CDA0)
// il2cpp signature: bool DoorBase__Rotate_d__3__MoveNext (DoorBase__Rotate_d__3_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorBase_<Rotate>d__3__MoveNext(DoorBase__Rotate_d__3_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  Door_o *pDVar5;
  UnityEngine_Transform_o *pUVar6;
  DoorBase_o *pDVar7;
  float fVar8;
  float fVar9;
  float fVar11;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  float fVar12;
  undefined8 uVar14;
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar18 [16];
  float fVar19;
  float fVar20;
  undefined1 auVar21 [16];
  undefined1 auVar22 [16];
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar23;
  UnityEngine_Quaternion_o UVar24;
  float fVar10;
  float fVar13;
  float fVar17;
  
  iVar1 = (__this->fields).__1__state;
  pDVar7 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    fVar9 = (__this->fields)._counter_5__4;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    pDVar5 = (__this->fields).door;
    (__this->fields).__1__state = -1;
    if (pDVar5 == (Door_o *)0x0) goto LAB_00e30ff4;
    (pDVar5->fields)._CanUse_k__BackingField = false;
    pUVar6 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)pDVar5,(MethodInfo *)0x0);
    if (pUVar6 == (UnityEngine_Transform_o *)0x0) goto LAB_00e30ff4;
    UVar23 = UnityEngine_Transform__get_rotation(pUVar6,(MethodInfo *)0x0);
    pDVar5 = (__this->fields).door;
    (__this->fields)._from_5__2.fields.x = UVar23.fields.x;
    (__this->fields)._from_5__2.fields.y = UVar23.fields.y;
    (__this->fields)._from_5__2.fields.z = UVar23.fields.z;
    (__this->fields)._from_5__2.fields.w = UVar23.fields.w;
    if ((pDVar5 == (Door_o *)0x0) ||
       (pUVar6 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pDVar5,(MethodInfo *)0x0),
       pUVar6 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e30ff4;
    UVar23 = UnityEngine_Transform__get_rotation(pUVar6,(MethodInfo *)0x0);
    fVar19 = UVar23.fields.w;
    fVar12 = UVar23.fields.y;
    fVar11 = UVar23.fields.x;
    if (cRam000000000205a0ce == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    pDVar5 = (__this->fields).door;
    if (pDVar5 == (Door_o *)0x0) goto LAB_00e30ff4;
    fVar9 = (pDVar5->fields)._RotationAngle_k__BackingField;
    uVar14 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18);
    euler.fields.x = (float)uVar14 * fVar9 * 0.017453292;
    euler.fields.z =
         *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x20) * fVar9 * 0.017453292;
    euler.fields.y = (float)((ulong)uVar14 >> 0x20) * fVar9 * 0.017453292;
    UVar24 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
    fVar20 = UVar24.fields.w;
    fVar17 = UVar24.fields.z;
    fVar13 = UVar24.fields.y;
    fVar10 = UVar24.fields.x;
    fVar9 = 0.0;
    (__this->fields)._counter_5__4 = 0.0;
    auVar21._4_4_ = fVar20;
    auVar21._0_4_ = fVar20;
    auVar21._8_4_ = fVar20;
    auVar21._12_4_ = fVar20;
    auVar16._4_4_ = fVar20;
    auVar16._0_4_ = fVar10;
    auVar16._8_4_ = extraout_var;
    auVar16._12_4_ = extraout_var_00;
    auVar21 = NEON_ext(auVar21,auVar16,4,1);
    auVar18._4_4_ = fVar20;
    auVar18._0_4_ = fVar10;
    auVar18._8_4_ = fVar17;
    auVar18._12_4_ = extraout_var_00;
    auVar22._4_4_ = fVar20;
    auVar22._0_4_ = fVar10;
    auVar22._8_4_ = fVar17;
    auVar22._12_4_ = extraout_var_00;
    auVar18 = NEON_ext(auVar18,auVar22,4,1);
    fVar8 = auVar18._4_4_;
    auVar15._4_4_ = fVar13;
    auVar15._0_4_ = fVar8;
    auVar15._8_4_ = fVar8;
    auVar15._12_4_ = auVar18._12_4_;
    uVar14 = UVar23.fields._4_8_;
    auVar2._8_4_ = fVar11;
    auVar2._0_8_ = uVar14;
    auVar2._12_4_ = fVar12;
    auVar3._8_4_ = fVar11;
    auVar3._0_8_ = uVar14;
    auVar3._12_4_ = fVar12;
    auVar22 = NEON_ext(auVar2,auVar3,0xc,1);
    auVar16 = NEON_rev64(auVar15,4);
    auVar4._8_4_ = fVar11;
    auVar4._0_8_ = uVar14;
    auVar4._12_4_ = fVar12;
    auVar22 = NEON_ext(auVar22,auVar4,8,1);
    (__this->fields)._to_5__3.fields.z =
         (fVar19 * fVar17 + UVar23.fields.z * auVar21._8_4_ + fVar11 * fVar13) -
         auVar22._8_4_ * auVar16._8_4_;
    (__this->fields)._to_5__3.fields.w =
         ((fVar19 * fVar20 - fVar11 * auVar21._12_4_) - fVar12 * fVar13) -
         auVar22._12_4_ * auVar16._12_4_;
    (__this->fields)._to_5__3.fields.x =
         (fVar19 * fVar10 + fVar11 * auVar21._0_4_ + fVar12 * fVar8) - auVar22._0_4_ * auVar16._0_4_
    ;
    (__this->fields)._to_5__3.fields.y =
         (fVar12 * fVar20 + fVar19 * fVar13 + UVar23.fields.z * auVar18._12_4_) -
         auVar22._4_4_ * auVar16._4_4_;
  }
  if (pDVar7 != (DoorBase_o *)0x0) {
    if ((pDVar7->fields)._duration <= fVar9) {
      pDVar5 = (__this->fields).door;
      if (pDVar5 != (Door_o *)0x0) {
        (pDVar5->fields)._CanUse_k__BackingField = true;
        return false;
      }
    }
    else {
      fVar11 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      pDVar5 = (__this->fields).door;
      (__this->fields)._counter_5__4 = fVar9 + fVar11;
      if (pDVar5 != (Door_o *)0x0) {
        pUVar6 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pDVar5,(MethodInfo *)0x0);
        UVar23 = UnityEngine_Quaternion__Slerp
                           ((__this->fields)._from_5__2.fields,(__this->fields)._to_5__3.fields,
                            (__this->fields)._counter_5__4 / (pDVar7->fields)._duration,
                            (MethodInfo *)0x0);
        if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
          UnityEngine_Transform__set_rotation(pUVar6,UVar23,(MethodInfo *)0x0);
          (__this->fields).__2__current = (Il2CppObject *)0x0;
          (__this->fields).__1__state = 1;
          return true;
        }
      }
    }
  }
LAB_00e30ff4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DoorBase.<Rotate>d__3$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE30FF8 (file offset 0xE2CFF8)
// il2cpp signature: Il2CppObject* DoorBase__Rotate_d__3__System_Collections_Generic_IEnumerator_System_Object__get_Current (DoorBase__Rotate_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorBase_<Rotate>d__3__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (DoorBase__Rotate_d__3_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorBase.<Rotate>d__3$$System.Collections.IEnumerator.Reset  @ VA 0xE31000 (file offset 0xE2D000)
// il2cpp signature: void DoorBase__Rotate_d__3__System_Collections_IEnumerator_Reset (DoorBase__Rotate_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorBase_<Rotate>d__3__System_Collections_IEnumerator_Reset
               (DoorBase__Rotate_d__3_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_DoorBase_<Rotate>d__3_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== DoorBase.<Rotate>d__3$$System.Collections.IEnumerator.get_Current  @ VA 0xE31038 (file offset 0xE2D038)
// il2cpp signature: Il2CppObject* DoorBase__Rotate_d__3__System_Collections_IEnumerator_get_Current (DoorBase__Rotate_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorBase_<Rotate>d__3__System_Collections_IEnumerator_get_Current
          (DoorBase__Rotate_d__3_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


