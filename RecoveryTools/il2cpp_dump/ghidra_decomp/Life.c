// Ghidra 11.4.2 decompilation of IL2CPP class Life from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Life$$Awake  @ VA 0xE58F14 (file offset 0xE54F14)
// il2cpp signature: void Life__Awake (Life_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Life__Awake(Life_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  UnityEngine_UI_Text_o *pUStack_28;
  
  if ((bRam000000000205a2fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<Text>__);
    bRam000000000205a2fb = 1;
    method = extraout_x1;
  }
  Perk__Awake((Perk_o *)__this,method);
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffd8);
  (__this->fields)._text = pUStack_28;
  return;
}



// ===== Life$$SetVisible  @ VA 0xE58FDC (file offset 0xE54FDC)
// il2cpp signature: void Life__SetVisible (Life_o* __this, float alpha, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Life__SetVisible(Life_o *__this,float alpha,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUVar1;
  UnityEngine_UI_Text_o *pUVar2;
  undefined4 uVar3;
  undefined4 in_s1;
  undefined1 in_q2 [16];
  
  Perk__SetVisible((Perk_o *)__this,alpha,method);
  pUVar2 = (__this->fields)._text;
  if (pUVar2 != (UnityEngine_UI_Text_o *)0x0) {
    uVar3 = (*(pUVar2->klass->vtable)._22_get_color.methodPtr)
                      (pUVar2,(pUVar2->klass->vtable)._22_get_color.method);
    pUVar1 = (__this->fields)._text;
    if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
      pUVar1 = (__this->fields)._text;
      if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
        (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                  (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
                    /* WARNING: Could not recover jumptable at 0x00e59078. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (*(pUVar2->klass->vtable)._23_set_color.methodPtr)
                  (uVar3,in_s1,in_q2,alpha,pUVar2,(pUVar2->klass->vtable)._23_set_color.method);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Life$$SetActivePerk  @ VA 0xE59210 (file offset 0xE55210)
// il2cpp signature: void Life__SetActivePerk (Life_o* __this, float visibleAlpha, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Life__SetActivePerk(Life_o *__this,float visibleAlpha,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  System_String_o *pSVar1;
  long lVar2;
  UnityEngine_UI_Text_o *pUVar3;
  undefined4 uStack_34;
  
  if ((bRam000000000205a2fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a2fc = 1;
  }
  uStack_34 = 0;
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    pUVar3 = (__this->fields)._text;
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
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      uStack_34 = *(undefined4 *)(lVar2 + 0x10);
      pSVar1 = System_Int32__ToString((int32_t)&uStack_34,(MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_UI_Text_o *)0x0) {
        (*(pUVar3->klass->vtable)._75_set_text.methodPtr)
                  (pUVar3,pSVar1,(pUVar3->klass->vtable)._75_set_text.method);
        (*(__this->klass->vtable)._6_SetVisible.methodPtr)
                  (visibleAlpha,__this,(__this->klass->vtable)._6_SetVisible.method);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Life$$.ctor  @ VA 0xE59330 (file offset 0xE55330)
// il2cpp signature: void Life___ctor (Life_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Life___ctor(Life_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


