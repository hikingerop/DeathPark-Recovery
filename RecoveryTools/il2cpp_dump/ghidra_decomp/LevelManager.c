// Ghidra 11.4.2 decompilation of IL2CPP class LevelManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LevelManager$$ClearInfo  @ VA 0xE6002C (file offset 0xE5C02C)
// il2cpp signature: void LevelManager__ClearInfo (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__ClearInfo(LevelManager_o *__this,MethodInfo *method)

{
  (__this->fields)._PlayerLevel_k__BackingField = (PlayerLevel_o *)0x0;
  (__this->fields)._mainScene = (SceneInfo_o *)0x0;
  (__this->fields)._playerNextLevel = (PlayerLevel_o *)0x0;
  (__this->fields)._sceneLoadingOperations =
       (System_Collections_Generic_List_AsyncOperation__o *)0x0;
  (__this->fields)._sceneCount = 0;
  (__this->fields)._loadedSceneCount = 0;
  (__this->fields)._finalScene = (LevelBase_o *)0x0;
  (__this->fields)._currentLevelAsync = (LevelBase_o *)0x0;
  (__this->fields)._CurrentLevel_k__BackingField = (LevelBase_o *)0x0;
  (__this->fields)._playerLevelAsync = (PlayerLevel_o *)0x0;
  return;
}



// ===== LevelManager$$LoadMenu  @ VA 0xE60320 (file offset 0xE5C320)
// il2cpp signature: void LevelManager__LoadMenu (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadMenu(LevelManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  bool bVar3;
  LevelManager_o *__this_00;
  System_Collections_Generic_List_T__o *__this_01;
  long lVar4;
  long lVar5;
  undefined8 uVar6;
  System_String_o *pSVar7;
  UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  long lVar8;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 auStack_98 [24];
  undefined1 auStack_80 [8];
  System_Collections_Generic_List_T__c *pSStack_78;
  Il2CppType *pIStack_70;
  _union_90116 _Stack_58;
  
  if ((bRam000000000205a3a3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnMenuLoaded__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Scene>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda898);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6457);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8433);
    bRam000000000205a3a3 = 1;
    method = extraout_x1;
  }
  auStack_80 = (undefined1  [8])0x0;
  pSStack_78 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_70 = (Il2CppType *)0x0;
  _Stack_58._0_4_ = 0;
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
  __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar8 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar8 != 0) && (__this_02 != (EventManager_o *)0x0)) {
    auStack_98[0] = 1;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_98;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_02,*(System_String_o **)(lVar8 + 0x80),eventParam,in_x4);
    __this_01 = (System_Collections_Generic_List_T__o *)
                LevelManager__GetAllScenes(__this_00,method_00);
    if (__this_01 != (System_Collections_Generic_List_T__o *)0x0) {
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_List_Enumerator_T__o *)
                 &Method_System_Collections_Generic_List<Scene>_GetEnumerator__,__this_01,
                 (MethodInfo_1017A40 *)auStack_98);
      pIStack_70 = (Il2CppType *)auStack_98._16_8_;
      pSStack_78 = (System_Collections_Generic_List_T__c *)auStack_98._8_8_;
      auStack_80 = (undefined1  [8])auStack_98._0_8_;
      auStack_98._0_8_ = (Il2CppMethodPointer)0x0;
      auStack_98._8_8_ = auStack_80;
      while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                               ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                                _Method_System_Collections_Generic_List_Enumerator<Scene>_MoveNext__
                               ),
            lVar8 = _Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__, bVar3)
      {
        lVar4 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__ +
                         0x20);
        uVar2 = *(ushort *)(lVar4 + 0x135);
        lVar5 = lVar4;
        if ((uVar2 & 1) == 0) {
          lVar5 = func_0x00d58bd8();
          lVar4 = *(long *)(lVar8 + 0x20);
          uVar2 = *(ushort *)(lVar4 + 0x135);
        }
        uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 0x10) + 0xfc);
        if ((uVar2 & 1) == 0) {
          lVar4 = func_0x00d58bd8();
        }
        uVar6 = il2cpp_codegen_get_instance_field_address
                          (auStack_80,
                           *(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x60);
        func_0x01d1c5e0((long)&_Stack_58 + 4,uVar6,uVar1);
        _Stack_58._0_4_ = _Stack_58._4_4_;
        pSVar7 = UnityEngine_SceneManagement_Scene__get_name
                           ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&_Stack_58,
                            (MethodInfo *)0x0);
        bVar3 = System_String__op_Inequality(pSVar7,_StringLiteral_8433,(MethodInfo *)0x0);
        if (bVar3) {
          pSVar7 = UnityEngine_SceneManagement_Scene__get_name
                             ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&_Stack_58,
                              (MethodInfo *)0x0);
          if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(pSVar7,(MethodInfo *)0x0);
        }
      }
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                 _Method_System_Collections_Generic_List_Enumerator<Scene>_Dispose__);
      value = (UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *)
              il2cpp_codegen_object_new(_DAT_01eda898);
      UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                ();
      if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_SceneManagement_SceneManager__add_sceneLoaded(value,(MethodInfo *)0x0);
      UnityEngine_SceneManagement_SceneManager__LoadScene(_StringLiteral_6457,1,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$add_levelLoaded  @ VA 0xE62184 (file offset 0xE5E184)
// il2cpp signature: void LevelManager__add_levelLoaded (LevelManager_o* __this, System_EventHandler_LevelEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__add_levelLoaded
               (LevelManager_o *__this,System_EventHandler_LevelEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LevelEventArgs__o *pSVar5;
  System_EventHandler_LevelEventArgs__o **ppSVar6;
  System_EventHandler_LevelEventArgs__o *a;
  
  if ((bRam000000000205a3a1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b0);
    bRam000000000205a3a1 = 1;
  }
  ppSVar6 = &(__this->fields).levelLoaded;
  a = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b0;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b0);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LevelEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,a);
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== LevelManager$$get_CurrentLevel  @ VA 0xE69258 (file offset 0xE65258)
// il2cpp signature: LevelBase_o* LevelManager__get_CurrentLevel (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

LevelBase_o * LevelManager__get_CurrentLevel(LevelManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._CurrentLevel_k__BackingField;
}



// ===== LevelManager$$set_CurrentLevel  @ VA 0xE69260 (file offset 0xE65260)
// il2cpp signature: void LevelManager__set_CurrentLevel (LevelManager_o* __this, LevelBase_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__set_CurrentLevel(LevelManager_o *__this,LevelBase_o *value,MethodInfo *method)

{
  (__this->fields)._CurrentLevel_k__BackingField = value;
  return;
}



// ===== LevelManager$$get_PlayerLevel  @ VA 0xE69268 (file offset 0xE65268)
// il2cpp signature: PlayerLevel_o* LevelManager__get_PlayerLevel (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PlayerLevel_o * LevelManager__get_PlayerLevel(LevelManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._PlayerLevel_k__BackingField;
}



// ===== LevelManager$$set_PlayerLevel  @ VA 0xE69270 (file offset 0xE65270)
// il2cpp signature: void LevelManager__set_PlayerLevel (LevelManager_o* __this, PlayerLevel_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__set_PlayerLevel(LevelManager_o *__this,PlayerLevel_o *value,MethodInfo *method)

{
  (__this->fields)._PlayerLevel_k__BackingField = value;
  return;
}



// ===== LevelManager$$remove_levelLoaded  @ VA 0xE69278 (file offset 0xE65278)
// il2cpp signature: void LevelManager__remove_levelLoaded (LevelManager_o* __this, System_EventHandler_LevelEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__remove_levelLoaded
               (LevelManager_o *__this,System_EventHandler_LevelEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_LevelEventArgs__o *pSVar5;
  System_EventHandler_LevelEventArgs__o **ppSVar6;
  System_EventHandler_LevelEventArgs__o *source;
  
  if ((bRam000000000205a3a2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b0);
    bRam000000000205a3a2 = 1;
  }
  ppSVar6 = &(__this->fields).levelLoaded;
  source = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72b0;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72b0);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_LevelEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== LevelManager$$GetAllScenes  @ VA 0xE69328 (file offset 0xE65328)
// il2cpp signature: System_Collections_Generic_List_Scene__o* LevelManager__GetAllScenes (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_Scene__o *
LevelManager__GetAllScenes(LevelManager_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  UnityEngine_SceneManagement_Scene_o UVar2;
  System_Collections_Generic_List_T__o *__this_00;
  MethodInfo *extraout_x1;
  int index;
  UnityEngine_SceneManagement_Scene_Fields UStack_24;
  
  if ((bRam000000000205a3b5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Collections_Generic_List<Scene>_Add__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Scene>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed92d0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    bRam000000000205a3b5 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_T__o *)
              il2cpp_codegen_object_new(_DAT_01ed92d0,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this_00,_Method_System_Collections_Generic_List<Scene>__ctor__);
  index = 0;
  while( true ) {
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iVar1 = UnityEngine_SceneManagement_SceneManager__get_sceneCount((MethodInfo *)0x0);
    if (iVar1 <= index) {
      return (System_Collections_Generic_List_Scene__o *)__this_00;
    }
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UVar2 = UnityEngine_SceneManagement_SceneManager__GetSceneAt(index,(MethodInfo *)0x0);
    if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) break;
    UStack_24 = UVar2.fields.m_Handle;
    func_0x00e271f8(__this_00,&UStack_24,_Method_System_Collections_Generic_List<Scene>_Add__);
    index = index + 1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$OnMenuLoaded  @ VA 0xE69424 (file offset 0xE65424)
// il2cpp signature: void LevelManager__OnMenuLoaded (LevelManager_o* __this, UnityEngine_SceneManagement_Scene_o scene, int32_t loadSceneMode, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnMenuLoaded
               (LevelManager_o *__this,UnityEngine_SceneManagement_Scene_o scene,
               int32_t loadSceneMode,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_34;
  
  if ((bRam000000000205a3a4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_SendEvent<bool>__,scene.fields.m_Handle,loadSceneMode);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnMenuLoaded__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda898);
    bRam000000000205a3a4 = 1;
  }
  if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_SceneManagement_SceneManager__SetActiveScene(scene,(MethodInfo *)0x0);
  value = (UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *)
          il2cpp_codegen_object_new(_DAT_01eda898);
  UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ();
  UnityEngine_SceneManagement_SceneManager__remove_sceneLoaded(value,(MethodInfo *)0x0);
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    uStack_34 = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(lVar1 + 0x80),eventParam,in_x4);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$LoadSavedGame  @ VA 0xE695B0 (file offset 0xE655B0)
// il2cpp signature: void LevelManager__LoadSavedGame (LevelManager_o* __this, PlayerLevel_o* playerLevel, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadSavedGame
               (LevelManager_o *__this,PlayerLevel_o *playerLevel,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  bool bVar3;
  System_Collections_Generic_List_T__o *__this_00;
  long lVar4;
  long lVar5;
  undefined8 uVar6;
  System_String_o *pSVar7;
  Il2CppObject *pIVar8;
  LevelManager_o *pLVar9;
  System_Collections_IEnumerator_o *pSVar10;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  long lVar11;
  undefined1 auVar12 [16];
  System_Collections_Generic_List_T__c *pSStack_a0;
  Il2CppType *pIStack_98;
  Il2CppObject *pIStack_90;
  undefined4 uStack_84;
  undefined1 auStack_80 [8];
  Il2CppType *pIStack_78;
  Il2CppObject *pIStack_70;
  undefined4 uStack_64;
  
  auVar12._8_8_ = playerLevel;
  auVar12._0_8_ = __this;
  if ((bRam000000000205a3a5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Scene>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8433);
    auVar12 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2403);
    bRam000000000205a3a5 = 1;
  }
  auStack_80 = (undefined1  [8])0x0;
  pIStack_78 = (Il2CppType *)0x0;
  pIStack_70 = (Il2CppObject *)0x0;
  uStack_84 = 0;
  __this_00 = (System_Collections_Generic_List_T__o *)
              LevelManager__GetAllScenes(auVar12._0_8_,auVar12._8_8_);
  if (__this_00 != (System_Collections_Generic_List_T__o *)0x0) {
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<Scene>_GetEnumerator__,__this_00,
               (MethodInfo_1017A40 *)&pSStack_a0);
    pIStack_70 = pIStack_90;
    pIStack_78 = pIStack_98;
    auStack_80 = (undefined1  [8])pSStack_a0;
    pSStack_a0 = (System_Collections_Generic_List_T__c *)0x0;
    pIStack_98 = (Il2CppType *)auStack_80;
    while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                              _Method_System_Collections_Generic_List_Enumerator<Scene>_MoveNext__),
          lVar11 = _Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__, bVar3) {
      lVar4 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<Scene>_get_Current__ +
                       0x20);
      uVar2 = *(ushort *)(lVar4 + 0x135);
      lVar5 = lVar4;
      if ((uVar2 & 1) == 0) {
        lVar5 = func_0x00d58bd8();
        lVar4 = *(long *)(lVar11 + 0x20);
        uVar2 = *(ushort *)(lVar4 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar4 = func_0x00d58bd8();
      }
      uVar6 = il2cpp_codegen_get_instance_field_address
                        (auStack_80,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x60)
      ;
      func_0x01d1c5e0(&uStack_64,uVar6,uVar1);
      uStack_84 = uStack_64;
      pSVar7 = UnityEngine_SceneManagement_Scene__get_name
                         ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&uStack_84,
                          (MethodInfo *)0x0);
      bVar3 = System_String__op_Inequality(pSVar7,_StringLiteral_8433,(MethodInfo *)0x0);
      if (bVar3) {
        pSVar7 = UnityEngine_SceneManagement_Scene__get_name
                           ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&uStack_84,
                            (MethodInfo *)0x0);
        if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(pSVar7,(MethodInfo *)0x0);
      }
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
               _Method_System_Collections_Generic_List_Enumerator<Scene>_Dispose__);
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    method_02 = (MethodInfo *)0x0;
    UnityEngine_SceneManagement_SceneManager__LoadSceneAsync
              (_StringLiteral_2403,1,(MethodInfo *)0x0);
    LevelManager__LoadLevel(__this,playerLevel,method_02);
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
       (lVar11 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar11 != 0)) {
      if (*(int *)(lVar11 + 0x10) == 1) {
        pIVar8 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar8 == (Il2CppObject *)0x0) ||
           ((LevelManager_o *)pIVar8[5].monitor == (LevelManager_o *)0x0)) goto LAB_00e698c4;
        LevelManager__LoadFinalSceneAsync((LevelManager_o *)pIVar8[5].monitor,7,method_02);
      }
      pLVar9 = (LevelManager_o *)
               Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      pSVar10 = LevelManager__ShowLives(pLVar9,method_00);
      if (pLVar9 != (LevelManager_o *)0x0) {
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)pLVar9,pSVar10,(MethodInfo *)0x0);
        pLVar9 = (LevelManager_o *)
                 Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        pSVar10 = LevelManager__ShowTarget(pLVar9,method_01);
        if (pLVar9 != (LevelManager_o *)0x0) {
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)pLVar9,pSVar10,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e698c4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$LoadLevel  @ VA 0xE69924 (file offset 0xE65924)
// il2cpp signature: void LevelManager__LoadLevel (LevelManager_o* __this, PlayerLevel_o* playerLevel, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadLevel(LevelManager_o *__this,PlayerLevel_o *playerLevel,MethodInfo *method)

{
  int32_t level;
  MethodInfo_1053344 *pMVar1;
  Il2CppObject *pIVar2;
  UnityEngine_AudioSource_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *method_00;
  LevelBase_o *pLVar3;
  UnityEngine_MonoBehaviour_o *__this_01;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo_F25B98 *in_x4;
  long lVar4;
  PlayerLevel_o *pPVar5;
  EventManager_o *__this_02;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a3a9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<LoadingEventParams>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf438);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3145);
    bRam000000000205a3a9 = 1;
  }
  pMVar1 = _Method_Singleton<GameManager>_get_Instance__;
  (__this->fields)._PlayerLevel_k__BackingField = playerLevel;
  pIVar2 = Singleton<object>__get_Instance(pMVar1);
  if (((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[6].monitor != (void *)0x0)) &&
     (__this_00 = *(UnityEngine_AudioSource_o **)((long)pIVar2[6].monitor + 0x20),
     __this_00 != (UnityEngine_AudioSource_o *)0x0)) {
    UnityEngine_AudioSource__Stop(__this_00,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[7].klass != (Il2CppClass *)0x0)) {
      SoundManager__Play((SoundManager_o *)pIVar2[7].klass,_StringLiteral_3145,(MethodInfo *)0x0);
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
      lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar4 != 0) &&
         (pPVar5 = (__this->fields)._PlayerLevel_k__BackingField, pPVar5 != (PlayerLevel_o *)0x0)) {
        eventName = *(System_String_o **)(lVar4 + 0x88);
        level = (pPVar5->fields).level;
        method_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    il2cpp_codegen_object_new(_DAT_01edf438);
        LoadingEventParams___ctor((LoadingEventParams_o *)method_00,true,level,(MethodInfo *)0x0);
        if (__this_02 != (EventManager_o *)0x0) {
          eventParam.monitor = _Method_EventManager_SendEvent<LoadingEventParams>__;
          eventParam.klass = method_00;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (__this_02,eventName,eventParam,in_x4);
          LevelManager__UnloadCurrentLevel(__this,method_01);
          pPVar5 = (__this->fields)._PlayerLevel_k__BackingField;
          if (pPVar5 != (PlayerLevel_o *)0x0) {
            pLVar3 = LevelBase__GetLevel((pPVar5->fields).level,method_02);
            pMVar1 = _Method_Singleton<GameManager>_get_Instance__;
            (__this->fields)._CurrentLevel_k__BackingField = pLVar3;
            __this_01 = (UnityEngine_MonoBehaviour_o *)Singleton<object>__get_Instance(pMVar1);
            routine = LevelManager__LoadLevelScenes
                                (__this,(__this->fields)._CurrentLevel_k__BackingField,
                                 (MethodInfo *)method_00);
            if (__this_01 != (UnityEngine_MonoBehaviour_o *)0x0) {
              UnityEngine_MonoBehaviour__StartCoroutine(__this_01,routine,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$LoadFinalSceneAsync  @ VA 0xE69B24 (file offset 0xE65B24)
// il2cpp signature: void LevelManager__LoadFinalSceneAsync (LevelManager_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadFinalSceneAsync(LevelManager_o *__this,int32_t level,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  LevelManager_o *__this_00;
  System_Collections_Generic_List_Scene__o *source;
  System_Collections_Generic_List_T__o *pSVar5;
  Il2CppObject *__this_01;
  long lVar6;
  long lVar7;
  undefined8 uVar8;
  System_Func_TSource__bool__o *predicate;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  LevelBase_o *pLVar9;
  System_Collections_Generic_List_Enumerator_T__o *__return_storage_ptr__;
  System_String_o *pSVar10;
  undefined1 auVar11 [16];
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  Il2CppType *pIStack_88;
  System_Collections_Generic_List_T__o *pSStack_80;
  System_Collections_Generic_List_T__c *pSStack_78;
  Il2CppType *pIStack_70;
  Il2CppClass *pIStack_68;
  
  method_00 = (MethodInfo *)(ulong)(uint)level;
  __this_00 = __this;
  if ((bRam000000000205a3b1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<Scene>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c40);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c__DisplayClass36_0_<LoadFinalSceneAsync>b__0__);
    auVar11 = il2cpp_codegen_initialize_runtime_metadata
                        (&LevelManager_<>c__DisplayClass36_0_TypeInfo);
    method_00 = auVar11._8_8_;
    __this_00 = auVar11._0_8_;
    bRam000000000205a3b1 = 1;
  }
  pSStack_78 = (System_Collections_Generic_List_T__c *)0x0;
  pSStack_80 = (System_Collections_Generic_List_T__o *)0x0;
  pIStack_70 = (Il2CppType *)0x0;
  if ((__this->fields)._finalScene != (LevelBase_o *)0x0) {
    source = LevelManager__GetAllScenes(__this_00,method_00);
    pLVar9 = (__this->fields)._finalScene;
    if ((pLVar9 == (LevelBase_o *)0x0) ||
       (pSVar5 = (System_Collections_Generic_List_T__o *)
                 (*(code *)pLVar9->klass[1]._1.image)(pLVar9,pLVar9->klass[1]._1.gc_desc),
       pSVar5 == (System_Collections_Generic_List_T__o *)0x0)) goto LAB_00e69eb8;
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__,pSVar5,
               (MethodInfo_1017A40 *)&pSStack_98);
    pIStack_70 = pIStack_88;
    pSStack_78 = pSStack_90;
    pSStack_80 = pSStack_98;
    pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
    pSStack_90 = (System_Collections_Generic_List_T__c *)&stack0xffffffffffffff80;
    while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)
                              &stack0xffffffffffffff80,
                              _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__
                             ), bVar4) {
      __this_01 = (Il2CppObject *)
                  il2cpp_codegen_object_new(_LevelManager_<>c__DisplayClass36_0_TypeInfo);
      System_Object___ctor(__this_01,(MethodInfo *)0x0);
      lVar3 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__;
      lVar6 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__
                       + 0x20);
      uVar2 = *(ushort *)(lVar6 + 0x135);
      lVar7 = lVar6;
      if ((uVar2 & 1) == 0) {
        lVar7 = func_0x00d58bd8();
        lVar6 = *(long *)(lVar3 + 0x20);
        uVar2 = *(ushort *)(lVar6 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar7 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar6 = func_0x00d58bd8();
      }
      uVar8 = il2cpp_codegen_get_instance_field_address
                        (&stack0xffffffffffffff80,
                         *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
      func_0x01d1c5e0(&stack0xffffffffffffff98,uVar8,uVar1);
      uVar8 = _DAT_01ed7c40;
      if (__this_01 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      __this_01[1].klass = pIStack_68;
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      bVar4 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                         _Method_System_Linq_Enumerable_Any<Scene>__);
      if (bVar4) {
        if (__this_01[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        pSVar10 = (System_String_o *)((__this_01[1].klass)->_1).name;
        if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(pSVar10,(MethodInfo *)0x0);
      }
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)&stack0xffffffffffffff80,
               _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    method_00 = extraout_x1;
  }
  pLVar9 = LevelBase__GetLevel(level,method_00);
  (__this->fields)._finalScene = pLVar9;
  if ((pLVar9 != (LevelBase_o *)0x0) &&
     (pSVar5 = (System_Collections_Generic_List_T__o *)
               (*(code *)pLVar9->klass[1]._1.image)(pLVar9,pLVar9->klass[1]._1.gc_desc),
     pSVar5 != (System_Collections_Generic_List_T__o *)0x0)) {
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              (__return_storage_ptr__,pSVar5,(MethodInfo_1017A40 *)&pSStack_98);
    pIStack_70 = pIStack_88;
    pSStack_78 = pSStack_90;
    pSStack_80 = pSStack_98;
    pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
    pSStack_90 = (System_Collections_Generic_List_T__c *)&stack0xffffffffffffff80;
    while( true ) {
      bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                        ((System_Collections_Generic_List_Enumerator_T__o *)&stack0xffffffffffffff80
                         ,_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
      lVar3 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__;
      if (!bVar4) {
        System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                  ((System_Collections_Generic_List_Enumerator_T__o *)&stack0xffffffffffffff80,
                   _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
        return;
      }
      lVar6 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__
                       + 0x20);
      uVar2 = *(ushort *)(lVar6 + 0x135);
      lVar7 = lVar6;
      if ((uVar2 & 1) == 0) {
        lVar7 = func_0x00d58bd8();
        lVar6 = *(long *)(lVar3 + 0x20);
        uVar2 = *(ushort *)(lVar6 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar7 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar6 = func_0x00d58bd8();
      }
      uVar8 = il2cpp_codegen_get_instance_field_address
                        (&stack0xffffffffffffff80,
                         *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
      func_0x01d1c5e0(&stack0xffffffffffffff98,uVar8,uVar1);
      if (pIStack_68 == (Il2CppClass *)0x0) break;
      pSVar10 = (System_String_o *)(pIStack_68->_1).name;
      if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_SceneManagement_SceneManager__LoadSceneAsync(pSVar10,1,(MethodInfo *)0x0);
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e69eb8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$ShowLives  @ VA 0xE69F98 (file offset 0xE65F98)
// il2cpp signature: System_Collections_IEnumerator_o* LevelManager__ShowLives (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LevelManager__ShowLives(LevelManager_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3a6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<ShowLives>d__25_TypeInfo);
    bRam000000000205a3a6 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LevelManager_<ShowLives>d__25_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LevelManager$$ShowTarget  @ VA 0xE69FF0 (file offset 0xE65FF0)
// il2cpp signature: System_Collections_IEnumerator_o* LevelManager__ShowTarget (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LevelManager__ShowTarget(LevelManager_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3a7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<ShowTarget>d__26_TypeInfo);
    bRam000000000205a3a7 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LevelManager_<ShowTarget>d__26_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LevelManager.<ShowLives>d__25$$.ctor  @ VA 0xE6A048 (file offset 0xE66048)
// il2cpp signature: void LevelManager__ShowLives_d__25___ctor (LevelManager__ShowLives_d__25_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowLives>d__25___ctor
               (LevelManager__ShowLives_d__25_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LevelManager.<ShowTarget>d__26$$.ctor  @ VA 0xE6A070 (file offset 0xE66070)
// il2cpp signature: void LevelManager__ShowTarget_d__26___ctor (LevelManager__ShowTarget_d__26_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowTarget>d__26___ctor
               (LevelManager__ShowTarget_d__26_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LevelManager$$ActivateBedroom  @ VA 0xE6A098 (file offset 0xE66098)
// il2cpp signature: void LevelManager__ActivateBedroom (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__ActivateBedroom(LevelManager_o *__this,MethodInfo *method)

{
  UnityEngine_SceneManagement_Scene_o scene;
  Il2CppObject *pIVar1;
  UnityEngine_Component_o *__this_00;
  UnityEngine_GameObject_o *go;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  LevelBase_o *pLVar2;
  long lVar3;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a3a8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2403);
    bRam000000000205a3a8 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_UnityEngine_SceneManagement_SceneManager_TypeInfo,method);
  }
  scene = UnityEngine_SceneManagement_SceneManager__GetSceneByName
                    (_StringLiteral_2403,(MethodInfo *)0x0);
  UnityEngine_SceneManagement_SceneManager__SetActiveScene(scene,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
     (__this_00 = *(UnityEngine_Component_o **)((long)pIVar1[3].monitor + 0x18),
     __this_00 != (UnityEngine_Component_o *)0x0)) {
    go = UnityEngine_Component__get_gameObject(__this_00,(MethodInfo *)0x0);
    method_03 = (MethodInfo *)0x0;
    UnityEngine_SceneManagement_SceneManager__MoveGameObjectToScene(go,scene,(MethodInfo *)0x0);
    pLVar2 = (__this->fields)._CurrentLevel_k__BackingField;
    if (pLVar2 != (LevelBase_o *)0x0) {
      if ((pLVar2->fields)._Level_k__BackingField != 0) {
        LevelManager__UnloadCurrentLevel(__this,method_00);
        LevelManager__LoadLevelAsync(__this,0,method_03);
        LevelManager__AllowLevelAsyncActivation(__this,method_01);
        pLVar2 = LevelBase__GetLevel(4,method_02);
        (__this->fields)._CurrentLevel_k__BackingField = pLVar2;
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
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if ((lVar3 != 0) && (__this_01 != (EventManager_o *)0x0)) {
        EventManager__SendEvent(__this_01,*(System_String_o **)(lVar3 + 0x18),method_03);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$UnloadCurrentLevel  @ VA 0xE6A23C (file offset 0xE6623C)
// il2cpp signature: void LevelManager__UnloadCurrentLevel (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__UnloadCurrentLevel(LevelManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_List_Scene__o *source;
  System_Collections_Generic_List_T__o *__this_00;
  Il2CppObject *__this_01;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  System_Func_TSource__bool__o *predicate;
  LevelBase_o *pLVar8;
  System_String_o *sceneName;
  undefined1 auVar9 [16];
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  Il2CppType *pIStack_88;
  undefined1 auStack_80 [8];
  System_Collections_Generic_List_T__c *pSStack_78;
  Il2CppType *pIStack_70;
  _union_90116 _Stack_58;
  
  auVar9._8_8_ = method;
  auVar9._0_8_ = __this;
  if ((bRam000000000205a3b4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<Scene>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c40);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c__DisplayClass39_0_<UnloadCurrentLevel>b__0__);
    auVar9 = il2cpp_codegen_initialize_runtime_metadata
                       (&LevelManager_<>c__DisplayClass39_0_TypeInfo);
    bRam000000000205a3b4 = 1;
  }
  pLVar8 = (__this->fields)._CurrentLevel_k__BackingField;
  auStack_80 = (undefined1  [8])0x0;
  pSStack_78 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_70 = (Il2CppType *)0x0;
  if ((pLVar8 != (LevelBase_o *)0x0) && ((pLVar8->fields)._DontUnload_k__BackingField == false)) {
    source = LevelManager__GetAllScenes(auVar9._0_8_,auVar9._8_8_);
    pLVar8 = (__this->fields)._CurrentLevel_k__BackingField;
    if ((pLVar8 == (LevelBase_o *)0x0) ||
       (__this_00 = (System_Collections_Generic_List_T__o *)
                    (*(code *)pLVar8->klass[1]._1.image)(pLVar8,pLVar8->klass[1]._1.gc_desc),
       __this_00 == (System_Collections_Generic_List_T__o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__,__this_00,
               (MethodInfo_1017A40 *)&pSStack_98);
    pSStack_78 = pSStack_90;
    auStack_80 = (undefined1  [8])pSStack_98;
    pIStack_70 = pIStack_88;
    pSStack_90 = (System_Collections_Generic_List_T__c *)auStack_80;
    pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
    while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                              _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__
                             ), bVar4) {
      __this_01 = (Il2CppObject *)
                  il2cpp_codegen_object_new(_LevelManager_<>c__DisplayClass39_0_TypeInfo);
      System_Object___ctor(__this_01,(MethodInfo *)0x0);
      lVar3 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__;
      lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__
                       + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
      lVar6 = lVar5;
      if ((uVar2 & 1) == 0) {
        lVar6 = func_0x00d58bd8();
        lVar5 = *(long *)(lVar3 + 0x20);
        uVar2 = *(ushort *)(lVar5 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar5 = func_0x00d58bd8();
      }
      uVar7 = il2cpp_codegen_get_instance_field_address
                        (auStack_80,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60)
      ;
      func_0x01d1c5e0(&_Stack_58,uVar7,uVar1);
      uVar7 = _DAT_01ed7c40;
      if (__this_01 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      *(_union_90116 *)(__this_01 + 1) = _Stack_58;
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar7);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      bVar4 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                         _Method_System_Linq_Enumerable_Any<Scene>__);
      if (bVar4) {
        if (__this_01[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        sceneName = (System_String_o *)((__this_01[1].klass)->_1).name;
        if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(sceneName,(MethodInfo *)0x0);
      }
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
               _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
  }
  return;
}



// ===== LevelManager$$LoadLevelAsync  @ VA 0xE6A52C (file offset 0xE6652C)
// il2cpp signature: void LevelManager__LoadLevelAsync (LevelManager_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadLevelAsync(LevelManager_o *__this,int32_t level,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_List_AsyncOperation__o *pSVar5;
  LevelBase_o *pLVar6;
  System_Collections_Generic_List_T__o *__this_00;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  UnityEngine_AsyncOperation_o *__this_01;
  MethodInfo *method_00;
  System_String_o *sceneName;
  System_Collections_Generic_List_T__o *pSStack_78;
  System_Collections_Generic_List_T__c *pSStack_70;
  Il2CppType *pIStack_68;
  undefined1 auStack_60 [8];
  System_Collections_Generic_List_T__c *pSStack_58;
  Il2CppType *pIStack_50;
  Il2CppType **ppIStack_48;
  
  if ((bRam000000000205a3ac & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<AsyncOperation>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<AsyncOperation>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8c50);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    bRam000000000205a3ac = 1;
  }
  auStack_60 = (undefined1  [8])0x0;
  pSStack_58 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_50 = (Il2CppType *)0x0;
  pSVar5 = (System_Collections_Generic_List_AsyncOperation__o *)
           il2cpp_codegen_object_new(_DAT_01ed8c50);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)pSVar5,
             _Method_System_Collections_Generic_List<AsyncOperation>__ctor__);
  (__this->fields)._sceneLoadingOperations = pSVar5;
  pLVar6 = LevelBase__GetLevel(level,method_00);
  (__this->fields)._currentLevelAsync = pLVar6;
  if ((pLVar6 == (LevelBase_o *)0x0) ||
     (__this_00 = (System_Collections_Generic_List_T__o *)
                  (*(code *)pLVar6->klass[1]._1.image)(pLVar6,pLVar6->klass[1]._1.gc_desc),
     __this_00 == (System_Collections_Generic_List_T__o *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_List_Enumerator_T__o *)
             &Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__,__this_00,
             (MethodInfo_1017A40 *)&pSStack_78);
  pIStack_50 = pIStack_68;
  pSStack_58 = pSStack_70;
  auStack_60 = (undefined1  [8])pSStack_78;
  pSStack_78 = (System_Collections_Generic_List_T__o *)0x0;
  pSStack_70 = (System_Collections_Generic_List_T__c *)auStack_60;
  while( true ) {
    bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                       _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    lVar3 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__;
    if (!bVar4) {
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                 _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
      return;
    }
    lVar7 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar7 + 0x135);
    lVar8 = lVar7;
    if ((uVar2 & 1) == 0) {
      lVar8 = func_0x00d58bd8();
      lVar7 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar7 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar7 = func_0x00d58bd8();
    }
    uVar9 = il2cpp_codegen_get_instance_field_address
                      (auStack_60,*(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&ppIStack_48,uVar9,uVar1);
    if (ppIStack_48 == (Il2CppType **)0x0) break;
    sceneName = (System_String_o *)ppIStack_48[2];
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_01 = UnityEngine_SceneManagement_SceneManager__LoadSceneAsync
                          (sceneName,1,(MethodInfo *)0x0);
    if (__this_01 == (UnityEngine_AsyncOperation_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_AsyncOperation__set_allowSceneActivation(__this_01,false,(MethodInfo *)0x0);
    pSVar5 = (__this->fields)._sceneLoadingOperations;
    if (pSVar5 == (System_Collections_Generic_List_AsyncOperation__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    func_0x00e271f8(pSVar5,__this_01,_Method_System_Collections_Generic_List<AsyncOperation>_Add__);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$AllowLevelAsyncActivation  @ VA 0xE6A7DC (file offset 0xE667DC)
// il2cpp signature: void LevelManager__AllowLevelAsyncActivation (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__AllowLevelAsyncActivation(LevelManager_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Collections_Generic_List_AsyncOperation__o *__this_00;
  System_Action_T__o *action;
  
  if ((bRam000000000205a3ad & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c18);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<AsyncOperation>_ForEach__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c_<AllowLevelAsyncActivation>b__32_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    bRam000000000205a3ad = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields)._sceneLoadingOperations;
  if (__this_00 != (System_Collections_Generic_List_AsyncOperation__o *)0x0) {
    if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo,method);
      method = extraout_x1_00;
    }
    action = *(System_Action_T__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x10);
    if (action == (System_Action_T__o *)0x0) {
      if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo,method);
      }
      action = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c18);
      System_Action<__Il2CppFullySharedGenericType>___ctor();
      *(System_Action_T__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x10) = action;
    }
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__ForEach
              ((System_Collections_Generic_List_T__o *)__this_00,action,
               _Method_System_Collections_Generic_List<AsyncOperation>_ForEach__);
    return;
  }
  return;
}



// ===== LevelManager$$LoadLevelScenes  @ VA 0xE6A8FC (file offset 0xE668FC)
// il2cpp signature: System_Collections_IEnumerator_o* LevelManager__LoadLevelScenes (LevelManager_o* __this, LevelBase_o* level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LevelManager__LoadLevelScenes(LevelManager_o *__this,LevelBase_o *level,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a3aa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<LoadLevelScenes>d__29_TypeInfo);
    bRam000000000205a3aa = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LevelManager_<LoadLevelScenes>d__29_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = level;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$.ctor  @ VA 0xE6A968 (file offset 0xE66968)
// il2cpp signature: void LevelManager__LoadLevelScenes_d__29___ctor (LevelManager__LoadLevelScenes_d__29_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<LoadLevelScenes>d__29___ctor
               (LevelManager__LoadLevelScenes_d__29_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LevelManager$$LoadPlayerLevelAsync  @ VA 0xE6A990 (file offset 0xE66990)
// il2cpp signature: void LevelManager__LoadPlayerLevelAsync (LevelManager_o* __this, PlayerLevel_o* playerLevel, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadPlayerLevelAsync
               (LevelManager_o *__this,PlayerLevel_o *playerLevel,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_List_AsyncOperation__o *pSVar5;
  LevelBase_o *pLVar6;
  System_Collections_Generic_List_T__o *__this_00;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  UnityEngine_AsyncOperation_o *__this_01;
  MethodInfo *method_00;
  System_String_o *sceneName;
  System_Collections_Generic_List_T__o *pSStack_78;
  System_Collections_Generic_List_T__c *pSStack_70;
  Il2CppType *pIStack_68;
  undefined1 auStack_60 [8];
  System_Collections_Generic_List_T__c *pSStack_58;
  Il2CppType *pIStack_50;
  Il2CppType **ppIStack_48;
  
  if ((bRam000000000205a3ab & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<AsyncOperation>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<AsyncOperation>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8c50);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    bRam000000000205a3ab = 1;
  }
  auStack_60 = (undefined1  [8])0x0;
  pSStack_58 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_50 = (Il2CppType *)0x0;
  pSVar5 = (System_Collections_Generic_List_AsyncOperation__o *)
           il2cpp_codegen_object_new(_DAT_01ed8c50);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)pSVar5,
             _Method_System_Collections_Generic_List<AsyncOperation>__ctor__);
  (__this->fields)._sceneLoadingOperations = pSVar5;
  (__this->fields)._playerLevelAsync = playerLevel;
  if (playerLevel != (PlayerLevel_o *)0x0) {
    pLVar6 = LevelBase__GetLevel((playerLevel->fields).level,method_00);
    (__this->fields)._currentLevelAsync = pLVar6;
    if ((pLVar6 != (LevelBase_o *)0x0) &&
       (__this_00 = (System_Collections_Generic_List_T__o *)
                    (*(code *)pLVar6->klass[1]._1.image)(pLVar6,pLVar6->klass[1]._1.gc_desc),
       __this_00 != (System_Collections_Generic_List_T__o *)0x0)) {
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_List_Enumerator_T__o *)
                 &Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__,__this_00,
                 (MethodInfo_1017A40 *)&pSStack_78);
      pIStack_50 = pIStack_68;
      pSStack_58 = pSStack_70;
      auStack_60 = (undefined1  [8])pSStack_78;
      pSStack_78 = (System_Collections_Generic_List_T__o *)0x0;
      pSStack_70 = (System_Collections_Generic_List_T__c *)auStack_60;
      while( true ) {
        bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                          ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                           _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__)
        ;
        lVar3 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__;
        if (!bVar4) {
          System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                    ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                     _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
          return;
        }
        lVar7 = *(long *)(
                         _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__
                         + 0x20);
        uVar2 = *(ushort *)(lVar7 + 0x135);
        lVar8 = lVar7;
        if ((uVar2 & 1) == 0) {
          lVar8 = func_0x00d58bd8();
          lVar7 = *(long *)(lVar3 + 0x20);
          uVar2 = *(ushort *)(lVar7 + 0x135);
        }
        uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 0x10) + 0xfc);
        if ((uVar2 & 1) == 0) {
          lVar7 = func_0x00d58bd8();
        }
        uVar9 = il2cpp_codegen_get_instance_field_address
                          (auStack_60,
                           *(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
        func_0x01d1c5e0(&ppIStack_48,uVar9,uVar1);
        if (ppIStack_48 == (Il2CppType **)0x0) break;
        sceneName = (System_String_o *)ppIStack_48[2];
        if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        __this_01 = UnityEngine_SceneManagement_SceneManager__LoadSceneAsync
                              (sceneName,1,(MethodInfo *)0x0);
        if (__this_01 == (UnityEngine_AsyncOperation_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_AsyncOperation__set_allowSceneActivation(__this_01,false,(MethodInfo *)0x0);
        pSVar5 = (__this->fields)._sceneLoadingOperations;
        if (pSVar5 == (System_Collections_Generic_List_AsyncOperation__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        func_0x00e271f8(pSVar5,__this_01,
                        _Method_System_Collections_Generic_List<AsyncOperation>_Add__);
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$LevelAsyncIsDone  @ VA 0xE6AC48 (file offset 0xE66C48)
// il2cpp signature: bool LevelManager__LevelAsyncIsDone (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager__LevelAsyncIsDone(LevelManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Collections_Generic_List_AsyncOperation__o *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a3ae & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<AsyncOperation>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7870);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_<>c_<LevelAsyncIsDone>b__33_0__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    bRam000000000205a3ae = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._sceneLoadingOperations;
  if (source != (System_Collections_Generic_List_AsyncOperation__o *)0x0) {
    if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo,method);
      method = extraout_x1_00;
    }
    predicate = *(System_Func_TSource__bool__o **)
                 (*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x18);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo,method);
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7870);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x18) =
           predicate;
    }
    bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       _Method_System_Linq_Enumerable_All<AsyncOperation>__);
    return bVar1;
  }
  return false;
}



// ===== LevelManager$$StartLevelAsync  @ VA 0xE6AD54 (file offset 0xE66D54)
// il2cpp signature: void LevelManager__StartLevelAsync (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__StartLevelAsync(LevelManager_o *__this,MethodInfo *method)

{
  bool_conflict bVar1;
  bool bVar2;
  UnityEngine_SceneManagement_Scene_o UVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar4;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  LevelBase_o *pLVar5;
  LevelBase_c *pLVar6;
  PlayerLevel_o *pPVar7;
  System_String_o *name;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  Il2CppMethodPointer pIStack_48;
  
  if ((bRam000000000205a3af & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_First<SceneInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c48);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_<>c_<StartLevelAsync>b__34_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    bRam000000000205a3af = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._currentLevelAsync == (LevelBase_o *)0x0) {
    return;
  }
  pLVar5 = (__this->fields)._CurrentLevel_k__BackingField;
  if (pLVar5 == (LevelBase_o *)0x0) {
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UVar3 = UnityEngine_SceneManagement_SceneManager__GetActiveScene((MethodInfo *)0x0);
    UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(UVar3,(MethodInfo *)0x0);
    bVar2 = true;
  }
  else {
    bVar1 = (pLVar5->fields)._DontUnload_k__BackingField;
    LevelManager__UnloadCurrentLevel(__this,method);
    bVar2 = bVar1 == false;
  }
  pUVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (__this->fields)._currentLevelAsync;
  if (pUVar4 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    pLVar6 = (LevelBase_c *)(pUVar4->_1).image;
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             (*(code *)pLVar6[1]._1.image)(pUVar4,pLVar6[1]._1.gc_desc);
    if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo);
    }
    predicate = *(System_Func_TSource__bool__o **)
                 (*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x20);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo);
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x20) =
           predicate;
    }
    UVar8 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                      (source,predicate,(MethodInfo_F1A9DC *)&stack0xffffffffffffffb8);
    pUVar4 = UVar8.klass;
    if (pIStack_48 != (Il2CppMethodPointer)0x0) {
      name = *(System_String_o **)(pIStack_48 + 0x10);
      if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_UnityEngine_SceneManagement_SceneManager_TypeInfo,UVar8.monitor);
      }
      UVar3 = UnityEngine_SceneManagement_SceneManager__GetSceneByName(name,(MethodInfo *)0x0);
      UnityEngine_SceneManagement_SceneManager__SetActiveScene(UVar3,(MethodInfo *)0x0);
      pPVar7 = (__this->fields)._playerLevelAsync;
      pLVar5 = (__this->fields)._currentLevelAsync;
      (__this->fields)._playerLevelAsync = (PlayerLevel_o *)0x0;
      (__this->fields)._sceneLoadingOperations =
           (System_Collections_Generic_List_AsyncOperation__o *)0x0;
      (__this->fields)._currentLevelAsync = (LevelBase_o *)0x0;
      (__this->fields)._CurrentLevel_k__BackingField = pLVar5;
      (__this->fields)._PlayerLevel_k__BackingField = pPVar7;
      if (!bVar2) {
        return;
      }
      LevelManager__UpdateSubscribers(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(pUVar4);
}



// ===== LevelManager$$UpdateSubscribers  @ VA 0xE6AF38 (file offset 0xE66F38)
// il2cpp signature: void LevelManager__UpdateSubscribers (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__UpdateSubscribers(LevelManager_o *__this,MethodInfo *method)

{
  LevelEventArgs_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *in_x2;
  PlayerLevel_o *level;
  System_EventHandler_LevelEventArgs__o *pSVar1;
  
  if ((bRam000000000205a3b3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf300);
    bRam000000000205a3b3 = 1;
    method = extraout_x1;
  }
  pSVar1 = (__this->fields).levelLoaded;
  if (pSVar1 != (System_EventHandler_LevelEventArgs__o *)0x0) {
    level = (__this->fields)._PlayerLevel_k__BackingField;
    __this_00 = (LevelEventArgs_o *)il2cpp_codegen_object_new(_DAT_01edf300,method);
    LevelEventArgs___ctor(__this_00,level,in_x2);
                    /* WARNING: Could not recover jumptable at 0x00e6afb0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(pSVar1->fields).super.super.invoke_impl)
              ((pSVar1->fields).super.super.method_code,__this,__this_00,
               (pSVar1->fields).super.super.method);
    return;
  }
  return;
}



// ===== LevelManager$$LoadLevelInEditor  @ VA 0xE6AFC4 (file offset 0xE66FC4)
// il2cpp signature: void LevelManager__LoadLevelInEditor (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__LoadLevelInEditor(LevelManager_o *__this,MethodInfo *method)

{
  int32_t level;
  UnityEngine_SceneManagement_Scene_o UVar1;
  Il2CppObject *__this_00;
  MethodInfo *method_00;
  System_Collections_Generic_IList_LevelBase__o *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar2;
  PlayerLevel_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  LevelBase_o *pLStack_38;
  
  if ((bRam000000000205a3b0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<LevelBase>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7b10);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee01e8);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c__DisplayClass35_0_<LoadLevelInEditor>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c__DisplayClass35_0_TypeInfo);
    bRam000000000205a3b0 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LevelManager_<>c__DisplayClass35_0_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  source = LevelBase__GetAllLevels(method_00);
  if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_UnityEngine_SceneManagement_SceneManager_TypeInfo);
  }
  UVar1 = UnityEngine_SceneManagement_SceneManager__GetActiveScene((MethodInfo *)0x0);
  pUVar2 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (ulong)(uint)UVar1.fields.m_Handle;
  if (__this_00 != (Il2CppObject *)0x0) {
    *(UnityEngine_SceneManagement_Scene_Fields *)&__this_00[1].klass = UVar1.fields.m_Handle;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7b10);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    UVar3 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       (MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
    pUVar2 = UVar3.klass;
    (__this->fields)._CurrentLevel_k__BackingField = pLStack_38;
    if (pLStack_38 != (LevelBase_o *)0x0) {
      level = (pLStack_38->fields)._Level_k__BackingField;
      __this_01 = (PlayerLevel_o *)il2cpp_codegen_object_new(_DAT_01ee01e8,UVar3.monitor);
      PlayerLevel___ctor(__this_01,level,0,(MethodInfo *)0x0);
      (__this->fields)._PlayerLevel_k__BackingField = __this_01;
      LevelManager__UpdateSubscribers(__this,method_01);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(pUVar2);
}



// ===== LevelManager.<>c__DisplayClass35_0$$.ctor  @ VA 0xE6B128 (file offset 0xE67128)
// il2cpp signature: void LevelManager___c__DisplayClass35_0___ctor (LevelManager___c__DisplayClass35_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c__DisplayClass35_0___ctor
               (LevelManager___c__DisplayClass35_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager.<>c__DisplayClass36_0$$.ctor  @ VA 0xE6B130 (file offset 0xE67130)
// il2cpp signature: void LevelManager___c__DisplayClass36_0___ctor (LevelManager___c__DisplayClass36_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c__DisplayClass36_0___ctor
               (LevelManager___c__DisplayClass36_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager$$StartFinalScene  @ VA 0xE6B138 (file offset 0xE67138)
// il2cpp signature: void LevelManager__StartFinalScene (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__StartFinalScene(LevelManager_o *__this,MethodInfo *method)

{
  UnityEngine_SceneManagement_Scene_o UVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar2;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  MethodInfo *extraout_x1;
  LevelBase_c *pLVar3;
  System_String_o *name;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Il2CppMethodPointer pIStack_38;
  
  if ((bRam000000000205a3b2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_First<SceneInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c48);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_<>c_<StartFinalScene>b__37_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    bRam000000000205a3b2 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._CurrentLevel_k__BackingField == (LevelBase_o *)0x0) {
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UVar1 = UnityEngine_SceneManagement_SceneManager__GetActiveScene((MethodInfo *)0x0);
    UnityEngine_SceneManagement_SceneManager__UnloadSceneAsync(UVar1,(MethodInfo *)0x0);
  }
  else {
    LevelManager__UnloadCurrentLevel(__this,method);
  }
  pUVar2 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(__this->fields)._finalScene;
  if (pUVar2 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    pLVar3 = (LevelBase_c *)(pUVar2->_1).image;
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             (*(code *)pLVar3[1]._1.image)(pUVar2,pLVar3[1]._1.gc_desc);
    if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo);
    }
    predicate = *(System_Func_TSource__bool__o **)
                 (*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x28);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_LevelManager_<>c_TypeInfo);
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 0x28) =
           predicate;
    }
    UVar4 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                      (source,predicate,(MethodInfo_F1A9DC *)&stack0xffffffffffffffc8);
    pUVar2 = UVar4.klass;
    if (pIStack_38 != (Il2CppMethodPointer)0x0) {
      name = *(System_String_o **)(pIStack_38 + 0x10);
      if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_UnityEngine_SceneManagement_SceneManager_TypeInfo,UVar4.monitor);
      }
      UVar1 = UnityEngine_SceneManagement_SceneManager__GetSceneByName(name,(MethodInfo *)0x0);
      UnityEngine_SceneManagement_SceneManager__SetActiveScene(UVar1,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(pUVar2);
}



// ===== LevelManager.<>c__DisplayClass39_0$$.ctor  @ VA 0xE6B348 (file offset 0xE67348)
// il2cpp signature: void LevelManager___c__DisplayClass39_0___ctor (LevelManager___c__DisplayClass39_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c__DisplayClass39_0___ctor
               (LevelManager___c__DisplayClass39_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager$$OnSceneLoaded  @ VA 0xE6B350 (file offset 0xE67350)
// il2cpp signature: void LevelManager__OnSceneLoaded (LevelManager_o* __this, UnityEngine_SceneManagement_Scene_o scene, int32_t loadSceneMode, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnSceneLoaded
               (LevelManager_o *__this,UnityEngine_SceneManagement_Scene_o scene,
               int32_t loadSceneMode,MethodInfo *method)

{
  int iVar1;
  UnityEngine_SceneManagement_Scene_o scene_00;
  bool bVar2;
  Il2CppObject *pIVar3;
  LevelBase_o *pLVar4;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__bool__o *predicate;
  System_String_o *b;
  UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
  UnityEngine_MonoBehaviour_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  SceneInfo_o *pSVar5;
  System_String_o *a;
  
  if ((bRam000000000205a3b6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_All<SceneInfo>__,scene.fields.m_Handle,loadSceneMode);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnSceneLoaded__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c__DisplayClass41_0_<OnSceneLoaded>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c__DisplayClass41_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda898);
    bRam000000000205a3b6 = 1;
  }
  pIVar3 = (Il2CppObject *)il2cpp_codegen_object_new(_LevelManager_<>c__DisplayClass41_0_TypeInfo);
  System_Object___ctor(pIVar3,(MethodInfo *)0x0);
  if (pIVar3 != (Il2CppObject *)0x0) {
    pIVar3 = pIVar3 + 1;
    *(UnityEngine_SceneManagement_Scene_Fields *)&pIVar3->klass = scene.fields.m_Handle;
    pLVar4 = (__this->fields)._CurrentLevel_k__BackingField;
    if (pLVar4 != (LevelBase_o *)0x0) {
      source = (System_Collections_Generic_IEnumerable_TSource__o *)
               (*(code *)pLVar4->klass[1]._1.image)(pLVar4,pLVar4->klass[1]._1.gc_desc);
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                        (source,predicate,_Method_System_Linq_Enumerable_All<SceneInfo>__);
      if (bVar2) {
        return;
      }
      pSVar5 = (__this->fields)._mainScene;
      if (pSVar5 != (SceneInfo_o *)0x0) {
        a = (pSVar5->fields)._Name_k__BackingField;
        b = UnityEngine_SceneManagement_Scene__get_name
                      ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)pIVar3,(MethodInfo *)0x0);
        bVar2 = System_String__op_Equality(a,b,(MethodInfo *)0x0);
        if (bVar2) {
          scene_00.fields.m_Handle = *(UnityEngine_SceneManagement_Scene_Fields *)&pIVar3->klass;
          if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UnityEngine_SceneManagement_SceneManager__SetActiveScene(scene_00,(MethodInfo *)0x0);
        }
        iVar1 = (__this->fields)._loadedSceneCount + 1;
        (__this->fields)._loadedSceneCount = iVar1;
        if (iVar1 != (__this->fields)._sceneCount) {
          return;
        }
        value = (UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *)
                il2cpp_codegen_object_new(_DAT_01eda898);
        UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                  ();
        if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_SceneManagement_SceneManager__remove_sceneLoaded(value,(MethodInfo *)0x0);
        __this_00 = (UnityEngine_MonoBehaviour_o *)
                    Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        routine = LevelManager__HideLoading(__this,method_00);
        if (__this_00 != (UnityEngine_MonoBehaviour_o *)0x0) {
          UnityEngine_MonoBehaviour__StartCoroutine(__this_00,routine,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass41_0$$.ctor  @ VA 0xE6B578 (file offset 0xE67578)
// il2cpp signature: void LevelManager___c__DisplayClass41_0___ctor (LevelManager___c__DisplayClass41_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c__DisplayClass41_0___ctor
               (LevelManager___c__DisplayClass41_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager$$HideLoading  @ VA 0xE6B580 (file offset 0xE67580)
// il2cpp signature: System_Collections_IEnumerator_o* LevelManager__HideLoading (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LevelManager__HideLoading(LevelManager_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3b7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<HideLoading>d__42_TypeInfo);
    bRam000000000205a3b7 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LevelManager_<HideLoading>d__42_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LevelManager.<HideLoading>d__42$$.ctor  @ VA 0xE6B5E0 (file offset 0xE675E0)
// il2cpp signature: void LevelManager__HideLoading_d__42___ctor (LevelManager__HideLoading_d__42_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<HideLoading>d__42___ctor
               (LevelManager__HideLoading_d__42_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LevelManager$$OnApplicationQuit  @ VA 0xE6B608 (file offset 0xE67608)
// il2cpp signature: void LevelManager__OnApplicationQuit (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnApplicationQuit(LevelManager_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== LevelManager$$OnEnable  @ VA 0xE6B614 (file offset 0xE67614)
// il2cpp signature: void LevelManager__OnEnable (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnEnable(LevelManager_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a3b8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<PlayerLevel>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnLevelChange__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnNextLevel__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6097);
    bRam000000000205a3b8 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_6097,(MethodInfo *)0x0);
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x30);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5da8);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StartListening<PlayerLevel>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x38);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        method_00 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar2,pSVar3,listener_00,method_00);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$OnDisable  @ VA 0xE6B844 (file offset 0xE67844)
// il2cpp signature: void LevelManager__OnDisable (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnDisable(LevelManager_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a3b9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<PlayerLevel>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnLevelChange__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnNextLevel__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6096);
    bRam000000000205a3b9 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_6096,(MethodInfo *)0x0);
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x30);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5da8);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StopListening<PlayerLevel>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x38);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        method_00 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar2,pSVar3,listener_00,method_00);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager$$OnNextLevel  @ VA 0xE6BA90 (file offset 0xE67A90)
// il2cpp signature: void LevelManager__OnNextLevel (LevelManager_o* __this, PlayerLevel_o* nextLevel, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnNextLevel(LevelManager_o *__this,PlayerLevel_o *nextLevel,MethodInfo *method)

{
  (__this->fields)._playerNextLevel = nextLevel;
  return;
}



// ===== LevelManager$$OnLevelChange  @ VA 0xE6BA98 (file offset 0xE67A98)
// il2cpp signature: void LevelManager__OnLevelChange (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager__OnLevelChange(LevelManager_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a3ba & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a3ba = 1;
  }
  if ((__this->fields)._playerNextLevel != (PlayerLevel_o *)0x0) {
    UnityEngine_Resources__UnloadUnusedAssets((MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
      method_00 = (MethodInfo *)0x0;
      PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,false,(MethodInfo *)0x0);
      LevelManager__LoadLevel(__this,(__this->fields)._playerNextLevel,method_00);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== LevelManager$$.ctor  @ VA 0xE6BB20 (file offset 0xE67B20)
// il2cpp signature: void LevelManager___ctor (LevelManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager___ctor(LevelManager_o *__this,MethodInfo *method)

{
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager.<>c$$.cctor  @ VA 0xE6BB28 (file offset 0xE67B28)
// il2cpp signature: void LevelManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a3bb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    bRam000000000205a3bb = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_LevelManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_LevelManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== LevelManager.<>c$$.ctor  @ VA 0xE6BB84 (file offset 0xE67B84)
// il2cpp signature: void LevelManager___c___ctor (LevelManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c___ctor(LevelManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LevelManager.<>c$$<LoadLevelScenes>b__29_0  @ VA 0xE6BB8C (file offset 0xE67B8C)
// il2cpp signature: bool LevelManager___c___LoadLevelScenes_b__29_0 (LevelManager___c_o* __this, SceneInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__<LoadLevelScenes>b__29_0
               (LevelManager___c_o *__this,SceneInfo_o *x,MethodInfo *method)

{
  if (x != (SceneInfo_o *)0x0) {
    return (x->fields)._IsMain_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c$$<AllowLevelAsyncActivation>b__32_0  @ VA 0xE6BBA0 (file offset 0xE67BA0)
// il2cpp signature: void LevelManager___c___AllowLevelAsyncActivation_b__32_0 (LevelManager___c_o* __this, UnityEngine_AsyncOperation_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<>c__<AllowLevelAsyncActivation>b__32_0
               (LevelManager___c_o *__this,UnityEngine_AsyncOperation_o *x,MethodInfo *method)

{
  if (x != (UnityEngine_AsyncOperation_o *)0x0) {
    UnityEngine_AsyncOperation__set_allowSceneActivation(x,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c$$<LevelAsyncIsDone>b__33_0  @ VA 0xE6BBBC (file offset 0xE67BBC)
// il2cpp signature: bool LevelManager___c___LevelAsyncIsDone_b__33_0 (LevelManager___c_o* __this, UnityEngine_AsyncOperation_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__<LevelAsyncIsDone>b__33_0
               (LevelManager___c_o *__this,UnityEngine_AsyncOperation_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if (x != (UnityEngine_AsyncOperation_o *)0x0) {
    bVar1 = UnityEngine_AsyncOperation__get_isDone(x,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c$$<StartLevelAsync>b__34_0  @ VA 0xE6BBD4 (file offset 0xE67BD4)
// il2cpp signature: bool LevelManager___c___StartLevelAsync_b__34_0 (LevelManager___c_o* __this, SceneInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__<StartLevelAsync>b__34_0
               (LevelManager___c_o *__this,SceneInfo_o *x,MethodInfo *method)

{
  if (x != (SceneInfo_o *)0x0) {
    return (x->fields)._IsMain_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c$$<StartFinalScene>b__37_0  @ VA 0xE6BBE8 (file offset 0xE67BE8)
// il2cpp signature: bool LevelManager___c___StartFinalScene_b__37_0 (LevelManager___c_o* __this, SceneInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__<StartFinalScene>b__37_0
               (LevelManager___c_o *__this,SceneInfo_o *x,MethodInfo *method)

{
  if (x != (SceneInfo_o *)0x0) {
    return (x->fields)._IsMain_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass35_0$$<LoadLevelInEditor>b__0  @ VA 0xE6BBFC (file offset 0xE67BFC)
// il2cpp signature: bool LevelManager___c__DisplayClass35_0___LoadLevelInEditor_b__0 (LevelManager___c__DisplayClass35_0_o* __this, LevelBase_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__DisplayClass35_0__<LoadLevelInEditor>b__0
               (LevelManager___c__DisplayClass35_0_o *__this,LevelBase_o *x,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_SceneInfo__bool__o *predicate;
  
  if ((bRam000000000205a3bc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<SceneInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_LevelManager_<>c__DisplayClass35_0_<LoadLevelInEditor>b__1__);
    bRam000000000205a3bc = 1;
  }
  if (x != (LevelBase_o *)0x0) {
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             (*(code *)x->klass[1]._1.image)(x,x->klass[1]._1.gc_desc);
    predicate = (__this->fields).__9__1;
    if (predicate == (System_Func_SceneInfo__bool__o *)0x0) {
      predicate = (System_Func_SceneInfo__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      (__this->fields).__9__1 = predicate;
    }
    bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                      (source,(System_Func_TSource__bool__o *)predicate,
                       _Method_System_Linq_Enumerable_Any<SceneInfo>__);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass35_0$$<LoadLevelInEditor>b__1  @ VA 0xE6BCC0 (file offset 0xE67CC0)
// il2cpp signature: bool LevelManager___c__DisplayClass35_0___LoadLevelInEditor_b__1 (LevelManager___c__DisplayClass35_0_o* __this, SceneInfo_o* s, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__DisplayClass35_0__<LoadLevelInEditor>b__1
               (LevelManager___c__DisplayClass35_0_o *__this,SceneInfo_o *s,MethodInfo *method)

{
  bool bVar1;
  System_String_o *b;
  System_String_o *a;
  
  if (s != (SceneInfo_o *)0x0) {
    a = (s->fields)._Name_k__BackingField;
    b = UnityEngine_SceneManagement_Scene__get_name
                  ((UnityEngine_SceneManagement_Scene_o)((int)__this + 0x10),(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,b,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass36_0$$<LoadFinalSceneAsync>b__0  @ VA 0xE6BCF0 (file offset 0xE67CF0)
// il2cpp signature: bool LevelManager___c__DisplayClass36_0___LoadFinalSceneAsync_b__0 (LevelManager___c__DisplayClass36_0_o* __this, UnityEngine_SceneManagement_Scene_o x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__DisplayClass36_0__<LoadFinalSceneAsync>b__0
               (LevelManager___c__DisplayClass36_0_o *__this,UnityEngine_SceneManagement_Scene_o x,
               MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  SceneInfo_o *pSVar2;
  UnityEngine_SceneManagement_Scene_Fields UStack_14;
  
  UStack_14 = x.fields.m_Handle;
  a = UnityEngine_SceneManagement_Scene__get_name
                ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&UStack_14,(MethodInfo *)0x0);
  pSVar2 = (__this->fields).scene;
  if (pSVar2 != (SceneInfo_o *)0x0) {
    bVar1 = System_String__op_Equality(a,(pSVar2->fields)._Name_k__BackingField,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass39_0$$<UnloadCurrentLevel>b__0  @ VA 0xE6BD34 (file offset 0xE67D34)
// il2cpp signature: bool LevelManager___c__DisplayClass39_0___UnloadCurrentLevel_b__0 (LevelManager___c__DisplayClass39_0_o* __this, UnityEngine_SceneManagement_Scene_o x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__DisplayClass39_0__<UnloadCurrentLevel>b__0
               (LevelManager___c__DisplayClass39_0_o *__this,UnityEngine_SceneManagement_Scene_o x,
               MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  SceneInfo_o *pSVar2;
  UnityEngine_SceneManagement_Scene_Fields UStack_14;
  
  UStack_14 = x.fields.m_Handle;
  a = UnityEngine_SceneManagement_Scene__get_name
                ((UnityEngine_SceneManagement_Scene_Fields)(int32_t)&UStack_14,(MethodInfo *)0x0);
  pSVar2 = (__this->fields).scene;
  if (pSVar2 != (SceneInfo_o *)0x0) {
    bVar1 = System_String__op_Equality(a,(pSVar2->fields)._Name_k__BackingField,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<>c__DisplayClass41_0$$<OnSceneLoaded>b__0  @ VA 0xE6BD78 (file offset 0xE67D78)
// il2cpp signature: bool LevelManager___c__DisplayClass41_0___OnSceneLoaded_b__0 (LevelManager___c__DisplayClass41_0_o* __this, SceneInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<>c__DisplayClass41_0__<OnSceneLoaded>b__0
               (LevelManager___c__DisplayClass41_0_o *__this,SceneInfo_o *x,MethodInfo *method)

{
  bool bVar1;
  System_String_o *b;
  System_String_o *a;
  
  if (x != (SceneInfo_o *)0x0) {
    a = (x->fields)._Name_k__BackingField;
    b = UnityEngine_SceneManagement_Scene__get_name
                  ((UnityEngine_SceneManagement_Scene_o)((int)__this + 0x10),(MethodInfo *)0x0);
    bVar1 = System_String__op_Inequality(a,b,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<HideLoading>d__42$$System.IDisposable.Dispose  @ VA 0xE6BDA8 (file offset 0xE67DA8)
// il2cpp signature: void LevelManager__HideLoading_d__42__System_IDisposable_Dispose (LevelManager__HideLoading_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<HideLoading>d__42__System_IDisposable_Dispose
               (LevelManager__HideLoading_d__42_o *__this,MethodInfo *method)

{
  return;
}



// ===== LevelManager.<HideLoading>d__42$$MoveNext  @ VA 0xE6BDAC (file offset 0xE67DAC)
// il2cpp signature: bool LevelManager__HideLoading_d__42__MoveNext (LevelManager__HideLoading_d__42_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<HideLoading>d__42__MoveNext
               (LevelManager__HideLoading_d__42_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo_1053344 *method_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  Il2CppObject *pIVar2;
  long *plVar3;
  UnityEngine_WaitForSeconds_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo_F25B98 *in_x4;
  long lVar4;
  System_Action_o *pSVar5;
  EventManager_o *__this_03;
  LevelManager_o *__this_04;
  System_String_o *eventName;
  float fVar6;
  float fVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a3bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<LoadingEventParams>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf438);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_0);
    bRam000000000205a3bd = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_04 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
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
    __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if (lVar4 != 0) {
      eventName = *(System_String_o **)(lVar4 + 0x88);
      __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  il2cpp_codegen_object_new(_DAT_01edf438);
      LoadingEventParams___ctor((LoadingEventParams_o *)__this_02,false,(MethodInfo *)0x0);
      if ((__this_03 != (EventManager_o *)0x0) &&
         (eventParam.monitor = _Method_EventManager_SendEvent<LoadingEventParams>__,
         eventParam.klass = __this_02,
         EventManager__SendEvent<__Il2CppFullySharedGenericType>
                   (__this_03,eventName,eventParam,in_x4), __this_04 != (LevelManager_o *)0x0)) {
        pSVar5 = (__this_04->fields).loaderFinish;
        if (pSVar5 == (System_Action_o *)0x0) {
          return false;
        }
        (*(code *)(pSVar5->fields).super.super.invoke_impl)
                  ((pSVar5->fields).super.super.method_code,(pSVar5->fields).super.super.method);
        return false;
      }
    }
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_04 != (LevelManager_o *)0x0) {
      LevelManager__UpdateSubscribers(__this_04,method);
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      method_00 = _Method_Singleton<GameManager>_get_Instance__;
      if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
         (lVar4 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar4 != 0)) {
        if (*(char *)(lVar4 + 0x18) == '\0') {
          (__this->fields)._deltaTime_5__2 = (__this->fields)._deltaTime_5__2 + 2.0;
          pIVar2 = Singleton<object>__get_Instance(method_00);
          if ((pIVar2 == (Il2CppObject *)0x0) ||
             (plVar3 = (long *)pIVar2[2].monitor, plVar3 == (long *)0x0)) goto LAB_00e6c0f4;
          (**(code **)(*plVar3 + 0x188))(plVar3,_StringLiteral_0,*(undefined8 *)(*plVar3 + 400));
        }
        fVar6 = (__this->fields)._deltaTime_5__2;
        __this_01 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_01,fVar6,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_01;
        (__this->fields).__1__state = 2;
        return true;
      }
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._deltaTime_5__2 = 0.5;
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
      fVar6 = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x24);
      fVar7 = (__this->fields)._deltaTime_5__2;
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,fVar6 - fVar7,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
LAB_00e6c0f4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LevelManager.<HideLoading>d__42$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE6C0F8 (file offset 0xE680F8)
// il2cpp signature: Il2CppObject* LevelManager__HideLoading_d__42__System_Collections_Generic_IEnumerator_System_Object__get_Current (LevelManager__HideLoading_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<HideLoading>d__42__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LevelManager__HideLoading_d__42_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<HideLoading>d__42$$System.Collections.IEnumerator.Reset  @ VA 0xE6C100 (file offset 0xE68100)
// il2cpp signature: void LevelManager__HideLoading_d__42__System_Collections_IEnumerator_Reset (LevelManager__HideLoading_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<HideLoading>d__42__System_Collections_IEnumerator_Reset
               (LevelManager__HideLoading_d__42_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_LevelManager_<HideLoading>d__42_System_Collections_IEnumerator_Reset__)
  ;
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LevelManager.<HideLoading>d__42$$System.Collections.IEnumerator.get_Current  @ VA 0xE6C138 (file offset 0xE68138)
// il2cpp signature: Il2CppObject* LevelManager__HideLoading_d__42__System_Collections_IEnumerator_get_Current (LevelManager__HideLoading_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<HideLoading>d__42__System_Collections_IEnumerator_get_Current
          (LevelManager__HideLoading_d__42_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$System.IDisposable.Dispose  @ VA 0xE6C140 (file offset 0xE68140)
// il2cpp signature: void LevelManager__LoadLevelScenes_d__29__System_IDisposable_Dispose (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<LoadLevelScenes>d__29__System_IDisposable_Dispose
               (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  int iVar1;
  
  iVar1 = (__this->fields).__1__state;
  if ((iVar1 != 1) && (iVar1 != -3)) {
    return;
  }
  LevelManager_<LoadLevelScenes>d__29__<>m__Finally1(__this,method);
  return;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$MoveNext  @ VA 0xE6C15C (file offset 0xE6815C)
// il2cpp signature: bool LevelManager__LoadLevelScenes_d__29__MoveNext (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<LoadLevelScenes>d__29__MoveNext
               (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  LevelManager_o *pLVar1;
  int iVar2;
  undefined4 uVar3;
  ushort uVar4;
  Il2CppRGCTXData *pIVar5;
  LevelManager__LoadLevelScenes_d__29_o *pLVar6;
  bool bVar7;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  LevelBase_o *pLVar8;
  long lVar9;
  UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
  System_Collections_Generic_List_T__o *__this_00;
  long lVar10;
  long lVar11;
  undefined8 uVar12;
  UnityEngine_AsyncOperation_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  System_Object_array *sceneName;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  SceneInfo_o *pSStack_88;
  System_Collections_Generic_List_T__o *pSStack_80;
  System_Collections_Generic_List_T__c *pSStack_78;
  SceneInfo_o *pSStack_70;
  Il2CppRGCTXData *pIStack_60;
  _union_90116 _Stack_58;
  LevelManager__LoadLevelScenes_d__29_o *pLStack_48;
  
  pLStack_48 = __this;
  if ((bRam000000000205a3be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Single<SceneInfo>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_OnSceneLoaded__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SceneInfo>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_SceneManagement_SceneManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LevelManager_<>c_<LoadLevelScenes>b__29_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LevelManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda898);
    bRam000000000205a3be = 1;
    method = extraout_x1;
  }
  iVar2 = (__this->fields).__1__state;
  _Stack_58.genericMethod = &pLStack_48;
  pIStack_60 = (Il2CppRGCTXData *)0x0;
  if (iVar2 == 1) {
    __this_01 = (__this->fields)._operation_5__3;
    (__this->fields).__1__state = -3;
    goto LAB_00e6c4c0;
  }
  if (iVar2 == 0) {
    pLVar1 = (__this->fields).__4__this;
    pLVar8 = (__this->fields).level;
    (__this->fields).__1__state = -1;
    if (pLVar8 == (LevelBase_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(0,method);
    }
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             (*(code *)pLVar8->klass[1]._1.image)(pLVar8,pLVar8->klass[1]._1.gc_desc);
    if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 8)
    ;
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_LevelManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_LevelManager_<>c_TypeInfo + 0xb8) + 8) =
           predicate;
    }
    UVar13 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                       (source,predicate,(MethodInfo_F1E490 *)&pSStack_80);
    if (pLVar1 == (LevelManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(UVar13.klass,UVar13.monitor);
    }
    (pLVar1->fields)._mainScene = (SceneInfo_o *)pSStack_80;
    pLVar8 = (pLStack_48->fields).level;
    if (pLVar8 == (LevelBase_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(0,UVar13.monitor);
    }
    lVar9 = (*(code *)pLVar8->klass[1]._1.image)(pLVar8,pLVar8->klass[1]._1.gc_desc);
    if (lVar9 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    (pLVar1->fields)._sceneCount = *(int32_t *)(lVar9 + 0x18);
    (pLVar1->fields)._loadedSceneCount = 0;
    value = (UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *)
            il2cpp_codegen_object_new(_DAT_01eda898);
    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              ();
    if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_SceneManagement_SceneManager__add_sceneLoaded(value,(MethodInfo *)0x0);
    pLVar8 = (pLStack_48->fields).level;
    if (pLVar8 == (LevelBase_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00 = (System_Collections_Generic_List_T__o *)
                (*(code *)pLVar8->klass[1]._1.image)(pLVar8,pLVar8->klass[1]._1.gc_desc);
    if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<SceneInfo>_GetEnumerator__,__this_00,
               (MethodInfo_1017A40 *)&pSStack_98);
    pSStack_70 = pSStack_88;
    (pLStack_48->fields).__7__wrap1.fields._current = pSStack_88;
    pSStack_78 = pSStack_90;
    pSStack_80 = pSStack_98;
    *(System_Collections_Generic_List_T__c **)&(pLStack_48->fields).__7__wrap1.fields._index =
         pSStack_90;
    (pLStack_48->fields).__7__wrap1.fields._list = pSStack_98;
    (pLStack_48->fields).__1__state = -3;
    while (bVar7 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)
                              &(pLStack_48->fields).__7__wrap1,
                              _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_MoveNext__
                             ), pLVar6 = pLStack_48,
          lVar9 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__, bVar7
          ) {
      lVar10 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<SceneInfo>_get_Current__
                        + 0x20);
      uVar4 = *(ushort *)(lVar10 + 0x135);
      lVar11 = lVar10;
      if ((uVar4 & 1) == 0) {
        lVar11 = func_0x00d58bd8();
        lVar10 = *(long *)(lVar9 + 0x20);
        uVar4 = *(ushort *)(lVar10 + 0x135);
      }
      uVar3 = *(undefined4 *)(*(long *)(*(long *)(lVar11 + 0xc0) + 0x10) + 0xfc);
      if ((uVar4 & 1) == 0) {
        lVar10 = func_0x00d58bd8();
      }
      uVar12 = il2cpp_codegen_get_instance_field_address
                         (&(pLVar6->fields).__7__wrap1,
                          *(long *)(*(long *)(*(long *)(lVar10 + 0xc0) + 8) + 0x80) + 0x60);
      func_0x01d1c5e0(&pSStack_80,uVar12,uVar3);
      if (pSStack_80 == (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      sceneName = (pSStack_80->fields)._items;
      if (*(int *)(_UnityEngine_SceneManagement_SceneManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      __this_01 = UnityEngine_SceneManagement_SceneManager__LoadSceneAsync
                            ((System_String_o *)sceneName,1,(MethodInfo *)0x0);
      (pLStack_48->fields)._operation_5__3 = __this_01;
LAB_00e6c4c0:
      if (__this_01 == (UnityEngine_AsyncOperation_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      bVar7 = UnityEngine_AsyncOperation__get_isDone(__this_01,(MethodInfo *)0x0);
      if (!bVar7) {
        bVar7 = true;
        (pLStack_48->fields).__2__current = (Il2CppObject *)0x0;
        (pLStack_48->fields).__1__state = 1;
        goto LAB_00e6c514;
      }
      (pLStack_48->fields)._operation_5__3 = (UnityEngine_AsyncOperation_o *)0x0;
    }
    LevelManager_<LoadLevelScenes>d__29__<>m__Finally1(pLStack_48,method_00);
    bVar7 = false;
    (pLStack_48->fields).__7__wrap1.fields._index = 0;
    (pLStack_48->fields).__7__wrap1.fields._version = 0;
    (pLStack_48->fields).__7__wrap1.fields._current = (SceneInfo_o *)0x0;
    (pLStack_48->fields).__7__wrap1.fields._list = (System_Collections_Generic_List_T__o *)0x0;
  }
  else {
    bVar7 = false;
  }
LAB_00e6c514:
  pIVar5 = pIStack_60;
  if (pIStack_60 != (Il2CppRGCTXData *)0x0) {
    func_0x00c48968(&_Stack_58);
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception_d684f8(pIVar5);
  }
  return bVar7;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$<>m__Finally1  @ VA 0xE6C5AC (file offset 0xE685AC)
// il2cpp signature: void LevelManager__LoadLevelScenes_d__29____m__Finally1 (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<LoadLevelScenes>d__29__<>m__Finally1
               (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  MethodInfo_FDD0C8 *method_00;
  
  if ((bRam000000000205a3bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__);
    bRam000000000205a3bf = 1;
  }
  method_00 = _Method_System_Collections_Generic_List_Enumerator<SceneInfo>_Dispose__;
  (__this->fields).__1__state = -1;
  System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
            ((System_Collections_Generic_List_Enumerator_T__o *)&(__this->fields).__7__wrap1,
             method_00);
  return;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE6C5FC (file offset 0xE685FC)
// il2cpp signature: Il2CppObject* LevelManager__LoadLevelScenes_d__29__System_Collections_Generic_IEnumerator_System_Object__get_Current (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<LoadLevelScenes>d__29__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<LoadLevelScenes>d__29$$System.Collections.IEnumerator.Reset  @ VA 0xE6C604 (file offset 0xE68604)
// il2cpp signature: void LevelManager__LoadLevelScenes_d__29__System_Collections_IEnumerator_Reset (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<LoadLevelScenes>d__29__System_Collections_IEnumerator_Reset
               (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_LevelManager_<LoadLevelScenes>d__29_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LevelManager.<LoadLevelScenes>d__29$$System.Collections.IEnumerator.get_Current  @ VA 0xE6C63C (file offset 0xE6863C)
// il2cpp signature: Il2CppObject* LevelManager__LoadLevelScenes_d__29__System_Collections_IEnumerator_get_Current (LevelManager__LoadLevelScenes_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<LoadLevelScenes>d__29__System_Collections_IEnumerator_get_Current
          (LevelManager__LoadLevelScenes_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<ShowLives>d__25$$System.IDisposable.Dispose  @ VA 0xE6C644 (file offset 0xE68644)
// il2cpp signature: void LevelManager__ShowLives_d__25__System_IDisposable_Dispose (LevelManager__ShowLives_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowLives>d__25__System_IDisposable_Dispose
               (LevelManager__ShowLives_d__25_o *__this,MethodInfo *method)

{
  return;
}



// ===== LevelManager.<ShowLives>d__25$$MoveNext  @ VA 0xE6C648 (file offset 0xE68648)
// il2cpp signature: bool LevelManager__ShowLives_d__25__MoveNext (LevelManager__ShowLives_d__25_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<ShowLives>d__25__MoveNext
               (LevelManager__ShowLives_d__25_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *in_x2;
  long lVar2;
  EventManager_o *__this_01;
  float fVar3;
  
  if ((bRam000000000205a3c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a3c0 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
      method = extraout_x1_03;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      method = extraout_x1_04;
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    }
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) {
LAB_00e6c7fc:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    fVar3 = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x24);
    __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_00,fVar3 + 2.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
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
    __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar2 == 0) || (__this_01 == (EventManager_o *)0x0)) goto LAB_00e6c7fc;
    EventManager__SendEvent(__this_01,*(System_String_o **)(lVar2 + 0xb8),in_x2);
  }
  return iVar1 == 0;
}



// ===== LevelManager.<ShowLives>d__25$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE6C800 (file offset 0xE68800)
// il2cpp signature: Il2CppObject* LevelManager__ShowLives_d__25__System_Collections_Generic_IEnumerator_System_Object__get_Current (LevelManager__ShowLives_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<ShowLives>d__25__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LevelManager__ShowLives_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<ShowLives>d__25$$System.Collections.IEnumerator.Reset  @ VA 0xE6C808 (file offset 0xE68808)
// il2cpp signature: void LevelManager__ShowLives_d__25__System_Collections_IEnumerator_Reset (LevelManager__ShowLives_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowLives>d__25__System_Collections_IEnumerator_Reset
               (LevelManager__ShowLives_d__25_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_LevelManager_<ShowLives>d__25_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LevelManager.<ShowLives>d__25$$System.Collections.IEnumerator.get_Current  @ VA 0xE6C840 (file offset 0xE68840)
// il2cpp signature: Il2CppObject* LevelManager__ShowLives_d__25__System_Collections_IEnumerator_get_Current (LevelManager__ShowLives_d__25_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<ShowLives>d__25__System_Collections_IEnumerator_get_Current
          (LevelManager__ShowLives_d__25_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<ShowTarget>d__26$$System.IDisposable.Dispose  @ VA 0xE6C848 (file offset 0xE68848)
// il2cpp signature: void LevelManager__ShowTarget_d__26__System_IDisposable_Dispose (LevelManager__ShowTarget_d__26_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowTarget>d__26__System_IDisposable_Dispose
               (LevelManager__ShowTarget_d__26_o *__this,MethodInfo *method)

{
  return;
}



// ===== LevelManager.<ShowTarget>d__26$$MoveNext  @ VA 0xE6C84C (file offset 0xE6884C)
// il2cpp signature: bool LevelManager__ShowTarget_d__26__MoveNext (LevelManager__ShowTarget_d__26_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelManager_<ShowTarget>d__26__MoveNext
               (LevelManager__ShowTarget_d__26_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  float fVar3;
  
  if ((bRam000000000205a3c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a3c1 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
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
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) {
LAB_00e6c988:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    fVar3 = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x24);
    __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_00,fVar3 + 3.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[8].klass == (Il2CppClass *)0x0))
    goto LAB_00e6c988;
    TargetManager__ShowNextTarget((TargetManager_o *)pIVar2[8].klass,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== LevelManager.<ShowTarget>d__26$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE6C98C (file offset 0xE6898C)
// il2cpp signature: Il2CppObject* LevelManager__ShowTarget_d__26__System_Collections_Generic_IEnumerator_System_Object__get_Current (LevelManager__ShowTarget_d__26_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<ShowTarget>d__26__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LevelManager__ShowTarget_d__26_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LevelManager.<ShowTarget>d__26$$System.Collections.IEnumerator.Reset  @ VA 0xE6C994 (file offset 0xE68994)
// il2cpp signature: void LevelManager__ShowTarget_d__26__System_Collections_IEnumerator_Reset (LevelManager__ShowTarget_d__26_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelManager_<ShowTarget>d__26__System_Collections_IEnumerator_Reset
               (LevelManager__ShowTarget_d__26_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_LevelManager_<ShowTarget>d__26_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LevelManager.<ShowTarget>d__26$$System.Collections.IEnumerator.get_Current  @ VA 0xE6C9CC (file offset 0xE689CC)
// il2cpp signature: Il2CppObject* LevelManager__ShowTarget_d__26__System_Collections_IEnumerator_get_Current (LevelManager__ShowTarget_d__26_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LevelManager_<ShowTarget>d__26__System_Collections_IEnumerator_get_Current
          (LevelManager__ShowTarget_d__26_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


