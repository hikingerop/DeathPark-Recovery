// Ghidra 11.4.2 decompilation of IL2CPP class BedroomLevel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BedroomLevel$$get_Scenes  @ VA 0xE5C73C (file offset 0xE5873C)
// il2cpp signature: System_Collections_Generic_List_SceneInfo__o* BedroomLevel__get_Scenes (BedroomLevel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_SceneInfo__o *
BedroomLevel__get_Scenes(BedroomLevel_o *__this,MethodInfo *method)

{
  return (__this->fields)._info;
}



// ===== BedroomLevel$$.ctor  @ VA 0xE5C744 (file offset 0xE58744)
// il2cpp signature: void BedroomLevel___ctor (BedroomLevel_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BedroomLevel___ctor(BedroomLevel_o *__this,int32_t level,MethodInfo *method)

{
  Il2CppClass *pIVar1;
  System_Collections_Generic_List_SceneInfo__o *__this_00;
  Il2CppObject *__this_01;
  
  if ((bRam000000000205a316 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed92d8);
    il2cpp_codegen_initialize_runtime_metadata(&SceneInfo_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2403);
    bRam000000000205a316 = 1;
  }
  __this_00 = (System_Collections_Generic_List_SceneInfo__o *)
              il2cpp_codegen_object_new(_DAT_01ed92d8);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<SceneInfo>__ctor__);
  __this_01 = (Il2CppObject *)il2cpp_codegen_object_new(_SceneInfo_TypeInfo);
  pIVar1 = _StringLiteral_2403;
  System_Object___ctor(__this_01,(MethodInfo *)0x0);
  __this_01[1].klass = pIVar1;
  *(undefined1 *)&__this_01[1].monitor = 1;
  if (__this_00 != (System_Collections_Generic_List_SceneInfo__o *)0x0) {
    func_0x00e271f8(__this_00,__this_01,_Method_System_Collections_Generic_List<SceneInfo>_Add__);
    (__this->fields)._info = __this_00;
    System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
    (__this->fields).super._Level_k__BackingField = level;
    (__this->fields).super._DontUnload_k__BackingField = true;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


