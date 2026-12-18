// Ghidra 11.4.2 decompilation of IL2CPP class CompletedFiveRooms from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CompletedFiveRooms$$Start  @ VA 0xE3BC78 (file offset 0xE37C78)
// il2cpp signature: void CompletedFiveRooms__Start (CompletedFiveRooms_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CompletedFiveRooms__Start(CompletedFiveRooms_o *__this,MethodInfo *method)

{
  UnityEngine_Collider_o *__this_00;
  bool value;
  Il2CppObject *pIVar1;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_Collider_o *pUStack_48;
  
  if ((bRam000000000205a1d5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CompletedFiveRooms_<>c_<Start>b__0_0__);
    il2cpp_codegen_initialize_runtime_metadata(&CompletedFiveRooms_<>c_TypeInfo);
    bRam000000000205a1d5 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffb8);
  __this_00 = pUStack_48;
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffb8);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[4].klass != (Il2CppClass *)0x0)) {
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             ((pIVar1[4].klass)->_1).byval_arg.data;
    if (*(int *)(_CompletedFiveRooms_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = *(System_Func_TSource__bool__o **)
                 (*(long *)(_CompletedFiveRooms_<>c_TypeInfo + 0xb8) + 8);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_CompletedFiveRooms_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_CompletedFiveRooms_<>c_TypeInfo + 0xb8) + 8) =
           predicate;
    }
    value = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                      (source,predicate,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
    if ((__this_00 != (UnityEngine_Collider_o *)0x0) &&
       (UnityEngine_Collider__set_enabled(__this_00,value,(MethodInfo *)0x0),
       pUStack_48 != (UnityEngine_Collider_o *)0x0)) {
      UnityEngine_Renderer__set_enabled
                ((UnityEngine_Renderer_o *)pUStack_48,value,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CompletedFiveRooms$$.ctor  @ VA 0xE3BE28 (file offset 0xE37E28)
// il2cpp signature: void CompletedFiveRooms___ctor (CompletedFiveRooms_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CompletedFiveRooms___ctor(CompletedFiveRooms_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CompletedFiveRooms.<>c$$.cctor  @ VA 0xE3BE30 (file offset 0xE37E30)
// il2cpp signature: void CompletedFiveRooms___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CompletedFiveRooms_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a1d6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CompletedFiveRooms_<>c_TypeInfo);
    bRam000000000205a1d6 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_CompletedFiveRooms_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_CompletedFiveRooms_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== CompletedFiveRooms.<>c$$.ctor  @ VA 0xE3BE8C (file offset 0xE37E8C)
// il2cpp signature: void CompletedFiveRooms___c___ctor (CompletedFiveRooms___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CompletedFiveRooms_<>c___ctor(CompletedFiveRooms___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CompletedFiveRooms.<>c$$<Start>b__0_0  @ VA 0xE3BE94 (file offset 0xE37E94)
// il2cpp signature: bool CompletedFiveRooms___c___Start_b__0_0 (CompletedFiveRooms___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CompletedFiveRooms_<>c__<Start>b__0_0
               (CompletedFiveRooms___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1d7 & 1) == 0) {
    __this = (CompletedFiveRooms___c_o *)
             il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8088);
    bRam000000000205a1d7 = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_8088,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}


