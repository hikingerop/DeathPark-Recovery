// Ghidra 11.4.2 decompilation of IL2CPP class Lever from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Lever$$add_TurnedOn  @ VA 0xE32D60 (file offset 0xE2ED60)
// il2cpp signature: void Lever__add_TurnedOn (Lever_o* __this, System_EventHandler_LeverEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__add_TurnedOn(Lever_o *__this,System_EventHandler_LeverEventArgs__o *value,
                        MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LeverEventArgs__o *pSVar5;
  System_EventHandler_LeverEventArgs__o **ppSVar6;
  System_EventHandler_LeverEventArgs__o *a;
  
  if ((bRam000000000205a16d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    bRam000000000205a16d = 1;
  }
  ppSVar6 = &(__this->fields).TurnedOn;
  a = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LeverEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,a);
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== Lever$$remove_TurnedOn  @ VA 0xE32E10 (file offset 0xE2EE10)
// il2cpp signature: void Lever__remove_TurnedOn (Lever_o* __this, System_EventHandler_LeverEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__remove_TurnedOn
               (Lever_o *__this,System_EventHandler_LeverEventArgs__o *value,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LeverEventArgs__o *pSVar5;
  System_EventHandler_LeverEventArgs__o **ppSVar6;
  System_EventHandler_LeverEventArgs__o *source;
  
  if ((bRam000000000205a16e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    bRam000000000205a16e = 1;
  }
  ppSVar6 = &(__this->fields).TurnedOn;
  source = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LeverEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== Lever$$add_TurnedOff  @ VA 0xE32EC0 (file offset 0xE2EEC0)
// il2cpp signature: void Lever__add_TurnedOff (Lever_o* __this, System_EventHandler_LeverEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__add_TurnedOff
               (Lever_o *__this,System_EventHandler_LeverEventArgs__o *value,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LeverEventArgs__o *pSVar5;
  System_EventHandler_LeverEventArgs__o **ppSVar6;
  System_EventHandler_LeverEventArgs__o *a;
  
  if ((bRam000000000205a16f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    bRam000000000205a16f = 1;
  }
  ppSVar6 = &(__this->fields).TurnedOff;
  a = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LeverEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,a);
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== Lever$$remove_TurnedOff  @ VA 0xE32F70 (file offset 0xE2EF70)
// il2cpp signature: void Lever__remove_TurnedOff (Lever_o* __this, System_EventHandler_LeverEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__remove_TurnedOff
               (Lever_o *__this,System_EventHandler_LeverEventArgs__o *value,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LeverEventArgs__o *pSVar5;
  System_EventHandler_LeverEventArgs__o **ppSVar6;
  System_EventHandler_LeverEventArgs__o *source;
  
  if ((bRam000000000205a170 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    bRam000000000205a170 = 1;
  }
  ppSVar6 = &(__this->fields).TurnedOff;
  source = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LeverEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== Lever$$Awake  @ VA 0xE33020 (file offset 0xE2F020)
// il2cpp signature: void Lever__Awake (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__Awake(Lever_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  UnityEngine_Transform_o *pUVar2;
  undefined4 uVar3;
  float fVar4;
  float fVar5;
  undefined1 auVar6 [16];
  undefined1 extraout_var_00 [12];
  undefined1 auVar7 [16];
  undefined1 auVar11 [16];
  float fVar12;
  undefined8 uVar14;
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  float fVar20;
  float fVar21;
  float fVar22;
  undefined1 auVar23 [16];
  undefined1 auVar24 [16];
  undefined1 auVar27 [16];
  undefined1 auVar31 [16];
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar32;
  UnityEngine_Quaternion_o UVar33;
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 extraout_var [12];
  float fVar13;
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  undefined1 auVar28 [16];
  undefined1 auVar25 [16];
  undefined1 auVar29 [16];
  undefined1 auVar26 [16];
  undefined1 auVar30 [16];
  
  pUVar2 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
    UVar32 = UnityEngine_Transform__get_rotation(pUVar2,(MethodInfo *)0x0);
    (__this->fields)._offPosition.fields.x = UVar32.fields.x;
    (__this->fields)._offPosition.fields.y = UVar32.fields.y;
    (__this->fields)._offPosition.fields.z = UVar32.fields.z;
    (__this->fields)._offPosition.fields.w = UVar32.fields.w;
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      UVar32 = UnityEngine_Transform__get_rotation(pUVar2,(MethodInfo *)0x0);
      fVar21 = UVar32.fields.w;
      fVar20 = UVar32.fields.z;
      fVar12 = UVar32.fields.y;
      auVar6._0_4_ = UVar32.fields.x;
      auVar6._4_12_ = extraout_var;
      if (cRam000000000205a1e1 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
        cRam000000000205a1e1 = '\x01';
      }
      fVar5 = (__this->fields)._angle;
      uVar14 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x30);
      euler.fields.x = (float)uVar14 * fVar5 * 0.017453292;
      euler.fields.z =
           *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x38) * fVar5 * 0.017453292;
      euler.fields.y = (float)((ulong)uVar14 >> 0x20) * fVar5 * 0.017453292;
      UVar33 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
      fVar22 = UVar33.fields.w;
      fVar13 = UVar33.fields.y;
      auVar7._0_4_ = UVar33.fields.x;
      auVar11._4_4_ = fVar12;
      auVar11._0_4_ = fVar22;
      auVar16._8_8_ = extraout_var._4_8_;
      auVar16._0_8_ = auVar6._0_8_;
      auVar31._4_12_ = auVar16._4_12_;
      auVar31._0_4_ = fVar22;
      auVar25._12_4_ = extraout_var._8_4_;
      auVar25._0_8_ = auVar31._0_8_;
      auVar25._8_4_ = fVar12;
      auVar24._8_8_ = auVar25._8_8_;
      auVar24._4_4_ = auVar7._0_4_;
      auVar24._0_4_ = fVar22;
      uVar3 = extraout_var_00._0_4_;
      auVar26._0_12_ = auVar24._0_12_;
      auVar26._12_4_ = uVar3;
      auVar27._4_12_ = auVar26._4_12_;
      auVar27._0_4_ = fVar22;
      auVar29._0_8_ = auVar27._0_8_;
      auVar29._8_4_ = auVar7._0_4_;
      auVar29._12_4_ = uVar3;
      auVar28._8_8_ = auVar29._8_8_;
      auVar28._4_4_ = fVar22;
      auVar28._0_4_ = fVar22;
      auVar30._0_12_ = auVar28._0_12_;
      auVar30._12_4_ = fVar12;
      auVar15._4_4_ = UVar33.fields.z;
      auVar15._0_4_ = fVar20;
      auVar15._8_4_ = fVar12;
      auVar15._12_4_ = fVar12;
      auVar11._8_4_ = fVar20;
      auVar11._12_4_ = auVar6._0_4_;
      auVar31 = NEON_ext(auVar11,auVar30,0xc,1);
      auVar16 = NEON_rev64(auVar15,4);
      auVar7._4_12_ = extraout_var_00;
      auVar9._0_8_ = auVar7._0_8_;
      auVar9._8_4_ = uVar3;
      auVar9._12_4_ = extraout_var_00._8_4_;
      fVar5 = auVar16._0_4_;
      auVar8._8_8_ = auVar9._8_8_;
      auVar8._4_4_ = fVar5;
      auVar8._0_4_ = auVar7._0_4_;
      fVar4 = auVar16._4_4_;
      auVar10._0_12_ = auVar8._0_12_;
      auVar10._12_4_ = fVar4;
      auVar18._12_4_ = auVar16._12_4_;
      auVar18._0_8_ = auVar16._0_8_;
      auVar18._8_4_ = fVar4;
      auVar17._8_8_ = auVar18._8_8_;
      auVar17._4_4_ = auVar7._0_4_;
      auVar17._0_4_ = fVar5;
      auVar19._0_12_ = auVar17._0_12_;
      auVar19._12_4_ = fVar5;
      auVar23._8_4_ = fVar13;
      auVar23._0_8_ = UVar32.fields._4_8_;
      auVar23._12_4_ = auVar6._0_4_;
      auVar1._8_4_ = fVar13;
      auVar1._0_8_ = UVar32.fields._4_8_;
      auVar1._12_4_ = auVar6._0_4_;
      auVar23 = NEON_ext(auVar23,auVar1,8,1);
      auVar11 = NEON_ext(auVar19,auVar10,8,1);
      (__this->fields)._duration =
           (UVar33.fields.z * fVar21 + fVar20 * auVar31._8_4_ + auVar16._8_4_ * fVar13) -
           auVar23._8_4_ * auVar11._8_4_;
      (__this->fields)._angle =
           ((fVar22 * fVar21 - auVar6._0_4_ * auVar31._12_4_) - auVar18._12_4_ * fVar13) -
           auVar23._12_4_ * auVar11._12_4_;
      (__this->fields)._onPosition.fields.x =
           (auVar7._0_4_ * fVar21 + fVar22 * auVar31._0_4_ + fVar5 * fVar12) -
           auVar23._0_4_ * auVar11._0_4_;
      (__this->fields)._onPosition.fields.y =
           (fVar13 * fVar21 + fVar12 * auVar31._4_4_ + fVar4 * auVar7._0_4_) -
           auVar23._4_4_ * auVar11._4_4_;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever$$Operate  @ VA 0xE33188 (file offset 0xE2F188)
// il2cpp signature: void Lever__Operate (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__Operate(Lever_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a171 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15783);
    bRam000000000205a171 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._canUse != false) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15783,(MethodInfo *)0x0);
    Lever__TurnOn(__this,method_00);
    return;
  }
  return;
}



// ===== Lever$$TurnOn  @ VA 0xE33210 (file offset 0xE2F210)
// il2cpp signature: void Lever__TurnOn (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__TurnOn(Lever_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a172 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6098);
    bRam000000000205a172 = 1;
    method = extraout_x1;
  }
  routine = Lever__TurnOnCoroutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6098,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever$$TurnOnCoroutine  @ VA 0xE332B4 (file offset 0xE2F2B4)
// il2cpp signature: System_Collections_IEnumerator_o* Lever__TurnOnCoroutine (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Lever__TurnOnCoroutine(Lever_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a173 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Lever_<TurnOnCoroutine>d__15_TypeInfo);
    bRam000000000205a173 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Lever_<TurnOnCoroutine>d__15_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Lever.<TurnOnCoroutine>d__15$$.ctor  @ VA 0xE33314 (file offset 0xE2F314)
// il2cpp signature: void Lever__TurnOnCoroutine_d__15___ctor (Lever__TurnOnCoroutine_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOnCoroutine>d__15___ctor
               (Lever__TurnOnCoroutine_d__15_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Lever$$TurnOff  @ VA 0xE3333C (file offset 0xE2F33C)
// il2cpp signature: void Lever__TurnOff (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__TurnOff(Lever_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a174 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6099);
    bRam000000000205a174 = 1;
    method = extraout_x1;
  }
  routine = Lever__TurnOffCoroutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6099,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever$$TurnOffCoroutine  @ VA 0xE333E0 (file offset 0xE2F3E0)
// il2cpp signature: System_Collections_IEnumerator_o* Lever__TurnOffCoroutine (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Lever__TurnOffCoroutine(Lever_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a176 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Lever_<TurnOffCoroutine>d__18_TypeInfo);
    bRam000000000205a176 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Lever_<TurnOffCoroutine>d__18_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Lever$$SetOnPosition  @ VA 0xE33440 (file offset 0xE2F440)
// il2cpp signature: void Lever__SetOnPosition (Lever_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever__SetOnPosition(Lever_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Collider_o *pUStack_18;
  
  if ((bRam000000000205a175 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    bRam000000000205a175 = 1;
  }
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_rotation
              (__this_00,(UnityEngine_Quaternion_o)(__this->fields)._onPosition.fields,
               (MethodInfo *)0x0);
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    if (pUStack_18 != (UnityEngine_Collider_o *)0x0) {
      UnityEngine_Collider__set_enabled(pUStack_18,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever.<TurnOffCoroutine>d__18$$.ctor  @ VA 0xE334C8 (file offset 0xE2F4C8)
// il2cpp signature: void Lever__TurnOffCoroutine_d__18___ctor (Lever__TurnOffCoroutine_d__18_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOffCoroutine>d__18___ctor
               (Lever__TurnOffCoroutine_d__18_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Lever$$.ctor  @ VA 0xE334F0 (file offset 0xE2F4F0)
// il2cpp signature: void Lever___ctor (Lever_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever___ctor(Lever_o *__this,MethodInfo *method)

{
  (__this->fields)._canUse = true;
  (__this->fields)._duration = 0.25;
  (__this->fields)._angle = 45.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Lever.<TurnOffCoroutine>d__18$$System.IDisposable.Dispose  @ VA 0xE3350C (file offset 0xE2F50C)
// il2cpp signature: void Lever__TurnOffCoroutine_d__18__System_IDisposable_Dispose (Lever__TurnOffCoroutine_d__18_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOffCoroutine>d__18__System_IDisposable_Dispose
               (Lever__TurnOffCoroutine_d__18_o *__this,MethodInfo *method)

{
  return;
}



// ===== Lever.<TurnOffCoroutine>d__18$$MoveNext  @ VA 0xE33510 (file offset 0xE2F510)
// il2cpp signature: bool Lever__TurnOffCoroutine_d__18__MoveNext (Lever__TurnOffCoroutine_d__18_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Lever_<TurnOffCoroutine>d__18__MoveNext
               (Lever__TurnOffCoroutine_d__18_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t leverType;
  UnityEngine_Transform_o *__this_00;
  LeverEventArgs_o *__this_01;
  MethodInfo *in_x2;
  Lever_o *__this_02;
  System_EventHandler_LeverEventArgs__o *pSVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Quaternion_o value;
  
  if ((bRam000000000205a177 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf310);
    bRam000000000205a177 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 != 1) {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields)._elapsed_5__2 = 0.0;
  }
  (__this->fields).__1__state = -1;
  if (__this_02 != (Lever_o *)0x0) {
    fVar3 = (__this->fields)._elapsed_5__2;
    fVar4 = (__this_02->fields)._duration;
    __this_00 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
    if (fVar3 < fVar4) {
      value = UnityEngine_Quaternion__Slerp
                        ((__this_02->fields)._onPosition.fields,
                         (__this_02->fields)._offPosition.fields,
                         (__this->fields)._elapsed_5__2 / (__this_02->fields)._duration,
                         (MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_rotation(__this_00,value,(MethodInfo *)0x0);
        fVar4 = (__this->fields)._elapsed_5__2;
        fVar3 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        (__this->fields)._elapsed_5__2 = fVar4 + fVar3;
        return true;
      }
    }
    else if (__this_00 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation
                (__this_00,(UnityEngine_Quaternion_o)(__this_02->fields)._offPosition.fields,
                 (MethodInfo *)0x0);
      pSVar2 = (__this_02->fields).TurnedOff;
      (__this_02->fields)._canUse = true;
      if (pSVar2 != (System_EventHandler_LeverEventArgs__o *)0x0) {
        leverType = (__this_02->fields).leverType;
        __this_01 = (LeverEventArgs_o *)il2cpp_codegen_object_new(_DAT_01edf310);
        LeverEventArgs___ctor(__this_01,leverType,in_x2);
        (*(code *)(pSVar2->fields).super.super.invoke_impl)
                  ((pSVar2->fields).super.super.method_code,__this_02,__this_01,
                   (pSVar2->fields).super.super.method);
      }
      return false;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever.<TurnOffCoroutine>d__18$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE336DC (file offset 0xE2F6DC)
// il2cpp signature: Il2CppObject* Lever__TurnOffCoroutine_d__18__System_Collections_Generic_IEnumerator_System_Object__get_Current (Lever__TurnOffCoroutine_d__18_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Lever_<TurnOffCoroutine>d__18__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Lever__TurnOffCoroutine_d__18_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Lever.<TurnOffCoroutine>d__18$$System.Collections.IEnumerator.Reset  @ VA 0xE336E4 (file offset 0xE2F6E4)
// il2cpp signature: void Lever__TurnOffCoroutine_d__18__System_Collections_IEnumerator_Reset (Lever__TurnOffCoroutine_d__18_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOffCoroutine>d__18__System_Collections_IEnumerator_Reset
               (Lever__TurnOffCoroutine_d__18_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Lever_<TurnOffCoroutine>d__18_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Lever.<TurnOffCoroutine>d__18$$System.Collections.IEnumerator.get_Current  @ VA 0xE3371C (file offset 0xE2F71C)
// il2cpp signature: Il2CppObject* Lever__TurnOffCoroutine_d__18__System_Collections_IEnumerator_get_Current (Lever__TurnOffCoroutine_d__18_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Lever_<TurnOffCoroutine>d__18__System_Collections_IEnumerator_get_Current
          (Lever__TurnOffCoroutine_d__18_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Lever.<TurnOnCoroutine>d__15$$System.IDisposable.Dispose  @ VA 0xE33724 (file offset 0xE2F724)
// il2cpp signature: void Lever__TurnOnCoroutine_d__15__System_IDisposable_Dispose (Lever__TurnOnCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOnCoroutine>d__15__System_IDisposable_Dispose
               (Lever__TurnOnCoroutine_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== Lever.<TurnOnCoroutine>d__15$$MoveNext  @ VA 0xE33728 (file offset 0xE2F728)
// il2cpp signature: bool Lever__TurnOnCoroutine_d__15__MoveNext (Lever__TurnOnCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Lever_<TurnOnCoroutine>d__15__MoveNext
               (Lever__TurnOnCoroutine_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t leverType;
  UnityEngine_Transform_o *__this_00;
  LeverEventArgs_o *__this_01;
  MethodInfo *in_x2;
  Lever_o *__this_02;
  System_EventHandler_LeverEventArgs__o *pSVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Quaternion_o value;
  
  if ((bRam000000000205a178 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf310);
    bRam000000000205a178 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_02 == (Lever_o *)0x0) goto LAB_00e3388c;
    fVar3 = (__this->fields)._elapsed_5__2;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields).__1__state = -1;
    if (__this_02 == (Lever_o *)0x0) goto LAB_00e3388c;
    fVar3 = 0.0;
    (__this_02->fields)._canUse = false;
  }
  fVar4 = (__this_02->fields)._duration;
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
  if (fVar3 < fVar4) {
    value = UnityEngine_Quaternion__Slerp
                      ((__this_02->fields)._offPosition.fields,
                       (__this_02->fields)._onPosition.fields,
                       (__this->fields)._elapsed_5__2 / (__this_02->fields)._duration,
                       (MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation(__this_00,value,(MethodInfo *)0x0);
      fVar4 = (__this->fields)._elapsed_5__2;
      fVar3 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      (__this->fields)._elapsed_5__2 = fVar4 + fVar3;
      return true;
    }
  }
  else if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_rotation
              (__this_00,(UnityEngine_Quaternion_o)(__this_02->fields)._onPosition.fields,
               (MethodInfo *)0x0);
    pSVar2 = (__this_02->fields).TurnedOn;
    if (pSVar2 != (System_EventHandler_LeverEventArgs__o *)0x0) {
      leverType = (__this_02->fields).leverType;
      __this_01 = (LeverEventArgs_o *)il2cpp_codegen_object_new(_DAT_01edf310);
      LeverEventArgs___ctor(__this_01,leverType,in_x2);
      (*(code *)(pSVar2->fields).super.super.invoke_impl)
                ((pSVar2->fields).super.super.method_code,__this_02,__this_01,
                 (pSVar2->fields).super.super.method);
    }
    return false;
  }
LAB_00e3388c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lever.<TurnOnCoroutine>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE33890 (file offset 0xE2F890)
// il2cpp signature: Il2CppObject* Lever__TurnOnCoroutine_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (Lever__TurnOnCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Lever_<TurnOnCoroutine>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Lever__TurnOnCoroutine_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Lever.<TurnOnCoroutine>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE33898 (file offset 0xE2F898)
// il2cpp signature: void Lever__TurnOnCoroutine_d__15__System_Collections_IEnumerator_Reset (Lever__TurnOnCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lever_<TurnOnCoroutine>d__15__System_Collections_IEnumerator_Reset
               (Lever__TurnOnCoroutine_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Lever_<TurnOnCoroutine>d__15_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Lever.<TurnOnCoroutine>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE338D0 (file offset 0xE2F8D0)
// il2cpp signature: Il2CppObject* Lever__TurnOnCoroutine_d__15__System_Collections_IEnumerator_get_Current (Lever__TurnOnCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Lever_<TurnOnCoroutine>d__15__System_Collections_IEnumerator_get_Current
          (Lever__TurnOnCoroutine_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


