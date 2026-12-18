// Ghidra 11.4.2 decompilation of IL2CPP class Horse from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Horse$$Start  @ VA 0xE29144 (file offset 0xE25144)
// il2cpp signature: void Horse__Start (Horse_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse__Start(Horse_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Action_PlayableDirector__o *pSVar3;
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Renderer_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_Camera_o *pUVar4;
  UnityEngine_Playables_PlayableDirector_o *pUVar5;
  UnityEngine_Camera_c *__this_01;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  Il2CppMethodPointer pIStack_38;
  
  if ((bRam000000000205a0f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Horse_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Horse_OnSkipClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Horse_<>c_<Start>b__7_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Horse_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a0f0 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  UVar6 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8
                    );
  uVar1 = _DAT_01ed5da0;
  pUVar5 = (UnityEngine_Playables_PlayableDirector_o *)(__this->fields).code;
  *(Il2CppMethodPointer *)&(__this->fields)._isSkip = pIStack_38;
  pSVar3 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(uVar1,UVar6.monitor);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (pUVar5 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(pUVar5,pSVar3,(MethodInfo *)0x0);
    pUVar5 = (__this->fields).directorHorse;
    pSVar3 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pUVar5 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__add_stopped(pUVar5,pSVar3,(MethodInfo *)0x0);
      pUVar4 = (__this->fields).cameraHorse;
      if (pUVar4 != (UnityEngine_Camera_o *)0x0) {
        __this_01 = pUVar4[8].klass;
        call = (UnityEngine_Events_UnityAction_o *)
               il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (__this_01 != (UnityEngine_Camera_c *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener
                    ((UnityEngine_Events_UnityEvent_o *)__this_01,call,(MethodInfo *)0x0);
          source = (__this->fields).super.usedList;
          if (*(int *)(_Horse_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Horse_<>c_TypeInfo + 0xb8) + 8);
          if (predicate == (System_Func_TSource__bool__o *)0x0) {
            if (*(int *)(_Horse_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
            System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
            *(System_Func_TSource__bool__o **)(*(long *)(_Horse_<>c_TypeInfo + 0xb8) + 8) =
                 predicate;
          }
          bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                             _Method_System_Linq_Enumerable_All<bool>__);
          if (bVar2) {
            __this_00 = *(UnityEngine_Renderer_o **)&(__this->fields)._isSkip;
            if (__this_00 == (UnityEngine_Renderer_o *)0x0) goto LAB_00e29384;
            UnityEngine_Renderer__set_material
                      (__this_00,(UnityEngine_Material_o *)(__this->fields).m_Renderer,
                       (MethodInfo *)0x0);
          }
          return;
        }
      }
    }
  }
LAB_00e29384:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Horse$$Operate  @ VA 0xE29388 (file offset 0xE25388)
// il2cpp signature: bool Horse__Operate (Horse_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Horse__Operate(Horse_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  MethodInfo *extraout_x1;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  System_Boolean_array *pSVar1;
  long lVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a0f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5111);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    bRam000000000205a0f1 = 1;
    item = (InventoryCell_o *)extraout_x1;
  }
  routine = Horse__WashHorse(__this,(MethodInfo *)item);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pSVar1 = (__this->fields).super.usedList;
  if (pSVar1 != (System_Boolean_array *)0x0) {
    if ((int)pSVar1->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar1->m_Items[0] = true;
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
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      *(undefined1 *)(lVar2 + 0x18) = 1;
      __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                  il2cpp_codegen_object_new(_DAT_01ed6b68);
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
      if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
        key.monitor = _StringLiteral_5111;
        key.klass = _StringLiteral_13754;
        value.monitor = in_x4;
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Horse$$WashHorse  @ VA 0xE29518 (file offset 0xE25518)
// il2cpp signature: System_Collections_IEnumerator_o* Horse__WashHorse (Horse_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Horse__WashHorse(Horse_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Horse_<WashHorse>d__9_TypeInfo);
    bRam000000000205a0f2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Horse_<WashHorse>d__9_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Horse.<WashHorse>d__9$$.ctor  @ VA 0xE29578 (file offset 0xE25578)
// il2cpp signature: void Horse__WashHorse_d__9___ctor (Horse__WashHorse_d__9_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse_<WashHorse>d__9___ctor
               (Horse__WashHorse_d__9_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Horse$$CutsceneStopped  @ VA 0xE295A0 (file offset 0xE255A0)
// il2cpp signature: void Horse__CutsceneStopped (Horse_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse__CutsceneStopped
               (Horse_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *gameObject;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  PlayerManager_o *__this_01;
  
  if ((bRam000000000205a0f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5097);
    bRam000000000205a0f3 = 1;
  }
  if ((__this->fields).super.field_0x61 == '\0') {
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((EnemyManager_o *)pIVar1[4].monitor == (EnemyManager_o *)0x0)) goto LAB_00e296ec;
    EnemyManager__Create((EnemyManager_o *)pIVar1[4].monitor,2,1,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       (__this_00 = (__this->fields).directorHorsePenny,
       __this_00 == (UnityEngine_Playables_PlayableDirector_o *)0x0)) goto LAB_00e296ec;
    __this_01 = (PlayerManager_o *)pIVar1[3].monitor;
    gameObject = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 == (PlayerManager_o *)0x0) goto LAB_00e296ec;
    PlayerManager__MoveToObject(__this_01,gameObject,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 == (Il2CppObject *)0x0) ||
       ((PlayerManager_o *)pIVar1[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e296ec;
    PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
  }
  if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cf == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    cRam000000000205a0cf = '\x01';
  }
  if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
    MessageManager__ShowMessageWithDuration
              ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_5097,
               (MethodInfo *)0x0);
    (__this->fields).super.field_0x61 = 0;
    return;
  }
LAB_00e296ec:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Horse$$OnSkipClick  @ VA 0xE296F0 (file offset 0xE256F0)
// il2cpp signature: void Horse__OnSkipClick (Horse_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse__OnSkipClick(Horse_o *__this,MethodInfo *method)

{
  long lVar1;
  int32_t iVar2;
  UnityEngine_Playables_PlayableAsset_o *pUVar3;
  Il2CppObject *pIVar4;
  UnityEngine_GameObject_o *pUVar5;
  UnityEngine_Camera_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  UnityEngine_Playables_PlayableDirector_o *pUVar6;
  PlayerManager_o *__this_01;
  double value;
  
  if ((bRam000000000205a0f4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a0f4 = 1;
    method = extraout_x1;
  }
  lVar1 = _SettingsManager_TypeInfo;
  (__this->fields).super.field_0x61 = 1;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,method);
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
  if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
      (SettingsManager_o *)0x0) {
    iVar2 = SettingsManager__get_CurrentEnemySkin
                      ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                       (MethodInfo *)0x0);
    if (iVar2 == 2) {
      pUVar6 = (__this->fields).directorHorse;
    }
    else {
      pUVar6 = (UnityEngine_Playables_PlayableDirector_o *)(__this->fields).code;
    }
    if ((pUVar6 != (UnityEngine_Playables_PlayableDirector_o *)0x0) &&
       (pUVar3 = UnityEngine_Playables_PlayableDirector__get_playableAsset(pUVar6,(MethodInfo *)0x0)
       , pUVar3 != (UnityEngine_Playables_PlayableAsset_o *)0x0)) {
      value = (double)(*(pUVar3->klass->vtable)._7_get_duration.methodPtr)
                                (pUVar3,(pUVar3->klass->vtable)._7_get_duration.method);
      UnityEngine_Playables_PlayableDirector__set_time(pUVar6,value,(MethodInfo *)0x0);
      pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar4 != (Il2CppObject *)0x0) &&
         ((EnemyManager_o *)pIVar4[4].monitor != (EnemyManager_o *)0x0)) {
        EnemyManager__Create((EnemyManager_o *)pIVar4[4].monitor,2,1,(MethodInfo *)0x0);
        pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar4 != (Il2CppObject *)0x0) &&
           (pUVar6 = (__this->fields).directorHorsePenny,
           pUVar6 != (UnityEngine_Playables_PlayableDirector_o *)0x0)) {
          __this_01 = (PlayerManager_o *)pIVar4[3].monitor;
          pUVar5 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar6,(MethodInfo *)0x0);
          if (__this_01 != (PlayerManager_o *)0x0) {
            PlayerManager__MoveToObject(__this_01,pUVar5,(MethodInfo *)0x0);
            pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar4 != (Il2CppObject *)0x0) &&
               ((PlayerManager_o *)pIVar4[3].monitor != (PlayerManager_o *)0x0)) {
              PlayerManager__SetActive((PlayerManager_o *)pIVar4[3].monitor,true,(MethodInfo *)0x0);
              __this_00 = (__this->fields).cameraHorse;
              if ((__this_00 != (UnityEngine_Camera_o *)0x0) &&
                 (pUVar5 = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
                 pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
                UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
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



// ===== Horse$$.ctor  @ VA 0xE29884 (file offset 0xE25884)
// il2cpp signature: void Horse___ctor (Horse_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse___ctor(Horse_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0f5 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Horse.<>c$$.cctor  @ VA 0xE298E4 (file offset 0xE258E4)
// il2cpp signature: void Horse___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a0f6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Horse_<>c_TypeInfo);
    bRam000000000205a0f6 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Horse_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Horse_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Horse.<>c$$.ctor  @ VA 0xE29940 (file offset 0xE25940)
// il2cpp signature: void Horse___c___ctor (Horse___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse_<>c___ctor(Horse___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Horse.<>c$$<Start>b__7_0  @ VA 0xE29948 (file offset 0xE25948)
// il2cpp signature: bool Horse___c___Start_b__7_0 (Horse___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Horse_<>c__<Start>b__7_0(Horse___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== Horse.<WashHorse>d__9$$System.IDisposable.Dispose  @ VA 0xE29950 (file offset 0xE25950)
// il2cpp signature: void Horse__WashHorse_d__9__System_IDisposable_Dispose (Horse__WashHorse_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse_<WashHorse>d__9__System_IDisposable_Dispose
               (Horse__WashHorse_d__9_o *__this,MethodInfo *method)

{
  return;
}



// ===== Horse.<WashHorse>d__9$$MoveNext  @ VA 0xE29954 (file offset 0xE25954)
// il2cpp signature: bool Horse__WashHorse_d__9__MoveNext (Horse__WashHorse_d__9_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Horse_<WashHorse>d__9__MoveNext(Horse__WashHorse_d__9_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  UnityEngine_Renderer_o *__this_00;
  Il2CppObject *pIVar3;
  UnityEngine_Playables_PlayableDirector_o *__this_01;
  UnityEngine_GameObject_o *sourceObject;
  UnityEngine_WaitForSeconds_o *__this_02;
  MethodInfo_F25B98 *method_00;
  Horse_o *__this_03;
  EventManager_o *__this_04;
  Il2CppClass *__this_05;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  if ((bRam000000000205a0f7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2502);
    bRam000000000205a0f7 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_03 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) && (__this_03 != (Horse_o *)0x0)) {
      __this_05 = pIVar3[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
      if (__this_05 != (Il2CppClass *)0x0) {
        method_00 = (MethodInfo_F25B98 *)0x0;
        AudioManager__Play((AudioManager_o *)__this_05,_StringLiteral_2502,sourceObject,false,
                           (MethodInfo *)0x0);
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
        __this_04 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_04 != (EventManager_o *)0x0)) {
          uStack_24 = 0;
          eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
          eventParam.klass =
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    (__this_04,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10),
                     eventParam,method_00);
          __this_02 = (UnityEngine_WaitForSeconds_o *)
                      il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
          UnityEngine_WaitForSeconds___ctor(__this_02,0.65,(MethodInfo *)0x0);
          (__this->fields).__2__current = (Il2CppObject *)__this_02;
          (__this->fields).__1__state = 1;
          goto LAB_00e29bf4;
        }
      }
    }
  }
  else {
    if (iVar1 != 1) {
LAB_00e29bf4:
      return iVar1 == 0;
    }
    (__this->fields).__1__state = -1;
    if ((__this_03 != (Horse_o *)0x0) &&
       (__this_00 = *(UnityEngine_Renderer_o **)&(__this_03->fields)._isSkip,
       __this_00 != (UnityEngine_Renderer_o *)0x0)) {
      UnityEngine_Renderer__set_material
                (__this_00,(UnityEngine_Material_o *)(__this_03->fields).m_Renderer,
                 (MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar3[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActive((PlayerManager_o *)pIVar3[3].monitor,false,(MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 != (Il2CppObject *)0x0) &&
           ((EnemyManager_o *)pIVar3[4].monitor != (EnemyManager_o *)0x0)) {
          EnemyManager__Remove((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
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
          if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
              (SettingsManager_o *)0x0) {
            iVar2 = SettingsManager__get_CurrentEnemySkin
                              ((SettingsManager_o *)
                               **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),(MethodInfo *)0x0
                              );
            if (iVar2 == 2) {
              __this_01 = (__this_03->fields).directorHorse;
            }
            else {
              __this_01 = (UnityEngine_Playables_PlayableDirector_o *)(__this_03->fields).code;
            }
            if (__this_01 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
              UnityEngine_Playables_PlayableDirector__Play(__this_01,(MethodInfo *)0x0);
              goto LAB_00e29bf4;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Horse.<WashHorse>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE29C10 (file offset 0xE25C10)
// il2cpp signature: Il2CppObject* Horse__WashHorse_d__9__System_Collections_Generic_IEnumerator_System_Object__get_Current (Horse__WashHorse_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Horse_<WashHorse>d__9__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Horse__WashHorse_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Horse.<WashHorse>d__9$$System.Collections.IEnumerator.Reset  @ VA 0xE29C18 (file offset 0xE25C18)
// il2cpp signature: void Horse__WashHorse_d__9__System_Collections_IEnumerator_Reset (Horse__WashHorse_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Horse_<WashHorse>d__9__System_Collections_IEnumerator_Reset
               (Horse__WashHorse_d__9_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Horse_<WashHorse>d__9_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Horse.<WashHorse>d__9$$System.Collections.IEnumerator.get_Current  @ VA 0xE29C50 (file offset 0xE25C50)
// il2cpp signature: Il2CppObject* Horse__WashHorse_d__9__System_Collections_IEnumerator_get_Current (Horse__WashHorse_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Horse_<WashHorse>d__9__System_Collections_IEnumerator_get_Current
          (Horse__WashHorse_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


