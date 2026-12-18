// Ghidra 11.4.2 decompilation of IL2CPP class RateStar from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RateStar$$Awake  @ VA 0xE48D80 (file offset 0xE44D80)
// il2cpp signature: void RateStar__Awake (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar__Awake(RateStar_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a27f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_RateStar_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a27f = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._image = pUStack_28;
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._button = (UnityEngine_UI_Button_o *)pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
    __this_00 = *(UnityEngine_Events_UnityEvent_o **)&(pUStack_28->fields).m_FillClockwise;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar1.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateStar$$OnClick  @ VA 0xE48E70 (file offset 0xE44E70)
// il2cpp signature: void RateStar__OnClick (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar__OnClick(RateStar_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Image_o *pUVar2;
  MethodInfo *method_00;
  MethodInfo *method_01;
  System_Action_int__o *pSVar3;
  RateStar_o *pRVar4;
  int32_t iStack_24;
  
  if ((bRam000000000205a280 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a280 = 1;
  }
  pUVar2 = (__this->fields)._image;
  if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
    (*(pUVar2->klass->vtable)._23_set_color.methodPtr)
              ((__this->fields).activeColor.fields.r,(__this->fields).activeColor.fields.g,
               (__this->fields).activeColor.fields.b,(__this->fields).activeColor.fields.a,pUVar2,
               (pUVar2->klass->vtable)._23_set_color.method);
    pRVar4 = (__this->fields).prevStar;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pRVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    if (bVar1) {
      pRVar4 = (__this->fields).prevStar;
      if (pRVar4 == (RateStar_o *)0x0) goto LAB_00e48f64;
      RateStar__SetPrevStar(pRVar4,method_00);
    }
    pRVar4 = (__this->fields).nextStar;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pRVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    if (bVar1) {
      pRVar4 = (__this->fields).nextStar;
      if (pRVar4 == (RateStar_o *)0x0) goto LAB_00e48f64;
      RateStar__SetNextStar(pRVar4,method_01);
    }
    pSVar3 = (__this->fields).OnStarClick;
    if (pSVar3 != (System_Action_int__o *)0x0) {
      iStack_24 = (__this->fields).rating;
      (*(code *)(pSVar3->fields).super.super.invoke_impl)
                ((pSVar3->fields).super.super.method_code,&iStack_24,
                 (pSVar3->fields).super.super.method);
    }
    return;
  }
LAB_00e48f64:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateStar$$SetPrevStar  @ VA 0xE48F68 (file offset 0xE44F68)
// il2cpp signature: void RateStar__SetPrevStar (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar__SetPrevStar(RateStar_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Image_o *pUVar2;
  RateStar_o *x;
  
  do {
    if ((bRam000000000205a282 & 1) == 0) {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
      bRam000000000205a282 = 1;
    }
    pUVar2 = (__this->fields)._image;
    if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) break;
    (*(pUVar2->klass->vtable)._23_set_color.methodPtr)
              ((__this->fields).activeColor.fields.r,(__this->fields).activeColor.fields.g,
               (__this->fields).activeColor.fields.b,(__this->fields).activeColor.fields.a,pUVar2,
               (pUVar2->klass->vtable)._23_set_color.method);
    x = (__this->fields).prevStar;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this = (__this->fields).prevStar;
  } while (__this != (RateStar_o *)0x0);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateStar$$SetNextStar  @ VA 0xE49000 (file offset 0xE45000)
// il2cpp signature: void RateStar__SetNextStar (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar__SetNextStar(RateStar_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Image_o *pUVar2;
  RateStar_o *x;
  
  do {
    if ((bRam000000000205a283 & 1) == 0) {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
      bRam000000000205a283 = 1;
    }
    pUVar2 = (__this->fields)._image;
    if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) break;
    (*(pUVar2->klass->vtable)._23_set_color.methodPtr)
              ((__this->fields).disableColor.fields.r,(__this->fields).disableColor.fields.g,
               (__this->fields).disableColor.fields.b,(__this->fields).disableColor.fields.a,pUVar2,
               (pUVar2->klass->vtable)._23_set_color.method);
    x = (__this->fields).nextStar;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this = (__this->fields).nextStar;
  } while (__this != (RateStar_o *)0x0);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateStar$$SetDefault  @ VA 0xE49098 (file offset 0xE45098)
// il2cpp signature: void RateStar__SetDefault (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar__SetDefault(RateStar_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Image_o *x;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a281 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a281 = 1;
    method = extraout_x1;
  }
  x = (__this->fields)._image;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    (__this->fields)._image = pUStack_28;
  }
  else {
    pUStack_28 = (__this->fields)._image;
  }
  if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
    (*(pUStack_28->klass->vtable)._23_set_color.methodPtr)
              ((__this->fields).disableColor.fields.r,(__this->fields).disableColor.fields.g,
               (__this->fields).disableColor.fields.b,(__this->fields).disableColor.fields.a,
               pUStack_28,(pUStack_28->klass->vtable)._23_set_color.method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== RateStar$$.ctor  @ VA 0xE4915C (file offset 0xE4515C)
// il2cpp signature: void RateStar___ctor (RateStar_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RateStar___ctor(RateStar_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


