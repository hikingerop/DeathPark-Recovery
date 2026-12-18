// Ghidra 11.4.2 decompilation of IL2CPP class HoleToExitBack from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HoleToExitBack$$OnTriggerEnter  @ VA 0xE3EAE0 (file offset 0xE3AAE0)
// il2cpp signature: void HoleToExitBack__OnTriggerEnter (HoleToExitBack_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HoleToExitBack__OnTriggerEnter
               (HoleToExitBack_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a204 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a204 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).playerInTheHole = true;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HoleToExitBack$$OnTriggerExit  @ VA 0xE3EB48 (file offset 0xE3AB48)
// il2cpp signature: void HoleToExitBack__OnTriggerExit (HoleToExitBack_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HoleToExitBack__OnTriggerExit
               (HoleToExitBack_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a205 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a205 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).playerInTheHole = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HoleToExitBack$$.ctor  @ VA 0xE3EBAC (file offset 0xE3ABAC)
// il2cpp signature: void HoleToExitBack___ctor (HoleToExitBack_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HoleToExitBack___ctor(HoleToExitBack_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


