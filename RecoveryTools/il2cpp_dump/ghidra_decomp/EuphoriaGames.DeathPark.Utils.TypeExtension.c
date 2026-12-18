// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.TypeExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.TypeExtension$$GetDisplayName  @ VA 0xEB0FDC (file offset 0xEACFDC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName (System_Type_o* type, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName(System_Type_o *type,MethodInfo *method)

{
  bool bVar1;
  int32_t length;
  System_String_o *pSVar2;
  ulong uVar3;
  long *plVar4;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__TResult__o *selector;
  System_Collections_Generic_IEnumerable_TResult__o *source_00;
  System_Collections_Generic_List_TSource__o *values;
  System_String_o *str2;
  MethodInfo *extraout_x1;
  System_Type_c *pSVar5;
  undefined1 auVar6 [16];
  
  if ((bRam000000000205a705 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<Type,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToList<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7d48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_TypeExtension_GetDisplayName__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10780);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13877);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1564);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_788);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1813);
    bRam000000000205a705 = 1;
    method = extraout_x1;
  }
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lRam0000000002067418,method);
  }
  bVar1 = System_Type__op_Equality(type,(System_Type_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    return _StringLiteral_13877;
  }
  if (type != (System_Type_o *)0x0) {
    bVar1 = System_Type__get_IsArray(type,(MethodInfo *)0x0);
    pSVar5 = type->klass;
    if (bVar1) {
      auVar6 = (*(pSVar5->vtable)._48_unknown.methodPtr)(type,(pSVar5->vtable)._48_unknown.method);
      pSVar2 = EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName
                         (auVar6._0_8_,auVar6._8_8_);
      pSVar2 = System_String__Concat(pSVar2,_StringLiteral_10780,(MethodInfo *)0x0);
      return pSVar2;
    }
    uVar3 = (*(pSVar5->vtable)._42_get_IsGenericType.methodPtr)
                      (type,(pSVar5->vtable)._42_get_IsGenericType.method);
    pSVar5 = type->klass;
    if ((uVar3 & 1) == 0) {
                    /* WARNING: Could not recover jumptable at 0x00eb122c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      pSVar2 = (System_String_o *)
               (*(pSVar5->vtable)._8_unknown.methodPtr)(type,(pSVar5->vtable)._8_unknown.method);
      return pSVar2;
    }
    plVar4 = (long *)(*(pSVar5->vtable)._50_GetGenericTypeDefinition.methodPtr)
                               (type,(pSVar5->vtable)._50_GetGenericTypeDefinition.method);
    if (plVar4 != (long *)0x0) {
      pSVar2 = (System_String_o *)
               (**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
      if (pSVar2 != (System_String_o *)0x0) {
        length = System_String__IndexOf(pSVar2,0x60,(MethodInfo *)0x0);
        if (length != -1) {
          pSVar2 = System_String__Substring(pSVar2,0,length,(MethodInfo *)0x0);
        }
        source = (System_Collections_Generic_IEnumerable_TSource__o *)
                 (*(type->klass->vtable)._52_GetGenericArguments.methodPtr)
                           (type,(type->klass->vtable)._52_GetGenericArguments.method);
        selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7d48);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        source_00 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                              (source,selector,_Method_System_Linq_Enumerable_Select<Type,_string>__
                              );
        values = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                           ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                            _Method_System_Linq_Enumerable_ToList<string>__);
        str2 = System_String__Join(_StringLiteral_788,
                                   (System_Collections_Generic_IEnumerable_string__o *)values,
                                   (MethodInfo *)0x0);
        pSVar2 = System_String__Concat
                           (pSVar2,_StringLiteral_1564,str2,_StringLiteral_1813,(MethodInfo *)0x0);
        return pSVar2;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


