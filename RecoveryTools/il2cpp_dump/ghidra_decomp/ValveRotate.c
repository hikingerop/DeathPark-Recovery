// Ghidra 11.4.2 decompilation of IL2CPP class ValveRotate from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ValveRotate$$Start  @ VA 0xE362F0 (file offset 0xE322F0)
// il2cpp signature: void ValveRotate__Start (ValveRotate_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate__Start(ValveRotate_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Collider_o *__this_00;
  void *pvVar2;
  void *extraout_x1;
  void *extraout_x1_00;
  MethodInfo *method_00;
  long lVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_BoxCollider_o *pUStack_28;
  
  if ((bRam000000000205a194 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a194 = 1;
  }
  UVar4 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  lVar3 = _DAT_01ee0538;
  pvVar2 = UVar4.monitor;
  iVar1 = *(int *)(_DAT_01ee0538 + 0xe4);
  (__this->fields)._boxCollider = pUStack_28;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar3,pvVar2);
    pvVar2 = extraout_x1;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    pvVar2 = extraout_x1_00;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,pvVar2);
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    if (*(char *)(lVar3 + 0x1f) != '\0') {
      __this_00 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
      if (__this_00 == (UnityEngine_Collider_o *)0x0) goto LAB_00e363e0;
      UnityEngine_Collider__set_enabled(__this_00,false,(MethodInfo *)0x0);
      ValveRotate__TurnedOffFog(__this,method_00);
    }
    return;
  }
LAB_00e363e0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ValveRotate$$TurnedOffFog  @ VA 0xE363E4 (file offset 0xE323E4)
// il2cpp signature: void ValveRotate__TurnedOffFog (ValveRotate_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate__TurnedOffFog(ValveRotate_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a197 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a197 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).fog;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Object__Destroy((UnityEngine_Object_o *)__this,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== ValveRotate$$Operate  @ VA 0xE36454 (file offset 0xE32454)
// il2cpp signature: void ValveRotate__Operate (ValveRotate_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate__Operate(ValveRotate_o *__this,MethodInfo *method)

{
  UnityEngine_Collider_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar2;
  Il2CppClass *__this_01;
  
  if ((bRam000000000205a195 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10350);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15798);
    bRam000000000205a195 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_15798,(MethodInfo *)0x0);
  __this_00 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
  if (__this_00 != (UnityEngine_Collider_o *)0x0) {
    UnityEngine_Collider__set_enabled(__this_00,false,(MethodInfo *)0x0);
    routine = ValveRotate__Rotate(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      __this_01 = pIVar1[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_01 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_10350,sourceObject,false,
                           (MethodInfo *)0x0);
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (cRam000000000205a0ca == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
          cRam000000000205a0ca = '\x01';
        }
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
           (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
          *(undefined1 *)(lVar2 + 0x1f) = 1;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ValveRotate$$Rotate  @ VA 0xE365C8 (file offset 0xE325C8)
// il2cpp signature: System_Collections_IEnumerator_o* ValveRotate__Rotate (ValveRotate_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * ValveRotate__Rotate(ValveRotate_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a196 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ValveRotate_<Rotate>d__4_TypeInfo);
    bRam000000000205a196 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_ValveRotate_<Rotate>d__4_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ValveRotate.<Rotate>d__4$$.ctor  @ VA 0xE36628 (file offset 0xE32628)
// il2cpp signature: void ValveRotate__Rotate_d__4___ctor (ValveRotate__Rotate_d__4_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate_<Rotate>d__4___ctor
               (ValveRotate__Rotate_d__4_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ValveRotate$$.ctor  @ VA 0xE36650 (file offset 0xE32650)
// il2cpp signature: void ValveRotate___ctor (ValveRotate_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate___ctor(ValveRotate_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ValveRotate.<Rotate>d__4$$System.IDisposable.Dispose  @ VA 0xE36658 (file offset 0xE32658)
// il2cpp signature: void ValveRotate__Rotate_d__4__System_IDisposable_Dispose (ValveRotate__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate_<Rotate>d__4__System_IDisposable_Dispose
               (ValveRotate__Rotate_d__4_o *__this,MethodInfo *method)

{
  return;
}



// ===== ValveRotate.<Rotate>d__4$$MoveNext  @ VA 0xE3665C (file offset 0xE3265C)
// il2cpp signature: bool ValveRotate__Rotate_d__4__MoveNext (ValveRotate__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ValveRotate_<Rotate>d__4__MoveNext(ValveRotate__Rotate_d__4_o *__this,MethodInfo *method)

{
  UnityEngine_Quaternion_o *pUVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  UnityEngine_Transform_o *__this_00;
  MethodInfo *extraout_x1;
  ValveRotate_o *__this_01;
  float fVar12;
  undefined1 auVar13 [16];
  float fVar14;
  float fVar15;
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  float fVar18;
  undefined1 auVar19 [16];
  float fVar20;
  float fVar21;
  float fVar22;
  undefined1 auVar23 [16];
  float fVar24;
  UnityEngine_Quaternion_o UVar25;
  
  iVar2 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar2 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar2 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._duration_5__2 = 1.5;
    (__this->fields)._t_5__3 = 0.0;
    UVar25 = UnityEngine_Quaternion__Internal_FromEulerRad
                       ((UnityEngine_Vector3_o)(ZEXT412(0x3dd67750) << 0x20),(MethodInfo *)0x0);
    (__this->fields)._rightTurn_5__4.fields.x = UVar25.fields.x;
    (__this->fields)._rightTurn_5__4.fields.y = UVar25.fields.y;
    (__this->fields)._rightTurn_5__4.fields.z = UVar25.fields.z;
    (__this->fields)._rightTurn_5__4.fields.w = UVar25.fields.w;
    method = extraout_x1;
  }
  fVar24 = (__this->fields)._t_5__3;
  if (fVar24 < (__this->fields)._duration_5__2) {
    fVar12 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    (__this->fields)._t_5__3 = fVar24 + fVar12;
    if ((__this_01 != (ValveRotate_o *)0x0) &&
       (__this_00 = UnityEngine_Component__get_transform
                              ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0),
       __this_00 != (UnityEngine_Transform_o *)0x0)) {
      UVar25 = UnityEngine_Transform__get_rotation(__this_00,(MethodInfo *)0x0);
      fVar18 = UVar25.fields.w;
      auVar16._0_4_ = UVar25.fields.z;
      fVar12 = UVar25.fields.y;
      fVar24 = UVar25.fields.x;
      pUVar1 = &(__this->fields)._rightTurn_5__4;
      uVar5 = (__this->fields)._rightTurn_5__4.fields.z;
      uVar6 = (__this->fields)._rightTurn_5__4.fields.w;
      uVar3 = (pUVar1->fields).x;
      uVar4 = (pUVar1->fields).y;
      uVar9 = (pUVar1->fields).x;
      uVar10 = (pUVar1->fields).y;
      uVar11 = (pUVar1->fields).z;
      auVar19._8_4_ = uVar11;
      auVar19._4_4_ = uVar10;
      auVar19._0_4_ = uVar9;
      fVar14 = (float)uVar4 * fVar18;
      fVar15 = (float)uVar6 * fVar18;
      auVar23._4_4_ = uVar6;
      auVar23._0_4_ = uVar6;
      auVar23._8_4_ = uVar6;
      auVar23._12_4_ = uVar6;
      auVar19._12_4_ = uVar6;
      auVar19 = NEON_ext(auVar23,auVar19,4,1);
      fVar20 = fVar24 * (float)uVar4;
      fVar21 = fVar12 * (float)uVar5;
      fVar22 = fVar12 * (float)uVar4;
      auVar13._4_4_ = fVar14;
      auVar13._0_4_ = (float)uVar3 * fVar18;
      auVar13._8_4_ = (float)uVar5 * fVar18;
      auVar13._12_4_ = fVar15;
      auVar17._4_4_ = fVar14;
      auVar17._0_4_ = (float)uVar3 * fVar18;
      auVar17._8_4_ = (float)uVar5 * fVar18;
      auVar17._12_4_ = fVar15;
      auVar23 = NEON_ext(auVar13,auVar17,4,1);
      auVar7._4_4_ = fVar20;
      auVar7._0_4_ = auVar16._0_4_ * (float)uVar3;
      auVar7._8_4_ = fVar21;
      auVar7._12_4_ = fVar22;
      auVar8._4_4_ = fVar20;
      auVar8._0_4_ = auVar16._0_4_ * (float)uVar3;
      auVar8._8_4_ = fVar21;
      auVar8._12_4_ = fVar22;
      auVar13 = NEON_ext(auVar7,auVar8,0xc,1);
      auVar16._4_4_ = fVar12;
      auVar16._8_4_ = auVar16._0_4_;
      auVar16._12_4_ = fVar24;
      auVar17 = NEON_rev64(auVar16,4);
      UVar25.fields.z =
           (auVar23._4_4_ + auVar16._0_4_ * auVar19._0_4_ + fVar20) - auVar17._0_4_ * (float)uVar3;
      UVar25.fields.y =
           (fVar14 + fVar12 * auVar19._8_4_ + auVar13._4_4_) - auVar17._8_4_ * (float)uVar5;
      UVar25.fields.x =
           (auVar23._12_4_ + fVar24 * auVar19._4_4_ + fVar21) - auVar17._4_4_ * (float)uVar4;
      UVar25.fields.w =
           ((fVar15 - fVar24 * auVar19._12_4_) - fVar22) - auVar17._12_4_ * (float)uVar5;
      UnityEngine_Transform__set_rotation(__this_00,UVar25,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
  else if (__this_01 != (ValveRotate_o *)0x0) {
    ValveRotate__TurnedOffFog(__this_01,method);
    return false;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ValveRotate.<Rotate>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE367C0 (file offset 0xE327C0)
// il2cpp signature: Il2CppObject* ValveRotate__Rotate_d__4__System_Collections_Generic_IEnumerator_System_Object__get_Current (ValveRotate__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ValveRotate_<Rotate>d__4__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ValveRotate__Rotate_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ValveRotate.<Rotate>d__4$$System.Collections.IEnumerator.Reset  @ VA 0xE367C8 (file offset 0xE327C8)
// il2cpp signature: void ValveRotate__Rotate_d__4__System_Collections_IEnumerator_Reset (ValveRotate__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveRotate_<Rotate>d__4__System_Collections_IEnumerator_Reset
               (ValveRotate__Rotate_d__4_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_ValveRotate_<Rotate>d__4_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ValveRotate.<Rotate>d__4$$System.Collections.IEnumerator.get_Current  @ VA 0xE36800 (file offset 0xE32800)
// il2cpp signature: Il2CppObject* ValveRotate__Rotate_d__4__System_Collections_IEnumerator_get_Current (ValveRotate__Rotate_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ValveRotate_<Rotate>d__4__System_Collections_IEnumerator_get_Current
          (ValveRotate__Rotate_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


