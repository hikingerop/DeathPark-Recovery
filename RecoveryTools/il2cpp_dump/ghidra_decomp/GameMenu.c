// Ghidra 11.4.2 decompilation of IL2CPP class GameMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GameMenu$$OnApplicationQuit  @ VA 0xE7953C (file offset 0xE7553C)
// il2cpp signature: void GameMenu__OnApplicationQuit (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnApplicationQuit(GameMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== GameMenu$$OnEnable  @ VA 0xE79548 (file offset 0xE75548)
// il2cpp signature: void GameMenu__OnEnable (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnEnable(GameMenu_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a45c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ca8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<FinalType>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<LoadingEventParams>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnBlackScreen__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnGameOver__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnHint__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnLoading__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnPause__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnSaveGame__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowFollowUs__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowNoInternet__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowRateUs__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowSpecialOrder__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnVictory__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4769);
    bRam000000000205a45c = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4769,(MethodInfo *)0x0);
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
    pSVar5 = *(System_String_o **)(lVar3 + 0x80);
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
        pSVar5 = *(System_String_o **)(lVar3 + 0x88);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d58);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<LoadingEventParams>__)
          ;
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar3 != 0) {
            pSVar5 = *(System_String_o **)(lVar3 + 0x90);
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
                pSVar5 = *(System_String_o **)(lVar3 + 0x98);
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
                    pSVar5 = *(System_String_o **)(lVar3 + 0xa0);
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
                        pSVar5 = *(System_String_o **)(lVar3 + 0xa8);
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
                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                          if (lVar3 != 0) {
                            pSVar5 = *(System_String_o **)(lVar3 + 0x80);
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
                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                              if (lVar3 != 0) {
                                pSVar5 = *(System_String_o **)(lVar3 + 0x88);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar1 = (System_Action_T__o *)
                                         il2cpp_codegen_object_new(_DAT_01ed5ca8);
                                System_Action<__Il2CppFullySharedGenericType>___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                            (pEVar4,pSVar5,pSVar1,
                                             _Method_EventManager_StartListening<FinalType>__);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0xb0);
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
                                        pSVar5 = *(System_String_o **)(lVar3 + 0x48);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar1 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d38);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                    (pEVar4,pSVar5,pSVar1,
                                                                                                          
                                                  _Method_EventManager_StartListening<InventoryCell>__
                                                  );
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0x110);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StartListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8)
                                              ;
                                              if (lVar3 != 0) {
                                                pSVar5 = *(System_String_o **)(lVar3 + 0x118);
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_o *)
                                                         il2cpp_codegen_object_new(_DAT_01edb680);
                                                System_Action___ctor();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StartListening
                                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0)
                                                  ;
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x120);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StartListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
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
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnDisable  @ VA 0xE79E58 (file offset 0xE75E58)
// il2cpp signature: void GameMenu__OnDisable (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnDisable(GameMenu_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a45d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ca8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<FinalType>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<LoadingEventParams>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnBlackScreen__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnGameOver__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnHint__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnLoading__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnPause__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnSaveGame__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowFollowUs__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowNoInternet__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowRateUs__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnShowSpecialOrder__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameMenu_OnVictory__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4768);
    bRam000000000205a45d = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4768,(MethodInfo *)0x0);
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
    pSVar5 = *(System_String_o **)(lVar3 + 0x80);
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
        pSVar5 = *(System_String_o **)(lVar3 + 0x88);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d58);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<LoadingEventParams>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar3 != 0) {
            pSVar5 = *(System_String_o **)(lVar3 + 0x90);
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
                pSVar5 = *(System_String_o **)(lVar3 + 0x98);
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
                    pSVar5 = *(System_String_o **)(lVar3 + 0xa0);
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
                        pSVar5 = *(System_String_o **)(lVar3 + 0xa8);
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
                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                          if (lVar3 != 0) {
                            pSVar5 = *(System_String_o **)(lVar3 + 0x80);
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
                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                              if (lVar3 != 0) {
                                pSVar5 = *(System_String_o **)(lVar3 + 0x88);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar1 = (System_Action_T__o *)
                                         il2cpp_codegen_object_new(_DAT_01ed5ca8);
                                System_Action<__Il2CppFullySharedGenericType>___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                            (pEVar4,pSVar5,pSVar1,
                                             _Method_EventManager_StopListening<FinalType>__);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0xb0);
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
                                        pSVar5 = *(System_String_o **)(lVar3 + 0x48);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar1 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d38);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                    (pEVar4,pSVar5,pSVar1,
                                                                                                          
                                                  _Method_EventManager_StopListening<InventoryCell>__
                                                  );
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0x110);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StopListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8)
                                              ;
                                              if (lVar3 != 0) {
                                                pSVar5 = *(System_String_o **)(lVar3 + 0x118);
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_o *)
                                                         il2cpp_codegen_object_new(_DAT_01edb680);
                                                System_Action___ctor();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StopListening
                                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0)
                                                  ;
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x120);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StopListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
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
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnBlackScreen  @ VA 0xE7A79C (file offset 0xE7679C)
// il2cpp signature: void GameMenu__OnBlackScreen (GameMenu_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnBlackScreen(GameMenu_o *__this,bool isActive,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).BlackScreen;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,isActive,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnLoading  @ VA 0xE7A7B8 (file offset 0xE767B8)
// il2cpp signature: void GameMenu__OnLoading (GameMenu_o* __this, LoadingEventParams_o* loadingParams, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnLoading(GameMenu_o *__this,LoadingEventParams_o *loadingParams,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  MethodInfo *method_00;
  LoadingChangeLevel_o *pLStack_28;
  
  if ((bRam000000000205a45e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<LoadingChangeLevel>__);
    bRam000000000205a45e = 1;
  }
  if (loadingParams == (LoadingEventParams_o *)0x0) goto LAB_00e7a848;
  if ((loadingParams->fields).isActive != false) {
    pUVar1 = (__this->fields).Loading;
    if (pUVar1 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7a848;
    method_00 = _Method_UnityEngine_GameObject_GetComponent<LoadingChangeLevel>__;
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (pLStack_28 == (LoadingChangeLevel_o *)0x0) goto LAB_00e7a848;
    LoadingChangeLevel__SetBackground(pLStack_28,(loadingParams->fields).level,method_00);
  }
  pUVar1 = (__this->fields).Loading;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,(loadingParams->fields).isActive,(MethodInfo *)0x0);
    return;
  }
LAB_00e7a848:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnPause  @ VA 0xE7AA68 (file offset 0xE76A68)
// il2cpp signature: void GameMenu__OnPause (GameMenu_o* __this, bool isPause, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnPause(GameMenu_o *__this,bool isPause,MethodInfo *method)

{
  char cVar1;
  Il2CppObject *pIVar2;
  Player_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *pMVar3;
  long lVar4;
  EventManager_o *__this_02;
  
  if ((bRam000000000205a45f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6457);
    bRam000000000205a45f = 1;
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
  __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_02 != (EventManager_o *)0x0)) {
    pMVar3 = (MethodInfo *)0x0;
    EventManager__SendEvent
              (__this_02,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xd0),
               (MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((pIVar2[3].monitor != (void *)0x0 &&
        (lVar4 = *(long *)((long)pIVar2[3].monitor + 0x18), lVar4 != 0)))) {
      cVar1 = *(char *)(lVar4 + 0xb1);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (cVar1 == '\0') {
        if ((pIVar2 == (Il2CppObject *)0x0) ||
           ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e7ac40;
        PlayerManager__SetActive
                  ((PlayerManager_o *)pIVar2[3].monitor,(bool)((isPause ^ 0xffU) & 1),pMVar3);
      }
      else {
        if (((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[3].monitor == (void *)0x0)) ||
           (__this_00 = *(Player_o **)((long)pIVar2[3].monitor + 0x18), __this_00 == (Player_o *)0x0
           )) goto LAB_00e7ac40;
        Player__SetActiveShelter(__this_00,(bool)((isPause ^ 0xffU) & 1),(MethodInfo *)0x0);
      }
      __this_01 = (__this->fields).Pause;
      if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
        pMVar3 = (MethodInfo *)0x0;
        UnityEngine_GameObject__SetActive(__this_01,isPause,(MethodInfo *)0x0);
        GameMenu__SetTimeScale(__this,isPause,pMVar3);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (isPause) {
          if ((pIVar2 != (Il2CppObject *)0x0) &&
             ((MusicManager_o *)pIVar2[6].monitor != (MusicManager_o *)0x0)) {
            MusicManager__PlayPauseMenu
                      ((MusicManager_o *)pIVar2[6].monitor,_StringLiteral_6457,(MethodInfo *)0x0);
            return;
          }
        }
        else if ((pIVar2 != (Il2CppObject *)0x0) &&
                ((MusicManager_o *)pIVar2[6].monitor != (MusicManager_o *)0x0)) {
          MusicManager__StopPauseMenu((MusicManager_o *)pIVar2[6].monitor,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e7ac40:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$SetTimeScale  @ VA 0xE7AC44 (file offset 0xE76C44)
// il2cpp signature: void GameMenu__SetTimeScale (GameMenu_o* __this, bool isStop, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__SetTimeScale(GameMenu_o *__this,bool isStop,MethodInfo *method)

{
  GameMenu_o *extraout_x0;
  GameMenu_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  
  pUVar1 = (__this->fields)._timeScaleCoroutine;
  __this_00 = __this;
  if (pUVar1 != (UnityEngine_Coroutine_o *)0x0) {
    method = (MethodInfo *)0x0;
    UnityEngine_MonoBehaviour__StopCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pUVar1,(MethodInfo *)0x0);
    __this_00 = extraout_x0;
  }
  routine = GameMenu__TimeScale(__this_00,isStop,method);
  pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine
                     ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  (__this->fields)._timeScaleCoroutine = pUVar1;
  return;
}



// ===== GameMenu$$OnHint  @ VA 0xE7AC94 (file offset 0xE76C94)
// il2cpp signature: void GameMenu__OnHint (GameMenu_o* __this, bool isHint, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnHint(GameMenu_o *__this,bool isHint,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *pMVar2;
  long lVar3;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a460 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a460 = 1;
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
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
    pMVar2 = (MethodInfo *)0x0;
    EventManager__SendEvent
              (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xd0),
               (MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((pIVar1[3].monitor != (void *)0x0 &&
        (lVar3 = *(long *)((long)pIVar1[3].monitor + 0x18), lVar3 != 0)))) {
      if (*(char *)(lVar3 + 0xb1) == '\0') {
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar1 == (Il2CppObject *)0x0) ||
           ((PlayerManager_o *)pIVar1[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e7adec;
        PlayerManager__SetActive
                  ((PlayerManager_o *)pIVar1[3].monitor,(bool)((isHint ^ 0xffU) & 1),pMVar2);
      }
      __this_00 = (__this->fields).Hint;
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        pMVar2 = (MethodInfo *)0x0;
        UnityEngine_GameObject__SetActive(__this_00,isHint,(MethodInfo *)0x0);
        GameMenu__SetTimeScale(__this,isHint,pMVar2);
        return;
      }
    }
  }
LAB_00e7adec:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnSaveGame  @ VA 0xE7ADF0 (file offset 0xE76DF0)
// il2cpp signature: void GameMenu__OnSaveGame (GameMenu_o* __this, bool isSaveGame, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnSaveGame(GameMenu_o *__this,bool isSaveGame,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *pMVar2;
  long lVar3;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a461 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a461 = 1;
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
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
    pMVar2 = (MethodInfo *)0x0;
    EventManager__SendEvent
              (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xd0),
               (MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar1[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e7afb8;
    PlayerManager__SetActive
              ((PlayerManager_o *)pIVar1[3].monitor,(bool)((isSaveGame ^ 0xffU) & 1),pMVar2);
    if ((~isSaveGame & 1U) == 0) {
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
      if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
         (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0))
      goto LAB_00e7afb8;
      if (*(int *)(lVar3 + 0x14) == 0) {
        __this_00 = (__this->fields).ExtraSave;
        if (__this_00 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7afb8;
        isSaveGame = true;
        goto LAB_00e7af84;
      }
    }
    __this_00 = (__this->fields).SaveConfirm;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
LAB_00e7af84:
      pMVar2 = (MethodInfo *)0x0;
      UnityEngine_GameObject__SetActive(__this_00,isSaveGame,(MethodInfo *)0x0);
      GameMenu__SetTimeScale(__this,(bool)(isSaveGame & 1),pMVar2);
      return;
    }
  }
LAB_00e7afb8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnExtraLife  @ VA 0xE7AFBC (file offset 0xE76FBC)
// il2cpp signature: void GameMenu__OnExtraLife (GameMenu_o* __this, bool isExtraLife, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnExtraLife(GameMenu_o *__this,bool isExtraLife,MethodInfo *method)

{
  char cVar1;
  Il2CppObject *pIVar2;
  Player_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *method_00;
  long lVar3;
  
  if ((bRam000000000205a462 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a462 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].monitor != (void *)0x0)) &&
     (lVar3 = *(long *)((long)pIVar2[3].monitor + 0x18), lVar3 != 0)) {
    cVar1 = *(char *)(lVar3 + 0xb1);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (cVar1 == '\0') {
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e7b090;
      PlayerManager__SetActive
                ((PlayerManager_o *)pIVar2[3].monitor,(bool)((isExtraLife ^ 0xffU) & 1),method);
    }
    else {
      if (((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[3].monitor == (void *)0x0)) ||
         (__this_00 = *(Player_o **)((long)pIVar2[3].monitor + 0x18), __this_00 == (Player_o *)0x0))
      goto LAB_00e7b090;
      Player__SetActiveShelter(__this_00,(bool)((isExtraLife ^ 0xffU) & 1),(MethodInfo *)0x0);
    }
    __this_01 = (__this->fields).ExtraLife;
    if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
      method_00 = (MethodInfo *)0x0;
      UnityEngine_GameObject__SetActive(__this_01,isExtraLife,(MethodInfo *)0x0);
      GameMenu__SetTimeScale(__this,isExtraLife,method_00);
      return;
    }
  }
LAB_00e7b090:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnGameOver  @ VA 0xE7B094 (file offset 0xE77094)
// il2cpp signature: void GameMenu__OnGameOver (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnGameOver(GameMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  
  if ((bRam000000000205a463 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4775);
    bRam000000000205a463 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((MusicManager_o *)pIVar1[6].monitor != (MusicManager_o *)0x0)) {
    MusicManager__Play((MusicManager_o *)pIVar1[6].monitor,_StringLiteral_4775,false,
                       (MethodInfo *)0x0);
    __this_00 = (__this->fields).GameOver;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      UnityEngine_Analytics_Analytics__CustomEvent(_StringLiteral_4775,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnVictory  @ VA 0xE7B12C (file offset 0xE7712C)
// il2cpp signature: void GameMenu__OnVictory (GameMenu_o* __this, int32_t final, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnVictory(GameMenu_o *__this,int32_t final,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  System_String_o *pSVar2;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  System_Enum_o SStack_48;
  int32_t iStack_38;
  
  if ((bRam000000000205a464 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd808);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10519);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4767);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14995);
    bRam000000000205a464 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((MusicManager_o *)pIVar1[6].monitor != (MusicManager_o *)0x0)) {
    MusicManager__Play((MusicManager_o *)pIVar1[6].monitor,_StringLiteral_10519,false,
                       (MethodInfo *)0x0);
    if (final == 0) {
      __this_00 = (__this->fields).WinGood;
    }
    else {
      __this_00 = (__this->fields).WinBad;
    }
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                  il2cpp_codegen_object_new(_DAT_01ed6b68);
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                (__this_01,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
      SStack_48.klass = _DAT_01edd808;
      SStack_48.monitor = (void *)0xffffffffffffffff;
      iStack_38 = final;
      pSVar2 = System_Enum__ToString(&SStack_48,(MethodInfo *)0x0);
      if (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
        key.monitor = pSVar2;
        key.klass = _StringLiteral_14995;
        value.monitor = in_x4;
        value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  (__this_01,key,value,in_x5);
        UnityEngine_Analytics_Analytics__CustomEvent
                  (_StringLiteral_4767,
                   (System_Collections_Generic_IDictionary_string__object__o *)__this_01,
                   (MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnShowRateUs  @ VA 0xE7B2B0 (file offset 0xE772B0)
// il2cpp signature: void GameMenu__OnShowRateUs (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnShowRateUs(GameMenu_o *__this,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_80;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_50;
  System_Action_o *pSStack_48;
  System_Threading_Tasks_Task_o *pSStack_40;
  GameMenu_o *pGStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a465 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<GameMenu_<OnShowRateUs>d__28>__
              );
    bRam000000000205a465 = 1;
  }
  uStack_30 = 0;
  pSStack_48 = (System_Action_o *)0x0;
  pSStack_50 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pGStack_38 = (GameMenu_o *)0x0;
  pSStack_40 = (System_Threading_Tasks_Task_o *)0x0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_80,(MethodInfo *)0x0);
  pSStack_50 = SStack_80.fields.m_coreState.fields.m_stateMachine;
  UStack_60.monitor = SStack_80.fields.m_synchronizationContext;
  pSStack_40 = SStack_80.fields.m_task;
  pSStack_48 = SStack_80.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pGStack_38 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<GameMenu_<OnShowRateUs>d__28>__
            );
  return;
}



// ===== GameMenu$$ShowRateUsInGame  @ VA 0xE7B340 (file offset 0xE77340)
// il2cpp signature: void GameMenu__ShowRateUsInGame (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__ShowRateUsInGame(GameMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a466 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a466 = 1;
    method = extraout_x1;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    bVar1 = SettingsManager__get_RateUsNever(_SettingsManager_TypeInfo,method);
    if (bVar1) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      if (*(char *)((long)&pIVar2[2].klass + 3) != '\0') {
        return;
      }
      __this_00 = (__this->fields).RateUsAndroid;
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnAfterTakeItem  @ VA 0xE7B420 (file offset 0xE77420)
// il2cpp signature: void GameMenu__OnAfterTakeItem (GameMenu_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnAfterTakeItem(GameMenu_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *pMVar3;
  
  if ((bRam000000000205a467 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5962);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2490);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3549);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8740);
    bRam000000000205a467 = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((item->fields).name,_StringLiteral_5962,(MethodInfo *)0x0);
    pMVar3 = extraout_x1;
    if ((bVar1) ||
       (bVar1 = System_String__op_Equality
                          ((item->fields).name,_StringLiteral_2490,(MethodInfo *)0x0),
       pMVar3 = extraout_x1_00, bVar1)) {
      GameMenu__ShowRateUsInGame(__this,pMVar3);
      pMVar3 = (MethodInfo *)0x0;
      bVar1 = System_String__op_Equality((item->fields).name,_StringLiteral_3549,(MethodInfo *)0x0);
      if (bVar1) {
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[8].klass != (Il2CppClass *)0x0)) {
          TargetManager__Done((TargetManager_o *)pIVar2[8].klass,_StringLiteral_8740,pMVar3);
          return;
        }
        goto LAB_00e7b520;
      }
    }
    return;
  }
LAB_00e7b520:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnShowFollowUs  @ VA 0xE7B524 (file offset 0xE77524)
// il2cpp signature: void GameMenu__OnShowFollowUs (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnShowFollowUs(GameMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a468 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a468 = 1;
    method = extraout_x1;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    bVar1 = SettingsManager__get_FollowUsActive(_SettingsManager_TypeInfo,method);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields).FollowUs;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnShowSpecialOrder  @ VA 0xE7B5DC (file offset 0xE775DC)
// il2cpp signature: void GameMenu__OnShowSpecialOrder (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnShowSpecialOrder(GameMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_DateTime_o t2;
  Il2CppObject *pIVar2;
  System_DateTime_o t1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  System_DateTime_Fields SStack_28;
  
  if ((bRam000000000205a469 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a469 = 1;
    method = extraout_x1;
  }
  SStack_28._dateData = 0;
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
      (PaidSettings_c *)0x0) {
    SStack_28._dateData =
         (uint64_t)SettingsManager__GetStartSpecialOffer(_SettingsManager_TypeInfo,method);
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
    }
    t2 = System_DateTime__AddHours((System_DateTime_o)&SStack_28,24.0,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].klass != (Il2CppClass *)0x0)) {
      bVar1 = IapManager__CheckBuyState((IapManager_o *)pIVar2[3].klass,0xd,(MethodInfo *)0x0);
      if (!bVar1) {
        if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        t1 = System_DateTime__get_Now((MethodInfo *)0x0);
        bVar1 = System_DateTime__op_GreaterThan(t1,t2,(MethodInfo *)0x0);
        if (!bVar1) {
          __this_00 = (__this->fields).SpecialOrder;
          if (__this_00 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7b734;
          UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
        }
      }
      return;
    }
  }
LAB_00e7b734:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu$$OnShowNoInternet  @ VA 0xE7B738 (file offset 0xE77738)
// il2cpp signature: void GameMenu__OnShowNoInternet (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu__OnShowNoInternet(GameMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = GameMenu__OnShowNoInternetRoutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== GameMenu$$OnShowNoInternetRoutine  @ VA 0xE7B758 (file offset 0xE77758)
// il2cpp signature: System_Collections_IEnumerator_o* GameMenu__OnShowNoInternetRoutine (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
GameMenu__OnShowNoInternetRoutine(GameMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a46a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameMenu_<OnShowNoInternetRoutine>d__34_TypeInfo);
    bRam000000000205a46a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GameMenu_<OnShowNoInternetRoutine>d__34_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$.ctor  @ VA 0xE7B7B8 (file offset 0xE777B8)
// il2cpp signature: void GameMenu__OnShowNoInternetRoutine_d__34___ctor (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<OnShowNoInternetRoutine>d__34___ctor
               (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== GameMenu$$TimeScale  @ VA 0xE7B7E0 (file offset 0xE777E0)
// il2cpp signature: System_Collections_IEnumerator_o* GameMenu__TimeScale (GameMenu_o* __this, bool isStop, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
GameMenu__TimeScale(GameMenu_o *__this,bool isStop,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a46b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameMenu_<TimeScale>d__36_TypeInfo);
    bRam000000000205a46b = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_GameMenu_<TimeScale>d__36_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  *(bool *)&__this_00[2].klass = isStop;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== GameMenu.<TimeScale>d__36$$.ctor  @ VA 0xE7B844 (file offset 0xE77844)
// il2cpp signature: void GameMenu__TimeScale_d__36___ctor (GameMenu__TimeScale_d__36_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<TimeScale>d__36___ctor
               (GameMenu__TimeScale_d__36_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== GameMenu$$.ctor  @ VA 0xE7B86C (file offset 0xE7786C)
// il2cpp signature: void GameMenu___ctor (GameMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu___ctor(GameMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GameMenu.<>c$$.cctor  @ VA 0xE7B874 (file offset 0xE77874)
// il2cpp signature: void GameMenu___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a46c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameMenu_<>c_TypeInfo);
    bRam000000000205a46c = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_GameMenu_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_GameMenu_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== GameMenu.<>c$$.ctor  @ VA 0xE7B8D0 (file offset 0xE778D0)
// il2cpp signature: void GameMenu___c___ctor (GameMenu___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<>c___ctor(GameMenu___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GameMenu.<>c$$<OnShowNoInternetRoutine>b__34_0  @ VA 0xE7B8D8 (file offset 0xE778D8)
// il2cpp signature: bool GameMenu___c___OnShowNoInternetRoutine_b__34_0 (GameMenu___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameMenu_<>c__<OnShowNoInternetRoutine>b__34_0(GameMenu___c_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = InternetChecker__IsConnection((MethodInfo *)0x0);
  return (bool)((bVar1 ^ 0xffU) & 1);
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$System.IDisposable.Dispose  @ VA 0xE7B8F4 (file offset 0xE778F4)
// il2cpp signature: void GameMenu__OnShowNoInternetRoutine_d__34__System_IDisposable_Dispose (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<OnShowNoInternetRoutine>d__34__System_IDisposable_Dispose
               (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,MethodInfo *method)

{
  return;
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$MoveNext  @ VA 0xE7B8F8 (file offset 0xE778F8)
// il2cpp signature: bool GameMenu__OnShowNoInternetRoutine_d__34__MoveNext (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameMenu_<OnShowNoInternetRoutine>d__34__MoveNext
               (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitWhile_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *in_x2;
  GameMenu_o *__this_02;
  System_Func_bool__o *predicate;
  
  if ((bRam000000000205a46d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed73d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GameMenu_<>c_<OnShowNoInternetRoutine>b__34_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GameMenu_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitWhile_TypeInfo);
    bRam000000000205a46d = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if (__this_02 != (GameMenu_o *)0x0) {
      GameMenu__SetTimeScale(__this_02,false,in_x2);
      pUVar2 = (__this_02->fields).NoInternet;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        return false;
      }
    }
  }
  else {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_01,3.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_01;
      (__this->fields).__1__state = 2;
      return true;
    }
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_02 != (GameMenu_o *)0x0) {
      GameMenu__SetTimeScale(__this_02,true,in_x2);
      pUVar2 = (__this_02->fields).NoInternet;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        if (*(int *)(_GameMenu_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = *(System_Func_bool__o **)(*(long *)(_GameMenu_<>c_TypeInfo + 0xb8) + 8);
        if (predicate == (System_Func_bool__o *)0x0) {
          if (*(int *)(_GameMenu_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = (System_Func_bool__o *)il2cpp_codegen_object_new(_DAT_01ed73d8);
          System_Func<__Il2CppFullySharedGenericType>___ctor();
          *(System_Func_bool__o **)(*(long *)(_GameMenu_<>c_TypeInfo + 0xb8) + 8) = predicate;
        }
        __this_00 = (UnityEngine_WaitWhile_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitWhile_TypeInfo);
        UnityEngine_WaitWhile___ctor(__this_00,predicate,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7BAC8 (file offset 0xE77AC8)
// il2cpp signature: Il2CppObject* GameMenu__OnShowNoInternetRoutine_d__34__System_Collections_Generic_IEnumerator_System_Object__get_Current (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameMenu_<OnShowNoInternetRoutine>d__34__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$System.Collections.IEnumerator.Reset  @ VA 0xE7BAD0 (file offset 0xE77AD0)
// il2cpp signature: void GameMenu__OnShowNoInternetRoutine_d__34__System_Collections_IEnumerator_Reset (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<OnShowNoInternetRoutine>d__34__System_Collections_IEnumerator_Reset
               (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_GameMenu_<OnShowNoInternetRoutine>d__34_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== GameMenu.<OnShowNoInternetRoutine>d__34$$System.Collections.IEnumerator.get_Current  @ VA 0xE7BB08 (file offset 0xE77B08)
// il2cpp signature: Il2CppObject* GameMenu__OnShowNoInternetRoutine_d__34__System_Collections_IEnumerator_get_Current (GameMenu__OnShowNoInternetRoutine_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameMenu_<OnShowNoInternetRoutine>d__34__System_Collections_IEnumerator_get_Current
          (GameMenu__OnShowNoInternetRoutine_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameMenu.<OnShowRateUs>d__28$$MoveNext  @ VA 0xE7BB10 (file offset 0xE77B10)
// il2cpp signature: void GameMenu__OnShowRateUs_d__28__MoveNext (GameMenu__OnShowRateUs_d__28_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<OnShowRateUs>d__28__MoveNext
               (GameMenu__OnShowRateUs_d__28_o *__this,MethodInfo *method)

{
  MethodInfo_F05764 *method_00;
  bool bVar1;
  Il2CppObject *pIVar2;
  System_Threading_Tasks_Task_bool__o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  void *pvVar3;
  void *extraout_x1;
  void *extraout_x1_00;
  void *extraout_x1_01;
  MethodInfo *method_01;
  GameMenu_o *pGVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  undefined1 auStack_30 [16];
  
  if ((bRam000000000205a46e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_GameMenu_<OnShowRateUs>d__28>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bRam000000000205a46e = 1;
  }
  pGVar4 = (__this->fields).__4__this;
  auStack_30._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    auStack_30._0_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (*(char *)((long)&pIVar2[2].klass + 3) != '\0') goto LAB_00e7bce4;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview
                          ((MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_30._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_GameMenu_<OnShowRateUs>d__28>__
      ;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_30._0_8_;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_30,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      return;
    }
  }
  method_01 = _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__;
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                     (MethodInfo_10646A8 *)(auStack_30 + 0xc));
  pvVar3 = UVar5.monitor;
  if (auStack_30[0xc] == '\0') {
    if (pGVar4 == (GameMenu_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(UVar5.klass,pvVar3);
    }
    __this_01 = (pGVar4->fields).RateUsAndroid;
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(0,pvVar3);
    }
    UnityEngine_GameObject__SetActive(__this_01,true,(MethodInfo *)0x0);
  }
  else {
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      pvVar3 = extraout_x1;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      pvVar3 = extraout_x1_00;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      pvVar3 = extraout_x1_01;
    }
    if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass ==
        (PaidSettings_c *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(_SettingsManager_TypeInfo,pvVar3);
    }
    SettingsManager__set_RateUsNever(_SettingsManager_TypeInfo,true,method_01);
  }
LAB_00e7bce4:
  (__this->fields).__1__state = -2;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== GameMenu.<OnShowRateUs>d__28$$SetStateMachine  @ VA 0xE7BDE4 (file offset 0xE77DE4)
// il2cpp signature: void GameMenu__OnShowRateUs_d__28__SetStateMachine (GameMenu__OnShowRateUs_d__28_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<OnShowRateUs>d__28__SetStateMachine
               (GameMenu__OnShowRateUs_d__28_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== GameMenu.<TimeScale>d__36$$System.IDisposable.Dispose  @ VA 0xE7BDF0 (file offset 0xE77DF0)
// il2cpp signature: void GameMenu__TimeScale_d__36__System_IDisposable_Dispose (GameMenu__TimeScale_d__36_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<TimeScale>d__36__System_IDisposable_Dispose
               (GameMenu__TimeScale_d__36_o *__this,MethodInfo *method)

{
  return;
}



// ===== GameMenu.<TimeScale>d__36$$MoveNext  @ VA 0xE7BDF4 (file offset 0xE77DF4)
// il2cpp signature: bool GameMenu__TimeScale_d__36__MoveNext (GameMenu__TimeScale_d__36_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameMenu_<TimeScale>d__36__MoveNext(GameMenu__TimeScale_d__36_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  float value;
  
  if ((bRam000000000205a46f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a46f = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 1) {
    value = 0.0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((__this->fields).isStop != false) {
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
      UnityEngine_WaitForSeconds___ctor(__this_00,0.5,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
    value = 1.0;
  }
  UnityEngine_Time__set_timeScale(value,(MethodInfo *)0x0);
  return false;
}



// ===== GameMenu.<TimeScale>d__36$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7BE9C (file offset 0xE77E9C)
// il2cpp signature: Il2CppObject* GameMenu__TimeScale_d__36__System_Collections_Generic_IEnumerator_System_Object__get_Current (GameMenu__TimeScale_d__36_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameMenu_<TimeScale>d__36__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (GameMenu__TimeScale_d__36_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameMenu.<TimeScale>d__36$$System.Collections.IEnumerator.Reset  @ VA 0xE7BEA4 (file offset 0xE77EA4)
// il2cpp signature: void GameMenu__TimeScale_d__36__System_Collections_IEnumerator_Reset (GameMenu__TimeScale_d__36_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameMenu_<TimeScale>d__36__System_Collections_IEnumerator_Reset
               (GameMenu__TimeScale_d__36_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_GameMenu_<TimeScale>d__36_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== GameMenu.<TimeScale>d__36$$System.Collections.IEnumerator.get_Current  @ VA 0xE7BEDC (file offset 0xE77EDC)
// il2cpp signature: Il2CppObject* GameMenu__TimeScale_d__36__System_Collections_IEnumerator_get_Current (GameMenu__TimeScale_d__36_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameMenu_<TimeScale>d__36__System_Collections_IEnumerator_get_Current
          (GameMenu__TimeScale_d__36_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


