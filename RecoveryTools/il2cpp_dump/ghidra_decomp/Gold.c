// Ghidra 11.4.2 decompilation of IL2CPP class Gold from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Gold$$Start  @ VA 0xE31D64 (file offset 0xE2DD64)
// il2cpp signature: void Gold__Start (Gold_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__Start(Gold_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *pPVar1;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  ProgressManager_o *__this_02;
  
  if ((bRam000000000205a161 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a161 = 1;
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
  }
  __this_02 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((__this_00 != (UnityEngine_Object_o *)0x0) &&
     (name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0),
     __this_02 != (ProgressManager_o *)0x0)) {
    pPVar1 = ProgressManager__GetGoldObject(__this_02,name,(MethodInfo *)0x0);
    if ((pPVar1 == (ProgressInfo_o *)0x0) || ((pPVar1->fields)._Taken_k__BackingField == false)) {
      return;
    }
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Gold$$OnApplicationQuit  @ VA 0xE31E50 (file offset 0xE2DE50)
// il2cpp signature: void Gold__OnApplicationQuit (Gold_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__OnApplicationQuit(Gold_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== Gold$$OnEnable  @ VA 0xE31E5C (file offset 0xE2DE5C)
// il2cpp signature: void Gold__OnEnable (Gold_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__OnEnable(Gold_o *__this,MethodInfo *method)

{
  System_Delegate_c *pSVar1;
  Il2CppObject *pIVar2;
  System_Delegate_o *pSVar3;
  System_Delegate_o *a;
  void *pvVar4;
  
  if ((bRam000000000205a162 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Gold_ActivatedGoldsChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a162 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 == (Il2CppObject *)0x0) || (pvVar4 = pIVar2[8].monitor, pvVar4 == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  a = *(System_Delegate_o **)((long)pvVar4 + 0x30);
  pSVar3 = (System_Delegate_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  pSVar3 = System_Delegate__Combine(a,pSVar3,(MethodInfo *)0x0);
  pSVar1 = _DAT_01edb680;
  if (pSVar3 == (System_Delegate_o *)0x0) {
    *(undefined8 *)((long)pvVar4 + 0x30) = 0;
    return;
  }
  if ((pSVar3->klass == _DAT_01edb680) &&
     (*(System_Delegate_o **)((long)pvVar4 + 0x30) = pSVar3, pSVar3->klass == pSVar1)) {
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception();
}



// ===== Gold$$OnDisable  @ VA 0xE31F40 (file offset 0xE2DF40)
// il2cpp signature: void Gold__OnDisable (Gold_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__OnDisable(Gold_o *__this,MethodInfo *method)

{
  System_Delegate_c *pSVar1;
  Il2CppObject *pIVar2;
  System_Delegate_o *pSVar3;
  System_Delegate_o *source;
  void *pvVar4;
  
  if ((bRam000000000205a163 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Gold_ActivatedGoldsChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a163 = 1;
  }
  if ((__this->fields)._isQuitting == false) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) || (pvVar4 = pIVar2[8].monitor, pvVar4 == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    source = *(System_Delegate_o **)((long)pvVar4 + 0x30);
    pSVar3 = (System_Delegate_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    pSVar3 = System_Delegate__Remove(source,pSVar3,(MethodInfo *)0x0);
    pSVar1 = _DAT_01edb680;
    if (pSVar3 != (System_Delegate_o *)0x0) {
      if ((pSVar3->klass == _DAT_01edb680) &&
         (*(System_Delegate_o **)((long)pvVar4 + 0x30) = pSVar3, pSVar3->klass == pSVar1)) {
        return;
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_invalid_cast_exception();
    }
    *(undefined8 *)((long)pvVar4 + 0x30) = 0;
  }
  return;
}



// ===== Gold$$Operate  @ VA 0xE3202C (file offset 0xE2E02C)
// il2cpp signature: void Gold__Operate (Gold_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__Operate(Gold_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *__this_01;
  UnityEngine_GameObject_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo_F25B98 *in_x4;
  ProgressManager_o *__this_03;
  EventManager_o *__this_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  int32_t iStack_34;
  
  if ((bRam000000000205a164 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a164 = 1;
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
  }
  __this_03 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Object_o *)0x0) {
    name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0);
    __this_01 = (ProgressInfo_o *)il2cpp_codegen_object_new(_DAT_01ee0530);
    ProgressInfo___ctor(__this_01,(MethodInfo *)0x0);
    if ((__this_01 != (ProgressInfo_o *)0x0) &&
       ((__this_01->fields)._Taken_k__BackingField = true, __this_03 != (ProgressManager_o *)0x0)) {
      ProgressManager__AddGoldObject(__this_03,name,__this_01,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0d0 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
        cRam000000000205a0d0 = '\x01';
      }
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
          (GeneralProgressManager_o *)0x0) {
        GeneralProgressManager__AddCoins
                  ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),
                   (__this->fields).amount,(MethodInfo *)0x0);
        __this_02 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_02 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_02,false,(MethodInfo *)0x0);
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
            iStack_34 = (__this->fields).amount;
            eventParam.monitor = _Method_EventManager_SendEvent<int>__;
            eventParam.klass =
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (__this_04,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80),
                       eventParam,in_x4);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Gold$$ActivatedGoldsChanged  @ VA 0xE32290 (file offset 0xE2E290)
// il2cpp signature: void Gold__ActivatedGoldsChanged (Gold_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold__ActivatedGoldsChanged(Gold_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *pUVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo_FC8ACC *in_x3;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  int32_t iStack_24;
  
  if ((bRam000000000205a165 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a165 = 1;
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
  }
  if (**(long **)(_DAT_01ee0538 + 0xb8) != 0) {
    pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
              (**(long **)(_DAT_01ee0538 + 0xb8) + 0x38);
    pUVar2 = (UnityEngine_Object_o *)
             UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if ((pUVar2 != (UnityEngine_Object_o *)0x0) &&
       (pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                 UnityEngine_Object__get_name(pUVar2,(MethodInfo *)0x0),
       pSVar4 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
      key.monitor = _Method_System_Collections_Generic_Dictionary<string,_int>_ContainsKey__;
      key.klass = pUVar3;
      bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                        (pSVar4,key,in_x3);
      if (bVar1) {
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
        if (**(long **)(_DAT_01ee0538 + 0xb8) != 0) {
          pSVar4 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                    (**(long **)(_DAT_01ee0538 + 0xb8) + 0x38);
          pUVar2 = (UnityEngine_Object_o *)
                   UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if ((pUVar2 != (UnityEngine_Object_o *)0x0) &&
             (pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       UnityEngine_Object__get_name(pUVar2,(MethodInfo *)0x0),
             pSVar4 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
            key_00.monitor = &iStack_24;
            key_00.klass = pUVar3;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                      (pSVar4,key_00,
                       _Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
            (__this->fields).amount = iStack_24;
            return;
          }
        }
      }
      else {
        __this_00 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Gold$$.ctor  @ VA 0xE32438 (file offset 0xE2E438)
// il2cpp signature: void Gold___ctor (Gold_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Gold___ctor(Gold_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


