// Ghidra 11.4.2 decompilation of IL2CPP class ButtonController from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ButtonController$$get_IsAttack  @ VA 0xE4AC3C (file offset 0xE46C3C)
// il2cpp signature: bool ButtonController__get_IsAttack (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ButtonController__get_IsAttack(ButtonController_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  AttackButton_o *pAVar2;
  
  if ((bRam000000000205a291 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a291 = 1;
    method = extraout_x1;
  }
  pAVar2 = (__this->fields)._attackButton;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pAVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    return false;
  }
  pAVar2 = (__this->fields)._attackButton;
  if ((pAVar2 != (AttackButton_o *)0x0) &&
     (__this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)pAVar2,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$Start  @ VA 0xE4ACD0 (file offset 0xE46CD0)
// il2cpp signature: void ButtonController__Start (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__Start(ButtonController_o *__this,MethodInfo *method)

{
  HandButton_o *__this_00;
  UnityEngine_GameObject_o *pUVar1;
  HideButton_o *__this_01;
  ChangeLevelButton_o *__this_02;
  SaveButton_o *__this_03;
  AttackButton_o *__this_04;
  CancelAttackButton_o *__this_05;
  HintButton_o *pHStack_58;
  
  if ((bRam000000000205a292 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<AttackButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<CancelAttackButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<ChangeLevelButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<HandButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<HideButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<HintButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<SaveButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<SitDownButton>__);
    bRam000000000205a292 = 1;
  }
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._handButton = (HandButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._hideButton = (HideButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._changeLevelButton = (ChangeLevelButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._sitdownButton = (SitDownButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._saveButton = (SaveButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._hintButton = pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  (__this->fields)._attackButton = (AttackButton_o *)pHStack_58;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&pHStack_58);
  __this_00 = (__this->fields)._handButton;
  (__this->fields)._cancelAttackButton = (CancelAttackButton_o *)pHStack_58;
  if (__this_00 != (HandButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4af3c;
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  __this_01 = (__this->fields)._hideButton;
  if (__this_01 != (HideButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4af3c;
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  __this_02 = (__this->fields)._changeLevelButton;
  if (__this_02 != (ChangeLevelButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4af3c;
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  __this_03 = (__this->fields)._saveButton;
  if (__this_03 != (SaveButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4af3c;
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  __this_04 = (__this->fields)._attackButton;
  if (__this_04 != (AttackButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_04,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4af3c;
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  __this_05 = (__this->fields)._cancelAttackButton;
  if (__this_05 != (CancelAttackButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_05,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e4af3c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
  }
  return;
}



// ===== ButtonController$$OnApplicationQuit  @ VA 0xE4AF40 (file offset 0xE46F40)
// il2cpp signature: void ButtonController__OnApplicationQuit (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OnApplicationQuit(ButtonController_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== ButtonController$$OnEnable  @ VA 0xE4AF4C (file offset 0xE46F4C)
// il2cpp signature: void ButtonController__OnEnable (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OnEnable(ButtonController_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a293 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d30);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OffVisiblePressKeyApply__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OnShowHint__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OnVisiblePressKeyApply__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetLockAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ButtonController_SetVisibleChangeLevelButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleHandButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleHideButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleSaveButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_UpdateHintButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_UpdateSitdownButton__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<InteractWithInventoryItem>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2569);
    bRam000000000205a293 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2569,(MethodInfo *)0x0);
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
    pSVar5 = *(System_String_o **)(lVar3 + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar3 != 0) {
        pSVar5 = *(System_String_o **)(lVar3 + 0x18);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar3 != 0) {
            pSVar5 = *(System_String_o **)(lVar3 + 0x30);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StartListening<__Il2CppFullySharedGenericType>
                        (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
              if (lVar3 != 0) {
                pSVar5 = *(System_String_o **)(lVar3 + 0x38);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                System_Action<__Il2CppFullySharedGenericType>___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                            (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                  if (lVar3 != 0) {
                    pSVar5 = *(System_String_o **)(lVar3 + 0x40);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StartListening<__Il2CppFullySharedGenericType>
                                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                      if (lVar3 != 0) {
                        pSVar5 = *(System_String_o **)(lVar3 + 0x50);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StartListening<__Il2CppFullySharedGenericType>
                                    (pEVar4,pSVar5,pSVar1,
                                     _Method_EventManager_StartListening<bool>__);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                          if (lVar3 != 0) {
                            pSVar5 = *(System_String_o **)(lVar3 + 0x58);
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                              if (lVar3 != 0) {
                                pSVar5 = *(System_String_o **)(lVar3 + 200);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StartListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0xd8);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_o *)
                                             il2cpp_codegen_object_new(_DAT_01edb680);
                                    System_Action___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StartListening
                                                (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                      if (lVar3 != 0) {
                                        pSVar5 = *(System_String_o **)(lVar3 + 0x50);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar1 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d30);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                    (pEVar4,pSVar5,pSVar1,
                                                                                                          
                                                  _Method_EventManager_StartListening<InteractWithInventoryItem>__
                                                  );
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0x58);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StartListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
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
                          }
                        }
                      }
                    }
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
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$OnDisable  @ VA 0xE4B6E4 (file offset 0xE476E4)
// il2cpp signature: void ButtonController__OnDisable (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OnDisable(ButtonController_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a294 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d30);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OffVisiblePressKeyApply__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OnShowHint__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_OnVisiblePressKeyApply__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetLockAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ButtonController_SetVisibleChangeLevelButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleHandButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleHideButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_SetVisibleSaveButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_UpdateHintButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ButtonController_UpdateSitdownButton__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<InteractWithInventoryItem>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2568);
    bRam000000000205a294 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2568,(MethodInfo *)0x0);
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
    pSVar5 = *(System_String_o **)(lVar3 + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar3 != 0) {
        pSVar5 = *(System_String_o **)(lVar3 + 0x18);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar3 != 0) {
            pSVar5 = *(System_String_o **)(lVar3 + 0x30);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StopListening<__Il2CppFullySharedGenericType>
                        (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
              if (lVar3 != 0) {
                pSVar5 = *(System_String_o **)(lVar3 + 0x38);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                System_Action<__Il2CppFullySharedGenericType>___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                            (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                  if (lVar3 != 0) {
                    pSVar5 = *(System_String_o **)(lVar3 + 0x40);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StopListening<__Il2CppFullySharedGenericType>
                                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                      if (lVar3 != 0) {
                        pSVar5 = *(System_String_o **)(lVar3 + 0x50);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StopListening<__Il2CppFullySharedGenericType>
                                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__
                                    );
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                          if (lVar3 != 0) {
                            pSVar5 = *(System_String_o **)(lVar3 + 0x58);
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                              if (lVar3 != 0) {
                                pSVar5 = *(System_String_o **)(lVar3 + 200);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StopListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0xd8);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_o *)
                                             il2cpp_codegen_object_new(_DAT_01edb680);
                                    System_Action___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StopListening
                                                (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                      if (lVar3 != 0) {
                                        pSVar5 = *(System_String_o **)(lVar3 + 0x50);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar1 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d30);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                    (pEVar4,pSVar5,pSVar1,
                                                                                                          
                                                  _Method_EventManager_StopListening<InteractWithInventoryItem>__
                                                  );
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0x58);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StopListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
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
                          }
                        }
                      }
                    }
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
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$SetVisibleHandButton  @ VA 0xE4BE9C (file offset 0xE47E9C)
// il2cpp signature: void ButtonController__SetVisibleHandButton (ButtonController_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleHandButton
               (ButtonController_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  HandButton_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *extraout_x1;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  __this_00 = (__this->fields)._handButton;
  if (__this_00 != (HandButton_o *)0x0) {
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (isActive) {
      bVar1 = ButtonController__get_IsAttack(__this,method_01);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_01,bVar1,(MethodInfo *)0x0);
    method_00 = extraout_x1;
  }
  ButtonController__SetVisibleCircle(__this,method_00);
  return;
}



// ===== ButtonController$$SetVisibleCircle  @ VA 0xE4BF00 (file offset 0xE47F00)
// il2cpp signature: void ButtonController__SetVisibleCircle (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleCircle(ButtonController_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  MethodInfo *extraout_x1;
  MethodInfo_F25B98 *in_x4;
  long lVar3;
  EventManager_o *__this_00;
  HandButton_o *pHVar4;
  HideButton_o *pHVar5;
  ChangeLevelButton_o *pCVar6;
  SaveButton_o *pSVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a297 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a297 = 1;
    method = extraout_x1;
  }
  bVar1 = ButtonController__get_IsAttack(__this,method);
  if (bVar1) {
    bVar1 = false;
  }
  else {
    pHVar4 = (__this->fields)._handButton;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pHVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    if (bVar1) {
      pHVar4 = (__this->fields)._handButton;
      if ((pHVar4 == (HandButton_o *)0x0) ||
         (pUVar2 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pHVar4,(MethodInfo *)0x0),
         pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e4c158;
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
      if (!bVar1) goto LAB_00e4bfb8;
LAB_00e4c090:
      bVar1 = true;
    }
    else {
LAB_00e4bfb8:
      pHVar5 = (__this->fields)._hideButton;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)pHVar5,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar1) {
        pHVar5 = (__this->fields)._hideButton;
        if ((pHVar5 == (HideButton_o *)0x0) ||
           (pUVar2 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)pHVar5,(MethodInfo *)0x0),
           pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e4c158;
        bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
        if (bVar1) goto LAB_00e4c090;
      }
      pCVar6 = (__this->fields)._changeLevelButton;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)pCVar6,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar1) {
        pCVar6 = (__this->fields)._changeLevelButton;
        if ((pCVar6 == (ChangeLevelButton_o *)0x0) ||
           (pUVar2 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)pCVar6,(MethodInfo *)0x0),
           pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e4c158;
        bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
        if (bVar1) goto LAB_00e4c090;
      }
      pSVar7 = (__this->fields)._saveButton;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)pSVar7,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar1) {
        pSVar7 = (__this->fields)._saveButton;
        if ((pSVar7 == (SaveButton_o *)0x0) ||
           (pUVar2 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)pSVar7,(MethodInfo *)0x0),
           pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e4c158;
        bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
        if (bVar1) goto LAB_00e4c090;
      }
      bVar1 = (__this->fields)._visibleApply != false;
    }
  }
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar3 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
    uStack_24 = bVar1;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(lVar3 + 0x100),eventParam,in_x4);
    return;
  }
LAB_00e4c158:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$SetVisibleHideButton  @ VA 0xE4C15C (file offset 0xE4815C)
// il2cpp signature: void ButtonController__SetVisibleHideButton (ButtonController_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleHideButton
               (ButtonController_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  HideButton_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *extraout_x1;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  __this_00 = (__this->fields)._hideButton;
  if (__this_00 != (HideButton_o *)0x0) {
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (isActive) {
      bVar1 = ButtonController__get_IsAttack(__this,method_01);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_01,bVar1,(MethodInfo *)0x0);
    method_00 = extraout_x1;
  }
  ButtonController__SetVisibleCircle(__this,method_00);
  return;
}



// ===== ButtonController$$SetVisibleChangeLevelButton  @ VA 0xE4C1C0 (file offset 0xE481C0)
// il2cpp signature: void ButtonController__SetVisibleChangeLevelButton (ButtonController_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleChangeLevelButton
               (ButtonController_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  ChangeLevelButton_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *extraout_x1;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  __this_00 = (__this->fields)._changeLevelButton;
  if (__this_00 != (ChangeLevelButton_o *)0x0) {
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (isActive) {
      bVar1 = ButtonController__get_IsAttack(__this,method_01);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_01,bVar1,(MethodInfo *)0x0);
    method_00 = extraout_x1;
  }
  ButtonController__SetVisibleCircle(__this,method_00);
  return;
}



// ===== ButtonController$$SetVisibleSaveButton  @ VA 0xE4C224 (file offset 0xE48224)
// il2cpp signature: void ButtonController__SetVisibleSaveButton (ButtonController_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleSaveButton
               (ButtonController_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  SaveButton_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *extraout_x1;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  __this_00 = (__this->fields)._saveButton;
  if (__this_00 != (SaveButton_o *)0x0) {
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (isActive) {
      bVar1 = ButtonController__get_IsAttack(__this,method_01);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_01,bVar1,(MethodInfo *)0x0);
    method_00 = extraout_x1;
  }
  ButtonController__SetVisibleCircle(__this,method_00);
  return;
}



// ===== ButtonController$$SetVisibleAttackButton  @ VA 0xE4C288 (file offset 0xE48288)
// il2cpp signature: void ButtonController__SetVisibleAttackButton (ButtonController_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetVisibleAttackButton
               (ButtonController_o *__this,bool isActive,MethodInfo *method)

{
  AttackButton_o *__this_00;
  UnityEngine_GameObject_o *pUVar1;
  CancelAttackButton_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  __this_00 = (__this->fields)._attackButton;
  if (__this_00 != (AttackButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e4c2e8;
    UnityEngine_GameObject__SetActive(pUVar1,isActive,(MethodInfo *)0x0);
    method_00 = extraout_x1;
  }
  __this_01 = (__this->fields)._cancelAttackButton;
  if (__this_01 != (CancelAttackButton_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e4c2e8:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar1,isActive,(MethodInfo *)0x0);
    method_00 = extraout_x1_00;
  }
  ButtonController__SetVisibleCircle(__this,method_00);
  return;
}



// ===== ButtonController$$SetLockAttackButton  @ VA 0xE4C2EC (file offset 0xE482EC)
// il2cpp signature: void ButtonController__SetLockAttackButton (ButtonController_o* __this, bool isLock, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__SetLockAttackButton
               (ButtonController_o *__this,bool isLock,MethodInfo *method)

{
  AttackButton_o *__this_00;
  CancelAttackButton_o *__this_01;
  UnityEngine_UI_Selectable_o *pUStack_28;
  
  if ((bRam000000000205a295 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    bRam000000000205a295 = 1;
  }
  __this_00 = (__this->fields)._attackButton;
  if (__this_00 != (AttackButton_o *)0x0) {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this_00,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    if (pUStack_28 != (UnityEngine_UI_Selectable_o *)0x0) {
      UnityEngine_UI_Selectable__set_interactable(pUStack_28,!isLock,(MethodInfo *)0x0);
      __this_01 = (__this->fields)._cancelAttackButton;
      if (__this_01 != (CancelAttackButton_o *)0x0) {
        UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)__this_01,
                   (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
        if (pUStack_28 != (UnityEngine_UI_Selectable_o *)0x0) {
          UnityEngine_UI_Selectable__set_interactable(pUStack_28,!isLock,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$UpdateSitdownButton  @ VA 0xE4C390 (file offset 0xE48390)
// il2cpp signature: void ButtonController__UpdateSitdownButton (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__UpdateSitdownButton(ButtonController_o *__this,MethodInfo *method)

{
  SitDownButton_o *__this_00;
  
  __this_00 = (__this->fields)._sitdownButton;
  if (__this_00 != (SitDownButton_o *)0x0) {
    SitDownButton__SetDirectionButton(__this_00,method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$OnShowHint  @ VA 0xE4C480 (file offset 0xE48480)
// il2cpp signature: void ButtonController__OnShowHint (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OnShowHint(ButtonController_o *__this,MethodInfo *method)

{
  HintButton_o *__this_00;
  
  __this_00 = (__this->fields)._hintButton;
  if (__this_00 != (HintButton_o *)0x0) {
    HintButton__DisableHint(__this_00,method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$UpdateHintButton  @ VA 0xE4C584 (file offset 0xE48584)
// il2cpp signature: void ButtonController__UpdateHintButton (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__UpdateHintButton(ButtonController_o *__this,MethodInfo *method)

{
  HintButton_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  long lVar1;
  
  if ((bRam000000000205a296 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a296 = 1;
  }
  __this_00 = (__this->fields)._hintButton;
  if (__this_00 == (HintButton_o *)0x0) {
    return;
  }
  __this_01 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538);
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
      (lVar1 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar1 != 0)) &&
     (__this_01 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(__this_01,*(char *)(lVar1 + 0x27) == '\0',(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ButtonController$$OnVisiblePressKeyApply  @ VA 0xE4C65C (file offset 0xE4865C)
// il2cpp signature: void ButtonController__OnVisiblePressKeyApply (ButtonController_o* __this, InteractWithInventoryItem_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OnVisiblePressKeyApply
               (ButtonController_o *__this,InteractWithInventoryItem_o *item,MethodInfo *method)

{
  (__this->fields)._visibleApply = true;
  return;
}



// ===== ButtonController$$OffVisiblePressKeyApply  @ VA 0xE4C668 (file offset 0xE48668)
// il2cpp signature: void ButtonController__OffVisiblePressKeyApply (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController__OffVisiblePressKeyApply(ButtonController_o *__this,MethodInfo *method)

{
  (__this->fields)._visibleApply = false;
  return;
}



// ===== ButtonController$$.ctor  @ VA 0xE4C670 (file offset 0xE48670)
// il2cpp signature: void ButtonController___ctor (ButtonController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ButtonController___ctor(ButtonController_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


