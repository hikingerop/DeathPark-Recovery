// Ghidra 11.4.2 decompilation of IL2CPP class MedicineRoom from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MedicineRoom$$Start  @ VA 0xE37C18 (file offset 0xE33C18)
// il2cpp signature: void MedicineRoom__Start (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__Start(MedicineRoom_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *pSVar1;
  MethodInfo *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *pUVar2;
  
  if ((bRam000000000205a1a7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MedicineRoom_CutsceneStopped__);
    bRam000000000205a1a7 = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).director;
  pSVar1 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (pUVar2 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(pUVar2,pSVar1,(MethodInfo *)0x0);
    pUVar2 = (__this->fields).directorPenny;
    pSVar1 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pUVar2 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
      UnityEngine_Playables_PlayableDirector__add_stopped(pUVar2,pSVar1,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineRoom$$OnApplicationQuit  @ VA 0xE37CDC (file offset 0xE33CDC)
// il2cpp signature: void MedicineRoom__OnApplicationQuit (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__OnApplicationQuit(MedicineRoom_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== MedicineRoom$$OnEnable  @ VA 0xE37CE8 (file offset 0xE33CE8)
// il2cpp signature: void MedicineRoom__OnEnable (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__OnEnable(MedicineRoom_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a1a8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MedicineRoom_OnAfterTakeItem__);
    bRam000000000205a1a8 = 1;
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



// ===== MedicineRoom$$OnDisable  @ VA 0xE37E28 (file offset 0xE33E28)
// il2cpp signature: void MedicineRoom__OnDisable (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__OnDisable(MedicineRoom_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a1a9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MedicineRoom_OnAfterTakeItem__);
    bRam000000000205a1a9 = 1;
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



// ===== MedicineRoom$$OnAfterTakeItem  @ VA 0xE37F80 (file offset 0xE33F80)
// il2cpp signature: void MedicineRoom__OnAfterTakeItem (MedicineRoom_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__OnAfterTakeItem(MedicineRoom_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *pIVar3;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  MethodInfo *method_00;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a1aa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_MedicineRoom_<>c_<OnAfterTakeItem>b__9_0__);
    il2cpp_codegen_initialize_runtime_metadata(&MedicineRoom_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6403);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8282);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6402);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    bRam000000000205a1aa = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Inequality((item->fields).name,_StringLiteral_8282,(MethodInfo *)0x0);
    if ((bVar1) &&
       (bVar1 = System_String__op_Inequality
                          ((item->fields).name,_StringLiteral_6402,(MethodInfo *)0x0), bVar1)) {
      return;
    }
    bVar1 = System_String__op_Equality((item->fields).name,_StringLiteral_8282,(MethodInfo *)0x0);
    if (bVar1) {
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[4].klass == (Il2CppClass *)0x0))
      goto LAB_00e382c0;
      source = (System_Collections_Generic_IEnumerable_TSource__o *)
               ((pIVar3[4].klass)->_1).byval_arg.data;
      if (*(int *)(_MedicineRoom_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = *(System_Func_TSource__bool__o **)
                   (*(long *)(_MedicineRoom_<>c_TypeInfo + 0xb8) + 8);
      if (predicate == (System_Func_TSource__bool__o *)0x0) {
        if (*(int *)(_MedicineRoom_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__bool__o **)(*(long *)(_MedicineRoom_<>c_TypeInfo + 0xb8) + 8) =
             predicate;
      }
      bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        (source,predicate,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
      if (bVar1) {
        return;
      }
    }
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar3[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActive((PlayerManager_o *)pIVar3[3].monitor,false,(MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 != (Il2CppObject *)0x0) &&
         ((EnemyManager_o *)pIVar3[4].monitor != (EnemyManager_o *)0x0)) {
        EnemyManager__Remove((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
        routine = MedicineRoom__StartFreezing(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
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
                             **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),(MethodInfo *)0x0);
          if (iVar2 == 2) {
            __this_00 = (__this->fields).directorPenny;
          }
          else {
            __this_00 = (__this->fields).director;
          }
          if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
            UnityEngine_Playables_PlayableDirector__Play(__this_00,(MethodInfo *)0x0);
            __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                        il2cpp_codegen_object_new(_DAT_01ed6b68);
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                      (__this_01,
                       _Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
            if (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
              key.monitor = _StringLiteral_6403;
              key.klass = _StringLiteral_13754;
              value.monitor = in_x4;
              value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
              System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                        (__this_01,key,value,in_x5);
              UnityEngine_Analytics_Analytics__CustomEvent
                        (_StringLiteral_3170,
                         (System_Collections_Generic_IDictionary_string__object__o *)__this_01,
                         (MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e382c0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineRoom$$StartFreezing  @ VA 0xE382C4 (file offset 0xE342C4)
// il2cpp signature: System_Collections_IEnumerator_o* MedicineRoom__StartFreezing (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MedicineRoom__StartFreezing(MedicineRoom_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1ab & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineRoom_<StartFreezing>d__10_TypeInfo);
    bRam000000000205a1ab = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_MedicineRoom_<StartFreezing>d__10_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== MedicineRoom.<StartFreezing>d__10$$.ctor  @ VA 0xE38324 (file offset 0xE34324)
// il2cpp signature: void MedicineRoom__StartFreezing_d__10___ctor (MedicineRoom__StartFreezing_d__10_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom_<StartFreezing>d__10___ctor
               (MedicineRoom__StartFreezing_d__10_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MedicineRoom$$CutsceneStopped  @ VA 0xE3834C (file offset 0xE3434C)
// il2cpp signature: void MedicineRoom__CutsceneStopped (MedicineRoom_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom__CutsceneStopped
               (MedicineRoom_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *gameObject;
  UnityEngine_Camera_o *__this_00;
  PlayerManager_o *__this_01;
  
  if ((bRam000000000205a1ac & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1ac = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     (__this_00 = (__this->fields).medRoomCamera, __this_00 != (UnityEngine_Camera_o *)0x0)) {
    __this_01 = (PlayerManager_o *)pIVar1[3].monitor;
    gameObject = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 != (PlayerManager_o *)0x0) {
      PlayerManager__MoveToObject(__this_01,gameObject,(MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__SetActive((PlayerManager_o *)pIVar1[3].monitor,true,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar1 != (Il2CppObject *)0x0) &&
           ((EnemyManager_o *)pIVar1[4].monitor != (EnemyManager_o *)0x0)) {
          EnemyManager__Create((EnemyManager_o *)pIVar1[4].monitor,3,2,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MedicineRoom$$.ctor  @ VA 0xE38408 (file offset 0xE34408)
// il2cpp signature: void MedicineRoom___ctor (MedicineRoom_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom___ctor(MedicineRoom_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MedicineRoom.<>c$$.cctor  @ VA 0xE38410 (file offset 0xE34410)
// il2cpp signature: void MedicineRoom___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a1ad & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MedicineRoom_<>c_TypeInfo);
    bRam000000000205a1ad = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_MedicineRoom_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_MedicineRoom_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== MedicineRoom.<>c$$.ctor  @ VA 0xE3846C (file offset 0xE3446C)
// il2cpp signature: void MedicineRoom___c___ctor (MedicineRoom___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom_<>c___ctor(MedicineRoom___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MedicineRoom.<>c$$<OnAfterTakeItem>b__9_0  @ VA 0xE38474 (file offset 0xE34474)
// il2cpp signature: bool MedicineRoom___c___OnAfterTakeItem_b__9_0 (MedicineRoom___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineRoom_<>c__<OnAfterTakeItem>b__9_0
               (MedicineRoom___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1ae & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6400);
    __this = (MedicineRoom___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6402);
    bRam000000000205a1ae = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_6400,(MethodInfo *)0x0);
    if (bVar1) {
      return true;
    }
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_6402,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== MedicineRoom.<StartFreezing>d__10$$System.IDisposable.Dispose  @ VA 0xE38500 (file offset 0xE34500)
// il2cpp signature: void MedicineRoom__StartFreezing_d__10__System_IDisposable_Dispose (MedicineRoom__StartFreezing_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom_<StartFreezing>d__10__System_IDisposable_Dispose
               (MedicineRoom__StartFreezing_d__10_o *__this,MethodInfo *method)

{
  return;
}



// ===== MedicineRoom.<StartFreezing>d__10$$MoveNext  @ VA 0xE38504 (file offset 0xE34504)
// il2cpp signature: bool MedicineRoom__StartFreezing_d__10__MoveNext (MedicineRoom__StartFreezing_d__10_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MedicineRoom_<StartFreezing>d__10__MoveNext
               (MedicineRoom__StartFreezing_d__10_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  Il2CppObject *pIVar2;
  UnityEngine_WaitForSeconds_o *__this_01;
  MethodInfo *extraout_x1;
  MedicineRoom_o *pMVar3;
  
  if ((bRam000000000205a1af & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15769);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6017);
    bRam000000000205a1af = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15769,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_01,3.43,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pMVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pMVar3 != (MedicineRoom_o *)0x0) &&
       (__this_00 = (pMVar3->fields).freezingTrigger, __this_00 != (UnityEngine_GameObject_o *)0x0))
    {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[7].klass != (Il2CppClass *)0x0)) {
        SoundManager__Play((SoundManager_o *)pIVar2[7].klass,_StringLiteral_6017,(MethodInfo *)0x0);
        goto LAB_00e3862c;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e3862c:
  return iVar1 == 0;
}



// ===== MedicineRoom.<StartFreezing>d__10$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE38644 (file offset 0xE34644)
// il2cpp signature: Il2CppObject* MedicineRoom__StartFreezing_d__10__System_Collections_Generic_IEnumerator_System_Object__get_Current (MedicineRoom__StartFreezing_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineRoom_<StartFreezing>d__10__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MedicineRoom__StartFreezing_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MedicineRoom.<StartFreezing>d__10$$System.Collections.IEnumerator.Reset  @ VA 0xE3864C (file offset 0xE3464C)
// il2cpp signature: void MedicineRoom__StartFreezing_d__10__System_Collections_IEnumerator_Reset (MedicineRoom__StartFreezing_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MedicineRoom_<StartFreezing>d__10__System_Collections_IEnumerator_Reset
               (MedicineRoom__StartFreezing_d__10_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MedicineRoom_<StartFreezing>d__10_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MedicineRoom.<StartFreezing>d__10$$System.Collections.IEnumerator.get_Current  @ VA 0xE38684 (file offset 0xE34684)
// il2cpp signature: Il2CppObject* MedicineRoom__StartFreezing_d__10__System_Collections_IEnumerator_get_Current (MedicineRoom__StartFreezing_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MedicineRoom_<StartFreezing>d__10__System_Collections_IEnumerator_get_Current
          (MedicineRoom__StartFreezing_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


