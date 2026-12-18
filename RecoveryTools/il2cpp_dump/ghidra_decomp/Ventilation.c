// Ghidra 11.4.2 decompilation of IL2CPP class Ventilation from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Ventilation$$Start  @ VA 0xE2D9B8 (file offset 0xE299B8)
// il2cpp signature: void Ventilation__Start (Ventilation_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation__Start(Ventilation_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *pUVar2;
  long lVar3;
  MethodInfo *extraout_x1;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  float fVar4;
  UnityEngine_Vector3_o UVar5;
  
  if ((bRam000000000205a12e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Ventilation_<>c_<Start>b__4_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Ventilation_<>c_TypeInfo);
    bRam000000000205a12e = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  pUVar2 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
    UVar5 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
    lVar3 = _Ventilation_<>c_TypeInfo;
    fVar4 = (__this->fields)._to.fields.z;
    (__this->fields)._speed = UVar5.fields.x;
    (__this->fields)._from.fields.x = UVar5.fields.y;
    source = (__this->fields).super.usedList;
    (__this->fields)._from.fields.y = UVar5.fields.z;
    (__this->fields)._from.fields.z = UVar5.fields.x;
    (__this->fields)._to.fields.x = UVar5.fields.y;
    (__this->fields)._to.fields.y = UVar5.fields.z + fVar4 * 1.05;
    if (*(int *)(lVar3 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar3 = _Ventilation_<>c_TypeInfo;
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(lVar3 + 0xb8) + 8);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_Ventilation_<>c_TypeInfo + 0xb8) + 8) =
           predicate;
    }
    bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       _Method_System_Linq_Enumerable_All<bool>__);
    if (!bVar1) {
      return;
    }
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_position
                (pUVar2,(UnityEngine_Vector3_o)
                        *(UnityEngine_Vector3_Fields *)&(__this->fields)._from.fields.z,
                 (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Ventilation$$Operate  @ VA 0xE2DB30 (file offset 0xE29B30)
// il2cpp signature: bool Ventilation__Operate (Ventilation_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Ventilation__Operate(Ventilation_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_01;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a12f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10254);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10361);
    bRam000000000205a12f = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_10361,sourceObject,false,
                         (MethodInfo *)0x0);
      routine = Ventilation__MoveVentilation(__this,method_01);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      method_00 = _Method_Singleton<GameManager>_get_Instance__;
      pSVar2 = (__this->fields).super.usedList;
      if (pSVar2 != (System_Boolean_array *)0x0) {
        if ((int)pSVar2->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        pSVar2->m_Items[0] = true;
        pIVar1 = Singleton<object>__get_Instance(method_00);
        if ((pIVar1 != (Il2CppObject *)0x0) &&
           ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
          HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_10254,
                            (MethodInfo *)0x0);
          return true;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Ventilation$$MoveVentilation  @ VA 0xE2DC2C (file offset 0xE29C2C)
// il2cpp signature: System_Collections_IEnumerator_o* Ventilation__MoveVentilation (Ventilation_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Ventilation__MoveVentilation(Ventilation_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a130 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Ventilation_<MoveVentilation>d__6_TypeInfo);
    bRam000000000205a130 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Ventilation_<MoveVentilation>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Ventilation.<MoveVentilation>d__6$$.ctor  @ VA 0xE2DC8C (file offset 0xE29C8C)
// il2cpp signature: void Ventilation__MoveVentilation_d__6___ctor (Ventilation__MoveVentilation_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation_<MoveVentilation>d__6___ctor
               (Ventilation__MoveVentilation_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Ventilation$$.ctor  @ VA 0xE2DCB4 (file offset 0xE29CB4)
// il2cpp signature: void Ventilation___ctor (Ventilation_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation___ctor(Ventilation_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a131 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a131 = 1;
    method = extraout_x1;
  }
  lVar2 = _DAT_01eded50;
  *(undefined4 *)&(__this->fields).super.field_0x64 = 0x40000000;
  iVar1 = *(int *)(lVar2 + 0xe4);
  (__this->fields)._to.fields.z = 1.0;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Ventilation.<>c$$.cctor  @ VA 0xE2DD24 (file offset 0xE29D24)
// il2cpp signature: void Ventilation___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a132 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Ventilation_<>c_TypeInfo);
    bRam000000000205a132 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Ventilation_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Ventilation_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Ventilation.<>c$$.ctor  @ VA 0xE2DD80 (file offset 0xE29D80)
// il2cpp signature: void Ventilation___c___ctor (Ventilation___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation_<>c___ctor(Ventilation___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Ventilation.<>c$$<Start>b__4_0  @ VA 0xE2DD88 (file offset 0xE29D88)
// il2cpp signature: bool Ventilation___c___Start_b__4_0 (Ventilation___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Ventilation_<>c__<Start>b__4_0(Ventilation___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== Ventilation.<MoveVentilation>d__6$$System.IDisposable.Dispose  @ VA 0xE2DD90 (file offset 0xE29D90)
// il2cpp signature: void Ventilation__MoveVentilation_d__6__System_IDisposable_Dispose (Ventilation__MoveVentilation_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation_<MoveVentilation>d__6__System_IDisposable_Dispose
               (Ventilation__MoveVentilation_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== Ventilation.<MoveVentilation>d__6$$MoveNext  @ VA 0xE2DD94 (file offset 0xE29D94)
// il2cpp signature: bool Ventilation__MoveVentilation_d__6__MoveNext (Ventilation__MoveVentilation_d__6_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Ventilation_<MoveVentilation>d__6__MoveNext
               (Ventilation__MoveVentilation_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  Il2CppObject *__this_01;
  MethodInfo *extraout_x1;
  Ventilation_o *__this_02;
  float fVar3;
  float fVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  float fVar12;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a133 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForFixedUpdate_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a133 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 - 1U < 2) {
    fVar3 = (__this->fields)._t_5__3;
    (__this->fields).__1__state = -1;
    if (fVar3 <= 1.0) {
      (__this->fields)._t_5__3 = fVar3 + (__this->fields)._step_5__2;
      if ((__this_02 != (Ventilation_o *)0x0) &&
         (pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0),
         pUVar2 != (UnityEngine_Transform_o *)0x0)) {
        fVar4 = (__this->fields)._t_5__3;
        uVar7 = *(undefined8 *)&(__this_02->fields)._from.fields.z;
        fVar3 = 1.0;
        if (fVar4 <= 1.0) {
          fVar3 = fVar4;
        }
        uVar5 = (__this_02->fields)._speed;
        uVar6 = (__this_02->fields)._from.fields.x;
        fVar9 = 0.0;
        if (0.0 <= fVar4) {
          fVar9 = fVar3;
        }
        fVar3 = (__this_02->fields)._from.fields.y;
        value.fields.x = (float)uVar5 + ((float)uVar7 - (float)uVar5) * fVar9;
        value.fields.z = fVar3 + ((__this_02->fields)._to.fields.y - fVar3) * fVar9;
        value.fields.y = (float)uVar6 + ((float)((ulong)uVar7 >> 0x20) - (float)uVar6) * fVar9;
        UnityEngine_Transform__set_position(pUVar2,value,(MethodInfo *)0x0);
        __this_01 = (Il2CppObject *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForFixedUpdate_TypeInfo);
        UnityEngine_WaitForFixedUpdate___ctor
                  ((UnityEngine_WaitForFixedUpdate_o *)__this_01,(MethodInfo *)0x0);
        (__this->fields).__2__current = __this_01;
        (__this->fields).__1__state = 2;
        return true;
      }
    }
    else if ((__this_02 != (Ventilation_o *)0x0) &&
            (pUVar2 = UnityEngine_Component__get_transform
                                ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0),
            pUVar2 != (UnityEngine_Transform_o *)0x0)) {
      UnityEngine_Transform__set_position
                (pUVar2,(UnityEngine_Vector3_o)
                        *(UnityEngine_Vector3_Fields *)&(__this_02->fields)._from.fields.z,
                 (MethodInfo *)0x0);
      return false;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_02 != (Ventilation_o *)0x0) {
      fVar3 = *(float *)&(__this_02->fields).super.field_0x64;
      fVar4 = (__this_02->fields)._speed;
      fVar8 = (__this_02->fields)._from.fields.x;
      fVar9 = (__this_02->fields)._from.fields.y;
      fVar10 = (__this_02->fields)._from.fields.z;
      fVar11 = (__this_02->fields)._to.fields.x;
      fVar12 = (__this_02->fields)._to.fields.y;
      if (cRam000000000205a0d2 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8,method);
        cRam000000000205a0d2 = '\x01';
      }
      fVar4 = fVar4 - fVar10;
      fVar8 = fVar8 - fVar11;
      fVar9 = fVar9 - fVar12;
      if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      fVar10 = UnityEngine_Time__get_fixedDeltaTime((MethodInfo *)0x0);
      (__this->fields)._t_5__3 = 0.0;
      uVar7 = _UnityEngine_WaitForSeconds_TypeInfo;
      (__this->fields)._step_5__2 =
           (fVar3 / SQRT(fVar4 * fVar4 + fVar8 * fVar8 + fVar9 * fVar9)) * fVar10;
      __this_00 = (UnityEngine_WaitForSeconds_o *)il2cpp_codegen_object_new(uVar7);
      UnityEngine_WaitForSeconds___ctor(__this_00,0.65,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Ventilation.<MoveVentilation>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2DFBC (file offset 0xE29FBC)
// il2cpp signature: Il2CppObject* Ventilation__MoveVentilation_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (Ventilation__MoveVentilation_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Ventilation_<MoveVentilation>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Ventilation__MoveVentilation_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Ventilation.<MoveVentilation>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE2DFC4 (file offset 0xE29FC4)
// il2cpp signature: void Ventilation__MoveVentilation_d__6__System_Collections_IEnumerator_Reset (Ventilation__MoveVentilation_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Ventilation_<MoveVentilation>d__6__System_Collections_IEnumerator_Reset
               (Ventilation__MoveVentilation_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Ventilation_<MoveVentilation>d__6_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Ventilation.<MoveVentilation>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE2DFFC (file offset 0xE29FFC)
// il2cpp signature: Il2CppObject* Ventilation__MoveVentilation_d__6__System_Collections_IEnumerator_get_Current (Ventilation__MoveVentilation_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Ventilation_<MoveVentilation>d__6__System_Collections_IEnumerator_get_Current
          (Ventilation__MoveVentilation_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


