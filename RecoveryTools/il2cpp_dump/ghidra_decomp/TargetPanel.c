// Ghidra 11.4.2 decompilation of IL2CPP class TargetPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TargetPanel$$Start  @ VA 0xE598D0 (file offset 0xE558D0)
// il2cpp signature: void TargetPanel__Start (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__Start(TargetPanel_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Vector3_o UVar1;
  UnityEngine_RectTransform_o *pUStack_28;
  
  if ((bRam000000000205a301 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<RectTransform>__);
    bRam000000000205a301 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._targetPanel = pUStack_28;
  if ((pUStack_28 != (UnityEngine_RectTransform_o *)0x0) &&
     (__this_00 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)pUStack_28,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_Transform_o *)0x0)) {
    UVar1 = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    (__this->fields)._startPanelPosition.fields.x = UVar1.fields.x;
    (__this->fields)._startPanelPosition.fields.y = UVar1.fields.y;
    (__this->fields)._startPanelPosition.fields.z = UVar1.fields.z;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$OnApplicationQuit  @ VA 0xE59954 (file offset 0xE55954)
// il2cpp signature: void TargetPanel__OnApplicationQuit (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__OnApplicationQuit(TargetPanel_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== TargetPanel$$OnEnable  @ VA 0xE59960 (file offset 0xE55960)
// il2cpp signature: void TargetPanel__OnEnable (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__OnEnable(TargetPanel_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar2;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a302 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetPanel_OnResetTargetPanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetPanel_OnShowTarget__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8752);
    bRam000000000205a302 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_8752,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar3 != 0) {
    pSVar5 = *(System_String_o **)(lVar3 + 0xe8);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    pMVar2 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StartListening(pEVar4,pSVar5,pSVar1,pMVar2);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar3 != 0) {
        pSVar5 = *(System_String_o **)(lVar3 + 0xf0);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        pMVar2 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar4,pSVar5,pSVar1,pMVar2);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$OnDisable  @ VA 0xE59B6C (file offset 0xE55B6C)
// il2cpp signature: void TargetPanel__OnDisable (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__OnDisable(TargetPanel_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar2;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a303 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetPanel_OnResetTargetPanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetPanel_OnShowTarget__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8751);
    bRam000000000205a303 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_8751,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar3 != 0) {
    pSVar5 = *(System_String_o **)(lVar3 + 0xe8);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    pMVar2 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StopListening(pEVar4,pSVar5,pSVar1,pMVar2);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar3 != 0) {
        pSVar5 = *(System_String_o **)(lVar3 + 0xf0);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        pMVar2 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar4,pSVar5,pSVar1,pMVar2);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$OnResetTargetPanel  @ VA 0xE59D98 (file offset 0xE55D98)
// il2cpp signature: void TargetPanel__OnResetTargetPanel (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__OnResetTargetPanel(TargetPanel_o *__this,MethodInfo *method)

{
  UnityEngine_RectTransform_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  
  UnityEngine_MonoBehaviour__StopAllCoroutines
            ((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  __this_00 = (__this->fields)._targetPanel;
  if ((__this_00 != (UnityEngine_RectTransform_o *)0x0) &&
     (__this_01 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
     __this_01 != (UnityEngine_Transform_o *)0x0)) {
    UnityEngine_Transform__set_position
              (__this_01,(UnityEngine_Vector3_o)(__this->fields)._startPanelPosition.fields,
               (MethodInfo *)0x0);
    (__this->fields)._panelIsMoving = false;
    (__this->fields)._isVisiblePanel = false;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$OnShowTarget  @ VA 0xE59DDC (file offset 0xE55DDC)
// il2cpp signature: void TargetPanel__OnShowTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__OnShowTarget(TargetPanel_o *__this,MethodInfo *method)

{
  bool_conflict bVar1;
  Il2CppObject *pIVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a304 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a304 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
    bVar1 = (__this->fields)._panelIsMoving;
    if (*(char *)&((pIVar2[8].klass)->_1).this_arg.data == '\0') {
      if (bVar1 != false) {
        return;
      }
      routine = TargetPanel__ShowChangeTarget(__this,method_00);
    }
    else {
      if (bVar1 != false) {
        return;
      }
      routine = TargetPanel__ShowCurrentTarget(__this,method_00);
    }
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$ShowCurrentTarget  @ VA 0xE59E74 (file offset 0xE55E74)
// il2cpp signature: System_Collections_IEnumerator_o* TargetPanel__ShowCurrentTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TargetPanel__ShowCurrentTarget(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a307 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetPanel_<ShowCurrentTarget>d__20_TypeInfo);
    bRam000000000205a307 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TargetPanel_<ShowCurrentTarget>d__20_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TargetPanel$$ShowChangeTarget  @ VA 0xE59ED4 (file offset 0xE55ED4)
// il2cpp signature: System_Collections_IEnumerator_o* TargetPanel__ShowChangeTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TargetPanel__ShowChangeTarget(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a308 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetPanel_<ShowChangeTarget>d__21_TypeInfo);
    bRam000000000205a308 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TargetPanel_<ShowChangeTarget>d__21_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TargetPanel$$GetNextTarget  @ VA 0xE59F34 (file offset 0xE55F34)
// il2cpp signature: System_String_o* TargetPanel__GetNextTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * TargetPanel__GetNextTarget(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  System_String_o *pSVar2;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a305 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a305 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[8].klass != (Il2CppClass *)0x0)) {
    pSVar2 = TargetManager__GetNextTarget((TargetManager_o *)pIVar1[8].klass,(MethodInfo *)0x0);
    if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf848);
    }
    if (cRam000000000205a0cf == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
      cRam000000000205a0cf = '\x01';
    }
    if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (**(long **)&_DAT_01edf848[7].fields != 0) {
      pSVar2 = MessageManager__GetMessageByPhraseName(_DAT_01edf848,pSVar2,in_x2);
      return pSVar2;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel$$SetVisibleTarget  @ VA 0xE5A000 (file offset 0xE56000)
// il2cpp signature: void TargetPanel__SetVisibleTarget (TargetPanel_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__SetVisibleTarget(TargetPanel_o *__this,float value,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUVar1;
  UnityEngine_UI_Image_o *pUVar2;
  undefined8 extraout_x1;
  undefined8 extraout_x1_00;
  undefined8 extraout_x1_01;
  undefined8 extraout_x1_02;
  undefined8 extraout_x1_03;
  undefined8 extraout_x1_04;
  UnityEngine_UI_Text_o *pUVar3;
  UnityEngine_UI_Image_o *pUVar4;
  undefined4 uVar5;
  undefined4 in_s1;
  undefined1 in_q2 [16];
  undefined1 auVar6 [16];
  
  auVar6._8_8_ = method;
  auVar6._0_8_ = __this;
  pUVar3 = (__this->fields).targetText;
  if (pUVar3 != (UnityEngine_UI_Text_o *)0x0) {
    uVar5 = (*(pUVar3->klass->vtable)._22_get_color.methodPtr)
                      (pUVar3,(pUVar3->klass->vtable)._22_get_color.method);
    pUVar1 = (__this->fields).targetText;
    auVar6._8_8_ = extraout_x1;
    auVar6._0_8_ = pUVar1;
    if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
      pUVar1 = (__this->fields).targetText;
      auVar6._8_8_ = extraout_x1_00;
      auVar6._0_8_ = pUVar1;
      if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
        (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                  (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
        auVar6 = (*(pUVar3->klass->vtable)._23_set_color.methodPtr)
                           (uVar5,in_s1,in_q2,value,pUVar3,
                            (pUVar3->klass->vtable)._23_set_color.method);
        pUVar4 = (__this->fields).toggleBack;
        if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
          uVar5 = (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                            (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
          pUVar2 = (__this->fields).toggleBack;
          auVar6._8_8_ = extraout_x1_01;
          auVar6._0_8_ = pUVar2;
          if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
            (*(pUVar2->klass->vtable)._22_get_color.methodPtr)
                      (pUVar2,(pUVar2->klass->vtable)._22_get_color.method);
            pUVar2 = (__this->fields).toggleBack;
            auVar6._8_8_ = extraout_x1_02;
            auVar6._0_8_ = pUVar2;
            if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
              (*(pUVar2->klass->vtable)._22_get_color.methodPtr)
                        (pUVar2,(pUVar2->klass->vtable)._22_get_color.method);
              auVar6 = (*(pUVar4->klass->vtable)._23_set_color.methodPtr)
                                 (uVar5,in_s1,in_q2,value,pUVar4,
                                  (pUVar4->klass->vtable)._23_set_color.method);
              pUVar4 = (__this->fields).toggleCross;
              if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
                uVar5 = (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                                  (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
                pUVar2 = (__this->fields).toggleCross;
                auVar6._8_8_ = extraout_x1_03;
                auVar6._0_8_ = pUVar2;
                if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
                  (*(pUVar2->klass->vtable)._22_get_color.methodPtr)
                            (pUVar2,(pUVar2->klass->vtable)._22_get_color.method);
                  pUVar2 = (__this->fields).toggleCross;
                  auVar6._8_8_ = extraout_x1_04;
                  auVar6._0_8_ = pUVar2;
                  if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
                    (*(pUVar2->klass->vtable)._22_get_color.methodPtr)
                              (pUVar2,(pUVar2->klass->vtable)._22_get_color.method);
                    /* WARNING: Could not recover jumptable at 0x00e5a180. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                    (*(pUVar4->klass->vtable)._23_set_color.methodPtr)
                              (uVar5,in_s1,in_q2,value,pUVar4,
                               (pUVar4->klass->vtable)._23_set_color.method);
                    return;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar6._0_8_,auVar6._8_8_);
}



// ===== TargetPanel$$ShowTarget  @ VA 0xE5A188 (file offset 0xE56188)
// il2cpp signature: void TargetPanel__ShowTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel__ShowTarget(TargetPanel_o *__this,MethodInfo *method)

{
  bool_conflict bVar1;
  Il2CppObject *pIVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a306 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a306 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
    bVar1 = (__this->fields)._panelIsMoving;
    if (*(char *)&((pIVar2[8].klass)->_1).this_arg.data == '\0') {
      if (bVar1 != false) {
        return;
      }
      routine = TargetPanel__ShowChangeTarget(__this,method_00);
    }
    else {
      if (bVar1 != false) {
        return;
      }
      routine = TargetPanel__ShowCurrentTarget(__this,method_00);
    }
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$.ctor  @ VA 0xE5A220 (file offset 0xE56220)
// il2cpp signature: void TargetPanel__ShowCurrentTarget_d__20___ctor (TargetPanel__ShowCurrentTarget_d__20_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowCurrentTarget>d__20___ctor
               (TargetPanel__ShowCurrentTarget_d__20_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$.ctor  @ VA 0xE5A248 (file offset 0xE56248)
// il2cpp signature: void TargetPanel__ShowChangeTarget_d__21___ctor (TargetPanel__ShowChangeTarget_d__21_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowChangeTarget>d__21___ctor
               (TargetPanel__ShowChangeTarget_d__21_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TargetPanel$$MovePanel  @ VA 0xE5A270 (file offset 0xE56270)
// il2cpp signature: System_Collections_IEnumerator_o* TargetPanel__MovePanel (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * TargetPanel__MovePanel(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a309 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetPanel_<MovePanel>d__22_TypeInfo);
    bRam000000000205a309 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TargetPanel_<MovePanel>d__22_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TargetPanel.<MovePanel>d__22$$.ctor  @ VA 0xE5A2D0 (file offset 0xE562D0)
// il2cpp signature: void TargetPanel__MovePanel_d__22___ctor (TargetPanel__MovePanel_d__22_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<MovePanel>d__22___ctor
               (TargetPanel__MovePanel_d__22_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TargetPanel$$FadeTarget  @ VA 0xE5A2F8 (file offset 0xE562F8)
// il2cpp signature: System_Collections_IEnumerator_o* TargetPanel__FadeTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * TargetPanel__FadeTarget(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a30a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetPanel_<FadeTarget>d__23_TypeInfo);
    bRam000000000205a30a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TargetPanel_<FadeTarget>d__23_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TargetPanel.<FadeTarget>d__23$$.ctor  @ VA 0xE5A358 (file offset 0xE56358)
// il2cpp signature: void TargetPanel__FadeTarget_d__23___ctor (TargetPanel__FadeTarget_d__23_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeTarget>d__23___ctor
               (TargetPanel__FadeTarget_d__23_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TargetPanel$$FadeOutTarget  @ VA 0xE5A380 (file offset 0xE56380)
// il2cpp signature: System_Collections_IEnumerator_o* TargetPanel__FadeOutTarget (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TargetPanel__FadeOutTarget(TargetPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a30b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetPanel_<FadeOutTarget>d__24_TypeInfo);
    bRam000000000205a30b = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TargetPanel_<FadeOutTarget>d__24_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TargetPanel.<FadeOutTarget>d__24$$.ctor  @ VA 0xE5A3E0 (file offset 0xE563E0)
// il2cpp signature: void TargetPanel__FadeOutTarget_d__24___ctor (TargetPanel__FadeOutTarget_d__24_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeOutTarget>d__24___ctor
               (TargetPanel__FadeOutTarget_d__24_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TargetPanel$$.ctor  @ VA 0xE5A408 (file offset 0xE56408)
// il2cpp signature: void TargetPanel___ctor (TargetPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel___ctor(TargetPanel_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TargetPanel.<FadeOutTarget>d__24$$System.IDisposable.Dispose  @ VA 0xE5A410 (file offset 0xE56410)
// il2cpp signature: void TargetPanel__FadeOutTarget_d__24__System_IDisposable_Dispose (TargetPanel__FadeOutTarget_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeOutTarget>d__24__System_IDisposable_Dispose
               (TargetPanel__FadeOutTarget_d__24_o *__this,MethodInfo *method)

{
  return;
}



// ===== TargetPanel.<FadeOutTarget>d__24$$MoveNext  @ VA 0xE5A414 (file offset 0xE56414)
// il2cpp signature: bool TargetPanel__FadeOutTarget_d__24__MoveNext (TargetPanel__FadeOutTarget_d__24_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetPanel_<FadeOutTarget>d__24__MoveNext
               (TargetPanel__FadeOutTarget_d__24_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *in_x4;
  TargetPanel_o *__this_00;
  Il2CppClass *__this_01;
  float fVar3;
  float fVar4;
  
  if ((bRam000000000205a30c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8749);
    bRam000000000205a30c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    method_00 = _Method_Singleton<GameManager>_get_Instance__;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields)._duration_5__3 = 0.5;
    pIVar2 = Singleton<object>__get_Instance(method_00);
    if ((pIVar2 == (Il2CppObject *)0x0) || (__this_00 == (TargetPanel_o *)0x0)) goto LAB_00e5a520;
    __this_01 = pIVar2[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 == (Il2CppClass *)0x0) goto LAB_00e5a520;
    AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_8749,sourceObject,false,in_x4);
    method = extraout_x1_00;
  }
  fVar3 = (__this->fields)._elapsed_5__2;
  fVar4 = (__this->fields)._duration_5__3;
  if (fVar4 <= fVar3) {
    return false;
  }
  if (__this_00 != (TargetPanel_o *)0x0) {
    TargetPanel__SetVisibleTarget(__this_00,fVar3 / fVar4,method);
    fVar4 = (__this->fields)._elapsed_5__2;
    fVar3 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)0x0;
    (__this->fields).__1__state = 1;
    (__this->fields)._elapsed_5__2 = fVar4 + fVar3;
    return true;
  }
LAB_00e5a520:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel.<FadeOutTarget>d__24$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5A8C0 (file offset 0xE568C0)
// il2cpp signature: Il2CppObject* TargetPanel__FadeOutTarget_d__24__System_Collections_Generic_IEnumerator_System_Object__get_Current (TargetPanel__FadeOutTarget_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<FadeOutTarget>d__24__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TargetPanel__FadeOutTarget_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<FadeOutTarget>d__24$$System.Collections.IEnumerator.Reset  @ VA 0xE5A8C8 (file offset 0xE568C8)
// il2cpp signature: void TargetPanel__FadeOutTarget_d__24__System_Collections_IEnumerator_Reset (TargetPanel__FadeOutTarget_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeOutTarget>d__24__System_Collections_IEnumerator_Reset
               (TargetPanel__FadeOutTarget_d__24_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TargetPanel_<FadeOutTarget>d__24_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TargetPanel.<FadeOutTarget>d__24$$System.Collections.IEnumerator.get_Current  @ VA 0xE5A900 (file offset 0xE56900)
// il2cpp signature: Il2CppObject* TargetPanel__FadeOutTarget_d__24__System_Collections_IEnumerator_get_Current (TargetPanel__FadeOutTarget_d__24_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<FadeOutTarget>d__24__System_Collections_IEnumerator_get_Current
          (TargetPanel__FadeOutTarget_d__24_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<FadeTarget>d__23$$System.IDisposable.Dispose  @ VA 0xE5A908 (file offset 0xE56908)
// il2cpp signature: void TargetPanel__FadeTarget_d__23__System_IDisposable_Dispose (TargetPanel__FadeTarget_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeTarget>d__23__System_IDisposable_Dispose
               (TargetPanel__FadeTarget_d__23_o *__this,MethodInfo *method)

{
  return;
}



// ===== TargetPanel.<FadeTarget>d__23$$MoveNext  @ VA 0xE5A90C (file offset 0xE5690C)
// il2cpp signature: bool TargetPanel__FadeTarget_d__23__MoveNext (TargetPanel__FadeTarget_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetPanel_<FadeTarget>d__23__MoveNext
               (TargetPanel__FadeTarget_d__23_o *__this,MethodInfo *method)

{
  int iVar1;
  TargetPanel_o *__this_00;
  float fVar2;
  float fVar3;
  
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    fVar2 = (__this->fields)._elapsed_5__2;
    fVar3 = (__this->fields)._duration_5__3;
    (__this->fields).__1__state = -1;
    if (fVar3 <= fVar2) {
      return false;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    fVar2 = 0.0;
    fVar3 = 0.5;
    (__this->fields).__1__state = -1;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields)._duration_5__3 = 0.5;
  }
  if (__this_00 == (TargetPanel_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  TargetPanel__SetVisibleTarget(__this_00,1.0 - fVar2 / fVar3,method);
  fVar3 = (__this->fields)._elapsed_5__2;
  fVar2 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 1;
  (__this->fields)._elapsed_5__2 = fVar3 + fVar2;
  return true;
}



// ===== TargetPanel.<FadeTarget>d__23$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5A9AC (file offset 0xE569AC)
// il2cpp signature: Il2CppObject* TargetPanel__FadeTarget_d__23__System_Collections_Generic_IEnumerator_System_Object__get_Current (TargetPanel__FadeTarget_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<FadeTarget>d__23__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TargetPanel__FadeTarget_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<FadeTarget>d__23$$System.Collections.IEnumerator.Reset  @ VA 0xE5A9B4 (file offset 0xE569B4)
// il2cpp signature: void TargetPanel__FadeTarget_d__23__System_Collections_IEnumerator_Reset (TargetPanel__FadeTarget_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<FadeTarget>d__23__System_Collections_IEnumerator_Reset
               (TargetPanel__FadeTarget_d__23_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TargetPanel_<FadeTarget>d__23_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TargetPanel.<FadeTarget>d__23$$System.Collections.IEnumerator.get_Current  @ VA 0xE5A9EC (file offset 0xE569EC)
// il2cpp signature: Il2CppObject* TargetPanel__FadeTarget_d__23__System_Collections_IEnumerator_get_Current (TargetPanel__FadeTarget_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<FadeTarget>d__23__System_Collections_IEnumerator_get_Current
          (TargetPanel__FadeTarget_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<MovePanel>d__22$$System.IDisposable.Dispose  @ VA 0xE5A9F4 (file offset 0xE569F4)
// il2cpp signature: void TargetPanel__MovePanel_d__22__System_IDisposable_Dispose (TargetPanel__MovePanel_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<MovePanel>d__22__System_IDisposable_Dispose
               (TargetPanel__MovePanel_d__22_o *__this,MethodInfo *method)

{
  return;
}



// ===== TargetPanel.<MovePanel>d__22$$MoveNext  @ VA 0xE5A9F8 (file offset 0xE569F8)
// il2cpp signature: bool TargetPanel__MovePanel_d__22__MoveNext (TargetPanel__MovePanel_d__22_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetPanel_<MovePanel>d__22__MoveNext
               (TargetPanel__MovePanel_d__22_o *__this,MethodInfo *method)

{
  System_String_o *name;
  int iVar1;
  bool_conflict bVar2;
  MethodInfo_1053344 *method_00;
  System_String_o *pSVar3;
  bool bVar4;
  UnityEngine_RectTransform_o *pUVar5;
  Il2CppObject *pIVar6;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  TargetPanel_o *__this_00;
  Il2CppClass *__this_01;
  float fVar7;
  UnityEngine_Vector2_Fields UVar8;
  float fVar9;
  float fVar10;
  UnityEngine_Vector2_Fields UVar11;
  UnityEngine_Vector2_o UVar12;
  UnityEngine_Vector2_o UVar13;
  
  if ((bRam000000000205a30d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8738);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8750);
    bRam000000000205a30d = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields)._duration_5__3 = 0.5;
    if ((__this_00 == (TargetPanel_o *)0x0) ||
       (pUVar5 = (__this_00->fields)._targetPanel, pUVar5 == (UnityEngine_RectTransform_o *)0x0))
    goto LAB_00e5abf4;
    bVar2 = (__this_00->fields)._isVisiblePanel;
    UVar12 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    (__this->fields)._startInventory_5__4.fields.x = UVar12.fields.x;
    (__this->fields)._startInventory_5__4.fields.y = UVar12.fields.y;
    pUVar5 = (__this_00->fields)._targetPanel;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e5abf4;
    UVar12 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this_00->fields)._targetPanel;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e5abf4;
    UVar13 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    method_00 = _Method_Singleton<GameManager>_get_Instance__;
    fVar7 = 213.0;
    if (bVar2 != false) {
      fVar7 = -213.0;
    }
    (__this->fields)._endInventory_5__5.fields.x = UVar12.fields.x;
    (__this->fields)._endInventory_5__5.fields.y = UVar13.fields.y - fVar7;
    pIVar6 = Singleton<object>__get_Instance(method_00);
    name = _StringLiteral_8750;
    pSVar3 = _StringLiteral_8738;
    if (pIVar6 == (Il2CppObject *)0x0) goto LAB_00e5abf4;
    __this_01 = pIVar6[5].klass;
    bVar2 = (__this_00->fields)._isVisiblePanel;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 == (Il2CppClass *)0x0) goto LAB_00e5abf4;
    if (bVar2 != false) {
      name = pSVar3;
    }
    AudioManager__Play((AudioManager_o *)__this_01,name,sourceObject,false,in_x4);
  }
  fVar7 = (__this->fields)._elapsed_5__2;
  fVar9 = (__this->fields)._duration_5__3;
  if (fVar9 <= fVar7) {
    if ((__this_00 == (TargetPanel_o *)0x0) ||
       (pUVar5 = (__this_00->fields)._targetPanel, pUVar5 == (UnityEngine_RectTransform_o *)0x0))
    goto LAB_00e5abf4;
    UnityEngine_RectTransform__set_anchoredPosition
              (pUVar5,(UnityEngine_Vector2_o)(__this->fields)._endInventory_5__5.fields,
               (MethodInfo *)0x0);
    bVar4 = false;
    (__this_00->fields)._isVisiblePanel = (bool_conflict)((__this_00->fields)._isVisiblePanel ^ 1);
  }
  else {
    if ((__this_00 == (TargetPanel_o *)0x0) ||
       (pUVar5 = (__this_00->fields)._targetPanel, pUVar5 == (UnityEngine_RectTransform_o *)0x0)) {
LAB_00e5abf4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    fVar7 = fVar7 / fVar9;
    fVar9 = 1.0;
    if (fVar7 <= 1.0) {
      fVar9 = fVar7;
    }
    UVar8 = (__this->fields)._startInventory_5__4.fields;
    UVar11 = (__this->fields)._endInventory_5__5.fields;
    fVar10 = 0.0;
    if (0.0 <= fVar7) {
      fVar10 = fVar9;
    }
    fVar7 = UVar8.x;
    fVar9 = UVar8.y;
    UVar12.fields.x = fVar7 + (UVar11.x - fVar7) * fVar10;
    UVar12.fields.y = fVar9 + (UVar11.y - fVar9) * fVar10;
    UnityEngine_RectTransform__set_anchoredPosition(pUVar5,UVar12,(MethodInfo *)0x0);
    fVar9 = (__this->fields)._elapsed_5__2;
    fVar7 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    bVar4 = true;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
    (__this->fields).__1__state = 1;
    (__this->fields)._elapsed_5__2 = fVar9 + fVar7;
  }
  return bVar4;
}



// ===== TargetPanel.<MovePanel>d__22$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5ABF8 (file offset 0xE56BF8)
// il2cpp signature: Il2CppObject* TargetPanel__MovePanel_d__22__System_Collections_Generic_IEnumerator_System_Object__get_Current (TargetPanel__MovePanel_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<MovePanel>d__22__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TargetPanel__MovePanel_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<MovePanel>d__22$$System.Collections.IEnumerator.Reset  @ VA 0xE5AC00 (file offset 0xE56C00)
// il2cpp signature: void TargetPanel__MovePanel_d__22__System_Collections_IEnumerator_Reset (TargetPanel__MovePanel_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<MovePanel>d__22__System_Collections_IEnumerator_Reset
               (TargetPanel__MovePanel_d__22_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TargetPanel_<MovePanel>d__22_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TargetPanel.<MovePanel>d__22$$System.Collections.IEnumerator.get_Current  @ VA 0xE5AC38 (file offset 0xE56C38)
// il2cpp signature: Il2CppObject* TargetPanel__MovePanel_d__22__System_Collections_IEnumerator_get_Current (TargetPanel__MovePanel_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<MovePanel>d__22__System_Collections_IEnumerator_get_Current
          (TargetPanel__MovePanel_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$System.IDisposable.Dispose  @ VA 0xE5AC40 (file offset 0xE56C40)
// il2cpp signature: void TargetPanel__ShowChangeTarget_d__21__System_IDisposable_Dispose (TargetPanel__ShowChangeTarget_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowChangeTarget>d__21__System_IDisposable_Dispose
               (TargetPanel__ShowChangeTarget_d__21_o *__this,MethodInfo *method)

{
  return;
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$MoveNext  @ VA 0xE5AC44 (file offset 0xE56C44)
// il2cpp signature: bool TargetPanel__ShowChangeTarget_d__21__MoveNext (TargetPanel__ShowChangeTarget_d__21_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetPanel_<ShowChangeTarget>d__21__MoveNext
               (TargetPanel__ShowChangeTarget_d__21_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  UnityEngine_UI_Toggle_o *pUVar3;
  Il2CppObject *pIVar4;
  System_String_o *pSVar5;
  System_Collections_IEnumerator_o *pSVar6;
  UnityEngine_WaitForSeconds_o *pUVar7;
  UnityEngine_GameObject_o *pUVar8;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *in_x4;
  TargetPanel_o *__this_00;
  UnityEngine_UI_Text_o *pUVar9;
  EventManager_o *__this_01;
  Il2CppClass *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  int32_t iStack_44;
  
  if ((bRam000000000205a30e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8739);
    bRam000000000205a30e = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 < 3) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      if (__this_00 != (TargetPanel_o *)0x0) {
        pUVar8 = (__this_00->fields).coinPanel;
        (__this_00->fields)._panelIsMoving = true;
        if (pUVar8 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar8,false,(MethodInfo *)0x0);
          pSVar6 = TargetPanel__MovePanel(__this_00,method_01);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this_00,pSVar6,(MethodInfo *)0x0);
          pUVar7 = (UnityEngine_WaitForSeconds_o *)
                   il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
          UnityEngine_WaitForSeconds___ctor(pUVar7,1.25,(MethodInfo *)0x0);
          (__this->fields).__2__current = (Il2CppObject *)pUVar7;
          (__this->fields).__1__state = 1;
          return true;
        }
      }
    }
    else if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((__this_00 != (TargetPanel_o *)0x0) &&
         (pUVar3 = (__this_00->fields).toggle, pUVar3 != (UnityEngine_UI_Toggle_o *)0x0)) {
        UnityEngine_UI_Toggle__set_isOn(pUVar3,true,(MethodInfo *)0x0);
        pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar4 != (Il2CppObject *)0x0) {
          __this_02 = pIVar4[5].klass;
          pUVar8 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
          if (__this_02 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_8739,pUVar8,false,in_x4);
            pUVar7 = (UnityEngine_WaitForSeconds_o *)
                     il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
            UnityEngine_WaitForSeconds___ctor(pUVar7,1.0,(MethodInfo *)0x0);
            iVar2 = 2;
            (__this->fields).__2__current = (Il2CppObject *)pUVar7;
            goto LAB_00e5b0f4;
          }
        }
      }
    }
    else {
      if (iVar1 != 2) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (__this_00 != (TargetPanel_o *)0x0) {
        if (0 < (__this_00->fields)._coinsForTarget) {
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (__this_01 == (EventManager_o *)0x0))
          goto LAB_00e5b118;
          iStack_44 = (__this_00->fields)._coinsForTarget;
          eventParam.monitor = _Method_EventManager_SendEvent<int>__;
          eventParam.klass =
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffbc;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80),
                     eventParam,(MethodInfo_F25B98 *)in_x4);
        }
        pUVar7 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar7,0.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar7;
        iVar2 = 3;
        goto LAB_00e5b0f4;
      }
    }
  }
  else if (iVar1 < 5) {
    if (iVar1 == 3) {
      (__this->fields).__1__state = -1;
      if (__this_00 != (TargetPanel_o *)0x0) {
        pSVar6 = TargetPanel__FadeTarget(__this_00,method);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this_00,pSVar6,(MethodInfo *)0x0);
        pUVar7 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar7,0.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar7;
        iVar2 = 4;
LAB_00e5b0f4:
        (__this->fields).__1__state = iVar2;
        return true;
      }
    }
    else {
      if (iVar1 != 4) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if ((__this_00 != (TargetPanel_o *)0x0) &&
         (pUVar3 = (__this_00->fields).toggle, pUVar3 != (UnityEngine_UI_Toggle_o *)0x0)) {
        method_02 = (MethodInfo *)0x0;
        UnityEngine_UI_Toggle__set_isOn(pUVar3,false,(MethodInfo *)0x0);
        pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar4 != (Il2CppObject *)0x0) && (pIVar4[8].klass != (Il2CppClass *)0x0)) {
          pSVar5 = TargetManager__GetNextTarget
                             ((TargetManager_o *)pIVar4[8].klass,(MethodInfo *)0x0);
          pUVar9 = (__this_00->fields).targetText;
          if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edf848);
          }
          if (cRam000000000205a0cf == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
            cRam000000000205a0cf = '\x01';
          }
          if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if ((**(long **)&_DAT_01edf848[7].fields != 0) &&
             (pSVar5 = MessageManager__GetMessageByPhraseName(_DAT_01edf848,pSVar5,method_02),
             pUVar9 != (UnityEngine_UI_Text_o *)0x0)) {
            (*(pUVar9->klass->vtable)._75_set_text.methodPtr)
                      (pUVar9,pSVar5,(pUVar9->klass->vtable)._75_set_text.method);
            pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar4 != (Il2CppObject *)0x0) && (pIVar4[8].klass != (Il2CppClass *)0x0)) {
              iVar2 = TargetManager__GetCoinsForTarget
                                ((TargetManager_o *)pIVar4[8].klass,(MethodInfo *)0x0);
              (__this_00->fields)._coinsForTarget = iVar2;
              pSVar6 = TargetPanel__FadeOutTarget(__this_00,method_00);
              UnityEngine_MonoBehaviour__StartCoroutine
                        ((UnityEngine_MonoBehaviour_o *)__this_00,pSVar6,(MethodInfo *)0x0);
              pUVar7 = (UnityEngine_WaitForSeconds_o *)
                       il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
              UnityEngine_WaitForSeconds___ctor(pUVar7,7.5,(MethodInfo *)0x0);
              (__this->fields).__2__current = (Il2CppObject *)pUVar7;
              iVar2 = 5;
              goto LAB_00e5b0f4;
            }
          }
        }
      }
    }
  }
  else if (iVar1 == 5) {
    (__this->fields).__1__state = -1;
    if (__this_00 != (TargetPanel_o *)0x0) {
      pSVar6 = TargetPanel__MovePanel(__this_00,method);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_00,pSVar6,(MethodInfo *)0x0);
      pUVar7 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar7,1.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar7;
      iVar2 = 6;
      goto LAB_00e5b0f4;
    }
  }
  else {
    if (iVar1 != 6) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((__this_00 != (TargetPanel_o *)0x0) &&
       (pUVar8 = (__this_00->fields).coinPanel, pUVar8 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar8,true,(MethodInfo *)0x0);
      (__this_00->fields)._panelIsMoving = false;
      return false;
    }
  }
LAB_00e5b118:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5B11C (file offset 0xE5711C)
// il2cpp signature: Il2CppObject* TargetPanel__ShowChangeTarget_d__21__System_Collections_Generic_IEnumerator_System_Object__get_Current (TargetPanel__ShowChangeTarget_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<ShowChangeTarget>d__21__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TargetPanel__ShowChangeTarget_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$System.Collections.IEnumerator.Reset  @ VA 0xE5B124 (file offset 0xE57124)
// il2cpp signature: void TargetPanel__ShowChangeTarget_d__21__System_Collections_IEnumerator_Reset (TargetPanel__ShowChangeTarget_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowChangeTarget>d__21__System_Collections_IEnumerator_Reset
               (TargetPanel__ShowChangeTarget_d__21_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TargetPanel_<ShowChangeTarget>d__21_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TargetPanel.<ShowChangeTarget>d__21$$System.Collections.IEnumerator.get_Current  @ VA 0xE5B15C (file offset 0xE5715C)
// il2cpp signature: Il2CppObject* TargetPanel__ShowChangeTarget_d__21__System_Collections_IEnumerator_get_Current (TargetPanel__ShowChangeTarget_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<ShowChangeTarget>d__21__System_Collections_IEnumerator_get_Current
          (TargetPanel__ShowChangeTarget_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$System.IDisposable.Dispose  @ VA 0xE5B164 (file offset 0xE57164)
// il2cpp signature: void TargetPanel__ShowCurrentTarget_d__20__System_IDisposable_Dispose (TargetPanel__ShowCurrentTarget_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowCurrentTarget>d__20__System_IDisposable_Dispose
               (TargetPanel__ShowCurrentTarget_d__20_o *__this,MethodInfo *method)

{
  return;
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$MoveNext  @ VA 0xE5B168 (file offset 0xE57168)
// il2cpp signature: bool TargetPanel__ShowCurrentTarget_d__20__MoveNext (TargetPanel__ShowCurrentTarget_d__20_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetPanel_<ShowCurrentTarget>d__20__MoveNext
               (TargetPanel__ShowCurrentTarget_d__20_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo_1053344 *method_00;
  bool bVar2;
  int32_t iVar3;
  UnityEngine_GameObject_o *pUVar4;
  UnityEngine_UI_Toggle_o *__this_00;
  TargetPanel_o *__this_01;
  System_String_o *pSVar5;
  Il2CppObject *pIVar6;
  System_Collections_IEnumerator_o *pSVar7;
  UnityEngine_WaitForSeconds_o *pUVar8;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  MethodInfo *method_02;
  TargetPanel_o *__this_02;
  UnityEngine_UI_Text_o *pUVar9;
  
  if ((bRam000000000205a30f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a30f = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if ((__this_02 == (TargetPanel_o *)0x0) ||
       (pUVar4 = (__this_02->fields).coinPanel, pUVar4 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e5b33c;
    UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
    bVar2 = false;
    (__this_02->fields)._panelIsMoving = false;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_02 == (TargetPanel_o *)0x0) goto LAB_00e5b33c;
    pSVar7 = TargetPanel__MovePanel(__this_02,method);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_02,pSVar7,(MethodInfo *)0x0);
    pUVar8 = (UnityEngine_WaitForSeconds_o *)
             il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(pUVar8,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)pUVar8;
    bVar2 = true;
    (__this->fields).__1__state = 2;
  }
  else {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      if (__this_02 != (TargetPanel_o *)0x0) {
        pUVar4 = (__this_02->fields).coinPanel;
        (__this_02->fields)._panelIsMoving = true;
        if (pUVar4 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
          __this_00 = (__this_02->fields).toggle;
          if (__this_00 != (UnityEngine_UI_Toggle_o *)0x0) {
            UnityEngine_UI_Toggle__set_isOn(__this_00,false,(MethodInfo *)0x0);
            pUVar9 = (__this_02->fields).targetText;
            pSVar5 = TargetPanel__GetNextTarget(__this_01,method_01);
            if (pUVar9 != (UnityEngine_UI_Text_o *)0x0) {
              (*(pUVar9->klass->vtable)._75_set_text.methodPtr)
                        (pUVar9,pSVar5,(pUVar9->klass->vtable)._75_set_text.method);
              pIVar6 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if ((pIVar6 != (Il2CppObject *)0x0) && (pIVar6[8].klass != (Il2CppClass *)0x0)) {
                iVar3 = TargetManager__GetCoinsForTarget
                                  ((TargetManager_o *)pIVar6[8].klass,(MethodInfo *)0x0);
                method_00 = _Method_Singleton<GameManager>_get_Instance__;
                (__this_02->fields)._coinsForTarget = iVar3;
                pIVar6 = Singleton<object>__get_Instance(method_00);
                if ((pIVar6 != (Il2CppObject *)0x0) && (pIVar6[8].klass != (Il2CppClass *)0x0)) {
                  *(undefined1 *)&((pIVar6[8].klass)->_1).this_arg.data = 0;
                  pSVar7 = TargetPanel__MovePanel(__this_02,method_02);
                  UnityEngine_MonoBehaviour__StartCoroutine
                            ((UnityEngine_MonoBehaviour_o *)__this_02,pSVar7,(MethodInfo *)0x0);
                  pUVar8 = (UnityEngine_WaitForSeconds_o *)
                           il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
                  UnityEngine_WaitForSeconds___ctor(pUVar8,5.0,(MethodInfo *)0x0);
                  (__this->fields).__2__current = (Il2CppObject *)pUVar8;
                  (__this->fields).__1__state = 1;
                  return true;
                }
              }
            }
          }
        }
      }
LAB_00e5b33c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = false;
  }
  return bVar2;
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5B340 (file offset 0xE57340)
// il2cpp signature: Il2CppObject* TargetPanel__ShowCurrentTarget_d__20__System_Collections_Generic_IEnumerator_System_Object__get_Current (TargetPanel__ShowCurrentTarget_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<ShowCurrentTarget>d__20__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TargetPanel__ShowCurrentTarget_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$System.Collections.IEnumerator.Reset  @ VA 0xE5B348 (file offset 0xE57348)
// il2cpp signature: void TargetPanel__ShowCurrentTarget_d__20__System_Collections_IEnumerator_Reset (TargetPanel__ShowCurrentTarget_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetPanel_<ShowCurrentTarget>d__20__System_Collections_IEnumerator_Reset
               (TargetPanel__ShowCurrentTarget_d__20_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TargetPanel_<ShowCurrentTarget>d__20_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TargetPanel.<ShowCurrentTarget>d__20$$System.Collections.IEnumerator.get_Current  @ VA 0xE5B380 (file offset 0xE57380)
// il2cpp signature: Il2CppObject* TargetPanel__ShowCurrentTarget_d__20__System_Collections_IEnumerator_get_Current (TargetPanel__ShowCurrentTarget_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TargetPanel_<ShowCurrentTarget>d__20__System_Collections_IEnumerator_get_Current
          (TargetPanel__ShowCurrentTarget_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


