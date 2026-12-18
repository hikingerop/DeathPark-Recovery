// Ghidra 11.4.2 decompilation of IL2CPP class RadioOff from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RadioOff$$Start  @ VA 0xE43D54 (file offset 0xE3FD54)
// il2cpp signature: void RadioOff__Start (RadioOff_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOff__Start(RadioOff_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  Radio_o *pRStack_18;
  
  if ((bRam000000000205a246 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Radio>__)
    ;
    bRam000000000205a246 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).radio;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UVar1 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    method = (MethodInfo *)UVar1.monitor;
    __this_00 = (__this->fields).radio;
    (__this->fields)._radio = pRStack_18;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
      (__this->fields)._audioSource = (UnityEngine_AudioSource_o *)pRStack_18;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00,method);
}



// ===== RadioOff$$OnTriggerEnter  @ VA 0xE43DE4 (file offset 0xE3FDE4)
// il2cpp signature: void RadioOff__OnTriggerEnter (RadioOff_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOff__OnTriggerEnter(RadioOff_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_Behaviour_o *__this_00;
  Radio_o *pRVar2;
  
  if ((bRam000000000205a247 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15756);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a247 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (UnityEngine_Behaviour_o *)(__this->fields)._audioSource;
    if (__this_00 != (UnityEngine_Behaviour_o *)0x0) {
      UnityEngine_Behaviour__set_enabled(__this_00,false,(MethodInfo *)0x0);
      pRVar2 = (__this->fields)._radio;
      if (pRVar2 != (Radio_o *)0x0) {
        (pRVar2->fields).radioIsActive = false;
        if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_Debug__Log(_StringLiteral_15756,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RadioOff$$.ctor  @ VA 0xE43EB8 (file offset 0xE3FEB8)
// il2cpp signature: void RadioOff___ctor (RadioOff_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOff___ctor(RadioOff_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


