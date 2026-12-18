// Ghidra 11.4.2 decompilation of IL2CPP class GameObjects.Triggers.SpecialOrder from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GameObjects.Triggers.SpecialOrder$$OnTriggerEnter  @ VA 0xEAC498 (file offset 0xEA8498)
// il2cpp signature: void GameObjects_Triggers_SpecialOrder__OnTriggerEnter (GameObjects_Triggers_SpecialOrder_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameObjects_Triggers_SpecialOrder__OnTriggerEnter
               (GameObjects_Triggers_SpecialOrder_o *__this,UnityEngine_Collider_o *other,
               MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *__this_00;
  long lVar2;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a6b1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a6b1 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar2 != 0) && (__this_01 != (EventManager_o *)0x0)) {
      EventManager__SendEvent(__this_01,*(System_String_o **)(lVar2 + 0x118),(MethodInfo *)0x0);
      __this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameObjects.Triggers.SpecialOrder$$.ctor  @ VA 0xEAC5D0 (file offset 0xEA85D0)
// il2cpp signature: void GameObjects_Triggers_SpecialOrder___ctor (GameObjects_Triggers_SpecialOrder_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameObjects_Triggers_SpecialOrder___ctor
               (GameObjects_Triggers_SpecialOrder_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


