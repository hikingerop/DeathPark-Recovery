// Ghidra 11.4.2 decompilation of IL2CPP class Lock from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Lock$$Start  @ VA 0xE2A4A4 (file offset 0xE264A4)
// il2cpp signature: void Lock__Start (Lock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock__Start(Lock_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_EventHandler_o *pSVar2;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *pMVar3;
  Chain_o *pCVar4;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a100 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd580);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Lock_ChainOn__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Lock_<>c_<Start>b__8_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Lock_<>c_TypeInfo);
    bRam000000000205a100 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  pCVar4 = (__this->fields).chainBoat;
  pSVar2 = (System_EventHandler_o *)il2cpp_codegen_object_new(_DAT_01edd580);
  pMVar3 = _Method_Lock_ChainOn__;
  System_EventHandler___ctor();
  if (pCVar4 != (Chain_o *)0x0) {
    Chain__add_ChainOn(pCVar4,pSVar2,pMVar3);
    pCVar4 = (__this->fields).chainDoor;
    pSVar2 = (System_EventHandler_o *)il2cpp_codegen_object_new(_DAT_01edd580);
    pMVar3 = _Method_Lock_ChainOn__;
    System_EventHandler___ctor();
    if (pCVar4 != (Chain_o *)0x0) {
      Chain__add_ChainOn(pCVar4,pSVar2,pMVar3);
      source = (__this->fields).super.usedList;
      if (*(int *)(_Lock_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Lock_<>c_TypeInfo + 0xb8) + 8);
      if (predicate == (System_Func_TSource__bool__o *)0x0) {
        if (*(int *)(_Lock_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__bool__o **)(*(long *)(_Lock_<>c_TypeInfo + 0xb8) + 8) = predicate;
      }
      bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                         _Method_System_Linq_Enumerable_All<bool>__);
      if (bVar1) {
        Lock__ActivateLock(__this,method_00);
        return;
      }
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lock$$ActivateLock  @ VA 0xE2A654 (file offset 0xE26654)
// il2cpp signature: void Lock__ActivateLock (Lock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock__ActivateLock(Lock_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  long lVar2;
  
  if ((bRam000000000205a103 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a103 = 1;
  }
  pUVar1 = (__this->fields).chainLong;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).lockChain;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      pUVar1 = (__this->fields).chainFull;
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
      if (((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
          (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) &&
         (pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar1,*(char *)(lVar2 + 0x1e) == '\0',(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Lock$$Operate  @ VA 0xE2A734 (file offset 0xE26734)
// il2cpp signature: bool Lock__Operate (Lock_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Lock__Operate(Lock_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  System_String_o *name;
  MethodInfo *method_00;
  System_Boolean_array *pSVar4;
  Chain_o *__this_00;
  ProgressManager_o *__this_01;
  Il2CppClass *__this_02;
  
  if ((bRam000000000205a101 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6229);
    bRam000000000205a101 = 1;
  }
  pUVar2 = (__this->fields).chainShort;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if (!bVar1) {
      return false;
    }
    pUVar2 = (__this->fields).chainLong;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
      if (!bVar1) {
        return false;
      }
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar3 != (Il2CppObject *)0x0) {
        __this_02 = pIVar3[5].klass;
        pUVar2 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_02 != (Il2CppClass *)0x0) {
          AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_6229,pUVar2,false,
                             (MethodInfo *)0x0);
          Lock__ActivateLock(__this,method_00);
          pSVar4 = (__this->fields).super.usedList;
          if (pSVar4 != (System_Boolean_array *)0x0) {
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
            __this_00 = (__this->fields).chainDoor;
            if (__this_00 != (Chain_o *)0x0) {
              __this_01 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
              name = UnityEngine_Object__get_name
                               ((UnityEngine_Object_o *)__this_00,(MethodInfo *)0x0);
              if (__this_01 != (ProgressManager_o *)0x0) {
                ProgressManager__RemoveInteractableObject(__this_01,name,(MethodInfo *)0x0);
                return true;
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



// ===== Lock$$ChainOn  @ VA 0xE2A8A4 (file offset 0xE268A4)
// il2cpp signature: void Lock__ChainOn (Lock_o* __this, Il2CppObject* sender, System_EventArgs_o* e, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock__ChainOn(Lock_o *__this,Il2CppObject *sender,System_EventArgs_o *e,MethodInfo *method)

{
  int iVar1;
  int iVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_Collider_o *pUStack_18;
  
  if ((bRam000000000205a102 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    bRam000000000205a102 = 1;
  }
  iVar2 = *(int *)&(__this->fields).super.field_0x64;
  iVar1 = (__this->fields)._activeChains + 1;
  (__this->fields)._activeChains = iVar1;
  if (iVar1 == iVar2) {
    UVar3 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    if (pUStack_18 == (UnityEngine_Collider_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(0,UVar3.monitor);
    }
    UnityEngine_Collider__set_enabled(pUStack_18,true,(MethodInfo *)0x0);
  }
  return;
}



// ===== Lock$$.ctor  @ VA 0xE2A920 (file offset 0xE26920)
// il2cpp signature: void Lock___ctor (Lock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock___ctor(Lock_o *__this,MethodInfo *method)

{
  long lVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a104 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a104 = 1;
    method = extraout_x1;
  }
  lVar1 = _DAT_01eded50;
  *(undefined4 *)&(__this->fields).super.field_0x64 = 2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Lock.<>c$$.cctor  @ VA 0xE2A988 (file offset 0xE26988)
// il2cpp signature: void Lock___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a105 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Lock_<>c_TypeInfo);
    bRam000000000205a105 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Lock_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Lock_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Lock.<>c$$.ctor  @ VA 0xE2A9E4 (file offset 0xE269E4)
// il2cpp signature: void Lock___c___ctor (Lock___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Lock_<>c___ctor(Lock___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Lock.<>c$$<Start>b__8_0  @ VA 0xE2A9EC (file offset 0xE269EC)
// il2cpp signature: bool Lock___c___Start_b__8_0 (Lock___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Lock_<>c__<Start>b__8_0(Lock___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


