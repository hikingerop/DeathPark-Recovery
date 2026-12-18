// Ghidra 11.4.2 decompilation of IL2CPP class FiveRoomsOnTrigger from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FiveRoomsOnTrigger$$OnTriggerEnter  @ VA 0xE17E58 (file offset 0xE13E58)
// il2cpp signature: void FiveRoomsOnTrigger__OnTriggerEnter (FiveRoomsOnTrigger_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FiveRoomsOnTrigger__OnTriggerEnter
               (FiveRoomsOnTrigger_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a009 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a009 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields).fiveRooms;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FiveRoomsOnTrigger$$.ctor  @ VA 0xE17ED4 (file offset 0xE13ED4)
// il2cpp signature: void FiveRoomsOnTrigger___ctor (FiveRoomsOnTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FiveRoomsOnTrigger___ctor(FiveRoomsOnTrigger_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


