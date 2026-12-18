// Ghidra 11.4.2 decompilation of IL2CPP class LightsGlitch from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LightsGlitch$$OnTriggerEnter  @ VA 0xE869BC (file offset 0xE829BC)
// il2cpp signature: void LightsGlitch__OnTriggerEnter (LightsGlitch_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch__OnTriggerEnter
               (LightsGlitch_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a4ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4ea = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if ((bVar1) && ((__this->fields).canUse != false)) {
      (__this->fields).isActive = true;
      routine = LightsGlitch__LightsIsGlitching(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LightsGlitch$$LightsIsGlitching  @ VA 0xE86A54 (file offset 0xE82A54)
// il2cpp signature: System_Collections_IEnumerator_o* LightsGlitch__LightsIsGlitching (LightsGlitch_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LightsGlitch__LightsIsGlitching(LightsGlitch_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4ec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LightsGlitch_<LightsIsGlitching>d__14_TypeInfo);
    bRam000000000205a4ec = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LightsGlitch_<LightsIsGlitching>d__14_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LightsGlitch$$OnTriggerExit  @ VA 0xE86AB4 (file offset 0xE82AB4)
// il2cpp signature: void LightsGlitch__OnTriggerExit (LightsGlitch_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch__OnTriggerExit
               (LightsGlitch_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a4eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4eb = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).isActive = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$.ctor  @ VA 0xE86B20 (file offset 0xE82B20)
// il2cpp signature: void LightsGlitch__LightsIsGlitching_d__14___ctor (LightsGlitch__LightsIsGlitching_d__14_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsIsGlitching>d__14___ctor
               (LightsGlitch__LightsIsGlitching_d__14_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LightsGlitch$$LightsBecomeNormal  @ VA 0xE86B48 (file offset 0xE82B48)
// il2cpp signature: System_Collections_IEnumerator_o* LightsGlitch__LightsBecomeNormal (LightsGlitch_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LightsGlitch__LightsBecomeNormal(LightsGlitch_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4ed & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LightsGlitch_<LightsBecomeNormal>d__15_TypeInfo);
    bRam000000000205a4ed = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LightsGlitch_<LightsBecomeNormal>d__15_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$.ctor  @ VA 0xE86BA8 (file offset 0xE82BA8)
// il2cpp signature: void LightsGlitch__LightsBecomeNormal_d__15___ctor (LightsGlitch__LightsBecomeNormal_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsBecomeNormal>d__15___ctor
               (LightsGlitch__LightsBecomeNormal_d__15_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LightsGlitch$$.ctor  @ VA 0xE86BD0 (file offset 0xE82BD0)
// il2cpp signature: void LightsGlitch___ctor (LightsGlitch_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch___ctor(LightsGlitch_o *__this,MethodInfo *method)

{
  (__this->fields).speed = 3.0;
  (__this->fields).minGlitchTime = 10.0;
  (__this->fields).maxGlitchTime = 30.0;
  (__this->fields).minPause = 0.01;
  (__this->fields).maxPause = 0.1;
  (__this->fields).minLight = 0.65;
  (__this->fields).maxLight = 0.95;
  (__this->fields).canUse = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$System.IDisposable.Dispose  @ VA 0xE86C00 (file offset 0xE82C00)
// il2cpp signature: void LightsGlitch__LightsBecomeNormal_d__15__System_IDisposable_Dispose (LightsGlitch__LightsBecomeNormal_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsBecomeNormal>d__15__System_IDisposable_Dispose
               (LightsGlitch__LightsBecomeNormal_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$MoveNext  @ VA 0xE86C04 (file offset 0xE82C04)
// il2cpp signature: bool LightsGlitch__LightsBecomeNormal_d__15__MoveNext (LightsGlitch__LightsBecomeNormal_d__15_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LightsGlitch_<LightsBecomeNormal>d__15__MoveNext
               (LightsGlitch__LightsBecomeNormal_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  UnityEngine_GameObject_o *pUVar4;
  UnityEngine_Material_o *__this_00;
  Il2CppObject *__this_01;
  LightsGlitch_o *pLVar5;
  float fVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  UnityEngine_Color_o value;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a4ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForFixedUpdate_TypeInfo);
    bRam000000000205a4ee = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pLVar5 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    fVar6 = (__this->fields)._t_5__2;
    (__this->fields).__1__state = -1;
    if (fVar6 < 0.0) {
      if (((pLVar5 != (LightsGlitch_o *)0x0) &&
          (pUVar4 = (pLVar5->fields).lightsOff, pUVar4 != (UnityEngine_GameObject_o *)0x0)) &&
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 != (UnityEngine_Object_o *)0x0)) {
        UnityEngine_Renderer__set_enabled
                  ((UnityEngine_Renderer_o *)pUStack_28,false,(MethodInfo *)0x0);
        return false;
      }
      goto LAB_00e86d8c;
    }
    fVar6 = fVar6 + -0.2;
    (__this->fields)._t_5__2 = fVar6;
    if (pLVar5 == (LightsGlitch_o *)0x0) goto LAB_00e86d8c;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((pLVar5 == (LightsGlitch_o *)0x0) ||
       (pUVar4 = (pLVar5->fields).lightsOff, pUVar4 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e86d8c;
    UVar7 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar7.monitor);
    }
    UnityEngine_Object__Destroy(pUStack_28,(MethodInfo *)0x0);
    fVar6 = 0.8;
    (__this->fields)._t_5__2 = 0.8;
  }
  __this_00 = (pLVar5->fields).material;
  (pLVar5->fields).color.fields.a = fVar6;
  if (__this_00 != (UnityEngine_Material_o *)0x0) {
    value.fields.b = (pLVar5->fields).color.fields.b;
    uVar2 = (pLVar5->fields).color.fields.r;
    uVar3 = (pLVar5->fields).color.fields.g;
    value.fields.g = (float)uVar3;
    value.fields.r = (float)uVar2;
    value.fields.a = fVar6;
    UnityEngine_Material__set_color(__this_00,value,(MethodInfo *)0x0);
    __this_01 = (Il2CppObject *)il2cpp_codegen_object_new(_UnityEngine_WaitForFixedUpdate_TypeInfo);
    UnityEngine_WaitForFixedUpdate___ctor
              ((UnityEngine_WaitForFixedUpdate_o *)__this_01,(MethodInfo *)0x0);
    (__this->fields).__2__current = __this_01;
    (__this->fields).__1__state = 1;
    return true;
  }
LAB_00e86d8c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE86D90 (file offset 0xE82D90)
// il2cpp signature: Il2CppObject* LightsGlitch__LightsBecomeNormal_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (LightsGlitch__LightsBecomeNormal_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LightsGlitch_<LightsBecomeNormal>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LightsGlitch__LightsBecomeNormal_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE86D98 (file offset 0xE82D98)
// il2cpp signature: void LightsGlitch__LightsBecomeNormal_d__15__System_Collections_IEnumerator_Reset (LightsGlitch__LightsBecomeNormal_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsBecomeNormal>d__15__System_Collections_IEnumerator_Reset
               (LightsGlitch__LightsBecomeNormal_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_LightsGlitch_<LightsBecomeNormal>d__15_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LightsGlitch.<LightsBecomeNormal>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE86DD0 (file offset 0xE82DD0)
// il2cpp signature: Il2CppObject* LightsGlitch__LightsBecomeNormal_d__15__System_Collections_IEnumerator_get_Current (LightsGlitch__LightsBecomeNormal_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LightsGlitch_<LightsBecomeNormal>d__15__System_Collections_IEnumerator_get_Current
          (LightsGlitch__LightsBecomeNormal_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$System.IDisposable.Dispose  @ VA 0xE86DD8 (file offset 0xE82DD8)
// il2cpp signature: void LightsGlitch__LightsIsGlitching_d__14__System_IDisposable_Dispose (LightsGlitch__LightsIsGlitching_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsIsGlitching>d__14__System_IDisposable_Dispose
               (LightsGlitch__LightsIsGlitching_d__14_o *__this,MethodInfo *method)

{
  return;
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$MoveNext  @ VA 0xE86DDC (file offset 0xE82DDC)
// il2cpp signature: bool LightsGlitch__LightsIsGlitching_d__14__MoveNext (LightsGlitch__LightsIsGlitching_d__14_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LightsGlitch_<LightsIsGlitching>d__14__MoveNext
               (LightsGlitch__LightsIsGlitching_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  int32_t iVar4;
  UnityEngine_GameObject_o *pUVar5;
  UnityEngine_Material_o *pUVar6;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar7;
  UnityEngine_WaitForSeconds_o *pUVar8;
  MethodInfo *extraout_x1;
  LightsGlitch_o *__this_00;
  float fVar9;
  float fVar10;
  UnityEngine_Color_o UVar11;
  UnityEngine_Renderer_o *pUStack_28;
  
  if ((bRam000000000205a4ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15791);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6152);
    bRam000000000205a4ef = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      if (__this_00 != (LightsGlitch_o *)0x0) {
        (__this_00->fields).canUse = false;
        pUVar8 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar8,1.0,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar8;
        (__this->fields).__1__state = 1;
        return true;
      }
      goto LAB_00e8711c;
    }
    if (iVar1 != 1) {
      return false;
    }
    (__this->fields).__1__state = -1;
    pUVar5 = UnityEngine_GameObject__FindWithTag(_StringLiteral_6152,(MethodInfo *)0x0);
    if (((__this_00 == (LightsGlitch_o *)0x0) ||
        ((__this_00->fields).lightsOff = pUVar5, pUVar5 == (UnityEngine_GameObject_o *)0x0)) ||
       (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  (pUVar5,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
       pUStack_28 == (UnityEngine_Renderer_o *)0x0)) goto LAB_00e8711c;
    pUVar6 = UnityEngine_Renderer__get_sharedMaterial(pUStack_28,(MethodInfo *)0x0);
    (__this_00->fields).material = pUVar6;
    if (pUVar6 == (UnityEngine_Material_o *)0x0) goto LAB_00e8711c;
    UVar11 = UnityEngine_Material__get_color(pUVar6,(MethodInfo *)0x0);
    (__this_00->fields).color.fields.r = UVar11.fields.r;
    (__this_00->fields).color.fields.g = UVar11.fields.g;
    (__this_00->fields).color.fields.b = UVar11.fields.b;
    (__this_00->fields).color.fields.a = UVar11.fields.a;
  }
  else if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if (__this_00 == (LightsGlitch_o *)0x0) goto LAB_00e8711c;
    if ((__this_00->fields).isActive != false) {
      pUVar5 = (__this_00->fields).lightsOff;
      if ((pUVar5 == (UnityEngine_GameObject_o *)0x0) ||
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar5,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 == (UnityEngine_Renderer_o *)0x0)) goto LAB_00e8711c;
      UnityEngine_Renderer__set_enabled(pUStack_28,true,(MethodInfo *)0x0);
      pIVar7 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar7 == (Il2CppObject *)0x0) || (pIVar7[5].klass == (Il2CppClass *)0x0))
      goto LAB_00e8711c;
      AudioManager__Play((AudioManager_o *)pIVar7[5].klass,_StringLiteral_6152,
                         (__this_00->fields).lightsOff,false,(MethodInfo *)0x0);
      fVar10 = (__this_00->fields).speed;
      iVar4 = UnityEngine_Random__Range(1,3,(MethodInfo *)0x0);
      fVar9 = UnityEngine_Time__get_fixedDeltaTime((MethodInfo *)0x0);
      fVar9 = fVar9 * fVar10 * (float)iVar4;
      (__this->fields)._step_5__2 = fVar9;
      (__this->fields)._t_5__3 = fVar9 + 0.0;
      goto LAB_00e870a0;
    }
  }
  else {
    if (iVar1 != 3) {
      return false;
    }
    fVar9 = (__this->fields)._t_5__3;
    (__this->fields).__1__state = -1;
    if (fVar9 <= 1.0) {
      (__this->fields)._t_5__3 = fVar9 + (__this->fields)._step_5__2;
      if (__this_00 == (LightsGlitch_o *)0x0) goto LAB_00e8711c;
LAB_00e870a0:
      fVar9 = UnityEngine_Random__Range
                        ((__this_00->fields).minLight,(__this_00->fields).maxLight,(MethodInfo *)0x0
                        );
      pUVar6 = (__this_00->fields).material;
      (__this_00->fields).color.fields.a = fVar9;
      if (pUVar6 == (UnityEngine_Material_o *)0x0) {
LAB_00e8711c:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      UVar11.fields.b = (__this_00->fields).color.fields.b;
      uVar2 = (__this_00->fields).color.fields.r;
      uVar3 = (__this_00->fields).color.fields.g;
      UVar11.fields.g = (float)uVar3;
      UVar11.fields.r = (float)uVar2;
      UVar11.fields.a = fVar9;
      UnityEngine_Material__set_color(pUVar6,UVar11,(MethodInfo *)0x0);
      fVar9 = UnityEngine_Random__Range
                        ((__this_00->fields).minPause,(__this_00->fields).maxPause,(MethodInfo *)0x0
                        );
      pUVar8 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar8,fVar9,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar8;
      iVar4 = 3;
      goto LAB_00e87104;
    }
    if (__this_00 == (LightsGlitch_o *)0x0) goto LAB_00e8711c;
    routine = LightsGlitch__LightsBecomeNormal(__this_00,method);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
  }
  if ((__this_00->fields).isActive == false) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15791,(MethodInfo *)0x0);
    (__this_00->fields).canUse = true;
    return false;
  }
  fVar9 = UnityEngine_Random__Range
                    ((__this_00->fields).minGlitchTime,(__this_00->fields).maxGlitchTime,
                     (MethodInfo *)0x0);
  pUVar8 = (UnityEngine_WaitForSeconds_o *)
           il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
  UnityEngine_WaitForSeconds___ctor(pUVar8,fVar9,(MethodInfo *)0x0);
  iVar4 = 2;
  (__this->fields).__2__current = (Il2CppObject *)pUVar8;
LAB_00e87104:
  (__this->fields).__1__state = iVar4;
  return true;
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE87120 (file offset 0xE83120)
// il2cpp signature: Il2CppObject* LightsGlitch__LightsIsGlitching_d__14__System_Collections_Generic_IEnumerator_System_Object__get_Current (LightsGlitch__LightsIsGlitching_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LightsGlitch_<LightsIsGlitching>d__14__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LightsGlitch__LightsIsGlitching_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$System.Collections.IEnumerator.Reset  @ VA 0xE87128 (file offset 0xE83128)
// il2cpp signature: void LightsGlitch__LightsIsGlitching_d__14__System_Collections_IEnumerator_Reset (LightsGlitch__LightsIsGlitching_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LightsGlitch_<LightsIsGlitching>d__14__System_Collections_IEnumerator_Reset
               (LightsGlitch__LightsIsGlitching_d__14_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_LightsGlitch_<LightsIsGlitching>d__14_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LightsGlitch.<LightsIsGlitching>d__14$$System.Collections.IEnumerator.get_Current  @ VA 0xE87160 (file offset 0xE83160)
// il2cpp signature: Il2CppObject* LightsGlitch__LightsIsGlitching_d__14__System_Collections_IEnumerator_get_Current (LightsGlitch__LightsIsGlitching_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LightsGlitch_<LightsIsGlitching>d__14__System_Collections_IEnumerator_get_Current
          (LightsGlitch__LightsIsGlitching_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


