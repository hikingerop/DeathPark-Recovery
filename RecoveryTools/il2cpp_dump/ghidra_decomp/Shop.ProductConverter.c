// Ghidra 11.4.2 decompilation of IL2CPP class Shop.ProductConverter from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Shop.ProductConverter$$GetAllProducts  @ VA 0xE9F348 (file offset 0xE9B348)
// il2cpp signature: Shop_Product_array* Shop_ProductConverter__GetAllProducts (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Shop_Product_array * Shop_ProductConverter__GetAllProducts(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  undefined8 uVar1;
  System_Type_o *enumType;
  Shop_Product_array *pSVar2;
  Shop_Product_array *pSVar3;
  
  if ((bRam000000000205a609 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb058);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4fa0);
    bRam000000000205a609 = 1;
  }
  handle.fields.value = _DAT_01ed4fa0;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  enumType = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(lRam00000000020673d0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lRam00000000020673d0);
  }
  pSVar2 = (Shop_Product_array *)System_Enum__GetValues(enumType,(MethodInfo *)0x0);
  uVar1 = _DAT_01edb058;
  pSVar3 = pSVar2;
  if (pSVar2 != (Shop_Product_array *)0x0) {
    pSVar3 = (Shop_Product_array *)il2cpp_codegen_isinst(pSVar2,_DAT_01edb058);
    if (pSVar3 == (Shop_Product_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_invalid_cast_exception(pSVar2,uVar1);
    }
  }
  return pSVar3;
}



// ===== Shop.ProductConverter$$GetProductByPurchaseId  @ VA 0xE9F408 (file offset 0xE9B408)
// il2cpp signature: System_Nullable_Product__o Shop_ProductConverter__GetProductByPurchaseId (System_String_o* id, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Nullable_Product__o
Shop_ProductConverter__GetProductByPurchaseId(System_String_o *id,MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  bool bVar3;
  MethodInfo *method_00;
  Shop_Product_array *pSVar4;
  System_Enum_o *value;
  System_String_o *a;
  System_Nullable_Product__Fields SVar5;
  ulong uVar6;
  ulong uVar7;
  System_Nullable_Product__Fields SStack_48;
  int32_t iStack_34;
  
  method_00 = (MethodInfo *)id;
  if ((bRam000000000205a60a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Product>__ctor__);
    method_00 = (MethodInfo *)il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    bRam000000000205a60a = 1;
  }
  pSVar4 = Shop_ProductConverter__GetAllProducts(method_00);
  if (pSVar4 == (Shop_Product_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (0 < (int)pSVar4->max_length) {
    uVar7 = 0;
    uVar6 = pSVar4->max_length & 0xffffffff;
    do {
      if (uVar6 <= uVar7) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      iVar2 = pSVar4->m_Items[uVar7];
      iStack_34 = iVar2;
      value = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_34);
      a = EnumExtention__GetPurchaseId(value,(MethodInfo *)0x0);
      bVar3 = System_String__op_Equality(a,id,(MethodInfo *)0x0);
      if (bVar3) {
        SStack_48.hasValue = false;
        SStack_48._1_3_ = 0;
        SStack_48.value = 0;
        iStack_34 = iVar2;
        System_Nullable<__Il2CppFullySharedGenericStructType>___ctor
                  (&SStack_48,&iStack_34,_Method_System_Nullable<Product>__ctor__);
        return (System_Nullable_Product__o)SStack_48;
      }
      uVar1 = (uint)pSVar4->max_length;
      uVar6 = (ulong)uVar1;
      uVar7 = uVar7 + 1;
    } while ((long)uVar7 < (long)(int)uVar1);
  }
  SVar5.hasValue = false;
  SVar5._1_3_ = 0;
  SVar5.value = 0;
  return (System_Nullable_Product__o)SVar5;
}


