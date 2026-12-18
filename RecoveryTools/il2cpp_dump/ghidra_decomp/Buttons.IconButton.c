// Ghidra 11.4.2 decompilation of IL2CPP class Buttons.IconButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Buttons.IconButton$$SetIconInfo  @ VA 0xEABD9C (file offset 0xEA7D9C)
// il2cpp signature: void Buttons_IconButton__SetIconInfo (Buttons_IconButton_o* __this, Managers_IconInfo_o* info, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Buttons_IconButton__SetIconInfo
               (Buttons_IconButton_o *__this,Managers_IconInfo_o *info,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *method_00;
  System_String_o *pSVar2;
  UnityEngine_UI_Image_o *x;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a6ab & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a6ab = 1;
  }
  x = (__this->fields).image;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    (__this->fields).image = pUStack_28;
  }
  else {
    pUStack_28 = (__this->fields).image;
  }
  if ((info != (Managers_IconInfo_o *)0x0) && (pUStack_28 != (UnityEngine_UI_Image_o *)0x0)) {
    UnityEngine_UI_Image__set_sprite(pUStack_28,(info->fields).sprite,(MethodInfo *)0x0);
    pSVar2 = (info->fields).location;
    (__this->fields).game = (info->fields).game;
    (__this->fields).location = pSVar2;
    pSVar2 = Managers_IconInfo__get_Link(info,method_00);
    (__this->fields).link = pSVar2;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Buttons.IconButton$$OnEnable  @ VA 0xEAC004 (file offset 0xEA8004)
// il2cpp signature: void Buttons_IconButton__OnEnable (Buttons_IconButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Buttons_IconButton__OnEnable(Buttons_IconButton_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *x;
  UnityEngine_Events_UnityEvent_o *__this_00;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a6ac & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_Buttons_IconButton_OnButtonClick__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a6ac = 1;
    method = extraout_x1;
  }
  x = (__this->fields).button;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    (__this->fields).button = pUStack_28;
  }
  else {
    pUStack_28 = (__this->fields).button;
  }
  if (pUStack_28 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUStack_28->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Buttons.IconButton$$OnDisable  @ VA 0xEAC10C (file offset 0xEA810C)
// il2cpp signature: void Buttons_IconButton__OnDisable (Buttons_IconButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Buttons_IconButton__OnDisable(Buttons_IconButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Events_UnityEvent_o *__this_00;
  
  if ((bRam000000000205a6ad & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Buttons_IconButton_OnButtonClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a6ad = 1;
    method = extraout_x1;
  }
  pUVar1 = (__this->fields).button;
  if (pUVar1 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUVar1->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__RemoveListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Buttons.IconButton$$OnButtonClick  @ VA 0xEAC19C (file offset 0xEA819C)
// il2cpp signature: void Buttons_IconButton__OnButtonClick (Buttons_IconButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Buttons_IconButton__OnButtonClick(Buttons_IconButton_o *__this,MethodInfo *method)

{
  System_String_o *customEventName;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  MethodInfo *extraout_x1;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  System_Enum_o SStack_48;
  int32_t iStack_38;
  
  if ((bRam000000000205a6ae & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddae8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14099);
    bRam000000000205a6ae = 1;
    method = extraout_x1;
  }
  Helpers_Consts_Urls__OpenGamePage((__this->fields).link,method);
  SStack_48.klass = _DAT_01eddae8;
  iStack_38 = (__this->fields).game;
  SStack_48.monitor = (void *)0xffffffffffffffff;
  customEventName = System_Enum__ToString(&SStack_48,(MethodInfo *)0x0);
  __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
              il2cpp_codegen_object_new(_DAT_01ed6b68);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
  if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
    key.monitor = (__this->fields).location;
    key.klass = _StringLiteral_14099;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (__this_00,key,value,in_x5);
    UnityEngine_Analytics_Analytics__CustomEvent
              (customEventName,(System_Collections_Generic_IDictionary_string__object__o *)__this_00
               ,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Buttons.IconButton$$.ctor  @ VA 0xEAC3FC (file offset 0xEA83FC)
// il2cpp signature: void Buttons_IconButton___ctor (Buttons_IconButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Buttons_IconButton___ctor(Buttons_IconButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


