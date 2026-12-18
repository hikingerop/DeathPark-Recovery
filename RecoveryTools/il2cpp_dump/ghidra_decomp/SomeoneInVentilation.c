// Ghidra 11.4.2 decompilation of IL2CPP class SomeoneInVentilation from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SomeoneInVentilation$$OnTriggerEnter  @ VA 0xE87430 (file offset 0xE83430)
// il2cpp signature: void SomeoneInVentilation__OnTriggerEnter (SomeoneInVentilation_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SomeoneInVentilation__OnTriggerEnter
               (SomeoneInVentilation_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  MethodInfo *method_00;
  System_Boolean_array *pSVar2;
  
  if ((bRam000000000205a4f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4f5 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pSVar2 = (__this->fields).super.usedList;
    if (pSVar2 != (System_Boolean_array *)0x0) {
      if ((int)pSVar2->max_length == 0) {
LAB_00e874e8:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if (pSVar2->m_Items[0] != false) {
        return;
      }
      __this_00 = (__this->fields).director;
      if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
        UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
        pSVar2 = (__this->fields).super.usedList;
        if (pSVar2 != (System_Boolean_array *)0x0) {
          if ((int)pSVar2->max_length != 0) {
            pSVar2->m_Items[0] = true;
            Screamer__SaveChanges((Screamer_o *)__this,method_00);
            return;
          }
          goto LAB_00e874e8;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SomeoneInVentilation$$.ctor  @ VA 0xE874EC (file offset 0xE834EC)
// il2cpp signature: void SomeoneInVentilation___ctor (SomeoneInVentilation_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SomeoneInVentilation___ctor(SomeoneInVentilation_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


