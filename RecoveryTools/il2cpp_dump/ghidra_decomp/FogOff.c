// Ghidra 11.4.2 decompilation of IL2CPP class FogOff from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FogOff$$OnTriggerEnter  @ VA 0xE43B2C (file offset 0xE3FB2C)
// il2cpp signature: void FogOff__OnTriggerEnter (FogOff_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FogOff__OnTriggerEnter(FogOff_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *pUVar2;
  long lVar3;
  
  if ((bRam000000000205a244 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a244 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
       (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
      if (*(char *)(lVar3 + 0x1f) != '\0') {
        return;
      }
      pUVar2 = (__this->fields).fog;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        pUVar2 = (__this->fields).reverbZone;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FogOff$$.ctor  @ VA 0xE43C38 (file offset 0xE3FC38)
// il2cpp signature: void FogOff___ctor (FogOff_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FogOff___ctor(FogOff_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


