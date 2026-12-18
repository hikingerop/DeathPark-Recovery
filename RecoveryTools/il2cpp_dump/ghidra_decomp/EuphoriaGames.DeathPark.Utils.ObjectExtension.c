// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.ObjectExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.ObjectExtension$$Also<__Il2CppFullySharedGenericType>  @ VA 0xF461DC (file offset 0xF421DC)
// il2cpp signature: Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o EuphoriaGames_DeathPark_Utils_ObjectExtension__Also___Il2CppFullySharedGenericType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self, System_Action_T__o* block, const MethodInfo_F461DC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o
EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
          (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self,System_Action_T__o *block,
          MethodInfo_F461DC *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  uint uVar2;
  long lVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar4;
  void *pvVar5;
  MethodInfo_F461DC_RGCTXs *pMVar6;
  ulong uVar7;
  undefined8 *puVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_60;
  void *pvStack_58;
  
  pvVar5 = self.monitor;
  pUVar4 = self.klass;
  lVar3 = tpidr_el0;
  pvStack_58 = *(void **)(lVar3 + 0x28);
  pMVar6 = method->rgctx_data;
  pUStack_60 = pUVar4;
  if (pMVar6 == (MethodInfo_F461DC_RGCTXs *)0x0) {
    func_0x00d58c34(method);
    pMVar6 = method->rgctx_data;
  }
  uVar7 = (ulong)(pMVar6->_1_T->_2).actualSize;
  puVar8 = (undefined8 *)((long)&stack0xffffffffffffffa0 + -(uVar7 + 0xf & 0x1fffffff0));
  uVar2 = (pMVar6->_1_T->_1).byval_arg.bits;
  pUVar1 = pUVar4;
  if (-1 < (int)uVar2) {
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffa0;
  }
  func_0x01d1c5e0(puVar8,pUVar1,uVar7);
  if (pvVar5 == (void *)0x0) {
    if (*(void **)(lVar3 + 0x28) == pvStack_58) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    if (-1 < (int)uVar2) {
      puVar8 = (undefined8 *)*puVar8;
    }
    (**(code **)((long)pvVar5 + 0x18))
              (*(undefined8 *)((long)pvVar5 + 0x40),puVar8,*(undefined8 *)((long)pvVar5 + 0x28));
    if (-1 < (int)(method->rgctx_data->_1_T->_1).byval_arg.bits) {
      pUVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffa0;
    }
    UVar9 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
            func_0x01d1c660(block,pUVar4,uVar7);
    if (*(void **)(lVar3 + 0x28) == pvStack_58) {
      return UVar9;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.ObjectExtension$$GetDisplayTypeName<__Il2CppFullySharedGenericType>  @ VA 0xF462EC (file offset 0xF422EC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_ObjectExtension__GetDisplayTypeName___Il2CppFullySharedGenericType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self, const MethodInfo_F462EC* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_ObjectExtension__GetDisplayTypeName<__Il2CppFullySharedGenericType>
          (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self,MethodInfo_F462EC *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  long lVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  long lVar4;
  System_String_o *pSVar5;
  void *pvVar6;
  uint uVar7;
  System_RuntimeTypeHandle_o handle;
  ulong uVar8;
  long lVar9;
  long *plVar10;
  undefined1 auStack_70 [8];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_68;
  System_Type_o *pSStack_60;
  char *pcStack_58;
  
  pvVar6 = self.monitor;
  pUVar3 = self.klass;
  lVar2 = tpidr_el0;
  pcStack_58 = *(char **)(lVar2 + 0x28);
  plVar10 = *(long **)((long)pvVar6 + 0x38);
  pUStack_68 = pUVar3;
  if (plVar10 == (long *)0x0) {
    func_0x00d58c34(pvVar6);
    plVar10 = *(long **)((long)pvVar6 + 0x38);
  }
  lVar4 = *plVar10;
  uVar7 = *(uint *)(lVar4 + 0xfc);
  uVar8 = (ulong)uVar7;
  if ((*(ushort *)(lVar4 + 0x135) & 1) == 0) {
    lVar4 = func_0x00d58bd8();
    plVar10 = *(long **)((long)pvVar6 + 0x38);
    uVar7 = *(uint *)(lVar4 + 0xfc);
    lVar4 = *plVar10;
  }
  lVar9 = (long)(auStack_70 + -((ulong)(uVar7 + 0x10) + 0xf & 0x1fffffff0)) -
          (uVar8 + 0xf & 0x1fffffff0);
  pUVar1 = pUVar3;
  if (-1 < *(int *)(lVar4 + 0x28)) {
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff98;
  }
  func_0x01d1c5e0(lVar9,pUVar1,uVar8);
  uVar8 = func_0x00d217c4(*plVar10,lVar9);
  if ((uVar8 & 1) != 0) {
    plVar10 = *(long **)((long)pvVar6 + 0x38);
    lVar9 = *plVar10;
    lVar4 = lVar9;
    if ((*(ushort *)(lVar9 + 0x135) & 1) == 0) {
      lVar9 = func_0x00d58bd8(lVar9);
      plVar10 = *(long **)((long)pvVar6 + 0x38);
      lVar4 = *plVar10;
    }
    if (-1 < *(int *)(lVar4 + 0x28)) {
      pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff98;
    }
    func_0x00d221e8(lVar9,plVar10[1],auStack_70 + -((ulong)(uVar7 + 0x10) + 0xf & 0x1fffffff0),
                    pUVar3,0,&stack0xffffffffffffffa0);
    if (pSStack_60 != (System_Type_o *)0x0) goto LAB_00f4643c;
  }
  handle.fields.value =
       (System_RuntimeTypeHandle_Fields)
       ((System_RuntimeTypeHandle_Fields *)(*(long *)((long)pvVar6 + 0x38) + 0x10))->value;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSStack_60 = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
LAB_00f4643c:
  pSVar5 = EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName(pSStack_60,(MethodInfo *)0x0)
  ;
  if (*(char **)(lVar2 + 0x28) != pcStack_58) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  return pSVar5;
}



// ===== EuphoriaGames.DeathPark.Utils.ObjectExtension$$TryCast<__Il2CppFullySharedGenericType, object>  @ VA 0xF46474 (file offset 0xF42474)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_ObjectExtension__TryCast___Il2CppFullySharedGenericType__object_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o input, Il2CppObject** result, const MethodInfo_F46474* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_ObjectExtension__TryCast<__Il2CppFullySharedGenericType,_object>
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o input,Il2CppObject **result,
               MethodInfo_F46474 *method)

{
  uint uVar1;
  long lVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  undefined8 uVar4;
  long lVar5;
  Il2CppClass *pIVar6;
  Il2CppObject *pIVar7;
  void *pvVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_50;
  void *pvStack_48;
  
  pUVar3 = input.klass;
  lVar2 = tpidr_el0;
  pvStack_48 = *(void **)(lVar2 + 0x28);
  pIVar7 = result[7];
  pUStack_50 = pUVar3;
  if (pIVar7 == (Il2CppObject *)0x0) {
    func_0x00d58c34(result);
    pIVar7 = result[7];
  }
  pvVar8 = pIVar7->monitor;
  uVar1 = *(uint *)((long)pvVar8 + 0xfc);
  if (-1 < *(int *)((long)pvVar8 + 0x28)) {
    pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffb0;
  }
  func_0x01d1c5e0((undefined1 *)
                  ((long)&stack0xffffffffffffffb0 + -((ulong)uVar1 + 0xf & 0x1fffffff0)),pUVar3);
  uVar4 = func_0x00d216f0(pvVar8,(undefined1 *)
                                 ((long)&stack0xffffffffffffffb0 +
                                 -((ulong)uVar1 + 0xf & 0x1fffffff0)));
  pIVar6 = result[7][1].klass;
  if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
    pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
  }
  lVar5 = il2cpp_codegen_isinst(uVar4,pIVar6);
  *(long *)input.monitor = lVar5;
  pIVar6 = result[7][1].klass;
  if ((*(ushort *)&(pIVar6->_2).field_0x6d & 1) == 0) {
    pIVar6 = (Il2CppClass *)func_0x00d58bd8(pIVar6);
  }
  il2cpp_codegen_isinst(uVar4,pIVar6);
                    /* WARNING: Load size is inaccurate */
  if (*(void **)(lVar2 + 0x28) == pvStack_48) {
    return *input.monitor != 0;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Utils.ObjectExtension$$TryGetValue<__Il2CppFullySharedGenericStructType>  @ VA 0xF4658C (file offset 0xF4258C)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_ObjectExtension__TryGetValue___Il2CppFullySharedGenericStructType_ (System_Nullable_T__o self, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericStructType_o* result, const MethodInfo_F4658C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_ObjectExtension__TryGetValue<__Il2CppFullySharedGenericStructType>
               (System_Nullable_T__o self,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericStructType_o *result,
               MethodInfo_F4658C *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  undefined8 uVar4;
  char *pcVar5;
  long lVar6;
  long lVar7;
  ulong uVar8;
  long lVar9;
  undefined1 auStack_60 [8];
  long lStack_58;
  
  lVar3 = tpidr_el0;
  lStack_58 = *(long *)(lVar3 + 0x28);
  lVar6 = *(long *)(result + 0x38);
  if (lVar6 == 0) {
    func_0x00d58c34(result);
    lVar6 = *(long *)(result + 0x38);
  }
  uVar8 = (ulong)*(uint *)(*(long *)(lVar6 + 0x20) + 0xfc);
  lVar9 = *(long *)(lVar6 + 0x10);
  lVar7 = *(long *)(lVar9 + 0x20);
  uVar2 = *(ushort *)(lVar7 + 0x135);
  lVar6 = lVar7;
  if ((uVar2 & 1) == 0) {
    lVar7 = func_0x00d58bd8(lVar7);
    lVar6 = *(long *)(lVar9 + 0x20);
    uVar2 = *(ushort *)(lVar6 + 0x135);
  }
  uVar1 = *(undefined4 *)(**(long **)(lVar7 + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (self.fields._0_8_,
                     *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(auStack_60 + -(uVar8 + 0xf & 0x1fffffff0),uVar4,uVar1);
  func_0x01d1c5e0(self.fields.value,auStack_60 + -(uVar8 + 0xf & 0x1fffffff0),uVar8);
  lVar6 = *(long *)(result + 0x38);
  if ((*(ushort *)(*(long *)(lVar6 + 0x20) + 0x135) & 1) == 0) {
    func_0x00d58bd8();
    lVar6 = *(long *)(result + 0x38);
  }
  lVar6 = *(long *)(*(long *)(lVar6 + 0x28) + 0x20);
  if ((*(ushort *)(lVar6 + 0x135) & 1) == 0) {
    lVar6 = func_0x00d58bd8();
  }
  pcVar5 = (char *)il2cpp_codegen_get_instance_field_address
                             (self.fields._0_8_,
                              *(undefined8 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80));
  if (*(long *)(lVar3 + 0x28) != lStack_58) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  return *pcVar5 != '\0';
}


