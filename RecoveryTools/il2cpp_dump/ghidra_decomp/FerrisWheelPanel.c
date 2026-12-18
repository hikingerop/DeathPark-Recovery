// Ghidra 11.4.2 decompilation of IL2CPP class FerrisWheelPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FerrisWheelPanel$$Start  @ VA 0xE263C4 (file offset 0xE223C4)
// il2cpp signature: void FerrisWheelPanel__Start (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel__Start(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Material_o *pUVar2;
  System_EventHandler_LeverEventArgs__o *value;
  System_Action_PlayableDirector__o *value_00;
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_UI_Button_o *pUVar3;
  Lever_o *__this_01;
  UnityEngine_Playables_PlayableDirector_o *__this_02;
  UnityEngine_Events_UnityEvent_o *__this_03;
  Lever_array *pLVar4;
  long lVar5;
  UnityEngine_Renderer_o *pUStack_48;
  
  if ((bRam000000000205a0b9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FerrisWheelPanel_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FerrisWheelPanel_LeverTurnedOn__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_FerrisWheelPanel_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a0b9 = 1;
  }
  __this_00 = (__this->fields).signalButton;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffb8);
    if (pUStack_48 != (UnityEngine_Renderer_o *)0x0) {
      pUVar2 = UnityEngine_Renderer__get_material(pUStack_48,(MethodInfo *)0x0);
      pLVar4 = (__this->fields).levers;
      (__this->fields)._buttonMaterial = pUVar2;
      if (pLVar4 != (Lever_array *)0x0) {
        uVar1 = (uint)pLVar4->max_length;
        if (0 < (int)uVar1) {
          lVar5 = 0;
          do {
            if (uVar1 <= (uint)lVar5) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            __this_01 = pLVar4->m_Items[lVar5];
            value = (System_EventHandler_LeverEventArgs__o *)
                    il2cpp_codegen_object_new(_DAT_01ed72b8);
            System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
            if (__this_01 == (Lever_o *)0x0) goto LAB_00e26594;
            Lever__add_TurnedOn(__this_01,value,(MethodInfo *)0x0);
            uVar1 = (uint)pLVar4->max_length;
            lVar5 = lVar5 + 1;
          } while ((int)lVar5 < (int)uVar1);
        }
        __this_02 = (__this->fields).director;
        value_00 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (__this_02 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
          UnityEngine_Playables_PlayableDirector__add_stopped(__this_02,value_00,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).skip;
          if (pUVar3 != (UnityEngine_UI_Button_o *)0x0) {
            __this_03 = (UnityEngine_Events_UnityEvent_o *)(pUVar3->fields).m_OnClick;
            call = (UnityEngine_Events_UnityAction_o *)
                   il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
            UnityEngine_Events_UnityAction___ctor();
            if (__this_03 != (UnityEngine_Events_UnityEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent__AddListener(__this_03,call,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e26594:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FerrisWheelPanel$$LeverTurnedOn  @ VA 0xE2659C (file offset 0xE2259C)
// il2cpp signature: void FerrisWheelPanel__LeverTurnedOn (FerrisWheelPanel_o* __this, Il2CppObject* sender, LeverEventArgs_o* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel__LeverTurnedOn
               (FerrisWheelPanel_o *__this,Il2CppObject *sender,LeverEventArgs_o *args,
               MethodInfo *method)

{
  System_Collections_Generic_List_LeverType__o *pSVar1;
  LeverType_array *pLVar2;
  undefined1 auVar3 [16];
  int32_t iStack_24;
  
  auVar3._8_8_ = sender;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a0ba & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LeverType>_Add__);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Collections_Generic_List<LeverType>_get_Count__);
    bRam000000000205a0ba = 1;
  }
  if ((args != (LeverEventArgs_o *)0x0) &&
     (pSVar1 = (__this->fields)._currentCombination, auVar3._8_8_ = auVar3._8_8_,
     auVar3._0_8_ = pSVar1, pSVar1 != (System_Collections_Generic_List_LeverType__o *)0x0)) {
    iStack_24 = (args->fields).LeverType;
    auVar3 = func_0x00e271f8(pSVar1,&iStack_24,
                             _Method_System_Collections_Generic_List<LeverType>_Add__);
    pSVar1 = (__this->fields)._currentCombination;
    if ((pSVar1 != (System_Collections_Generic_List_LeverType__o *)0x0) &&
       (pLVar2 = (__this->fields)._rightCombination, pLVar2 != (LeverType_array *)0x0)) {
      if ((pSVar1->fields)._size == (int)pLVar2->max_length) {
        FerrisWheelPanel__CheckCombination(__this,auVar3._8_8_);
      }
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar3._0_8_,auVar3._8_8_);
}



// ===== FerrisWheelPanel$$CheckCombination  @ VA 0xE26640 (file offset 0xE22640)
// il2cpp signature: void FerrisWheelPanel__CheckCombination (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel__CheckCombination(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  uint uVar1;
  int32_t length;
  bool bVar2;
  UnityEngine_Material_o *__this_00;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *sourceObject;
  System_Collections_IEnumerator_o *routine;
  ulong uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  System_Collections_Generic_List_LeverType__o *pSVar5;
  Il2CppClass *__this_01;
  Lever_array *pLVar6;
  long lVar7;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a0bb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LeverType>_Clear__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1934);
    bRam000000000205a0bb = 1;
    method = extraout_x1;
  }
  bVar2 = FerrisWheelPanel__IsRightCombination(__this,method);
  if (bVar2) {
    __this_00 = (__this->fields)._buttonMaterial;
    if (__this_00 != (UnityEngine_Material_o *)0x0) {
      value.fields.b = 0.0;
      value.fields.a = 1.0;
      value.fields.r = 0.0;
      value.fields.g = 1.0;
      UnityEngine_Material__set_color(__this_00,value,(MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar3 != (Il2CppObject *)0x0) {
        __this_01 = pIVar3[5].klass;
        sourceObject = UnityEngine_Component__get_gameObject
                                 ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_01 != (Il2CppClass *)0x0) {
          AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_1934,sourceObject,false,
                             (MethodInfo *)0x0);
          pLVar6 = (__this->fields).levers;
          if (pLVar6 != (Lever_array *)0x0) {
            uVar1 = (uint)pLVar6->max_length;
            method_00 = extraout_x1_00;
            if (0 < (int)uVar1) {
              lVar7 = 0;
              do {
                if (uVar1 <= (uint)lVar7) {
LAB_00e26820:
                    /* WARNING: Subroutine does not return */
                  il2cpp_codegen_raise_index_out_of_range_exception();
                }
                if (pLVar6->m_Items[lVar7] == (Lever_o *)0x0) goto LAB_00e2681c;
                Lever__SetOnPosition(pLVar6->m_Items[lVar7],(MethodInfo *)0x0);
                uVar1 = (uint)pLVar6->max_length;
                lVar7 = lVar7 + 1;
                method_00 = extraout_x1_01;
              } while ((int)lVar7 < (int)uVar1);
            }
            routine = FerrisWheelPanel__StartCutscene(__this,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
  else {
    pLVar6 = (__this->fields).levers;
    if (pLVar6 != (Lever_array *)0x0) {
      uVar1 = (uint)pLVar6->max_length;
      if (0 < (int)uVar1) {
        lVar7 = 0;
        do {
          if (uVar1 <= (uint)lVar7) goto LAB_00e26820;
          if (pLVar6->m_Items[lVar7] == (Lever_o *)0x0) goto LAB_00e2681c;
          Lever__TurnOff(pLVar6->m_Items[lVar7],(MethodInfo *)0x0);
          uVar1 = (uint)pLVar6->max_length;
          lVar7 = lVar7 + 1;
        } while ((int)lVar7 < (int)uVar1);
      }
      lVar7 = _Method_System_Collections_Generic_List<LeverType>_Clear__;
      pSVar5 = (__this->fields)._currentCombination;
      if (pSVar5 != (System_Collections_Generic_List_LeverType__o *)0x0) {
        (pSVar5->fields)._version = (pSVar5->fields)._version + 1;
        uVar4 = func_0x00d22300(*(undefined8 *)(*(long *)(*(long *)(lVar7 + 0x20) + 0xc0) + 200));
        if ((uVar4 & 1) == 0) {
          (pSVar5->fields)._size = 0;
        }
        else {
          length = (pSVar5->fields)._size;
          (pSVar5->fields)._size = 0;
          if (0 < length) {
            System_Array__Clear((System_Array_o *)(pSVar5->fields)._items,0,length,(MethodInfo *)0x0
                               );
            return;
          }
        }
        return;
      }
    }
  }
LAB_00e2681c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FerrisWheelPanel$$IsRightCombination  @ VA 0xE26824 (file offset 0xE22824)
// il2cpp signature: bool FerrisWheelPanel__IsRightCombination (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FerrisWheelPanel__IsRightCombination(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  uint uVar1;
  int iVar2;
  System_Collections_Generic_List_T__o *__this_00;
  LeverType_array *pLVar3;
  ulong uVar4;
  bool bVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  int iStack_34;
  
  UVar6.monitor = method;
  UVar6.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
  if ((bRam000000000205a0bc & 1) == 0) {
    UVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
            il2cpp_codegen_initialize_runtime_metadata
                      (&Method_System_Collections_Generic_List<LeverType>_get_Item__);
    bRam000000000205a0bc = 1;
  }
  pLVar3 = (__this->fields)._rightCombination;
  if (pLVar3 != (LeverType_array *)0x0) {
    uVar4 = 0;
    bVar5 = true;
    do {
      uVar1 = (uint)pLVar3->max_length;
      if ((long)(int)uVar1 <= (long)uVar4) {
        return bVar5;
      }
      if (uVar1 <= uVar4) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception(UVar6.klass,UVar6.monitor);
      }
      __this_00 = (System_Collections_Generic_List_T__o *)(__this->fields)._currentCombination;
      if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) break;
      iVar2 = pLVar3->m_Items[uVar4];
      UVar6 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                        (__this_00,(int32_t)uVar4,(MethodInfo_10161CC *)&stack0xffffffffffffffcc);
      uVar4 = uVar4 + 1;
      pLVar3 = (__this->fields)._rightCombination;
      bVar5 = (bool)(iVar2 == iStack_34 & bVar5);
    } while (pLVar3 != (LeverType_array *)0x0);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FerrisWheelPanel$$StartCutscene  @ VA 0xE268E0 (file offset 0xE228E0)
// il2cpp signature: System_Collections_IEnumerator_o* FerrisWheelPanel__StartCutscene (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
FerrisWheelPanel__StartCutscene(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&FerrisWheelPanel_<StartCutscene>d__13_TypeInfo);
    bRam000000000205a0be = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_FerrisWheelPanel_<StartCutscene>d__13_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== FerrisWheelPanel$$CutsceneStopped  @ VA 0xE26940 (file offset 0xE22940)
// il2cpp signature: void FerrisWheelPanel__CutsceneStopped (FerrisWheelPanel_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel__CutsceneStopped
               (FerrisWheelPanel_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a0bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10249);
    bRam000000000205a0bd = 1;
  }
  if ((__this->fields)._isSkip == false) {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar1[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e269e0;
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
    HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_10249,(MethodInfo *)0x0);
    (__this->fields)._isSkip = false;
    return;
  }
LAB_00e269e0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$.ctor  @ VA 0xE269E4 (file offset 0xE229E4)
// il2cpp signature: void FerrisWheelPanel__StartCutscene_d__13___ctor (FerrisWheelPanel__StartCutscene_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel_<StartCutscene>d__13___ctor
               (FerrisWheelPanel__StartCutscene_d__13_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== FerrisWheelPanel$$OnSkipClick  @ VA 0xE26A0C (file offset 0xE22A0C)
// il2cpp signature: void FerrisWheelPanel__OnSkipClick (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel__OnSkipClick(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  UnityEngine_Playables_PlayableAsset_o *pUVar1;
  Il2CppObject *pIVar2;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Playables_PlayableDirector_o *__this_02;
  double value;
  
  if ((bRam000000000205a0bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a0bf = 1;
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



// ===== FerrisWheelPanel$$.ctor  @ VA 0xE26AC4 (file offset 0xE22AC4)
// il2cpp signature: void FerrisWheelPanel___ctor (FerrisWheelPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel___ctor(FerrisWheelPanel_o *__this,MethodInfo *method)

{
  uint uVar1;
  LeverType_array *pLVar2;
  System_Collections_Generic_List_T__o *__this_00;
  
  if ((bRam000000000205a0c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edaf70);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LeverType>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9038);
    bRam000000000205a0c0 = 1;
  }
  pLVar2 = (LeverType_array *)il2cpp_codegen_array_new(_DAT_01edaf70,3);
  if (pLVar2 != (LeverType_array *)0x0) {
    uVar1 = (uint)pLVar2->max_length;
    if ((1 < uVar1) && (pLVar2->m_Items[1] = 1, uVar1 != 2)) {
      pLVar2->m_Items[2] = 2;
      (__this->fields)._rightCombination = pLVar2;
      __this_00 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed9038);
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
                (__this_00,_Method_System_Collections_Generic_List<LeverType>__ctor__);
      (__this->fields)._currentCombination =
           (System_Collections_Generic_List_LeverType__o *)__this_00;
      UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$System.IDisposable.Dispose  @ VA 0xE26B90 (file offset 0xE22B90)
// il2cpp signature: void FerrisWheelPanel__StartCutscene_d__13__System_IDisposable_Dispose (FerrisWheelPanel__StartCutscene_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel_<StartCutscene>d__13__System_IDisposable_Dispose
               (FerrisWheelPanel__StartCutscene_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$MoveNext  @ VA 0xE26B94 (file offset 0xE22B94)
// il2cpp signature: bool FerrisWheelPanel__StartCutscene_d__13__MoveNext (FerrisWheelPanel__StartCutscene_d__13_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool FerrisWheelPanel_<StartCutscene>d__13__MoveNext
               (FerrisWheelPanel__StartCutscene_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  MethodInfo *extraout_x1;
  FerrisWheelPanel_o *pFVar3;
  
  if ((bRam000000000205a0c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a0c1 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_01,1.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pFVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((((pIVar2 == (Il2CppObject *)0x0) ||
         ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) ||
        (PlayerManager__SetActiveOnlyCamera
                   ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0),
        pFVar3 == (FerrisWheelPanel_o *)0x0)) ||
       (__this_00 = (pFVar3->fields).director,
       __this_00 == (UnityEngine_Playables_PlayableDirector_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE26C74 (file offset 0xE22C74)
// il2cpp signature: Il2CppObject* FerrisWheelPanel__StartCutscene_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (FerrisWheelPanel__StartCutscene_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FerrisWheelPanel_<StartCutscene>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (FerrisWheelPanel__StartCutscene_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE26C7C (file offset 0xE22C7C)
// il2cpp signature: void FerrisWheelPanel__StartCutscene_d__13__System_Collections_IEnumerator_Reset (FerrisWheelPanel__StartCutscene_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FerrisWheelPanel_<StartCutscene>d__13__System_Collections_IEnumerator_Reset
               (FerrisWheelPanel__StartCutscene_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_FerrisWheelPanel_<StartCutscene>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== FerrisWheelPanel.<StartCutscene>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE26CB4 (file offset 0xE22CB4)
// il2cpp signature: Il2CppObject* FerrisWheelPanel__StartCutscene_d__13__System_Collections_IEnumerator_get_Current (FerrisWheelPanel__StartCutscene_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
FerrisWheelPanel_<StartCutscene>d__13__System_Collections_IEnumerator_get_Current
          (FerrisWheelPanel__StartCutscene_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


