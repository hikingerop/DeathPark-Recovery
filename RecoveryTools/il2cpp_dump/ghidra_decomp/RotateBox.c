// Ghidra 11.4.2 decompilation of IL2CPP class RotateBox from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RotateBox$$Operate  @ VA 0xE343DC (file offset 0xE303DC)
// il2cpp signature: void RotateBox__Operate (RotateBox_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RotateBox__Operate(RotateBox_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_01;
  float angle;
  bool_conflict bVar3;
  Il2CppClass *pIVar4;
  
  if ((bRam000000000205a183 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7913);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7914);
    bRam000000000205a183 = 1;
  }
  bVar3 = (__this->fields)._CanUse;
  if ((bVar3 & ((__this->fields)._opended ^ 0xffU)) == 0) {
    if (bVar3 == false) {
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      pIVar4 = pIVar1[5].klass;
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pIVar4 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)pIVar4,_StringLiteral_7913,pUVar2,false,
                           (MethodInfo *)0x0);
        bVar3 = false;
        angle = 90.0;
        method_00 = extraout_x1_00;
        goto LAB_00e344e0;
      }
    }
  }
  else {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      pIVar4 = pIVar1[5].klass;
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pIVar4 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)pIVar4,_StringLiteral_7914,pUVar2,false,
                           (MethodInfo *)0x0);
        angle = -90.0;
        bVar3 = true;
        method_00 = extraout_x1;
LAB_00e344e0:
        if (cRam000000000205a0ce == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
          cRam000000000205a0ce = '\x01';
          method_00 = extraout_x1_01;
        }
        routine = RotateBox__Rotate(__this,(UnityEngine_Vector3_o)
                                           *(UnityEngine_Vector3_Fields *)
                                            (*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18)
                                    ,angle,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        (__this->fields)._CanUse = false;
        (__this->fields)._opended = bVar3;
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RotateBox$$Rotate  @ VA 0xE34554 (file offset 0xE30554)
// il2cpp signature: System_Collections_IEnumerator_o* RotateBox__Rotate (RotateBox_o* __this, UnityEngine_Vector3_o axis, float angle, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
RotateBox__Rotate(RotateBox_o *__this,UnityEngine_Vector3_o axis,float angle,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a184 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&RotateBox_<Rotate>d__4_TypeInfo);
    bRam000000000205a184 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_RotateBox_<Rotate>d__4_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  *(float *)&__this_00[2].monitor = axis.fields.x;
  *(float *)((long)&__this_00[2].monitor + 4) = axis.fields.y;
  *(float *)&__this_00[3].klass = axis.fields.z;
  *(float *)((long)&__this_00[3].klass + 4) = angle;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== RotateBox.<Rotate>d__4$$.ctor  @ VA 0xE345DC (file offset 0xE305DC)
// il2cpp signature: void RotateBox__Rotate_d__4___ctor (RotateBox__Rotate_d__4_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RotateBox_<Rotate>d__4___ctor
               (RotateBox__Rotate_d__4_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== RotateBox$$.ctor  @ VA 0xE34604 (file offset 0xE30604)
// il2cpp signature: void RotateBox___ctor (RotateBox_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RotateBox___ctor(RotateBox_o *__this,MethodInfo *method)

{
  (__this->fields).speed = 5.0;
  (__this->fields)._CanUse = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== RotateBox.<Rotate>d__4$$System.IDisposable.Dispose  @ VA 0xE3461C (file offset 0xE3061C)
// il2cpp signature: void RotateBox__Rotate_d__4__System_IDisposable_Dispose (RotateBox__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RotateBox_<Rotate>d__4__System_IDisposable_Dispose
               (RotateBox__Rotate_d__4_o *__this,MethodInfo *method)

{
  return;
}



// ===== RotateBox.<Rotate>d__4$$MoveNext  @ VA 0xE34620 (file offset 0xE30620)
// il2cpp signature: bool RotateBox__Rotate_d__4__MoveNext (RotateBox__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool RotateBox_<Rotate>d__4__MoveNext(RotateBox__Rotate_d__4_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  UnityEngine_Transform_o *pUVar4;
  RotateBox_o *__this_00;
  float fVar5;
  float fVar6;
  float fVar7;
  undefined1 extraout_var [12];
  undefined1 auVar8 [16];
  undefined1 auVar12 [16];
  float fVar13;
  undefined4 uVar14;
  undefined4 uVar21;
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  float fVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  undefined1 auVar26 [16];
  undefined1 auVar27 [16];
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar28;
  UnityEngine_Quaternion_o UVar29;
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  float fVar15;
  undefined1 auVar19 [16];
  undefined1 auVar20 [16];
  
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_00 == (RotateBox_o *)0x0) goto LAB_00e3484c;
    fVar7 = (__this->fields)._elapsed_5__4;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((__this_00 == (RotateBox_o *)0x0) ||
       (pUVar4 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       pUVar4 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e3484c;
    UVar28 = UnityEngine_Transform__get_rotation(pUVar4,(MethodInfo *)0x0);
    (__this->fields)._from_5__2.fields.x = UVar28.fields.x;
    (__this->fields)._from_5__2.fields.y = UVar28.fields.y;
    (__this->fields)._from_5__2.fields.z = UVar28.fields.z;
    (__this->fields)._from_5__2.fields.w = UVar28.fields.w;
    pUVar4 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) goto LAB_00e3484c;
    UVar28 = UnityEngine_Transform__get_rotation(pUVar4,(MethodInfo *)0x0);
    fVar23 = UVar28.fields.w;
    fVar22 = UVar28.fields.z;
    fVar13 = UVar28.fields.y;
    fVar6 = UVar28.fields.x;
    fVar25 = (__this->fields).axis.fields.z;
    fVar7 = (__this->fields).angle;
    uVar14 = (__this->fields).axis.fields.x;
    uVar21 = (__this->fields).axis.fields.y;
    euler.fields.x = (float)uVar14 * fVar7 * 0.017453292;
    (__this->fields)._to_5__3.fields.x = fVar6;
    (__this->fields)._to_5__3.fields.y = fVar13;
    (__this->fields)._to_5__3.fields.z = fVar22;
    (__this->fields)._to_5__3.fields.w = fVar23;
    euler.fields.z = fVar25 * fVar7 * 0.017453292;
    euler.fields.y = (float)uVar21 * fVar7 * 0.017453292;
    UVar29 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
    fVar24 = UVar29.fields.w;
    fVar15 = UVar29.fields.y;
    auVar8._0_4_ = UVar29.fields.x;
    fVar7 = 0.0;
    (__this->fields)._elapsed_5__4 = 0.0;
    auVar16._4_4_ = UVar29.fields.z;
    auVar16._0_4_ = fVar22;
    auVar16._8_4_ = fVar13;
    auVar16._12_4_ = fVar13;
    auVar12._4_4_ = fVar13;
    auVar12._0_4_ = fVar24;
    auVar12._8_4_ = fVar22;
    auVar12._12_4_ = fVar6;
    auVar17._4_4_ = fVar24;
    auVar17._0_4_ = fVar24;
    auVar17._8_4_ = auVar8._0_4_;
    auVar17._12_4_ = fVar13;
    auVar26 = NEON_ext(auVar12,auVar17,0xc,1);
    auVar17 = NEON_rev64(auVar16,4);
    auVar8._4_12_ = extraout_var;
    auVar10._0_8_ = auVar8._0_8_;
    auVar10._8_4_ = extraout_var._0_4_;
    auVar10._12_4_ = extraout_var._8_4_;
    fVar25 = auVar17._0_4_;
    auVar9._8_8_ = auVar10._8_8_;
    auVar9._4_4_ = fVar25;
    auVar9._0_4_ = auVar8._0_4_;
    fVar5 = auVar17._4_4_;
    auVar11._0_12_ = auVar9._0_12_;
    auVar11._12_4_ = fVar5;
    auVar19._12_4_ = auVar17._12_4_;
    auVar19._0_8_ = auVar17._0_8_;
    auVar19._8_4_ = fVar5;
    auVar18._8_8_ = auVar19._8_8_;
    auVar18._4_4_ = auVar8._0_4_;
    auVar18._0_4_ = fVar25;
    auVar20._0_12_ = auVar18._0_12_;
    auVar20._12_4_ = fVar25;
    auVar27._8_4_ = fVar15;
    auVar27._0_8_ = UVar28.fields._4_8_;
    auVar27._12_4_ = fVar6;
    auVar2._8_4_ = fVar15;
    auVar2._0_8_ = UVar28.fields._4_8_;
    auVar2._12_4_ = fVar6;
    auVar27 = NEON_ext(auVar27,auVar2,8,1);
    auVar12 = NEON_ext(auVar20,auVar11,8,1);
    (__this->fields)._elapsed_5__4 =
         (UVar29.fields.z * fVar23 + fVar22 * auVar26._8_4_ + auVar17._8_4_ * fVar15) -
         auVar27._8_4_ * auVar12._8_4_;
    *(float *)&(__this->fields).field_0x4c =
         ((fVar24 * fVar23 - fVar6 * auVar26._12_4_) - auVar19._12_4_ * fVar15) -
         auVar27._12_4_ * auVar12._12_4_;
    (__this->fields)._to_5__3.fields.x =
         (auVar8._0_4_ * fVar23 + fVar24 * auVar26._0_4_ + fVar25 * fVar13) -
         auVar27._0_4_ * auVar12._0_4_;
    (__this->fields)._to_5__3.fields.y =
         (fVar15 * fVar23 + fVar13 * auVar26._4_4_ + fVar5 * auVar8._0_4_) -
         auVar27._4_4_ * auVar12._4_4_;
  }
  fVar25 = (__this_00->fields).speed;
  pUVar4 = UnityEngine_Component__get_transform
                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
  if (fVar25 <= fVar7) {
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) goto LAB_00e3484c;
    UnityEngine_Transform__set_rotation
              (pUVar4,(UnityEngine_Quaternion_o)(__this->fields)._to_5__3.fields,(MethodInfo *)0x0);
    bVar3 = false;
    (__this_00->fields)._CanUse = true;
  }
  else {
    UVar28 = UnityEngine_Quaternion__Slerp
                       ((__this->fields)._from_5__2.fields,(__this->fields)._to_5__3.fields,
                        (__this->fields)._elapsed_5__4 / (__this_00->fields).speed,(MethodInfo *)0x0
                       );
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) {
LAB_00e3484c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_Transform__set_rotation(pUVar4,UVar28,(MethodInfo *)0x0);
    fVar25 = (__this->fields)._elapsed_5__4;
    fVar7 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    bVar3 = true;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
    (__this->fields).__1__state = 1;
    (__this->fields)._elapsed_5__4 = fVar25 + fVar7;
  }
  return bVar3;
}



// ===== RotateBox.<Rotate>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE34850 (file offset 0xE30850)
// il2cpp signature: Il2CppObject* RotateBox__Rotate_d__4__System_Collections_Generic_IEnumerator_System_Object__get_Current (RotateBox__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
RotateBox_<Rotate>d__4__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (RotateBox__Rotate_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== RotateBox.<Rotate>d__4$$System.Collections.IEnumerator.Reset  @ VA 0xE34858 (file offset 0xE30858)
// il2cpp signature: void RotateBox__Rotate_d__4__System_Collections_IEnumerator_Reset (RotateBox__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RotateBox_<Rotate>d__4__System_Collections_IEnumerator_Reset
               (RotateBox__Rotate_d__4_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_RotateBox_<Rotate>d__4_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== RotateBox.<Rotate>d__4$$System.Collections.IEnumerator.get_Current  @ VA 0xE34890 (file offset 0xE30890)
// il2cpp signature: Il2CppObject* RotateBox__Rotate_d__4__System_Collections_IEnumerator_get_Current (RotateBox__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
RotateBox_<Rotate>d__4__System_Collections_IEnumerator_get_Current
          (RotateBox__Rotate_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


