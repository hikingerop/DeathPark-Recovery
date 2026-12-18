// Ghidra 11.4.2 decompilation of IL2CPP class WindowHit from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WindowHit$$OnTriggerEnter  @ VA 0xE874F4 (file offset 0xE834F4)
// il2cpp signature: void WindowHit__OnTriggerEnter (WindowHit_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WindowHit__OnTriggerEnter
               (WindowHit_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  MethodInfo *method_00;
  System_Boolean_array *pSVar3;
  
  if ((bRam000000000205a4f6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10525);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4f6 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pSVar3 = (__this->fields).super.usedList;
    if (pSVar3 != (System_Boolean_array *)0x0) {
      if ((int)pSVar3->max_length == 0) {
LAB_00e875ec:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if (pSVar3->m_Items[0] != false) {
        return;
      }
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[5].klass != (Il2CppClass *)0x0)) {
        AudioManager__Play((AudioManager_o *)pIVar2[5].klass,_StringLiteral_10525,
                           (__this->fields).window,false,(MethodInfo *)0x0);
        pSVar3 = (__this->fields).super.usedList;
        if (pSVar3 != (System_Boolean_array *)0x0) {
          if ((int)pSVar3->max_length != 0) {
            pSVar3->m_Items[0] = true;
            Screamer__SaveChanges((Screamer_o *)__this,method_00);
            return;
          }
          goto LAB_00e875ec;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WindowHit$$.ctor  @ VA 0xE875F0 (file offset 0xE835F0)
// il2cpp signature: void WindowHit___ctor (WindowHit_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WindowHit___ctor(WindowHit_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


