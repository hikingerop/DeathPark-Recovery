// Ghidra 11.4.2 decompilation of IL2CPP class TrainTerminal from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TrainTerminal$$Start  @ VA 0xE2CCEC (file offset 0xE28CEC)
// il2cpp signature: void TrainTerminal__Start (TrainTerminal_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal__Start(TrainTerminal_o *__this,MethodInfo *method)

{
  uint uVar1;
  undefined8 uVar2;
  bool bVar3;
  UnityEngine_GameObject_o *pUVar4;
  UnityEngine_Material_o *pUVar5;
  System_Action_PlayableDirector__o *value;
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Collider_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar6;
  UnityEngine_Playables_PlayableDirector_o *__this_01;
  UnityEngine_Events_UnityEvent_o *__this_02;
  System_Boolean_array *source;
  UnityEngine_GameObject_array *pUVar7;
  System_Func_TSource__bool__o *predicate;
  long lVar8;
  UnityEngine_Color_o value_00;
  UnityEngine_Renderer_o *pUStack_38;
  
  if ((bRam000000000205a123 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainTerminal_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainTerminal_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainTerminal_<>c_<Start>b__9_0__);
    il2cpp_codegen_initialize_runtime_metadata(&TrainTerminal_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a123 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  pUVar4 = (__this->fields).signalButton;
  if ((pUVar4 != (UnityEngine_GameObject_o *)0x0) &&
     (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8),
     pUStack_38 != (UnityEngine_Renderer_o *)0x0)) {
    pUVar5 = UnityEngine_Renderer__get_material(pUStack_38,(MethodInfo *)0x0);
    uVar2 = _DAT_01ed5da0;
    __this_01 = (__this->fields).director;
    (__this->fields)._buttonMaterial = pUVar5;
    value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(uVar2);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_01 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__add_stopped(__this_01,value,(MethodInfo *)0x0);
      pUVar6 = (__this->fields).skip;
      if (pUVar6 != (UnityEngine_UI_Button_o *)0x0) {
        __this_02 = (UnityEngine_Events_UnityEvent_o *)(pUVar6->fields).m_OnClick;
        call = (UnityEngine_Events_UnityAction_o *)
               il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (__this_02 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(__this_02,call,(MethodInfo *)0x0);
          source = (__this->fields).super.usedList;
          if (*(int *)(_TrainTerminal_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = *(System_Func_TSource__bool__o **)
                       (*(long *)(_TrainTerminal_<>c_TypeInfo + 0xb8) + 8);
          if (predicate == (System_Func_TSource__bool__o *)0x0) {
            if (*(int *)(_TrainTerminal_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
            System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
            *(System_Func_TSource__bool__o **)(*(long *)(_TrainTerminal_<>c_TypeInfo + 0xb8) + 8) =
                 predicate;
          }
          bVar3 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                             _Method_System_Linq_Enumerable_All<bool>__);
          if (!bVar3) {
            return;
          }
          pUVar4 = (__this->fields).train;
          if (pUVar4 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
            pUVar5 = (__this->fields)._buttonMaterial;
            if (pUVar5 != (UnityEngine_Material_o *)0x0) {
              value_00.fields.b = 0.0;
              value_00.fields.a = 1.0;
              value_00.fields.r = 0.0;
              value_00.fields.g = 1.0;
              UnityEngine_Material__set_color(pUVar5,value_00,(MethodInfo *)0x0);
              pUVar7 = (__this->fields).fence;
              if (pUVar7 != (UnityEngine_GameObject_array *)0x0) {
                uVar1 = (uint)pUVar7->max_length;
                if (0 < (int)uVar1) {
                  lVar8 = 0;
                  do {
                    if (uVar1 <= (uint)lVar8) {
                    /* WARNING: Subroutine does not return */
                      il2cpp_codegen_raise_index_out_of_range_exception();
                    }
                    if (pUVar7->m_Items[lVar8] == (UnityEngine_GameObject_o *)0x0)
                    goto LAB_00e2cf88;
                    UnityEngine_GameObject__SetActive
                              (pUVar7->m_Items[lVar8],false,(MethodInfo *)0x0);
                    uVar1 = (uint)pUVar7->max_length;
                    lVar8 = lVar8 + 1;
                  } while ((int)lVar8 < (int)uVar1);
                }
                __this_00 = (UnityEngine_Collider_o *)(__this->fields).wallTrigger;
                if (__this_00 != (UnityEngine_Collider_o *)0x0) {
                  UnityEngine_Collider__set_enabled(__this_00,true,(MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e2cf88:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainTerminal$$Operate  @ VA 0xE2CF90 (file offset 0xE28F90)
// il2cpp signature: bool TrainTerminal__Operate (TrainTerminal_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TrainTerminal__Operate(TrainTerminal_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  System_Action_o *action;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  MethodInfo_F25B98 *method_00;
  MethodInfo_FC8078 *in_x5;
  System_Boolean_array *pSVar2;
  long lVar3;
  EventManager_o *__this_01;
  Il2CppClass *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  undefined1 uStack_24;
  
  if ((bRam000000000205a124 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainTerminal_StartCutscene__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9581);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9663);
    bRam000000000205a124 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_02 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_02 != (Il2CppClass *)0x0) {
      method_00 = (MethodInfo_F25B98 *)0x0;
      AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_9581,sourceObject,false,
                         (MethodInfo *)0x0);
      action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
      System_Action___ctor();
      MonoBehaviourExtention__Invoke
                ((UnityEngine_MonoBehaviour_o *)__this,action,0.0,(MethodInfo *)0x0);
      pSVar2 = (__this->fields).super.usedList;
      if (pSVar2 != (System_Boolean_array *)0x0) {
        if ((int)pSVar2->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        pSVar2->m_Items[0] = true;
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
          uStack_24 = 0;
          eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
          eventParam.klass =
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (__this_01,*(System_String_o **)(lVar3 + 200),eventParam,method_00);
          __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                      il2cpp_codegen_object_new(_DAT_01ed6b68);
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                    (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__
                    );
          if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
            key.monitor = _StringLiteral_9663;
            key.klass = _StringLiteral_13754;
            value.monitor = method_00;
            value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                      (__this_00,key,value,in_x5);
            UnityEngine_Analytics_Analytics__CustomEvent
                      (_StringLiteral_3170,
                       (System_Collections_Generic_IDictionary_string__object__o *)__this_00,
                       (MethodInfo *)0x0);
            return true;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainTerminal$$StartCutscene  @ VA 0xE2D21C (file offset 0xE2921C)
// il2cpp signature: void TrainTerminal__StartCutscene (TrainTerminal_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal__StartCutscene(TrainTerminal_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a125 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a125 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar1[3].monitor,false,(MethodInfo *)0x0)
    ;
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
      EnemyManager__Remove((EnemyManager_o *)pIVar1[4].monitor,(MethodInfo *)0x0);
      __this_00 = (__this->fields).director;
      if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
        UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainTerminal$$CutsceneStopped  @ VA 0xE2D2A8 (file offset 0xE292A8)
// il2cpp signature: void TrainTerminal__CutsceneStopped (TrainTerminal_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal__CutsceneStopped
               (TrainTerminal_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *__this_01;
  UnityEngine_Object_o *__this_02;
  long lVar2;
  EventManager_o *__this_03;
  ProgressManager_o *__this_04;
  
  if ((bRam000000000205a126 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8759);
    bRam000000000205a126 = 1;
  }
  if ((__this->fields)._isSkip == false) {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((EnemyManager_o *)pIVar1[4].monitor == (EnemyManager_o *)0x0)) goto LAB_00e2d4f4;
    EnemyManager__Create((EnemyManager_o *)pIVar1[4].monitor,2,1,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar1[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e2d4f4;
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
  }
  __this_00 = (__this->fields).train;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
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
    __this_02 = (UnityEngine_Object_o *)(__this->fields).boards;
    if (__this_02 != (UnityEngine_Object_o *)0x0) {
      __this_04 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
      name = UnityEngine_Object__get_name(__this_02,(MethodInfo *)0x0);
      __this_01 = (ProgressInfo_o *)il2cpp_codegen_object_new(_DAT_01ee0530);
      ProgressInfo___ctor(__this_01,(MethodInfo *)0x0);
      if ((__this_01 != (ProgressInfo_o *)0x0) &&
         ((__this_01->fields)._Taken_k__BackingField = false, __this_04 != (ProgressManager_o *)0x0)
         ) {
        ProgressManager__AddInventoryObject(__this_04,name,__this_01,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[8].klass != (Il2CppClass *)0x0)) {
          TargetManager__Done((TargetManager_o *)pIVar1[8].klass,_StringLiteral_8759,
                              (MethodInfo *)0x0);
          lVar2 = _DAT_01edd5a0;
          (__this->fields)._isSkip = false;
          if (*(int *)(lVar2 + 0xe4) == 0) {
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
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if ((lVar2 != 0) && (__this_03 != (EventManager_o *)0x0)) {
            EventManager__SendEvent
                      (__this_03,*(System_String_o **)(lVar2 + 0x110),(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e2d4f4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainTerminal$$OnSkipClick  @ VA 0xE2D4F8 (file offset 0xE294F8)
// il2cpp signature: void TrainTerminal__OnSkipClick (TrainTerminal_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal__OnSkipClick(TrainTerminal_o *__this,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_Playables_PlayableAsset_o *pUVar2;
  Il2CppObject *pIVar3;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Playables_PlayableDirector_o *__this_02;
  UnityEngine_GameObject_array *pUVar4;
  long lVar5;
  double value;
  
  if ((bRam000000000205a127 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a127 = 1;
  }
  __this_02 = (__this->fields).director;
  (__this->fields)._isSkip = true;
  if ((__this_02 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
     (pUVar2 = UnityEngine_Playables_PlayableDirector__get_playableAsset
                         (__this_02,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_Playables_PlayableAsset_o *)0x0)) {
    value = (double)(*(pUVar2->klass->vtable)._7_get_duration.methodPtr)
                              (pUVar2,(pUVar2->klass->vtable)._7_get_duration.method);
    UnityEngine_Playables_PlayableDirector__set_time(__this_02,value,(MethodInfo *)0x0);
    pUVar4 = (__this->fields).fence;
    if (pUVar4 != (UnityEngine_GameObject_array *)0x0) {
      uVar1 = (uint)pUVar4->max_length;
      if (0 < (int)uVar1) {
        lVar5 = 0;
        do {
          if (uVar1 <= (uint)lVar5) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          if (pUVar4->m_Items[lVar5] == (UnityEngine_GameObject_o *)0x0) goto LAB_00e2d620;
          UnityEngine_GameObject__SetActive(pUVar4->m_Items[lVar5],false,(MethodInfo *)0x0);
          uVar1 = (uint)pUVar4->max_length;
          lVar5 = lVar5 + 1;
        } while ((int)lVar5 < (int)uVar1);
      }
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 != (Il2CppObject *)0x0) &&
         ((EnemyManager_o *)pIVar3[4].monitor != (EnemyManager_o *)0x0)) {
        EnemyManager__Create((EnemyManager_o *)pIVar3[4].monitor,2,1,(MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 != (Il2CppObject *)0x0) &&
           ((PlayerManager_o *)pIVar3[3].monitor != (PlayerManager_o *)0x0)) {
          PlayerManager__SetActiveOnlyCamera
                    ((PlayerManager_o *)pIVar3[3].monitor,true,(MethodInfo *)0x0);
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
    }
  }
LAB_00e2d620:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainTerminal$$.ctor  @ VA 0xE2D628 (file offset 0xE29628)
// il2cpp signature: void TrainTerminal___ctor (TrainTerminal_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal___ctor(TrainTerminal_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a128 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a128 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TrainTerminal.<>c$$.cctor  @ VA 0xE2D688 (file offset 0xE29688)
// il2cpp signature: void TrainTerminal___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a129 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TrainTerminal_<>c_TypeInfo);
    bRam000000000205a129 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_TrainTerminal_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_TrainTerminal_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== TrainTerminal.<>c$$.ctor  @ VA 0xE2D6E4 (file offset 0xE296E4)
// il2cpp signature: void TrainTerminal___c___ctor (TrainTerminal___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainTerminal_<>c___ctor(TrainTerminal___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TrainTerminal.<>c$$<Start>b__9_0  @ VA 0xE2D6EC (file offset 0xE296EC)
// il2cpp signature: bool TrainTerminal___c___Start_b__9_0 (TrainTerminal___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TrainTerminal_<>c__<Start>b__9_0(TrainTerminal___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


