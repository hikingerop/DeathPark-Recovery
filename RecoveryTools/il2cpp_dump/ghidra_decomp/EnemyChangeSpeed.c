// Ghidra 11.4.2 decompilation of IL2CPP class EnemyChangeSpeed from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyChangeSpeed$$OnTriggerEnter  @ VA 0xE1F6CC (file offset 0xE1B6CC)
// il2cpp signature: void EnemyChangeSpeed__OnTriggerEnter (EnemyChangeSpeed_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyChangeSpeed__OnTriggerEnter
               (EnemyChangeSpeed_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  Enemy_o *__this_00;
  MethodInfo *method_00;
  
  if ((bRam000000000205a058 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    bRam000000000205a058 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].monitor != (void *)0x0)) &&
       (__this_00 = *(Enemy_o **)((long)pIVar2[4].monitor + 0x18), __this_00 != (Enemy_o *)0x0)) {
      Enemy__SetSpeed(__this_00,(__this->fields).newSpeed,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyChangeSpeed$$.ctor  @ VA 0xE1F774 (file offset 0xE1B774)
// il2cpp signature: void EnemyChangeSpeed___ctor (EnemyChangeSpeed_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyChangeSpeed___ctor(EnemyChangeSpeed_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


