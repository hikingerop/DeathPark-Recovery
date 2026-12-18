// Ghidra 11.4.2 decompilation of IL2CPP class MusicButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MusicButton$$Start  @ VA 0xE4DA5C (file offset 0xE49A5C)
// il2cpp signature: void MusicButton__Start (MusicButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicButton__Start(MusicButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *method_00;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2aa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MusicButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2aa = 1;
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
      MusicButton__SetButtonColor(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicButton$$SetButtonColor  @ VA 0xE4DB58 (file offset 0xE49B58)
// il2cpp signature: void MusicButton__SetButtonColor (MusicButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicButton__SetButtonColor(MusicButton_o *__this,MethodInfo *method)

{
  char cVar1;
  Il2CppObject *pIVar2;
  UnityEngine_UI_Image_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  undefined4 uVar4;
  
  if ((bRam000000000205a2ac & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2ac = 1;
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
    cVar1 = *(char *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1d);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (cVar1 == '\0') {
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         ((MusicManager_o *)pIVar2[6].monitor == (MusicManager_o *)0x0)) goto LAB_00e4dc9c;
      MusicManager__TurnOffMusic((MusicManager_o *)pIVar2[6].monitor,(MethodInfo *)0x0);
      uVar4 = 0x3f000000;
    }
    else {
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         ((MusicManager_o *)pIVar2[6].monitor == (MusicManager_o *)0x0)) goto LAB_00e4dc9c;
      MusicManager__TurnOnMusic((MusicManager_o *)pIVar2[6].monitor,(MethodInfo *)0x0);
      uVar4 = 0x3f800000;
    }
    pUVar3 = (__this->fields)._border;
    if (pUVar3 != (UnityEngine_UI_Image_o *)0x0) {
      (*(pUVar3->klass->vtable)._23_set_color.methodPtr)
                (uVar4,uVar4,uVar4,0x3f800000,pUVar3,(pUVar3->klass->vtable)._23_set_color.method);
      pUVar3 = (__this->fields).image;
      if (pUVar3 != (UnityEngine_UI_Image_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e4dc98. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (*(pUVar3->klass->vtable)._23_set_color.methodPtr)
                  (uVar4,uVar4,uVar4,0x3f800000,pUVar3,(pUVar3->klass->vtable)._23_set_color.method)
        ;
        return;
      }
    }
  }
LAB_00e4dc9c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicButton$$OnClick  @ VA 0xE4DCA0 (file offset 0xE49CA0)
// il2cpp signature: void MusicButton__OnClick (MusicButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicButton__OnClick(MusicButton_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  long lVar1;
  
  if ((bRam000000000205a2ab & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a2ab = 1;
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
    *(byte *)(lVar1 + 0x1d) = *(byte *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1d) ^ 1;
    MusicButton__SetButtonColor(__this,method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicButton$$.ctor  @ VA 0xE4DD90 (file offset 0xE49D90)
// il2cpp signature: void MusicButton___ctor (MusicButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicButton___ctor(MusicButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


