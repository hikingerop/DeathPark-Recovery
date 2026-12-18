// Ghidra 11.4.2 decompilation of IL2CPP class SlideBox from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SlideBox$$Operate  @ VA 0xE357A0 (file offset 0xE317A0)
// il2cpp signature: void SlideBox__Operate (SlideBox_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SlideBox__Operate(SlideBox_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *method_00;
  UnityEngine_Transform_o *objectToMove;
  UnityEngine_Transform_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  Il2CppClass *pIVar3;
  bool_conflict bVar4;
  float fVar5;
  float fVar7;
  float fVar9;
  float fVar10;
  float fVar11;
  UnityEngine_Vector3_o UVar12;
  UnityEngine_Vector3_o UVar13;
  float fVar6;
  float fVar8;
  
  if ((bRam000000000205a18e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8286);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8287);
    bRam000000000205a18e = 1;
  }
  bVar4 = (__this->fields)._CanUse;
  if ((bVar4 & ((__this->fields)._opended ^ 0xffU)) == 0) {
    if (bVar4 == false) {
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      pIVar3 = pIVar1[5].klass;
      method_00 = (MethodInfo *)
                  UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pIVar3 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)pIVar3,_StringLiteral_8286,
                           (UnityEngine_GameObject_o *)method_00,false,(MethodInfo *)0x0);
        objectToMove = UnityEngine_Component__get_transform
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
          UVar12 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
          fVar8 = UVar12.fields.z;
          fVar6 = UVar12.fields.y;
          fVar5 = UVar12.fields.x;
          pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
            UVar12 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
            fVar10 = (__this->fields).distance;
            fVar11 = (__this->fields).invert;
            pUVar2 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
            if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
              UVar13 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
              fVar7 = UVar13.fields.y;
              pUVar2 = UnityEngine_Component__get_transform
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
              if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
                UVar13 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
                fVar9 = UVar13.fields.z;
                bVar4 = false;
                fVar10 = UVar12.fields.x + fVar10 * fVar11;
                goto LAB_00e359d0;
              }
            }
          }
        }
      }
    }
  }
  else {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      pIVar3 = pIVar1[5].klass;
      method_00 = (MethodInfo *)
                  UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pIVar3 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)pIVar3,_StringLiteral_8287,
                           (UnityEngine_GameObject_o *)method_00,false,(MethodInfo *)0x0);
        objectToMove = UnityEngine_Component__get_transform
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
          UVar12 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
          fVar8 = UVar12.fields.z;
          fVar6 = UVar12.fields.y;
          fVar5 = UVar12.fields.x;
          pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
            UVar12 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
            fVar10 = (__this->fields).distance;
            fVar11 = (__this->fields).invert;
            pUVar2 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
            if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
              UVar13 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
              fVar7 = UVar13.fields.y;
              pUVar2 = UnityEngine_Component__get_transform
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
              if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
                UVar13 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0);
                fVar9 = UVar13.fields.z;
                bVar4 = true;
                fVar10 = UVar12.fields.x - fVar10 * fVar11;
LAB_00e359d0:
                UVar12.fields.y = fVar6;
                UVar12.fields.x = fVar5;
                UVar12.fields.z = fVar8;
                UVar13.fields.y = fVar7;
                UVar13.fields.x = fVar10;
                UVar13.fields.z = fVar9;
                routine = SlideBox__MoveFromTo
                                    (__this,objectToMove,UVar12,UVar13,(__this->fields).speed,
                                     method_00);
                UnityEngine_MonoBehaviour__StartCoroutine
                          ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
                (__this->fields)._CanUse = false;
                (__this->fields)._opended = bVar4;
                return;
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SlideBox$$MoveFromTo  @ VA 0xE35A28 (file offset 0xE31A28)
// il2cpp signature: System_Collections_IEnumerator_o* SlideBox__MoveFromTo (SlideBox_o* __this, UnityEngine_Transform_o* objectToMove, UnityEngine_Vector3_o a, UnityEngine_Vector3_o b, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
SlideBox__MoveFromTo
          (SlideBox_o *__this,UnityEngine_Transform_o *objectToMove,UnityEngine_Vector3_o a,
          UnityEngine_Vector3_o b,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a18f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SlideBox_<MoveFromTo>d__6_TypeInfo);
    bRam000000000205a18f = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_SlideBox_<MoveFromTo>d__6_TypeInfo);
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



// ===== SlideBox.<MoveFromTo>d__6$$.ctor  @ VA 0xE35AE0 (file offset 0xE31AE0)
// il2cpp signature: void SlideBox__MoveFromTo_d__6___ctor (SlideBox__MoveFromTo_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SlideBox_<MoveFromTo>d__6___ctor
               (SlideBox__MoveFromTo_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== SlideBox$$.ctor  @ VA 0xE35B08 (file offset 0xE31B08)
// il2cpp signature: void SlideBox___ctor (SlideBox_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SlideBox___ctor(SlideBox_o *__this,MethodInfo *method)

{
  (__this->fields)._CanUse = true;
  (__this->fields).invert = 1.0;
  (__this->fields).speed = 1.5;
  (__this->fields).distance = 0.45;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SlideBox.<MoveFromTo>d__6$$System.IDisposable.Dispose  @ VA 0xE35B2C (file offset 0xE31B2C)
// il2cpp signature: void SlideBox__MoveFromTo_d__6__System_IDisposable_Dispose (SlideBox__MoveFromTo_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SlideBox_<MoveFromTo>d__6__System_IDisposable_Dispose
               (SlideBox__MoveFromTo_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== SlideBox.<MoveFromTo>d__6$$MoveNext  @ VA 0xE35B30 (file offset 0xE31B30)
// il2cpp signature: bool SlideBox__MoveFromTo_d__6__MoveNext (SlideBox__MoveFromTo_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SlideBox_<MoveFromTo>d__6__MoveNext(SlideBox__MoveFromTo_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  char cVar2;
  UnityEngine_Transform_o *pUVar3;
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  SlideBox_o *pSVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  float fVar12;
  float fVar13;
  float fVar14;
  float fVar15;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a190 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForFixedUpdate_TypeInfo);
    bRam000000000205a190 = 1;
    method = extraout_x1;
  }
  cVar2 = cRam000000000205a0d2;
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 1) {
    fVar13 = (__this->fields)._t_5__3;
    pSVar4 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (1.0 < fVar13) {
      pUVar3 = (__this->fields).objectToMove;
      if ((pUVar3 != (UnityEngine_Transform_o *)0x0) &&
         (UnityEngine_Transform__set_localPosition
                    (pUVar3,(UnityEngine_Vector3_o)(__this->fields).b.fields,(MethodInfo *)0x0),
         pSVar4 != (SlideBox_o *)0x0)) {
        (pSVar4->fields)._CanUse = true;
        return false;
      }
      goto LAB_00e35d04;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    fVar9 = (__this->fields).speed;
    fVar10 = (__this->fields).a.fields.x;
    fVar11 = (__this->fields).a.fields.y;
    fVar12 = (__this->fields).a.fields.z;
    fVar13 = (__this->fields).b.fields.x;
    fVar14 = (__this->fields).b.fields.y;
    fVar15 = (__this->fields).b.fields.z;
    (__this->fields).__1__state = -1;
    if (cVar2 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8,method);
      cRam000000000205a0d2 = '\x01';
    }
    fVar10 = fVar10 - fVar13;
    fVar11 = fVar11 - fVar14;
    fVar12 = fVar12 - fVar15;
    if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    fVar14 = UnityEngine_Time__get_fixedDeltaTime((MethodInfo *)0x0);
    (__this->fields)._t_5__3 = 0.0;
    fVar13 = 0.0;
    (__this->fields)._step_5__2 =
         (fVar9 / SQRT(fVar10 * fVar10 + fVar11 * fVar11 + fVar12 * fVar12)) * fVar14;
  }
  pUVar3 = (__this->fields).objectToMove;
  fVar13 = fVar13 + (__this->fields)._step_5__2;
  (__this->fields)._t_5__3 = fVar13;
  if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
    uVar7 = (__this->fields).b.fields.x;
    uVar8 = (__this->fields).b.fields.y;
    fVar9 = 1.0;
    if (fVar13 <= 1.0) {
      fVar9 = fVar13;
    }
    uVar5 = (__this->fields).a.fields.x;
    uVar6 = (__this->fields).a.fields.y;
    fVar10 = 0.0;
    if (0.0 <= fVar13) {
      fVar10 = fVar9;
    }
    fVar13 = (__this->fields).a.fields.z;
    value.fields.x = (float)uVar5 + ((float)uVar7 - (float)uVar5) * fVar10;
    value.fields.z = fVar13 + fVar10 * ((__this->fields).b.fields.z - fVar13);
    value.fields.y = (float)uVar6 + ((float)uVar8 - (float)uVar6) * fVar10;
    UnityEngine_Transform__set_localPosition(pUVar3,value,(MethodInfo *)0x0);
    __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_UnityEngine_WaitForFixedUpdate_TypeInfo);
    UnityEngine_WaitForFixedUpdate___ctor
              ((UnityEngine_WaitForFixedUpdate_o *)__this_00,(MethodInfo *)0x0);
    (__this->fields).__2__current = __this_00;
    (__this->fields).__1__state = 1;
    return true;
  }
LAB_00e35d04:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SlideBox.<MoveFromTo>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE35D08 (file offset 0xE31D08)
// il2cpp signature: Il2CppObject* SlideBox__MoveFromTo_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (SlideBox__MoveFromTo_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SlideBox_<MoveFromTo>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (SlideBox__MoveFromTo_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SlideBox.<MoveFromTo>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE35D10 (file offset 0xE31D10)
// il2cpp signature: void SlideBox__MoveFromTo_d__6__System_Collections_IEnumerator_Reset (SlideBox__MoveFromTo_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SlideBox_<MoveFromTo>d__6__System_Collections_IEnumerator_Reset
               (SlideBox__MoveFromTo_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_SlideBox_<MoveFromTo>d__6_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== SlideBox.<MoveFromTo>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE35D48 (file offset 0xE31D48)
// il2cpp signature: Il2CppObject* SlideBox__MoveFromTo_d__6__System_Collections_IEnumerator_get_Current (SlideBox__MoveFromTo_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SlideBox_<MoveFromTo>d__6__System_Collections_IEnumerator_get_Current
          (SlideBox__MoveFromTo_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


