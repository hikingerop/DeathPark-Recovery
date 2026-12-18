// Ghidra 11.4.2 decompilation of IL2CPP class BoatPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BoatPanel$$Start  @ VA 0xE1B268 (file offset 0xE17268)
// il2cpp signature: void BoatPanel__Start (BoatPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__Start(BoatPanel_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Material_o *pUVar4;
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *pPVar5;
  UnityEngine_Renderer_o *__this_01;
  System_EventHandler_LeverEventArgs__o *pSVar6;
  System_Action_PlayableDirector__o *pSVar7;
  ProgressManager_o *__this_02;
  System_Boolean_array *source;
  Lever_o *pLVar8;
  UnityEngine_Playables_PlayableDirector_o *pUVar9;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_Color_o value;
  UnityEngine_Renderer_o *pUStack_38;
  
  if ((bRam000000000205a028 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BoatPanel_CutsceneBreakFenceStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BoatPanel_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BoatPanel_LeverTurnedOff__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BoatPanel_LeverTurnedOn__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabb8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BoatPanel_<>c_<Start>b__11_0__);
    il2cpp_codegen_initialize_runtime_metadata(&BoatPanel_<>c_TypeInfo);
    bRam000000000205a028 = 1;
  }
  pUVar3 = (__this->fields).signalButton;
  if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
     (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8),
     pUStack_38 == (UnityEngine_Renderer_o *)0x0)) goto LAB_00e1b654;
  pUVar4 = UnityEngine_Renderer__get_material(pUStack_38,(MethodInfo *)0x0);
  lVar1 = _DAT_01ee0538;
  (__this->fields)._buttonMaterial = pUVar4;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1);
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_02 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((__this_00 == (UnityEngine_Object_o *)0x0) ||
     (name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0),
     __this_02 == (ProgressManager_o *)0x0)) goto LAB_00e1b654;
  pPVar5 = ProgressManager__GetInteractableObject(__this_02,name,(MethodInfo *)0x0);
  if ((pPVar5 == (ProgressInfo_o *)0x0) ||
     (source = (pPVar5->fields)._UsedList_k__BackingField, source == (System_Boolean_array *)0x0)) {
    source = (__this->fields)._usedList;
    if (source != (System_Boolean_array *)0x0) goto LAB_00e1b40c;
LAB_00e1b414:
    source = (System_Boolean_array *)il2cpp_codegen_array_new(_DAT_01edabb8,1);
    (__this->fields)._usedList = source;
  }
  else {
    (__this->fields)._usedList = source;
LAB_00e1b40c:
    if (source->max_length == 0) goto LAB_00e1b414;
  }
  if (*(int *)(_BoatPanel_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_BoatPanel_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_BoatPanel_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_BoatPanel_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  pLVar8 = (__this->fields).lever;
  if (bVar2) {
    if (pLVar8 != (Lever_o *)0x0) {
      Lever__SetOnPosition(pLVar8,(MethodInfo *)0x0);
      pUVar4 = (__this->fields)._buttonMaterial;
      if (pUVar4 != (UnityEngine_Material_o *)0x0) {
        value.fields.b = 0.0;
        value.fields.a = 1.0;
        value.fields.r = 0.0;
        value.fields.g = 1.0;
        UnityEngine_Material__set_color(pUVar4,value,(MethodInfo *)0x0);
        pUVar3 = (__this->fields).ferrisWheelDoor;
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).ferrisWheelDoorFallen;
          if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
            pUVar3 = (__this->fields).chainFull;
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
              __this_01 = (UnityEngine_Renderer_o *)(__this->fields).chainAfterFallen;
              if (__this_01 != (UnityEngine_Renderer_o *)0x0) {
                UnityEngine_Renderer__set_enabled(__this_01,true,(MethodInfo *)0x0);
                return;
              }
            }
          }
        }
      }
    }
  }
  else {
    pSVar6 = (System_EventHandler_LeverEventArgs__o *)il2cpp_codegen_object_new(_DAT_01ed72b8);
    System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
    if (pLVar8 != (Lever_o *)0x0) {
      Lever__add_TurnedOn(pLVar8,pSVar6,(MethodInfo *)0x0);
      pLVar8 = (__this->fields).lever;
      pSVar6 = (System_EventHandler_LeverEventArgs__o *)il2cpp_codegen_object_new(_DAT_01ed72b8);
      System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
      if (pLVar8 != (Lever_o *)0x0) {
        Lever__add_TurnedOff(pLVar8,pSVar6,(MethodInfo *)0x0);
        pUVar9 = (__this->fields).directorBoat;
        pSVar7 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar9 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
          UnityEngine_Playables_PlayableDirector__add_stopped(pUVar9,pSVar7,(MethodInfo *)0x0);
          pUVar9 = (__this->fields).directorBoatBreakFence;
          pSVar7 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
          System_Action<__Il2CppFullySharedGenericType>___ctor();
          if (pUVar9 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
            UnityEngine_Playables_PlayableDirector__add_stopped(pUVar9,pSVar7,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e1b654:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BoatPanel$$LeverTurnedOn  @ VA 0xE1B658 (file offset 0xE17658)
// il2cpp signature: void BoatPanel__LeverTurnedOn (BoatPanel_o* __this, Il2CppObject* sender, LeverEventArgs_o* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__LeverTurnedOn
               (BoatPanel_o *__this,Il2CppObject *sender,LeverEventArgs_o *args,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Material_o *__this_00;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Object_o *__this_01;
  System_String_o *name;
  ProgressInfo_o *__this_02;
  UnityEngine_Playables_PlayableDirector_o *__this_03;
  System_Boolean_array *pSVar4;
  Il2CppClass *__this_04;
  ProgressManager_o *__this_05;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a029 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1934);
    bRam000000000205a029 = 1;
  }
  __this_00 = (__this->fields)._buttonMaterial;
  if (__this_00 != (UnityEngine_Material_o *)0x0) {
    value.fields.b = 0.0;
    value.fields.a = 1.0;
    value.fields.r = 0.0;
    value.fields.g = 1.0;
    UnityEngine_Material__set_color(__this_00,value,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_04 = pIVar2[5].klass;
      pUVar3 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_04 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_04,_StringLiteral_1934,pUVar3,false,
                           (MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
          PlayerManager__SetActiveOnlyCamera
                    ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
          pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar2 != (Il2CppObject *)0x0) &&
             ((EnemyManager_o *)pIVar2[4].monitor != (EnemyManager_o *)0x0)) {
            EnemyManager__Remove((EnemyManager_o *)pIVar2[4].monitor,(MethodInfo *)0x0);
            pUVar3 = (__this->fields).lockChain;
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
              if (bVar1) {
                pSVar4 = (__this->fields)._usedList;
                if (pSVar4 == (System_Boolean_array *)0x0) goto LAB_00e1b838;
                if ((int)pSVar4->max_length == 0) {
                    /* WARNING: Subroutine does not return */
                  il2cpp_codegen_raise_index_out_of_range_exception();
                }
                pSVar4->m_Items[0] = true;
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
                __this_05 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
                __this_01 = (UnityEngine_Object_o *)
                            UnityEngine_Component__get_gameObject
                                      ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
                if (__this_01 == (UnityEngine_Object_o *)0x0) goto LAB_00e1b838;
                name = UnityEngine_Object__get_name(__this_01,(MethodInfo *)0x0);
                __this_02 = (ProgressInfo_o *)il2cpp_codegen_object_new(_DAT_01ee0530);
                ProgressInfo___ctor(__this_02,(MethodInfo *)0x0);
                if ((__this_02 == (ProgressInfo_o *)0x0) ||
                   ((__this_02->fields)._UsedList_k__BackingField = (__this->fields)._usedList,
                   __this_05 == (ProgressManager_o *)0x0)) goto LAB_00e1b838;
                ProgressManager__AddInteractableObject(__this_05,name,__this_02,(MethodInfo *)0x0);
                __this_03 = (__this->fields).directorBoatBreakFence;
              }
              else {
                __this_03 = (__this->fields).directorBoat;
              }
              if (__this_03 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
                UnityEngine_Playables_PlayableDirector__Play(__this_03,(MethodInfo *)0x0);
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e1b838:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BoatPanel$$LeverTurnedOff  @ VA 0xE1B85C (file offset 0xE1785C)
// il2cpp signature: void BoatPanel__LeverTurnedOff (BoatPanel_o* __this, Il2CppObject* sender, LeverEventArgs_o* args, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__LeverTurnedOff
               (BoatPanel_o *__this,Il2CppObject *sender,LeverEventArgs_o *args,MethodInfo *method)

{
  UnityEngine_Material_o *__this_00;
  UnityEngine_Color_o value;
  
  __this_00 = (__this->fields)._buttonMaterial;
  if (__this_00 != (UnityEngine_Material_o *)0x0) {
    value.fields.b = 0.0;
    value.fields.a = 1.0;
    value.fields.r = 1.0;
    value.fields.g = 0.0;
    UnityEngine_Material__set_color(__this_00,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BoatPanel$$CutsceneStopped  @ VA 0xE1B884 (file offset 0xE17884)
// il2cpp signature: void BoatPanel__CutsceneStopped (BoatPanel_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__CutsceneStopped
               (BoatPanel_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,MethodInfo *method
               )

{
  Il2CppObject *pIVar1;
  Lever_o *__this_00;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = obj;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a02a & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a02a = 1;
  }
  BoatPanel__CreateEnemyIfNeed(auVar2._0_8_,auVar2._8_8_);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
    __this_00 = (__this->fields).lever;
    if (__this_00 != (Lever_o *)0x0) {
      Lever__TurnOff(__this_00,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BoatPanel$$CreateEnemyIfNeed  @ VA 0xE1B8F8 (file offset 0xE178F8)
// il2cpp signature: void BoatPanel__CreateEnemyIfNeed (BoatPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__CreateEnemyIfNeed(BoatPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  
  if ((bRam000000000205a02c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a02c = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_02;
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
    if (*(char *)(lVar2 + 0x1d) == '\0') {
      return;
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      if (*(char *)(lVar2 + 0x24) != '\0') {
        return;
      }
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
        EnemyManager__Create((EnemyManager_o *)pIVar1[4].monitor,2,1,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BoatPanel$$CutsceneBreakFenceStopped  @ VA 0xE1BA30 (file offset 0xE17A30)
// il2cpp signature: void BoatPanel__CutsceneBreakFenceStopped (BoatPanel_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel__CutsceneBreakFenceStopped
               (BoatPanel_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,MethodInfo *method
               )

{
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar1;
  Lever_o *__this_00;
  UnityEngine_Renderer_o *__this_01;
  long lVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = obj;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a02b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8745);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10248);
    bRam000000000205a02b = 1;
  }
  BoatPanel__CreateEnemyIfNeed(auVar3._0_8_,auVar3._8_8_);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
    __this_00 = (__this->fields).lever;
    if (__this_00 != (Lever_o *)0x0) {
      Lever__SetOnPosition(__this_00,(MethodInfo *)0x0);
      __this_01 = (UnityEngine_Renderer_o *)(__this->fields).chainAfterFallen;
      if (__this_01 != (UnityEngine_Renderer_o *)0x0) {
        UnityEngine_Renderer__set_enabled(__this_01,true,(MethodInfo *)0x0);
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
           (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
          *(undefined1 *)(lVar2 + 0x1e) = 1;
          pIVar1 = Singleton<object>__get_Instance(method_00);
          if ((pIVar1 != (Il2CppObject *)0x0) &&
             ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
            HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_10248,
                              (MethodInfo *)0x0);
            pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[8].klass != (Il2CppClass *)0x0)) {
              TargetManager__Done((TargetManager_o *)pIVar1[8].klass,_StringLiteral_8745,
                                  (MethodInfo *)0x0);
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



// ===== BoatPanel$$.ctor  @ VA 0xE1BB94 (file offset 0xE17B94)
// il2cpp signature: void BoatPanel___ctor (BoatPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel___ctor(BoatPanel_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BoatPanel.<>c$$.cctor  @ VA 0xE1BB9C (file offset 0xE17B9C)
// il2cpp signature: void BoatPanel___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a02d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BoatPanel_<>c_TypeInfo);
    bRam000000000205a02d = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_BoatPanel_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_BoatPanel_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== BoatPanel.<>c$$.ctor  @ VA 0xE1BBF8 (file offset 0xE17BF8)
// il2cpp signature: void BoatPanel___c___ctor (BoatPanel___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BoatPanel_<>c___ctor(BoatPanel___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BoatPanel.<>c$$<Start>b__11_0  @ VA 0xE1BC00 (file offset 0xE17C00)
// il2cpp signature: bool BoatPanel___c___Start_b__11_0 (BoatPanel___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BoatPanel_<>c__<Start>b__11_0(BoatPanel___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


