// Ghidra 11.4.2 decompilation of IL2CPP class FootstepsOutBasement from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FootstepsOutBasement$$OnTriggerEnter  @ VA 0xE182C4 (file offset 0xE142C4)
// il2cpp signature: void FootstepsOutBasement__OnTriggerEnter (FootstepsOutBasement_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FootstepsOutBasement__OnTriggerEnter
               (FootstepsOutBasement_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  undefined1 *puVar3;
  UnityEngine_Object_o *pUVar4;
  
  if ((bRam000000000205a00d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7411);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4196);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a00d = 1;
  }
  pUVar4 = (UnityEngine_Object_o *)(__this->fields)._playerSound;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality(pUVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pUVar2 = UnityEngine_GameObject__FindGameObjectWithTag(_StringLiteral_7411,(MethodInfo *)0x0);
    (__this->fields)._playerSound = pUVar2;
  }
  pUVar4 = (UnityEngine_Object_o *)(__this->fields)._enemySound;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality(pUVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pUVar2 = UnityEngine_GameObject__FindGameObjectWithTag(_StringLiteral_4196,(MethodInfo *)0x0);
    (__this->fields)._enemySound = pUVar2;
  }
  if (collider == (UnityEngine_Collider_o *)0x0) goto LAB_00e18498;
  bVar1 = UnityEngine_Component__CompareTag
                    ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
  if (bVar1) {
    pUVar2 = (__this->fields)._playerSound;
    puVar3 = *(undefined1 **)(_DAT_01edbdb0 + 0xb8);
    *puVar3 = 0;
    if (puVar3[1] != '\0') {
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        pUVar2 = (__this->fields)._enemySound;
        if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e18498;
        bVar1 = false;
        goto LAB_00e18484;
      }
      goto LAB_00e18498;
    }
  }
  else {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_4194,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pUVar2 = (__this->fields)._playerSound;
    *(undefined1 *)(*(long *)(_DAT_01edbdb0 + 0xb8) + 1) = 0;
  }
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (__this->fields)._enemySound;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      bVar1 = true;
LAB_00e18484:
      UnityEngine_GameObject__SetActive(pUVar2,bVar1,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e18498:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FootstepsOutBasement$$.ctor  @ VA 0xE1849C (file offset 0xE1449C)
// il2cpp signature: void FootstepsOutBasement___ctor (FootstepsOutBasement_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FootstepsOutBasement___ctor(FootstepsOutBasement_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


