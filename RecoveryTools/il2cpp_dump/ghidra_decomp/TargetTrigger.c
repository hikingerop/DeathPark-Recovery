// Ghidra 11.4.2 decompilation of IL2CPP class TargetTrigger from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TargetTrigger$$OnTriggerEnter  @ VA 0xE44148 (file offset 0xE40148)
// il2cpp signature: void TargetTrigger__OnTriggerEnter (TargetTrigger_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetTrigger__OnTriggerEnter
               (TargetTrigger_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a24c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a24c = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
      TargetManager__Done((TargetManager_o *)pIVar2[8].klass,(__this->fields).target,
                          (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetTrigger$$.ctor  @ VA 0xE441EC (file offset 0xE401EC)
// il2cpp signature: void TargetTrigger___ctor (TargetTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetTrigger___ctor(TargetTrigger_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


