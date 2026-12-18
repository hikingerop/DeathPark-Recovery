// Ghidra 11.4.2 decompilation of IL2CPP class GoldManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GoldManager$$Start  @ VA 0xE632DC (file offset 0xE5F2DC)
// il2cpp signature: void GoldManager__Start (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager__Start(GoldManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_Dictionary_int__int__o *pSVar1;
  GoldInfo_o *__this_00;
  GoldInfo_o *__this_01;
  GoldInfo_o *__this_02;
  GoldInfo_o *__this_03;
  GoldInfo_o *__this_04;
  System_Collections_Generic_List_GoldInfo__o *__this_05;
  MethodInfo *extraout_x1;
  void *in_x4;
  void *pvVar2;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_05;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_06;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_07;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_08;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_09;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_05;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_06;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_07;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_08;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_09;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_14;
  undefined4 uStack_68;
  undefined4 uStack_64;
  
  if ((bRam000000000205a366 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<int,_int>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6860);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb70);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<GoldInfo>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<GoldInfo>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8ea0);
    bRam000000000205a366 = 1;
    method = extraout_x1;
  }
  pSVar1 = (System_Collections_Generic_Dictionary_int__int__o *)
           il2cpp_codegen_object_new(_DAT_01ed6860,method);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,
             _Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
  if (pSVar1 != (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
    uStack_68 = 1;
    uStack_64 = 100;
    key.monitor = &uStack_68;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffff9c;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key,value,in_x5);
    __this_00 = (GoldInfo_o *)il2cpp_codegen_object_new(_DAT_01eddb70);
    pvVar2 = (void *)0x0;
    GoldInfo___ctor(__this_00,4,8,pSVar1,(MethodInfo *)0x0);
    pSVar1 = (System_Collections_Generic_Dictionary_int__int__o *)
             il2cpp_codegen_object_new(_DAT_01ed6860);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,
               _Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
    if (pSVar1 != (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
      uStack_68 = 1;
      uStack_64 = 0xf;
      key_00.monitor = &uStack_68;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff9c;
      value_00.monitor = pvVar2;
      value_00.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_00,value_00,
                 in_x5);
      uStack_68 = 2;
      uStack_64 = 10;
      key_01.monitor = &uStack_68;
      key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff9c;
      value_01.monitor = pvVar2;
      value_01.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_01,value_01,
                 in_x5);
      uStack_68 = 0xc;
      uStack_64 = 5;
      key_02.monitor = &uStack_68;
      key_02.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff9c;
      value_02.monitor = pvVar2;
      value_02.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_02,value_02,
                 in_x5);
      uStack_68 = 5;
      uStack_64 = 1;
      key_03.monitor = &uStack_68;
      key_03.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff9c;
      value_03.monitor = pvVar2;
      value_03.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_03,value_03,
                 in_x5);
      __this_01 = (GoldInfo_o *)il2cpp_codegen_object_new(_DAT_01eddb70);
      pvVar2 = (void *)0x0;
      GoldInfo___ctor(__this_01,0,0x78,pSVar1,(MethodInfo *)0x0);
      pSVar1 = (System_Collections_Generic_Dictionary_int__int__o *)
               il2cpp_codegen_object_new(_DAT_01ed6860);
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,
                 _Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
      if (pSVar1 != (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
        uStack_68 = 1;
        uStack_64 = 0x19;
        key_04.monitor = &uStack_68;
        key_04.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffff9c;
        value_04.monitor = pvVar2;
        value_04.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_04,value_04,
                   in_x5);
        uStack_68 = 2;
        uStack_64 = 0xf;
        key_05.monitor = &uStack_68;
        key_05.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffff9c;
        value_05.monitor = pvVar2;
        value_05.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_05,value_05,
                   in_x5);
        uStack_68 = 2;
        uStack_64 = 10;
        key_06.monitor = &uStack_68;
        key_06.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffff9c;
        value_06.monitor = pvVar2;
        value_06.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_06,value_06,
                   in_x5);
        uStack_68 = 5;
        uStack_64 = 5;
        key_07.monitor = &uStack_68;
        key_07.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffff9c;
        value_07.monitor = pvVar2;
        value_07.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_07,value_07,
                   in_x5);
        __this_02 = (GoldInfo_o *)il2cpp_codegen_object_new(_DAT_01eddb70);
        pvVar2 = (void *)0x0;
        GoldInfo___ctor(__this_02,1,100,pSVar1,(MethodInfo *)0x0);
        pSVar1 = (System_Collections_Generic_Dictionary_int__int__o *)
                 il2cpp_codegen_object_new(_DAT_01ed6860);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,
                   _Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
        if (pSVar1 != (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
          uStack_68 = 1;
          uStack_64 = 0x19;
          key_08.monitor = &uStack_68;
          key_08.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                         &stack0xffffffffffffff9c;
          value_08.monitor = pvVar2;
          value_08.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_08,value_08
                     ,in_x5);
          uStack_68 = 2;
          uStack_64 = 0xf;
          key_09.monitor = &uStack_68;
          key_09.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                         &stack0xffffffffffffff9c;
          value_09.monitor = pvVar2;
          value_09.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_09,value_09
                     ,in_x5);
          uStack_68 = 2;
          uStack_64 = 10;
          key_10.monitor = &uStack_68;
          key_10.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                         &stack0xffffffffffffff9c;
          value_10.monitor = pvVar2;
          value_10.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_10,value_10
                     ,in_x5);
          uStack_68 = 5;
          uStack_64 = 5;
          key_11.monitor = &uStack_68;
          key_11.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                         &stack0xffffffffffffff9c;
          value_11.monitor = pvVar2;
          value_11.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_11,value_11
                     ,in_x5);
          __this_03 = (GoldInfo_o *)il2cpp_codegen_object_new(_DAT_01eddb70);
          pvVar2 = (void *)0x0;
          GoldInfo___ctor(__this_03,2,0x3c,pSVar1,(MethodInfo *)0x0);
          pSVar1 = (System_Collections_Generic_Dictionary_int__int__o *)
                   il2cpp_codegen_object_new(_DAT_01ed6860);
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                    ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,
                     _Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
          if (pSVar1 != (System_Collections_Generic_Dictionary_int__int__o *)0x0) {
            uStack_68 = 2;
            uStack_64 = 0x19;
            key_12.monitor = &uStack_68;
            key_12.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                           &stack0xffffffffffffff9c;
            value_12.monitor = pvVar2;
            value_12.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_12,
                       value_12,in_x5);
            uStack_68 = 2;
            uStack_64 = 0x14;
            key_13.monitor = &uStack_68;
            key_13.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                           &stack0xffffffffffffff9c;
            value_13.monitor = pvVar2;
            value_13.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_13,
                       value_13,in_x5);
            uStack_68 = 1;
            uStack_64 = 10;
            key_14.monitor = &uStack_68;
            key_14.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                           &stack0xffffffffffffff9c;
            value_14.monitor = pvVar2;
            value_14.klass = _Method_System_Collections_Generic_Dictionary<int,_int>_Add__;
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar1,key_14,
                       value_14,in_x5);
            __this_04 = (GoldInfo_o *)il2cpp_codegen_object_new(_DAT_01eddb70);
            GoldInfo___ctor(__this_04,3,0x28,pSVar1,(MethodInfo *)0x0);
            __this_05 = (System_Collections_Generic_List_GoldInfo__o *)
                        il2cpp_codegen_object_new(_DAT_01ed8ea0);
            System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
                      ((System_Collections_Generic_List_T__o *)__this_05,
                       _Method_System_Collections_Generic_List<GoldInfo>__ctor__);
            if (__this_05 != (System_Collections_Generic_List_GoldInfo__o *)0x0) {
              func_0x00e271f8(__this_05,__this_00,
                              _Method_System_Collections_Generic_List<GoldInfo>_Add__);
              func_0x00e271f8(__this_05,__this_01,
                              _Method_System_Collections_Generic_List<GoldInfo>_Add__);
              func_0x00e271f8(__this_05,__this_02,
                              _Method_System_Collections_Generic_List<GoldInfo>_Add__);
              func_0x00e271f8(__this_05,__this_03,
                              _Method_System_Collections_Generic_List<GoldInfo>_Add__);
              func_0x00e271f8(__this_05,__this_04,
                              _Method_System_Collections_Generic_List<GoldInfo>_Add__);
              (__this->fields)._levelGoldInfo = __this_05;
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



// ===== GoldManager$$GetFullBalance  @ VA 0xE6372C (file offset 0xE5F72C)
// il2cpp signature: int32_t GoldManager__GetFullBalance (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldManager__GetFullBalance(GoldManager_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Collections_Generic_List_GoldInfo__o *source;
  System_Func_TSource__int__o *selector;
  
  if ((bRam000000000205a367 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Sum<GoldInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a20);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GoldManager_<>c_<GetFullBalance>b__4_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GoldManager_<>c_TypeInfo);
    bRam000000000205a367 = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._levelGoldInfo;
  if (*(int *)(_GoldManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_GoldManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  selector = *(System_Func_TSource__int__o **)(*(long *)(_GoldManager_<>c_TypeInfo + 0xb8) + 8);
  if (selector == (System_Func_TSource__int__o *)0x0) {
    if (*(int *)(_GoldManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_GoldManager_<>c_TypeInfo,method);
    }
    selector = (System_Func_TSource__int__o *)il2cpp_codegen_object_new(_DAT_01ed7a20);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__int__o **)(*(long *)(_GoldManager_<>c_TypeInfo + 0xb8) + 8) = selector;
  }
  iVar1 = System_Linq_Enumerable__Sum<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector,
                     _Method_System_Linq_Enumerable_Sum<GoldInfo>__);
  return iVar1;
}



// ===== GoldManager$$OnApplicationQuit  @ VA 0xE63820 (file offset 0xE5F820)
// il2cpp signature: void GoldManager__OnApplicationQuit (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager__OnApplicationQuit(GoldManager_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== GoldManager$$OnEnable  @ VA 0xE6382C (file offset 0xE5F82C)
// il2cpp signature: void GoldManager__OnEnable (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager__OnEnable(GoldManager_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a368 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GoldManager_ActivateGold__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4884);
    bRam000000000205a368 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4884,(MethodInfo *)0x0);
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xc0);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    method_00 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GoldManager$$OnDisable  @ VA 0xE63998 (file offset 0xE5F998)
// il2cpp signature: void GoldManager__OnDisable (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager__OnDisable(GoldManager_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a369 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GoldManager_ActivateGold__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4883);
    bRam000000000205a369 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4883,(MethodInfo *)0x0);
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xc0);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    method_00 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening(__this_00,eventName,listener,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GoldManager$$ActivateGold  @ VA 0xE63B1C (file offset 0xE5FB1C)
// il2cpp signature: void GoldManager__ActivateGold (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager__ActivateGold(GoldManager_o *__this,MethodInfo *method)

{
  GoldInfo_o *__this_00;
  bool bVar1;
  uint uVar2;
  int32_t iVar3;
  int32_t iVar4;
  Il2CppObject *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar5;
  UnityEngine_GameObject_array *source;
  System_Collections_Generic_IEnumerable_TResult__o *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar6;
  System_Func_TSource__bool__o *predicate;
  Il2CppObject *message;
  MethodInfo *extraout_x1;
  MethodInfo_1016FA8 *in_x3;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Il2CppClass *pIVar7;
  System_Action_o *pSVar8;
  long lVar9;
  System_Func_TSource__TResult__o *selector;
  System_Collections_Generic_List_GoldInfo__o *source_01;
  int iVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_03;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar11;
  double dVar12;
  double dVar13;
  float fVar14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar15;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  int iStack_9c;
  undefined4 uStack_98;
  undefined4 uStack_94;
  
  if ((bRam000000000205a36a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<GameObject,_Gold>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Single<GoldInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<Gold>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed79f8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LevelInfo>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LevelInfo>_Contains__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GoldManager_<>c_<ActivateGold>b__8_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GoldManager_<>c__DisplayClass8_0_<ActivateGold>b__1__);
    il2cpp_codegen_initialize_runtime_metadata(&GoldManager_<>c__DisplayClass8_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&GoldManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4879);
    bRam000000000205a36a = 1;
    method = extraout_x1;
  }
  __this_01 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GoldManager_<>c__DisplayClass8_0_TypeInfo,method);
  System_Object___ctor(__this_01,(MethodInfo *)0x0);
  __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
              Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  pUVar5 = _DAT_01ee0538;
  if ((((__this_02 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
       (pIVar7 = (__this_02->_1).parent, pIVar7 != (Il2CppClass *)0x0)) &&
      (pIVar7 = (pIVar7->_1).parent, pIVar7 != (Il2CppClass *)0x0)) &&
     (__this_01 != (Il2CppObject *)0x0)) {
    iVar10 = *(int *)&(pIVar7->_1).name;
    *(int *)&__this_01[1].klass = iVar10;
    if (iVar10 == 0) {
      if (*(int *)&(pUVar5->_2).field_0x1c == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0ca == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
        cRam000000000205a0ca = '\x01';
      }
      if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
        il2cpp_codegen_runtime_class_init();
      }
                    /* WARNING: Load size is inaccurate */
      __this_02 = _DAT_01ee0538;
      if ((*_DAT_01ee0538->static_fields == 0) ||
         (lVar9 = *(long *)(*_DAT_01ee0538->static_fields + 0x30), lVar9 == 0)) goto LAB_00e64200;
      pUVar5 = _DAT_01ee0538;
      if (*(char *)(lVar9 + 0x27) != '\0') {
        return;
      }
    }
    if (*(int *)&(pUVar5->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
    }
    if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
    }
                    /* WARNING: Load size is inaccurate */
    __this_02 = _DAT_01ee0538;
    if ((*_DAT_01ee0538->static_fields != 0) &&
       (__this_02 = *(Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)
                     (*_DAT_01ee0538->static_fields + 0x40),
       __this_02 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
      uStack_98 = *(undefined4 *)&__this_01[1].klass;
      UVar15.monitor = _Method_System_Collections_Generic_List<LevelInfo>_Contains__;
      UVar15.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffff68;
      bVar1 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Contains
                        ((System_Collections_Generic_List_T__o *)__this_02,UVar15,in_x3);
      if (bVar1) {
        pSVar8 = (__this->fields).OnActivatedGoldsChanged;
joined_r0x00e64164:
        if (pSVar8 != (System_Action_o *)0x0) {
          (*(code *)(pSVar8->fields).super.super.invoke_impl)
                    ((pSVar8->fields).super.super.method_code,(pSVar8->fields).super.super.method);
        }
        return;
      }
      source = UnityEngine_GameObject__FindGameObjectsWithTag(_StringLiteral_4879,(MethodInfo *)0x0)
      ;
      if (*(int *)(_GoldManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_GoldManager_<>c_TypeInfo);
      }
      selector = *(System_Func_TSource__TResult__o **)
                  (*(long *)(_GoldManager_<>c_TypeInfo + 0xb8) + 0x10);
      if (selector == (System_Func_TSource__TResult__o *)0x0) {
        if (*(int *)(_GoldManager_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_GoldManager_<>c_TypeInfo);
        }
        selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed79f8);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__TResult__o **)(*(long *)(_GoldManager_<>c_TypeInfo + 0xb8) + 0x10) =
             selector;
      }
      source_00 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector,
                             _Method_System_Linq_Enumerable_Select<GameObject,_Gold>__);
      pUVar6 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                          _Method_System_Linq_Enumerable_ToArray<Gold>__);
      source_01 = (__this->fields)._levelGoldInfo;
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7a18);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      pUVar5 = _Method_System_Linq_Enumerable_Single<GoldInfo>__;
      UVar15 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)source_01,predicate,
                          (MethodInfo_F1E490 *)&stack0xffffffffffffff68);
      __this_00 = (GoldInfo_o *)CONCAT44(uStack_94,uStack_98);
      __this_02 = UVar15.klass;
      if (__this_00 != (GoldInfo_o *)0x0) {
        uVar2 = GoldInfo__get_GoldCount(__this_00,(MethodInfo *)0x0);
        if (0 < (int)uVar2) {
          iVar10 = 0;
          do {
            __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(ulong)uVar2;
            if (pUVar6 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0)
            goto LAB_00e64200;
            uVar2 = UnityEngine_Random__Range(0,(int32_t)pUVar6->max_length,(MethodInfo *)0x0);
            if ((uint)pUVar6->max_length <= uVar2) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            __this_03 = (&pUVar6->m_Items[0].klass)[(int)uVar2];
            if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a0ca == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
              cRam000000000205a0ca = '\x01';
            }
            if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
              il2cpp_codegen_runtime_class_init();
            }
                    /* WARNING: Load size is inaccurate */
            __this_02 = _DAT_01ee0538;
            if ((*_DAT_01ee0538->static_fields == 0) ||
               (__this_03 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0))
            goto LAB_00e64200;
            pSVar11 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                       (*_DAT_01ee0538->static_fields + 0x38);
            __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                        UnityEngine_Object__get_name
                                  ((UnityEngine_Object_o *)__this_03,(MethodInfo *)0x0);
            if (pSVar11 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)
            goto LAB_00e64200;
            key.monitor = _Method_System_Collections_Generic_Dictionary<string,_int>_ContainsKey__;
            key.klass = __this_02;
            bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                              (pSVar11,key,(MethodInfo_FC8ACC *)pUVar5);
            if (bVar1) {
              iVar10 = iVar10 + -1;
            }
            else {
              __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          UnityEngine_Component__get_gameObject
                                    ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
              if (__this_02 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
              goto LAB_00e64200;
              UnityEngine_GameObject__SetActive
                        ((UnityEngine_GameObject_o *)__this_02,true,(MethodInfo *)0x0);
              iVar3 = GoldInfo__get_Balance(__this_00,(MethodInfo *)0x0);
              iVar4 = GoldInfo__GetPercentSpreading(__this_00,iVar10,(MethodInfo *)0x0);
              if (cRam000000000205a3dc == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
                cRam000000000205a3dc = '\x01';
              }
              if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              fVar14 = (float)(iVar4 * iVar3) / 100.0;
              dVar13 = (double)fVar14;
              dVar12 = (double)func_0x01d1c5f0(dVar13,&stack0xffffffffffffff68);
              if (0.0 <= fVar14) {
                if (dVar12 == 0.5) {
                  dVar12 = (double)CONCAT44(uStack_94,uStack_98) + 1.0;
                  goto LAB_00e63fcc;
                }
                dVar13 = (double)(long)(dVar13 + 0.5);
              }
              else if (dVar12 == -0.5) {
                dVar12 = (double)CONCAT44(uStack_94,uStack_98) + -1.0;
LAB_00e63fcc:
                dVar13 = (double)CONCAT44(uStack_94,uStack_98);
                if (((long)(double)CONCAT44(uStack_94,uStack_98) & 1U) != 0) {
                  dVar13 = dVar12;
                }
              }
              else {
                dVar13 = (double)(long)(dVar13 + -0.5);
              }
              iStack_9c = -0x80000000;
              if (dVar13 != INFINITY) {
                iStack_9c = (int)dVar13;
              }
              *(int *)((long)&(__this_03->_1).byval_arg.data + 4) = iStack_9c;
              message = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_9c);
              if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edce48);
              }
              UnityEngine_Debug__Log(message,(MethodInfo *)0x0);
              if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a0ca == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
                cRam000000000205a0ca = '\x01';
              }
              if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
                il2cpp_codegen_runtime_class_init();
              }
                    /* WARNING: Load size is inaccurate */
              __this_02 = _DAT_01ee0538;
              if (*_DAT_01ee0538->static_fields == 0) goto LAB_00e64200;
              pSVar11 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)
                         (*_DAT_01ee0538->static_fields + 0x38);
              __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          UnityEngine_Component__get_gameObject
                                    ((UnityEngine_Component_o *)__this_03,(MethodInfo *)0x0);
              if ((__this_02 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) ||
                 (__this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                              UnityEngine_Object__get_name
                                        ((UnityEngine_Object_o *)__this_02,(MethodInfo *)0x0),
                 pSVar11 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0))
              goto LAB_00e64200;
              uStack_98 = *(undefined4 *)((long)&(__this_03->_1).byval_arg.data + 4);
              key_00.monitor = &stack0xffffffffffffff68;
              key_00.klass = __this_02;
              value.monitor = in_x4;
              value.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
              pUVar5 = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
              System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                        (pSVar11,key_00,value,in_x5);
            }
            iVar10 = iVar10 + 1;
            uVar2 = GoldInfo__get_GoldCount(__this_00,(MethodInfo *)0x0);
          } while (iVar10 < (int)uVar2);
        }
        if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (cRam000000000205a0ca == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
          cRam000000000205a0ca = '\x01';
        }
        if (*(int *)&(_DAT_01ee0538->_2).field_0x1c == 0) {
          il2cpp_codegen_runtime_class_init();
        }
                    /* WARNING: Load size is inaccurate */
        __this_02 = _DAT_01ee0538;
        if ((*_DAT_01ee0538->static_fields != 0) &&
           (__this_02 = *(Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c **)
                         (*_DAT_01ee0538->static_fields + 0x40),
           __this_02 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
          uStack_98 = *(undefined4 *)&__this_01[1].klass;
          func_0x00e271f8(__this_02,&stack0xffffffffffffff68,
                          _Method_System_Collections_Generic_List<LevelInfo>_Add__);
          pSVar8 = (__this->fields).OnActivatedGoldsChanged;
          goto joined_r0x00e64164;
        }
      }
    }
  }
LAB_00e64200:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_02);
}



// ===== GoldManager.<>c__DisplayClass8_0$$.ctor  @ VA 0xE64208 (file offset 0xE60208)
// il2cpp signature: void GoldManager___c__DisplayClass8_0___ctor (GoldManager___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager_<>c__DisplayClass8_0___ctor
               (GoldManager___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GoldManager$$.ctor  @ VA 0xE64210 (file offset 0xE60210)
// il2cpp signature: void GoldManager___ctor (GoldManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager___ctor(GoldManager_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GoldManager.<>c$$.cctor  @ VA 0xE64218 (file offset 0xE60218)
// il2cpp signature: void GoldManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a36b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GoldManager_<>c_TypeInfo);
    bRam000000000205a36b = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_GoldManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_GoldManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== GoldManager.<>c$$.ctor  @ VA 0xE64274 (file offset 0xE60274)
// il2cpp signature: void GoldManager___c___ctor (GoldManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GoldManager_<>c___ctor(GoldManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GoldManager.<>c$$<GetFullBalance>b__4_0  @ VA 0xE6427C (file offset 0xE6027C)
// il2cpp signature: int32_t GoldManager___c___GetFullBalance_b__4_0 (GoldManager___c_o* __this, GoldInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GoldManager_<>c__<GetFullBalance>b__4_0
                  (GoldManager___c_o *__this,GoldInfo_o *x,MethodInfo *method)

{
  int32_t iVar1;
  
  if (x != (GoldInfo_o *)0x0) {
    iVar1 = GoldInfo__get_Balance(x,(MethodInfo *)0x0);
    return iVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GoldManager.<>c$$<ActivateGold>b__8_0  @ VA 0xE64294 (file offset 0xE60294)
// il2cpp signature: Gold_o* GoldManager___c___ActivateGold_b__8_0 (GoldManager___c_o* __this, UnityEngine_GameObject_o* s, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Gold_o * GoldManager_<>c__<ActivateGold>b__8_0
                   (GoldManager___c_o *__this,UnityEngine_GameObject_o *s,MethodInfo *method)

{
  Gold_o *pGStack_18;
  
  if ((bRam000000000205a36c & 1) == 0) {
    __this = (GoldManager___c_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&Method_UnityEngine_GameObject_GetComponent<Gold>__);
    bRam000000000205a36c = 1;
  }
  if (s != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (s,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    return pGStack_18;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== GoldManager.<>c__DisplayClass8_0$$<ActivateGold>b__1  @ VA 0xE642F0 (file offset 0xE602F0)
// il2cpp signature: bool GoldManager___c__DisplayClass8_0___ActivateGold_b__1 (GoldManager___c__DisplayClass8_0_o* __this, GoldInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GoldManager_<>c__DisplayClass8_0__<ActivateGold>b__1
               (GoldManager___c__DisplayClass8_0_o *__this,GoldInfo_o *x,MethodInfo *method)

{
  if (x != (GoldInfo_o *)0x0) {
    return (x->fields)._Level_k__BackingField == (__this->fields).curLevel;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


