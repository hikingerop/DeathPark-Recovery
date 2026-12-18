// Ghidra 11.4.2 decompilation of IL2CPP class DogsBark from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DogsBark$$Start  @ VA 0xE1CA10 (file offset 0xE18A10)
// il2cpp signature: void DogsBark__Start (DogsBark_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogsBark__Start(DogsBark_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_AudioSource_o *pUStack_18;
  
  if ((bRam000000000205a039 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    bRam000000000205a039 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).dogHouse;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    (__this->fields)._dog = pUStack_18;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== DogsBark$$OnTriggerEnter  @ VA 0xE1CA70 (file offset 0xE18A70)
// il2cpp signature: void DogsBark__OnTriggerEnter (DogsBark_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogsBark__OnTriggerEnter
               (DogsBark_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_AudioSource_o *pUVar2;
  UnityEngine_Behaviour_o *pUVar3;
  
  if ((bRam000000000205a03a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a03a = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pUVar2 = (__this->fields)._dog;
    if (pUVar2 != (UnityEngine_AudioSource_o *)0x0) {
      bVar1 = UnityEngine_AudioSource__get_isPlaying(pUVar2,(MethodInfo *)0x0);
      pUVar3 = (UnityEngine_Behaviour_o *)(__this->fields)._dog;
      if (bVar1) {
        if (pUVar3 != (UnityEngine_Behaviour_o *)0x0) {
          UnityEngine_AudioSource__set_loop
                    ((UnityEngine_AudioSource_o *)pUVar3,true,(MethodInfo *)0x0);
          return;
        }
      }
      else if (pUVar3 != (UnityEngine_Behaviour_o *)0x0) {
        UnityEngine_Behaviour__set_enabled(pUVar3,false,(MethodInfo *)0x0);
        pUVar2 = (__this->fields)._dog;
        if (pUVar2 != (UnityEngine_AudioSource_o *)0x0) {
          UnityEngine_AudioSource__set_loop(pUVar2,true,(MethodInfo *)0x0);
          pUVar3 = (UnityEngine_Behaviour_o *)(__this->fields)._dog;
          if (pUVar3 != (UnityEngine_Behaviour_o *)0x0) {
            UnityEngine_Behaviour__set_enabled(pUVar3,true,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DogsBark$$OnTriggerExit  @ VA 0xE1CB4C (file offset 0xE18B4C)
// il2cpp signature: void DogsBark__OnTriggerExit (DogsBark_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogsBark__OnTriggerExit(DogsBark_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_AudioSource_o *__this_00;
  
  if ((bRam000000000205a03b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a03b = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields)._dog;
    if (__this_00 != (UnityEngine_AudioSource_o *)0x0) {
      UnityEngine_AudioSource__set_loop(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DogsBark$$.ctor  @ VA 0xE1CBD0 (file offset 0xE18BD0)
// il2cpp signature: void DogsBark___ctor (DogsBark_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogsBark___ctor(DogsBark_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


