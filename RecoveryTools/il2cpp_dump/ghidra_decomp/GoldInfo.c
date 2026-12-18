// Ghidra 11.4.2 decompilation of IL2CPP class GoldInfo from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GoldInfo$$get_Level  @ VA 0xE47D58 (file offset 0xE43D58)
// il2cpp signature: int32_t GoldInfo__get_Level (GoldInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldInfo__get_Level(GoldInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._Level_k__BackingField;
}



// ===== GoldInfo$$set_Level  @ VA 0xE47D60 (file offset 0xE43D60)
// il2cpp signature: void GoldInfo__set_Level (GoldInfo_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldInfo__set_Level(GoldInfo_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._Level_k__BackingField = value;
  return;
}



// ===== GoldInfo$$get_Balance  @ VA 0xE47D68 (file offset 0xE43D68)
// il2cpp signature: int32_t GoldInfo__get_Balance (GoldInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldInfo__get_Balance(GoldInfo_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  float fVar2;
  int iVar3;
  
  iVar3 = (__this->fields)._balance;
  fVar2 = DifficultySettings__GetCoinsCoeff((MethodInfo *)0x0);
  fVar2 = fVar2 * (float)iVar3;
  iVar1 = -0x80000000;
  if (fVar2 != INFINITY) {
    iVar1 = (int)fVar2;
  }
  return iVar1;
}



// ===== GoldInfo$$get_BalanceSpreading  @ VA 0xE47DA8 (file offset 0xE43DA8)
// il2cpp signature: System_Collections_Generic_Dictionary_int__int__o* GoldInfo__get_BalanceSpreading (GoldInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_int__int__o *
GoldInfo__get_BalanceSpreading(GoldInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._BalanceSpreading_k__BackingField;
}



// ===== GoldInfo$$set_BalanceSpreading  @ VA 0xE47DB0 (file offset 0xE43DB0)
// il2cpp signature: void GoldInfo__set_BalanceSpreading (GoldInfo_o* __this, System_Collections_Generic_Dictionary_int__int__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldInfo__set_BalanceSpreading
               (GoldInfo_o *__this,System_Collections_Generic_Dictionary_int__int__o *value,
               MethodInfo *method)

{
  (__this->fields)._BalanceSpreading_k__BackingField = value;
  return;
}



// ===== GoldInfo$$get_GoldCount  @ VA 0xE47DB8 (file offset 0xE43DB8)
// il2cpp signature: int32_t GoldInfo__get_GoldCount (GoldInfo_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldInfo__get_GoldCount(GoldInfo_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Collections_Generic_Dictionary_int__int__o *source;
  System_Func_TSource__int__o *selector;
  
  if ((bRam000000000205a272 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Sum<KeyValuePair<int,_int>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7748);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GoldInfo_<>c_<get_GoldCount>b__12_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GoldInfo_<>c_TypeInfo);
    bRam000000000205a272 = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._BalanceSpreading_k__BackingField;
  if (*(int *)(_GoldInfo_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_GoldInfo_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  selector = *(System_Func_TSource__int__o **)(*(long *)(_GoldInfo_<>c_TypeInfo + 0xb8) + 8);
  if (selector == (System_Func_TSource__int__o *)0x0) {
    if (*(int *)(_GoldInfo_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_GoldInfo_<>c_TypeInfo,method);
    }
    selector = (System_Func_TSource__int__o *)il2cpp_codegen_object_new(_DAT_01ed7748);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__int__o **)(*(long *)(_GoldInfo_<>c_TypeInfo + 0xb8) + 8) = selector;
  }
  iVar1 = System_Linq_Enumerable__Sum<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector,
                     _Method_System_Linq_Enumerable_Sum<KeyValuePair<int,_int>>__);
  return iVar1;
}



// ===== GoldInfo$$.ctor  @ VA 0xE47EAC (file offset 0xE43EAC)
// il2cpp signature: void GoldInfo___ctor (GoldInfo_o* __this, int32_t level, int32_t balance, System_Collections_Generic_Dictionary_int__int__o* balanceSpreading, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldInfo___ctor(GoldInfo_o *__this,int32_t level,int32_t balance,
                    System_Collections_Generic_Dictionary_int__int__o *balanceSpreading,
                    MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._balance = balance;
  (__this->fields)._Level_k__BackingField = level;
  (__this->fields)._BalanceSpreading_k__BackingField = balanceSpreading;
  return;
}



// ===== GoldInfo$$GetPercentSpreading  @ VA 0xE47EE8 (file offset 0xE43EE8)
// il2cpp signature: int32_t GoldInfo__GetPercentSpreading (GoldInfo_o* __this, int32_t goldIndex, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldInfo__GetPercentSpreading(GoldInfo_o *__this,int32_t goldIndex,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_Dictionary_int__int__o *__this_00;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  int iVar8;
  undefined1 auStack_98 [40];
  undefined1 auStack_70 [8];
  Il2CppType **ppIStack_68;
  Il2CppRGCTXData *pIStack_60;
  _union_89953 _Stack_58;
  int aiStack_48 [2];
  
  if ((bRam000000000205a273 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__);
    bRam000000000205a273 = 1;
  }
  __this_00 = (__this->fields)._BalanceSpreading_k__BackingField;
  auStack_98._32_8_ = (System_Collections_Generic_Dictionary_TKey__TValue__c *)0x0;
  ppIStack_68 = (Il2CppType **)0x0;
  auStack_70 = (undefined1  [8])0x0;
  _Stack_58.genericMethod = (void *)0x0;
  pIStack_60 = (Il2CppRGCTXData *)0x0;
  if (__this_00 == (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
             &Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__,
             (System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             (MethodInfo_FC93D0 *)auStack_98);
  iVar8 = 0;
  ppIStack_68 = (Il2CppType **)auStack_98._8_8_;
  auStack_70 = (undefined1  [8])auStack_98._0_8_;
  _Stack_58 = (_union_89953)auStack_98._24_8_;
  pIStack_60 = (Il2CppRGCTXData *)auStack_98._16_8_;
  auStack_98._0_8_ = (Il2CppMethodPointer)0x0;
  auStack_98._8_8_ = auStack_70;
  do {
    bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                       auStack_70,
                       _Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__
                      );
    lVar3 = _Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_get_Current__;
    if (!bVar4) {
      aiStack_48[0] = 1;
      goto LAB_00e4813c;
    }
    lVar5 = *(long *)(
                     _Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_get_Current__
                     + 0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (auStack_70,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(aiStack_48,uVar7,uVar1);
    lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__;
    auStack_98._32_8_ = CONCAT44(aiStack_48[1],aiStack_48[0]);
    lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__ + 0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (auStack_98 + 0x20,
                       *(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x20);
    func_0x01d1c5e0(aiStack_48,uVar7,uVar1);
    lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Key__;
    iVar8 = aiStack_48[0] + iVar8;
  } while (iVar8 <= goldIndex);
  lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Key__ + 0x20);
  uVar2 = *(ushort *)(lVar5 + 0x135);
  lVar6 = lVar5;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8();
    lVar5 = *(long *)(lVar3 + 0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
  }
  uVar1 = *(undefined4 *)(**(long **)(lVar6 + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar5 = func_0x00d58bd8();
  }
  uVar7 = il2cpp_codegen_get_instance_field_address
                    (auStack_98 + 0x20,
                     *(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(aiStack_48,uVar7,uVar1);
LAB_00e4813c:
  System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)auStack_70,
             _Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
  return aiStack_48[0];
}



// ===== GoldInfo.<>c$$.cctor  @ VA 0xE481CC (file offset 0xE441CC)
// il2cpp signature: void GoldInfo___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldInfo_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a274 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GoldInfo_<>c_TypeInfo);
    bRam000000000205a274 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_GoldInfo_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_GoldInfo_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== GoldInfo.<>c$$.ctor  @ VA 0xE48228 (file offset 0xE44228)
// il2cpp signature: void GoldInfo___c___ctor (GoldInfo___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldInfo_<>c___ctor(GoldInfo___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GoldInfo.<>c$$<get_GoldCount>b__12_0  @ VA 0xE48230 (file offset 0xE44230)
// il2cpp signature: int32_t GoldInfo___c___get_GoldCount_b__12_0 (GoldInfo___c_o* __this, System_Collections_Generic_KeyValuePair_int__int__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldInfo_<>c__<get_GoldCount>b__12_0
                  (GoldInfo___c_o *__this,System_Collections_Generic_KeyValuePair_int__int__o x,
                  MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_Collections_Generic_KeyValuePair_int__int__Fields SStack_28;
  int32_t iStack_14;
  
  SStack_28 = x.fields;
  if ((bRam000000000205a275 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__);
    bRam000000000205a275 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<int,_int>_get_Value__ + 0x20);
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&SStack_28,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&iStack_14,uVar5,uVar1);
  return iStack_14;
}


