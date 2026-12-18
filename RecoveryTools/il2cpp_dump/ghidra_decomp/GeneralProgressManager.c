// Ghidra 11.4.2 decompilation of IL2CPP class GeneralProgressManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GeneralProgressManager$$get_AllJacks  @ VA 0xE53450 (file offset 0xE4F450)
// il2cpp signature: bool GeneralProgressManager__get_AllJacks (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager__get_AllJacks(GeneralProgressManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *pSVar1;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a354 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Collections_Generic_List<string>_get_Count__);
    bRam000000000205a354 = 1;
  }
  pSVar1 = (__this->fields)._jacks;
  if (pSVar1 != (System_Collections_Generic_List_string__o *)0x0) {
    return (pSVar1->fields)._size == 0xd;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar2._0_8_,auVar2._8_8_);
}



// ===== GeneralProgressManager$$GetShellsCount  @ VA 0xE5C4F4 (file offset 0xE584F4)
// il2cpp signature: int32_t GeneralProgressManager__GetShellsCount (GeneralProgressManager_o* __this, int32_t type, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GeneralProgressManager__GetShellsCount
                  (GeneralProgressManager_o *__this,int32_t type,MethodInfo *method)

{
  undefined8 uVar1;
  int32_t iVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Collections_Generic_List_WeaponInfo__o *source_00;
  System_Func_TSource__int__o *selector;
  
  if ((bRam000000000205a360 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Sum<WeaponInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Where<WeaponInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7dd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7dd8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c_<GetShellsCount>b__29_1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c__DisplayClass29_0_<GetShellsCount>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&GeneralProgressManager_<>c__DisplayClass29_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&GeneralProgressManager_<>c_TypeInfo);
    bRam000000000205a360 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GeneralProgressManager_<>c__DisplayClass29_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = _DAT_01ed7dd0;
  if (__this_00 != (Il2CppObject *)0x0) {
    source_00 = (__this->fields)._weapons;
    *(int32_t *)&__this_00[1].klass = type;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    source = System_Linq_Enumerable__Where<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,predicate,
                        _Method_System_Linq_Enumerable_Where<WeaponInfo>__);
    if (*(int *)(_GeneralProgressManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_GeneralProgressManager_<>c_TypeInfo);
    }
    selector = *(System_Func_TSource__int__o **)
                (*(long *)(_GeneralProgressManager_<>c_TypeInfo + 0xb8) + 8);
    if (selector == (System_Func_TSource__int__o *)0x0) {
      if (*(int *)(_GeneralProgressManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_GeneralProgressManager_<>c_TypeInfo);
      }
      selector = (System_Func_TSource__int__o *)il2cpp_codegen_object_new(_DAT_01ed7dd8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__int__o **)(*(long *)(_GeneralProgressManager_<>c_TypeInfo + 0xb8) + 8)
           = selector;
    }
    iVar2 = System_Linq_Enumerable__Sum<__Il2CppFullySharedGenericType>
                      (source,selector,_Method_System_Linq_Enumerable_Sum<WeaponInfo>__);
    return iVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$get_Instance  @ VA 0xE6240C (file offset 0xE5E40C)
// il2cpp signature: GeneralProgressManager_o* GeneralProgressManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

GeneralProgressManager_o * GeneralProgressManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a352 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a352 = 1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
}



// ===== GeneralProgressManager$$set_Instance  @ VA 0xE62464 (file offset 0xE5E464)
// il2cpp signature: void GeneralProgressManager__set_Instance (GeneralProgressManager_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__set_Instance(GeneralProgressManager_o *value,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a353 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a353 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
  }
  **(undefined8 **)(_DAT_01eddb00 + 0xb8) = value;
  return;
}



// ===== GeneralProgressManager$$LoadProgress  @ VA 0xE624C0 (file offset 0xE5E4C0)
// il2cpp signature: void GeneralProgressManager__LoadProgress (GeneralProgressManager_o* progress, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__LoadProgress(GeneralProgressManager_o *progress,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *in_x2;
  long lVar1;
  EventManager_o *__this;
  
  if ((bRam000000000205a355 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a355 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a3db == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a3db = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_02;
  }
  **(undefined8 **)(_DAT_01eddb00 + 0xb8) = progress;
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar1 != 0) && (__this != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this,*(System_String_o **)(lVar1 + 0xe0),in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$AddCoins  @ VA 0xE625F4 (file offset 0xE5E5F4)
// il2cpp signature: void GeneralProgressManager__AddCoins (GeneralProgressManager_o* __this, int32_t count, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddCoins
               (GeneralProgressManager_o *__this,int32_t count,MethodInfo *method)

{
  if (0 < count) {
    (__this->fields)._coins = (__this->fields)._coins + count;
    GeneralProgressManager__SaveChanges(__this,(MethodInfo *)(ulong)(uint)count);
    return;
  }
  return;
}



// ===== GeneralProgressManager$$SaveChanges  @ VA 0xE62610 (file offset 0xE5E610)
// il2cpp signature: void GeneralProgressManager__SaveChanges (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__SaveChanges(GeneralProgressManager_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a361 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a361 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
  }
  if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
      (SaveLoadManager_o *)0x0) {
    SaveLoadManager__SaveGeneral
              ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),
               (MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$RemoveCoins  @ VA 0xE626A4 (file offset 0xE5E6A4)
// il2cpp signature: void GeneralProgressManager__RemoveCoins (GeneralProgressManager_o* __this, int32_t count, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__RemoveCoins
               (GeneralProgressManager_o *__this,int32_t count,MethodInfo *method)

{
  if (0 < count) {
    (__this->fields)._coins = (__this->fields)._coins - count;
    GeneralProgressManager__SaveChanges(__this,(MethodInfo *)(ulong)(uint)count);
    return;
  }
  return;
}



// ===== GeneralProgressManager$$GetCoins  @ VA 0xE626C0 (file offset 0xE5E6C0)
// il2cpp signature: int32_t GeneralProgressManager__GetCoins (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GeneralProgressManager__GetCoins(GeneralProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._coins;
}



// ===== GeneralProgressManager$$HasJack  @ VA 0xE626C8 (file offset 0xE5E6C8)
// il2cpp signature: bool GeneralProgressManager__HasJack (GeneralProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager__HasJack
               (GeneralProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_Collections_Generic_List_string__o *source;
  
  if ((bRam000000000205a356 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ca8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c__DisplayClass17_0_<HasJack>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&GeneralProgressManager_<>c__DisplayClass17_0_TypeInfo);
    bRam000000000205a356 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GeneralProgressManager_<>c__DisplayClass17_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    source = (__this->fields)._jacks;
    __this_00[1].klass = (Il2CppClass *)name;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ca8);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       _Method_System_Linq_Enumerable_Any<string>__);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass17_0$$.ctor  @ VA 0xE6279C (file offset 0xE5E79C)
// il2cpp signature: void GeneralProgressManager___c__DisplayClass17_0___ctor (GeneralProgressManager___c__DisplayClass17_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c__DisplayClass17_0___ctor
               (GeneralProgressManager___c__DisplayClass17_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager$$AddJack  @ VA 0xE627A4 (file offset 0xE5E7A4)
// il2cpp signature: void GeneralProgressManager__AddJack (GeneralProgressManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddJack
               (GeneralProgressManager_o *__this,System_String_o *name,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *pSVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a357 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Add__);
    bRam000000000205a357 = 1;
  }
  pSVar1 = (__this->fields)._jacks;
  if (pSVar1 != (System_Collections_Generic_List_string__o *)0x0) {
    auVar2 = func_0x00e271f8(pSVar1,name,_Method_System_Collections_Generic_List<string>_Add__);
    GeneralProgressManager__SaveChanges(auVar2._0_8_,auVar2._8_8_);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$CountJacks  @ VA 0xE62800 (file offset 0xE5E800)
// il2cpp signature: int32_t GeneralProgressManager__CountJacks (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GeneralProgressManager__CountJacks(GeneralProgressManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *pSVar1;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a358 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Collections_Generic_List<string>_get_Count__);
    bRam000000000205a358 = 1;
  }
  pSVar1 = (__this->fields)._jacks;
  if (pSVar1 != (System_Collections_Generic_List_string__o *)0x0) {
    return (pSVar1->fields)._size;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar2._0_8_,auVar2._8_8_);
}



// ===== GeneralProgressManager$$AddCompletedGame  @ VA 0xE62848 (file offset 0xE5E848)
// il2cpp signature: void GeneralProgressManager__AddCompletedGame (GeneralProgressManager_o* __this, int32_t type, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddCompletedGame
               (GeneralProgressManager_o *__this,int32_t type,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_DifficultyType__bool__o *pSVar2;
  GeneralProgressManager_o *extraout_x0;
  GeneralProgressManager_o *extraout_x0_00;
  GeneralProgressManager_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo_FC8ACC *in_x3;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  undefined1 auStack_34 [12];
  undefined1 auStack_28 [4];
  int32_t iStack_24;
  
  if ((bRam000000000205a359 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_set_Item__);
    bRam000000000205a359 = 1;
  }
  pSVar2 = (__this->fields)._completedGames;
  if (pSVar2 != (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_34;
    auStack_34._0_4_ = type;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,in_x3);
    pSVar2 = (__this->fields)._completedGames;
    if (bVar1) {
      if (pSVar2 == (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0)
      goto LAB_00e62928;
      auStack_34[4] = 1;
      key_00.monitor = auStack_34 + 4;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_34 + 8);
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_set_Item__;
      auStack_34._8_4_ = type;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,
                 (MethodInfo_FC7F20 *)in_x5);
      __this_00 = extraout_x0;
      method_00 = extraout_x1;
    }
    else {
      if (pSVar2 == (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0)
      goto LAB_00e62928;
      auStack_28[0] = 1;
      key_01.monitor = auStack_28;
      key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffffdc;
      value_00.monitor = in_x4;
      value_00.klass = _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_Add__;
      iStack_24 = type;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_01,value_00,
                 in_x5);
      __this_00 = extraout_x0_00;
      method_00 = extraout_x1_00;
    }
    GeneralProgressManager__SaveChanges(__this_00,method_00);
    return;
  }
LAB_00e62928:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$IsCompletedGame  @ VA 0xE6292C (file offset 0xE5E92C)
// il2cpp signature: bool GeneralProgressManager__IsCompletedGame (GeneralProgressManager_o* __this, int32_t type, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager__IsCompletedGame
               (GeneralProgressManager_o *__this,int32_t type,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_DifficultyType__bool__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a35a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_get_Item__);
    bRam000000000205a35a = 1;
  }
  pSVar2 = (__this->fields)._completedGames;
  if (pSVar2 != (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
    auStack_2c._0_4_ = type;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,in_x3);
    if (bVar1) {
      pSVar2 = (__this->fields)._completedGames;
      if (pSVar2 == (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      key_00.monitor = auStack_2c + 4;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_2c + 8);
      auStack_2c._8_4_ = type;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,
                 _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>_get_Item__);
      pSVar2 = (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)
               (ulong)(auStack_2c[4] != '\0');
    }
    else {
      pSVar2 = (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)0x0;
    }
  }
  return SUB81(pSVar2,0);
}



// ===== GeneralProgressManager$$AddOpenedEnding  @ VA 0xE629DC (file offset 0xE5E9DC)
// il2cpp signature: void GeneralProgressManager__AddOpenedEnding (GeneralProgressManager_o* __this, int32_t ending, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddOpenedEnding
               (GeneralProgressManager_o *__this,int32_t ending,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_LevelInfo__bool__o *pSVar2;
  GeneralProgressManager_o *extraout_x0;
  GeneralProgressManager_o *extraout_x0_00;
  GeneralProgressManager_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo_FC8ACC *in_x3;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  undefined1 auStack_34 [12];
  undefined1 auStack_28 [4];
  int32_t iStack_24;
  
  if ((bRam000000000205a35b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_set_Item__);
    bRam000000000205a35b = 1;
  }
  pSVar2 = (__this->fields)._openedEndings;
  if (pSVar2 != (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_34;
    auStack_34._0_4_ = ending;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,in_x3);
    pSVar2 = (__this->fields)._openedEndings;
    if (bVar1) {
      if (pSVar2 == (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0)
      goto LAB_00e62abc;
      auStack_34[4] = 1;
      key_00.monitor = auStack_34 + 4;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_34 + 8);
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_set_Item__;
      auStack_34._8_4_ = ending;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,
                 (MethodInfo_FC7F20 *)in_x5);
      __this_00 = extraout_x0;
      method_00 = extraout_x1;
    }
    else {
      if (pSVar2 == (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0)
      goto LAB_00e62abc;
      auStack_28[0] = 1;
      key_01.monitor = auStack_28;
      key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffffdc;
      value_00.monitor = in_x4;
      value_00.klass = _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_Add__;
      iStack_24 = ending;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_01,value_00,
                 in_x5);
      __this_00 = extraout_x0_00;
      method_00 = extraout_x1_00;
    }
    GeneralProgressManager__SaveChanges(__this_00,method_00);
    return;
  }
LAB_00e62abc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$IsCompletedEnding  @ VA 0xE62AC0 (file offset 0xE5EAC0)
// il2cpp signature: bool GeneralProgressManager__IsCompletedEnding (GeneralProgressManager_o* __this, int32_t ending, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager__IsCompletedEnding
               (GeneralProgressManager_o *__this,int32_t ending,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_LevelInfo__bool__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a35c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_get_Item__);
    bRam000000000205a35c = 1;
  }
  pSVar2 = (__this->fields)._openedEndings;
  if (pSVar2 != (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
    auStack_2c._0_4_ = ending;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,in_x3);
    if (bVar1) {
      pSVar2 = (__this->fields)._openedEndings;
      if (pSVar2 == (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      key_00.monitor = auStack_2c + 4;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_2c + 8);
      auStack_2c._8_4_ = ending;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,
                 _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>_get_Item__);
      pSVar2 = (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)
               (ulong)(auStack_2c[4] != '\0');
    }
    else {
      pSVar2 = (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)0x0;
    }
  }
  return SUB81(pSVar2,0);
}



// ===== GeneralProgressManager$$AddPerk  @ VA 0xE62B70 (file offset 0xE5EB70)
// il2cpp signature: void GeneralProgressManager__AddPerk (GeneralProgressManager_o* __this, int32_t type, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddPerk
               (GeneralProgressManager_o *__this,int32_t type,int32_t level,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_PerkType__int__o *pSVar2;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  int32_t iStack_28;
  int32_t iStack_24;
  
  if ((bRam000000000205a35d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_set_Item__);
    bRam000000000205a35d = 1;
  }
  pSVar2 = (__this->fields)._perks;
  if (pSVar2 != (System_Collections_Generic_Dictionary_PerkType__int__o *)0x0) {
    key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
    iStack_24 = type;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,
                       (MethodInfo_FC8ACC *)method);
    pSVar2 = (__this->fields)._perks;
    iStack_28 = level;
    if (bVar1) {
      if (pSVar2 == (System_Collections_Generic_Dictionary_PerkType__int__o *)0x0)
      goto LAB_00e62c40;
      key_00.monitor = &iStack_28;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffffdc;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_set_Item__;
      iStack_24 = type;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,
                 (MethodInfo_FC7F20 *)in_x5);
    }
    else {
      if (pSVar2 == (System_Collections_Generic_Dictionary_PerkType__int__o *)0x0)
      goto LAB_00e62c40;
      key_01.monitor = &iStack_28;
      key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffffdc;
      value_00.monitor = in_x4;
      value_00.klass = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_Add__;
      iStack_24 = type;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_01,value_00,
                 in_x5);
    }
    return;
  }
LAB_00e62c40:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager$$GetPerks  @ VA 0xE62C44 (file offset 0xE5EC44)
// il2cpp signature: System_Collections_Generic_Dictionary_PerkType__int__o* GeneralProgressManager__GetPerks (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_PerkType__int__o *
GeneralProgressManager__GetPerks(GeneralProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._perks;
}



// ===== GeneralProgressManager$$AddWeapon  @ VA 0xE62C4C (file offset 0xE5EC4C)
// il2cpp signature: void GeneralProgressManager__AddWeapon (GeneralProgressManager_o* __this, WeaponInfo_o* weapon, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddWeapon
               (GeneralProgressManager_o *__this,WeaponInfo_o *weapon,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_Collections_Generic_List_WeaponInfo__o *pSVar2;
  WeaponInfo_o *pWStack_38;
  
  if ((bRam000000000205a35e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<WeaponInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7dd0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<WeaponInfo>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c__DisplayClass26_0_<AddWeapon>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&GeneralProgressManager_<>c__DisplayClass26_0_TypeInfo);
    bRam000000000205a35e = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GeneralProgressManager_<>c__DisplayClass26_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 == (Il2CppObject *)0x0) goto LAB_00e62d94;
  pSVar2 = (__this->fields)._weapons;
  __this_00[1].klass = (Il2CppClass *)weapon;
  predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7dd0);
  System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
  System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
            ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar2,predicate,
             (MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
  if (pWStack_38 != (WeaponInfo_o *)0x0) {
    if (__this_00[1].klass == (Il2CppClass *)0x0) goto LAB_00e62d94;
    bVar1 = WeaponInfo__ParametersIsEqual
                      (pWStack_38,
                       (System_Collections_Generic_Dictionary_WeaponParam__int__o *)
                       ((__this_00[1].klass)->_1).namespaze,(MethodInfo *)0x0);
    if (bVar1) {
      if (__this_00[1].klass != (Il2CppClass *)0x0) {
        (pWStack_38->fields)._ShellsCount_k__BackingField =
             *(int *)((long)&((__this_00[1].klass)->_1).name + 4) +
             (pWStack_38->fields)._ShellsCount_k__BackingField;
        return;
      }
      goto LAB_00e62d94;
    }
  }
  pSVar2 = (__this->fields)._weapons;
  if (pSVar2 != (System_Collections_Generic_List_WeaponInfo__o *)0x0) {
    func_0x00e271f8(pSVar2,__this_00[1].klass,
                    _Method_System_Collections_Generic_List<WeaponInfo>_Add__);
    return;
  }
LAB_00e62d94:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass26_0$$.ctor  @ VA 0xE62D98 (file offset 0xE5ED98)
// il2cpp signature: void GeneralProgressManager___c__DisplayClass26_0___ctor (GeneralProgressManager___c__DisplayClass26_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c__DisplayClass26_0___ctor
               (GeneralProgressManager___c__DisplayClass26_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager$$RemoveWeapon  @ VA 0xE62DA0 (file offset 0xE5EDA0)
// il2cpp signature: void GeneralProgressManager__RemoveWeapon (GeneralProgressManager_o* __this, WeaponInfo_o* weapon, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__RemoveWeapon
               (GeneralProgressManager_o *__this,WeaponInfo_o *weapon,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *pSVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *extraout_x1;
  MethodInfo_10188A8 *method_00;
  System_Collections_Generic_List_WeaponInfo__o *pSVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_38;
  
  if ((bRam000000000205a35f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<WeaponInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7dd0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<WeaponInfo>_Remove__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c__DisplayClass27_0_<RemoveWeapon>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GeneralProgressManager_<>c__DisplayClass27_0_<RemoveWeapon>b__1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&GeneralProgressManager_<>c__DisplayClass27_0_TypeInfo);
    bRam000000000205a35f = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GeneralProgressManager_<>c__DisplayClass27_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    __this_00[1].klass = (Il2CppClass *)weapon;
    pSVar4 = (__this->fields)._weapons;
    pSVar3 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7dd0);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    method_00 = _Method_System_Linq_Enumerable_FirstOrDefault<WeaponInfo>__;
    UVar5 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar4,pSVar3,
                       (MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
    __this_01 = UVar5.klass;
    if (pUStack_38 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      pSVar4 = (__this->fields)._weapons;
      pSVar3 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7dd0);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      method_00 = _Method_System_Linq_Enumerable_FirstOrDefault<WeaponInfo>__;
      UVar5 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar4,pSVar3,
                         (MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
      __this_01 = UVar5.klass;
      if (pUStack_38 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        return;
      }
    }
    if (__this_00[1].klass != (Il2CppClass *)0x0) {
      iVar1 = *(int *)((long)&(pUStack_38->_1).name + 4) -
              *(int *)((long)&((__this_00[1].klass)->_1).name + 4);
      *(int *)((long)&(pUStack_38->_1).name + 4) = iVar1;
      if (iVar1 == 0) {
        pSVar4 = (__this->fields)._weapons;
        if (pSVar4 == (System_Collections_Generic_List_WeaponInfo__o *)0x0) goto LAB_00e62f1c;
        UVar5.monitor = _Method_System_Collections_Generic_List<WeaponInfo>_Remove__;
        UVar5.klass = pUStack_38;
        bVar2 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Remove
                          ((System_Collections_Generic_List_T__o *)pSVar4,UVar5,method_00);
        __this_01 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(ulong)bVar2;
        pUStack_38 = extraout_x1;
      }
      GeneralProgressManager__SaveChanges
                ((GeneralProgressManager_o *)__this_01,(MethodInfo *)pUStack_38);
      return;
    }
  }
LAB_00e62f1c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass27_0$$.ctor  @ VA 0xE62F20 (file offset 0xE5EF20)
// il2cpp signature: void GeneralProgressManager___c__DisplayClass27_0___ctor (GeneralProgressManager___c__DisplayClass27_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c__DisplayClass27_0___ctor
               (GeneralProgressManager___c__DisplayClass27_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager$$GetWeapons  @ VA 0xE62F28 (file offset 0xE5EF28)
// il2cpp signature: System_Collections_Generic_List_WeaponInfo__o* GeneralProgressManager__GetWeapons (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_WeaponInfo__o *
GeneralProgressManager__GetWeapons(GeneralProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._weapons;
}



// ===== GeneralProgressManager.<>c__DisplayClass29_0$$.ctor  @ VA 0xE62F30 (file offset 0xE5EF30)
// il2cpp signature: void GeneralProgressManager___c__DisplayClass29_0___ctor (GeneralProgressManager___c__DisplayClass29_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c__DisplayClass29_0___ctor
               (GeneralProgressManager___c__DisplayClass29_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager$$AddStunClown  @ VA 0xE62F38 (file offset 0xE5EF38)
// il2cpp signature: void GeneralProgressManager__AddStunClown (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager__AddStunClown(GeneralProgressManager_o *__this,MethodInfo *method)

{
  (__this->fields)._stunClownCount = (__this->fields)._stunClownCount + 1;
  GeneralProgressManager__SaveChanges(__this,method);
  return;
}



// ===== GeneralProgressManager$$GetStunClown  @ VA 0xE62F48 (file offset 0xE5EF48)
// il2cpp signature: int32_t GeneralProgressManager__GetStunClown (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GeneralProgressManager__GetStunClown(GeneralProgressManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._stunClownCount;
}



// ===== GeneralProgressManager$$.ctor  @ VA 0xE62F50 (file offset 0xE5EF50)
// il2cpp signature: void GeneralProgressManager___ctor (GeneralProgressManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager___ctor(GeneralProgressManager_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  System_Collections_Generic_List_string__o *__this_00;
  System_Collections_Generic_Dictionary_DifficultyType__bool__o *__this_01;
  System_Collections_Generic_Dictionary_LevelInfo__bool__o *__this_02;
  System_Collections_Generic_Dictionary_PerkType__int__o *__this_03;
  System_Collections_Generic_List_WeaponInfo__o *__this_04;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a362 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed66d0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6990);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed69d0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<WeaponInfo>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9528);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9380);
    bRam000000000205a362 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_string__o *)
              il2cpp_codegen_object_new(_DAT_01ed9380,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<string>__ctor__);
  uVar1 = _DAT_01ed66d0;
  (__this->fields)._jacks = __this_00;
  __this_01 = (System_Collections_Generic_Dictionary_DifficultyType__bool__o *)
              il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_01,
             _Method_System_Collections_Generic_Dictionary<DifficultyType,_bool>__ctor__);
  uVar1 = _DAT_01ed6990;
  (__this->fields)._completedGames = __this_01;
  __this_02 = (System_Collections_Generic_Dictionary_LevelInfo__bool__o *)
              il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_02,
             _Method_System_Collections_Generic_Dictionary<LevelInfo,_bool>__ctor__);
  uVar1 = _DAT_01ed69d0;
  (__this->fields)._openedEndings = __this_02;
  __this_03 = (System_Collections_Generic_Dictionary_PerkType__int__o *)
              il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_03,
             _Method_System_Collections_Generic_Dictionary<PerkType,_int>__ctor__);
  uVar1 = _DAT_01ed9528;
  (__this->fields)._perks = __this_03;
  __this_04 = (System_Collections_Generic_List_WeaponInfo__o *)il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_04,
             _Method_System_Collections_Generic_List<WeaponInfo>__ctor__);
  (__this->fields)._weapons = __this_04;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager$$.cctor  @ VA 0xE630E4 (file offset 0xE5F0E4)
// il2cpp signature: void GeneralProgressManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager___cctor(MethodInfo *method)

{
  undefined1 auVar1 [16];
  
  if ((bRam000000000205a363 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a363 = 1;
  }
  auVar1 = il2cpp_codegen_object_new(_DAT_01eddb00);
  GeneralProgressManager___ctor(auVar1._0_8_,auVar1._8_8_);
  **(undefined8 **)(_DAT_01eddb00 + 0xb8) = auVar1._0_8_;
  return;
}



// ===== GeneralProgressManager.<>c$$.cctor  @ VA 0xE6313C (file offset 0xE5F13C)
// il2cpp signature: void GeneralProgressManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a364 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GeneralProgressManager_<>c_TypeInfo);
    bRam000000000205a364 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_GeneralProgressManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_GeneralProgressManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== GeneralProgressManager.<>c$$.ctor  @ VA 0xE63198 (file offset 0xE5F198)
// il2cpp signature: void GeneralProgressManager___c___ctor (GeneralProgressManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralProgressManager_<>c___ctor(GeneralProgressManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralProgressManager.<>c$$<GetShellsCount>b__29_1  @ VA 0xE631A0 (file offset 0xE5F1A0)
// il2cpp signature: int32_t GeneralProgressManager___c___GetShellsCount_b__29_1 (GeneralProgressManager___c_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GeneralProgressManager_<>c__<GetShellsCount>b__29_1
                  (GeneralProgressManager___c_o *__this,WeaponInfo_o *x,MethodInfo *method)

{
  if (x != (WeaponInfo_o *)0x0) {
    return (x->fields)._ShellsCount_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass17_0$$<HasJack>b__0  @ VA 0xE631B4 (file offset 0xE5F1B4)
// il2cpp signature: bool GeneralProgressManager___c__DisplayClass17_0___HasJack_b__0 (GeneralProgressManager___c__DisplayClass17_0_o* __this, System_String_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager_<>c__DisplayClass17_0__<HasJack>b__0
               (GeneralProgressManager___c__DisplayClass17_0_o *__this,System_String_o *x,
               MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = System_String__op_Equality(x,(__this->fields).name,(MethodInfo *)0x0);
  return bVar1;
}



// ===== GeneralProgressManager.<>c__DisplayClass26_0$$<AddWeapon>b__0  @ VA 0xE631C8 (file offset 0xE5F1C8)
// il2cpp signature: bool GeneralProgressManager___c__DisplayClass26_0___AddWeapon_b__0 (GeneralProgressManager___c__DisplayClass26_0_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager_<>c__DisplayClass26_0__<AddWeapon>b__0
               (GeneralProgressManager___c__DisplayClass26_0_o *__this,WeaponInfo_o *x,
               MethodInfo *method)

{
  WeaponInfo_o *pWVar1;
  
  if ((x != (WeaponInfo_o *)0x0) &&
     (pWVar1 = (__this->fields).weapon, pWVar1 != (WeaponInfo_o *)0x0)) {
    return (x->fields)._WeaponType_k__BackingField == (pWVar1->fields)._WeaponType_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass27_0$$<RemoveWeapon>b__0  @ VA 0xE631F4 (file offset 0xE5F1F4)
// il2cpp signature: bool GeneralProgressManager___c__DisplayClass27_0___RemoveWeapon_b__0 (GeneralProgressManager___c__DisplayClass27_0_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager_<>c__DisplayClass27_0__<RemoveWeapon>b__0
               (GeneralProgressManager___c__DisplayClass27_0_o *__this,WeaponInfo_o *x,
               MethodInfo *method)

{
  bool bVar1;
  WeaponInfo_o *pWVar2;
  
  if ((x != (WeaponInfo_o *)0x0) &&
     (pWVar2 = (__this->fields).weapon, pWVar2 != (WeaponInfo_o *)0x0)) {
    if ((x->fields)._WeaponType_k__BackingField == (pWVar2->fields)._WeaponType_k__BackingField) {
      bVar1 = WeaponInfo__ParametersIsEqual
                        (x,(pWVar2->fields)._Parameters_k__BackingField,(MethodInfo *)0x0);
      return bVar1;
    }
    return false;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass27_0$$<RemoveWeapon>b__1  @ VA 0xE6323C (file offset 0xE5F23C)
// il2cpp signature: bool GeneralProgressManager___c__DisplayClass27_0___RemoveWeapon_b__1 (GeneralProgressManager___c__DisplayClass27_0_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager_<>c__DisplayClass27_0__<RemoveWeapon>b__1
               (GeneralProgressManager___c__DisplayClass27_0_o *__this,WeaponInfo_o *x,
               MethodInfo *method)

{
  bool bVar1;
  WeaponInfo_o *pWVar2;
  
  if ((bRam000000000205a365 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Any<KeyValuePair<WeaponParam,_int>>__);
    bRam000000000205a365 = 1;
  }
  if ((x != (WeaponInfo_o *)0x0) &&
     (pWVar2 = (__this->fields).weapon, pWVar2 != (WeaponInfo_o *)0x0)) {
    if ((x->fields)._WeaponType_k__BackingField == (pWVar2->fields)._WeaponType_k__BackingField) {
      bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)
                         (x->fields)._Parameters_k__BackingField,
                         _Method_System_Linq_Enumerable_Any<KeyValuePair<WeaponParam,_int>>__);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralProgressManager.<>c__DisplayClass29_0$$<GetShellsCount>b__0  @ VA 0xE632BC (file offset 0xE5F2BC)
// il2cpp signature: bool GeneralProgressManager___c__DisplayClass29_0___GetShellsCount_b__0 (GeneralProgressManager___c__DisplayClass29_0_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralProgressManager_<>c__DisplayClass29_0__<GetShellsCount>b__0
               (GeneralProgressManager___c__DisplayClass29_0_o *__this,WeaponInfo_o *x,
               MethodInfo *method)

{
  if (x != (WeaponInfo_o *)0x0) {
    return (x->fields)._WeaponType_k__BackingField == (__this->fields).type;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


