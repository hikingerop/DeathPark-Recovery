// Ghidra 11.4.2 decompilation of IL2CPP class MultiImageButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MultiImageButton$$get_Graphics  @ VA 0xE84DDC (file offset 0xE80DDC)
// il2cpp signature: UnityEngine_UI_Graphic_array* MultiImageButton__get_Graphics (MultiImageButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_UI_Graphic_array *
MultiImageButton__get_Graphics(MultiImageButton_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  UnityEngine_UI_Graphic_o *__this_00;
  UnityEngine_Transform_o *pUVar2;
  
  if ((bRam000000000205a4d1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentsInChildren<Graphic>__);
    bRam000000000205a4d1 = 1;
  }
  pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)(__this->fields).m_graphics
  ;
  if (pUVar1 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
    __this_00 = (__this->fields).super.super.m_TargetGraphic;
    if (((__this_00 == (UnityEngine_UI_Graphic_o *)0x0) ||
        (pUVar2 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
        pUVar2 == (UnityEngine_Transform_o *)0x0)) ||
       (pUVar2 = UnityEngine_Transform__get_parent(pUVar2,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_Transform_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar1 = UnityEngine_Component__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                       ((UnityEngine_Component_o *)pUVar2,
                        _Method_UnityEngine_Component_GetComponentsInChildren<Graphic>__);
    (__this->fields).m_graphics = (UnityEngine_UI_Graphic_array *)pUVar1;
  }
  return (UnityEngine_UI_Graphic_array *)pUVar1;
}



// ===== MultiImageButton$$DoStateTransition  @ VA 0xE84E54 (file offset 0xE80E54)
// il2cpp signature: void MultiImageButton__DoStateTransition (MultiImageButton_o* __this, int32_t state, bool instant, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MultiImageButton__DoStateTransition
               (MultiImageButton_o *__this,int32_t state,bool instant,MethodInfo *method)

{
  UnityEngine_UI_ColorBlock_o *pUVar1;
  bool bVar2;
  UnityEngine_GameObject_o *__this_00;
  System_NotSupportedException_o *__this_01;
  undefined8 uVar3;
  MethodInfo *method_00;
  float fVar4;
  undefined8 uVar5;
  UnityEngine_Color_o targetColor;
  
  method_00 = (MethodInfo *)(ulong)instant;
  if ((bRam000000000205a4d2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc590);
    bRam000000000205a4d2 = 1;
  }
  if (state < 2) {
    if ((state != 0) && (state == 1)) {
      pUVar1 = &(__this->fields).super.super.m_Colors;
      uVar3._0_4_ = (pUVar1->fields).m_HighlightedColor.fields.r;
      uVar3._4_4_ = (pUVar1->fields).m_HighlightedColor.fields.g;
      uVar5 = *(undefined8 *)
               ((long)&(__this->fields).super.super.m_Colors.fields.m_HighlightedColor.fields + 8);
      goto joined_r0x00e84f8c;
    }
  }
  else {
    if (state == 2) {
      pUVar1 = &(__this->fields).super.super.m_Colors;
      uVar3._0_4_ = (pUVar1->fields).m_PressedColor.fields.r;
      uVar3._4_4_ = (pUVar1->fields).m_PressedColor.fields.g;
      uVar5 = *(undefined8 *)
               ((long)&(__this->fields).super.super.m_Colors.fields.m_PressedColor.fields + 8);
      goto joined_r0x00e84f8c;
    }
    if (state == 4) {
      pUVar1 = &(__this->fields).super.super.m_Colors;
      uVar3._0_4_ = (pUVar1->fields).m_DisabledColor.fields.r;
      uVar3._4_4_ = (pUVar1->fields).m_DisabledColor.fields.g;
      uVar5 = *(undefined8 *)
               ((long)&(__this->fields).super.super.m_Colors.fields.m_DisabledColor.fields + 8);
      goto joined_r0x00e84f8c;
    }
  }
  pUVar1 = &(__this->fields).super.super.m_Colors;
  uVar3._0_4_ = (pUVar1->fields).m_NormalColor.fields.r;
  uVar3._4_4_ = (pUVar1->fields).m_NormalColor.fields.g;
  uVar5 = *(undefined8 *)
           ((long)&(__this->fields).super.super.m_Colors.fields.m_NormalColor.fields + 8);
joined_r0x00e84f8c:
  if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar2 = UnityEngine_GameObject__get_activeInHierarchy(__this_00,(MethodInfo *)0x0);
  if (!bVar2) {
    return;
  }
  if ((__this->fields).super.super.m_Transition == 1) {
    fVar4 = (__this->fields).super.super.m_Colors.fields.m_ColorMultiplier;
    if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    targetColor.fields.r = (float)uVar3 * fVar4;
    targetColor.fields.b = (float)uVar5 * fVar4;
    targetColor.fields.g = (float)((ulong)uVar3 >> 0x20) * fVar4;
    targetColor.fields.a = (float)((ulong)uVar5 >> 0x20) * fVar4;
    MultiImageButton__ColorTween(__this,targetColor,instant,method_00);
    return;
  }
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_01 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_01,(MethodInfo *)0x0);
  uVar3 = il2cpp_codegen_initialize_runtime_metadata_b(&Method_MultiImageButton_DoStateTransition__)
  ;
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_01,uVar3);
}



// ===== MultiImageButton$$ColorTween  @ VA 0xE84FCC (file offset 0xE80FCC)
// il2cpp signature: void MultiImageButton__ColorTween (MultiImageButton_o* __this, UnityEngine_Color_o targetColor, bool instant, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MultiImageButton__ColorTween
               (MultiImageButton_o *__this,UnityEngine_Color_o targetColor,bool instant,
               MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  UnityEngine_UI_Graphic_array *pUVar3;
  MethodInfo *method_00;
  UnityEngine_UI_Graphic_o *pUVar4;
  uint uVar5;
  float fVar6;
  
  if ((bRam000000000205a4d3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc590);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a4d3 = 1;
  }
  pUVar4 = (__this->fields).super.super.m_TargetGraphic;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar2 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pUVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar2) {
    pUVar3 = MultiImageButton__get_Graphics(__this,method_00);
    if (pUVar3 == (UnityEngine_UI_Graphic_array *)0x0) {
LAB_00e85114:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    uVar1 = (uint)pUVar3->max_length;
    if (0 < (int)uVar1) {
      uVar5 = 0;
      do {
        if (uVar1 <= uVar5) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        fVar6 = 0.0;
        pUVar4 = pUVar3->m_Items[(int)uVar5];
        if (!instant) {
          fVar6 = (__this->fields).super.super.m_Colors.fields.m_FadeDuration;
          if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
        }
        if (pUVar4 == (UnityEngine_UI_Graphic_o *)0x0) goto LAB_00e85114;
        (*(pUVar4->klass->vtable)._47_CrossFadeColor.methodPtr)
                  (targetColor.fields.r,targetColor.fields.g,targetColor.fields.b,
                   targetColor.fields.a,fVar6,pUVar4,1,1,
                   (pUVar4->klass->vtable)._47_CrossFadeColor.method);
        uVar1 = (uint)pUVar3->max_length;
        uVar5 = uVar5 + 1;
      } while ((int)uVar5 < (int)uVar1);
    }
  }
  return;
}



// ===== MultiImageButton$$.ctor  @ VA 0xE8511C (file offset 0xE8111C)
// il2cpp signature: void MultiImageButton___ctor (MultiImageButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MultiImageButton___ctor(MultiImageButton_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Button___ctor((UnityEngine_UI_Button_o *)__this,(MethodInfo *)0x0);
  return;
}


