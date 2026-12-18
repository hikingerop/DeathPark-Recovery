// Ghidra 11.4.2 decompilation of IL2CPP class FirstAppearance from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FirstAppearance$$Start  @ VA 0xE1DA04 (file offset 0xE19A04)
// il2cpp signature: void FirstAppearance__Start (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__Start(FirstAppearance_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  UnityEngine_Events_UnityEvent_o *__this_01;
  
  if ((bRam000000000205a045 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FirstAppearance_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FirstAppearance_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a045 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).skip;
    if (pUVar1 != (UnityEngine_UI_Button_o *)0x0) {
      __this_01 = (UnityEngine_Events_UnityEvent_o *)(pUVar1->fields).m_OnClick;
      call = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
      UnityEngine_Events_UnityAction___ctor();
      if (__this_01 != (UnityEngine_Events_UnityEvent_o *)0x0) {
        UnityEngine_Events_UnityEvent__AddListener(__this_01,call,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FirstAppearance$$OnApplicationQuit  @ VA 0xE1DAF8 (file offset 0xE19AF8)
// il2cpp signature: void FirstAppearance__OnApplicationQuit (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__OnApplicationQuit(FirstAppearance_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== FirstAppearance$$OnEnable  @ VA 0xE1DB04 (file offset 0xE19B04)
// il2cpp signature: void FirstAppearance__OnEnable (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__OnEnable(FirstAppearance_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a046 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FirstAppearance_OnAfterTakeItem__);
    bRam000000000205a046 = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StartListening<InventoryCell>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FirstAppearance$$OnDisable  @ VA 0xE1DC44 (file offset 0xE19C44)
// il2cpp signature: void FirstAppearance__OnDisable (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__OnDisable(FirstAppearance_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a047 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FirstAppearance_OnAfterTakeItem__);
    bRam000000000205a047 = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StopListening<InventoryCell>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FirstAppearance$$OnAfterTakeItem  @ VA 0xE1DD9C (file offset 0xE19D9C)
// il2cpp signature: void FirstAppearance__OnAfterTakeItem (FirstAppearance_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__OnAfterTakeItem
               (FirstAppearance_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_Object_o *x;
  EnemyManager_o *__this_02;
  UnityEngine_Vector3_o target;
  
  if ((bRam000000000205a048 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9581);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2490);
    bRam000000000205a048 = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Inequality((item->fields).name,_StringLiteral_2490,(MethodInfo *)0x0);
    if ((bVar1) &&
       (bVar1 = System_String__op_Inequality
                          ((item->fields).name,_StringLiteral_9581,(MethodInfo *)0x0), bVar1)) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].monitor != (void *)0x0)) {
      x = *(UnityEngine_Object_o **)((long)pIVar2[4].monitor + 0x18);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (!bVar1) {
        return;
      }
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
        EnemyManager__CreateForCutscene
                  ((EnemyManager_o *)pIVar2[4].monitor,(__this->fields).startPoint,1,
                   (MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           (__this_01 = (__this->fields).endPoint, __this_01 != (UnityEngine_Transform_o *)0x0)) {
          __this_02 = (EnemyManager_o *)pIVar2[4].monitor;
          target = UnityEngine_Transform__get_position(__this_01,(MethodInfo *)0x0);
          if (__this_02 != (EnemyManager_o *)0x0) {
            EnemyManager__SetDestination(__this_02,target,(MethodInfo *)0x0);
            pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar2 != (Il2CppObject *)0x0) &&
               ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
              PlayerManager__SetActiveOnlyCamera
                        ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
              __this_00 = (__this->fields).director;
              if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
                UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
                return;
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



// ===== FirstAppearance$$CutsceneStopped  @ VA 0xE1DF18 (file offset 0xE19F18)
// il2cpp signature: void FirstAppearance__CutsceneStopped (FirstAppearance_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__CutsceneStopped
               (FirstAppearance_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  bool bVar1;
  MethodInfo *method_01;
  PatrolEnemyState_o *newState;
  Il2CppObject *pIVar2;
  MethodInfo_F25B98 *in_x4;
  long lVar3;
  StateMachine_T__o *__this_00;
  EventManager_o *pEVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_01;
  undefined1 auStack_4c [8];
  undefined1 uStack_44;
  
  if ((bRam000000000205a049 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a049 = 1;
  }
  method_01 = (MethodInfo *)
              Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((method_01 != (MethodInfo *)0x0) && (*(long *)&method_01->token != 0)) &&
     (lVar3 = *(long *)(*(long *)&method_01->token + 0x18), lVar3 != 0)) {
    __this_00 = *(StateMachine_T__o **)(lVar3 + 0x90);
    newState = PatrolEnemyState__get_Instanse(method_01);
    if (__this_00 != (StateMachine_T__o *)0x0) {
      StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                (__this_00,(State_T__o *)newState,_Method_StateMachine<Enemy>_ChangeState__);
      if ((__this->fields)._isSkip == false) {
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 == (Il2CppObject *)0x0) ||
           ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e1e230;
        PlayerManager__SetActiveOnlyCamera
                  ((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
      }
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
      method_00 = _Method_Singleton<GameManager>_get_Instance__;
      if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
         (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
        *(undefined1 *)(lVar3 + 0x1d) = 1;
        pIVar2 = Singleton<object>__get_Instance(method_00);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
          bVar1 = EnemyManager__Off((EnemyManager_o *)pIVar2[4].monitor,(MethodInfo *)0x0);
          if (bVar1) {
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
            lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
            if ((lVar3 == 0) || (pEVar4 == (EventManager_o *)0x0)) goto LAB_00e1e230;
            auStack_4c[0] = 0;
            eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
            eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_4c;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (pEVar4,*(System_String_o **)(lVar3 + 0xa0),eventParam,in_x4);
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
          pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if ((lVar3 != 0) && (pEVar4 != (EventManager_o *)0x0)) {
            auStack_4c[4] = 1;
            eventParam_00.monitor = _Method_EventManager_SendEvent<bool>__;
            eventParam_00.klass =
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_4c + 4);
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (pEVar4,*(System_String_o **)(lVar3 + 0xe0),eventParam_00,in_x4);
            if (cRam000000000205a0cb == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
              cRam000000000205a0cb = '\x01';
            }
            if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
            if ((lVar3 != 0) &&
               ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0))
            {
              uStack_44 = 1;
              eventParam_01.monitor = _Method_EventManager_SendEvent<bool>__;
              eventParam_01.klass =
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                   &stack0xffffffffffffffbc;
              EventManager__SendEvent<__Il2CppFullySharedGenericType>
                        ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                         *(System_String_o **)(lVar3 + 200),eventParam_01,in_x4);
              (__this->fields)._isSkip = false;
              return;
            }
          }
        }
      }
    }
  }
LAB_00e1e230:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FirstAppearance$$OnSkipClick  @ VA 0xE1E298 (file offset 0xE1A298)
// il2cpp signature: void FirstAppearance__OnSkipClick (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance__OnSkipClick(FirstAppearance_o *__this,MethodInfo *method)

{
  UnityEngine_Playables_PlayableAsset_o *pUVar1;
  Il2CppObject *pIVar2;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Playables_PlayableDirector_o *__this_02;
  double value;
  
  if ((bRam000000000205a04a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a04a = 1;
  }
  __this_02 = (__this->fields).director;
  (__this->fields)._isSkip = true;
  if ((__this_02 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
     (pUVar1 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                         (__this_02,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_Playables_PlayableAsset_o *)0x0)) {
    value = (double)(*(pUVar1->klass->vtable)._7_get_duration.methodPtr)
                              (pUVar1,(pUVar1->klass->vtable)._7_get_duration.method);
    UnityEngine_Playables_PlayableDirector__set_time(__this_02,value,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
      __this_00 = (__this->fields).skip;
      if ((__this_00 != (UnityEngine_UI_Button_o *)0x0) &&
         (__this_01 = UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
         __this_01 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FirstAppearance$$.ctor  @ VA 0xE1E350 (file offset 0xE1A350)
// il2cpp signature: void FirstAppearance___ctor (FirstAppearance_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FirstAppearance___ctor(FirstAppearance_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


