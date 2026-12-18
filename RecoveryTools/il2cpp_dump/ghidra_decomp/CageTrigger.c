// Ghidra 11.4.2 decompilation of IL2CPP class CageTrigger from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CageTrigger$$OnTriggerEnter  @ VA 0xE420B8 (file offset 0xE3E0B8)
// il2cpp signature: void CageTrigger__OnTriggerEnter (CageTrigger_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CageTrigger__OnTriggerEnter
               (CageTrigger_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a22f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a22f = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).playerInside = true;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CageTrigger$$OnTriggerExit  @ VA 0xE42128 (file offset 0xE3E128)
// il2cpp signature: void CageTrigger__OnTriggerExit (CageTrigger_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CageTrigger__OnTriggerExit
               (CageTrigger_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a230 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a230 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).playerInside = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CageTrigger$$ShowCage  @ VA 0xE42194 (file offset 0xE3E194)
// il2cpp signature: void CageTrigger__ShowCage (CageTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CageTrigger__ShowCage(CageTrigger_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).battleObjects;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CageTrigger$$HideCage  @ VA 0xE421B0 (file offset 0xE3E1B0)
// il2cpp signature: void CageTrigger__HideCage (CageTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CageTrigger__HideCage(CageTrigger_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).battleObjects;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CageTrigger$$.ctor  @ VA 0xE421CC (file offset 0xE3E1CC)
// il2cpp signature: void CageTrigger___ctor (CageTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CageTrigger___ctor(CageTrigger_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


