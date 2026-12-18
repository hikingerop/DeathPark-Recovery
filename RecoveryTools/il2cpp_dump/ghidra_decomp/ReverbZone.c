// Ghidra 11.4.2 decompilation of IL2CPP class ReverbZone from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ReverbZone$$OnTriggerEnter  @ VA 0xE854BC (file offset 0xE814BC)
// il2cpp signature: void ReverbZone__OnTriggerEnter (ReverbZone_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ReverbZone__OnTriggerEnter
               (ReverbZone_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a4d7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4d7 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields).reverb;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ReverbZone$$OnTriggerExit  @ VA 0xE85540 (file offset 0xE81540)
// il2cpp signature: void ReverbZone__OnTriggerExit (ReverbZone_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ReverbZone__OnTriggerExit
               (ReverbZone_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a4d8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4d8 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if ((!bVar1) || ((__this->fields).offOnExit == false)) {
      return;
    }
    __this_00 = (__this->fields).reverb;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ReverbZone$$.ctor  @ VA 0xE855CC (file offset 0xE815CC)
// il2cpp signature: void ReverbZone___ctor (ReverbZone_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ReverbZone___ctor(ReverbZone_o *__this,MethodInfo *method)

{
  (__this->fields).offOnExit = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


