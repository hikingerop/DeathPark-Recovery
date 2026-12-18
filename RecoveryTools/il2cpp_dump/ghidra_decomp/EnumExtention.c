// Ghidra 11.4.2 decompilation of IL2CPP class EnumExtention from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnumExtention$$GetName  @ VA 0xE47594 (file offset 0xE43594)
// il2cpp signature: System_String_o* EnumExtention__GetName (System_Enum_o* value, bool throwException, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EnumExtention__GetName(System_Enum_o *value,bool throwException,MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  System_Type_o *pSVar1;
  System_String_o *pSVar2;
  System_Reflection_FieldInfo_o *pSVar3;
  long lVar4;
  long *plVar5;
  System_NotImplementedException_o *__this;
  undefined8 uVar6;
  long lVar7;
  
  if ((bRam000000000205a26d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4740);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd470);
    bRam000000000205a26d = 1;
  }
  if (value != (System_Enum_o *)0x0) {
    pSVar1 = System_Object__GetType((Il2CppObject *)value,(MethodInfo *)0x0);
    pSVar2 = (System_String_o *)
             (*(value->klass->vtable)._3_ToString.methodPtr)
                       (value,(value->klass->vtable)._3_ToString.method);
    if (pSVar1 != (System_Type_o *)0x0) {
      pSVar3 = System_Type__GetField(pSVar1,pSVar2,(MethodInfo *)0x0);
      handle.fields.value = _DAT_01ed4740;
      if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(lRam0000000002067418);
      }
      pSVar1 = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
      if (pSVar3 != (System_Reflection_FieldInfo_o *)0x0) {
        lVar4 = (*(pSVar3->klass->vtable)._14_GetCustomAttributes.methodPtr)
                          (pSVar3,pSVar1,0,(pSVar3->klass->vtable)._14_GetCustomAttributes.method);
        if (lVar4 != 0) {
          lVar7 = *(long *)(lVar4 + 0x18);
          if (lVar7 == 0) {
            if (throwException) {
              il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfce0);
              __this = (System_NotImplementedException_o *)il2cpp_codegen_object_new();
              pSVar2 = (System_String_o *)
                       il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15782);
              System_NotImplementedException___ctor(__this,pSVar2,(MethodInfo *)0x0);
              uVar6 = il2cpp_codegen_initialize_runtime_metadata_b(&Method_EnumExtention_GetName__);
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(__this,uVar6);
            }
            pSVar2 = (System_String_o *)0x0;
          }
          else {
            if ((int)lVar7 == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            plVar5 = *(long **)(lVar4 + ((lVar7 << 0x20) + -0x100000000 >> 0x1d) + 0x20);
            if (plVar5 == (long *)0x0) goto LAB_00e476d4;
            if ((*(byte *)(*plVar5 + 0x130) < *(byte *)(_DAT_01edd470 + 0x130)) ||
               (*(long *)(*(long *)(*plVar5 + 200) + (ulong)*(byte *)(_DAT_01edd470 + 0x130) * 8 +
                         -8) != _DAT_01edd470)) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_invalid_cast_exception();
            }
            pSVar2 = (System_String_o *)plVar5[2];
          }
          return pSVar2;
        }
      }
    }
  }
LAB_00e476d4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnumExtention$$GetPurchaseId  @ VA 0xE47728 (file offset 0xE43728)
// il2cpp signature: System_String_o* EnumExtention__GetPurchaseId (System_Enum_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * EnumExtention__GetPurchaseId(System_Enum_o *value,MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  System_Type_o *pSVar1;
  System_String_o *pSVar2;
  System_Reflection_FieldInfo_o *pSVar3;
  long lVar4;
  long *plVar5;
  System_NotImplementedException_o *__this;
  undefined8 uVar6;
  long lVar7;
  
  if ((bRam000000000205a26e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4748);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd478);
    bRam000000000205a26e = 1;
  }
  if (value != (System_Enum_o *)0x0) {
    pSVar1 = System_Object__GetType((Il2CppObject *)value,(MethodInfo *)0x0);
    pSVar2 = (System_String_o *)
             (*(value->klass->vtable)._3_ToString.methodPtr)
                       (value,(value->klass->vtable)._3_ToString.method);
    if (pSVar1 != (System_Type_o *)0x0) {
      pSVar3 = System_Type__GetField(pSVar1,pSVar2,(MethodInfo *)0x0);
      handle.fields.value = _DAT_01ed4748;
      if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(lRam0000000002067418);
      }
      pSVar1 = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
      if (pSVar3 != (System_Reflection_FieldInfo_o *)0x0) {
        lVar4 = (*(pSVar3->klass->vtable)._14_GetCustomAttributes.methodPtr)
                          (pSVar3,pSVar1,0,(pSVar3->klass->vtable)._14_GetCustomAttributes.method);
        if (lVar4 != 0) {
          lVar7 = *(long *)(lVar4 + 0x18);
          if (lVar7 == 0) {
            il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfce0);
            __this = (System_NotImplementedException_o *)il2cpp_codegen_object_new();
            pSVar2 = (System_String_o *)
                     il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15782);
            System_NotImplementedException___ctor(__this,pSVar2,(MethodInfo *)0x0);
            uVar6 = il2cpp_codegen_initialize_runtime_metadata_b
                              (&Method_EnumExtention_GetPurchaseId__);
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_exception(__this,uVar6);
          }
          if ((int)lVar7 == 0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          plVar5 = *(long **)(lVar4 + ((lVar7 << 0x20) + -0x100000000 >> 0x1d) + 0x20);
          if (plVar5 != (long *)0x0) {
            if ((*(byte *)(_DAT_01edd478 + 0x130) <= *(byte *)(*plVar5 + 0x130)) &&
               (*(long *)(*(long *)(*plVar5 + 200) + (ulong)*(byte *)(_DAT_01edd478 + 0x130) * 8 +
                         -8) == _DAT_01edd478)) {
              return (System_String_o *)plVar5[2];
            }
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_invalid_cast_exception();
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnumExtention$$GetPurchaseType  @ VA 0xE478AC (file offset 0xE438AC)
// il2cpp signature: int32_t EnumExtention__GetPurchaseType (System_Enum_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EnumExtention__GetPurchaseType(System_Enum_o *value,MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  System_Type_o *pSVar1;
  System_String_o *pSVar2;
  System_Reflection_FieldInfo_o *pSVar3;
  long lVar4;
  long *plVar5;
  System_NotImplementedException_o *__this;
  undefined8 uVar6;
  long lVar7;
  
  if ((bRam000000000205a26f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4750);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd480);
    bRam000000000205a26f = 1;
  }
  if (value != (System_Enum_o *)0x0) {
    pSVar1 = System_Object__GetType((Il2CppObject *)value,(MethodInfo *)0x0);
    pSVar2 = (System_String_o *)
             (*(value->klass->vtable)._3_ToString.methodPtr)
                       (value,(value->klass->vtable)._3_ToString.method);
    if (pSVar1 != (System_Type_o *)0x0) {
      pSVar3 = System_Type__GetField(pSVar1,pSVar2,(MethodInfo *)0x0);
      handle.fields.value = _DAT_01ed4750;
      if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(lRam0000000002067418);
      }
      pSVar1 = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
      if (pSVar3 != (System_Reflection_FieldInfo_o *)0x0) {
        lVar4 = (*(pSVar3->klass->vtable)._14_GetCustomAttributes.methodPtr)
                          (pSVar3,pSVar1,0,(pSVar3->klass->vtable)._14_GetCustomAttributes.method);
        if (lVar4 != 0) {
          lVar7 = *(long *)(lVar4 + 0x18);
          if (lVar7 == 0) {
            il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfce0);
            __this = (System_NotImplementedException_o *)il2cpp_codegen_object_new();
            pSVar2 = (System_String_o *)
                     il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15782);
            System_NotImplementedException___ctor(__this,pSVar2,(MethodInfo *)0x0);
            uVar6 = il2cpp_codegen_initialize_runtime_metadata_b
                              (&Method_EnumExtention_GetPurchaseType__);
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_exception(__this,uVar6);
          }
          if ((int)lVar7 == 0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          plVar5 = *(long **)(lVar4 + ((lVar7 << 0x20) + -0x100000000 >> 0x1d) + 0x20);
          if (plVar5 != (long *)0x0) {
            if ((*(byte *)(_DAT_01edd480 + 0x130) <= *(byte *)(*plVar5 + 0x130)) &&
               (*(long *)(*(long *)(*plVar5 + 200) + (ulong)*(byte *)(_DAT_01edd480 + 0x130) * 8 +
                         -8) == _DAT_01edd480)) {
              return (int32_t)plVar5[2];
            }
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_invalid_cast_exception();
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


