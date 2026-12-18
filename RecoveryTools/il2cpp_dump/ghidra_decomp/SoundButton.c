// Ghidra 11.4.2 decompilation of IL2CPP class SoundButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SoundButton$$Start  @ VA 0xE4E810 (file offset 0xE4A810)
// il2cpp signature: void SoundButton__Start (SoundButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundButton__Start(SoundButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *method_00;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2b7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SoundButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2b7 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._button = (UnityEngine_UI_Button_o *)pUStack_28;
  UVar2 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  pUVar1 = (__this->fields)._button;
  (__this->fields)._border = pUStack_28;
  if (pUVar1 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUVar1->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar2.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      SoundButton__SetButtonColor(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundButton$$SetButtonColor  @ VA 0xE4E90C (file offset 0xE4A90C)
// il2cpp signature: void SoundButton__SetButtonColor (SoundButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundButton__SetButtonColor(SoundButton_o *__this,MethodInfo *method)

{
  char cVar1;
  Il2CppObject *pIVar2;
  UnityEngine_UI_Image_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  undefined4 uVar4;
  
  if ((bRam000000000205a2b9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2b9 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    cVar1 = *(char *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1e);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (cVar1 == '\0') {
      if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[7].klass == (Il2CppClass *)0x0))
      goto LAB_00e4ea50;
      SoundManager__TurnOffSound((SoundManager_o *)pIVar2[7].klass,(MethodInfo *)0x0);
      uVar4 = 0x3f000000;
    }
    else {
      if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[7].klass == (Il2CppClass *)0x0))
      goto LAB_00e4ea50;
      SoundManager__TurnOnSound((SoundManager_o *)pIVar2[7].klass,(MethodInfo *)0x0);
      uVar4 = 0x3f800000;
    }
    pUVar3 = (__this->fields)._border;
    if (pUVar3 != (UnityEngine_UI_Image_o *)0x0) {
      (*(pUVar3->klass->vtable)._23_set_color.methodPtr)
                (uVar4,uVar4,uVar4,0x3f800000,pUVar3,(pUVar3->klass->vtable)._23_set_color.method);
      pUVar3 = (__this->fields).image;
      if (pUVar3 != (UnityEngine_UI_Image_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e4ea4c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (*(pUVar3->klass->vtable)._23_set_color.methodPtr)
                  (uVar4,uVar4,uVar4,0x3f800000,pUVar3,(pUVar3->klass->vtable)._23_set_color.method)
        ;
        return;
      }
    }
  }
LAB_00e4ea50:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundButton$$OnClick  @ VA 0xE4EA54 (file offset 0xE4AA54)
// il2cpp signature: void SoundButton__OnClick (SoundButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundButton__OnClick(SoundButton_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  long lVar1;
  
  if ((bRam000000000205a2b8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a2b8 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    lVar1 = **(long **)(_SettingsManager_TypeInfo + 0xb8);
    method = extraout_x1_02;
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      method = extraout_x1_03;
    }
  }
  else {
    lVar1 = **(long **)(_SettingsManager_TypeInfo + 0xb8);
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_04;
  }
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) && (lVar1 != 0)) {
    *(byte *)(lVar1 + 0x1e) = *(byte *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1e) ^ 1;
    SoundButton__SetButtonColor(__this,method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundButton$$.ctor  @ VA 0xE4EB44 (file offset 0xE4AB44)
// il2cpp signature: void SoundButton___ctor (SoundButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundButton___ctor(SoundButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


