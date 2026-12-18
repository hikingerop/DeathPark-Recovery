// Ghidra 11.4.2 decompilation of IL2CPP class TriggerMessage from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TriggerMessage$$OnTriggerEnter  @ VA 0xE41FD0 (file offset 0xE3DFD0)
// il2cpp signature: void TriggerMessage__OnTriggerEnter (TriggerMessage_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerMessage__OnTriggerEnter
               (TriggerMessage_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a22e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a22e = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0cf == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
      cRam000000000205a0cf = '\x01';
    }
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
      MessageManager__ShowMessageWithDuration
                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
                 (__this->fields).phraseName,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerMessage$$.ctor  @ VA 0xE420B0 (file offset 0xE3E0B0)
// il2cpp signature: void TriggerMessage___ctor (TriggerMessage_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerMessage___ctor(TriggerMessage_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


