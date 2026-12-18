// Ghidra 11.4.2 decompilation of IL2CPP class CameraPostProcessing from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CameraPostProcessing$$OnApplicationQuit  @ VA 0xE1C124 (file offset 0xE18124)
// il2cpp signature: void CameraPostProcessing__OnApplicationQuit (CameraPostProcessing_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraPostProcessing__OnApplicationQuit(CameraPostProcessing_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== CameraPostProcessing$$OnEnable  @ VA 0xE1C130 (file offset 0xE18130)
// il2cpp signature: void CameraPostProcessing__OnEnable (CameraPostProcessing_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraPostProcessing__OnEnable(CameraPostProcessing_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a032 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CameraPostProcessing_OnUpdatePostProcess__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a032 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xb0);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      CameraPostProcessing__OnUpdatePostProcess(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraPostProcessing$$OnUpdatePostProcess  @ VA 0xE1C264 (file offset 0xE18264)
// il2cpp signature: void CameraPostProcessing__OnUpdatePostProcess (CameraPostProcessing_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraPostProcessing__OnUpdatePostProcess(CameraPostProcessing_o *__this,MethodInfo *method)

{
  UnityEngine_Rendering_PostProcessing_PostProcessVolume_o *x;
  UnityEngine_Rendering_PostProcessing_PostProcessVolume_o *__this_00;
  bool value;
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *pIVar3;
  UnityEngine_Rendering_PostProcessing_PostProcessProfile_o *__this_01;
  void *pvVar4;
  void *extraout_x1;
  void *extraout_x1_00;
  Il2CppClass *pIVar5;
  float fVar6;
  double dVar7;
  float fVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar9;
  UnityEngine_Rendering_PostProcessing_PostProcessVolume_o *pUStack_38;
  
  if ((bRam000000000205a034 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<PostProcessLayer>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<PostProcessVolume>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Rendering_PostProcessing_PostProcessProfile_GetSetting<Grain>__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a034 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
  x = pUStack_38;
  UVar9 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8
                    );
  __this_00 = pUStack_38;
  pvVar4 = UVar9.monitor;
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,pvVar4);
    pvVar4 = extraout_x1;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    pvVar4 = extraout_x1_00;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,pvVar4);
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e1c508;
  if (*(char *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x10) == '\0') {
    value = false;
  }
  else {
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar3 == (Il2CppObject *)0x0) goto LAB_00e1c508;
    value = *(char *)((long)&pIVar3[2].klass + 1) != '\0';
  }
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    if (x == (UnityEngine_Rendering_PostProcessing_PostProcessVolume_o *)0x0) goto LAB_00e1c508;
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)x,value,(MethodInfo *)0x0);
  }
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)__this_00,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0
                    );
  if (!bVar1) {
    return;
  }
  if (__this_00 == (UnityEngine_Rendering_PostProcessing_PostProcessVolume_o *)0x0)
  goto LAB_00e1c508;
  UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)__this_00,value,(MethodInfo *)0x0);
  if (!value) {
    return;
  }
  __this_01 = UnityEngine_Rendering_PostProcessing_PostProcessVolume__get_profile
                        (__this_00,(MethodInfo *)0x0);
  if ((__this_01 == (UnityEngine_Rendering_PostProcessing_PostProcessProfile_o *)0x0) ||
     (pIVar3 = UnityEngine_Rendering_PostProcessing_PostProcessProfile__GetSetting<object>
                         (__this_01,
                          _Method_UnityEngine_Rendering_PostProcessing_PostProcessProfile_GetSetting<Grain>__
                         ), pIVar3 == (Il2CppObject *)0x0)) goto LAB_00e1c508;
  pIVar5 = pIVar3[4].klass;
  iVar2 = UnityEngine_Screen__get_width((MethodInfo *)0x0);
  fVar8 = (((float)iVar2 * 0.08) / 100.0 + 0.1) * 10.0;
  dVar7 = (double)func_0x01d1c5f0((double)fVar8,&stack0xffffffffffffffc8);
  if (0.0 <= fVar8) {
    if (dVar7 == 0.5) {
      fVar8 = 1.0;
      goto LAB_00e1c4b0;
    }
    fVar6 = (float)(int)(fVar8 + 0.5);
  }
  else if (dVar7 == -0.5) {
    fVar8 = -1.0;
LAB_00e1c4b0:
    fVar6 = (float)(double)pUStack_38;
    if (((long)(double)pUStack_38 & 1U) != 0) {
      fVar6 = (float)(double)pUStack_38 + fVar8;
    }
  }
  else {
    fVar6 = (float)(int)(fVar8 + -0.5);
  }
  if (pIVar5 != (Il2CppClass *)0x0) {
    *(float *)((long)&(pIVar5->_1).name + 4) = fVar6 / 10.0;
    return;
  }
LAB_00e1c508:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraPostProcessing$$OnDisable  @ VA 0xE1C50C (file offset 0xE1850C)
// il2cpp signature: void CameraPostProcessing__OnDisable (CameraPostProcessing_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraPostProcessing__OnDisable(CameraPostProcessing_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a033 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CameraPostProcessing_OnUpdatePostProcess__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a033 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xb0);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraPostProcessing$$.ctor  @ VA 0xE1C650 (file offset 0xE18650)
// il2cpp signature: void CameraPostProcessing___ctor (CameraPostProcessing_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraPostProcessing___ctor(CameraPostProcessing_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


