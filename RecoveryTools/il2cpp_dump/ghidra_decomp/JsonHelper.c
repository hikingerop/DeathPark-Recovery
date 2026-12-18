// Ghidra 11.4.2 decompilation of IL2CPP class JsonHelper from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== JsonHelper$$get_DeviceId  @ VA 0xE496E8 (file offset 0xE456E8)
// il2cpp signature: System_String_o* JsonHelper__get_DeviceId (const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * JsonHelper__get_DeviceId(MethodInfo *method)

{
  System_String_o *pSVar1;
  
  pSVar1 = UnityEngine_SystemInfo__get_deviceUniqueIdentifier((MethodInfo *)0x0);
  return pSVar1;
}



// ===== JsonHelper$$get_PlatformTypeId  @ VA 0xE496F0 (file offset 0xE456F0)
// il2cpp signature: int32_t JsonHelper__get_PlatformTypeId (const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t JsonHelper__get_PlatformTypeId(MethodInfo *method)

{
  return 1;
}



// ===== JsonHelper$$GetPlayerInfo  @ VA 0xE496F8 (file offset 0xE456F8)
// il2cpp signature: System_String_o* JsonHelper__GetPlayerInfo (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * JsonHelper__GetPlayerInfo(MethodInfo *method)

{
  ulong uVar1;
  undefined4 uVar2;
  ushort uVar3;
  char cVar4;
  bool bVar5;
  int32_t iVar6;
  PlayerInfoModel_o *__this;
  PerkInfoModel_array *__this_00;
  SkinInfoModel_array *pSVar7;
  PerkInfoModel_o *__this_01;
  undefined8 uVar8;
  long lVar9;
  WeaponInfoModel_o *__this_02;
  SkinInfoModel_o *__this_03;
  System_String_o *pSVar10;
  PerkInfoModel_c *pPVar11;
  long lVar12;
  System_Collections_Generic_List_T__o *__this_04;
  System_Collections_Generic_List_T__o *__this_05;
  ulong uVar13;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_06;
  WeaponInfoModel_array *pWVar14;
  PerkInfoModel_array *pPVar15;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar16;
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined8 uStack_70;
  SkinInfoModel_Fields SStack_68;
  undefined4 uStack_64;
  
  if ((bRam000000000205a286 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ElementAt<KeyValuePair<PerkType,_int>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<WeaponInfo>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SkinType>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<WeaponInfo>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SkinType>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb028);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00a8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee01e0);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb150);
    il2cpp_codegen_initialize_runtime_metadata(&SkinInfoModel_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb320);
    il2cpp_codegen_initialize_runtime_metadata(&WeaponInfoModel_TypeInfo);
    bRam000000000205a286 = 1;
  }
  uStack_70 = 0;
  if (*(int *)((long)_DAT_01eddb00->m_Items + 0xc4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0d0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a0d0 = '\x01';
  }
  if (*(int *)((long)_DAT_01eddb00->m_Items + 0xc4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pPVar11 = _DAT_01eddb00->m_Items[0x13]->klass;
  __this_00 = _DAT_01eddb00;
  if (pPVar11 != (PerkInfoModel_c *)0x0) {
    __this_06 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)(pPVar11->_1).this_arg.data
    ;
    if (cRam000000000205a0d0 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
      cRam000000000205a0d0 = '\x01';
    }
    if (*(int *)((long)_DAT_01eddb00->m_Items + 0xc4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pPVar11 = _DAT_01eddb00->m_Items[0x13]->klass;
    __this_00 = _DAT_01eddb00;
    if (pPVar11 != (PerkInfoModel_c *)0x0) {
      __this_05 = *(System_Collections_Generic_List_T__o **)&(pPVar11->_1).this_arg.bits;
      if (*(int *)((long)_SettingsManager_TypeInfo->m_Items + 0xc4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)((long)_SettingsManager_TypeInfo->m_Items + 0xc4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pPVar11 = _SettingsManager_TypeInfo->m_Items[0x13]->klass;
      __this_00 = _SettingsManager_TypeInfo;
      if (pPVar11 != (PerkInfoModel_c *)0x0) {
        __this_04 = (System_Collections_Generic_List_T__o *)(pPVar11->_1).this_arg.data;
        __this = (PlayerInfoModel_o *)il2cpp_codegen_object_new(_DAT_01ee01e0);
        PlayerInfoModel___ctor(__this,(MethodInfo *)0x0);
        __this_00 = (PerkInfoModel_array *)
                    UnityEngine_SystemInfo__get_deviceUniqueIdentifier((MethodInfo *)0x0);
        cVar4 = cRam000000000205a0d0;
        if (__this != (PlayerInfoModel_o *)0x0) {
          (__this->fields).DeviceId = (System_String_o *)__this_00;
          (__this->fields).PlatformTypeId = 1;
          if (cVar4 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
            cRam000000000205a0d0 = '\x01';
          }
          if (*(int *)((long)_DAT_01eddb00->m_Items + 0xc4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_00 = _DAT_01eddb00;
          pPVar11 = _DAT_01eddb00->m_Items[0x13]->klass;
          if ((pPVar11 != (PerkInfoModel_c *)0x0) &&
             ((__this->fields).Coins = *(int32_t *)&(pPVar11->_1).name,
             __this_06 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
            iVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                              (__this_06,
                               _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__
                              );
            __this_00 = (PerkInfoModel_array *)il2cpp_codegen_array_new(_DAT_01edb028,iVar6);
            (__this->fields).Perks = __this_00;
            if (__this_05 != (System_Collections_Generic_List_T__o *)0x0) {
              __this_00 = (PerkInfoModel_array *)
                          il2cpp_codegen_array_new(_DAT_01edb320,(__this_05->fields)._size);
              (__this->fields).Weapons = (WeaponInfoModel_array *)__this_00;
              if (__this_04 != (System_Collections_Generic_List_T__o *)0x0) {
                pSVar7 = (SkinInfoModel_array *)
                         il2cpp_codegen_array_new(_DAT_01edb150,(__this_04->fields)._size);
                (__this->fields).Skins = pSVar7;
                iVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                                  (__this_06,
                                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__
                                  );
                if (0 < iVar6) {
                  uVar13 = 0;
                  do {
                    pPVar15 = (__this->fields).Perks;
                    __this_01 = (PerkInfoModel_o *)il2cpp_codegen_object_new(_DAT_01ee00a8);
                    PerkInfoModel___ctor(__this_01,(MethodInfo *)0x0);
                    UVar16 = System_Linq_Enumerable__ElementAt<__Il2CppFullySharedGenericType>
                                       ((System_Collections_Generic_IEnumerable_TSource__o *)
                                        __this_06,(int32_t)uVar13,(MethodInfo_F19DC0 *)&SStack_68);
                    lVar9 = _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__
                    ;
                    uStack_70 = CONCAT44(uStack_64,SStack_68.SkinTypeId);
                    lVar12 = *(long *)(
                                      _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__
                                      + 0x20);
                    auVar17._8_8_ = UVar16.monitor;
                    auVar17._0_8_ = lVar12;
                    uVar3 = *(ushort *)(lVar12 + 0x135);
                    if ((uVar3 & 1) == 0) {
                      auVar17 = func_0x00d58bd8(lVar12,UVar16.monitor);
                      lVar12 = *(long *)(lVar9 + 0x20);
                      uVar3 = *(ushort *)(lVar12 + 0x135);
                    }
                    uVar2 = *(undefined4 *)(**(long **)(auVar17._0_8_ + 0xc0) + 0xfc);
                    if ((uVar3 & 1) == 0) {
                      lVar12 = func_0x00d58bd8(lVar12,auVar17._8_8_);
                    }
                    uVar8 = il2cpp_codegen_get_instance_field_address
                                      (&uStack_70,
                                       *(undefined8 *)
                                        (*(long *)(*(long *)(lVar12 + 0xc0) + 8) + 0x80));
                    __this_00 = (PerkInfoModel_array *)func_0x01d1c5e0(&SStack_68,uVar8,uVar2);
                    if (__this_01 == (PerkInfoModel_o *)0x0) goto LAB_00e49f48;
                    (__this_01->fields).PerkTypeId = SStack_68.SkinTypeId;
                    UVar16 = System_Linq_Enumerable__ElementAt<__Il2CppFullySharedGenericType>
                                       ((System_Collections_Generic_IEnumerable_TSource__o *)
                                        __this_06,(int32_t)uVar13,(MethodInfo_F19DC0 *)&SStack_68);
                    lVar9 = 
                    _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__;
                    uStack_70 = CONCAT44(uStack_64,SStack_68.SkinTypeId);
                    lVar12 = *(long *)(
                                      _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__
                                      + 0x20);
                    auVar18._8_8_ = UVar16.monitor;
                    auVar18._0_8_ = lVar12;
                    uVar3 = *(ushort *)(lVar12 + 0x135);
                    if ((uVar3 & 1) == 0) {
                      auVar18 = func_0x00d58bd8(lVar12,UVar16.monitor);
                      lVar12 = *(long *)(lVar9 + 0x20);
                      uVar3 = *(ushort *)(lVar12 + 0x135);
                    }
                    uVar2 = *(undefined4 *)
                             (*(long *)(*(long *)(auVar18._0_8_ + 0xc0) + 0x10) + 0xfc);
                    if ((uVar3 & 1) == 0) {
                      lVar12 = func_0x00d58bd8(lVar12,auVar18._8_8_);
                    }
                    uVar8 = il2cpp_codegen_get_instance_field_address
                                      (&uStack_70,
                                       *(long *)(*(long *)(*(long *)(lVar12 + 0xc0) + 8) + 0x80) +
                                       0x20);
                    __this_00 = (PerkInfoModel_array *)func_0x01d1c5e0(&SStack_68,uVar8,uVar2);
                    (__this_01->fields).Level = SStack_68.SkinTypeId;
                    if (pPVar15 == (PerkInfoModel_array *)0x0) goto LAB_00e49f48;
                    lVar9 = il2cpp_codegen_isinst
                                      (__this_01,(((pPVar15->obj).klass)->_1).element_class);
                    if (lVar9 == 0) goto LAB_00e49f4c;
                    if ((uint)pPVar15->max_length <= uVar13) goto LAB_00e49f58;
                    uVar1 = uVar13 + 1;
                    pPVar15->m_Items[uVar13] = __this_01;
                    iVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                                      (__this_06,
                                       _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__
                                      );
                    uVar13 = uVar1;
                  } while ((long)uVar1 < (long)iVar6);
                }
                if (0 < (__this_05->fields)._size) {
                  uVar13 = 0;
                  do {
                    pWVar14 = (__this->fields).Weapons;
                    __this_02 = (WeaponInfoModel_o *)
                                il2cpp_codegen_object_new(_WeaponInfoModel_TypeInfo);
                    WeaponInfoModel___ctor(__this_02,(MethodInfo *)0x0);
                    UVar16 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                                       (__this_05,(int32_t)uVar13,(MethodInfo_10161CC *)&SStack_68);
                    __this_00 = (PerkInfoModel_array *)UVar16.klass;
                    if ((CONCAT44(uStack_64,SStack_68.SkinTypeId) == 0) ||
                       (__this_02 == (WeaponInfoModel_o *)0x0)) goto LAB_00e49f48;
                    (__this_02->fields).WeaponTypeId =
                         *(int32_t *)(CONCAT44(uStack_64,SStack_68.SkinTypeId) + 0x10);
                    UVar16 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                                       (__this_05,(int32_t)uVar13,(MethodInfo_10161CC *)&SStack_68);
                    __this_00 = (PerkInfoModel_array *)UVar16.klass;
                    if ((CONCAT44(uStack_64,SStack_68.SkinTypeId) == 0) ||
                       ((__this_02->fields).ShellsCount =
                             *(int32_t *)(CONCAT44(uStack_64,SStack_68.SkinTypeId) + 0x14),
                       pWVar14 == (WeaponInfoModel_array *)0x0)) goto LAB_00e49f48;
                    lVar9 = il2cpp_codegen_isinst
                                      (__this_02,(((pWVar14->obj).klass)->_1).element_class);
                    if (lVar9 == 0) goto LAB_00e49f4c;
                    if ((uint)pWVar14->max_length <= uVar13) goto LAB_00e49f58;
                    uVar1 = uVar13 + 1;
                    pWVar14->m_Items[uVar13] = __this_02;
                    uVar13 = uVar1;
                  } while ((long)uVar1 < (long)(__this_05->fields)._size);
                }
                if (0 < (__this_04->fields)._size) {
                  uVar13 = 0;
                  do {
                    pSVar7 = (__this->fields).Skins;
                    __this_03 = (SkinInfoModel_o *)
                                il2cpp_codegen_object_new(_SkinInfoModel_TypeInfo);
                    SkinInfoModel___ctor(__this_03,(MethodInfo *)0x0);
                    UVar16 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                                       (__this_04,(int32_t)uVar13,(MethodInfo_10161CC *)&SStack_68);
                    __this_00 = (PerkInfoModel_array *)UVar16.klass;
                    if ((__this_03 == (SkinInfoModel_o *)0x0) ||
                       ((__this_03->fields).SkinTypeId = SStack_68.SkinTypeId,
                       pSVar7 == (SkinInfoModel_array *)0x0)) goto LAB_00e49f48;
                    lVar9 = il2cpp_codegen_isinst
                                      (__this_03,(((pSVar7->obj).klass)->_1).element_class);
                    if (lVar9 == 0) {
LAB_00e49f4c:
                      uVar8 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
                      il2cpp_codegen_raise_exception(uVar8,0);
                    }
                    if ((uint)pSVar7->max_length <= uVar13) {
LAB_00e49f58:
                    /* WARNING: Subroutine does not return */
                      il2cpp_codegen_raise_index_out_of_range_exception();
                    }
                    uVar1 = uVar13 + 1;
                    pSVar7->m_Items[uVar13] = __this_03;
                    uVar13 = uVar1;
                  } while ((long)uVar1 < (long)(__this_04->fields)._size);
                }
                if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                if (cRam000000000205a2d4 == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                  cRam000000000205a2d4 = '\x01';
                }
                if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                __this_00 = (PerkInfoModel_array *)
                            **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                if (__this_00 != (PerkInfoModel_array *)0x0) {
                  bVar5 = SaveLoadManager__ExistsSaveFile
                                    ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                  if (bVar5) {
                    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    if (cRam000000000205a2d4 == '\0') {
                      il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                      cRam000000000205a2d4 = '\x01';
                    }
                    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    __this_00 = (PerkInfoModel_array *)
                                **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                    if (__this_00 == (PerkInfoModel_array *)0x0) goto LAB_00e49f48;
                    pSVar10 = SaveLoadManager__GetBase64SaveFile
                                        ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                    (__this->fields).Save = pSVar10;
                  }
                  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if (cRam000000000205a2d4 == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                    cRam000000000205a2d4 = '\x01';
                  }
                  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  __this_00 = (PerkInfoModel_array *)
                              **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                  if (__this_00 != (PerkInfoModel_array *)0x0) {
                    bVar5 = SaveLoadManager__ExistsGeneralProgressFile
                                      ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                    if (bVar5) {
                      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (cRam000000000205a2d4 == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                        cRam000000000205a2d4 = '\x01';
                      }
                      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      __this_00 = (PerkInfoModel_array *)
                                  **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                      if (__this_00 == (PerkInfoModel_array *)0x0) goto LAB_00e49f48;
                      pSVar10 = SaveLoadManager__GetBase64GeneralProgressFile
                                          ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                      (__this->fields).GeneralProgress = pSVar10;
                    }
                    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    if (cRam000000000205a2d4 == '\0') {
                      il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                      cRam000000000205a2d4 = '\x01';
                    }
                    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    __this_00 = (PerkInfoModel_array *)
                                **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                    if (__this_00 != (PerkInfoModel_array *)0x0) {
                      bVar5 = SaveLoadManager__ExistsSkinFile
                                        ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                      if (bVar5) {
                        if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        if (cRam000000000205a2d4 == '\0') {
                          il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
                          cRam000000000205a2d4 = '\x01';
                        }
                        if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        __this_00 = (PerkInfoModel_array *)
                                    **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
                        if (__this_00 == (PerkInfoModel_array *)0x0) goto LAB_00e49f48;
                        pSVar10 = SaveLoadManager__GetBase64SkinFile
                                            ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                        (__this->fields).SkinsSave = pSVar10;
                      }
                      pSVar10 = UnityEngine_JsonUtility__ToJson
                                          ((Il2CppObject *)__this,(MethodInfo *)0x0);
                      return pSVar10;
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e49f48:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== JsonHelper$$GetPlayerReview  @ VA 0xE49F5C (file offset 0xE45F5C)
// il2cpp signature: System_String_o* JsonHelper__GetPlayerReview (int32_t rating, System_String_o* review, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
JsonHelper__GetPlayerReview(int32_t rating,System_String_o *review,MethodInfo *method)

{
  PlayerReviewModel_o *__this;
  System_String_o *pSVar1;
  
  if ((bRam000000000205a287 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0218);
    bRam000000000205a287 = 1;
  }
  __this = (PlayerReviewModel_o *)il2cpp_codegen_object_new(_DAT_01ee0218);
  PlayerReviewModel___ctor(__this,(MethodInfo *)0x0);
  pSVar1 = UnityEngine_SystemInfo__get_deviceUniqueIdentifier((MethodInfo *)0x0);
  if (__this != (PlayerReviewModel_o *)0x0) {
    (__this->fields).DeviceId = pSVar1;
    (__this->fields).PlatformTypeId = 1;
    (__this->fields).Rating = rating;
    (__this->fields).Review = review;
    pSVar1 = UnityEngine_JsonUtility__ToJson((Il2CppObject *)__this,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== JsonHelper$$GetPlayerProduct  @ VA 0xE49FE4 (file offset 0xE45FE4)
// il2cpp signature: System_String_o* JsonHelper__GetPlayerProduct (int32_t productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * JsonHelper__GetPlayerProduct(int32_t productId,MethodInfo *method)

{
  PlayerProductModel_o *__this;
  System_String_o *pSVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a288 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0200);
    bRam000000000205a288 = 1;
    method = extraout_x1;
  }
  __this = (PlayerProductModel_o *)il2cpp_codegen_object_new(_DAT_01ee0200,method);
  PlayerProductModel___ctor(__this,(MethodInfo *)0x0);
  pSVar1 = UnityEngine_SystemInfo__get_deviceUniqueIdentifier((MethodInfo *)0x0);
  if (__this != (PlayerProductModel_o *)0x0) {
    (__this->fields).DeviceId = pSVar1;
    (__this->fields).PlatformTypeId = 1;
    (__this->fields).ProductTypeId = productId;
    pSVar1 = UnityEngine_JsonUtility__ToJson((Il2CppObject *)__this,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== JsonHelper$$GetResponse<__Il2CppFullySharedGenericType>  @ VA 0xF2FE54 (file offset 0xF2BE54)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o JsonHelper__GetResponse___Il2CppFullySharedGenericType_ (System_String_o* messageJson, const MethodInfo_F2FE54* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
JsonHelper__GetResponse<__Il2CppFullySharedGenericType>
          (System_String_o *messageJson,MethodInfo_F2FE54 *method)

{
  long lVar1;
  long in_x2;
  long lVar2;
  ulong uVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  long lStack_48;
  
  lVar1 = tpidr_el0;
  lStack_48 = *(long *)(lVar1 + 0x28);
  lVar2 = *(long *)(in_x2 + 0x38);
  if (lVar2 == 0) {
    func_0x00d58c34();
    lVar2 = *(long *)(in_x2 + 0x38);
  }
  uVar3 = (ulong)*(uint *)(*(long *)(lVar2 + 8) + 0xfc);
  UnityEngine_JsonUtility__FromJson<__Il2CppFullySharedGenericType>
            (messageJson,
             (MethodInfo_F305AC *)(&stack0xffffffffffffffb0 + -(uVar3 + 0xf & 0x1fffffff0)));
  UVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
          func_0x01d1c5e0(method,(MethodInfo_F305AC *)
                                 (&stack0xffffffffffffffb0 + -(uVar3 + 0xf & 0x1fffffff0)),uVar3);
  if (*(long *)(lVar1 + 0x28) == lStack_48) {
    return UVar4;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


