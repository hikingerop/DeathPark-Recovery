// Ghidra 11.4.2 decompilation of IL2CPP class CameraShake from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CameraShake$$Start  @ VA 0xE14C78 (file offset 0xE10C78)
// il2cpp signature: void CameraShake__Start (CameraShake_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake__Start(CameraShake_o *__this,MethodInfo *method)

{
  if ((__this->fields).debugMode != false) {
    CameraShake__ShakeCamera(__this,method);
    return;
  }
  return;
}



// ===== CameraShake$$ShakeCamera  @ VA 0xE14C88 (file offset 0xE10C88)
// il2cpp signature: void CameraShake__ShakeCamera (CameraShake_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake__ShakeCamera(CameraShake_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  (__this->fields).startAmount = (__this->fields).shakeAmount;
  (__this->fields).startDuration = (__this->fields).shakeDuration;
  if ((__this->fields).isRunning != false) {
    return;
  }
  routine = CameraShake__Shake(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== CameraShake$$Shake  @ VA 0xE14CBC (file offset 0xE10CBC)
// il2cpp signature: System_Collections_IEnumerator_o* CameraShake__Shake (CameraShake_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * CameraShake__Shake(CameraShake_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CameraShake_<Shake>d__12_TypeInfo);
    bRam0000000002059fef = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_CameraShake_<Shake>d__12_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== CameraShake$$ShakeCamera  @ VA 0xE14D1C (file offset 0xE10D1C)
// il2cpp signature: void CameraShake__ShakeCamera (CameraShake_o* __this, float amount, float duration, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake__ShakeCamera(CameraShake_o *__this,float amount,float duration,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  float fVar1;
  float fVar2;
  
  fVar1 = (__this->fields).shakeAmount + amount;
  fVar2 = (__this->fields).shakeDuration + duration;
  (__this->fields).shakeAmount = fVar1;
  (__this->fields).shakeDuration = fVar2;
  (__this->fields).startAmount = fVar1;
  (__this->fields).startDuration = fVar2;
  if ((__this->fields).isRunning != false) {
    return;
  }
  routine = CameraShake__Shake(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== CameraShake.<Shake>d__12$$.ctor  @ VA 0xE14D5C (file offset 0xE10D5C)
// il2cpp signature: void CameraShake__Shake_d__12___ctor (CameraShake__Shake_d__12_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake_<Shake>d__12___ctor
               (CameraShake__Shake_d__12_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== CameraShake$$.ctor  @ VA 0xE14D84 (file offset 0xE10D84)
// il2cpp signature: void CameraShake___ctor (CameraShake_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake___ctor(CameraShake_o *__this,MethodInfo *method)

{
  (__this->fields).debugMode = true;
  (__this->fields).smoothAmount = 5.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CameraShake.<Shake>d__12$$System.IDisposable.Dispose  @ VA 0xE14D9C (file offset 0xE10D9C)
// il2cpp signature: void CameraShake__Shake_d__12__System_IDisposable_Dispose (CameraShake__Shake_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake_<Shake>d__12__System_IDisposable_Dispose
               (CameraShake__Shake_d__12_o *__this,MethodInfo *method)

{
  return;
}



// ===== CameraShake.<Shake>d__12$$MoveNext  @ VA 0xE14DA0 (file offset 0xE10DA0)
// il2cpp signature: bool CameraShake__Shake_d__12__MoveNext (CameraShake__Shake_d__12_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CameraShake_<Shake>d__12__MoveNext(CameraShake__Shake_d__12_o *__this,MethodInfo *method)

{
  int iVar1;
  bool_conflict bVar2;
  bool bVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_Transform_o *__this_00;
  CameraShake_o *__this_01;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  UnityEngine_Vector3_o UVar11;
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar12;
  UnityEngine_Quaternion_o b;
  
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_01 == (CameraShake_o *)0x0) goto LAB_00e14fe0;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_01 == (CameraShake_o *)0x0) goto LAB_00e14fe0;
    (__this_01->fields).isRunning = true;
  }
  if ((__this_01->fields).shakeDuration <= 0.01) {
    pUVar4 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (cRam000000000205a0cd == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06d0);
      cRam000000000205a0cd = '\x01';
    }
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) goto LAB_00e14fe0;
    UnityEngine_Transform__set_localRotation
              (pUVar4,(UnityEngine_Quaternion_o)
                      **(UnityEngine_Quaternion_Fields **)(_DAT_01ee06d0 + 0xb8),(MethodInfo *)0x0);
    bVar3 = false;
    (__this_01->fields).isRunning = false;
  }
  else {
    UVar11 = UnityEngine_Random__get_insideUnitSphere((MethodInfo *)0x0);
    fVar8 = (__this_01->fields).shakeAmount;
    fVar9 = (__this_01->fields).shakeDuration;
    fVar10 = UVar11.fields.x * fVar8;
    fVar8 = UVar11.fields.y * fVar8;
    fVar7 = fVar9 / (__this_01->fields).startDuration;
    (__this_01->fields).shakePercentage = fVar7;
    (__this_01->fields).shakeAmount = fVar7 * (__this_01->fields).startAmount;
    fVar5 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    bVar2 = (__this_01->fields).smooth;
    fVar7 = 1.0;
    if (fVar5 <= 1.0) {
      fVar7 = fVar5;
    }
    fVar6 = 0.0;
    if (0.0 <= fVar5) {
      fVar6 = fVar7;
    }
    (__this_01->fields).shakeDuration = fVar9 + (0.0 - fVar9) * fVar6;
    pUVar4 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (bVar2 == false) {
      UVar11.fields.x = fVar10 * 0.017453292;
      UVar11.fields.y = fVar8 * 0.017453292;
      UVar11.fields.z = 0.0;
      UVar12 = UnityEngine_Quaternion__Internal_FromEulerRad(UVar11,(MethodInfo *)0x0);
      fVar7 = UVar12.fields.w;
      fVar5 = UVar12.fields.z;
      fVar8 = UVar12.fields.y;
      fVar9 = UVar12.fields.x;
    }
    else {
      __this_00 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
      if (__this_00 == (UnityEngine_Transform_o *)0x0) goto LAB_00e14fe0;
      UVar12 = UnityEngine_Transform__get_localRotation(__this_00,(MethodInfo *)0x0);
      euler.fields.x = fVar10 * 0.017453292;
      euler.fields.y = fVar8 * 0.017453292;
      euler.fields.z = 0.0;
      b = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
      fVar7 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      UVar12 = UnityEngine_Quaternion__Lerp
                         (UVar12,b,fVar7 * (__this_01->fields).smoothAmount,(MethodInfo *)0x0);
      fVar7 = UVar12.fields.w;
      fVar5 = UVar12.fields.z;
      fVar8 = UVar12.fields.y;
      fVar9 = UVar12.fields.x;
    }
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) {
LAB_00e14fe0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UVar12.fields.y = fVar8;
    UVar12.fields.x = fVar9;
    UVar12.fields.w = fVar7;
    UVar12.fields.z = fVar5;
    UnityEngine_Transform__set_localRotation(pUVar4,UVar12,(MethodInfo *)0x0);
    bVar3 = true;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
    (__this->fields).__1__state = 1;
  }
  return bVar3;
}



// ===== CameraShake.<Shake>d__12$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE14FE4 (file offset 0xE10FE4)
// il2cpp signature: Il2CppObject* CameraShake__Shake_d__12__System_Collections_Generic_IEnumerator_System_Object__get_Current (CameraShake__Shake_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CameraShake_<Shake>d__12__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (CameraShake__Shake_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CameraShake.<Shake>d__12$$System.Collections.IEnumerator.Reset  @ VA 0xE14FEC (file offset 0xE10FEC)
// il2cpp signature: void CameraShake__Shake_d__12__System_Collections_IEnumerator_Reset (CameraShake__Shake_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShake_<Shake>d__12__System_Collections_IEnumerator_Reset
               (CameraShake__Shake_d__12_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_CameraShake_<Shake>d__12_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== CameraShake.<Shake>d__12$$System.Collections.IEnumerator.get_Current  @ VA 0xE15024 (file offset 0xE11024)
// il2cpp signature: Il2CppObject* CameraShake__Shake_d__12__System_Collections_IEnumerator_get_Current (CameraShake__Shake_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CameraShake_<Shake>d__12__System_Collections_IEnumerator_get_Current
          (CameraShake__Shake_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


