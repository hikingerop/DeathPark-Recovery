// Ghidra 11.4.2 decompilation of IL2CPP class ProgressManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ProgressManager$$get_Instance  @ VA 0xE70200 (file offset 0xE6C200)
// il2cpp signature: ProgressManager_o* ProgressManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressManager_o * ProgressManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a3ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a3ee = 1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
}



// ===== ProgressManager$$set_Instance  @ VA 0xE70258 (file offset 0xE6C258)
// il2cpp signature: void ProgressManager__set_Instance (ProgressManager_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__set_Instance(ProgressManager_o *value,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a3ef = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  **(undefined8 **)(_DAT_01ee0538 + 0xb8) = value;
  return;
}



// ===== ProgressManager$$get_PlayerInfo  @ VA 0xE702B4 (file offset 0xE6C2B4)
// il2cpp signature: PlayerProgress_o* ProgressManager__get_PlayerInfo (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PlayerProgress_o * ProgressManager__get_PlayerInfo(ProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._PlayerInfo_k__BackingField;
}



// ===== ProgressManager$$set_PlayerInfo  @ VA 0xE702BC (file offset 0xE6C2BC)
// il2cpp signature: void ProgressManager__set_PlayerInfo (ProgressManager_o* __this, PlayerProgress_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__set_PlayerInfo
               (ProgressManager_o *__this,PlayerProgress_o *value,MethodInfo *method)

{
  (__this->fields)._PlayerInfo_k__BackingField = value;
  return;
}



// ===== ProgressManager$$get_ActivatedGolds  @ VA 0xE702C4 (file offset 0xE6C2C4)
// il2cpp signature: System_Collections_Generic_Dictionary_string__int__o* ProgressManager__get_ActivatedGolds (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_string__int__o *
ProgressManager__get_ActivatedGolds(ProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._ActivatedGolds_k__BackingField;
}



// ===== ProgressManager$$set_ActivatedGolds  @ VA 0xE702CC (file offset 0xE6C2CC)
// il2cpp signature: void ProgressManager__set_ActivatedGolds (ProgressManager_o* __this, System_Collections_Generic_Dictionary_string__int__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__set_ActivatedGolds
               (ProgressManager_o *__this,
               System_Collections_Generic_Dictionary_string__int__o *value,MethodInfo *method)

{
  (__this->fields)._ActivatedGolds_k__BackingField = value;
  return;
}



// ===== ProgressManager$$get_GoldFilledLevels  @ VA 0xE702D4 (file offset 0xE6C2D4)
// il2cpp signature: System_Collections_Generic_List_LevelInfo__o* ProgressManager__get_GoldFilledLevels (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_LevelInfo__o *
ProgressManager__get_GoldFilledLevels(ProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._GoldFilledLevels_k__BackingField;
}



// ===== ProgressManager$$set_GoldFilledLevels  @ VA 0xE702DC (file offset 0xE6C2DC)
// il2cpp signature: void ProgressManager__set_GoldFilledLevels (ProgressManager_o* __this, System_Collections_Generic_List_LevelInfo__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__set_GoldFilledLevels
               (ProgressManager_o *__this,System_Collections_Generic_List_LevelInfo__o *value,
               MethodInfo *method)

{
  (__this->fields)._GoldFilledLevels_k__BackingField = value;
  return;
}



// ===== ProgressManager$$.ctor  @ VA 0xE702E4 (file offset 0xE6C2E4)
// il2cpp signature: void ProgressManager___ctor (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager___ctor(ProgressManager_o *__this,MethodInfo *method)

{
  MethodInfo *method_00;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  ProgressManager__Init(__this,method_00);
  return;
}



// ===== ProgressManager$$Init  @ VA 0xE70300 (file offset 0xE6C300)
// il2cpp signature: void ProgressManager__Init (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__Init(ProgressManager_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  System_Collections_Generic_Dictionary_string__ProgressInfo__o *pSVar2;
  System_Collections_Generic_Dictionary_string__int__o *__this_00;
  System_Collections_Generic_List_T__o *__this_01;
  PlayerProgress_o *__this_02;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b80);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b30);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LevelInfo>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9030);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0210);
    bRam000000000205a3f0 = 1;
    method = extraout_x1;
  }
  pSVar2 = (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)
           il2cpp_codegen_object_new(_DAT_01ed6b80,method);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,
             _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>__ctor__);
  uVar1 = _DAT_01ed6b80;
  (__this->fields)._inventoryObjects = pSVar2;
  pSVar2 = (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)
           il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,
             _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>__ctor__);
  uVar1 = _DAT_01ed6b80;
  (__this->fields)._interactableObjects = pSVar2;
  pSVar2 = (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)
           il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,
             _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>__ctor__);
  uVar1 = _DAT_01ed6b80;
  (__this->fields)._screamers = pSVar2;
  pSVar2 = (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)
           il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,
             _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>__ctor__);
  uVar1 = _DAT_01ed6b30;
  (__this->fields)._gold = pSVar2;
  __this_00 = (System_Collections_Generic_Dictionary_string__int__o *)
              il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             _Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
  uVar1 = _DAT_01ed9030;
  (__this->fields)._ActivatedGolds_k__BackingField = __this_00;
  __this_01 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this_01,_Method_System_Collections_Generic_List<LevelInfo>__ctor__);
  uVar1 = _DAT_01ee0210;
  (__this->fields)._GoldFilledLevels_k__BackingField =
       (System_Collections_Generic_List_LevelInfo__o *)__this_01;
  __this_02 = (PlayerProgress_o *)il2cpp_codegen_object_new(uVar1);
  PlayerProgress___ctor(__this_02,(MethodInfo *)0x0);
  (__this->fields)._PlayerInfo_k__BackingField = __this_02;
  return;
}



// ===== ProgressManager$$LoadProgress  @ VA 0xE70478 (file offset 0xE6C478)
// il2cpp signature: void ProgressManager__LoadProgress (ProgressManager_o* progress, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__LoadProgress(ProgressManager_o *progress,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a3f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a3f1 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a4fb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a4fb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  **(undefined8 **)(_DAT_01ee0538 + 0xb8) = progress;
  return;
}



// ===== ProgressManager$$RestartGame  @ VA 0xE70504 (file offset 0xE6C504)
// il2cpp signature: void ProgressManager__RestartGame (ProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__RestartGame(ProgressManager_o *__this,MethodInfo *method)

{
  ProgressManager__Init(__this,method);
  return;
}



// ===== ProgressManager$$GetInventoryObject  @ VA 0xE70508 (file offset 0xE6C508)
// il2cpp signature: ProgressInfo_o* ProgressManager__GetInventoryObject (ProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressInfo_o *
ProgressManager__GetInventoryObject
          (ProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  ProgressInfo_o *pPVar1;
  MethodInfo *in_x3;
  
  pPVar1 = ProgressManager__GetProgressInfo(__this,(__this->fields)._inventoryObjects,name,in_x3);
  return pPVar1;
}



// ===== ProgressManager$$GetProgressInfo  @ VA 0xE70518 (file offset 0xE6C518)
// il2cpp signature: ProgressInfo_o* ProgressManager__GetProgressInfo (ProgressManager_o* __this, System_Collections_Generic_Dictionary_string__ProgressInfo__o* list, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressInfo_o *
ProgressManager__GetProgressInfo
          (ProgressManager_o *__this,
          System_Collections_Generic_Dictionary_string__ProgressInfo__o *list,System_String_o *name,
          MethodInfo *method)

{
  bool bVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  ProgressInfo_o *pPStack_28;
  
  if ((bRam000000000205a3f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_ContainsKey__);
    __this = (ProgressManager_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&
                        Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_get_Item__
                       );
    bRam000000000205a3f2 = 1;
  }
  if (list != (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key,
                       (MethodInfo_FC8ACC *)method);
    if (bVar1) {
      key_00.monitor = &pPStack_28;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key_00,
                 _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_get_Item__);
    }
    else {
      pPStack_28 = (ProgressInfo_o *)0x0;
    }
    return pPStack_28;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== ProgressManager$$AddInventoryObject  @ VA 0xE705B4 (file offset 0xE6C5B4)
// il2cpp signature: void ProgressManager__AddInventoryObject (ProgressManager_o* __this, System_String_o* name, ProgressInfo_o* info, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__AddInventoryObject
               (ProgressManager_o *__this,System_String_o *name,ProgressInfo_o *info,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  ProgressManager__AddProgressInfo(__this,(__this->fields)._inventoryObjects,name,info,in_x4);
  return;
}



// ===== ProgressManager$$AddProgressInfo  @ VA 0xE705C8 (file offset 0xE6C5C8)
// il2cpp signature: void ProgressManager__AddProgressInfo (ProgressManager_o* __this, System_Collections_Generic_Dictionary_string__ProgressInfo__o* list, System_String_o* name, ProgressInfo_o* info, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__AddProgressInfo
               (ProgressManager_o *__this,
               System_Collections_Generic_Dictionary_string__ProgressInfo__o *list,
               System_String_o *name,ProgressInfo_o *info,MethodInfo *method)

{
  bool bVar1;
  MethodInfo_FC8ACC *method_00;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  
  method_00 = (MethodInfo_FC8ACC *)info;
  if ((bRam000000000205a3f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_ContainsKey__);
    __this = (ProgressManager_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&
                        Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_set_Item__
                       );
    bRam000000000205a3f3 = 1;
  }
  if (list != (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key,method_00);
    if (bVar1) {
      key_00.monitor = info;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
      value.monitor = method;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_set_Item__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key_00,value,
                 (MethodInfo_FC7F20 *)in_x5);
      return;
    }
    key_01.monitor = info;
    key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
    value_00.monitor = method;
    value_00.klass = _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key_01,value_00,in_x5);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== ProgressManager$$GetInteractableObject  @ VA 0xE7068C (file offset 0xE6C68C)
// il2cpp signature: ProgressInfo_o* ProgressManager__GetInteractableObject (ProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressInfo_o *
ProgressManager__GetInteractableObject
          (ProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  ProgressInfo_o *pPVar1;
  MethodInfo *in_x3;
  
  pPVar1 = ProgressManager__GetProgressInfo(__this,(__this->fields)._interactableObjects,name,in_x3)
  ;
  return pPVar1;
}



// ===== ProgressManager$$AddInteractableObject  @ VA 0xE7069C (file offset 0xE6C69C)
// il2cpp signature: void ProgressManager__AddInteractableObject (ProgressManager_o* __this, System_String_o* name, ProgressInfo_o* info, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__AddInteractableObject
               (ProgressManager_o *__this,System_String_o *name,ProgressInfo_o *info,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  ProgressManager__AddProgressInfo(__this,(__this->fields)._interactableObjects,name,info,in_x4);
  return;
}



// ===== ProgressManager$$RemoveInteractableObject  @ VA 0xE706B0 (file offset 0xE6C6B0)
// il2cpp signature: void ProgressManager__RemoveInteractableObject (ProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__RemoveInteractableObject
               (ProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  MethodInfo *in_x3;
  
  ProgressManager__RemoveItem(__this,(__this->fields)._interactableObjects,name,in_x3);
  return;
}



// ===== ProgressManager$$RemoveItem  @ VA 0xE706C0 (file offset 0xE6C6C0)
// il2cpp signature: void ProgressManager__RemoveItem (ProgressManager_o* __this, System_Collections_Generic_Dictionary_string__ProgressInfo__o* list, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__RemoveItem
               (ProgressManager_o *__this,
               System_Collections_Generic_Dictionary_string__ProgressInfo__o *list,
               System_String_o *name,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  
  if ((bRam000000000205a3f4 & 1) == 0) {
    __this = (ProgressManager_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_Remove__
                       );
    bRam000000000205a3f4 = 1;
  }
  if (list != (System_Collections_Generic_Dictionary_string__ProgressInfo__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<string,_ProgressInfo>_Remove__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)name;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Remove
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)list,key,
               (MethodInfo_FCB72C *)method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== ProgressManager$$GetScreamerObject  @ VA 0xE70718 (file offset 0xE6C718)
// il2cpp signature: ProgressInfo_o* ProgressManager__GetScreamerObject (ProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressInfo_o *
ProgressManager__GetScreamerObject
          (ProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  ProgressInfo_o *pPVar1;
  MethodInfo *in_x3;
  
  pPVar1 = ProgressManager__GetProgressInfo(__this,(__this->fields)._screamers,name,in_x3);
  return pPVar1;
}



// ===== ProgressManager$$AddScreamerObject  @ VA 0xE70728 (file offset 0xE6C728)
// il2cpp signature: void ProgressManager__AddScreamerObject (ProgressManager_o* __this, System_String_o* name, ProgressInfo_o* info, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__AddScreamerObject
               (ProgressManager_o *__this,System_String_o *name,ProgressInfo_o *info,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  ProgressManager__AddProgressInfo(__this,(__this->fields)._screamers,name,info,in_x4);
  return;
}



// ===== ProgressManager$$GetGoldObject  @ VA 0xE7073C (file offset 0xE6C73C)
// il2cpp signature: ProgressInfo_o* ProgressManager__GetGoldObject (ProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ProgressInfo_o *
ProgressManager__GetGoldObject(ProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  ProgressInfo_o *pPVar1;
  MethodInfo *in_x3;
  
  pPVar1 = ProgressManager__GetProgressInfo(__this,(__this->fields)._gold,name,in_x3);
  return pPVar1;
}



// ===== ProgressManager$$AddGoldObject  @ VA 0xE7074C (file offset 0xE6C74C)
// il2cpp signature: void ProgressManager__AddGoldObject (ProgressManager_o* __this, System_String_o* name, ProgressInfo_o* info, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager__AddGoldObject
               (ProgressManager_o *__this,System_String_o *name,ProgressInfo_o *info,
               MethodInfo *method)

{
  MethodInfo *in_x4;
  
  ProgressManager__AddProgressInfo(__this,(__this->fields)._gold,name,info,in_x4);
  return;
}



// ===== ProgressManager$$.cctor  @ VA 0xE70760 (file offset 0xE6C760)
// il2cpp signature: void ProgressManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ProgressManager___cctor(MethodInfo *method)

{
  ProgressManager_o *__this;
  MethodInfo *method_00;
  
  if ((bRam000000000205a3f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a3f5 = 1;
  }
  __this = (ProgressManager_o *)il2cpp_codegen_object_new(_DAT_01ee0538);
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  ProgressManager__Init(__this,method_00);
  **(undefined8 **)(_DAT_01ee0538 + 0xb8) = __this;
  return;
}


