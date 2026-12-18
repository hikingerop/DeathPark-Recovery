// Ghidra 11.4.2 decompilation of IL2CPP class ReverbOn from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ReverbOn$$OnTriggerEnter  @ VA 0xE440BC (file offset 0xE400BC)
// il2cpp signature: void ReverbOn__OnTriggerEnter (ReverbOn_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ReverbOn__OnTriggerEnter(ReverbOn_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a24b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a24b = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields).reverbZone;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ReverbOn$$.ctor  @ VA 0xE44140 (file offset 0xE40140)
// il2cpp signature: void ReverbOn___ctor (ReverbOn_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ReverbOn___ctor(ReverbOn_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


