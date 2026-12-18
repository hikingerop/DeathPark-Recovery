// Ghidra 11.4.2 decompilation of IL2CPP class Systems.RoomSystem.RoomTrigger from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Systems.RoomSystem.RoomTrigger$$add_onStateChanged  @ VA 0xE9E978 (file offset 0xE9A978)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger__add_onStateChanged (Systems_RoomSystem_RoomTrigger_o* __this, System_Action_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger__add_onStateChanged
               (Systems_RoomSystem_RoomTrigger_o *__this,System_Action_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  System_Action_o *pSVar3;
  System_Action_o **ppSVar4;
  System_Action_o *a;
  
  if ((bRam000000000205a602 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    bRam000000000205a602 = 1;
  }
  ppSVar4 = &(__this->fields).onStateChanged;
  a = *ppSVar4;
  while ((pSVar2 = System_Delegate__Combine
                             ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0),
         pSVar2 == (System_Delegate_o *)0x0 || (pSVar2->klass == _DAT_01edb680))) {
    pSVar3 = (System_Action_o *)il2cpp_Interlocked_CompareExchange(ppSVar4,pSVar2,a);
    bVar1 = pSVar3 == a;
    a = pSVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== Systems.RoomSystem.RoomTrigger$$get_HasPlayer  @ VA 0xE9EC98 (file offset 0xE9AC98)
// il2cpp signature: bool Systems_RoomSystem_RoomTrigger__get_HasPlayer (Systems_RoomSystem_RoomTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Systems_RoomSystem_RoomTrigger__get_HasPlayer
               (Systems_RoomSystem_RoomTrigger_o *__this,MethodInfo *method)

{
  return 0 < (__this->fields).playerEnterCount;
}



// ===== Systems.RoomSystem.RoomTrigger$$get_IsGeneral  @ VA 0xE9EFD4 (file offset 0xE9AFD4)
// il2cpp signature: bool Systems_RoomSystem_RoomTrigger__get_IsGeneral (Systems_RoomSystem_RoomTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Systems_RoomSystem_RoomTrigger__get_IsGeneral
               (Systems_RoomSystem_RoomTrigger_o *__this,MethodInfo *method)

{
  return (__this->fields).isGeneral;
}



// ===== Systems.RoomSystem.RoomTrigger$$remove_onStateChanged  @ VA 0xE9EFDC (file offset 0xE9AFDC)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger__remove_onStateChanged (Systems_RoomSystem_RoomTrigger_o* __this, System_Action_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger__remove_onStateChanged
               (Systems_RoomSystem_RoomTrigger_o *__this,System_Action_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  System_Action_o *pSVar3;
  System_Action_o **ppSVar4;
  System_Action_o *source;
  
  if ((bRam000000000205a603 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    bRam000000000205a603 = 1;
  }
  ppSVar4 = &(__this->fields).onStateChanged;
  source = *ppSVar4;
  while ((pSVar2 = System_Delegate__Remove
                             ((System_Delegate_o *)source,(System_Delegate_o *)value,
                              (MethodInfo *)0x0), pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _DAT_01edb680))) {
    pSVar3 = (System_Action_o *)il2cpp_Interlocked_CompareExchange(ppSVar4,pSVar2,source);
    bVar1 = pSVar3 == source;
    source = pSVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== Systems.RoomSystem.RoomTrigger$$Start  @ VA 0xE9F078 (file offset 0xE9B078)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger__Start (Systems_RoomSystem_RoomTrigger_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger__Start
               (Systems_RoomSystem_RoomTrigger_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  
  if ((bRam000000000205a604 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponents<Collider>__);
    bRam000000000205a604 = 1;
  }
  pUVar1 = UnityEngine_Component__GetComponents<__Il2CppFullySharedGenericType>
                     ((UnityEngine_Component_o *)__this,
                      _Method_UnityEngine_Component_GetComponents<Collider>__);
  if (pUVar1 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
    (__this->fields).triggers = (int32_t)pUVar1->max_length;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Systems.RoomSystem.RoomTrigger$$OnTriggerEnter  @ VA 0xE9F0D4 (file offset 0xE9B0D4)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger__OnTriggerEnter (Systems_RoomSystem_RoomTrigger_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger__OnTriggerEnter
               (Systems_RoomSystem_RoomTrigger_o *__this,UnityEngine_Collider_o *other,
               MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  System_Action_o *pSVar3;
  
  if ((bRam000000000205a605 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a605 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    bVar2 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)other,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar2) {
      return;
    }
    iVar1 = (__this->fields).playerEnterCount;
    if (iVar1 < (__this->fields).triggers) {
      (__this->fields).playerEnterCount = iVar1 + 1;
    }
    pSVar3 = (__this->fields).onStateChanged;
    if (pSVar3 != (System_Action_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e9f154. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(pSVar3->fields).super.super.invoke_impl)
                ((pSVar3->fields).super.super.method_code,(pSVar3->fields).super.super.method);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Systems.RoomSystem.RoomTrigger$$OnTriggerExit  @ VA 0xE9F168 (file offset 0xE9B168)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger__OnTriggerExit (Systems_RoomSystem_RoomTrigger_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger__OnTriggerExit
               (Systems_RoomSystem_RoomTrigger_o *__this,UnityEngine_Collider_o *other,
               MethodInfo *method)

{
  bool bVar1;
  System_Action_o *pSVar2;
  
  if ((bRam000000000205a606 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a606 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)other,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pSVar2 = (__this->fields).onStateChanged;
    (__this->fields).playerEnterCount = (__this->fields).playerEnterCount + -1;
    if (pSVar2 != (System_Action_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e9f1e0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(pSVar2->fields).super.super.invoke_impl)
                ((pSVar2->fields).super.super.method_code,(pSVar2->fields).super.super.method);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Systems.RoomSystem.RoomTrigger$$GetObjects  @ VA 0xE9F1F4 (file offset 0xE9B1F4)
// il2cpp signature: UnityEngine_GameObject_array* Systems_RoomSystem_RoomTrigger__GetObjects (Systems_RoomSystem_RoomTrigger_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_array *
Systems_RoomSystem_RoomTrigger__GetObjects
          (Systems_RoomSystem_RoomTrigger_o *__this,MethodInfo *method)

{
  return (__this->fields).hiddenObjects;
}



// ===== Systems.RoomSystem.RoomTrigger$$.ctor  @ VA 0xE9F1FC (file offset 0xE9B1FC)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger___ctor (Systems_RoomSystem_RoomTrigger_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger___ctor
               (Systems_RoomSystem_RoomTrigger_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Action_o *pSVar1;
  
  if ((bRam000000000205a607 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Systems_RoomSystem_RoomTrigger_<>c_<_ctor>b__15_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Systems_RoomSystem_RoomTrigger_<>c_TypeInfo);
    bRam000000000205a607 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  pSVar1 = *(System_Action_o **)(*(long *)(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo + 0xb8) + 8)
  ;
  if (pSVar1 == (System_Action_o *)0x0) {
    if (*(int *)(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo,method);
    }
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    *(System_Action_o **)(*(long *)(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo + 0xb8) + 8) =
         pSVar1;
  }
  if (__this != (Systems_RoomSystem_RoomTrigger_o *)0x0) {
    (__this->fields).onStateChanged = pSVar1;
    UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Systems.RoomSystem.RoomTrigger.<>c$$.cctor  @ VA 0xE9F2E0 (file offset 0xE9B2E0)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a608 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Systems_RoomSystem_RoomTrigger_<>c_TypeInfo);
    bRam000000000205a608 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Systems_RoomSystem_RoomTrigger_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Systems.RoomSystem.RoomTrigger.<>c$$.ctor  @ VA 0xE9F33C (file offset 0xE9B33C)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger___c___ctor (Systems_RoomSystem_RoomTrigger___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger_<>c___ctor
               (Systems_RoomSystem_RoomTrigger___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Systems.RoomSystem.RoomTrigger.<>c$$<.ctor>b__15_0  @ VA 0xE9F344 (file offset 0xE9B344)
// il2cpp signature: void Systems_RoomSystem_RoomTrigger___c____ctor_b__15_0 (Systems_RoomSystem_RoomTrigger___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_RoomTrigger_<>c__<_ctor>b__15_0
               (Systems_RoomSystem_RoomTrigger___c_o *__this,MethodInfo *method)

{
  return;
}


