// Ghidra 11.4.2 decompilation of IL2CPP class DogFood from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DogFood$$Start  @ VA 0xE1C658 (file offset 0xE18658)
// il2cpp signature: void DogFood__Start (DogFood_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogFood__Start(DogFood_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *method_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a035 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_DogFood_<>c_<Start>b__2_0__);
    il2cpp_codegen_initialize_runtime_metadata(&DogFood_<>c_TypeInfo);
    bRam000000000205a035 = 1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,(MethodInfo *)0x0);
  source = (__this->fields).super.usedList;
  if (*(int *)(_DogFood_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_DogFood_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_DogFood_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_DogFood_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    DogFood__DeactivateDog(__this,method_00);
    return;
  }
  return;
}



// ===== DogFood$$DeactivateDog  @ VA 0xE1C780 (file offset 0xE18780)
// il2cpp signature: void DogFood__DeactivateDog (DogFood_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogFood__DeactivateDog(DogFood_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields).EnterTrigger;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DogFood$$Operate  @ VA 0xE1C79C (file offset 0xE1879C)
// il2cpp signature: bool DogFood__Operate (DogFood_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DogFood__Operate(DogFood_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  System_Boolean_array *pSVar4;
  Il2CppClass *__this_00;
  UnityEngine_AudioSource_o *pUStack_28;
  
  if ((bRam000000000205a036 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3978);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4766);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6402);
    bRam000000000205a036 = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((item->fields).name,_StringLiteral_6402,(MethodInfo *)0x0);
    if (bVar1) {
      pSVar4 = (__this->fields).super.usedList;
      if (pSVar4 == (System_Boolean_array *)0x0) goto LAB_00e1c944;
      if ((int)pSVar4->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar4->m_Items[0] = true;
      DogFood__DeactivateDog(__this,method_00);
    }
    else {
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
      if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) == (MessageManager_o *)0x0)
      goto LAB_00e1c944;
      MessageManager__ShowMessageWithDuration
                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_4766,
                 (MethodInfo *)0x0);
    }
    pUVar2 = (__this->fields).dogHouse;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      if (pUStack_28 != (UnityEngine_AudioSource_o *)0x0) {
        UnityEngine_AudioSource__Stop(pUStack_28,(MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar3 != (Il2CppObject *)0x0) {
          __this_00 = pIVar3[5].klass;
          pUVar2 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (__this_00 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_3978,pUVar2,false,
                               (MethodInfo *)0x0);
            return true;
          }
        }
      }
    }
  }
LAB_00e1c944:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DogFood$$.ctor  @ VA 0xE1C94C (file offset 0xE1894C)
// il2cpp signature: void DogFood___ctor (DogFood_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogFood___ctor(DogFood_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a037 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a037 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  InteractWithInventoryItem___ctor((InteractWithInventoryItem_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== DogFood.<>c$$.cctor  @ VA 0xE1C9A4 (file offset 0xE189A4)
// il2cpp signature: void DogFood___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogFood_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a038 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DogFood_<>c_TypeInfo);
    bRam000000000205a038 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_DogFood_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DogFood_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== DogFood.<>c$$.ctor  @ VA 0xE1CA00 (file offset 0xE18A00)
// il2cpp signature: void DogFood___c___ctor (DogFood___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DogFood_<>c___ctor(DogFood___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== DogFood.<>c$$<Start>b__2_0  @ VA 0xE1CA08 (file offset 0xE18A08)
// il2cpp signature: bool DogFood___c___Start_b__2_0 (DogFood___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DogFood_<>c__<Start>b__2_0(DogFood___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


