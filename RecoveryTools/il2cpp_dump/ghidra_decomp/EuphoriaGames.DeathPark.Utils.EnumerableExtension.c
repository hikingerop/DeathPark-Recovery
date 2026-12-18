// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.EnumerableExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$.cctor  @ VA 0xEB09E4 (file offset 0xEAC9E4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension___cctor(MethodInfo *method)

{
  System_Random_o *__this;
  
  if ((bRam000000000205a6e5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee07a8);
    bRam000000000205a6e5 = 1;
  }
  __this = (System_Random_o *)il2cpp_codegen_object_new(_DAT_01ee07a8);
  System_Random___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DAT_01edd490 + 0xb8) = __this;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$AddAll<__Il2CppFullySharedGenericType>  @ VA 0xF203DC (file offset 0xF1C3DC)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension__AddAll___Il2CppFullySharedGenericType_ (System_Collections_Generic_IList_T__o* list, System_Collections_Generic_IEnumerable_T__o* source, const MethodInfo_F203DC* method);

/* WARNING: Removing unreachable block (ram,0x00f207b0) */
/* WARNING: Removing unreachable block (ram,0x00f207c0) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension__AddAll<__Il2CppFullySharedGenericType>
                  (System_Collections_Generic_IList_T__o *list,
                  System_Collections_Generic_IEnumerable_T__o *source,MethodInfo_F203DC *method)

{
  ushort uVar1;
  ushort uVar2;
  long lVar3;
  long **pplVar4;
  VirtualInvokeData *pVVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  Il2CppClass *pIVar8;
  MethodInfo *pMVar9;
  MethodInfo_F203DC_RGCTXs *pMVar10;
  System_Collections_Generic_IEnumerable_T__c *pSVar11;
  long lVar12;
  System_Collections_Generic_IList_T__c *pSVar13;
  ulong uVar14;
  int *piVar15;
  int32_t *piVar16;
  int iVar17;
  ulong uVar18;
  undefined8 *puVar19;
  long ***appplStack_90 [3];
  long **pplStack_78;
  long **pplStack_70;
  long lStack_68;
  
  lVar3 = tpidr_el0;
  lStack_68 = *(long *)(lVar3 + 0x28);
  pMVar10 = method->rgctx_data;
  if (pMVar10 == (MethodInfo_F203DC_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar10 = method->rgctx_data;
    if (pMVar10 == (MethodInfo_F203DC_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar10 = method->rgctx_data;
    }
  }
  uVar18 = (ulong)(pMVar10->_4_T->_2).actualSize;
  uVar14 = uVar18 + 0xf & 0x1fffffff0;
  puVar7 = (undefined8 *)((long)appplStack_90 - uVar14);
  puVar19 = (undefined8 *)((long)puVar7 - uVar14);
  pplStack_78 = (long **)0x0;
  if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    if (*(long *)(lVar3 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar8 = pMVar10->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
      pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
    }
    pSVar11 = source->klass;
    uVar1._0_1_ = (pSVar11->_2).rank;
    uVar1._1_1_ = (pSVar11->_2).minimumAlignment;
    uVar14 = (ulong)uVar1;
    if (uVar14 != 0) {
      piVar16 = &((pSVar11->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2))->interfaceType == pIVar8) {
          pVVar5 = pSVar11->vtable + *piVar16;
          goto LAB_00f204dc;
        }
        uVar14 = uVar14 - 1;
        piVar16 = piVar16 + 4;
      } while (uVar14 != 0);
    }
    pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar8,0);
LAB_00f204dc:
    pplStack_78 = (long **)(*pVVar5->methodPtr)(source,pVVar5->method);
    appplStack_90[2] = (long ***)(appplStack_90 + 3);
    appplStack_90[1] = (long ***)0x0;
    if (pplStack_78 != (long **)0x0) {
      iVar17 = 0;
      do {
        pplVar4 = pplStack_78;
        lVar12 = (long)*pplStack_78;
        uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
        if (uVar14 != 0) {
          piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
          do {
            if (*(long *)(piVar15 + -2) == _DAT_01ede2e0) {
              puVar6 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
              goto LAB_00f20554;
            }
            uVar14 = uVar14 - 1;
            piVar15 = piVar15 + 4;
          } while (uVar14 != 0);
        }
        puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede2e0,0)
        ;
LAB_00f20554:
        uVar14 = (*(code *)*puVar6)(pplVar4,puVar6[1]);
        pplVar4 = pplStack_78;
        if ((uVar14 & 1) == 0) {
          if (pplStack_78 == (long **)0x0) goto LAB_00f20734;
          lVar12 = (long)*pplStack_78;
          uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
          if (uVar14 == 0) goto LAB_00f2070c;
          piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
          goto LAB_00f206f4;
        }
        if (pplStack_78 == (long **)0x0) {
          if (*(long *)(lVar3 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f20830;
        }
        pIVar8 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
        if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
          pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
        }
        lVar12 = (long)*pplVar4;
        uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
        if (uVar14 != 0) {
          piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar15 + -2) == pIVar8) {
              lVar12 = lVar12 + (long)*piVar15 * 0x10 + 0x138;
              goto LAB_00f205d4;
            }
            uVar14 = uVar14 - 1;
            piVar15 = piVar15 + 4;
          } while (uVar14 != 0);
        }
        lVar12 = il2cpp_codegen_get_interface_invoke_data(pplVar4,pIVar8,0);
LAB_00f205d4:
        lVar12 = *(long *)(lVar12 + 8);
        pplStack_70 = (long **)puVar7;
        (**(code **)(lVar12 + 0x10))
                  (*(undefined8 *)(lVar12 + 8),lVar12,pplVar4,appplStack_90 + 4,puVar7);
        func_0x01d1c5e0(puVar19,puVar7,uVar18);
        if (list == (System_Collections_Generic_IList_T__o *)0x0) {
          if (*(long *)(lVar3 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f20830;
        }
        pMVar10 = method->rgctx_data;
        pIVar8 = pMVar10->_6_System_Collections_Generic_ICollection_T_;
        if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
          pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
          pMVar10 = method->rgctx_data;
        }
        puVar6 = puVar19;
        if (-1 < (int)(pMVar10->_4_T->_1).byval_arg.bits) {
          puVar6 = (undefined8 *)*puVar19;
        }
        pSVar13 = list->klass;
        uVar2._0_1_ = (pSVar13->_2).rank;
        uVar2._1_1_ = (pSVar13->_2).minimumAlignment;
        uVar14 = (ulong)uVar2;
        if (uVar14 != 0) {
          piVar16 = &((pSVar13->_1).interfaceOffsets)->offset;
          do {
            if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2))->interfaceType == pIVar8) {
              pVVar5 = pSVar13->vtable + (*piVar16 + 2);
              goto LAB_00f20688;
            }
            uVar14 = uVar14 - 1;
            piVar16 = piVar16 + 4;
          } while (uVar14 != 0);
        }
        pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,pIVar8,2);
LAB_00f20688:
        pMVar9 = pVVar5->method;
        pplStack_70 = (long **)puVar6;
        (*pMVar9->invoker_method)(pMVar9->virtualMethodPointer,pMVar9,list,appplStack_90 + 4,puVar6)
        ;
        iVar17 = iVar17 + 1;
      } while (pplStack_78 != (long **)0x0);
    }
    if (*(long *)(lVar3 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  goto LAB_00f20830;
  while( true ) {
    uVar14 = uVar14 - 1;
    piVar15 = piVar15 + 4;
    if (uVar14 == 0) break;
LAB_00f206f4:
    if (*(long *)(piVar15 + -2) == _DAT_01ede240) {
      puVar7 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
      goto LAB_00f20728;
    }
  }
LAB_00f2070c:
  puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede240,0);
LAB_00f20728:
  (*(code *)*puVar7)(pplVar4,puVar7[1]);
LAB_00f20734:
  if (*(long *)(lVar3 + 0x28) == lStack_68) {
    return iVar17;
  }
LAB_00f20830:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$AddRange<__Il2CppFullySharedGenericType>  @ VA 0xF20838 (file offset 0xF1C838)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__AddRange___Il2CppFullySharedGenericType_ (System_Collections_Generic_ICollection_T__o* target, System_Collections_Generic_IEnumerable_T__o* source, const MethodInfo_F20838* method);

/* WARNING: Removing unreachable block (ram,0x00f20bf0) */
/* WARNING: Removing unreachable block (ram,0x00f20c00) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension__AddRange<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_ICollection_T__o *target,
               System_Collections_Generic_IEnumerable_T__o *source,MethodInfo_F20838 *method)

{
  ushort uVar1;
  ushort uVar2;
  long lVar3;
  VirtualInvokeData *pVVar4;
  long **pplVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  Il2CppClass *pIVar8;
  MethodInfo *pMVar9;
  MethodInfo_F20838_RGCTXs *pMVar10;
  System_Collections_Generic_IEnumerable_T__c *pSVar11;
  long lVar12;
  System_Collections_Generic_ICollection_T__c *pSVar13;
  ulong uVar14;
  int *piVar15;
  int32_t *piVar16;
  ulong uVar17;
  undefined8 *puVar18;
  long ***appplStack_80 [3];
  long **pplStack_68;
  long **pplStack_60;
  long lStack_58;
  
  lVar3 = tpidr_el0;
  lStack_58 = *(long *)(lVar3 + 0x28);
  pMVar10 = method->rgctx_data;
  if (pMVar10 == (MethodInfo_F20838_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar10 = method->rgctx_data;
    if (pMVar10 == (MethodInfo_F20838_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar10 = method->rgctx_data;
    }
  }
  uVar17 = (ulong)(pMVar10->_4_T->_2).actualSize;
  uVar14 = uVar17 + 0xf & 0x1fffffff0;
  puVar7 = (undefined8 *)((long)appplStack_80 - uVar14);
  puVar18 = (undefined8 *)((long)puVar7 - uVar14);
  pplStack_68 = (long **)0x0;
  if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar8 = pMVar10->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
      pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
    }
    pSVar11 = source->klass;
    uVar1._0_1_ = (pSVar11->_2).rank;
    uVar1._1_1_ = (pSVar11->_2).minimumAlignment;
    uVar14 = (ulong)uVar1;
    if (uVar14 != 0) {
      piVar16 = &((pSVar11->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2))->interfaceType == pIVar8) {
          pVVar4 = pSVar11->vtable + *piVar16;
          goto LAB_00f20934;
        }
        uVar14 = uVar14 - 1;
        piVar16 = piVar16 + 4;
      } while (uVar14 != 0);
    }
    pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar8,0);
LAB_00f20934:
    pplVar5 = (long **)(*pVVar4->methodPtr)(source,pVVar4->method);
    appplStack_80[2] = (long ***)(appplStack_80 + 3);
    appplStack_80[1] = (long ***)0x0;
    while (pplStack_68 = pplVar5, pplVar5 != (long **)0x0) {
      lVar12 = (long)*pplVar5;
      uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
      if (uVar14 != 0) {
        piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
        do {
          if (*(long *)(piVar15 + -2) == _DAT_01ede2e0) {
            puVar6 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
            goto LAB_00f209a8;
          }
          uVar14 = uVar14 - 1;
          piVar15 = piVar15 + 4;
        } while (uVar14 != 0);
      }
      puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplVar5,_DAT_01ede2e0,0);
LAB_00f209a8:
      uVar14 = (*(code *)*puVar6)(pplVar5,puVar6[1]);
      pplVar5 = pplStack_68;
      if ((uVar14 & 1) == 0) {
        if (pplStack_68 == (long **)0x0) goto LAB_00f20b84;
        lVar12 = (long)*pplStack_68;
        uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
        if (uVar14 == 0) goto LAB_00f20b5c;
        piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
        goto LAB_00f20b44;
      }
      if (pplStack_68 == (long **)0x0) {
        if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f20c68;
      }
      pIVar8 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
      if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
        pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
      }
      lVar12 = (long)*pplVar5;
      uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
      if (uVar14 != 0) {
        piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar15 + -2) == pIVar8) {
            lVar12 = lVar12 + (long)*piVar15 * 0x10 + 0x138;
            goto LAB_00f20a28;
          }
          uVar14 = uVar14 - 1;
          piVar15 = piVar15 + 4;
        } while (uVar14 != 0);
      }
      lVar12 = il2cpp_codegen_get_interface_invoke_data(pplVar5,pIVar8,0);
LAB_00f20a28:
      lVar12 = *(long *)(lVar12 + 8);
      pplStack_60 = (long **)puVar7;
      (**(code **)(lVar12 + 0x10))
                (*(undefined8 *)(lVar12 + 8),lVar12,pplVar5,appplStack_80 + 4,puVar7);
      func_0x01d1c5e0(puVar18,puVar7,uVar17);
      if (target == (System_Collections_Generic_ICollection_T__o *)0x0) {
        if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f20c68;
      }
      pMVar10 = method->rgctx_data;
      pIVar8 = pMVar10->_5_System_Collections_Generic_ICollection_T_;
      if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
        pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
        pMVar10 = method->rgctx_data;
      }
      puVar6 = puVar18;
      if (-1 < (int)(pMVar10->_4_T->_1).byval_arg.bits) {
        puVar6 = (undefined8 *)*puVar18;
      }
      pSVar13 = target->klass;
      uVar2._0_1_ = (pSVar13->_2).rank;
      uVar2._1_1_ = (pSVar13->_2).minimumAlignment;
      uVar14 = (ulong)uVar2;
      if (uVar14 != 0) {
        piVar16 = &((pSVar13->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2))->interfaceType == pIVar8) {
            pVVar4 = pSVar13->vtable + (*piVar16 + 2);
            goto LAB_00f20adc;
          }
          uVar14 = uVar14 - 1;
          piVar16 = piVar16 + 4;
        } while (uVar14 != 0);
      }
      pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(target,pIVar8,2);
LAB_00f20adc:
      pMVar9 = pVVar4->method;
      pplStack_60 = (long **)puVar6;
      (*pMVar9->invoker_method)(pMVar9->virtualMethodPointer,pMVar9,target,appplStack_80 + 4,puVar6)
      ;
      pplVar5 = pplStack_68;
    }
    if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  goto LAB_00f20c68;
  while( true ) {
    uVar14 = uVar14 - 1;
    piVar15 = piVar15 + 4;
    if (uVar14 == 0) break;
LAB_00f20b44:
    if (*(long *)(piVar15 + -2) == _DAT_01ede240) {
      puVar7 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
      goto LAB_00f20b78;
    }
  }
LAB_00f20b5c:
  puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_68,_DAT_01ede240,0);
LAB_00f20b78:
  (*(code *)*puVar7)(pplVar5,puVar7[1]);
LAB_00f20b84:
  if (*(long *)(lVar3 + 0x28) == lStack_58) {
    return;
  }
LAB_00f20c68:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$BuildString<__Il2CppFullySharedGenericType>  @ VA 0xF20C70 (file offset 0xF1CC70)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__BuildString___Il2CppFullySharedGenericType_ (System_Collections_Generic_IDictionary_string__T__o* dictionary, const MethodInfo_F20C70* method);

/* WARNING: Removing unreachable block (ram,0x00f21254) */
/* WARNING: Removing unreachable block (ram,0x00f21268) */
/* WARNING: Removing unreachable block (ram,0x00f21178) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__BuildString<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IDictionary_string__T__o *dictionary,MethodInfo_F20C70 *method
          )

{
  uint32_t uVar1;
  undefined4 uVar2;
  ushort uVar3;
  long *plVar4;
  long lVar5;
  System_Text_StringBuilder_o *__this;
  VirtualInvokeData *pVVar6;
  undefined8 *puVar7;
  Il2CppClass *pIVar8;
  undefined8 uVar9;
  void *pvVar10;
  void *pvVar11;
  System_Text_StringBuilder_o *pSVar12;
  Il2CppClass *pIVar13;
  uint uVar14;
  MethodInfo_F20C70_RGCTXs *pMVar15;
  System_Collections_Generic_IDictionary_string__T__c *pSVar16;
  long lVar17;
  ulong uVar18;
  int32_t *piVar19;
  int *piVar20;
  ulong uVar21;
  ulong uVar22;
  MethodInfo *pMVar23;
  System_String_o *value;
  long lVar24;
  System_String_o *pSVar25;
  long lVar26;
  long lVar27;
  System_String_o SStack_a0;
  undefined8 uStack_88;
  long **pplStack_80;
  long *plStack_78;
  System_String_o *pSStack_70;
  long lStack_68;
  
  SStack_a0.klass = (System_String_c *)tpidr_el0;
  lStack_68 = *(long *)&((SStack_a0.klass)->_1).byval_arg.bits;
  pMVar15 = method->rgctx_data;
  if (pMVar15 == (MethodInfo_F20C70_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1541);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13877);
    pMVar15 = method->rgctx_data;
    if (pMVar15 == (MethodInfo_F20C70_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar15 = method->rgctx_data;
    }
  }
  uVar14 = (pMVar15->_8_T->_2).actualSize;
  uVar22 = (ulong)uVar14;
  SStack_a0.fields._4_4_ = 0;
  SStack_a0.fields._stringLength =
       (pMVar15->_5_System_Collections_Generic_KeyValuePair_string__T_->_2).actualSize;
  if ((*(ushort *)&(pMVar15->_8_T->_2).field_0x6d & 1) == 0) {
    lVar5 = func_0x00d58bd8();
    uVar14 = *(uint *)(lVar5 + 0xfc);
  }
  SStack_a0.monitor = (void *)((long)&SStack_a0 - ((ulong)(uVar14 + 0x10) + 0xf & 0x1fffffff0));
  uVar21 = uVar22 + 0xf & 0x1fffffff0;
  lVar5 = (long)SStack_a0.monitor - uVar21;
  lVar24 = lVar5 - uVar21;
  uVar18 = (long)SStack_a0.fields + 0xfU & 0x1fffffff0;
  pSVar25 = (System_String_o *)(lVar24 - uVar18);
  plStack_78 = (long *)0x0;
  lVar26 = (long)pSVar25 - uVar18;
  func_0x01d1c6c0(lVar26,0);
  lVar27 = lVar26 - uVar21;
  func_0x01d1c6c0(lVar27,0,uVar22);
  __this = (System_Text_StringBuilder_o *)
           il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
  System_Text_StringBuilder___ctor(__this,(MethodInfo *)0x0);
  if (dictionary != (System_Collections_Generic_IDictionary_string__T__o *)0x0) {
    pIVar13 = method->rgctx_data->_1_System_Collections_Generic_IEnumerable_KeyValuePair_string__T__
    ;
    if ((*(ushort *)&(pIVar13->_2).field_0x6d & 1) == 0) {
      pIVar13 = (Il2CppClass *)func_0x00d58bd8(pIVar13);
    }
    pSVar16 = dictionary->klass;
    uVar3._0_1_ = (pSVar16->_2).rank;
    uVar3._1_1_ = (pSVar16->_2).minimumAlignment;
    uVar18 = (ulong)uVar3;
    if (uVar18 != 0) {
      piVar19 = &((pSVar16->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2))->interfaceType == pIVar13) {
          pVVar6 = pSVar16->vtable + *piVar19;
          goto LAB_00f20e40;
        }
        uVar18 = uVar18 - 1;
        piVar19 = piVar19 + 4;
      } while (uVar18 != 0);
    }
    pVVar6 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(dictionary,pIVar13,0);
LAB_00f20e40:
    plStack_78 = (long *)(*pVVar6->methodPtr)(dictionary,pVVar6->method);
    pplStack_80 = &plStack_78;
    uStack_88 = 0;
    while (plVar4 = plStack_78, plStack_78 != (long *)0x0) {
      lVar17 = *plStack_78;
      uVar18 = (ulong)*(ushort *)(lVar17 + 0x12e);
      if (uVar18 != 0) {
        piVar20 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
        do {
          if (*(long *)(piVar20 + -2) == _DAT_01ede2e0) {
            puVar7 = (undefined8 *)(lVar17 + (long)*piVar20 * 0x10 + 0x138);
            goto LAB_00f20eb4;
          }
          uVar18 = uVar18 - 1;
          piVar20 = piVar20 + 4;
        } while (uVar18 != 0);
      }
      puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plStack_78,_DAT_01ede2e0,0);
LAB_00f20eb4:
      uVar18 = (*(code *)*puVar7)(plVar4,puVar7[1]);
      plVar4 = plStack_78;
      if ((uVar18 & 1) == 0) {
        if (plStack_78 == (long *)0x0) goto LAB_00f2116c;
        lVar5 = *plStack_78;
        uVar22 = (ulong)*(ushort *)(lVar5 + 0x12e);
        if (uVar22 == 0) goto LAB_00f21144;
        piVar20 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
        goto LAB_00f2112c;
      }
      if (plStack_78 == (long *)0x0) {
        if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f212f4;
      }
      pIVar13 = method->rgctx_data->
                _3_System_Collections_Generic_IEnumerator_KeyValuePair_string__T__;
      if ((*(ushort *)&(pIVar13->_2).field_0x6d & 1) == 0) {
        pIVar13 = (Il2CppClass *)func_0x00d58bd8(pIVar13);
      }
      lVar17 = *plVar4;
      uVar18 = (ulong)*(ushort *)(lVar17 + 0x12e);
      if (uVar18 != 0) {
        piVar20 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar20 + -2) == pIVar13) {
            lVar17 = lVar17 + (long)*piVar20 * 0x10 + 0x138;
            goto LAB_00f20f34;
          }
          uVar18 = uVar18 - 1;
          piVar20 = piVar20 + 4;
        } while (uVar18 != 0);
      }
      lVar17 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar13,0);
LAB_00f20f34:
      lVar17 = *(long *)(lVar17 + 8);
      pSStack_70 = pSVar25;
      (**(code **)(lVar17 + 0x10))(*(undefined8 *)(lVar17 + 8),lVar17,plVar4,&pSStack_70,pSVar25);
      func_0x01d1c5e0(lVar26,pSVar25,SStack_a0.fields);
      pMVar23 = method->rgctx_data->_6_System_Collections_Generic_KeyValuePair_string__T__get_Value;
      pIVar8 = pMVar23->klass;
      uVar3 = *(ushort *)&(pIVar8->_2).field_0x6d;
      pIVar13 = pIVar8;
      if ((uVar3 & 1) == 0) {
        pIVar13 = (Il2CppClass *)func_0x00d58bd8();
        pIVar8 = pMVar23->klass;
        uVar3 = *(ushort *)&(pIVar8->_2).field_0x6d;
      }
      uVar1 = ((pIVar13->rgctx_data[2].klass)->_2).actualSize;
      if ((uVar3 & 1) == 0) {
        pIVar8 = (Il2CppClass *)func_0x00d58bd8();
      }
      uVar9 = il2cpp_codegen_get_instance_field_address
                        (lVar26,(long)((pIVar8->rgctx_data[1].klass)->_1).fields + 0x20);
      func_0x01d1c5e0(lVar5,uVar9,uVar1);
      func_0x01d1c5e0(lVar27,lVar5,uVar22);
      func_0x01d1c5e0(lVar24,lVar5,uVar22);
      uVar18 = func_0x00d217c4(method->rgctx_data->_8_T,lVar24);
      value = _StringLiteral_13877;
      if ((uVar18 & 1) != 0) {
        pMVar15 = method->rgctx_data;
        pIVar13 = pMVar15->_8_T;
        if ((*(ushort *)&(pIVar13->_2).field_0x6d & 1) == 0) {
          pIVar13 = (Il2CppClass *)func_0x00d58bd8();
          pMVar15 = method->rgctx_data;
        }
        func_0x00d221e8(pIVar13,pMVar15->
                                _10_System_Collections_Generic_KeyValuePair_string__T__get_Key,
                        SStack_a0.monitor,lVar27,0,&pSStack_70);
        value = pSStack_70;
      }
      pIVar13 = method->rgctx_data[1]._0_System_Collections_Generic_IDictionary_string__T_;
      pvVar10 = (pIVar13->_1).byval_arg.data;
      uVar3 = *(ushort *)((long)pvVar10 + 0x135);
      pvVar11 = pvVar10;
      if ((uVar3 & 1) == 0) {
        pvVar11 = (void *)func_0x00d58bd8();
        pvVar10 = (pIVar13->_1).byval_arg.data;
        uVar3 = *(ushort *)((long)pvVar10 + 0x135);
      }
      uVar2 = *(undefined4 *)(**(long **)((long)pvVar11 + 0xc0) + 0xfc);
      if ((uVar3 & 1) == 0) {
        pvVar10 = (void *)func_0x00d58bd8();
      }
      uVar9 = il2cpp_codegen_get_instance_field_address
                        (lVar26,*(undefined8 *)
                                 (*(long *)(*(long *)((long)pvVar10 + 0xc0) + 8) + 0x80));
      func_0x01d1c5e0(&pSStack_70,uVar9,uVar2);
      if (__this == (System_Text_StringBuilder_o *)0x0) {
        if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f212f4;
      }
      pSVar12 = System_Text_StringBuilder__Append(__this,pSStack_70,(MethodInfo *)0x0);
      if (pSVar12 == (System_Text_StringBuilder_o *)0x0) {
        if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f212f4;
      }
      pSVar12 = System_Text_StringBuilder__Append(pSVar12,_StringLiteral_1541,(MethodInfo *)0x0);
      if (pSVar12 == (System_Text_StringBuilder_o *)0x0) {
        if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f212f4;
      }
      System_Text_StringBuilder__AppendLine(pSVar12,value,(MethodInfo *)0x0);
    }
    if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    goto LAB_00f212f4;
  }
  goto LAB_00f2123c;
  while( true ) {
    uVar22 = uVar22 - 1;
    piVar20 = piVar20 + 4;
    if (uVar22 == 0) break;
LAB_00f2112c:
    if (*(long *)(piVar20 + -2) == _DAT_01ede240) {
      puVar7 = (undefined8 *)(lVar5 + (long)*piVar20 * 0x10 + 0x138);
      goto LAB_00f21160;
    }
  }
LAB_00f21144:
  puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plStack_78,_DAT_01ede240,0);
LAB_00f21160:
  (*(code *)*puVar7)(plVar4,puVar7[1]);
LAB_00f2116c:
  if (__this != (System_Text_StringBuilder_o *)0x0) {
    pSVar25 = (System_String_o *)
              (*(__this->klass->vtable)._3_ToString.methodPtr)
                        (__this,(__this->klass->vtable)._3_ToString.method);
    if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
      return pSVar25;
    }
    goto LAB_00f212f4;
  }
LAB_00f2123c:
  if (*(long *)&((SStack_a0.klass)->_1).byval_arg.bits == lStack_68) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00f212f4:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Check<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF212FC (file offset 0xF1D2FC)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__Check___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IDictionary_TKey__TValue__o* dictionary, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o expected, const MethodInfo_F212FC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__Check<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
               (System_Collections_Generic_IDictionary_TKey__TValue__o *dictionary,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o expected,
               MethodInfo_F212FC *method)

{
  undefined8 ******ppppppuVar1;
  ushort uVar2;
  bool bVar3;
  VirtualInvokeData *pVVar4;
  Il2CppObject *objA;
  Il2CppObject *objB;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar5;
  Il2CppClass *pIVar6;
  MethodInfo *pMVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar8;
  System_Collections_Generic_IDictionary_TKey__TValue__c *pSVar9;
  ulong uVar10;
  int32_t *piVar11;
  undefined8 *puVar12;
  ulong uVar13;
  int iVar14;
  long lVar15;
  long lVar16;
  char *pcVar17;
  long *plVar18;
  ulong uVar19;
  long alStack_b0 [2];
  undefined8 *****pppppuStack_a0;
  long lStack_98;
  undefined8 *****pppppuStack_90;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_88;
  void *pvStack_80;
  char *pcStack_78;
  char cStack_6c;
  void *pvStack_68;
  
  pUVar8 = expected.klass;
  pppppuStack_a0 = (undefined8 *****)key.monitor;
  pUVar5 = key.klass;
  lStack_98 = tpidr_el0;
  pvStack_68 = *(void **)(lStack_98 + 0x28);
  puVar12 = *(undefined8 **)&(pUVar8->_1).this_arg.bits;
  pppppuStack_90 = pppppuStack_a0;
  pUStack_88 = pUVar5;
  if (puVar12 == (undefined8 *)0x0) {
    func_0x00d58c34(pUVar8);
    puVar12 = *(undefined8 **)&(pUVar8->_1).this_arg.bits;
  }
  lVar15 = puVar12[1];
  uVar19 = (ulong)*(uint *)(lVar15 + 0xfc);
  uVar13 = (ulong)*(uint *)(puVar12[4] + 0xfc);
  plVar18 = (long *)((long)alStack_b0 - (uVar19 + 0xf & 0x1fffffff0));
  uVar10 = uVar13 + 0xf & 0x1fffffff0;
  lVar16 = (long)plVar18 - uVar10;
  alStack_b0[1] = lVar16 - uVar10;
  pcVar17 = (char *)(alStack_b0[1] - uVar10);
  func_0x01d1c6c0(pcVar17,0,uVar13);
  iVar14 = *(int *)(lVar15 + 0x28);
  if (-1 < iVar14) {
    pUVar5 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff78;
  }
  func_0x01d1c5e0(plVar18,pUVar5,uVar19);
  if (dictionary == (System_Collections_Generic_IDictionary_TKey__TValue__o *)0x0) {
    if (*(void **)(lStack_98 + 0x28) == pvStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar6 = (Il2CppClass *)*puVar12;
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
      iVar14 = *(int *)(*(long *)(*(long *)&(pUVar8->_1).this_arg.bits + 8) + 0x28);
    }
    if (-1 < iVar14) {
      plVar18 = (long *)*plVar18;
    }
    pSVar9 = dictionary->klass;
    uVar2._0_1_ = (pSVar9->_2).rank;
    uVar2._1_1_ = (pSVar9->_2).minimumAlignment;
    uVar10 = (ulong)uVar2;
    if (uVar10 != 0) {
      piVar11 = &((pSVar9->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == pIVar6) {
          pVVar4 = pSVar9->vtable + (*piVar11 + 7);
          goto LAB_00f21454;
        }
        uVar10 = uVar10 - 1;
        piVar11 = piVar11 + 4;
      } while (uVar10 != 0);
    }
    pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(dictionary,pIVar6,7);
LAB_00f21454:
    pMVar7 = pVVar4->method;
    pvStack_80 = plVar18;
    pcStack_78 = pcVar17;
    (*pMVar7->invoker_method)
              (pMVar7->virtualMethodPointer,pMVar7,dictionary,&stack0xffffffffffffff80,
               &stack0xffffffffffffff94);
    if (cStack_6c == '\0') {
      bVar3 = false;
    }
    else {
      func_0x01d1c5e0(lVar16,pcVar17,uVar13);
      objA = (Il2CppObject *)
             func_0x00d216f0(*(undefined8 *)(*(long *)&(pUVar8->_1).this_arg.bits + 0x20),lVar16);
      lVar15 = alStack_b0[1];
      lVar16 = *(long *)(*(long *)&(pUVar8->_1).this_arg.bits + 0x20);
      ppppppuVar1 = (undefined8 ******)pppppuStack_a0;
      if (-1 < *(int *)(lVar16 + 0x28)) {
        ppppppuVar1 = &pppppuStack_90;
      }
      func_0x01d1c5e0(alStack_b0[1],ppppppuVar1,uVar13);
      objB = (Il2CppObject *)func_0x00d216f0(lVar16,lVar15);
      bVar3 = System_Object__Equals(objA,objB,(MethodInfo *)0x0);
    }
    if (*(void **)(lStack_98 + 0x28) == pvStack_68) {
      return bVar3;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Chunk<__Il2CppFullySharedGenericType>  @ VA 0xF2153C (file offset 0xF1D53C)
// il2cpp signature: System_Collections_Generic_IEnumerable_T____o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__Chunk___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, int32_t chunkSize, const MethodInfo_F2153C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_T____o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Chunk<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *source,int32_t chunkSize,
          MethodInfo_F2153C *method)

{
  EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o *__this;
  Il2CppClass *pIVar1;
  System_Collections_Generic_IEnumerable_TResult__o *pSVar2;
  System_Func_TSource__TKey__o *keySelector;
  System_Collections_Generic_IEnumerable_IGrouping_TKey__TSource___o *source_00;
  MethodInfo_F2153C_RGCTXs *pMVar3;
  System_Func_TSource__TResult__o *selector;
  System_Func_TSource__int__TResult__o *selector_00;
  
  pMVar3 = method->rgctx_data;
  if (pMVar3 == (MethodInfo_F2153C_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar3 = method->rgctx_data;
  }
  if ((*(ushort *)
        &(pMVar3->_0_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T_->_2)
         .field_0x6d & 1) == 0) {
    func_0x00d58bd8();
  }
  __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o *)
           il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__DisplayClass15_0<__Il2CppFullySharedGenericType>___ctor
            (__this,(MethodInfo_F7036C *)
                    method->rgctx_data->
                    _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T___ctor
            );
  if (__this != (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o *)0x0)
  {
    (__this->fields).chunkSize = chunkSize;
    pIVar1 = method->rgctx_data->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar3 = method->rgctx_data;
    pIVar1 = pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      pMVar3 = method->rgctx_data;
    }
    selector_00 = *(System_Func_TSource__int__TResult__o **)((long)pIVar1->static_fields + 8);
    if (selector_00 == (System_Func_TSource__int__TResult__o *)0x0) {
      pIVar1 = pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      }
      if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pMVar3 = method->rgctx_data;
      if ((*(ushort *)
            &(pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).
             field_0x6d & 1) == 0) {
        func_0x00d58bd8();
        pMVar3 = method->rgctx_data;
      }
      pIVar1 = pMVar3->_4_System_Func_T__int____f__AnonymousType0_int__T__;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
      }
      selector_00 = (System_Func_TSource__int__TResult__o *)il2cpp_codegen_object_new(pIVar1);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                ();
      pIVar1 = method->rgctx_data->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      }
      *(System_Func_TSource__int__TResult__o **)((long)pIVar1->static_fields + 8) = selector_00;
      pMVar3 = method->rgctx_data;
      if ((*(ushort *)
            &(pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).
             field_0x6d & 1) == 0) {
        func_0x00d58bd8();
        pMVar3 = method->rgctx_data;
      }
    }
    pSVar2 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector_00,
                        (MethodInfo_F1D42C *)
                        pMVar3->_8_System_Linq_Enumerable_Select_T____f__AnonymousType0_int__T__);
    pIVar1 = method->rgctx_data->_11_System_Func___f__AnonymousType0_int__T___int_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
    }
    keySelector = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(pIVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    source_00 = System_Linq_Enumerable__GroupBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                          ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar2,keySelector,
                           (MethodInfo_F1B878 *)
                           method->rgctx_data->
                           _13_System_Linq_Enumerable_GroupBy___f__AnonymousType0_int__T___int_);
    pIVar1 = method->rgctx_data->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
    }
    if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init(pIVar1);
    }
    pMVar3 = method->rgctx_data;
    pIVar1 = pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      pMVar3 = method->rgctx_data;
    }
    selector = *(System_Func_TSource__TResult__o **)((long)pIVar1->static_fields + 0x18);
    if (selector == (System_Func_TSource__TResult__o *)0x0) {
      pIVar1 = pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      }
      if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pMVar3 = method->rgctx_data;
      if ((*(ushort *)
            &(pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).
             field_0x6d & 1) == 0) {
        func_0x00d58bd8();
        pMVar3 = method->rgctx_data;
      }
      pIVar1 = pMVar3->_15_System_Func_IGrouping_int____f__AnonymousType0_int__T____T___;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
      }
      selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(pIVar1);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      pIVar1 = method->rgctx_data->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
      if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
        pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      }
      *(System_Func_TSource__TResult__o **)((long)pIVar1->static_fields + 0x18) = selector;
      pMVar3 = method->rgctx_data;
      if ((*(ushort *)
            &(pMVar3->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).
             field_0x6d & 1) == 0) {
        func_0x00d58bd8();
        pMVar3 = method->rgctx_data;
      }
    }
    pSVar2 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,selector,
                        (MethodInfo_F1D108 *)
                        pMVar3->
                        _18_System_Linq_Enumerable_Select_IGrouping_int____f__AnonymousType0_int__T____T___
                       );
    return (System_Collections_Generic_IEnumerable_T____o *)pSVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Chunk<__Il2CppFullySharedGenericType>  @ VA 0xF21838 (file offset 0xF1D838)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array_array* EuphoriaGames_DeathPark_Utils_EnumerableExtension__Chunk___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, int32_t chunkCount, int32_t chunkSize, const MethodInfo_F21838* method);

/* WARNING: Removing unreachable block (ram,0x00f21d30) */
/* WARNING: Removing unreachable block (ram,0x00f21d44) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array_array *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Chunk<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *source,int32_t chunkCount,int32_t chunkSize,
          MethodInfo_F21838 *method)

{
  ulong uVar1;
  ushort uVar2;
  uint uVar3;
  uint uVar4;
  long *plVar5;
  Il2CppClass *pIVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array_array *pUVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar8;
  long lVar9;
  Il2CppMethodPointer *ppIVar10;
  undefined8 *puVar11;
  undefined8 uVar12;
  System_ArgumentOutOfRangeException_o *__this;
  System_String_o *paramName;
  MethodInfo_F21838_RGCTXs *pMVar13;
  System_Collections_Generic_IEnumerable_T__c *pSVar14;
  long lVar15;
  ulong uVar16;
  int32_t *piVar17;
  int *piVar18;
  ulong uVar19;
  int iVar20;
  long alStack_90 [2];
  long **pplStack_80;
  long *plStack_78;
  long lStack_70;
  long lStack_68;
  
  alStack_90[0] = tpidr_el0;
  lStack_68 = *(long *)(alStack_90[0] + 0x28);
  pMVar13 = method->rgctx_data;
  if (pMVar13 == (MethodInfo_F21838_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar13 = method->rgctx_data;
    if (pMVar13 == (MethodInfo_F21838_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar13 = method->rgctx_data;
    }
  }
  uVar19 = (ulong)(pMVar13->_6_T->_2).actualSize;
  lVar15 = (long)alStack_90 - (uVar19 + 0xf & 0x1fffffff0);
  plStack_78 = (long *)0x0;
  if (chunkCount < 1) {
    il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba70);
    __this = (System_ArgumentOutOfRangeException_o *)il2cpp_codegen_object_new();
    paramName = (System_String_o *)
                il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_11868);
    if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
      System_ArgumentOutOfRangeException___ctor(__this,paramName,(MethodInfo *)0x0);
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(__this,method);
    }
  }
  else {
    pIVar6 = pMVar13->_0_T____;
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8();
    }
    pUVar7 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array_array *)
             il2cpp_codegen_array_new(pIVar6,chunkCount);
    uVar16 = 0;
    do {
      pIVar6 = method->rgctx_data->_1_T__;
      if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
        pIVar6 = (Il2CppClass *)func_0x00d58bd8();
      }
      pUVar8 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)
               il2cpp_codegen_array_new(pIVar6,chunkSize);
      if (pUVar7 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array_array *)0x0)
      goto LAB_00f21c30;
      if ((pUVar8 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) &&
         (lVar9 = il2cpp_codegen_isinst(pUVar8,(((pUVar7->obj).klass)->_1).element_class),
         lVar9 == 0)) {
        if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
          uVar12 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar12,0);
        }
        goto LAB_00f21db4;
      }
      if ((uint)pUVar7->max_length <= uVar16) {
        if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        goto LAB_00f21db4;
      }
      uVar1 = uVar16 + 1;
      pUVar7->m_Items[uVar16] = pUVar8;
      uVar16 = uVar1;
    } while ((uint)chunkCount != uVar1);
    if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
LAB_00f21c30:
      if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
    }
    else {
      pIVar6 = method->rgctx_data->_2_System_Collections_Generic_IEnumerable_T_;
      if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
        pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
      }
      pSVar14 = source->klass;
      uVar2._0_1_ = (pSVar14->_2).rank;
      uVar2._1_1_ = (pSVar14->_2).minimumAlignment;
      uVar16 = (ulong)uVar2;
      if (uVar16 != 0) {
        piVar17 = &((pSVar14->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2))->interfaceType == pIVar6) {
            ppIVar10 = &pSVar14->vtable[*piVar17].methodPtr;
            goto LAB_00f219c8;
          }
          uVar16 = uVar16 - 1;
          piVar17 = piVar17 + 4;
        } while (uVar16 != 0);
      }
      ppIVar10 = (Il2CppMethodPointer *)il2cpp_codegen_get_interface_invoke_data(source,pIVar6,0);
LAB_00f219c8:
      plStack_78 = (long *)(**ppIVar10)(source,(MethodInfo *)ppIVar10[1]);
      pplStack_80 = &plStack_78;
      alStack_90[1] = 0;
      if (plStack_78 != (long *)0x0) {
        iVar20 = 0;
        do {
          plVar5 = plStack_78;
          lVar9 = *plStack_78;
          uVar16 = (ulong)*(ushort *)(lVar9 + 0x12e);
          if (uVar16 != 0) {
            piVar18 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
            do {
              if (*(long *)(piVar18 + -2) == _DAT_01ede2e0) {
                puVar11 = (undefined8 *)(lVar9 + (long)*piVar18 * 0x10 + 0x138);
                goto LAB_00f21a48;
              }
              uVar16 = uVar16 - 1;
              piVar18 = piVar18 + 4;
            } while (uVar16 != 0);
          }
          puVar11 = (undefined8 *)
                    il2cpp_codegen_get_interface_invoke_data(plStack_78,_DAT_01ede2e0,0);
LAB_00f21a48:
          uVar16 = (*(code *)*puVar11)(plVar5,puVar11[1]);
          plVar5 = plStack_78;
          if ((uVar16 & 1) == 0) {
LAB_00f21b84:
            plVar5 = plStack_78;
            if (plStack_78 == (long *)0x0) goto LAB_00f21bf4;
            lVar15 = *plStack_78;
            uVar19 = (ulong)*(ushort *)(lVar15 + 0x12e);
            if (uVar19 == 0) goto LAB_00f21bcc;
            piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
            goto LAB_00f21bb4;
          }
          if (plStack_78 == (long *)0x0) {
            if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            goto LAB_00f21db4;
          }
          pIVar6 = method->rgctx_data->_4_System_Collections_Generic_IEnumerator_T_;
          if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
            pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
          }
          lVar9 = *plVar5;
          uVar16 = (ulong)*(ushort *)(lVar9 + 0x12e);
          if (uVar16 != 0) {
            piVar18 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
            do {
              if (*(Il2CppClass **)(piVar18 + -2) == pIVar6) {
                lVar9 = lVar9 + (long)*piVar18 * 0x10 + 0x138;
                goto LAB_00f21ac8;
              }
              uVar16 = uVar16 - 1;
              piVar18 = piVar18 + 4;
            } while (uVar16 != 0);
          }
          lVar9 = il2cpp_codegen_get_interface_invoke_data(plVar5,pIVar6,0);
LAB_00f21ac8:
          lVar9 = *(long *)(lVar9 + 8);
          lStack_70 = lVar15;
          (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,plVar5,&lStack_70,lVar15);
          uVar4 = 0;
          if (chunkCount != 0) {
            uVar4 = iVar20 / chunkCount;
          }
          uVar3 = iVar20 - uVar4 * chunkCount;
          if ((uint)pUVar7->max_length <= uVar3) {
            if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            goto LAB_00f21db4;
          }
          pUVar8 = pUVar7->m_Items[(int)uVar3];
          if (pUVar8 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
            if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            goto LAB_00f21db4;
          }
          if ((uint)pUVar8->max_length <= uVar4) {
LAB_00f21c60:
            if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            goto LAB_00f21db4;
          }
          func_0x01d1c660((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)
                          ((long)&pUVar8->m_Items[0].klass +
                          (ulong)(uint)(((pUVar8->obj).klass)->_2).native_size * (long)(int)uVar4),
                          lVar15,uVar19);
          if ((*(ushort *)&(method->rgctx_data->_6_T->_2).field_0x6d & 1) == 0) {
            func_0x00d58bd8();
          }
          if ((uint)pUVar8->max_length <= uVar4) goto LAB_00f21c60;
          if (iVar20 == chunkSize * chunkCount + -1) goto LAB_00f21b84;
          iVar20 = iVar20 + 1;
        } while (plStack_78 != (long *)0x0);
      }
      if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
    }
  }
  goto LAB_00f21db4;
  while( true ) {
    uVar19 = uVar19 - 1;
    piVar18 = piVar18 + 4;
    if (uVar19 == 0) break;
LAB_00f21bb4:
    if (*(long *)(piVar18 + -2) == _DAT_01ede240) {
      puVar11 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
      goto LAB_00f21be8;
    }
  }
LAB_00f21bcc:
  puVar11 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plStack_78,_DAT_01ede240,0);
LAB_00f21be8:
  (*(code *)*puVar11)(plVar5,puVar11[1]);
LAB_00f21bf4:
  if (*(long *)(alStack_90[0] + 0x28) == lStack_68) {
    return pUVar7;
  }
LAB_00f21db4:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF21DBC (file offset 0xF1DDBC)
// il2cpp signature: System_Collections_Generic_IEnumerable_T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__Distinct___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, System_Func_T__TKey__o* keySelector, const MethodInfo_F21DBC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Distinct<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *source,System_Func_T__TKey__o *keySelector,
          MethodInfo_F21DBC *method)

{
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_KeyEqualityComparer_T__TKey__o *__this;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar1;
  MethodInfo_F21DBC_RGCTXs *pMVar2;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F21DBC_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar2 = method->rgctx_data;
  }
  if ((*(ushort *)
        &(pMVar2->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension_KeyEqualityComparer_T__TKey_
         ->_2).field_0x6d & 1) == 0) {
    func_0x00d58bd8();
  }
  __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension_KeyEqualityComparer_T__TKey__o *)
           il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_KeyEqualityComparer<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (__this,keySelector,
             (MethodInfo_100A684 *)
             method->rgctx_data->
             _3_EuphoriaGames_DeathPark_Utils_EnumerableExtension_KeyEqualityComparer_T__TKey___ctor
            );
  pSVar1 = System_Linq_Enumerable__Distinct<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source,
                      (System_Collections_Generic_IEqualityComparer_TSource__o *)__this,
                      (MethodInfo_F19C98 *)method->rgctx_data->_4_System_Linq_Enumerable_Distinct_T_
                     );
  return (System_Collections_Generic_IEnumerable_T__o *)pSVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ForEach<__Il2CppFullySharedGenericType>  @ VA 0xF21E34 (file offset 0xF1DE34)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ForEach___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, System_Action_T__int__o* action, const MethodInfo_F21E34* method);

/* WARNING: Removing unreachable block (ram,0x00f2218c) */
/* WARNING: Removing unreachable block (ram,0x00f2219c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ForEach<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *source,System_Action_T__int__o *action,
               MethodInfo_F21E34 *method)

{
  ushort uVar1;
  long lVar2;
  long **pplVar3;
  VirtualInvokeData *pVVar4;
  undefined8 *puVar5;
  Il2CppClass *pIVar6;
  MethodInfo_F21E34_RGCTXs *pMVar7;
  System_Collections_Generic_IEnumerable_T__c *pSVar8;
  long lVar9;
  long lVar10;
  ulong uVar11;
  int32_t *piVar12;
  int *piVar13;
  ulong uVar14;
  undefined8 *puVar15;
  int iVar16;
  long ***appplStack_90 [3];
  long **pplStack_78;
  long lStack_70;
  long lStack_68;
  
  lVar2 = tpidr_el0;
  lStack_68 = *(long *)(lVar2 + 0x28);
  pMVar7 = method->rgctx_data;
  if (pMVar7 == (MethodInfo_F21E34_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar7 = method->rgctx_data;
    if (pMVar7 == (MethodInfo_F21E34_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar7 = method->rgctx_data;
    }
  }
  uVar14 = (ulong)(pMVar7->_4_T->_2).actualSize;
  uVar11 = uVar14 + 0xf & 0x1fffffff0;
  lVar10 = (long)appplStack_90 - uVar11;
  puVar15 = (undefined8 *)(lVar10 - uVar11);
  pplStack_78 = (long **)0x0;
  if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar6 = pMVar7->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
    }
    pSVar8 = source->klass;
    uVar1._0_1_ = (pSVar8->_2).rank;
    uVar1._1_1_ = (pSVar8->_2).minimumAlignment;
    uVar11 = (ulong)uVar1;
    if (uVar11 != 0) {
      piVar12 = &((pSVar8->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == pIVar6) {
          pVVar4 = pSVar8->vtable + *piVar12;
          goto LAB_00f21f34;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar6,0);
LAB_00f21f34:
    pplStack_78 = (long **)(*pVVar4->methodPtr)(source,pVVar4->method);
    appplStack_90[2] = (long ***)(appplStack_90 + 3);
    appplStack_90[1] = (long ***)0x0;
    if (pplStack_78 != (long **)0x0) {
      iVar16 = 0;
      do {
        pplVar3 = pplStack_78;
        lVar9 = (long)*pplStack_78;
        uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
        if (uVar11 != 0) {
          piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
          do {
            if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
              puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
              goto LAB_00f21fac;
            }
            uVar11 = uVar11 - 1;
            piVar13 = piVar13 + 4;
          } while (uVar11 != 0);
        }
        puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede2e0,0)
        ;
LAB_00f21fac:
        uVar11 = (*(code *)*puVar5)(pplVar3,puVar5[1]);
        pplVar3 = pplStack_78;
        if ((uVar11 & 1) == 0) {
          if (pplStack_78 == (long **)0x0) goto LAB_00f2211c;
          lVar10 = (long)*pplStack_78;
          uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
          if (uVar11 == 0) goto LAB_00f220f4;
          piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
          goto LAB_00f220dc;
        }
        if (pplStack_78 == (long **)0x0) {
          if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f22204;
        }
        pIVar6 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
        if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
          pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
        }
        lVar9 = (long)*pplVar3;
        uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
        if (uVar11 != 0) {
          piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar13 + -2) == pIVar6) {
              lVar9 = lVar9 + (long)*piVar13 * 0x10 + 0x138;
              goto LAB_00f2202c;
            }
            uVar11 = uVar11 - 1;
            piVar13 = piVar13 + 4;
          } while (uVar11 != 0);
        }
        lVar9 = il2cpp_codegen_get_interface_invoke_data(pplVar3,pIVar6,0);
LAB_00f2202c:
        lVar9 = *(long *)(lVar9 + 8);
        lStack_70 = lVar10;
        (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,pplVar3,&lStack_70,lVar10);
        func_0x01d1c5e0(puVar15,lVar10,uVar14);
        if (action == (System_Action_T__int__o *)0x0) {
          if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f22204;
        }
        puVar5 = puVar15;
        if (-1 < (int)(method->rgctx_data->_4_T->_1).byval_arg.bits) {
          puVar5 = (undefined8 *)*puVar15;
        }
        lStack_70 = CONCAT44(lStack_70._4_4_,iVar16);
        (*(code *)(action->fields).super.super.invoke_impl)
                  ((action->fields).super.super.method_code,puVar5,&lStack_70,
                   (action->fields).super.super.method);
        iVar16 = iVar16 + 1;
      } while (pplStack_78 != (long **)0x0);
    }
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  goto LAB_00f22204;
  while( true ) {
    uVar11 = uVar11 - 1;
    piVar13 = piVar13 + 4;
    if (uVar11 == 0) break;
LAB_00f220dc:
    if (*(long *)(piVar13 + -2) == _DAT_01ede240) {
      puVar15 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
      goto LAB_00f22110;
    }
  }
LAB_00f220f4:
  puVar15 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede240,0);
LAB_00f22110:
  (*(code *)*puVar15)(pplVar3,puVar15[1]);
LAB_00f2211c:
  if (*(long *)(lVar2 + 0x28) == lStack_68) {
    return;
  }
LAB_00f22204:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ForEach<__Il2CppFullySharedGenericType>  @ VA 0xF2220C (file offset 0xF1E20C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ForEach___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, System_Action_T__o* action, System_Action_Exception__o* errorCallback, const MethodInfo_F2220C* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ForEach<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *source,System_Action_T__o *action,
               System_Action_Exception__o *errorCallback,MethodInfo_F2220C *method)

{
  ushort uVar1;
  long lVar2;
  VirtualInvokeData *pVVar3;
  long *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  Il2CppClass *pIVar7;
  MethodInfo_F2220C_RGCTXs *pMVar8;
  System_Collections_Generic_IEnumerable_T__c *pSVar9;
  long lVar10;
  ulong uVar11;
  int32_t *piVar12;
  int *piVar13;
  long alStack_a0 [2];
  long **pplStack_90;
  undefined4 uStack_80;
  long *plStack_78;
  undefined8 *puStack_70;
  long lStack_68;
  
  lVar2 = tpidr_el0;
  lStack_68 = *(long *)(lVar2 + 0x28);
  pMVar8 = method->rgctx_data;
  if (pMVar8 == (MethodInfo_F2220C_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar8 = method->rgctx_data;
    if (pMVar8 == (MethodInfo_F2220C_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar8 = method->rgctx_data;
    }
  }
  puVar6 = (undefined8 *)
           ((long)alStack_a0 - ((ulong)(pMVar8->_4_T->_2).actualSize + 0xf & 0x1fffffff0));
  plStack_78 = (long *)0x0;
  uStack_80 = 0;
  if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar7 = pMVar8->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
    }
    pSVar9 = source->klass;
    uVar1._0_1_ = (pSVar9->_2).rank;
    uVar1._1_1_ = (pSVar9->_2).minimumAlignment;
    uVar11 = (ulong)uVar1;
    if (uVar11 != 0) {
      piVar12 = &((pSVar9->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == pIVar7) {
          pVVar3 = pSVar9->vtable + *piVar12;
          goto LAB_00f22308;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar3 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar7,0);
LAB_00f22308:
    plVar4 = (long *)(*pVVar3->methodPtr)(source,pVVar3->method);
    pplStack_90 = &plStack_78;
    alStack_a0[1] = 0;
    while (plStack_78 = plVar4, plVar4 != (long *)0x0) {
      lVar10 = *plVar4;
      uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
        do {
          if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
            puVar5 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
            goto LAB_00f22388;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede2e0,0);
LAB_00f22388:
      uVar11 = (*(code *)*puVar5)(plVar4,puVar5[1]);
      plVar4 = plStack_78;
      if ((uVar11 & 1) == 0) {
        plVar4 = *pplStack_90;
        if (plVar4 == (long *)0x0) goto LAB_00f2261c;
        lVar10 = *plVar4;
        uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
        if (uVar11 == 0) goto LAB_00f225f4;
        piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
        goto LAB_00f225dc;
      }
      if (plStack_78 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f2268c;
      }
      pIVar7 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
      if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
        pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
      }
      lVar10 = *plVar4;
      uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
            lVar10 = lVar10 + (long)*piVar13 * 0x10 + 0x138;
            goto LAB_00f22408;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      lVar10 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f22408:
      lVar10 = *(long *)(lVar10 + 8);
      puStack_70 = puVar6;
      (**(code **)(lVar10 + 0x10))(*(undefined8 *)(lVar10 + 8),lVar10,plVar4,&puStack_70,puVar6);
      if (action == (System_Action_T__o *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f2268c;
      }
      puVar5 = puVar6;
      if (-1 < (int)(method->rgctx_data->_4_T->_1).byval_arg.bits) {
        puVar5 = (undefined8 *)*puVar6;
      }
      (*(code *)(action->fields).super.super.invoke_impl)
                ((action->fields).super.super.method_code,puVar5,(action->fields).super.super.method
                );
      plVar4 = plStack_78;
    }
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  goto LAB_00f2268c;
  while( true ) {
    uVar11 = uVar11 - 1;
    piVar13 = piVar13 + 4;
    if (uVar11 == 0) break;
LAB_00f225dc:
    if (*(long *)(piVar13 + -2) == _DAT_01ede240) {
      puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
      goto LAB_00f22610;
    }
  }
LAB_00f225f4:
  puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede240,0);
LAB_00f22610:
  (*(code *)*puVar6)(plVar4,puVar6[1]);
LAB_00f2261c:
  if (alStack_a0[1] == 0) {
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
      return;
    }
  }
  else if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception_d684f8();
  }
LAB_00f2268c:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$IsInRange<__Il2CppFullySharedGenericType>  @ VA 0xF22694 (file offset 0xF1E694)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__IsInRange___Il2CppFullySharedGenericType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array* array, int32_t value, const MethodInfo_F22694* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__IsInRange<__Il2CppFullySharedGenericType>
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *array,int32_t value,
               MethodInfo_F22694 *method)

{
  if (value < 0) {
    return false;
  }
  if (array != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
    return value < (int)array->max_length;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$IsNullOrEmpty<__Il2CppFullySharedGenericType>  @ VA 0xF226BC (file offset 0xF1E6BC)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__IsNullOrEmpty___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* list, const MethodInfo_F226BC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__IsNullOrEmpty<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *list,MethodInfo_F226BC *method)

{
  bool bVar1;
  
  if (method->rgctx_data == (MethodInfo_F226BC_RGCTXs *)0x0) {
    func_0x00d58c34(method);
  }
  if (list == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    bVar1 = true;
  }
  else {
    bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)list,
                       (MethodInfo_F1840C *)method->rgctx_data->_1_System_Linq_Enumerable_Any_T_);
    bVar1 = !bVar1;
  }
  return bVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Merge<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF22710 (file offset 0xF1E710)
// il2cpp signature: System_Collections_Generic_Dictionary_TKey__TValue__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__Merge___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_Dictionary_TKey__TValue__o* dictionary, System_Collections_Generic_Dictionary_TKey__TValue__o* other, const MethodInfo_F22710* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_TKey__TValue__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Merge<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
          (System_Collections_Generic_Dictionary_TKey__TValue__o *dictionary,
          System_Collections_Generic_Dictionary_TKey__TValue__o *other,MethodInfo_F22710 *method)

{
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Collections_Generic_IEnumerable_IGrouping_TKey__TSource___o *source_00;
  System_Collections_Generic_Dictionary_TKey__TElement__o *pSVar1;
  MethodInfo_F22710_RGCTXs *pMVar2;
  Il2CppClass *pIVar3;
  System_Func_TSource__TKey__o *pSVar4;
  System_Func_TSource__TElement__o *elementSelector;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F22710_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar2 = method->rgctx_data;
  }
  source = System_Linq_Enumerable__Concat<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)dictionary,
                      (System_Collections_Generic_IEnumerable_TSource__o *)other,
                      (MethodInfo_F18C9C *)
                      pMVar2->_1_System_Linq_Enumerable_Concat_KeyValuePair_TKey__TValue__);
  pIVar3 = method->rgctx_data->
           _5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8(pIVar3);
  }
  if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init(pIVar3);
  }
  pMVar2 = method->rgctx_data;
  pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    pMVar2 = method->rgctx_data;
  }
  pSVar4 = *(System_Func_TSource__TKey__o **)((long)pIVar3->static_fields + 8);
  if (pSVar4 == (System_Func_TSource__TKey__o *)0x0) {
    pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
    pIVar3 = pMVar2->_4_System_Func_KeyValuePair_TKey__TValue___TKey_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8(pIVar3);
    }
    pSVar4 = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(pIVar3);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    pIVar3 = method->rgctx_data->
             _5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    *(System_Func_TSource__TKey__o **)((long)pIVar3->static_fields + 8) = pSVar4;
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
  }
  source_00 = System_Linq_Enumerable__GroupBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                        (source,pSVar4,
                         (MethodInfo_F1B878 *)
                         pMVar2->_8_System_Linq_Enumerable_GroupBy_KeyValuePair_TKey__TValue___TKey_
                        );
  pIVar3 = method->rgctx_data->
           _5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8(pIVar3);
  }
  if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init(pIVar3);
  }
  pMVar2 = method->rgctx_data;
  pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    pMVar2 = method->rgctx_data;
  }
  pSVar4 = *(System_Func_TSource__TKey__o **)((long)pIVar3->static_fields + 0x10);
  if (pSVar4 == (System_Func_TSource__TKey__o *)0x0) {
    pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
    pIVar3 = pMVar2->_10_System_Func_IGrouping_TKey__KeyValuePair_TKey__TValue____TKey_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8(pIVar3);
    }
    pSVar4 = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(pIVar3);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    pIVar3 = method->rgctx_data->
             _5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    *(System_Func_TSource__TKey__o **)((long)pIVar3->static_fields + 0x10) = pSVar4;
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
  }
  pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
  }
  if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pMVar2 = method->rgctx_data;
  pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    pMVar2 = method->rgctx_data;
  }
  elementSelector = *(System_Func_TSource__TElement__o **)((long)pIVar3->static_fields + 0x18);
  if (elementSelector == (System_Func_TSource__TElement__o *)0x0) {
    pIVar3 = pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar3->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
    pIVar3 = pMVar2->_13_System_Func_IGrouping_TKey__KeyValuePair_TKey__TValue____TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8(pIVar3);
    }
    elementSelector = (System_Func_TSource__TElement__o *)il2cpp_codegen_object_new(pIVar3);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    pIVar3 = method->rgctx_data->
             _5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    *(System_Func_TSource__TElement__o **)((long)pIVar3->static_fields + 0x18) = elementSelector;
    pMVar2 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar2->_5_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar2 = method->rgctx_data;
    }
  }
  pSVar1 = System_Linq_Enumerable__ToDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,pSVar4,
                      elementSelector,
                      (MethodInfo_F1F948 *)
                      pMVar2->
                      _16_System_Linq_Enumerable_ToDictionary_IGrouping_TKey__KeyValuePair_TKey__TValue____TKey__TValue_
                     );
  return (System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$PadRight<__Il2CppFullySharedGenericType>  @ VA 0xF22AA4 (file offset 0xF1EAA4)
// il2cpp signature: System_Collections_Generic_IEnumerable_T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, int32_t size, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_F22AA4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *source,int32_t size,
          Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value,MethodInfo_F22AA4 *method)

{
  long lVar1;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this;
  undefined8 *puVar2;
  int32_t *piVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar4;
  void *pvVar5;
  long *plVar6;
  ulong uVar7;
  long lVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_70;
  void *pvStack_68;
  
  pvVar5 = value.monitor;
  pUVar4 = value.klass;
  lVar1 = tpidr_el0;
  pvStack_68 = *(void **)(lVar1 + 0x28);
  plVar6 = *(long **)((long)pvVar5 + 0x38);
  pUStack_70 = pUVar4;
  if (plVar6 == (long *)0x0) {
    func_0x00d58c34(pvVar5);
    plVar6 = *(long **)((long)pvVar5 + 0x38);
  }
  uVar7 = (ulong)*(uint *)(plVar6[3] + 0xfc);
  if ((*(ushort *)(*plVar6 + 0x135) & 1) == 0) {
    func_0x00d58bd8();
  }
  __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *)
           il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>___ctor
            (__this,-2,*(MethodInfo_F7F20C **)(*(long *)((long)pvVar5 + 0x38) + 8));
  if (__this == (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *)0x0) {
    if (*(void **)(lVar1 + 0x28) == pvStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    lVar8 = *(long *)(**(long **)((long)pvVar5 + 0x38) + 0x80);
    func_0x00d215d4(lVar8 + 0x80,8);
    puVar2 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,lVar8 + 0x80);
    *puVar2 = source;
    lVar8 = *(long *)(**(long **)((long)pvVar5 + 0x38) + 0x80);
    func_0x00d215d4(lVar8 + 0x100,4);
    piVar3 = (int32_t *)il2cpp_codegen_get_instance_field_address(__this,lVar8 + 0x100);
    *piVar3 = size;
    plVar6 = *(long **)((long)pvVar5 + 0x38);
    if (-1 < *(int *)(plVar6[3] + 0x28)) {
      pUVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff90;
    }
    func_0x01d1c5e0((undefined1 *)((long)&stack0xffffffffffffff90 + -(uVar7 + 0xf & 0x1fffffff0)),
                    pUVar4,uVar7);
    il2cpp_codegen_write_instance_field_data
              (__this,*(long *)(*plVar6 + 0x80) + 0xc0,
               (undefined1 *)((long)&stack0xffffffffffffff90 + -(uVar7 + 0xf & 0x1fffffff0)),uVar7);
    if (*(void **)(lVar1 + 0x28) == pvStack_68) {
      return (System_Collections_Generic_IEnumerable_T__o *)__this;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Random<__Il2CppFullySharedGenericType>  @ VA 0xF22C20 (file offset 0xF1EC20)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension__Random___Il2CppFullySharedGenericType_ (System_Collections_Generic_IList_T__o* list, const MethodInfo_F22C20* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Random<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IList_T__o *list,MethodInfo_F22C20 *method)

{
  ushort uVar1;
  ushort uVar2;
  long lVar3;
  undefined4 uVar4;
  VirtualInvokeData *pVVar5;
  Il2CppClass *pIVar6;
  MethodInfo *pMVar7;
  long in_x2;
  long lVar8;
  System_Collections_Generic_IList_T__c *pSVar9;
  ulong uVar10;
  int32_t *piVar11;
  ulong uVar12;
  void *pvVar13;
  long *plVar14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar15;
  undefined4 *puStack_70;
  void *pvStack_68;
  undefined4 uStack_5c;
  long lStack_58;
  
  lVar3 = tpidr_el0;
  lStack_58 = *(long *)(lVar3 + 0x28);
  lVar8 = *(long *)(in_x2 + 0x38);
  if (lVar8 == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490);
    lVar8 = *(long *)(in_x2 + 0x38);
    if (lVar8 == 0) {
      func_0x00d58c34();
      lVar8 = *(long *)(in_x2 + 0x38);
    }
  }
  uVar12 = (ulong)*(uint *)(*(long *)(lVar8 + 0x20) + 0xfc);
  pvVar13 = (void *)((long)&puStack_70 - (uVar12 + 0xf & 0x1fffffff0));
  if (*(int *)(_DAT_01edd490 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (list != (System_Collections_Generic_IList_T__o *)0x0) {
    pIVar6 = *(Il2CppClass **)(*(long *)(in_x2 + 0x38) + 8);
    plVar14 = (long *)**(undefined8 **)(_DAT_01edd490 + 0xb8);
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
    }
    pSVar9 = list->klass;
    uVar1._0_1_ = (pSVar9->_2).rank;
    uVar1._1_1_ = (pSVar9->_2).minimumAlignment;
    uVar10 = (ulong)uVar1;
    if (uVar10 != 0) {
      piVar11 = &((pSVar9->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == pIVar6) {
          pVVar5 = pSVar9->vtable + *piVar11;
          goto LAB_00f22d28;
        }
        uVar10 = uVar10 - 1;
        piVar11 = piVar11 + 4;
      } while (uVar10 != 0);
    }
    pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,pIVar6,0);
LAB_00f22d28:
    uVar4 = (*pVVar5->methodPtr)(list,pVVar5->method);
    if (plVar14 != (long *)0x0) {
      uStack_5c = (**(code **)(*plVar14 + 0x198))(plVar14,0,uVar4,*(undefined8 *)(*plVar14 + 0x1a0))
      ;
      pIVar6 = (Il2CppClass *)**(undefined8 **)(in_x2 + 0x38);
      if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
        pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
      }
      pSVar9 = list->klass;
      uVar2._0_1_ = (pSVar9->_2).rank;
      uVar2._1_1_ = (pSVar9->_2).minimumAlignment;
      uVar10 = (ulong)uVar2;
      if (uVar10 != 0) {
        piVar11 = &((pSVar9->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == pIVar6) {
            pVVar5 = pSVar9->vtable + *piVar11;
            goto LAB_00f22dc0;
          }
          uVar10 = uVar10 - 1;
          piVar11 = piVar11 + 4;
        } while (uVar10 != 0);
      }
      pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,pIVar6,0);
LAB_00f22dc0:
      puStack_70 = &uStack_5c;
      pMVar7 = pVVar5->method;
      pvStack_68 = pvVar13;
      (*pMVar7->invoker_method)(pMVar7->virtualMethodPointer,pMVar7,list,&puStack_70,pvVar13);
      UVar15 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
               func_0x01d1c5e0(method,pvVar13,uVar12);
      if (*(long *)(lVar3 + 0x28) == lStack_58) {
        return UVar15;
      }
      goto LAB_00f22e34;
    }
  }
  if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00f22e34:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$RandomOrDefault<__Il2CppFullySharedGenericType>  @ VA 0xF22E38 (file offset 0xF1EE38)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension__RandomOrDefault___Il2CppFullySharedGenericType_ (System_Collections_Generic_IList_T__o* list, int32_t minCount, const MethodInfo_F22E38* method);

/* WARNING: Possible PIC construction at 0x00f22f3c: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00f22f40) */
/* WARNING: Removing unreachable block (ram,0x00f22f50) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension__RandomOrDefault<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IList_T__o *list,int32_t minCount,MethodInfo_F22E38 *method)

{
  ushort uVar1;
  long lVar2;
  long lVar3;
  int iVar4;
  VirtualInvokeData *pVVar5;
  Il2CppClass *pIVar6;
  long in_x3;
  long lVar7;
  System_Collections_Generic_IList_T__c *pSVar8;
  ulong uVar9;
  int32_t *piVar10;
  ulong uVar11;
  MethodInfo_F22C20 *method_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar12;
  long alStack_70 [4];
  
  lVar2 = tpidr_el0;
  alStack_70[3] = *(long *)(lVar2 + 0x28);
  lVar7 = *(long *)(in_x3 + 0x38);
  if (lVar7 == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490);
    lVar7 = *(long *)(in_x3 + 0x38);
    if (lVar7 == 0) {
      func_0x00d58c34();
      lVar7 = *(long *)(in_x3 + 0x38);
    }
  }
  uVar11 = (ulong)*(uint *)(*(long *)(lVar7 + 0x18) + 0xfc);
  lVar3 = -(uVar11 + 0xf & 0x1fffffff0);
  method_00 = (MethodInfo_F22C20 *)((long)alStack_70 + lVar3 + 0x10);
  if (list == (System_Collections_Generic_IList_T__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == alStack_70[3]) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar6 = *(Il2CppClass **)(lVar7 + 8);
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
    }
    pSVar8 = list->klass;
    uVar1._0_1_ = (pSVar8->_2).rank;
    uVar1._1_1_ = (pSVar8->_2).minimumAlignment;
    uVar9 = (ulong)uVar1;
    if (uVar9 != 0) {
      piVar10 = &((pSVar8->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType == pIVar6) {
          pVVar5 = pSVar8->vtable + *piVar10;
          goto LAB_00f22f1c;
        }
        uVar9 = uVar9 - 1;
        piVar10 = piVar10 + 4;
      } while (uVar9 != 0);
    }
    pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,pIVar6,0);
LAB_00f22f1c:
    iVar4 = (*pVVar5->methodPtr)(list,pVVar5->method);
    if (iVar4 < minCount) {
      *(undefined ***)((long)alStack_70 + lVar3) = &PTR_LAB_01e7aa00;
      *(undefined8 *)((long)alStack_70 + lVar3 + 8) = 0xf22f40;
      UVar12 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
               (*(code *)(undefined *)0x0)(method_00,0,uVar11);
      return UVar12;
    }
    if (*(int *)(_DAT_01edd490 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    EuphoriaGames_DeathPark_Utils_EnumerableExtension__Random<__Il2CppFullySharedGenericType>
              (list,method_00);
    UVar12 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
             func_0x01d1c5e0(method,method_00,uVar11);
    if (*(long *)(lVar2 + 0x28) == alStack_70[3]) {
      return UVar12;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$SetActive<object>  @ VA 0xF22FF8 (file offset 0xF1EFF8)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__SetActive_object_ (System_Collections_Generic_IEnumerable_T__o* list, bool active, const MethodInfo_F22FF8* method);

/* WARNING: Removing unreachable block (ram,0x00f2326c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension__SetActive<object>
               (System_Collections_Generic_IEnumerable_T__o *list,bool active,
               MethodInfo_F22FF8 *method)

{
  ushort uVar1;
  VirtualInvokeData *pVVar2;
  long *plVar3;
  undefined8 *puVar4;
  UnityEngine_Component_o *__this;
  UnityEngine_GameObject_o *__this_00;
  Il2CppClass *pIVar5;
  System_Collections_Generic_IEnumerable_T__c *pSVar6;
  long lVar7;
  ulong uVar8;
  int32_t *piVar9;
  int *piVar10;
  
  if (method->rgctx_data == (MethodInfo_F22FF8_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    if (method->rgctx_data == (MethodInfo_F22FF8_RGCTXs *)0x0) {
      func_0x00d58c34(method);
    }
  }
  if (list == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    return;
  }
  pIVar5 = method->rgctx_data->_0_System_Collections_Generic_IEnumerable_T_;
  if ((*(ushort *)&(pIVar5->_2).field_0x6d & 1) == 0) {
    pIVar5 = (Il2CppClass *)func_0x00d58bd8(pIVar5);
  }
  pSVar6 = list->klass;
  uVar1._0_1_ = (pSVar6->_2).rank;
  uVar1._1_1_ = (pSVar6->_2).minimumAlignment;
  uVar8 = (ulong)uVar1;
  if (uVar8 != 0) {
    piVar9 = &((pSVar6->_1).interfaceOffsets)->offset;
    do {
      if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2))->interfaceType == pIVar5) {
        pVVar2 = pSVar6->vtable + *piVar9;
        goto LAB_00f230b4;
      }
      uVar8 = uVar8 - 1;
      piVar9 = piVar9 + 4;
    } while (uVar8 != 0);
  }
  pVVar2 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,pIVar5,0);
LAB_00f230b4:
  plVar3 = (long *)(*pVVar2->methodPtr)(list,pVVar2->method);
  do {
    if (plVar3 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar7 = *plVar3;
    uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
    if (uVar8 != 0) {
      piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
      do {
        if (*(long *)(piVar10 + -2) == _DAT_01ede2e0) {
          puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
          goto LAB_00f23128;
        }
        uVar8 = uVar8 - 1;
        piVar10 = piVar10 + 4;
      } while (uVar8 != 0);
    }
    puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,_DAT_01ede2e0,0);
LAB_00f23128:
    uVar8 = (*(code *)*puVar4)(plVar3,puVar4[1]);
    if ((uVar8 & 1) == 0) {
      if (plVar3 == (long *)0x0) {
        return;
      }
      lVar7 = *plVar3;
      uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
      if (uVar8 == 0) goto LAB_00f2321c;
      piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
      break;
    }
    if (plVar3 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pIVar5 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
    if ((*(ushort *)&(pIVar5->_2).field_0x6d & 1) == 0) {
      pIVar5 = (Il2CppClass *)func_0x00d58bd8(pIVar5);
    }
    lVar7 = *plVar3;
    uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
    if (uVar8 != 0) {
      piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar10 + -2) == pIVar5) {
          puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
          goto LAB_00f231a8;
        }
        uVar8 = uVar8 - 1;
        piVar10 = piVar10 + 4;
      } while (uVar8 != 0);
    }
    puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,pIVar5,0);
LAB_00f231a8:
    __this = (UnityEngine_Component_o *)(*(code *)*puVar4)(plVar3,puVar4[1]);
    if (__this == (UnityEngine_Component_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00 = UnityEngine_Component__get_gameObject(__this,(MethodInfo *)0x0);
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_00,active,(MethodInfo *)0x0);
  } while( true );
  while( true ) {
    uVar8 = uVar8 - 1;
    piVar10 = piVar10 + 4;
    if (uVar8 == 0) break;
    if (*(long *)(piVar10 + -2) == _DAT_01ede240) {
      puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
      goto LAB_00f23238;
    }
  }
LAB_00f2321c:
  puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,_DAT_01ede240,0);
LAB_00f23238:
  (*(code *)*puVar4)(plVar3,puVar4[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$Shuffle<__Il2CppFullySharedGenericType>  @ VA 0xF232D0 (file offset 0xF1F2D0)
// il2cpp signature: System_Collections_Generic_IEnumerable_T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__Shuffle___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* enumerable, const MethodInfo_F232D0* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__Shuffle<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *enumerable,MethodInfo_F232D0 *method)

{
  Il2CppClass *pIVar1;
  System_Linq_IOrderedEnumerable_TSource__o *pSVar2;
  MethodInfo_F232D0_RGCTXs *pMVar3;
  System_Func_TSource__TKey__o *keySelector;
  
  pMVar3 = method->rgctx_data;
  if (pMVar3 == (MethodInfo_F232D0_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar3 = method->rgctx_data;
  }
  pIVar1 = pMVar3->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
  }
  if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pMVar3 = method->rgctx_data;
  pIVar1 = pMVar3->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    pMVar3 = method->rgctx_data;
  }
  keySelector = *(System_Func_TSource__TKey__o **)((long)pIVar1->static_fields + 8);
  if (keySelector == (System_Func_TSource__TKey__o *)0x0) {
    pIVar1 = pMVar3->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar3 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar3->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_->_2).field_0x6d &
        1) == 0) {
      func_0x00d58bd8();
      pMVar3 = method->rgctx_data;
    }
    pIVar1 = pMVar3->_2_System_Func_T__int_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
    }
    keySelector = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(pIVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    pIVar1 = method->rgctx_data->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    *(System_Func_TSource__TKey__o **)((long)pIVar1->static_fields + 8) = keySelector;
    pMVar3 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar3->_3_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T_->_2).field_0x6d &
        1) == 0) {
      func_0x00d58bd8();
      pMVar3 = method->rgctx_data;
    }
  }
  pSVar2 = System_Linq_Enumerable__OrderBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)enumerable,keySelector,
                      (MethodInfo_F1CFAC *)pMVar3->_6_System_Linq_Enumerable_OrderBy_T__int_);
  return (System_Collections_Generic_IEnumerable_T__o *)pSVar2;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$TakeAtLeast<__Il2CppFullySharedGenericType>  @ VA 0xF23414 (file offset 0xF1F414)
// il2cpp signature: System_Collections_Generic_IEnumerable_T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__TakeAtLeast___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* enumerable, int32_t minCount, const MethodInfo_F23414* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__TakeAtLeast<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *enumerable,int32_t minCount,
          MethodInfo_F23414 *method)

{
  System_Collections_Generic_List_TSource__o *pSVar1;
  Il2CppClass *pIVar2;
  MethodInfo_F23414_RGCTXs *pMVar3;
  Il2CppRGCTXData *pIVar4;
  MethodInfo *pMVar5;
  
  pMVar3 = method->rgctx_data;
  if (pMVar3 == (MethodInfo_F23414_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar3 = method->rgctx_data;
  }
  pSVar1 = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)enumerable,
                      (MethodInfo_F1FEE8 *)pMVar3->_1_System_Linq_Enumerable_ToList_T_);
  if (pSVar1 != (System_Collections_Generic_List_TSource__o *)0x0) {
    if ((pSVar1->fields)._size < minCount) {
      pMVar5 = method->rgctx_data->_4_System_Linq_Enumerable_Empty_T_;
      pIVar4 = (pMVar5->field7_0x38).rgctx_data;
      if (pIVar4 == (Il2CppRGCTXData *)0x0) {
        func_0x00d58c34(pMVar5);
        pIVar4 = (pMVar5->field7_0x38).rgctx_data;
      }
      pIVar2 = pIVar4[2].klass;
      if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
        pIVar2 = (Il2CppClass *)func_0x00d58bd8();
      }
      if (*(int *)&(pIVar2->_2).field_0x1c == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pIVar2 = (pMVar5->field7_0x38).rgctx_data[2].klass;
      if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
        pIVar2 = (Il2CppClass *)func_0x00d58bd8();
      }
                    /* WARNING: Load size is inaccurate */
      pSVar1 = *pIVar2->static_fields;
    }
    return (System_Collections_Generic_IEnumerable_T__o *)pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ToHashSet<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF234C4 (file offset 0xF1F4C4)
// il2cpp signature: System_Collections_Generic_HashSet_R__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ToHashSet___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* enumerable, System_Func_T__R__o* valueSelector, const MethodInfo_F234C4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_HashSet_R__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__ToHashSet<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *enumerable,
          System_Func_T__R__o *valueSelector,MethodInfo_F234C4 *method)

{
  System_Collections_Generic_IEnumerable_TResult__o *collection;
  System_Collections_Generic_HashSet_R__o *__this;
  MethodInfo_F234C4_RGCTXs *pMVar1;
  Il2CppClass *pIVar2;
  
  pMVar1 = method->rgctx_data;
  if (pMVar1 == (MethodInfo_F234C4_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar1 = method->rgctx_data;
  }
  collection = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)enumerable,
                          (System_Func_TSource__TResult__o *)valueSelector,
                          (MethodInfo_F1D108 *)pMVar1->_2_System_Linq_Enumerable_Select_T__R_);
  pIVar2 = method->rgctx_data->_4_System_Collections_Generic_HashSet_R_;
  if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
    pIVar2 = (Il2CppClass *)func_0x00d58bd8(pIVar2);
  }
  __this = (System_Collections_Generic_HashSet_R__o *)il2cpp_codegen_object_new(pIVar2);
  System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_HashSet_T__o *)__this,
             (System_Collections_Generic_IEnumerable_T__o *)collection,
             (MethodInfo_FF8844 *)method->rgctx_data->_5_System_Collections_Generic_HashSet_R___ctor
            );
  return __this;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ToString<__Il2CppFullySharedGenericType>  @ VA 0xF2354C (file offset 0xF1F54C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ToString___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* enumerable, System_String_o* separator, const MethodInfo_F2354C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__ToString<__Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_T__o *enumerable,System_String_o *separator,
          MethodInfo_F2354C *method)

{
  System_String_o *pSVar1;
  MethodInfo_F2354C_RGCTXs *pMVar2;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F2354C_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar2 = method->rgctx_data;
  }
  pSVar1 = System_String__Join<__Il2CppFullySharedGenericType>
                     (separator,enumerable,(MethodInfo_F56CBC *)pMVar2->_1_System_String_Join_T_);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$TryCastValue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF2358C (file offset 0xF1F58C)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryCastValue___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IDictionary_TKey__object__o* dictionary, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o* result, const MethodInfo_F2358C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryCastValue<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
               (System_Collections_Generic_IDictionary_TKey__object__o *dictionary,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *result,
               MethodInfo_F2358C *method)

{
  ushort uVar1;
  long lVar2;
  bool bVar3;
  VirtualInvokeData *pVVar4;
  undefined8 uVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar6;
  Il2CppClass *pIVar7;
  MethodInfo *pMVar8;
  long lVar9;
  System_Collections_Generic_IDictionary_TKey__object__c *pSVar10;
  ulong uVar11;
  int32_t *piVar12;
  ulong uVar13;
  long lVar14;
  long *plVar15;
  undefined8 *puVar16;
  int iVar17;
  long lStack_a0;
  undefined4 uStack_98;
  undefined8 uStack_90;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_88;
  void *pvStack_80;
  char *pcStack_78;
  char cStack_6c;
  void *pvStack_68;
  
  pUVar6 = key.klass;
  lVar2 = tpidr_el0;
  pvStack_68 = *(void **)(lVar2 + 0x28);
  puVar16 = (undefined8 *)result[3].monitor;
  pUStack_88 = pUVar6;
  if (puVar16 == (undefined8 *)0x0) {
    func_0x00d58c34(result);
    puVar16 = (undefined8 *)result[3].monitor;
  }
  uVar13 = (ulong)*(uint *)(puVar16[4] + 0xfc);
  plVar15 = (long *)((long)&lStack_a0 - ((ulong)*(uint *)(puVar16[1] + 0xfc) + 0xf & 0x1fffffff0));
  lVar14 = (long)plVar15 - (uVar13 + 0xf & 0x1fffffff0);
  iVar17 = *(int *)(puVar16[1] + 0x28);
  uStack_90 = 0;
  uStack_98 = 0;
  if (-1 < iVar17) {
    pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff78;
  }
  func_0x01d1c5e0(plVar15,pUVar6);
  if (dictionary == (System_Collections_Generic_IDictionary_TKey__object__o *)0x0) {
    if (*(void **)(lVar2 + 0x28) == pvStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar7 = (Il2CppClass *)*puVar16;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
      iVar17 = *(int *)(*(long *)((long)result[3].monitor + 8) + 0x28);
    }
    if (-1 < iVar17) {
      plVar15 = (long *)*plVar15;
    }
    pSVar10 = dictionary->klass;
    uVar1._0_1_ = (pSVar10->_2).rank;
    uVar1._1_1_ = (pSVar10->_2).minimumAlignment;
    uVar11 = (ulong)uVar1;
    if (uVar11 != 0) {
      piVar12 = &((pSVar10->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == pIVar7) {
          pVVar4 = pSVar10->vtable + (*piVar12 + 7);
          goto LAB_00f236b8;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(dictionary,pIVar7,7);
LAB_00f236b8:
    pcStack_78 = (char *)&uStack_90;
    pMVar8 = pVVar4->method;
    pvStack_80 = plVar15;
    (*pMVar8->invoker_method)
              (pMVar8->virtualMethodPointer,pMVar8,dictionary,&stack0xffffffffffffff80,
               &stack0xffffffffffffff94);
    uVar5 = uStack_90;
    if (cStack_6c == '\0') {
      func_0x01d1c6c0(key.monitor,0,uVar13);
      bVar3 = false;
    }
    else {
      lVar9 = *(long *)((long)result[3].monitor + 0x20);
      if ((*(ushort *)(lVar9 + 0x135) & 1) == 0) {
        lVar9 = func_0x00d58bd8(lVar9);
      }
      uVar5 = func_0x00d216fc(uVar5,lVar9,lVar14);
      func_0x01d1c5e0(key.monitor,uVar5,uVar13);
      if ((*(ushort *)(*(long *)((long)result[3].monitor + 0x20) + 0x135) & 1) == 0) {
        func_0x00d58bd8();
      }
      bVar3 = true;
    }
    if (*(void **)(lVar2 + 0x28) == pvStack_68) {
      return bVar3;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$TryGetFirst<__Il2CppFullySharedGenericType>  @ VA 0xF23868 (file offset 0xF1F868)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetFirst___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o* result, const MethodInfo_F23868* method);

/* WARNING: Removing unreachable block (ram,0x00f23d34) */
/* WARNING: Removing unreachable block (ram,0x00f23d44) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetFirst<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *source,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *result,
               MethodInfo_F23868 *method)

{
  ushort uVar1;
  long lVar2;
  int iVar3;
  long *plVar4;
  undefined8 *puVar5;
  VirtualInvokeData *pVVar6;
  System_ArgumentNullException_o *__this;
  System_String_o *paramName;
  Il2CppClass *pIVar7;
  MethodInfo_F23868_RGCTXs *pMVar8;
  long lVar9;
  System_Collections_Generic_IEnumerable_T__c *pSVar10;
  ulong uVar11;
  int32_t *piVar12;
  int *piVar13;
  ulong uVar14;
  bool bVar15;
  long **pplVar16;
  long *aplStack_80 [2];
  long ***ppplStack_70;
  long **pplStack_68;
  long **pplStack_60;
  long lStack_58;
  
  lVar2 = tpidr_el0;
  lStack_58 = *(long *)(lVar2 + 0x28);
  pMVar8 = method->rgctx_data;
  if (pMVar8 == (MethodInfo_F23868_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar8 = method->rgctx_data;
    if (pMVar8 == (MethodInfo_F23868_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar8 = method->rgctx_data;
    }
  }
  uVar14 = (ulong)(pMVar8->_6_T->_2).actualSize;
  pplVar16 = (long **)((long)aplStack_80 - (uVar14 + 0xf & 0x1fffffff0));
  aplStack_80[1] = (long *)0x0;
  if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba68);
    __this = (System_ArgumentNullException_o *)il2cpp_codegen_object_new();
    paramName = (System_String_o *)
                il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_14636);
    if (*(long *)(lVar2 + 0x28) == lStack_58) {
      System_ArgumentNullException___ctor(__this,paramName,(MethodInfo *)0x0);
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(__this,method);
    }
    goto LAB_00f23dbc;
  }
  pIVar7 = pMVar8->_1_System_Collections_Generic_IList_T_;
  if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
    pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
  }
  plVar4 = (long *)il2cpp_codegen_isinst(source,pIVar7);
  if (plVar4 == (long *)0x0) {
    pIVar7 = method->rgctx_data->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
    }
    pSVar10 = source->klass;
    uVar1._0_1_ = (pSVar10->_2).rank;
    uVar1._1_1_ = (pSVar10->_2).minimumAlignment;
    uVar11 = (ulong)uVar1;
    if (uVar11 != 0) {
      piVar12 = &((pSVar10->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == pIVar7) {
          pVVar6 = pSVar10->vtable + *piVar12;
          goto LAB_00f23ac0;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar6 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar7,0);
LAB_00f23ac0:
    plVar4 = (long *)(*pVVar6->methodPtr)(source,pVVar6->method);
    pplStack_68 = aplStack_80 + 1;
    ppplStack_70 = (long ***)0x0;
    aplStack_80[1] = plVar4;
    if (plVar4 == (long *)0x0) {
      if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f23dbc;
    }
    lVar9 = *plVar4;
    uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
    if (uVar11 != 0) {
      piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
      do {
        if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
          puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
          goto LAB_00f23b34;
        }
        uVar11 = uVar11 - 1;
        piVar13 = piVar13 + 4;
      } while (uVar11 != 0);
    }
    puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede2e0,0);
LAB_00f23b34:
    uVar11 = (*(code *)*puVar5)(plVar4,puVar5[1]);
    plVar4 = aplStack_80[1];
    if ((uVar11 & 1) == 0) {
      bVar15 = false;
      iVar3 = 7;
    }
    else {
      if (aplStack_80[1] == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f23dbc;
      }
      pIVar7 = method->rgctx_data->_8_System_Collections_Generic_IEnumerator_T_;
      if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
        pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
      }
      lVar9 = *plVar4;
      uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
            lVar9 = lVar9 + (long)*piVar13 * 0x10 + 0x138;
            goto LAB_00f23bc4;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      lVar9 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f23bc4:
      lVar9 = *(long *)(lVar9 + 8);
      pplStack_60 = pplVar16;
      (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,plVar4,&pplStack_60,pplVar16);
      func_0x01d1c5e0(result,pplVar16,uVar14);
      if ((*(ushort *)&(method->rgctx_data->_6_T->_2).field_0x6d & 1) == 0) {
        func_0x00d58bd8();
      }
      bVar15 = true;
      iVar3 = 9;
    }
    plVar4 = aplStack_80[1];
    if (aplStack_80[1] != (long *)0x0) {
      lVar9 = *aplStack_80[1];
      uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(long *)(piVar13 + -2) == _DAT_01ede240) {
            puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
            goto LAB_00f23c74;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      puVar5 = (undefined8 *)
               il2cpp_codegen_get_interface_invoke_data(aplStack_80[1],_DAT_01ede240,0);
LAB_00f23c74:
      (*(code *)*puVar5)(plVar4,puVar5[1]);
    }
    if ((iVar3 == 7) || (iVar3 == 0)) goto LAB_00f23c90;
  }
  else {
    pIVar7 = method->rgctx_data->_2_System_Collections_Generic_ICollection_T_;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
    }
    lVar9 = *plVar4;
    uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
    if (uVar11 != 0) {
      piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
          puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
          goto LAB_00f239e0;
        }
        uVar11 = uVar11 - 1;
        piVar13 = piVar13 + 4;
      } while (uVar11 != 0);
    }
    puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f239e0:
    iVar3 = (*(code *)*puVar5)(plVar4,puVar5[1]);
    if (iVar3 < 1) {
LAB_00f23c90:
      func_0x01d1c6c0(result,0,uVar14);
      bVar15 = false;
    }
    else {
      pIVar7 = method->rgctx_data->_1_System_Collections_Generic_IList_T_;
      if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
        pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
      }
      pplStack_60 = (long **)((ulong)pplStack_60 & 0xffffffff00000000);
      lVar9 = *plVar4;
      uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
            lVar9 = lVar9 + (long)*piVar13 * 0x10 + 0x138;
            goto LAB_00f23a60;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      lVar9 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f23a60:
      ppplStack_70 = &pplStack_60;
      lVar9 = *(long *)(lVar9 + 8);
      pplStack_68 = pplVar16;
      (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,plVar4,aplStack_80 + 2,pplVar16);
      func_0x01d1c5e0(result,pplVar16,uVar14);
      if ((*(ushort *)&(method->rgctx_data->_6_T->_2).field_0x6d & 1) == 0) {
        func_0x00d58bd8();
      }
      bVar15 = true;
    }
  }
  if (*(long *)(lVar2 + 0x28) == lStack_58) {
    return bVar15;
  }
LAB_00f23dbc:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$TryGetFirst<__Il2CppFullySharedGenericType>  @ VA 0xF23DC4 (file offset 0xF1FDC4)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetFirst___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* enumerable, System_Predicate_T__o* predicate, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o* result, const MethodInfo_F23DC4* method);

/* WARNING: Removing unreachable block (ram,0x00f241ac) */
/* WARNING: Removing unreachable block (ram,0x00f241bc) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetFirst<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *enumerable,
               System_Predicate_T__o *predicate,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *result,
               MethodInfo_F23DC4 *method)

{
  ushort uVar1;
  long lVar2;
  long **pplVar3;
  VirtualInvokeData *pVVar4;
  undefined8 *puVar5;
  Il2CppClass *pIVar6;
  System_Collections_Generic_IEnumerable_T__c *pSVar7;
  long lVar8;
  long lVar9;
  ulong uVar10;
  int32_t *piVar11;
  int *piVar12;
  ulong uVar13;
  bool bVar14;
  int iVar15;
  long lVar16;
  undefined8 *puVar17;
  MethodInfo_F23DC4_RGCTXs *pMVar18;
  long ***appplStack_90 [3];
  long **pplStack_78;
  long lStack_70;
  long lStack_68;
  
  lVar2 = tpidr_el0;
  lStack_68 = *(long *)(lVar2 + 0x28);
  pMVar18 = method->rgctx_data;
  if (pMVar18 == (MethodInfo_F23DC4_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar18 = method->rgctx_data;
    if (pMVar18 == (MethodInfo_F23DC4_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar18 = method->rgctx_data;
    }
  }
  uVar13 = (ulong)(pMVar18->_4_T->_2).actualSize;
  uVar10 = uVar13 + 0xf & 0x1fffffff0;
  lVar9 = (long)appplStack_90 - uVar10;
  puVar17 = (undefined8 *)(lVar9 - uVar10);
  pplStack_78 = (long **)0x0;
  lVar16 = (long)puVar17 - uVar10;
  func_0x01d1c6c0(lVar16,0,uVar13);
  if (enumerable == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar6 = pMVar18->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
      pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
    }
    pSVar7 = enumerable->klass;
    uVar1._0_1_ = (pSVar7->_2).rank;
    uVar1._1_1_ = (pSVar7->_2).minimumAlignment;
    uVar10 = (ulong)uVar1;
    if (uVar10 != 0) {
      piVar11 = &((pSVar7->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == pIVar6) {
          pVVar4 = pSVar7->vtable + *piVar11;
          goto LAB_00f23ee4;
        }
        uVar10 = uVar10 - 1;
        piVar11 = piVar11 + 4;
      } while (uVar10 != 0);
    }
    pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(enumerable,pIVar6,0);
LAB_00f23ee4:
    pplStack_78 = (long **)(*pVVar4->methodPtr)(enumerable,pVVar4->method);
    appplStack_90[2] = (long ***)(appplStack_90 + 3);
    appplStack_90[1] = (long ***)0x0;
    do {
      pplVar3 = pplStack_78;
      if (pplStack_78 == (long **)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f24230;
      }
      lVar8 = (long)*pplStack_78;
      uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
      if (uVar10 != 0) {
        piVar12 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
        do {
          if (*(long *)(piVar12 + -2) == _DAT_01ede2e0) {
            puVar5 = (undefined8 *)(lVar8 + (long)*piVar12 * 0x10 + 0x138);
            goto LAB_00f23f58;
          }
          uVar10 = uVar10 - 1;
          piVar12 = piVar12 + 4;
        } while (uVar10 != 0);
      }
      puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede2e0,0);
LAB_00f23f58:
      uVar10 = (*(code *)*puVar5)(pplVar3,puVar5[1]);
      pplVar3 = pplStack_78;
      if ((uVar10 & 1) == 0) {
        bVar14 = false;
        iVar15 = 5;
        goto LAB_00f24098;
      }
      if (pplStack_78 == (long **)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f24230;
      }
      pIVar6 = method->rgctx_data->_2_System_Collections_Generic_IEnumerator_T_;
      if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
        pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
      }
      lVar8 = (long)*pplVar3;
      uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
      if (uVar10 != 0) {
        piVar12 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar12 + -2) == pIVar6) {
            lVar8 = lVar8 + (long)*piVar12 * 0x10 + 0x138;
            goto LAB_00f23fd8;
          }
          uVar10 = uVar10 - 1;
          piVar12 = piVar12 + 4;
        } while (uVar10 != 0);
      }
      lVar8 = il2cpp_codegen_get_interface_invoke_data(pplVar3,pIVar6,0);
LAB_00f23fd8:
      lVar8 = *(long *)(lVar8 + 8);
      lStack_70 = lVar9;
      (**(code **)(lVar8 + 0x10))(*(undefined8 *)(lVar8 + 8),lVar8,pplVar3,&lStack_70,lVar9);
      func_0x01d1c5e0(lVar16,lVar9,uVar13);
      func_0x01d1c5e0(puVar17,lVar9,uVar13);
      if (predicate == (System_Predicate_T__o *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f24230;
      }
      puVar5 = puVar17;
      if (-1 < (int)(method->rgctx_data->_4_T->_1).byval_arg.bits) {
        puVar5 = (undefined8 *)*puVar17;
      }
      uVar10 = (*(code *)(predicate->fields).super.super.invoke_impl)
                         ((predicate->fields).super.super.method_code,puVar5,
                          (predicate->fields).super.super.method);
    } while ((uVar10 & 1) == 0);
    func_0x01d1c5e0(lVar9,lVar16,uVar13);
    func_0x01d1c5e0(result,lVar16,uVar13);
    if ((*(ushort *)&(method->rgctx_data->_4_T->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    bVar14 = true;
    iVar15 = 4;
LAB_00f24098:
    pplVar3 = pplStack_78;
    if (pplStack_78 != (long **)0x0) {
      lVar9 = (long)*pplStack_78;
      uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar10 != 0) {
        piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(long *)(piVar12 + -2) == _DAT_01ede240) {
            puVar17 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
            goto LAB_00f240f8;
          }
          uVar10 = uVar10 - 1;
          piVar12 = piVar12 + 4;
        } while (uVar10 != 0);
      }
      puVar17 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pplStack_78,_DAT_01ede240,0);
LAB_00f240f8:
      (*(code *)*puVar17)(pplVar3,puVar17[1]);
    }
    if ((iVar15 == 5) || (iVar15 == 0)) {
      func_0x01d1c6c0(result,0,uVar13);
      bVar14 = false;
    }
    if (*(long *)(lVar2 + 0x28) == lStack_68) {
      return bVar14;
    }
  }
LAB_00f24230:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$TryGetLast<__Il2CppFullySharedGenericType>  @ VA 0xF24238 (file offset 0xF20238)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetLast___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o* result, const MethodInfo_F24238* method);

/* WARNING: Removing unreachable block (ram,0x00f2475c) */
/* WARNING: Removing unreachable block (ram,0x00f2476c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__TryGetLast<__Il2CppFullySharedGenericType>
               (System_Collections_Generic_IEnumerable_T__o *source,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *result,
               MethodInfo_F24238 *method)

{
  ushort uVar1;
  long lVar2;
  int iVar3;
  long *plVar4;
  undefined8 *puVar5;
  VirtualInvokeData *pVVar6;
  Il2CppClass *pIVar7;
  MethodInfo_F24238_RGCTXs *pMVar8;
  long lVar9;
  System_Collections_Generic_IEnumerable_T__c *pSVar10;
  ulong uVar11;
  int32_t *piVar12;
  int *piVar13;
  ulong uVar14;
  bool bVar15;
  long **pplVar16;
  long *aplStack_80 [2];
  long ***ppplStack_70;
  long **pplStack_68;
  long **pplStack_60;
  long lStack_58;
  
  lVar2 = tpidr_el0;
  lStack_58 = *(long *)(lVar2 + 0x28);
  pMVar8 = method->rgctx_data;
  if (pMVar8 == (MethodInfo_F24238_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    pMVar8 = method->rgctx_data;
    if (pMVar8 == (MethodInfo_F24238_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar8 = method->rgctx_data;
    }
  }
  uVar14 = (ulong)(pMVar8->_6_T->_2).actualSize;
  pplVar16 = (long **)((long)aplStack_80 - (uVar14 + 0xf & 0x1fffffff0));
  aplStack_80[1] = (long *)0x0;
  pIVar7 = pMVar8->_1_System_Collections_Generic_IList_T_;
  if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
    pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
  }
  plVar4 = (long *)il2cpp_codegen_isinst(source,pIVar7);
  if (plVar4 == (long *)0x0) {
    if (source == (System_Collections_Generic_IEnumerable_T__o *)0x0) {
      if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f247dc;
    }
    pIVar7 = method->rgctx_data->_0_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
    }
    pSVar10 = source->klass;
    uVar1._0_1_ = (pSVar10->_2).rank;
    uVar1._1_1_ = (pSVar10->_2).minimumAlignment;
    uVar11 = (ulong)uVar1;
    if (uVar11 != 0) {
      piVar12 = &((pSVar10->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == pIVar7) {
          pVVar6 = pSVar10->vtable + *piVar12;
          goto LAB_00f24494;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar6 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(source,pIVar7,0);
LAB_00f24494:
    plVar4 = (long *)(*pVVar6->methodPtr)(source,pVVar6->method);
    pplStack_68 = aplStack_80 + 1;
    ppplStack_70 = (long ***)0x0;
    aplStack_80[1] = plVar4;
    if (plVar4 == (long *)0x0) {
      if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f247dc;
    }
    lVar9 = *plVar4;
    uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
    if (uVar11 != 0) {
      piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
      do {
        if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
          puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
          goto LAB_00f24508;
        }
        uVar11 = uVar11 - 1;
        piVar13 = piVar13 + 4;
      } while (uVar11 != 0);
    }
    puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede2e0,0);
LAB_00f24508:
    uVar11 = (*(code *)*puVar5)(plVar4,puVar5[1]);
    if ((uVar11 & 1) == 0) {
      bVar15 = false;
      iVar3 = 3;
    }
    else {
      do {
        plVar4 = aplStack_80[1];
        if (aplStack_80[1] == (long *)0x0) {
          if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f247dc;
        }
        pIVar7 = method->rgctx_data->_8_System_Collections_Generic_IEnumerator_T_;
        if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
          pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
        }
        lVar9 = *plVar4;
        uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
        if (uVar11 != 0) {
          piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
              lVar9 = lVar9 + (long)*piVar13 * 0x10 + 0x138;
              goto LAB_00f24588;
            }
            uVar11 = uVar11 - 1;
            piVar13 = piVar13 + 4;
          } while (uVar11 != 0);
        }
        lVar9 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f24588:
        lVar9 = *(long *)(lVar9 + 8);
        pplStack_60 = pplVar16;
        (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,plVar4,&pplStack_60,pplVar16);
        func_0x01d1c5e0(result,pplVar16,uVar14);
        if ((*(ushort *)&(method->rgctx_data->_6_T->_2).field_0x6d & 1) == 0) {
          func_0x00d58bd8();
        }
        plVar4 = aplStack_80[1];
        if (aplStack_80[1] == (long *)0x0) {
          if (*(long *)(lVar2 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f247dc;
        }
        lVar9 = *aplStack_80[1];
        uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
        if (uVar11 != 0) {
          piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
          do {
            if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
              puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
              goto LAB_00f24620;
            }
            uVar11 = uVar11 - 1;
            piVar13 = piVar13 + 4;
          } while (uVar11 != 0);
        }
        puVar5 = (undefined8 *)
                 il2cpp_codegen_get_interface_invoke_data(aplStack_80[1],_DAT_01ede2e0,0);
LAB_00f24620:
        uVar11 = (*(code *)*puVar5)(plVar4,puVar5[1]);
      } while ((uVar11 & 1) != 0);
      bVar15 = true;
      iVar3 = 6;
    }
    plVar4 = aplStack_80[1];
    if (aplStack_80[1] != (long *)0x0) {
      lVar9 = *aplStack_80[1];
      uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(long *)(piVar13 + -2) == _DAT_01ede240) {
            puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
            goto LAB_00f246ac;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      puVar5 = (undefined8 *)
               il2cpp_codegen_get_interface_invoke_data(aplStack_80[1],_DAT_01ede240,0);
LAB_00f246ac:
      (*(code *)*puVar5)(plVar4,puVar5[1]);
    }
    if ((iVar3 == 3) || (iVar3 == 0)) goto LAB_00f246c8;
  }
  else {
    pIVar7 = method->rgctx_data->_2_System_Collections_Generic_ICollection_T_;
    if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
      pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
    }
    lVar9 = *plVar4;
    uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
    if (uVar11 != 0) {
      piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
          puVar5 = (undefined8 *)(lVar9 + (long)*piVar13 * 0x10 + 0x138);
          goto LAB_00f243b4;
        }
        uVar11 = uVar11 - 1;
        piVar13 = piVar13 + 4;
      } while (uVar11 != 0);
    }
    puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f243b4:
    iVar3 = (*(code *)*puVar5)(plVar4,puVar5[1]);
    if (iVar3 < 1) {
LAB_00f246c8:
      func_0x01d1c6c0(result,0,uVar14);
      bVar15 = false;
    }
    else {
      pIVar7 = method->rgctx_data->_1_System_Collections_Generic_IList_T_;
      if ((*(ushort *)&(pIVar7->_2).field_0x6d & 1) == 0) {
        pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
      }
      pplStack_60 = (long **)CONCAT44(pplStack_60._4_4_,iVar3 + -1);
      lVar9 = *plVar4;
      uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
      if (uVar11 != 0) {
        piVar13 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar13 + -2) == pIVar7) {
            lVar9 = lVar9 + (long)*piVar13 * 0x10 + 0x138;
            goto LAB_00f24434;
          }
          uVar11 = uVar11 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar11 != 0);
      }
      lVar9 = il2cpp_codegen_get_interface_invoke_data(plVar4,pIVar7,0);
LAB_00f24434:
      ppplStack_70 = &pplStack_60;
      lVar9 = *(long *)(lVar9 + 8);
      pplStack_68 = pplVar16;
      (**(code **)(lVar9 + 0x10))(*(undefined8 *)(lVar9 + 8),lVar9,plVar4,aplStack_80 + 2,pplVar16);
      func_0x01d1c5e0(result,pplVar16,uVar14);
      if ((*(ushort *)&(method->rgctx_data->_6_T->_2).field_0x6d & 1) == 0) {
        func_0x00d58bd8();
      }
      bVar15 = true;
    }
  }
  if (*(long *)(lVar2 + 0x28) == lStack_58) {
    return bVar15;
  }
LAB_00f247dc:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ZipDefaults<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF247E4 (file offset 0xF207E4)
// il2cpp signature: System_Collections_Generic_IEnumerable_Tuple_TFirst__TSecond___o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_TFirst__o* first, System_Collections_Generic_IEnumerable_TSecond__o* second, const MethodInfo_F247E4* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_Tuple_TFirst__TSecond___o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_TFirst__o *first,
          System_Collections_Generic_IEnumerable_TSecond__o *second,MethodInfo_F247E4 *method)

{
  Il2CppClass *pIVar1;
  System_Collections_Generic_IEnumerable_TResult__o *pSVar2;
  MethodInfo_F247E4_RGCTXs *pMVar3;
  System_Func_TFirst__TSecond__TResult__o *resultSelector;
  
  pMVar3 = method->rgctx_data;
  if (pMVar3 == (MethodInfo_F247E4_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490);
    pMVar3 = method->rgctx_data;
    if (pMVar3 == (MethodInfo_F247E4_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar3 = method->rgctx_data;
    }
  }
  pIVar1 = pMVar3->_4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
  }
  if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pIVar1 = method->rgctx_data->
           _4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
  }
  resultSelector = *(System_Func_TFirst__TSecond__TResult__o **)((long)pIVar1->static_fields + 8);
  if (resultSelector == (System_Func_TFirst__TSecond__TResult__o *)0x0) {
    pIVar1 = method->rgctx_data->
             _4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pMVar3 = method->rgctx_data;
    if ((*(ushort *)
          &(pMVar3->_4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_->
           _2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pMVar3 = method->rgctx_data;
    }
    pIVar1 = pMVar3->_3_System_Func_TFirst__TSecond__Tuple_TFirst__TSecond__;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
    }
    resultSelector = (System_Func_TFirst__TSecond__TResult__o *)il2cpp_codegen_object_new(pIVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              ();
    pIVar1 = method->rgctx_data->
             _4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    *(System_Func_TFirst__TSecond__TResult__o **)((long)pIVar1->static_fields + 8) = resultSelector;
    if ((*(ushort *)
          &(method->rgctx_data->
            _4_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond_->_2).
           field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
  }
  if (*(int *)(_DAT_01edd490 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar2 = EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                     (first,second,resultSelector,
                      (MethodInfo_F2495C *)
                      method->rgctx_data->
                      _7_EuphoriaGames_DeathPark_Utils_EnumerableExtension_ZipDefaults_TFirst__TSecond__Tuple_TFirst__TSecond__
                     );
  return (System_Collections_Generic_IEnumerable_Tuple_TFirst__TSecond___o *)pSVar2;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension$$ZipDefaults<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>  @ VA 0xF2495C (file offset 0xF2095C)
// il2cpp signature: System_Collections_Generic_IEnumerable_TResult__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_TFirst__o* first, System_Collections_Generic_IEnumerable_TSecond__o* second, System_Func_TFirst__TSecond__TResult__o* resultSelector, const MethodInfo_F2495C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_TResult__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
          (System_Collections_Generic_IEnumerable_TFirst__o *first,
          System_Collections_Generic_IEnumerable_TSecond__o *second,
          System_Func_TFirst__TSecond__TResult__o *resultSelector,MethodInfo_F2495C *method)

{
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
  *__this;
  undefined8 *puVar1;
  MethodInfo_F2495C_RGCTXs *pMVar2;
  void *pvVar3;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F2495C_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar2 = method->rgctx_data;
  }
  if ((*(ushort *)
        &(pMVar2->
          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
         ->_2).field_0x6d & 1) == 0) {
    func_0x00d58bd8();
  }
  __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
            *)il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (__this,-2,
             (MethodInfo_F8604C *)
             method->rgctx_data->
             _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult___ctor
            );
  if (__this != (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                 *)0x0) {
    pvVar3 = (method->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar3 + 0x80,8);
    puVar1 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,(long)pvVar3 + 0x80);
    *puVar1 = first;
    pvVar3 = (method->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar3 + 0xc0,8);
    puVar1 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,(long)pvVar3 + 0xc0);
    *puVar1 = second;
    pvVar3 = (method->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar3 + 0x100,8);
    puVar1 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,(long)pvVar3 + 0x100);
    *puVar1 = resultSelector;
    return (System_Collections_Generic_IEnumerable_TResult__o *)__this;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__15<__Il2CppFullySharedGenericType>$$.cctor  @ VA 0xF6DF8C (file offset 0xF69F8C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15___Il2CppFullySharedGenericType____cctor (const MethodInfo_F6DF8C* method);

/* WARNING: Possible PIC construction at 0x00f6dfa8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6dfe0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e000: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e034: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00d58c10: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00d58c14) */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__15<__Il2CppFullySharedGenericType>___cctor
               (MethodInfo_F6DF8C *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppClass *pIVar3;
  Il2CppObject *__this;
  Il2CppClass *pIVar4;
  Il2CppClass *unaff_x19;
  undefined8 unaff_x30;
  undefined1 auVar5 [16];
  
  pIVar3 = (Il2CppClass *)method->klass;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    unaff_x30 = 0xf6dfac;
    register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
    unaff_x19 = (Il2CppClass *)method;
  }
  else {
    if ((*(ushort *)&(pIVar3->rgctx_data->klass->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    __this = (Il2CppObject *)il2cpp_codegen_object_new();
    if ((*(ushort *)&(((Il2CppClass *)method->klass)->_2).field_0x6d & 1) == 0) {
      unaff_x30 = 0xf6dfe4;
      register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
      pIVar3 = (Il2CppClass *)method->klass;
      unaff_x19 = (Il2CppClass *)method;
    }
    else {
      System_Object___ctor(__this,(MethodInfo *)0x0);
      pIVar3 = (Il2CppClass *)method->klass;
      if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
        unaff_x30 = 0xf6e004;
        register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
        unaff_x19 = (Il2CppClass *)method;
      }
      else {
        pIVar4 = pIVar3->rgctx_data[2].klass;
        if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
          pIVar4 = (Il2CppClass *)func_0x00d58bd8();
        }
        pIVar3 = (Il2CppClass *)method->klass;
        *(Il2CppObject **)pIVar4->static_fields = __this;
        if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
          unaff_x30 = 0xf6e038;
          register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
          unaff_x19 = (Il2CppClass *)method;
        }
        else {
          pIVar3 = pIVar3->rgctx_data[2].klass;
          if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) != 0) {
            return;
          }
        }
      }
    }
  }
  while( true ) {
    *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
    *(Il2CppClass **)((long)register0x00000008 + -8) = unaff_x19;
    func_0x00d80abc();
    lVar1._0_4_ = (pIVar3->_2).initializationExceptionGCHandle;
    lVar1._4_4_ = (pIVar3->_2).cctor_started;
    if (lVar1 == 0) {
      return;
    }
    uVar2 = func_0x00d23244();
    auVar5 = func_0x00d684d0(uVar2,0);
    unaff_x19 = auVar5._0_8_;
    *(undefined8 *)((long)register0x00000008 + -0x20) = 0xd58c04;
    *(Il2CppClass **)((long)register0x00000008 + -0x18) = pIVar3;
    if ((auVar5 & (undefined1  [16])0x1) == (undefined1  [16])0x0) break;
    unaff_x30 = 0xd58c14;
    register0x00000008 = (BADSPACEBASE *)((long)register0x00000008 + -0x20);
    pIVar3 = unaff_x19;
  }
  func_0x00d80abc();
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__15<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF6E064 (file offset 0xF6A064)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15___Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o* __this, const MethodInfo_F6E064* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__15<__Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o *__this,
               MethodInfo_F6E064 *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__15<__Il2CppFullySharedGenericType>$$<Chunk>b__15_0  @ VA 0xF6E06C (file offset 0xF6A06C)
// il2cpp signature: __f__AnonymousType0_int__T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15___Il2CppFullySharedGenericType____Chunk_b__15_0 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o x, int32_t i, const MethodInfo_F6E06C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

__f__AnonymousType0_int__T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__15<__Il2CppFullySharedGenericType>__<Chunk>b__15_0
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o *__this,
          Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o x,int32_t i,
          MethodInfo_F6E06C *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  long lVar2;
  __f__AnonymousType0_int__T__o *__this_00;
  MethodInfo_F75704 *in_x5;
  long lVar3;
  ulong uVar4;
  void *pvVar5;
  ulong uVar6;
  long *plVar7;
  long lVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Index;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Value;
  long lStack_70;
  undefined1 auStack_68 [16];
  char *pcStack_58;
  
  auStack_68._0_8_ = x.klass;
  lVar2 = tpidr_el0;
  pcStack_58 = *(char **)(lVar2 + 0x28);
  lVar8 = *(long *)(*(long *)((ulong)(uint)i + 0x20) + 0xc0);
  lVar3 = *(long *)(lVar8 + 0x18);
  uVar6 = (ulong)*(uint *)(lVar3 + 0xfc);
  uVar4 = uVar6 + 0xf & 0x1fffffff0;
  plVar7 = (long *)((long)&lStack_70 - uVar4);
  pvVar5 = (void *)((long)plVar7 - uVar4);
  pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_68._0_8_;
  if (-1 < *(int *)(lVar3 + 0x28)) {
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_68;
  }
  func_0x01d1c5e0(plVar7,pUVar1,uVar6);
  if ((*(ushort *)(*(long *)(lVar8 + 0x20) + 0x135) & 1) == 0) {
    func_0x00d58bd8();
  }
  __this_00 = (__f__AnonymousType0_int__T__o *)il2cpp_codegen_object_new();
  lVar3 = *(long *)(*(long *)((ulong)(uint)i + 0x20) + 0xc0);
  if (*(int *)(*(long *)(lVar3 + 0x18) + 0x28) < 0) {
    func_0x01d1c5e0(pvVar5,plVar7,uVar6);
  }
  else {
    pvVar5 = (void *)*plVar7;
  }
  Value.klass = *(Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)(lVar3 + 0x28);
  Index.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_68 + 0xc);
  Index.monitor = pvVar5;
  Value.monitor = method;
  auStack_68._12_4_ = (int)x.monitor;
  <>f__AnonymousType0<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((__f__AnonymousType0__Index_j__TPar___Value_j__TPar__o *)__this_00,Index,Value,in_x5);
  if (*(char **)(lVar2 + 0x28) == pcStack_58) {
    return __this_00;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__15<__Il2CppFullySharedGenericType>$$<Chunk>b__15_2  @ VA 0xF6E180 (file offset 0xF6A180)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array* EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15___Il2CppFullySharedGenericType____Chunk_b__15_2 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o* __this, System_Linq_IGrouping_int____f__AnonymousType0_int__T___o* x, const MethodInfo_F6E180* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__15<__Il2CppFullySharedGenericType>__<Chunk>b__15_2
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o *__this,
          System_Linq_IGrouping_int____f__AnonymousType0_int__T___o *x,MethodInfo_F6E180 *method)

{
  Il2CppClass *pIVar1;
  System_Collections_Generic_IEnumerable_TResult__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar2;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__c *pEVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__RGCTXs *pEVar4;
  System_Func_TSource__TResult__o *selector;
  
  pIVar1 = method->klass->rgctx_data->
           _2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
  }
  if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar3 = method->klass;
  pIVar1 = pEVar3->rgctx_data->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
  if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
    pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    pEVar3 = method->klass;
  }
  selector = *(System_Func_TSource__TResult__o **)((long)pIVar1->static_fields + 0x10);
  if (selector == (System_Func_TSource__TResult__o *)0x0) {
    pIVar1 = pEVar3->rgctx_data->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
    }
    if (*(int *)&(pIVar1->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pEVar4 = method->klass->rgctx_data;
    if ((*(ushort *)
          &(pEVar4->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).field_0x6d
        & 1) == 0) {
      func_0x00d58bd8();
      pEVar4 = method->klass->rgctx_data;
    }
    pIVar1 = pEVar4->_7_System_Func___f__AnonymousType0_int__T___T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8(pIVar1);
    }
    selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(pIVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    pEVar3 = method->klass;
    pEVar4 = pEVar3->rgctx_data;
    pIVar1 = pEVar4->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_;
    if ((*(ushort *)&(pIVar1->_2).field_0x6d & 1) == 0) {
      pIVar1 = (Il2CppClass *)func_0x00d58bd8();
      pEVar3 = method->klass;
      pEVar4 = pEVar3->rgctx_data;
    }
    *(System_Func_TSource__TResult__o **)((long)pIVar1->static_fields + 0x10) = selector;
    if ((*(ushort *)
          &(pEVar4->_2_EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T_->_2).field_0x6d
        & 1) == 0) {
      func_0x00d58bd8();
      pEVar3 = method->klass;
    }
  }
  source = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)x,selector,
                      (MethodInfo_F1D108 *)
                      pEVar3->rgctx_data->
                      _10_System_Linq_Enumerable_Select___f__AnonymousType0_int__T___T_);
  pUVar2 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source,
                      (MethodInfo_F1F8C0 *)
                      method->klass->rgctx_data->_13_System_Linq_Enumerable_ToArray_T_);
  return pUVar2;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__15<__Il2CppFullySharedGenericType>$$<Chunk>b__15_3  @ VA 0xF6E2E8 (file offset 0xF6A2E8)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15___Il2CppFullySharedGenericType____Chunk_b__15_3 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o* __this, __f__AnonymousType0_int__T__o* v, const MethodInfo_F6E2E8* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__15<__Il2CppFullySharedGenericType>__<Chunk>b__15_3
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o *__this,
          __f__AnonymousType0_int__T__o *v,MethodInfo_F6E2E8 *method)

{
  undefined4 uVar1;
  long lVar2;
  undefined8 uVar3;
  long in_x3;
  long lVar4;
  long *plVar5;
  ulong uVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  undefined1 auStack_50 [8];
  long lStack_48;
  
  lVar2 = tpidr_el0;
  lStack_48 = *(long *)(lVar2 + 0x28);
  lVar4 = *(long *)(*(long *)(in_x3 + 0x20) + 0xc0);
  uVar6 = (ulong)*(uint *)(*(long *)(lVar4 + 0x18) + 0xfc);
  if (v == (__f__AnonymousType0_int__T__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    plVar5 = *(long **)(*(long *)(*(long *)(lVar4 + 0x78) + 0x20) + 0xc0);
    uVar1 = *(undefined4 *)(plVar5[2] + 0xfc);
    uVar3 = il2cpp_codegen_get_instance_field_address(v,*(long *)(*plVar5 + 0x80) + 0x20);
    func_0x01d1c5e0(auStack_50 + -(uVar6 + 0xf & 0x1fffffff0),uVar3,uVar1);
    UVar7 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
            func_0x01d1c5e0(method,auStack_50 + -(uVar6 + 0xf & 0x1fffffff0),uVar6);
    __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__15_T__o *)UVar7.klass;
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
      return UVar7;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail(__this);
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__1<__Il2CppFullySharedGenericType>$$.cctor  @ VA 0xF6E3C0 (file offset 0xF6A3C0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1___Il2CppFullySharedGenericType____cctor (const MethodInfo_F6E3C0* method);

/* WARNING: Possible PIC construction at 0x00f6e3dc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e414: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e434: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e468: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00d58c10: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00d58c14) */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__1<__Il2CppFullySharedGenericType>___cctor
               (MethodInfo_F6E3C0 *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppClass *pIVar3;
  Il2CppObject *__this;
  Il2CppClass *pIVar4;
  Il2CppClass *unaff_x19;
  undefined8 unaff_x30;
  undefined1 auVar5 [16];
  
  pIVar3 = (Il2CppClass *)method->klass;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    unaff_x30 = 0xf6e3e0;
    register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
    unaff_x19 = (Il2CppClass *)method;
  }
  else {
    if ((*(ushort *)&(pIVar3->rgctx_data->klass->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    __this = (Il2CppObject *)il2cpp_codegen_object_new();
    if ((*(ushort *)&(((Il2CppClass *)method->klass)->_2).field_0x6d & 1) == 0) {
      unaff_x30 = 0xf6e418;
      register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
      pIVar3 = (Il2CppClass *)method->klass;
      unaff_x19 = (Il2CppClass *)method;
    }
    else {
      System_Object___ctor(__this,(MethodInfo *)0x0);
      pIVar3 = (Il2CppClass *)method->klass;
      if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
        unaff_x30 = 0xf6e438;
        register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
        unaff_x19 = (Il2CppClass *)method;
      }
      else {
        pIVar4 = pIVar3->rgctx_data[2].klass;
        if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
          pIVar4 = (Il2CppClass *)func_0x00d58bd8();
        }
        pIVar3 = (Il2CppClass *)method->klass;
        *(Il2CppObject **)pIVar4->static_fields = __this;
        if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
          unaff_x30 = 0xf6e46c;
          register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
          unaff_x19 = (Il2CppClass *)method;
        }
        else {
          pIVar3 = pIVar3->rgctx_data[2].klass;
          if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) != 0) {
            return;
          }
        }
      }
    }
  }
  while( true ) {
    *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
    *(Il2CppClass **)((long)register0x00000008 + -8) = unaff_x19;
    func_0x00d80abc();
    lVar1._0_4_ = (pIVar3->_2).initializationExceptionGCHandle;
    lVar1._4_4_ = (pIVar3->_2).cctor_started;
    if (lVar1 == 0) {
      return;
    }
    uVar2 = func_0x00d23244();
    auVar5 = func_0x00d684d0(uVar2,0);
    unaff_x19 = auVar5._0_8_;
    *(undefined8 *)((long)register0x00000008 + -0x20) = 0xd58c04;
    *(Il2CppClass **)((long)register0x00000008 + -0x18) = pIVar3;
    if ((auVar5 & (undefined1  [16])0x1) == (undefined1  [16])0x0) break;
    unaff_x30 = 0xd58c14;
    register0x00000008 = (BADSPACEBASE *)((long)register0x00000008 + -0x20);
    pIVar3 = unaff_x19;
  }
  func_0x00d80abc();
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__1<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF6E498 (file offset 0xF6A498)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1___Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T__o* __this, const MethodInfo_F6E498* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__1<__Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T__o *__this,
               MethodInfo_F6E498 *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__1<__Il2CppFullySharedGenericType>$$<Shuffle>b__1_0  @ VA 0xF6E4A0 (file offset 0xF6A4A0)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1___Il2CppFullySharedGenericType____Shuffle_b__1_0 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o __, const MethodInfo_F6E4A0* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__1<__Il2CppFullySharedGenericType>__<Shuffle>b__1_0
                  (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__1_T__o *__this,
                  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o __,
                  MethodInfo_F6E4A0 *method)

{
  int32_t iVar1;
  long *plVar2;
  
  if ((bRam000000000205ad0e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490,__.klass,__.monitor);
    bRam000000000205ad0e = 1;
  }
  if (*(int *)(_DAT_01edd490 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  plVar2 = (long *)**(long **)(_DAT_01edd490 + 0xb8);
  if (plVar2 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00f6e500. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    iVar1 = (**(code **)(*plVar2 + 0x188))(plVar2,*(undefined8 *)(*plVar2 + 400));
    return iVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__22<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$.cctor  @ VA 0xF6E650 (file offset 0xF6A650)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____cctor (const MethodInfo_F6E650* method);

/* WARNING: Possible PIC construction at 0x00f6e66c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e6a4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e6c4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6e6f8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00d58c10: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00d58c14) */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__22<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___cctor
               (MethodInfo_F6E650 *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppClass *pIVar3;
  Il2CppObject *__this;
  Il2CppClass *pIVar4;
  Il2CppClass *unaff_x19;
  undefined8 unaff_x30;
  undefined1 auVar5 [16];
  
  pIVar3 = (Il2CppClass *)method->klass;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    unaff_x30 = 0xf6e670;
    register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
    unaff_x19 = (Il2CppClass *)method;
  }
  else {
    if ((*(ushort *)&(pIVar3->rgctx_data->klass->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    __this = (Il2CppObject *)il2cpp_codegen_object_new();
    if ((*(ushort *)&(((Il2CppClass *)method->klass)->_2).field_0x6d & 1) == 0) {
      unaff_x30 = 0xf6e6a8;
      register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
      pIVar3 = (Il2CppClass *)method->klass;
      unaff_x19 = (Il2CppClass *)method;
    }
    else {
      System_Object___ctor(__this,(MethodInfo *)0x0);
      pIVar3 = (Il2CppClass *)method->klass;
      if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
        unaff_x30 = 0xf6e6c8;
        register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
        unaff_x19 = (Il2CppClass *)method;
      }
      else {
        pIVar4 = pIVar3->rgctx_data[2].klass;
        if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
          pIVar4 = (Il2CppClass *)func_0x00d58bd8();
        }
        pIVar3 = (Il2CppClass *)method->klass;
        *(Il2CppObject **)pIVar4->static_fields = __this;
        if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
          unaff_x30 = 0xf6e6fc;
          register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
          unaff_x19 = (Il2CppClass *)method;
        }
        else {
          pIVar3 = pIVar3->rgctx_data[2].klass;
          if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) != 0) {
            return;
          }
        }
      }
    }
  }
  while( true ) {
    *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
    *(Il2CppClass **)((long)register0x00000008 + -8) = unaff_x19;
    func_0x00d80abc();
    lVar1._0_4_ = (pIVar3->_2).initializationExceptionGCHandle;
    lVar1._4_4_ = (pIVar3->_2).cctor_started;
    if (lVar1 == 0) {
      return;
    }
    uVar2 = func_0x00d23244();
    auVar5 = func_0x00d684d0(uVar2,0);
    unaff_x19 = auVar5._0_8_;
    *(undefined8 *)((long)register0x00000008 + -0x20) = 0xd58c04;
    *(Il2CppClass **)((long)register0x00000008 + -0x18) = pIVar3;
    if ((auVar5 & (undefined1  [16])0x1) == (undefined1  [16])0x0) break;
    unaff_x30 = 0xd58c14;
    register0x00000008 = (BADSPACEBASE *)((long)register0x00000008 + -0x20);
    pIVar3 = unaff_x19;
  }
  func_0x00d80abc();
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__22<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF6E728 (file offset 0xF6A728)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond__o* __this, const MethodInfo_F6E728* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__22<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond__o *__this
               ,MethodInfo_F6E728 *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__22<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<ZipDefaults>b__22_0  @ VA 0xF6E730 (file offset 0xF6A730)
// il2cpp signature: System_Tuple_TFirst__TSecond__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____ZipDefaults_b__22_0 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item1, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item2, const MethodInfo_F6E730* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Tuple_TFirst__TSecond__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__22<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<ZipDefaults>b__22_0
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__22_TFirst__TSecond__o *__this,
          Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item1,
          Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item2,MethodInfo_F6E730 *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  undefined1 *puVar2;
  System_Tuple_TFirst__TSecond__o *__this_00;
  void *pvVar3;
  ulong uVar4;
  ulong uVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar6;
  void *pvVar7;
  long *plVar8;
  ulong uVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item1_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item2_00;
  undefined1 auStack_80 [24];
  long lStack_68;
  
  pvVar3 = item2.monitor;
  auStack_80._16_8_ = item1.klass;
  auStack_80._0_8_ = tpidr_el0;
  lStack_68 = *(long *)(auStack_80._0_8_ + 0x28);
  lVar12 = *(long *)((long)((item2.klass)->_1).byval_arg.data + 0xc0);
  lVar11 = *(long *)(lVar12 + 0x20);
  uVar9 = (ulong)*(uint *)(*(long *)(lVar12 + 0x18) + 0xfc);
  uVar5 = (ulong)*(uint *)(lVar11 + 0xfc);
  uVar4 = uVar9 + 0xf & 0x1fffffff0;
  plVar10 = (long *)(auStack_80 + -uVar4);
  pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)((long)plVar10 - uVar4);
  uVar4 = uVar5 + 0xf & 0x1fffffff0;
  plVar8 = (long *)((long)pUVar6 - uVar4);
  pvVar7 = (void *)((long)plVar8 - uVar4);
  pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_80._16_8_;
  if (-1 < *(int *)(*(long *)(lVar12 + 0x18) + 0x28)) {
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_80 + 0x10);
  }
  auStack_80._8_8_ = item1.monitor;
  func_0x01d1c5e0(plVar10,pUVar1,uVar9);
  puVar2 = (undefined1 *)item1.monitor;
  if (-1 < *(int *)(lVar11 + 0x28)) {
    puVar2 = auStack_80 + 8;
  }
  func_0x01d1c5e0(plVar8,puVar2,uVar5);
  if ((*(ushort *)(*(long *)(lVar12 + 0x28) + 0x135) & 1) == 0) {
    func_0x00d58bd8();
  }
  __this_00 = (System_Tuple_TFirst__TSecond__o *)il2cpp_codegen_object_new();
  lVar11 = *(long *)((long)((item2.klass)->_1).byval_arg.data + 0xc0);
  if (*(int *)(*(long *)(lVar11 + 0x18) + 0x28) < 0) {
    func_0x01d1c5e0(pUVar6,plVar10,uVar9);
  }
  else {
    pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)*plVar10;
  }
  if (*(int *)(*(long *)(lVar11 + 0x20) + 0x28) < 0) {
    func_0x01d1c5e0(pvVar7,plVar8,uVar5);
  }
  else {
    pvVar7 = (void *)*plVar8;
  }
  item2_00.klass = *(Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)(lVar11 + 0x30);
  item1_00.monitor = pvVar7;
  item1_00.klass = pUVar6;
  item2_00.monitor = pvVar3;
  System_Tuple<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Tuple_T1__T2__o *)__this_00,item1_00,item2_00,(MethodInfo_107A2A4 *)method);
  if (*(long *)(auStack_80._0_8_ + 0x28) == lStack_68) {
    return __this_00;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__8<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$.cctor  @ VA 0xF6F3D0 (file offset 0xF6B3D0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____cctor (const MethodInfo_F6F3D0* method);

/* WARNING: Possible PIC construction at 0x00f6f3ec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6f424: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6f444: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00f6f478: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00d58c10: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00d58c14) */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__8<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___cctor
               (MethodInfo_F6F3D0 *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppClass *pIVar3;
  Il2CppObject *__this;
  Il2CppClass *pIVar4;
  Il2CppClass *unaff_x19;
  undefined8 unaff_x30;
  undefined1 auVar5 [16];
  
  pIVar3 = (Il2CppClass *)method->klass;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    unaff_x30 = 0xf6f3f0;
    register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
    unaff_x19 = (Il2CppClass *)method;
  }
  else {
    if ((*(ushort *)&(pIVar3->rgctx_data->klass->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    __this = (Il2CppObject *)il2cpp_codegen_object_new();
    if ((*(ushort *)&(((Il2CppClass *)method->klass)->_2).field_0x6d & 1) == 0) {
      unaff_x30 = 0xf6f428;
      register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
      pIVar3 = (Il2CppClass *)method->klass;
      unaff_x19 = (Il2CppClass *)method;
    }
    else {
      System_Object___ctor(__this,(MethodInfo *)0x0);
      pIVar3 = (Il2CppClass *)method->klass;
      if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
        unaff_x30 = 0xf6f448;
        register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
        unaff_x19 = (Il2CppClass *)method;
      }
      else {
        pIVar4 = pIVar3->rgctx_data[2].klass;
        if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
          pIVar4 = (Il2CppClass *)func_0x00d58bd8();
        }
        pIVar3 = (Il2CppClass *)method->klass;
        *(Il2CppObject **)pIVar4->static_fields = __this;
        if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
          unaff_x30 = 0xf6f47c;
          register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
          unaff_x19 = (Il2CppClass *)method;
        }
        else {
          pIVar3 = pIVar3->rgctx_data[2].klass;
          if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) != 0) {
            return;
          }
        }
      }
    }
  }
  while( true ) {
    *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
    *(Il2CppClass **)((long)register0x00000008 + -8) = unaff_x19;
    func_0x00d80abc();
    lVar1._0_4_ = (pIVar3->_2).initializationExceptionGCHandle;
    lVar1._4_4_ = (pIVar3->_2).cctor_started;
    if (lVar1 == 0) {
      return;
    }
    uVar2 = func_0x00d23244();
    auVar5 = func_0x00d684d0(uVar2,0);
    unaff_x19 = auVar5._0_8_;
    *(undefined8 *)((long)register0x00000008 + -0x20) = 0xd58c04;
    *(Il2CppClass **)((long)register0x00000008 + -0x18) = pIVar3;
    if ((auVar5 & (undefined1  [16])0x1) == (undefined1  [16])0x0) break;
    unaff_x30 = 0xd58c14;
    register0x00000008 = (BADSPACEBASE *)((long)register0x00000008 + -0x20);
    pIVar3 = unaff_x19;
  }
  func_0x00d80abc();
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__8<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF6F4A8 (file offset 0xF6B4A8)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o* __this, const MethodInfo_F6F4A8* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__8<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o *__this,
               MethodInfo_F6F4A8 *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__8<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<Merge>b__8_0  @ VA 0xF6F4B0 (file offset 0xF6B4B0)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Merge_b__8_0 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o* __this, System_Collections_Generic_KeyValuePair_TKey__TValue__o pair, const MethodInfo_F6F4B0* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__8<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<Merge>b__8_0
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o *__this,
          System_Collections_Generic_KeyValuePair_TKey__TValue__o pair,MethodInfo_F6F4B0 *method)

{
  uint32_t uVar1;
  ushort uVar2;
  long lVar3;
  undefined8 uVar4;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__RGCTXs *pEVar5;
  Il2CppClass *pIVar6;
  Il2CppClass *pIVar7;
  ulong uVar8;
  MethodInfo *pMVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar10;
  undefined1 auStack_50 [8];
  long lStack_48;
  
  lVar3 = tpidr_el0;
  lStack_48 = *(long *)(lVar3 + 0x28);
  pEVar5 = method->klass->rgctx_data;
  uVar8 = (ulong)(pEVar5->_6_TKey->_2).actualSize;
  pMVar9 = pEVar5->_4_System_Collections_Generic_KeyValuePair_TKey__TValue__get_Key;
  pIVar6 = pMVar9->klass;
  uVar2 = *(ushort *)&(pIVar6->_2).field_0x6d;
  pIVar7 = pIVar6;
  if ((uVar2 & 1) == 0) {
    pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
    pIVar7 = pMVar9->klass;
    uVar2 = *(ushort *)&(pIVar7->_2).field_0x6d;
  }
  uVar1 = (pIVar6->rgctx_data->klass->_2).actualSize;
  if ((uVar2 & 1) == 0) {
    pIVar7 = (Il2CppClass *)func_0x00d58bd8(pIVar7);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (pair.fields.key,((pIVar7->rgctx_data[1].klass)->_1).fields);
  func_0x01d1c5e0(auStack_50 + -(uVar8 + 0xf & 0x1fffffff0),uVar4,uVar1);
  UVar10 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
           func_0x01d1c5e0(pair.fields.value,auStack_50 + -(uVar8 + 0xf & 0x1fffffff0),uVar8);
  if (*(long *)(lVar3 + 0x28) != lStack_48) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  return UVar10;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__8<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<Merge>b__8_1  @ VA 0xF6F5AC (file offset 0xF6B5AC)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Merge_b__8_1 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o* __this, System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___o* pairs, const MethodInfo_F6F5AC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__8<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<Merge>b__8_1
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o *__this,
          System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___o *pairs,MethodInfo_F6F5AC *method
          )

{
  ushort uVar1;
  long lVar2;
  VirtualInvokeData *pVVar3;
  Il2CppClass *pIVar4;
  MethodInfo *pMVar5;
  long in_x3;
  long lVar6;
  System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___c *pSVar7;
  ulong uVar8;
  int32_t *piVar9;
  ulong uVar10;
  void *pvVar11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar12;
  void *pvStack_50;
  long lStack_48;
  
  lVar2 = tpidr_el0;
  lStack_48 = *(long *)(lVar2 + 0x28);
  lVar6 = *(long *)(*(long *)(in_x3 + 0x20) + 0xc0);
  uVar10 = (ulong)*(uint *)(*(long *)(lVar6 + 0x30) + 0xfc);
  pvVar11 = (void *)((long)&pvStack_50 - (uVar10 + 0xf & 0x1fffffff0));
  if (pairs == (System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    pIVar4 = *(Il2CppClass **)(lVar6 + 0x38);
    if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
      pIVar4 = (Il2CppClass *)func_0x00d58bd8(pIVar4);
    }
    pSVar7 = pairs->klass;
    uVar1._0_1_ = (pSVar7->_2).rank;
    uVar1._1_1_ = (pSVar7->_2).minimumAlignment;
    uVar8 = (ulong)uVar1;
    if (uVar8 != 0) {
      piVar9 = &((pSVar7->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2))->interfaceType == pIVar4) {
          pVVar3 = pSVar7->vtable + *piVar9;
          goto LAB_00f6f664;
        }
        uVar8 = uVar8 - 1;
        piVar9 = piVar9 + 4;
      } while (uVar8 != 0);
    }
    pVVar3 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pairs,pIVar4,0);
LAB_00f6f664:
    pMVar5 = pVVar3->method;
    pvStack_50 = pvVar11;
    (*pMVar5->invoker_method)(pMVar5->virtualMethodPointer,pMVar5,pairs,&pvStack_50,pvVar11);
    UVar12 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
             func_0x01d1c5e0(method,pvVar11,uVar10);
    __this = (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o *)
             UVar12.klass;
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
      return UVar12;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail(__this);
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__8<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<Merge>b__8_2  @ VA 0xF6F6D0 (file offset 0xF6B6D0)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Merge_b__8_2 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o* __this, System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___o* pairs, const MethodInfo_F6F6D0* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__8<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<Merge>b__8_2
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__8_TKey__TValue__o *__this,
          System_Linq_IGrouping_TKey__KeyValuePair_TKey__TValue___o *pairs,MethodInfo_F6F6D0 *method
          )

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  undefined8 uVar4;
  long in_x3;
  long lVar5;
  ulong uVar6;
  ulong uVar7;
  undefined1 *puVar8;
  long lVar9;
  long lVar10;
  ulong uVar11;
  MethodInfo_F1B90C *method_00;
  long lVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  undefined1 auStack_70 [8];
  long lStack_68;
  
  lVar3 = tpidr_el0;
  lStack_68 = *(long *)(lVar3 + 0x28);
  lVar12 = *(long *)(*(long *)(in_x3 + 0x20) + 0xc0);
  uVar7 = (ulong)*(uint *)(*(long *)(lVar12 + 0x60) + 0xfc);
  uVar11 = (ulong)*(uint *)(*(long *)(lVar12 + 0x18) + 0xfc);
  puVar8 = auStack_70 + -(uVar7 + 0xf & 0x1fffffff0);
  uVar6 = uVar11 + 0xf & 0x1fffffff0;
  method_00 = (MethodInfo_F1B90C *)(puVar8 + -uVar6);
  lVar9 = (long)method_00 - uVar6;
  func_0x01d1c6c0(lVar9,0,uVar11);
  System_Linq_Enumerable__Last<__Il2CppFullySharedGenericType>
            ((System_Collections_Generic_IEnumerable_TSource__o *)pairs,method_00);
  func_0x01d1c5e0(lVar9,method_00,uVar11);
  lVar10 = *(long *)(*(long *)(*(long *)(in_x3 + 0x20) + 0xc0) + 0x58);
  lVar5 = *(long *)(lVar10 + 0x20);
  uVar2 = *(ushort *)(lVar5 + 0x135);
  lVar12 = lVar5;
  if ((uVar2 & 1) == 0) {
    lVar5 = func_0x00d58bd8(lVar5);
    lVar12 = *(long *)(lVar10 + 0x20);
    uVar2 = *(ushort *)(lVar12 + 0x135);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar12 = func_0x00d58bd8(lVar12);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (lVar9,*(long *)(*(long *)(*(long *)(lVar12 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(puVar8,uVar4,uVar1);
  UVar13 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
           func_0x01d1c5e0(method,puVar8,uVar7);
  if (*(long *)(lVar3 + 0x28) != lStack_68) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  return UVar13;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__DisplayClass15_0<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF7036C (file offset 0xF6C36C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0___Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o* __this, const MethodInfo_F7036C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__DisplayClass15_0<__Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o *__this
               ,MethodInfo_F7036C *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<>c__DisplayClass15_0<__Il2CppFullySharedGenericType>$$<Chunk>b__1  @ VA 0xF70374 (file offset 0xF6C374)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0___Il2CppFullySharedGenericType____Chunk_b__1 (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o* __this, __f__AnonymousType0_int__T__o* x, const MethodInfo_F70374* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_Utils_EnumerableExtension_<>c__DisplayClass15_0<__Il2CppFullySharedGenericType>__<Chunk>b__1
                  (EuphoriaGames_DeathPark_Utils_EnumerableExtension___c__DisplayClass15_0_T__o
                   *__this,__f__AnonymousType0_int__T__o *x,MethodInfo_F70374 *method)

{
  uint32_t uVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  Il2CppRGCTXData *pIVar5;
  int iStack_14;
  
  if (x != (__f__AnonymousType0_int__T__o *)0x0) {
    pIVar5 = method->klass->rgctx_data->_1___f__AnonymousType0_int__T__get_Index->klass->rgctx_data;
    uVar1 = ((pIVar5[1].klass)->_2).actualSize;
    uVar4 = il2cpp_codegen_get_instance_field_address(x,(pIVar5->klass->_1).fields);
    func_0x01d1c5e0(&iStack_14,uVar4,uVar1);
    iVar2 = (__this->fields).chunkSize;
    iVar3 = 0;
    if (iVar2 != 0) {
      iVar3 = iStack_14 / iVar2;
    }
    return iVar3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF7F20C (file offset 0xF7B20C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, int32_t __1__state, const MethodInfo_F7F20C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
               int32_t __1__state,MethodInfo_F7F20C *method)

{
  int32_t iVar1;
  int32_t *piVar2;
  void *pvVar3;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  pvVar3 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
  func_0x00d215d4(pvVar3,4);
  piVar2 = (int32_t *)il2cpp_codegen_get_instance_field_address(__this,pvVar3);
  *piVar2 = __1__state;
  iVar1 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
  pvVar3 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
  func_0x00d215d4((long)pvVar3 + 0x40,4);
  piVar2 = (int32_t *)il2cpp_codegen_get_instance_field_address(__this,(long)pvVar3 + 0x40);
  *piVar2 = iVar1;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.IDisposable.Dispose  @ VA 0xF7F2A0 (file offset 0xF7B2A0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_IDisposable_Dispose (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7F2A0* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_IDisposable_Dispose
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
               MethodInfo_F7F2A0 *method)

{
  int *piVar1;
  
  piVar1 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(method->klass->rgctx_data->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                    ->_1).fields);
  if (*piVar1 == 1 || *piVar1 == -3) {
    EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__<>m__Finally1
              (__this,(MethodInfo_F7FA14 *)
                      method->klass->rgctx_data->
                      _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T____m__Finally1
              );
    return;
  }
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$MoveNext  @ VA 0xF7F2FC (file offset 0xF7B2FC)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___MoveNext (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7F2FC* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__MoveNext
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
               MethodInfo_F7F2FC *method)

{
  long lVar1;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *pEVar2;
  bool bVar3;
  int *piVar4;
  undefined4 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  Il2CppClass *pIVar8;
  int iVar9;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__RGCTXs *pEVar10;
  long lVar11;
  ulong uVar12;
  ulong uVar13;
  undefined1 *puVar14;
  long lVar15;
  void *pvVar16;
  long *plVar17;
  undefined1 auStack_90 [8];
  undefined8 uStack_88;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o **ppEStack_80;
  MethodInfo_F7F2FC **ppMStack_78;
  MethodInfo_F7F2FC *pMStack_70;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *pEStack_68;
  undefined1 *puStack_60;
  long lStack_58;
  
  lVar1 = tpidr_el0;
  lStack_58 = *(long *)(lVar1 + 0x28);
  pMStack_70 = method;
  pEStack_68 = __this;
  if ((bRam000000000205ad35 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    bRam000000000205ad35 = 1;
  }
  pEVar10 = method->klass->rgctx_data;
  uVar13 = (ulong)(pEVar10->_6_T->_2).actualSize;
  uVar12 = uVar13 + 0xf & 0x1fffffff0;
  puVar14 = auStack_90 + -uVar12;
  lVar15 = (long)puVar14 - uVar12;
  ppEStack_80 = &pEStack_68;
  uStack_88 = 0;
  ppMStack_78 = &pMStack_70;
  piVar4 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(pEVar10->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                    ->_1).fields);
  pEVar2 = pEStack_68;
  iVar9 = *piVar4;
  if (iVar9 == 0) {
    pvVar16 = (pMStack_70->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4(pvVar16,4);
    puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
    pEVar2 = pEStack_68;
    *puVar5 = 0xffffffff;
    pvVar16 = (pMStack_70->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4((long)pvVar16 + 0x120,4);
    puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,(long)pvVar16 + 0x120);
    *puVar5 = 0;
    puVar6 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (pEStack_68,
                        (long)(pMStack_70->klass->rgctx_data->
                               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                              ->_1).fields + 0x60);
    plVar17 = (long *)*puVar6;
    if (plVar17 == (long *)0x0) {
      if (*(long *)(lVar1 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f7fa0c;
    }
    pIVar8 = pMStack_70->klass->rgctx_data->_2_System_Collections_Generic_IEnumerable_T_;
    if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
      pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
    }
    lVar11 = *plVar17;
    uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
    if (uVar12 != 0) {
      piVar4 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar4 + -2) == pIVar8) {
          puVar6 = (undefined8 *)(lVar11 + (long)*piVar4 * 0x10 + 0x138);
          goto LAB_00f7f5d4;
        }
        uVar12 = uVar12 - 1;
        piVar4 = piVar4 + 4;
      } while (uVar12 != 0);
    }
    puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar17,pIVar8,0);
LAB_00f7f5d4:
    uVar7 = (*(code *)*puVar6)(plVar17,puVar6[1]);
    pEVar2 = pEStack_68;
    pvVar16 = (pMStack_70->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4((long)pvVar16 + 0x140,8);
    puVar6 = (undefined8 *)il2cpp_codegen_get_instance_field_address(pEVar2,(long)pvVar16 + 0x140);
    pEVar2 = pEStack_68;
    *puVar6 = uVar7;
    pvVar16 = (pMStack_70->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4(pvVar16,4);
    piVar4 = (int *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
    iVar9 = -3;
LAB_00f7f644:
    *piVar4 = iVar9;
    puVar6 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (pEStack_68,
                        (long)(pMStack_70->klass->rgctx_data->
                               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                              ->_1).fields + 0x140);
    plVar17 = (long *)*puVar6;
    if (plVar17 == (long *)0x0) {
      if (*(long *)(lVar1 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f7fa0c;
    }
    lVar11 = *plVar17;
    uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
    if (uVar12 != 0) {
      piVar4 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
      do {
        if (*(long *)(piVar4 + -2) == _DAT_01ede2e0) {
          puVar6 = (undefined8 *)(lVar11 + (long)*piVar4 * 0x10 + 0x138);
          goto LAB_00f7f6c0;
        }
        uVar12 = uVar12 - 1;
        piVar4 = piVar4 + 4;
      } while (uVar12 != 0);
    }
    puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar17,_DAT_01ede2e0,0);
LAB_00f7f6c0:
    uVar12 = (*(code *)*puVar6)(plVar17,puVar6[1]);
    pEVar10 = pMStack_70->klass->rgctx_data;
    if ((uVar12 & 1) == 0) {
      EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__<>m__Finally1
                (pEStack_68,
                 (MethodInfo_F7FA14 *)
                 pEVar10->
                 _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T____m__Finally1
                );
      pEVar2 = pEStack_68;
      pvVar16 = (pMStack_70->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4((long)pvVar16 + 0x140,8);
      puVar6 = (undefined8 *)il2cpp_codegen_get_instance_field_address(pEVar2,(long)pvVar16 + 0x140)
      ;
      *puVar6 = 0;
      goto LAB_00f7f794;
    }
    puVar6 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (pEStack_68,
                        (long)(pEVar10->
                               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                              ->_1).fields + 0x140);
    plVar17 = (long *)*puVar6;
    if (plVar17 == (long *)0x0) {
      if (*(long *)(lVar1 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f7fa0c;
    }
    pIVar8 = pMStack_70->klass->rgctx_data->_4_System_Collections_Generic_IEnumerator_T_;
    if ((*(ushort *)&(pIVar8->_2).field_0x6d & 1) == 0) {
      pIVar8 = (Il2CppClass *)func_0x00d58bd8(pIVar8);
    }
    lVar11 = *plVar17;
    uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
    if (uVar12 != 0) {
      piVar4 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar4 + -2) == pIVar8) {
          lVar11 = lVar11 + (long)*piVar4 * 0x10 + 0x138;
          goto LAB_00f7f878;
        }
        uVar12 = uVar12 - 1;
        piVar4 = piVar4 + 4;
      } while (uVar12 != 0);
    }
    lVar11 = il2cpp_codegen_get_interface_invoke_data(plVar17,pIVar8,0);
LAB_00f7f878:
    lVar11 = *(long *)(lVar11 + 8);
    puStack_60 = puVar14;
    (**(code **)(lVar11 + 0x10))(*(undefined8 *)(lVar11 + 8),lVar11,plVar17,&puStack_60,puVar14);
    func_0x01d1c5e0(lVar15,puVar14,uVar13);
    il2cpp_codegen_write_instance_field_data
              (pEStack_68,
               (long)(pMStack_70->klass->rgctx_data->
                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).
                     fields + 0x20,lVar15,uVar13);
    pEVar2 = pEStack_68;
    pvVar16 = (pMStack_70->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4(pvVar16,4);
    puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
    bVar3 = true;
    *puVar5 = 1;
  }
  else {
    if (iVar9 == 1) {
      pvVar16 = (pMStack_70->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4(pvVar16,4);
      puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
      *puVar5 = 0xfffffffd;
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address
                                (pEStack_68,
                                 (long)(pMStack_70->klass->rgctx_data->
                                        _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                       ->_1).fields + 0x120);
      pEVar2 = pEStack_68;
      iVar9 = *piVar4;
      pvVar16 = (pMStack_70->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4((long)pvVar16 + 0x120,4);
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address(pEVar2,(long)pvVar16 + 0x120);
      iVar9 = iVar9 + 1;
      goto LAB_00f7f644;
    }
    if (iVar9 == 2) {
      pvVar16 = (pMStack_70->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4(pvVar16,4);
      puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
      *puVar5 = 0xffffffff;
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address
                                (pEStack_68,
                                 (long)(pMStack_70->klass->rgctx_data->
                                        _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                       ->_1).fields + 0x120);
      pEVar2 = pEStack_68;
      iVar9 = *piVar4;
      pvVar16 = (pMStack_70->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4((long)pvVar16 + 0x120,4);
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address(pEVar2,(long)pvVar16 + 0x120);
      *piVar4 = iVar9 + 1;
LAB_00f7f794:
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address
                                (pEStack_68,
                                 (long)(pMStack_70->klass->rgctx_data->
                                        _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                       ->_1).fields + 0x120);
      iVar9 = *piVar4;
      piVar4 = (int *)il2cpp_codegen_get_instance_field_address
                                (pEStack_68,
                                 (long)(pMStack_70->klass->rgctx_data->
                                        _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                       ->_1).fields + 0xe0);
      if (iVar9 < *piVar4) {
        uVar7 = il2cpp_codegen_get_instance_field_address
                          (pEStack_68,
                           (long)(pMStack_70->klass->rgctx_data->
                                  _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                 ->_1).fields + 0xa0);
        func_0x01d1c5e0(puVar14,uVar7,uVar13);
        il2cpp_codegen_write_instance_field_data
                  (pEStack_68,
                   (long)(pMStack_70->klass->rgctx_data->
                          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->
                         _1).fields + 0x20,puVar14,uVar13);
        pEVar2 = pEStack_68;
        pvVar16 = (pMStack_70->klass->rgctx_data->
                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).
                  fields;
        func_0x00d215d4(pvVar16,4);
        puVar5 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar2,pvVar16);
        *puVar5 = 2;
        bVar3 = true;
        goto LAB_00f7f998;
      }
    }
    bVar3 = false;
  }
LAB_00f7f998:
  if (*(long *)(lVar1 + 0x28) == lStack_58) {
    return bVar3;
  }
LAB_00f7fa0c:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$<>m__Finally1  @ VA 0xF7FA14 (file offset 0xF7BA14)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType_____m__Finally1 (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FA14* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__<>m__Finally1
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
               MethodInfo_F7FA14 *method)

{
  undefined4 *puVar1;
  long *plVar2;
  undefined8 *puVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__c *pEVar4;
  long lVar5;
  ulong uVar6;
  int *piVar7;
  void *pvVar8;
  
  if ((bRam000000000205ad36 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    bRam000000000205ad36 = 1;
  }
  pvVar8 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
  func_0x00d215d4(pvVar8,4);
  puVar1 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this,pvVar8);
  pEVar4 = method->klass;
  *puVar1 = 0xffffffff;
  plVar2 = (long *)il2cpp_codegen_get_instance_field_address
                             (__this,(long)(pEVar4->rgctx_data->
                                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                           ->_1).fields + 0x140);
  if (*plVar2 == 0) {
    return;
  }
  puVar3 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(long)(method->klass->rgctx_data->
                                    _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                   ->_1).fields + 0x140);
  plVar2 = (long *)*puVar3;
  if (plVar2 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar5 = *plVar2;
  uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
  if (uVar6 != 0) {
    piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
    do {
      if (*(long *)(piVar7 + -2) == _DAT_01ede240) {
        puVar3 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
        goto LAB_00f7fb1c;
      }
      uVar6 = uVar6 - 1;
      piVar7 = piVar7 + 4;
    } while (uVar6 != 0);
  }
  puVar3 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar2,_DAT_01ede240,0);
LAB_00f7fb1c:
                    /* WARNING: Could not recover jumptable at 0x00f7fb2c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)*puVar3)(plVar2,puVar3[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.Collections.Generic.IEnumerator<T>.get_Current  @ VA 0xF7FB34 (file offset 0xF7BB34)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_Collections_Generic_IEnumerator_T__get_Current (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FB34* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerator<T>_get_Current
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
          MethodInfo_F7FB34 *method)

{
  undefined4 uVar1;
  undefined8 uVar2;
  long in_x2;
  long *plVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  
  plVar3 = *(long **)(*(long *)(in_x2 + 0x20) + 0xc0);
  uVar1 = *(undefined4 *)(plVar3[6] + 0xfc);
  uVar2 = il2cpp_codegen_get_instance_field_address(__this,*(long *)(*plVar3 + 0x80) + 0x20);
  UVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
          (*(code *)(undefined *)0x0)(method,uVar2,uVar1);
  return UVar4;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.Collections.IEnumerator.Reset  @ VA 0xF7FB78 (file offset 0xF7BB78)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_Collections_IEnumerator_Reset (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FB78* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_IEnumerator_Reset
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
               MethodInfo_F7FB78 *method)

{
  System_NotSupportedException_o *__this_00;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,method);
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.Collections.IEnumerator.get_Current  @ VA 0xF7FBAC (file offset 0xF7BBAC)
// il2cpp signature: Il2CppObject* EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_Collections_IEnumerator_get_Current (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FBAC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_IEnumerator_get_Current
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
          MethodInfo_F7FBAC *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppObject *pIVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__RGCTXs *pEVar4;
  ulong uVar5;
  undefined1 auStack_40 [8];
  long lStack_38;
  
  lVar1 = tpidr_el0;
  lStack_38 = *(long *)(lVar1 + 0x28);
  pEVar4 = method->klass->rgctx_data;
  uVar5 = (ulong)(pEVar4->_6_T->_2).actualSize;
  uVar2 = il2cpp_codegen_get_instance_field_address
                    (__this,(long)(pEVar4->
                                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                  ->_1).fields + 0x20);
  func_0x01d1c5e0(auStack_40 + -(uVar5 + 0xf & 0x1fffffff0),uVar2,uVar5);
  pIVar3 = (Il2CppObject *)
           func_0x00d216f0(method->klass->rgctx_data->_6_T,auStack_40 + -(uVar5 + 0xf & 0x1fffffff0)
                          );
  if (*(long *)(lVar1 + 0x28) == lStack_38) {
    return pIVar3;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.Collections.Generic.IEnumerable<T>.GetEnumerator  @ VA 0xF7FC50 (file offset 0xF7BC50)
// il2cpp signature: System_Collections_Generic_IEnumerator_T__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_Collections_Generic_IEnumerable_T__GetEnumerator (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FC50* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerator_T__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerable<T>_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
          MethodInfo_F7FC50 *method)

{
  int iVar1;
  undefined4 uVar2;
  long lVar3;
  int32_t iVar4;
  int *piVar5;
  undefined4 *puVar6;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this_00;
  undefined8 *puVar7;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__RGCTXs *pEVar8;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__c *pEVar9;
  ulong uVar10;
  void *pvVar11;
  undefined8 uVar12;
  undefined1 auStack_60 [8];
  long lStack_58;
  
  lVar3 = tpidr_el0;
  lStack_58 = *(long *)(lVar3 + 0x28);
  pEVar8 = method->klass->rgctx_data;
  uVar10 = (ulong)(pEVar8->_6_T->_2).actualSize;
  piVar5 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(pEVar8->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                    ->_1).fields);
  if (*piVar5 == -2) {
    piVar5 = (int *)il2cpp_codegen_get_instance_field_address
                              (__this,(long)(method->klass->rgctx_data->
                                             _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                            ->_1).fields + 0x40);
    iVar1 = *piVar5;
    iVar4 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
    if (iVar1 == iVar4) {
      pvVar11 = (method->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields
      ;
      func_0x00d215d4(pvVar11,4);
      puVar6 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this,pvVar11);
      *puVar6 = 0;
      __this_00 = __this;
      goto LAB_00f7fd58;
    }
  }
  if ((*(ushort *)
        &(method->klass->rgctx_data->
          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_2).field_0x6d &
      1) == 0) {
    func_0x00d58bd8();
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *)
              il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>___ctor
            (__this_00,0,
             (MethodInfo_F7F20C *)
             method->klass->rgctx_data->
             _8_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T___ctor);
LAB_00f7fd58:
  puVar7 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(long)(method->klass->rgctx_data->
                                    _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                   ->_1).fields + 0x80);
  if (__this_00 == (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *)0x0) {
    if (*(long *)(lVar3 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    uVar12 = *puVar7;
    pvVar11 = (method->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4((long)pvVar11 + 0x60,8);
    puVar7 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this_00,(long)pvVar11 + 0x60)
    ;
    *puVar7 = uVar12;
    puVar6 = (undefined4 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(long)(method->klass->rgctx_data->
                                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                     ->_1).fields + 0x100);
    uVar2 = *puVar6;
    pvVar11 = (method->klass->rgctx_data->
               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).fields;
    func_0x00d215d4((long)pvVar11 + 0xe0,4);
    puVar6 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this_00,(long)pvVar11 + 0xe0)
    ;
    pEVar9 = method->klass;
    *puVar6 = uVar2;
    uVar12 = il2cpp_codegen_get_instance_field_address
                       (__this,(long)(pEVar9->rgctx_data->
                                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_
                                     ->_1).fields + 0xc0);
    func_0x01d1c5e0(auStack_60 + -(uVar10 + 0xf & 0x1fffffff0),uVar12,uVar10);
    il2cpp_codegen_write_instance_field_data
              (__this_00,
               (long)(method->klass->rgctx_data->
                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T_->_1).
                     fields + 0xa0,auStack_60 + -(uVar10 + 0xf & 0x1fffffff0),uVar10);
    if (*(long *)(lVar3 + 0x28) == lStack_58) {
      return (System_Collections_Generic_IEnumerator_T__o *)__this_00;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<PadRight>d__24<__Il2CppFullySharedGenericType>$$System.Collections.IEnumerable.GetEnumerator  @ VA 0xF7FE8C (file offset 0xF7BE8C)
// il2cpp signature: System_Collections_IEnumerator_o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24___Il2CppFullySharedGenericType___System_Collections_IEnumerable_GetEnumerator (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o* __this, const MethodInfo_F7FE8C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_IEnumerable_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__o *__this,
          MethodInfo_F7FE8C *method)

{
  System_Collections_Generic_IEnumerator_T__o *pSVar1;
  
  pSVar1 = EuphoriaGames_DeathPark_Utils_EnumerableExtension_<PadRight>d__24<__Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerable<T>_GetEnumerator
                     (__this,(MethodInfo_F7FC50 *)
                             method->klass->rgctx_data->
                             _9_EuphoriaGames_DeathPark_Utils_EnumerableExtension__PadRight_d__24_T__System_Collections_Generic_IEnumerable_T__GetEnumerator
                     );
  return (System_Collections_IEnumerator_o *)pSVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF8604C (file offset 0xF8204C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, int32_t __1__state, const MethodInfo_F8604C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,int32_t __1__state,MethodInfo_F8604C *method)

{
  int32_t iVar1;
  int32_t *piVar2;
  void *pvVar3;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  pvVar3 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
           ->_1).fields;
  func_0x00d215d4(pvVar3,4);
  piVar2 = (int32_t *)il2cpp_codegen_get_instance_field_address(__this,pvVar3);
  *piVar2 = __1__state;
  iVar1 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
  pvVar3 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
           ->_1).fields;
  func_0x00d215d4((long)pvVar3 + 0x40,4);
  piVar2 = (int32_t *)il2cpp_codegen_get_instance_field_address(__this,(long)pvVar3 + 0x40);
  *piVar2 = iVar1;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.IDisposable.Dispose  @ VA 0xF860E0 (file offset 0xF820E0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_IDisposable_Dispose (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F860E0* method);

/* WARNING: Removing unreachable block (ram,0x00f861a4) */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_IDisposable_Dispose
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,MethodInfo_F860E0 *method)

{
  int iVar1;
  int *piVar2;
  
  piVar2 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(method->klass->rgctx_data->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                    ->_1).fields);
  iVar1 = *piVar2;
  if (iVar1 + 4U < 10 && (1 << (ulong)(iVar1 + 4U & 0x1f) & 0x3e3U) != 0) {
    if (iVar1 - 1U < 5 || iVar1 == -4) {
      EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally2
                (__this,(MethodInfo_F873D4 *)
                        method->klass->rgctx_data->
                        _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult____m__Finally2
                );
    }
    EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally1
              (__this,(MethodInfo_F872B4 *)
                      method->klass->rgctx_data->
                      _2_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult____m__Finally1
              );
  }
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$MoveNext  @ VA 0xF861EC (file offset 0xF821EC)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___MoveNext (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F861EC* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,MethodInfo_F861EC *method)

{
  int iVar1;
  long lVar2;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
  *pEVar3;
  bool bVar4;
  uint uVar5;
  uint uVar6;
  int *piVar7;
  undefined4 *puVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  Il2CppClass *pIVar11;
  undefined4 uVar12;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__RGCTXs
  *pEVar13;
  long lVar14;
  long lVar15;
  ulong uVar16;
  ulong uVar17;
  long lVar18;
  long *plVar19;
  long *plVar20;
  ulong uVar21;
  ulong uVar22;
  long *plVar23;
  void *pvVar24;
  long alStack_a0 [2];
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
  **ppEStack_90;
  MethodInfo_F861EC **ppMStack_88;
  MethodInfo_F861EC *pMStack_80;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
  *pEStack_78;
  long *plStack_70;
  long lStack_68;
  
  lVar2 = tpidr_el0;
  lStack_68 = *(long *)(lVar2 + 0x28);
  pMStack_80 = method;
  pEStack_78 = __this;
  if ((bRam000000000205ad45 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    bRam000000000205ad45 = 1;
  }
  pEVar13 = method->klass->rgctx_data;
  uVar22 = (ulong)(pEVar13->_11_TFirst->_2).actualSize;
  uVar21 = (ulong)(pEVar13->_13_TSecond->_2).actualSize;
  uVar17 = (ulong)(pEVar13->_15_TResult->_2).actualSize;
  plVar19 = (long *)((long)alStack_a0 - (uVar22 + 0xf & 0x1fffffff0));
  plVar20 = (long *)((long)plVar19 - (uVar21 + 0xf & 0x1fffffff0));
  lVar18 = (long)plVar20 - (uVar17 + 0xf & 0x1fffffff0);
  ppEStack_90 = &pEStack_78;
  alStack_a0[1] = 0;
  ppMStack_88 = &pMStack_80;
  piVar7 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(pEVar13->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                    ->_1).fields);
  pEVar3 = pEStack_78;
  iVar1 = *piVar7;
  bVar4 = false;
  if (iVar1 < 3) {
    if (iVar1 == 0) {
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
      *puVar8 = 0xffffffff;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x60);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      pIVar11 = pMStack_80->klass->rgctx_data->_3_System_Collections_Generic_IEnumerable_TFirst_;
      if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
        pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
      }
      lVar14 = *plVar23;
      uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
      if (uVar16 != 0) {
        piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
            puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
            goto LAB_00f86718;
          }
          uVar16 = uVar16 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar16 != 0);
      }
      puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86718:
      uVar10 = (*(code *)*puVar9)(plVar23,puVar9[1]);
      pEVar3 = pEStack_78;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4((long)pvVar24 + 0x120,8);
      puVar9 = (undefined8 *)il2cpp_codegen_get_instance_field_address(pEVar3,(long)pvVar24 + 0x120)
      ;
      pEVar3 = pEStack_78;
      *puVar9 = uVar10;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
      *puVar8 = 0xfffffffd;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0xa0);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      pIVar11 = pMStack_80->klass->rgctx_data->_6_System_Collections_Generic_IEnumerable_TSecond_;
      if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
        pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
      }
      lVar14 = *plVar23;
      uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
      if (uVar16 != 0) {
        piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
            puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
            goto LAB_00f869c8;
          }
          uVar16 = uVar16 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar16 != 0);
      }
      puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f869c8:
      uVar10 = (*(code *)*puVar9)(plVar23,puVar9[1]);
      pEVar3 = pEStack_78;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4((long)pvVar24 + 0x140,8);
      puVar9 = (undefined8 *)il2cpp_codegen_get_instance_field_address(pEVar3,(long)pvVar24 + 0x140)
      ;
      pEVar3 = pEStack_78;
      *puVar9 = uVar10;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
LAB_00f86a34:
      *puVar8 = 0xfffffffc;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x120);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      lVar14 = *plVar23;
      uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
      if (uVar16 != 0) {
        piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
        do {
          if (*(long *)(piVar7 + -2) == _DAT_01ede2e0) {
            puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
            goto LAB_00f86ab4;
          }
          uVar16 = uVar16 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar16 != 0);
      }
      puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,_DAT_01ede2e0,0);
LAB_00f86ab4:
      uVar5 = (*(code *)*puVar9)(plVar23,puVar9[1]);
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x140);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      lVar14 = *plVar23;
      uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
      if (uVar16 != 0) {
        piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
        do {
          if (*(long *)(piVar7 + -2) == _DAT_01ede2e0) {
            puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
            goto LAB_00f86b34;
          }
          uVar16 = uVar16 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar16 != 0);
      }
      puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,_DAT_01ede2e0,0);
LAB_00f86b34:
      uVar6 = (*(code *)*puVar9)(plVar23,puVar9[1]);
      if ((uVar5 & uVar6 & 1) != 0) {
        plVar23 = (long *)il2cpp_codegen_get_instance_field_address
                                    (pEStack_78,
                                     (long)(pMStack_80->klass->rgctx_data->
                                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                           ->_1).fields + 0xe0);
        lVar14 = *plVar23;
        puVar9 = (undefined8 *)
                 il2cpp_codegen_get_instance_field_address
                           (pEStack_78,
                            (long)(pMStack_80->klass->rgctx_data->
                                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                  ->_1).fields + 0x120);
        plVar23 = (long *)*puVar9;
        if (plVar23 == (long *)0x0) {
          if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f872ac;
        }
        pIVar11 = pMStack_80->klass->rgctx_data->_5_System_Collections_Generic_IEnumerator_TFirst_;
        if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
          pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
        }
        lVar15 = *plVar23;
        uVar21 = (ulong)*(ushort *)(lVar15 + 0x12e);
        if (uVar21 != 0) {
          piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
              lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
              goto LAB_00f86d9c;
            }
            uVar21 = uVar21 - 1;
            piVar7 = piVar7 + 4;
          } while (uVar21 != 0);
        }
        lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86d9c:
        lVar15 = *(long *)(lVar15 + 8);
        plStack_70 = plVar19;
        (**(code **)(lVar15 + 0x10))(*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar19)
        ;
        puVar9 = (undefined8 *)
                 il2cpp_codegen_get_instance_field_address
                           (pEStack_78,
                            (long)(pMStack_80->klass->rgctx_data->
                                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                  ->_1).fields + 0x140);
        plVar23 = (long *)*puVar9;
        if (plVar23 != (long *)0x0) {
          pIVar11 = pMStack_80->klass->rgctx_data->
                    _8_System_Collections_Generic_IEnumerator_TSecond_;
          if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
            pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
          }
          lVar15 = *plVar23;
          uVar21 = (ulong)*(ushort *)(lVar15 + 0x12e);
          if (uVar21 != 0) {
            piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
            do {
              if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
                lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
                goto LAB_00f86e4c;
              }
              uVar21 = uVar21 - 1;
              piVar7 = piVar7 + 4;
            } while (uVar21 != 0);
          }
          lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86e4c:
          lVar15 = *(long *)(lVar15 + 8);
          plStack_70 = plVar20;
          (**(code **)(lVar15 + 0x10))
                    (*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar20);
          if (lVar14 != 0) {
            pEVar13 = pMStack_80->klass->rgctx_data;
            if (-1 < (int)(pEVar13->_11_TFirst->_1).byval_arg.bits) {
              plVar19 = (long *)*plVar19;
            }
            if (-1 < (int)(pEVar13->_13_TSecond->_1).byval_arg.bits) {
              plVar20 = (long *)*plVar20;
            }
            (**(code **)(lVar14 + 0x18))
                      (*(undefined8 *)(lVar14 + 0x40),plVar19,plVar20,lVar18,
                       *(undefined8 *)(lVar14 + 0x28));
            il2cpp_codegen_write_instance_field_data
                      (pEStack_78,
                       (long)(pMStack_80->klass->rgctx_data->
                              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                             ->_1).fields + 0x20,lVar18,uVar17);
            pEVar3 = pEStack_78;
            pvVar24 = (pMStack_80->klass->rgctx_data->
                       _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                      ->_1).fields;
            func_0x00d215d4(pvVar24,4);
            puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
            bVar4 = true;
            *puVar8 = 1;
            goto LAB_00f870c0;
          }
        }
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      if ((uVar5 & 1) == 0) {
        if ((uVar6 & 1) == 0) goto LAB_00f86d60;
        plVar23 = (long *)il2cpp_codegen_get_instance_field_address
                                    (pEStack_78,
                                     (long)(pMStack_80->klass->rgctx_data->
                                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                           ->_1).fields + 0xe0);
        lVar14 = *plVar23;
        func_0x01d1c6c0(plVar19,0,uVar22);
        puVar9 = (undefined8 *)
                 il2cpp_codegen_get_instance_field_address
                           (pEStack_78,
                            (long)(pMStack_80->klass->rgctx_data->
                                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                  ->_1).fields + 0x140);
        plVar23 = (long *)*puVar9;
        if (plVar23 != (long *)0x0) {
          pIVar11 = pMStack_80->klass->rgctx_data->
                    _8_System_Collections_Generic_IEnumerator_TSecond_;
          if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
            pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
          }
          lVar15 = *plVar23;
          uVar21 = (ulong)*(ushort *)(lVar15 + 0x12e);
          if (uVar21 != 0) {
            piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
            do {
              if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
                lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
                goto LAB_00f86ffc;
              }
              uVar21 = uVar21 - 1;
              piVar7 = piVar7 + 4;
            } while (uVar21 != 0);
          }
          lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86ffc:
          lVar15 = *(long *)(lVar15 + 8);
          plStack_70 = plVar20;
          (**(code **)(lVar15 + 0x10))
                    (*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar20);
          if (lVar14 != 0) {
            pEVar13 = pMStack_80->klass->rgctx_data;
            if (-1 < (int)(pEVar13->_11_TFirst->_1).byval_arg.bits) {
              plVar19 = (long *)*plVar19;
            }
            if (-1 < (int)(pEVar13->_13_TSecond->_1).byval_arg.bits) {
              plVar20 = (long *)*plVar20;
            }
            (**(code **)(lVar14 + 0x18))
                      (*(undefined8 *)(lVar14 + 0x40),plVar19,plVar20,lVar18,
                       *(undefined8 *)(lVar14 + 0x28));
            il2cpp_codegen_write_instance_field_data
                      (pEStack_78,
                       (long)(pMStack_80->klass->rgctx_data->
                              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                             ->_1).fields + 0x20,lVar18,uVar17);
            pEVar3 = pEStack_78;
            pvVar24 = (pMStack_80->klass->rgctx_data->
                       _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                      ->_1).fields;
            func_0x00d215d4(pvVar24,4);
            puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
            uVar12 = 4;
            goto LAB_00f870b8;
          }
        }
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      plVar23 = (long *)il2cpp_codegen_get_instance_field_address
                                  (pEStack_78,
                                   (long)(pMStack_80->klass->rgctx_data->
                                          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                         ->_1).fields + 0xe0);
      lVar14 = *plVar23;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x120);
      plVar23 = (long *)*puVar9;
      if (plVar23 != (long *)0x0) {
        pIVar11 = pMStack_80->klass->rgctx_data->_5_System_Collections_Generic_IEnumerator_TFirst_;
        if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
          pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
        }
        lVar15 = *plVar23;
        uVar22 = (ulong)*(ushort *)(lVar15 + 0x12e);
        if (uVar22 != 0) {
          piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
              lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
              goto LAB_00f86f20;
            }
            uVar22 = uVar22 - 1;
            piVar7 = piVar7 + 4;
          } while (uVar22 != 0);
        }
        lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86f20:
        lVar15 = *(long *)(lVar15 + 8);
        plStack_70 = plVar19;
        (**(code **)(lVar15 + 0x10))(*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar19)
        ;
        func_0x01d1c6c0(plVar20,0,uVar21);
        if (lVar14 != 0) {
          pEVar13 = pMStack_80->klass->rgctx_data;
          if (-1 < (int)(pEVar13->_11_TFirst->_1).byval_arg.bits) {
            plVar19 = (long *)*plVar19;
          }
          if (-1 < (int)(pEVar13->_13_TSecond->_1).byval_arg.bits) {
            plVar20 = (long *)*plVar20;
          }
          (**(code **)(lVar14 + 0x18))
                    (*(undefined8 *)(lVar14 + 0x40),plVar19,plVar20,lVar18,
                     *(undefined8 *)(lVar14 + 0x28));
          il2cpp_codegen_write_instance_field_data
                    (pEStack_78,
                     (long)(pMStack_80->klass->rgctx_data->
                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                           ->_1).fields + 0x20,lVar18,uVar17);
          pEVar3 = pEStack_78;
          pvVar24 = (pMStack_80->klass->rgctx_data->
                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                    ->_1).fields;
          func_0x00d215d4(pvVar24,4);
          puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
          uVar12 = 2;
LAB_00f870b8:
          *puVar8 = uVar12;
          bVar4 = true;
          goto LAB_00f870c0;
        }
      }
      if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f872ac;
    }
    if (iVar1 == 1) {
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
      goto LAB_00f86a34;
    }
    if (iVar1 == 2) {
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      goto LAB_00f86420;
    }
  }
  else {
    if (iVar1 == 3) {
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
LAB_00f86420:
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
      *puVar8 = 0xfffffffc;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x120);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      lVar14 = *plVar23;
      uVar22 = (ulong)*(ushort *)(lVar14 + 0x12e);
      if (uVar22 != 0) {
        piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
        do {
          if (*(long *)(piVar7 + -2) == _DAT_01ede2e0) {
            puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
            goto LAB_00f8657c;
          }
          uVar22 = uVar22 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar22 != 0);
      }
      puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,_DAT_01ede2e0,0);
LAB_00f8657c:
      uVar22 = (*(code *)*puVar9)(plVar23,puVar9[1]);
      if ((uVar22 & 1) == 0) goto LAB_00f86d60;
      plVar23 = (long *)il2cpp_codegen_get_instance_field_address
                                  (pEStack_78,
                                   (long)(pMStack_80->klass->rgctx_data->
                                          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                         ->_1).fields + 0xe0);
      lVar14 = *plVar23;
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x120);
      plVar23 = (long *)*puVar9;
      if (plVar23 == (long *)0x0) {
LAB_00f87118:
        if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        goto LAB_00f872ac;
      }
      pIVar11 = pMStack_80->klass->rgctx_data->_5_System_Collections_Generic_IEnumerator_TFirst_;
      if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
        pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
      }
      lVar15 = *plVar23;
      uVar22 = (ulong)*(ushort *)(lVar15 + 0x12e);
      if (uVar22 != 0) {
        piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
        do {
          if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
            lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
            goto LAB_00f86820;
          }
          uVar22 = uVar22 - 1;
          piVar7 = piVar7 + 4;
        } while (uVar22 != 0);
      }
      lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f86820:
      lVar15 = *(long *)(lVar15 + 8);
      plStack_70 = plVar19;
      (**(code **)(lVar15 + 0x10))(*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar19);
      func_0x01d1c6c0(plVar20,0,uVar21);
      if (lVar14 == 0) goto LAB_00f87118;
      pEVar13 = pMStack_80->klass->rgctx_data;
      if (-1 < (int)(pEVar13->_11_TFirst->_1).byval_arg.bits) {
        plVar19 = (long *)*plVar19;
      }
      if (-1 < (int)(pEVar13->_13_TSecond->_1).byval_arg.bits) {
        plVar20 = (long *)*plVar20;
      }
      (**(code **)(lVar14 + 0x18))
                (*(undefined8 *)(lVar14 + 0x40),plVar19,plVar20,lVar18,
                 *(undefined8 *)(lVar14 + 0x28));
      il2cpp_codegen_write_instance_field_data
                (pEStack_78,
                 (long)(pMStack_80->klass->rgctx_data->
                        _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                       ->_1).fields + 0x20,lVar18,uVar17);
      pEVar3 = pEStack_78;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
      puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
      uVar12 = 3;
      goto LAB_00f870b8;
    }
    if (iVar1 == 4) {
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
    }
    else {
      if (iVar1 != 5) goto LAB_00f870c0;
      pvVar24 = (pMStack_80->klass->rgctx_data->
                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                ->_1).fields;
      func_0x00d215d4(pvVar24,4);
    }
    puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
    *puVar8 = 0xfffffffc;
    puVar9 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (pEStack_78,
                        (long)(pMStack_80->klass->rgctx_data->
                               _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                              ->_1).fields + 0x140);
    plVar23 = (long *)*puVar9;
    if (plVar23 == (long *)0x0) {
      if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f872ac;
    }
    lVar14 = *plVar23;
    uVar21 = (ulong)*(ushort *)(lVar14 + 0x12e);
    if (uVar21 != 0) {
      piVar7 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
      do {
        if (*(long *)(piVar7 + -2) == _DAT_01ede2e0) {
          puVar9 = (undefined8 *)(lVar14 + (long)*piVar7 * 0x10 + 0x138);
          goto LAB_00f86644;
        }
        uVar21 = uVar21 - 1;
        piVar7 = piVar7 + 4;
      } while (uVar21 != 0);
    }
    puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar23,_DAT_01ede2e0,0);
LAB_00f86644:
    uVar21 = (*(code *)*puVar9)(plVar23,puVar9[1]);
    if ((uVar21 & 1) != 0) {
      plVar23 = (long *)il2cpp_codegen_get_instance_field_address
                                  (pEStack_78,
                                   (long)(pMStack_80->klass->rgctx_data->
                                          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                         ->_1).fields + 0xe0);
      lVar14 = *plVar23;
      func_0x01d1c6c0(plVar19,0,uVar22);
      puVar9 = (undefined8 *)
               il2cpp_codegen_get_instance_field_address
                         (pEStack_78,
                          (long)(pMStack_80->klass->rgctx_data->
                                 _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                ->_1).fields + 0x140);
      plVar23 = (long *)*puVar9;
      if (plVar23 != (long *)0x0) {
        pIVar11 = pMStack_80->klass->rgctx_data->_8_System_Collections_Generic_IEnumerator_TSecond_;
        if ((*(ushort *)&(pIVar11->_2).field_0x6d & 1) == 0) {
          pIVar11 = (Il2CppClass *)func_0x00d58bd8(pIVar11);
        }
        lVar15 = *plVar23;
        uVar21 = (ulong)*(ushort *)(lVar15 + 0x12e);
        if (uVar21 != 0) {
          piVar7 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
          do {
            if (*(Il2CppClass **)(piVar7 + -2) == pIVar11) {
              lVar15 = lVar15 + (long)*piVar7 * 0x10 + 0x138;
              goto LAB_00f868fc;
            }
            uVar21 = uVar21 - 1;
            piVar7 = piVar7 + 4;
          } while (uVar21 != 0);
        }
        lVar15 = il2cpp_codegen_get_interface_invoke_data(plVar23,pIVar11,0);
LAB_00f868fc:
        lVar15 = *(long *)(lVar15 + 8);
        plStack_70 = plVar20;
        (**(code **)(lVar15 + 0x10))(*(undefined8 *)(lVar15 + 8),lVar15,plVar23,&plStack_70,plVar20)
        ;
        if (lVar14 != 0) {
          pEVar13 = pMStack_80->klass->rgctx_data;
          if (-1 < (int)(pEVar13->_11_TFirst->_1).byval_arg.bits) {
            plVar19 = (long *)*plVar19;
          }
          if (-1 < (int)(pEVar13->_13_TSecond->_1).byval_arg.bits) {
            plVar20 = (long *)*plVar20;
          }
          (**(code **)(lVar14 + 0x18))
                    (*(undefined8 *)(lVar14 + 0x40),plVar19,plVar20,lVar18,
                     *(undefined8 *)(lVar14 + 0x28));
          il2cpp_codegen_write_instance_field_data
                    (pEStack_78,
                     (long)(pMStack_80->klass->rgctx_data->
                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                           ->_1).fields + 0x20,lVar18,uVar17);
          pEVar3 = pEStack_78;
          pvVar24 = (pMStack_80->klass->rgctx_data->
                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                    ->_1).fields;
          func_0x00d215d4(pvVar24,4);
          puVar8 = (undefined4 *)il2cpp_codegen_get_instance_field_address(pEVar3,pvVar24);
          uVar12 = 5;
          goto LAB_00f870b8;
        }
      }
      if (*(long *)(lVar2 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f872ac;
    }
LAB_00f86d60:
    EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally2
              (pEStack_78,
               (MethodInfo_F873D4 *)
               pMStack_80->klass->rgctx_data->
               _1_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult____m__Finally2
              );
    EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally1
              (pEStack_78,
               (MethodInfo_F872B4 *)
               pMStack_80->klass->rgctx_data->
               _2_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult____m__Finally1
              );
    bVar4 = false;
  }
LAB_00f870c0:
  if (*(long *)(lVar2 + 0x28) == lStack_68) {
    return bVar4;
  }
LAB_00f872ac:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<>m__Finally1  @ VA 0xF872B4 (file offset 0xF832B4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_____m__Finally1 (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F872B4* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally1
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,MethodInfo_F872B4 *method)

{
  undefined4 *puVar1;
  long *plVar2;
  undefined8 *puVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__c
  *pEVar4;
  long lVar5;
  ulong uVar6;
  int *piVar7;
  void *pvVar8;
  
  if ((bRam000000000205ad46 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    bRam000000000205ad46 = 1;
  }
  pvVar8 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
           ->_1).fields;
  func_0x00d215d4(pvVar8,4);
  puVar1 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this,pvVar8);
  pEVar4 = method->klass;
  *puVar1 = 0xffffffff;
  plVar2 = (long *)il2cpp_codegen_get_instance_field_address
                             (__this,(long)(pEVar4->rgctx_data->
                                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                           ->_1).fields + 0x120);
  if (*plVar2 == 0) {
    return;
  }
  puVar3 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(long)(method->klass->rgctx_data->
                                    _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                   ->_1).fields + 0x120);
  plVar2 = (long *)*puVar3;
  if (plVar2 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar5 = *plVar2;
  uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
  if (uVar6 != 0) {
    piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
    do {
      if (*(long *)(piVar7 + -2) == _DAT_01ede240) {
        puVar3 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
        goto LAB_00f873bc;
      }
      uVar6 = uVar6 - 1;
      piVar7 = piVar7 + 4;
    } while (uVar6 != 0);
  }
  puVar3 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar2,_DAT_01ede240,0);
LAB_00f873bc:
                    /* WARNING: Could not recover jumptable at 0x00f873cc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)*puVar3)(plVar2,puVar3[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$<>m__Finally2  @ VA 0xF873D4 (file offset 0xF833D4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType_____m__Finally2 (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F873D4* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__<>m__Finally2
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,MethodInfo_F873D4 *method)

{
  undefined4 *puVar1;
  long *plVar2;
  undefined8 *puVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__c
  *pEVar4;
  long lVar5;
  ulong uVar6;
  int *piVar7;
  void *pvVar8;
  
  if ((bRam000000000205ad47 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    bRam000000000205ad47 = 1;
  }
  pvVar8 = (method->klass->rgctx_data->
            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
           ->_1).fields;
  func_0x00d215d4(pvVar8,4);
  puVar1 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this,pvVar8);
  pEVar4 = method->klass;
  *puVar1 = 0xfffffffd;
  plVar2 = (long *)il2cpp_codegen_get_instance_field_address
                             (__this,(long)(pEVar4->rgctx_data->
                                            _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                           ->_1).fields + 0x140);
  if (*plVar2 == 0) {
    return;
  }
  puVar3 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(long)(method->klass->rgctx_data->
                                    _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                   ->_1).fields + 0x140);
  plVar2 = (long *)*puVar3;
  if (plVar2 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar5 = *plVar2;
  uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
  if (uVar6 != 0) {
    piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
    do {
      if (*(long *)(piVar7 + -2) == _DAT_01ede240) {
        puVar3 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
        goto LAB_00f874dc;
      }
      uVar6 = uVar6 - 1;
      piVar7 = piVar7 + 4;
    } while (uVar6 != 0);
  }
  puVar3 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar2,_DAT_01ede240,0);
LAB_00f874dc:
                    /* WARNING: Could not recover jumptable at 0x00f874ec. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)*puVar3)(plVar2,puVar3[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.Collections.Generic.IEnumerator<TResult>.get_Current  @ VA 0xF874F4 (file offset 0xF834F4)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_Collections_Generic_IEnumerator_TResult__get_Current (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F874F4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerator<TResult>_get_Current
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
           *__this,MethodInfo_F874F4 *method)

{
  undefined4 uVar1;
  undefined8 uVar2;
  long in_x2;
  long *plVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  
  plVar3 = *(long **)(*(long *)(in_x2 + 0x20) + 0xc0);
  uVar1 = *(undefined4 *)(plVar3[0xf] + 0xfc);
  uVar2 = il2cpp_codegen_get_instance_field_address(__this,*(long *)(*plVar3 + 0x80) + 0x20);
  UVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
          (*(code *)(undefined *)0x0)(method,uVar2,uVar1);
  return UVar4;
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.Collections.IEnumerator.Reset  @ VA 0xF87538 (file offset 0xF83538)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_Collections_IEnumerator_Reset (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F87538* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_IEnumerator_Reset
               (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
                *__this,MethodInfo_F87538 *method)

{
  System_NotSupportedException_o *__this_00;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,method);
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.Collections.IEnumerator.get_Current  @ VA 0xF8756C (file offset 0xF8356C)
// il2cpp signature: Il2CppObject* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_Collections_IEnumerator_get_Current (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F8756C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_IEnumerator_get_Current
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
           *__this,MethodInfo_F8756C *method)

{
  long lVar1;
  undefined8 uVar2;
  Il2CppObject *pIVar3;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__RGCTXs
  *pEVar4;
  ulong uVar5;
  undefined1 auStack_40 [8];
  long lStack_38;
  
  lVar1 = tpidr_el0;
  lStack_38 = *(long *)(lVar1 + 0x28);
  pEVar4 = method->klass->rgctx_data;
  uVar5 = (ulong)(pEVar4->_15_TResult->_2).actualSize;
  uVar2 = il2cpp_codegen_get_instance_field_address
                    (__this,(long)(pEVar4->
                                   _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                  ->_1).fields + 0x20);
  func_0x01d1c5e0(auStack_40 + -(uVar5 + 0xf & 0x1fffffff0),uVar2,uVar5);
  pIVar3 = (Il2CppObject *)
           func_0x00d216f0(method->klass->rgctx_data->_15_TResult,
                           auStack_40 + -(uVar5 + 0xf & 0x1fffffff0));
  if (*(long *)(lVar1 + 0x28) == lStack_38) {
    return pIVar3;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.Collections.Generic.IEnumerable<TResult>.GetEnumerator  @ VA 0xF87610 (file offset 0xF83610)
// il2cpp signature: System_Collections_Generic_IEnumerator_TResult__o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_Collections_Generic_IEnumerable_TResult__GetEnumerator (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F87610* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerator_TResult__o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerable<TResult>_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
           *__this,MethodInfo_F87610 *method)

{
  int iVar1;
  int32_t iVar2;
  int *piVar3;
  undefined4 *puVar4;
  EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
  *__this_00;
  undefined8 *puVar5;
  void *pvVar6;
  undefined8 uVar7;
  
  piVar3 = (int *)il2cpp_codegen_get_instance_field_address
                            (__this,(method->klass->rgctx_data->
                                     _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                    ->_1).fields);
  if (*piVar3 == -2) {
    piVar3 = (int *)il2cpp_codegen_get_instance_field_address
                              (__this,(long)(method->klass->rgctx_data->
                                             _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                            ->_1).fields + 0x40);
    iVar1 = *piVar3;
    iVar2 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
    if (iVar1 == iVar2) {
      pvVar6 = (method->klass->rgctx_data->
                _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
               ->_1).fields;
      func_0x00d215d4(pvVar6,4);
      puVar4 = (undefined4 *)il2cpp_codegen_get_instance_field_address(__this,pvVar6);
      *puVar4 = 0;
      __this_00 = __this;
      goto LAB_00f876e0;
    }
  }
  if ((*(ushort *)
        &(method->klass->rgctx_data->
          _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
         ->_2).field_0x6d & 1) == 0) {
    func_0x00d58bd8();
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
               *)il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (__this_00,0,
             (MethodInfo_F8604C *)
             method->klass->rgctx_data->
             _17_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult___ctor
            );
LAB_00f876e0:
  puVar5 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(long)(method->klass->rgctx_data->
                                    _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                   ->_1).fields + 0x80);
  if (__this_00 !=
      (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
       *)0x0) {
    uVar7 = *puVar5;
    pvVar6 = (method->klass->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar6 + 0x60,8);
    puVar5 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this_00,(long)pvVar6 + 0x60);
    *puVar5 = uVar7;
    puVar5 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(long)(method->klass->rgctx_data->
                                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                     ->_1).fields + 0xc0);
    uVar7 = *puVar5;
    pvVar6 = (method->klass->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar6 + 0xa0,8);
    puVar5 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this_00,(long)pvVar6 + 0xa0);
    *puVar5 = uVar7;
    puVar5 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(long)(method->klass->rgctx_data->
                                      _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
                                     ->_1).fields + 0x100);
    uVar7 = *puVar5;
    pvVar6 = (method->klass->rgctx_data->
              _0_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult_
             ->_1).fields;
    func_0x00d215d4((long)pvVar6 + 0xe0,8);
    puVar5 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this_00,(long)pvVar6 + 0xe0);
    *puVar5 = uVar7;
    return (System_Collections_Generic_IEnumerator_TResult__o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.EnumerableExtension.<ZipDefaults>d__23<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>$$System.Collections.IEnumerable.GetEnumerator  @ VA 0xF877E4 (file offset 0xF837E4)
// il2cpp signature: System_Collections_IEnumerator_o* EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23___Il2CppFullySharedGenericType____Il2CppFullySharedGenericType____Il2CppFullySharedGenericType___System_Collections_IEnumerable_GetEnumerator (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o* __this, const MethodInfo_F877E4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_IEnumerable_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__o
           *__this,MethodInfo_F877E4 *method)

{
  System_Collections_Generic_IEnumerator_TResult__o *pSVar1;
  
  pSVar1 = EuphoriaGames_DeathPark_Utils_EnumerableExtension_<ZipDefaults>d__23<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__System_Collections_Generic_IEnumerable<TResult>_GetEnumerator
                     (__this,(MethodInfo_F87610 *)
                             method->klass->rgctx_data->
                             _19_EuphoriaGames_DeathPark_Utils_EnumerableExtension__ZipDefaults_d__23_TFirst__TSecond__TResult__System_Collections_Generic_IEnumerable_TResult__GetEnumerator
                     );
  return (System_Collections_IEnumerator_o *)pSVar1;
}


