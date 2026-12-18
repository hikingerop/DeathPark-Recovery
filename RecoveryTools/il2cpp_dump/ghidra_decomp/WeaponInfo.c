// Ghidra 11.4.2 decompilation of IL2CPP class WeaponInfo from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WeaponInfo$$.ctor  @ VA 0xE448E8 (file offset 0xE408E8)
// il2cpp signature: void WeaponInfo___ctor (WeaponInfo_o* __this, int32_t weaponType, int32_t shellsCount, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponInfo___ctor(WeaponInfo_o *__this,int32_t weaponType,int32_t shellsCount,
                      MethodInfo *method)

{
  System_Collections_Generic_Dictionary_WeaponParam__int__o *__this_00;
  
  if ((bRam000000000205a266 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6dc0);
    bRam000000000205a266 = 1;
  }
  __this_00 = (System_Collections_Generic_Dictionary_WeaponParam__int__o *)
              il2cpp_codegen_object_new(_DAT_01ed6dc0);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>__ctor__);
  (__this->fields)._Parameters_k__BackingField = __this_00;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._WeaponType_k__BackingField = weaponType;
  (__this->fields)._ShellsCount_k__BackingField = shellsCount;
  return;
}



// ===== WeaponInfo$$AddParameter  @ VA 0xE4497C (file offset 0xE4097C)
// il2cpp signature: void WeaponInfo__AddParameter (WeaponInfo_o* __this, int32_t param, int32_t value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponInfo__AddParameter(WeaponInfo_o *__this,int32_t param,int32_t value,MethodInfo *method)

{
  System_Collections_Generic_Dictionary_WeaponParam__int__o *__this_00;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  int32_t iStack_28;
  int32_t iStack_24;
  
  if ((bRam000000000205a267 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_Add__);
    bRam000000000205a267 = 1;
  }
  __this_00 = (__this->fields)._Parameters_k__BackingField;
  if (__this_00 != (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0) {
    key.monitor = &iStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
    value_00.monitor = in_x4;
    value_00.klass = _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_Add__;
    iStack_28 = value;
    iStack_24 = param;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,value_00,in_x5
              );
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponInfo$$get_WeaponType  @ VA 0xE46AA4 (file offset 0xE42AA4)
// il2cpp signature: int32_t WeaponInfo__get_WeaponType (WeaponInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t WeaponInfo__get_WeaponType(WeaponInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._WeaponType_k__BackingField;
}



// ===== WeaponInfo$$set_WeaponType  @ VA 0xE46AAC (file offset 0xE42AAC)
// il2cpp signature: void WeaponInfo__set_WeaponType (WeaponInfo_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponInfo__set_WeaponType(WeaponInfo_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._WeaponType_k__BackingField = value;
  return;
}



// ===== WeaponInfo$$get_ShellsCount  @ VA 0xE46AB4 (file offset 0xE42AB4)
// il2cpp signature: int32_t WeaponInfo__get_ShellsCount (WeaponInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t WeaponInfo__get_ShellsCount(WeaponInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._ShellsCount_k__BackingField;
}



// ===== WeaponInfo$$set_ShellsCount  @ VA 0xE46ABC (file offset 0xE42ABC)
// il2cpp signature: void WeaponInfo__set_ShellsCount (WeaponInfo_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponInfo__set_ShellsCount(WeaponInfo_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._ShellsCount_k__BackingField = value;
  return;
}



// ===== WeaponInfo$$get_Parameters  @ VA 0xE46AC4 (file offset 0xE42AC4)
// il2cpp signature: System_Collections_Generic_Dictionary_WeaponParam__int__o* WeaponInfo__get_Parameters (WeaponInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_WeaponParam__int__o *
WeaponInfo__get_Parameters(WeaponInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._Parameters_k__BackingField;
}



// ===== WeaponInfo$$ParametersIsEqual  @ VA 0xE46ACC (file offset 0xE42ACC)
// il2cpp signature: bool WeaponInfo__ParametersIsEqual (WeaponInfo_o* __this, System_Collections_Generic_Dictionary_WeaponParam__int__o* parameters, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool WeaponInfo__ParametersIsEqual
               (WeaponInfo_o *__this,
               System_Collections_Generic_Dictionary_WeaponParam__int__o *parameters,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  int iVar4;
  bool bVar5;
  int32_t iVar7;
  bool bVar6;
  int32_t iVar8;
  System_Collections_Generic_Dictionary_WeaponParam__int__o *pSVar9;
  long lVar10;
  long lVar11;
  undefined8 uVar12;
  MethodInfo_FC7D64 *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  undefined1 auVar14 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  undefined1 auStack_b8 [40];
  undefined1 auStack_90 [8];
  Il2CppType **ppIStack_88;
  Il2CppRGCTXData *pIStack_80;
  _union_89953 _Stack_78;
  int iStack_68;
  undefined4 uStack_64;
  int iStack_54;
  
  if ((bRam000000000205a268 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_Dispose__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_MoveNext__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_get_Current__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Value__);
    bRam000000000205a268 = 1;
  }
  pSVar9 = (__this->fields)._Parameters_k__BackingField;
  auStack_b8._32_8_ = (System_Collections_Generic_Dictionary_TKey__TValue__c *)0x0;
  ppIStack_88 = (Il2CppType **)0x0;
  auStack_90 = (undefined1  [8])0x0;
  _Stack_78.genericMethod = (void *)0x0;
  pIStack_80 = (Il2CppRGCTXData *)0x0;
  if (pSVar9 != (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0) {
    iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar9,
                       _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Count__);
    if (iVar7 == 0) {
      if (parameters == (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0)
      goto LAB_00e46e68;
      iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                        ((System_Collections_Generic_Dictionary_TKey__TValue__o *)parameters,
                         _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Count__
                        );
      if (iVar7 == 0) {
        return true;
      }
    }
    pSVar9 = (__this->fields)._Parameters_k__BackingField;
    if ((pSVar9 != (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0) &&
       (iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                          ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar9,
                           _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Count__
                          ),
       parameters != (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0)) {
      iVar8 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                        ((System_Collections_Generic_Dictionary_TKey__TValue__o *)parameters,
                         _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Count__
                        );
      if (iVar7 == iVar8) {
        pSVar9 = (__this->fields)._Parameters_k__BackingField;
        if (pSVar9 == (System_Collections_Generic_Dictionary_WeaponParam__int__o *)0x0)
        goto LAB_00e46e68;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
                  ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                   &Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_GetEnumerator__,
                   (System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar9,
                   (MethodInfo_FC93D0 *)auStack_b8);
        ppIStack_88 = (Il2CppType **)auStack_b8._8_8_;
        auStack_90 = (undefined1  [8])auStack_b8._0_8_;
        _Stack_78 = (_union_89953)auStack_b8._24_8_;
        pIStack_80 = (Il2CppRGCTXData *)auStack_b8._16_8_;
        auStack_b8._8_8_ = auStack_90;
        auStack_b8._0_8_ = (Il2CppMethodPointer)0x0;
        do {
          bVar5 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                             auStack_90,
                             _Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_MoveNext__
                            );
          lVar3 = 
          _Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_get_Current__;
          if (!bVar5) break;
          lVar10 = *(long *)(
                            _Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_get_Current__
                            + 0x20);
          uVar2 = *(ushort *)(lVar10 + 0x135);
          lVar11 = lVar10;
          if ((uVar2 & 1) == 0) {
            lVar11 = func_0x00d58bd8();
            lVar10 = *(long *)(lVar3 + 0x20);
            uVar2 = *(ushort *)(lVar10 + 0x135);
          }
          uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar11 + 0xc0) + 0x10) + 0xfc);
          if ((uVar2 & 1) == 0) {
            lVar10 = func_0x00d58bd8();
          }
          uVar12 = il2cpp_codegen_get_instance_field_address
                             (auStack_90,
                              *(long *)(*(long *)(*(long *)(lVar10 + 0xc0) + 8) + 0x80) + 0x60);
          func_0x01d1c5e0(&stack0xffffffffffffff98,uVar12,uVar1);
          lVar3 = _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Key__;
          auStack_b8._32_8_ = CONCAT44(uStack_64,iStack_68);
          lVar10 = *(long *)(
                            _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Key__
                            + 0x20);
          uVar2 = *(ushort *)(lVar10 + 0x135);
          lVar11 = lVar10;
          if ((uVar2 & 1) == 0) {
            lVar11 = func_0x00d58bd8();
            lVar10 = *(long *)(lVar3 + 0x20);
            uVar2 = *(ushort *)(lVar10 + 0x135);
          }
          uVar1 = *(undefined4 *)(**(long **)(lVar11 + 0xc0) + 0xfc);
          if ((uVar2 & 1) == 0) {
            lVar10 = func_0x00d58bd8();
          }
          uVar12 = il2cpp_codegen_get_instance_field_address
                             (auStack_b8 + 0x20,
                              *(undefined8 *)(*(long *)(*(long *)(lVar10 + 0xc0) + 8) + 0x80));
          func_0x01d1c5e0(&stack0xffffffffffffff98,uVar12,uVar1);
          UVar13.monitor =
               _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_ContainsKey__;
          UVar13.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                         &stack0xffffffffffffff98;
          bVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)parameters,
                             UVar13,(MethodInfo_FC8ACC *)in_x3);
          lVar3 = _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Key__;
          if (!bVar6) break;
          lVar10 = *(long *)(
                            _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Key__
                            + 0x20);
          uVar2 = *(ushort *)(lVar10 + 0x135);
          lVar11 = lVar10;
          if ((uVar2 & 1) == 0) {
            lVar11 = func_0x00d58bd8();
            lVar10 = *(long *)(lVar3 + 0x20);
            uVar2 = *(ushort *)(lVar10 + 0x135);
          }
          uVar1 = *(undefined4 *)(**(long **)(lVar11 + 0xc0) + 0xfc);
          if ((uVar2 & 1) == 0) {
            lVar10 = func_0x00d58bd8();
          }
          uVar12 = il2cpp_codegen_get_instance_field_address
                             (auStack_b8 + 0x20,
                              *(undefined8 *)(*(long *)(*(long *)(lVar10 + 0xc0) + 8) + 0x80));
          func_0x01d1c5e0(&stack0xffffffffffffff98,uVar12,uVar1);
          key.monitor = &stack0xffffffffffffffac;
          key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      &stack0xffffffffffffff98;
          in_x3 = _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Item__;
          UVar13 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                             ((System_Collections_Generic_Dictionary_TKey__TValue__o *)parameters,
                              key,
                              _Method_System_Collections_Generic_Dictionary<WeaponParam,_int>_get_Item__
                             );
          iVar4 = iStack_54;
          lVar3 = _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Value__;
          lVar11 = *(long *)(
                            _Method_System_Collections_Generic_KeyValuePair<WeaponParam,_int>_get_Value__
                            + 0x20);
          auVar14._8_8_ = UVar13.monitor;
          auVar14._0_8_ = lVar11;
          uVar2 = *(ushort *)(lVar11 + 0x135);
          if ((uVar2 & 1) == 0) {
            auVar14 = func_0x00d58bd8(lVar11,UVar13.monitor);
            lVar11 = *(long *)(lVar3 + 0x20);
            uVar2 = *(ushort *)(lVar11 + 0x135);
          }
          uVar1 = *(undefined4 *)(*(long *)(*(long *)(auVar14._0_8_ + 0xc0) + 0x10) + 0xfc);
          if ((uVar2 & 1) == 0) {
            lVar11 = func_0x00d58bd8(lVar11,auVar14._8_8_);
          }
          uVar12 = il2cpp_codegen_get_instance_field_address
                             (auStack_b8 + 0x20,
                              *(long *)(*(long *)(*(long *)(lVar11 + 0xc0) + 8) + 0x80) + 0x20);
          func_0x01d1c5e0(&stack0xffffffffffffff98,uVar12,uVar1);
        } while (iVar4 == iStack_68);
        bVar5 = !bVar5;
        System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
                  ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)auStack_90,
                   _Method_System_Collections_Generic_Dictionary_Enumerator<WeaponParam,_int>_Dispose__
                  );
      }
      else {
        bVar5 = false;
      }
      return bVar5;
    }
  }
LAB_00e46e68:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


