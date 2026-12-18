// Ghidra 11.4.2 decompilation of IL2CPP class FoodTrack from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FoodTrack$$Start  @ VA 0xE28B58 (file offset 0xE24B58)
// il2cpp signature: void FoodTrack__Start (FoodTrack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack__Start(FoodTrack_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  char cVar4;
  bool bVar5;
  UnityEngine_Transform_o *pUVar6;
  long lVar7;
  MethodInfo *extraout_x1;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  float fVar8;
  float fVar9;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  float fVar11;
  undefined8 uVar13;
  undefined1 auVar14 [16];
  float fVar15;
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  float fVar20;
  float fVar21;
  undefined1 auVar22 [16];
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar23;
  UnityEngine_Quaternion_o UVar24;
  float fVar10;
  float fVar12;
  float fVar16;
  
  if ((bRam000000000205a0eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FoodTrack_<>c_<Start>b__3_0__);
    il2cpp_codegen_initialize_runtime_metadata(&FoodTrack_<>c_TypeInfo);
    bRam000000000205a0eb = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  pUVar6 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
    UVar23 = UnityEngine_Transform__get_rotation(pUVar6,(MethodInfo *)0x0);
    cVar4 = cRam000000000205a1e1;
    fVar20 = UVar23.fields.w;
    fVar15 = UVar23.fields.z;
    fVar11 = UVar23.fields.y;
    fVar9 = UVar23.fields.x;
    (__this->fields)._speed = fVar9;
    (__this->fields)._from.fields.x = fVar11;
    (__this->fields)._from.fields.y = fVar15;
    (__this->fields)._from.fields.z = fVar20;
    if (cVar4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a1e1 = '\x01';
    }
    uVar13 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x30);
    euler.fields.x = (float)uVar13 * 90.0 * 0.017453292;
    euler.fields.z =
         *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x38) * 90.0 * 0.017453292;
    euler.fields.y = (float)((ulong)uVar13 >> 0x20) * 90.0 * 0.017453292;
    UVar24 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
    lVar7 = _FoodTrack_<>c_TypeInfo;
    fVar21 = UVar24.fields.w;
    fVar16 = UVar24.fields.z;
    fVar12 = UVar24.fields.y;
    fVar10 = UVar24.fields.x;
    source = (__this->fields).super.usedList;
    auVar22._4_4_ = fVar21;
    auVar22._0_4_ = fVar21;
    auVar22._8_4_ = fVar21;
    auVar22._12_4_ = fVar21;
    auVar14._4_4_ = fVar21;
    auVar14._0_4_ = fVar10;
    auVar14._8_4_ = extraout_var;
    auVar14._12_4_ = extraout_var_00;
    auVar22 = NEON_ext(auVar22,auVar14,4,1);
    auVar17._4_4_ = fVar21;
    auVar17._0_4_ = fVar10;
    auVar17._8_4_ = fVar16;
    auVar17._12_4_ = extraout_var_00;
    auVar19._4_4_ = fVar21;
    auVar19._0_4_ = fVar10;
    auVar19._8_4_ = fVar16;
    auVar19._12_4_ = extraout_var_00;
    auVar17 = NEON_ext(auVar17,auVar19,4,1);
    fVar8 = auVar17._4_4_;
    uVar13 = UVar23.fields._4_8_;
    auVar1._8_4_ = fVar9;
    auVar1._0_8_ = uVar13;
    auVar1._12_4_ = fVar11;
    auVar2._8_4_ = fVar9;
    auVar2._0_8_ = uVar13;
    auVar2._12_4_ = fVar11;
    auVar14 = NEON_ext(auVar1,auVar2,0xc,1);
    auVar18._4_4_ = fVar12;
    auVar18._0_4_ = fVar8;
    auVar18._8_4_ = fVar8;
    auVar18._12_4_ = auVar17._12_4_;
    auVar3._8_4_ = fVar9;
    auVar3._0_8_ = uVar13;
    auVar3._12_4_ = fVar11;
    auVar14 = NEON_ext(auVar14,auVar3,8,1);
    auVar19 = NEON_rev64(auVar18,4);
    (__this->fields)._to.fields.y =
         (fVar20 * fVar16 + fVar15 * auVar22._8_4_ + fVar9 * fVar12) - auVar14._8_4_ * auVar19._8_4_
    ;
    (__this->fields)._to.fields.z =
         ((fVar20 * fVar21 - fVar9 * auVar22._12_4_) - fVar11 * fVar12) -
         auVar14._12_4_ * auVar19._12_4_;
    *(ulong *)&(__this->fields)._from.fields.w =
         CONCAT44((fVar11 * fVar21 + fVar20 * fVar12 + fVar15 * auVar17._12_4_) -
                  auVar14._4_4_ * auVar19._4_4_,
                  (fVar20 * fVar10 + fVar9 * auVar22._0_4_ + fVar11 * fVar8) -
                  auVar14._0_4_ * auVar19._0_4_);
    if (*(int *)(lVar7 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar7 = _FoodTrack_<>c_TypeInfo;
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(lVar7 + 0xb8) + 8);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(lVar7 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_FoodTrack_<>c_TypeInfo + 0xb8) + 8) = predicate;
    }
    bVar5 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       _Method_System_Linq_Enumerable_All<bool>__);
    if (!bVar5) {
      return;
    }
    pUVar6 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation
                (pUVar6,(UnityEngine_Quaternion_o)
                        *(UnityEngine_Quaternion_Fields *)&(__this->fields)._from.fields.w,
                 (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FoodTrack$$Operate  @ VA 0xE28DE4 (file offset 0xE24DE4)
// il2cpp signature: bool FoodTrack__Operate (FoodTrack_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FoodTrack__Operate(FoodTrack_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a0ec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4647);
    bRam000000000205a0ec = 1;
    item = (InventoryCell_o *)extraout_x1;
  }
  routine = FoodTrack__Rotate(__this,(MethodInfo *)item);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pSVar2 = (__this->fields).super.usedList;
  if (pSVar2 != (System_Boolean_array *)0x0) {
    if ((int)pSVar2->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar2->m_Items[0] = true;
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar1 != (Il2CppObject *)0x0) {
      __this_00 = pIVar1[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_4647,sourceObject,false,
                           (MethodInfo *)0x0);
        return true;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FoodTrack$$Rotate  @ VA 0xE28EAC (file offset 0xE24EAC)
// il2cpp signature: System_Collections_IEnumerator_o* FoodTrack__Rotate (FoodTrack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * FoodTrack__Rotate(FoodTrack_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0ed & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FoodTrack_<Rotate>d__5_TypeInfo);
    bRam000000000205a0ed = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_FoodTrack_<Rotate>d__5_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== FoodTrack.<Rotate>d__5$$.ctor  @ VA 0xE28F0C (file offset 0xE24F0C)
// il2cpp signature: void FoodTrack__Rotate_d__5___ctor (FoodTrack__Rotate_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack_<Rotate>d__5___ctor
               (FoodTrack__Rotate_d__5_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== FoodTrack$$.ctor  @ VA 0xE28F34 (file offset 0xE24F34)
// il2cpp signature: void FoodTrack___ctor (FoodTrack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack___ctor(FoodTrack_o *__this,MethodInfo *method)

{
  long lVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0ee = 1;
    method = extraout_x1;
  }
  lVar1 = _DAT_01eded50;
  *(undefined4 *)&(__this->fields).super.field_0x64 = 0x3f000000;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== FoodTrack.<>c$$.cctor  @ VA 0xE28F9C (file offset 0xE24F9C)
// il2cpp signature: void FoodTrack___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a0ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FoodTrack_<>c_TypeInfo);
    bRam000000000205a0ef = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_FoodTrack_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_FoodTrack_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== FoodTrack.<>c$$.ctor  @ VA 0xE28FF8 (file offset 0xE24FF8)
// il2cpp signature: void FoodTrack___c___ctor (FoodTrack___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack_<>c___ctor(FoodTrack___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== FoodTrack.<>c$$<Start>b__3_0  @ VA 0xE29000 (file offset 0xE25000)
// il2cpp signature: bool FoodTrack___c___Start_b__3_0 (FoodTrack___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FoodTrack_<>c__<Start>b__3_0(FoodTrack___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== FoodTrack.<Rotate>d__5$$System.IDisposable.Dispose  @ VA 0xE29008 (file offset 0xE25008)
// il2cpp signature: void FoodTrack__Rotate_d__5__System_IDisposable_Dispose (FoodTrack__Rotate_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack_<Rotate>d__5__System_IDisposable_Dispose
               (FoodTrack__Rotate_d__5_o *__this,MethodInfo *method)

{
  return;
}



// ===== FoodTrack.<Rotate>d__5$$MoveNext  @ VA 0xE2900C (file offset 0xE2500C)
// il2cpp signature: bool FoodTrack__Rotate_d__5__MoveNext (FoodTrack__Rotate_d__5_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FoodTrack_<Rotate>d__5__MoveNext(FoodTrack__Rotate_d__5_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Transform_o *__this_00;
  FoodTrack_o *__this_01;
  float fVar2;
  float fVar3;
  UnityEngine_Quaternion_o UVar4;
  
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 != 1) {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields)._elapsed_5__2 = 0.0;
  }
  (__this->fields).__1__state = -1;
  if (__this_01 != (FoodTrack_o *)0x0) {
    fVar2 = (__this->fields)._elapsed_5__2;
    fVar3 = *(float *)&(__this_01->fields).super.field_0x64;
    __this_00 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (fVar2 < fVar3) {
      UVar4.fields.x = (__this_01->fields)._speed;
      UVar4.fields.y = (__this_01->fields)._from.fields.x;
      UVar4.fields.z = (__this_01->fields)._from.fields.y;
      UVar4.fields.w = (__this_01->fields)._from.fields.z;
      UVar4 = UnityEngine_Quaternion__Slerp
                        (UVar4,*(UnityEngine_Quaternion_Fields *)&(__this_01->fields)._from.fields.w
                         ,(__this->fields)._elapsed_5__2 /
                          *(float *)&(__this_01->fields).super.field_0x64,(MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_rotation(__this_00,UVar4,(MethodInfo *)0x0);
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



// ===== FoodTrack.<Rotate>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE290FC (file offset 0xE250FC)
// il2cpp signature: Il2CppObject* FoodTrack__Rotate_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (FoodTrack__Rotate_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FoodTrack_<Rotate>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (FoodTrack__Rotate_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FoodTrack.<Rotate>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE29104 (file offset 0xE25104)
// il2cpp signature: void FoodTrack__Rotate_d__5__System_Collections_IEnumerator_Reset (FoodTrack__Rotate_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FoodTrack_<Rotate>d__5__System_Collections_IEnumerator_Reset
               (FoodTrack__Rotate_d__5_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_FoodTrack_<Rotate>d__5_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== FoodTrack.<Rotate>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE2913C (file offset 0xE2513C)
// il2cpp signature: Il2CppObject* FoodTrack__Rotate_d__5__System_Collections_IEnumerator_get_Current (FoodTrack__Rotate_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FoodTrack_<Rotate>d__5__System_Collections_IEnumerator_get_Current
          (FoodTrack__Rotate_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


