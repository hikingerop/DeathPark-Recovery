// Ghidra 11.4.2 decompilation of IL2CPP class RadioOn from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RadioOn$$Start  @ VA 0xE43EC0 (file offset 0xE3FEC0)
// il2cpp signature: void RadioOn__Start (RadioOn_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOn__Start(RadioOn_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  Radio_o *pRStack_18;
  
  if ((bRam000000000205a248 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Radio>__)
    ;
    bRam000000000205a248 = 1;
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



// ===== RadioOn$$OnTriggerEnter  @ VA 0xE43F50 (file offset 0xE3FF50)
// il2cpp signature: void RadioOn__OnTriggerEnter (RadioOn_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOn__OnTriggerEnter(RadioOn_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_Behaviour_o *__this_00;
  Radio_o *pRVar2;
  
  if ((bRam000000000205a249 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15730);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a249 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (UnityEngine_Behaviour_o *)(__this->fields)._audioSource;
    if (__this_00 != (UnityEngine_Behaviour_o *)0x0) {
      UnityEngine_Behaviour__set_enabled(__this_00,true,(MethodInfo *)0x0);
      pRVar2 = (__this->fields)._radio;
      if (pRVar2 != (Radio_o *)0x0) {
        (pRVar2->fields).radioIsActive = true;
        if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_Debug__Log(_StringLiteral_15730,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RadioOn$$.ctor  @ VA 0xE44028 (file offset 0xE40028)
// il2cpp signature: void RadioOn___ctor (RadioOn_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RadioOn___ctor(RadioOn_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


