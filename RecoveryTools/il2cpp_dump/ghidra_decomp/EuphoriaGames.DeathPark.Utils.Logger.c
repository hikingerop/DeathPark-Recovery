// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.Logger from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.Logger$$get_Level  @ VA 0xEB0A54 (file offset 0xEACA54)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_Utils_Logger__get_Level (EuphoriaGames_DeathPark_Utils_Logger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_Utils_Logger__get_Level
                  (EuphoriaGames_DeathPark_Utils_Logger_o *__this,MethodInfo *method)

{
  return (__this->fields)._level;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Trace  @ VA 0xEB0A5C (file offset 0xEACA5C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Trace (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Trace
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Object_array *args,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,0,3,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$LogInternal  @ VA 0xEB0A6C (file offset 0xEACA6C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__LogInternal (EuphoriaGames_DeathPark_Utils_Logger_o* __this, int32_t entryLevel, int32_t entryType, System_Object_array* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__LogInternal
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,int32_t entryLevel,int32_t entryType,
               System_Object_array *args,MethodInfo *method)

{
  System_Func_TSource__TResult__o *selector;
  System_Collections_Generic_IEnumerable_TResult__o *values;
  System_String_o *pSVar1;
  undefined8 *puVar2;
  long lVar3;
  ulong uVar4;
  int *piVar5;
  UnityEngine_Object_o *pUVar6;
  System_String_o *str0;
  long *plVar7;
  
  if ((bRam000000000205a6e8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<object,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7b90);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede508);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_Format__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_109);
    bRam000000000205a6e8 = 1;
  }
  if (entryLevel < (__this->fields)._level) {
    return;
  }
  str0 = (__this->fields)._prefix;
  selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7b90);
  System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
  values = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)args,selector,
                      _Method_System_Linq_Enumerable_Select<object,_string>__);
  pSVar1 = System_String__Join(_StringLiteral_109,
                               (System_Collections_Generic_IEnumerable_string__o *)values,
                               (MethodInfo *)0x0);
  pSVar1 = System_String__Concat(str0,pSVar1,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48);
  }
  if (cRam000000000205a740 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    cRam000000000205a740 = '\x01';
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  plVar7 = *(long **)(*(long *)(_DAT_01edce48 + 0xb8) + 8);
  if (plVar7 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar3 = *plVar7;
  pUVar6 = (__this->fields)._context;
  uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
  if (uVar4 != 0) {
    piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
    do {
      if (*(long *)(piVar5 + -2) == _DAT_01ede508) {
        puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 4) * 0x10 + 0x138);
        goto LAB_00eb0c40;
      }
      uVar4 = uVar4 - 1;
      piVar5 = piVar5 + 4;
    } while (uVar4 != 0);
  }
  puVar2 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar7,_DAT_01ede508,4);
LAB_00eb0c40:
                    /* WARNING: Could not recover jumptable at 0x00eb0c68. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)*puVar2)(plVar7,entryType,pSVar1,pUVar6,puVar2[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Log  @ VA 0xEB0C70 (file offset 0xEACC70)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Log (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Log
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Object_array *args,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,1,3,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Warn  @ VA 0xEB0C80 (file offset 0xEACC80)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Warn (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Warn
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Object_array *args,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,2,2,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Error  @ VA 0xEB0C90 (file offset 0xEACC90)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Error (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Error
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Object_array *args,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,3,0,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Error  @ VA 0xEB0CA0 (file offset 0xEACCA0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Error (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Exception_o* exception, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Error
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Exception_o *exception,
               MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Logger__LogExceptionInternal(__this,exception,method);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$LogExceptionInternal  @ VA 0xEB0CA4 (file offset 0xEACCA4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__LogExceptionInternal (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_Exception_o* exception, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__LogExceptionInternal
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_Exception_o *exception,
               MethodInfo *method)

{
  undefined8 *puVar1;
  long lVar2;
  ulong uVar3;
  int *piVar4;
  UnityEngine_Object_o *pUVar5;
  long *plVar6;
  
  if ((bRam000000000205a6e9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede500);
    bRam000000000205a6e9 = 1;
  }
  if (3 < (__this->fields)._level) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a740 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    cRam000000000205a740 = '\x01';
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  plVar6 = *(long **)(*(long *)(_DAT_01edce48 + 0xb8) + 8);
  if (plVar6 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar2 = *plVar6;
  pUVar5 = (__this->fields)._context;
  uVar3 = (ulong)*(ushort *)(lVar2 + 0x12e);
  if (uVar3 != 0) {
    piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
    do {
      if (*(long *)(piVar4 + -2) == _DAT_01ede500) {
        puVar1 = (undefined8 *)(lVar2 + (long)(*piVar4 + 1) * 0x10 + 0x138);
        goto LAB_00eb0db4;
      }
      uVar3 = uVar3 - 1;
      piVar4 = piVar4 + 4;
    } while (uVar3 != 0);
  }
  puVar1 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ede500,1);
LAB_00eb0db4:
                    /* WARNING: Could not recover jumptable at 0x00eb0dd0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)*puVar1)(plVar6,exception,pUVar5,puVar1[1]);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Assert  @ VA 0xEB0DD8 (file offset 0xEACDD8)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__Assert (EuphoriaGames_DeathPark_Utils_Logger_o* __this, bool condition, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__Assert
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,bool condition,
               System_Object_array *args,MethodInfo *method)

{
  MethodInfo *in_x4;
  
  if (condition) {
    return;
  }
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,4,1,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$AssertInternal  @ VA 0xEB0DF0 (file offset 0xEACDF0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__AssertInternal (EuphoriaGames_DeathPark_Utils_Logger_o* __this, bool condition, System_Object_array* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__AssertInternal
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,bool condition,
               System_Object_array *args,MethodInfo *method)

{
  MethodInfo *in_x4;
  
  if (condition) {
    return;
  }
  EuphoriaGames_DeathPark_Utils_Logger__LogInternal(__this,4,1,args,in_x4);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Create  @ VA 0xEB0E08 (file offset 0xEACE08)
// il2cpp signature: EuphoriaGames_DeathPark_Utils_Logger_o* EuphoriaGames_DeathPark_Utils_Logger__Create (UnityEngine_Component_o* component, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EuphoriaGames_DeathPark_Utils_Logger_o *
EuphoriaGames_DeathPark_Utils_Logger__Create
          (UnityEngine_Component_o *component,int32_t level,MethodInfo *method)

{
  System_Type_o *pSVar1;
  System_String_o *tag;
  UnityEngine_Object_o *context;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this;
  MethodInfo *in_x4;
  
  if ((bRam000000000205a6e6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    bRam000000000205a6e6 = 1;
  }
  if ((component != (UnityEngine_Component_o *)0x0) &&
     (pSVar1 = System_Object__GetType((Il2CppObject *)component,(MethodInfo *)0x0),
     pSVar1 != (System_Type_o *)0x0)) {
    tag = (System_String_o *)
          (*(pSVar1->klass->vtable)._8_unknown.methodPtr)
                    (pSVar1,(pSVar1->klass->vtable)._8_unknown.method);
    context = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject(component,(MethodInfo *)0x0);
    __this = (EuphoriaGames_DeathPark_Utils_Logger_o *)il2cpp_codegen_object_new(_DAT_01edf530);
    EuphoriaGames_DeathPark_Utils_Logger___ctor(__this,tag,level,context,in_x4);
    return __this;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$.ctor  @ VA 0xEB0EB0 (file offset 0xEACEB0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger___ctor (EuphoriaGames_DeathPark_Utils_Logger_o* __this, System_String_o* tag, int32_t level, UnityEngine_Object_o* context, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger___ctor
               (EuphoriaGames_DeathPark_Utils_Logger_o *__this,System_String_o *tag,int32_t level,
               UnityEngine_Object_o *context,MethodInfo *method)

{
  bool bVar1;
  System_String_o *pSVar2;
  
  if ((bRam000000000205a6ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1541);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_0);
    bRam000000000205a6ea = 1;
  }
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  bVar1 = System_String__IsNullOrEmpty(tag,(MethodInfo *)0x0);
  pSVar2 = _StringLiteral_0;
  if (!bVar1) {
    pSVar2 = System_String__Concat(tag,_StringLiteral_1541,(MethodInfo *)0x0);
  }
  if (__this == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  (__this->fields)._prefix = pSVar2;
  (__this->fields)._level = level;
  (__this->fields)._context = context;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Create  @ VA 0xEB0F60 (file offset 0xEACF60)
// il2cpp signature: EuphoriaGames_DeathPark_Utils_Logger_o* EuphoriaGames_DeathPark_Utils_Logger__Create (System_Type_o* type, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EuphoriaGames_DeathPark_Utils_Logger_o *
EuphoriaGames_DeathPark_Utils_Logger__Create(System_Type_o *type,int32_t level,MethodInfo *method)

{
  System_String_o *tag;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *in_x4;
  
  method_00 = (MethodInfo *)(ulong)(uint)level;
  if ((bRam000000000205a6e7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    bRam000000000205a6e7 = 1;
    method_00 = extraout_x1;
  }
  tag = EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName(type,method_00);
  __this = (EuphoriaGames_DeathPark_Utils_Logger_o *)il2cpp_codegen_object_new(_DAT_01edf530);
  EuphoriaGames_DeathPark_Utils_Logger___ctor(__this,tag,level,(UnityEngine_Object_o *)0x0,in_x4);
  return __this;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$.cctor  @ VA 0xEB1234 (file offset 0xEAD234)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger___cctor(MethodInfo *method)

{
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this;
  System_Func_T__string__o *pSVar1;
  
  if ((bRam000000000205a6eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6c98);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ce0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7908);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<DateTime>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Thread>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_<>c_<_cctor>b__20_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_<>c_<_cctor>b__20_1__);
    il2cpp_codegen_initialize_runtime_metadata(&EuphoriaGames_DeathPark_Utils_Logger_<>c_TypeInfo);
    bRam000000000205a6eb = 1;
  }
  __this = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
           il2cpp_codegen_object_new(_DAT_01ed6c98);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (__this,
             _Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>__ctor__);
  **(undefined8 **)(_DAT_01edf530 + 0xb8) = __this;
  if (*(int *)(_EuphoriaGames_DeathPark_Utils_Logger_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7908);
  System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<DateTime>__);
  pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7ce0);
  System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Thread>__);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Format  @ VA 0xEB13D8 (file offset 0xEAD3D8)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_Logger__Format (Il2CppObject* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_Logger__Format(Il2CppObject *value,MethodInfo *method)

{
  bool bVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *left;
  long *plVar2;
  System_Globalization_CultureInfo_o *pSVar3;
  undefined8 *puVar4;
  System_String_o *pSVar5;
  MethodInfo_FCC60C *in_x4;
  System_Type_c *pSVar6;
  long lVar7;
  ulong uVar8;
  int *piVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  long lStack_40;
  System_String_o *pSStack_38;
  
  if ((bRam000000000205a6ec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc9c0);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>_TryGetValue__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede368);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13877);
    bRam000000000205a6ec = 1;
  }
  lStack_40 = 0;
  if (value == (Il2CppObject *)0x0) {
    return _StringLiteral_13877;
  }
  left = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Object__GetType(value,(MethodInfo *)0x0);
  while( true ) {
    if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = System_Type__op_Inequality((System_Type_o *)left,(System_Type_o *)0x0,(MethodInfo *)0x0)
    ;
    if (!bVar1) {
      plVar2 = (long *)il2cpp_codegen_isinst(value,_DAT_01ede368);
      if (plVar2 == (long *)0x0) {
        pSVar5 = (System_String_o *)
                 (*value->klass->vtable[3].methodPtr)(value,value->klass->vtable[3].method);
        return pSVar5;
      }
      if (*(int *)(_DAT_01edc9c0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar3 = System_Globalization_CultureInfo__get_InvariantCulture((MethodInfo *)0x0);
      lVar7 = *plVar2;
      uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
      if (uVar8 == 0) goto LAB_00eb1560;
      piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
      goto LAB_00eb1548;
    }
    if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((System_Collections_Generic_Dictionary_TKey__TValue__o *)
        **(undefined8 **)(_DAT_01edf530 + 0xb8) ==
        (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) goto LAB_00eb15e0;
    key.monitor = &lStack_40;
    key.klass = left;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)
                       **(undefined8 **)(_DAT_01edf530 + 0xb8),key,
                       _Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>_TryGetValue__
                       ,in_x4);
    if (bVar1) break;
    if (left == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) goto LAB_00eb15e0;
    pSVar6 = (System_Type_c *)(left->_1).image;
    left = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (*(pSVar6->vtable)._114_unknown.methodPtr)(left,(pSVar6->vtable)._114_unknown.method);
  }
  if (lStack_40 != 0) {
    (**(code **)(lStack_40 + 0x18))
              (*(undefined8 *)(lStack_40 + 0x40),value,&pSStack_38,*(undefined8 *)(lStack_40 + 0x28)
              );
    return pSStack_38;
  }
LAB_00eb15e0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
  while( true ) {
    uVar8 = uVar8 - 1;
    piVar9 = piVar9 + 4;
    if (uVar8 == 0) break;
LAB_00eb1548:
    if (*(long *)(piVar9 + -2) == _DAT_01ede368) {
      puVar4 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
      goto LAB_00eb15b8;
    }
  }
LAB_00eb1560:
  puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar2,_DAT_01ede368,0);
LAB_00eb15b8:
  pSVar5 = (System_String_o *)(*(code *)*puVar4)(plVar2,0,pSVar3,puVar4[1]);
  return pSVar5;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c$$.cctor  @ VA 0xEB15E4 (file offset 0xEAD5E4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a6ed & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EuphoriaGames_DeathPark_Utils_Logger_<>c_TypeInfo);
    bRam000000000205a6ed = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new(_EuphoriaGames_DeathPark_Utils_Logger_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_Utils_Logger_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c$$.ctor  @ VA 0xEB1640 (file offset 0xEAD640)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger___c___ctor (EuphoriaGames_DeathPark_Utils_Logger___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger_<>c___ctor
               (EuphoriaGames_DeathPark_Utils_Logger___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c$$<.cctor>b__20_0  @ VA 0xEB1648 (file offset 0xEAD648)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_Logger___c____cctor_b__20_0 (EuphoriaGames_DeathPark_Utils_Logger___c_o* __this, System_DateTime_o time, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_Logger_<>c__<_cctor>b__20_0
          (EuphoriaGames_DeathPark_Utils_Logger___c_o *__this,System_DateTime_o time,
          MethodInfo *method)

{
  System_Globalization_CultureInfo_o *provider;
  System_String_o *pSVar1;
  System_DateTime_Fields SStack_18;
  
  SStack_18 = time.fields._dateData;
  if ((bRam000000000205a6ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc9c0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15522);
    bRam000000000205a6ee = 1;
  }
  if (*(int *)(_DAT_01edc9c0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  provider = System_Globalization_CultureInfo__get_InvariantCulture((MethodInfo *)0x0);
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
  }
  pSVar1 = System_DateTime__ToString
                     ((System_DateTime_o)&SStack_18,_StringLiteral_15522,
                      (System_IFormatProvider_o *)provider,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c$$<.cctor>b__20_1  @ VA 0xEB16F4 (file offset 0xEAD6F4)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_Logger___c____cctor_b__20_1 (EuphoriaGames_DeathPark_Utils_Logger___c_o* __this, System_Threading_Thread_o* thread, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_Logger_<>c__<_cctor>b__20_1
          (EuphoriaGames_DeathPark_Utils_Logger___c_o *__this,System_Threading_Thread_o *thread,
          MethodInfo *method)

{
  bool bVar1;
  int32_t value;
  System_Text_StringBuilder_o *pSVar2;
  System_String_o *pSVar3;
  undefined8 *puVar4;
  
  if ((bRam000000000205a6ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_290);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_208);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_249);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9574);
    bRam000000000205a6ef = 1;
  }
  pSVar2 = (System_Text_StringBuilder_o *)
           il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
  System_Text_StringBuilder___ctor(pSVar2,(MethodInfo *)0x0);
  if ((((pSVar2 != (System_Text_StringBuilder_o *)0x0) &&
       (pSVar2 = System_Text_StringBuilder__Append(pSVar2,_StringLiteral_9574,(MethodInfo *)0x0),
       thread != (System_Threading_Thread_o *)0x0)) &&
      (pSVar3 = System_Threading_Thread__get_Name(thread,(MethodInfo *)0x0),
      pSVar2 != (System_Text_StringBuilder_o *)0x0)) &&
     (pSVar2 = System_Text_StringBuilder__Append(pSVar2,pSVar3,(MethodInfo *)0x0),
     pSVar2 != (System_Text_StringBuilder_o *)0x0)) {
    pSVar2 = System_Text_StringBuilder__Append(pSVar2,0x20,(MethodInfo *)0x0);
    value = System_Threading_Thread__get_ManagedThreadId(thread,(MethodInfo *)0x0);
    if (pSVar2 != (System_Text_StringBuilder_o *)0x0) {
      pSVar2 = System_Text_StringBuilder__Append(pSVar2,value,(MethodInfo *)0x0);
      bVar1 = System_Threading_Thread__get_IsBackground(thread,(MethodInfo *)0x0);
      if (pSVar2 != (System_Text_StringBuilder_o *)0x0) {
        puVar4 = (undefined8 *)&StringLiteral_208;
        if (!bVar1) {
          puVar4 = (undefined8 *)&StringLiteral_249;
        }
        pSVar2 = System_Text_StringBuilder__Append
                           (pSVar2,(System_String_o *)*puVar4,(MethodInfo *)0x0);
        bVar1 = System_Threading_Thread__get_IsThreadPoolThread(thread,(MethodInfo *)0x0);
        if (bVar1) {
          puVar4 = (undefined8 *)&StringLiteral_290;
        }
        else {
          puVar4 = *(undefined8 **)(lRam00000000020673c8 + 0xb8);
        }
        if ((pSVar2 != (System_Text_StringBuilder_o *)0x0) &&
           (pSVar2 = System_Text_StringBuilder__Append
                               (pSVar2,(System_String_o *)*puVar4,(MethodInfo *)0x0),
           pSVar2 != (System_Text_StringBuilder_o *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00eb1878. Too many branches */
                    /* WARNING: Treating indirect jump as call */
          pSVar3 = (System_String_o *)
                   (*(pSVar2->klass->vtable)._3_ToString.methodPtr)
                             (pSVar2,(pSVar2->klass->vtable)._3_ToString.method);
          return pSVar3;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Create<__Il2CppFullySharedGenericType>  @ VA 0xF40588 (file offset 0xF3C588)
// il2cpp signature: EuphoriaGames_DeathPark_Utils_Logger_o* EuphoriaGames_DeathPark_Utils_Logger__Create___Il2CppFullySharedGenericType_ (bool enabled, const MethodInfo_F40588* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EuphoriaGames_DeathPark_Utils_Logger_o *
EuphoriaGames_DeathPark_Utils_Logger__Create<__Il2CppFullySharedGenericType>
          (bool enabled,MethodInfo_F40588 *method)

{
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar1;
  int32_t level;
  MethodInfo_F40588_RGCTXs *pMVar2;
  System_RuntimeTypeHandle_o handle;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F40588_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    pMVar2 = method->rgctx_data;
    if (pMVar2 == (MethodInfo_F40588_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar2 = method->rgctx_data;
    }
  }
  handle.fields.value = (System_RuntimeTypeHandle_Fields)pMVar2->_0_T;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  level = 0;
  if (!enabled) {
    level = 5;
  }
  pEVar1 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,level,(MethodInfo *)0x0);
  return pEVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$Create<__Il2CppFullySharedGenericType>  @ VA 0xF40628 (file offset 0xF3C628)
// il2cpp signature: EuphoriaGames_DeathPark_Utils_Logger_o* EuphoriaGames_DeathPark_Utils_Logger__Create___Il2CppFullySharedGenericType_ (int32_t level, const MethodInfo_F40628* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EuphoriaGames_DeathPark_Utils_Logger_o *
EuphoriaGames_DeathPark_Utils_Logger__Create<__Il2CppFullySharedGenericType>
          (int32_t level,MethodInfo_F40628 *method)

{
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar1;
  MethodInfo_F40628_RGCTXs *pMVar2;
  System_RuntimeTypeHandle_o handle;
  
  pMVar2 = method->rgctx_data;
  if (pMVar2 == (MethodInfo_F40628_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    pMVar2 = method->rgctx_data;
    if (pMVar2 == (MethodInfo_F40628_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar2 = method->rgctx_data;
    }
  }
  handle.fields.value = (System_RuntimeTypeHandle_Fields)pMVar2->_0_T;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  pEVar1 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,level,(MethodInfo *)0x0);
  return pEVar1;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger$$RegisterFormatter<__Il2CppFullySharedGenericType>  @ VA 0xF406C0 (file offset 0xF3C6C0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter___Il2CppFullySharedGenericType_ (System_Func_T__string__o* formatter, const MethodInfo_F406C0* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
               (System_Func_T__string__o *formatter,MethodInfo_F406C0 *method)

{
  EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o *__this;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  void *pvVar2;
  void *in_x4;
  MethodInfo_FC7F20 *in_x5;
  MethodInfo_F406C0_RGCTXs *pMVar3;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  System_RuntimeTypeHandle_o handle;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  pMVar3 = method->rgctx_data;
  if (pMVar3 == (MethodInfo_F406C0_RGCTXs *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>_set_Item__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7b90);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    pMVar3 = method->rgctx_data;
    if (pMVar3 == (MethodInfo_F406C0_RGCTXs *)0x0) {
      func_0x00d58c34(method);
      pMVar3 = method->rgctx_data;
    }
  }
  if ((*(ushort *)
        &(pMVar3->_0_EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T_->_2).field_0x6d &
      1) == 0) {
    func_0x00d58bd8();
  }
  __this = (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o *)
           il2cpp_codegen_object_new();
  EuphoriaGames_DeathPark_Utils_Logger_<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>___ctor
            (__this,(MethodInfo_F712FC *)
                    method->rgctx_data->
                    _1_EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T___ctor);
  if (__this != (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o *)0x0) {
    (__this->fields).formatter = formatter;
    if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                **(undefined8 **)(_DAT_01edf530 + 0xb8);
    handle.fields.value = (System_RuntimeTypeHandle_Fields)method->rgctx_data->_3_T;
    if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lRam0000000002067418);
    }
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
             System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
    pvVar2 = (void *)il2cpp_codegen_object_new(_DAT_01ed7b90);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
      key.monitor = pvVar2;
      key.klass = pUVar1;
      value.monitor = in_x4;
      value.klass = 
      _Method_System_Collections_Generic_Dictionary<Type,_Func<object,_string>>_set_Item__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                (__this_00,key,value,in_x5);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0xF712FC (file offset 0xF6D2FC)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0___Il2CppFullySharedGenericType____ctor (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o* __this, const MethodInfo_F712FC* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Logger_<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>___ctor
               (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o *__this,
               MethodInfo_F712FC *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Logger.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>$$<RegisterFormatter>b__0  @ VA 0xF71304 (file offset 0xF6D304)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0___Il2CppFullySharedGenericType____RegisterFormatter_b__0 (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o* __this, Il2CppObject* o, const MethodInfo_F71304* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_Logger_<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>__<RegisterFormatter>b__0
          (EuphoriaGames_DeathPark_Utils_Logger___c__DisplayClass21_0_T__o *__this,Il2CppObject *o,
          MethodInfo_F71304 *method)

{
  uint uVar1;
  long lVar2;
  undefined8 *puVar3;
  Il2CppClass *pIVar4;
  System_Func_T__string__o *pSVar5;
  System_String_o *pSStack_50;
  long lStack_48;
  
  lVar2 = tpidr_el0;
  lStack_48 = *(long *)(lVar2 + 0x28);
  pIVar4 = method->klass->rgctx_data->_2_T;
  uVar1 = (pIVar4->_2).actualSize;
  pSVar5 = (__this->fields).formatter;
  if ((*(ushort *)&(pIVar4->_2).field_0x6d & 1) == 0) {
    pIVar4 = (Il2CppClass *)func_0x00d58bd8(pIVar4);
  }
  puVar3 = (undefined8 *)
           func_0x00d216fc(o,pIVar4,(long)&pSStack_50 - ((ulong)uVar1 + 0xf & 0x1fffffff0));
  if (pSVar5 == (System_Func_T__string__o *)0x0) {
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    if (-1 < (int)(method->klass->rgctx_data->_2_T->_1).byval_arg.bits) {
      puVar3 = (undefined8 *)*puVar3;
    }
    (*(code *)(pSVar5->fields).super.super.invoke_impl)
              ((pSVar5->fields).super.super.method_code,puVar3,&pSStack_50,
               (pSVar5->fields).super.super.method);
    if (*(long *)(lVar2 + 0x28) == lStack_48) {
      return pSStack_50;
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


