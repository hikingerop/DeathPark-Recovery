// Ghidra 11.4.2 decompilation of IL2CPP class SaveLoadManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SaveLoadManager$$get_Instance  @ VA 0xE707C4 (file offset 0xE6C7C4)
// il2cpp signature: SaveLoadManager_o* SaveLoadManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

SaveLoadManager_o * SaveLoadManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a3f6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a3f6 = 1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
}



// ===== SaveLoadManager$$.ctor  @ VA 0xE7081C (file offset 0xE6C81C)
// il2cpp signature: void SaveLoadManager___ctor (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveLoadManager___ctor(SaveLoadManager_o *__this,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if ((bRam000000000205a3f7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0068);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12713);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14384);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14598);
    bRam000000000205a3f7 = 1;
  }
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = UnityEngine_Application__get_persistentDataPath((MethodInfo *)0x0);
  if (*(int *)(_DAT_01ee0068 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0068);
  }
  pSVar1 = System_IO_Path__Combine(pSVar1,_StringLiteral_14384,(MethodInfo *)0x0);
  (__this->fields)._path = pSVar1;
  pSVar1 = UnityEngine_Application__get_persistentDataPath((MethodInfo *)0x0);
  pSVar1 = System_IO_Path__Combine(pSVar1,_StringLiteral_12713,(MethodInfo *)0x0);
  (__this->fields)._generalPath = pSVar1;
  pSVar1 = UnityEngine_Application__get_persistentDataPath((MethodInfo *)0x0);
  pSVar1 = System_IO_Path__Combine(pSVar1,_StringLiteral_14598,(MethodInfo *)0x0);
  (__this->fields)._skinPath = pSVar1;
  return;
}



// ===== SaveLoadManager$$Save  @ VA 0xE7093C (file offset 0xE6C93C)
// il2cpp signature: bool SaveLoadManager__Save (SaveLoadManager_o* __this, System_String_o* base64, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__Save(SaveLoadManager_o *__this,System_String_o *base64,MethodInfo *method)

{
  System_Byte_array *bytes;
  
  if ((bRam000000000205a3f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15812);
    bRam000000000205a3f8 = 1;
  }
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bytes = System_Convert__FromBase64String(base64,(MethodInfo *)0x0);
  System_IO_File__WriteAllBytes((__this->fields)._path,bytes,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15812,(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$Save  @ VA 0xE70AD8 (file offset 0xE6CAD8)
// il2cpp signature: bool SaveLoadManager__Save (SaveLoadManager_o* __this, int32_t savePoint, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e70e0c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__Save(SaveLoadManager_o *__this,int32_t savePoint,MethodInfo *method)

{
  ushort uVar1;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *pIVar2;
  SaveLoadManager_SaveData_o *__this_02;
  VirtualInvokeData *pVVar3;
  MethodInfo *in_x4;
  System_IO_FileStream_c *pSVar4;
  long lVar5;
  ulong uVar6;
  int32_t *piVar7;
  EventManager_o *__this_03;
  ProgressManager_o *progress;
  System_String_o *pSVar8;
  System_Collections_Generic_List_InventoryCell__o *inventory;
  
  if ((bRam000000000205a3f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_SaveData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15776);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_963);
    bRam000000000205a3f9 = 1;
  }
  __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
              il2cpp_codegen_object_new(_DAT_01edbee8);
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor(__this_00,(MethodInfo *)0x0)
  ;
  pSVar8 = (__this->fields)._path;
  __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(_DAT_01edd7b8);
  System_IO_FileStream___ctor(__this_01,pSVar8,2,(MethodInfo *)0x0);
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
  progress = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar2 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (pIVar2[4].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  inventory = (System_Collections_Generic_List_InventoryCell__o *)
              ((pIVar2[4].klass)->_1).byval_arg.data;
  __this_02 = (SaveLoadManager_SaveData_o *)
              il2cpp_codegen_object_new(_SaveLoadManager_SaveData_TypeInfo);
  SaveLoadManager_SaveData___ctor(__this_02,progress,inventory,savePoint,in_x4);
  if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Serialize
            (__this_00,(System_IO_Stream_o *)__this_01,(Il2CppObject *)__this_02,(MethodInfo *)0x0);
  if (__this_01 != (System_IO_FileStream_o *)0x0) {
    pSVar4 = __this_01->klass;
    uVar1._0_1_ = (pSVar4->_2).rank;
    uVar1._1_1_ = (pSVar4->_2).minimumAlignment;
    uVar6 = (ulong)uVar1;
    if (uVar6 != 0) {
      piVar7 = &((pSVar4->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2))->interfaceType == _DAT_01ede240) {
          pVVar3 = &(pSVar4->vtable)._0_Equals + *piVar7;
          goto LAB_00e70cf8;
        }
        uVar6 = uVar6 - 1;
        piVar7 = piVar7 + 4;
      } while (uVar6 != 0);
    }
    pVVar3 = (VirtualInvokeData *)
             il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e70cf8:
    (*pVVar3->methodPtr)(__this_01,pVVar3->method);
  }
  pSVar8 = System_String__Concat
                     (_StringLiteral_15776,(__this->fields)._path,_StringLiteral_963,
                      (MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log((Il2CppObject *)pSVar8,(MethodInfo *)0x0);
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
  __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar5 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar5 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (__this_03 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__SendEvent(__this_03,*(System_String_o **)(lVar5 + 0x100),(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$Load  @ VA 0xE716A4 (file offset 0xE6D6A4)
// il2cpp signature: bool SaveLoadManager__Load (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e71b04) */
/* WARNING: Removing unreachable block (ram,0x00e71b90) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Restarted to delay deadcode elimination for space: stack */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__Load(SaveLoadManager_o *__this,MethodInfo *method)

{
  byte bVar1;
  ushort uVar2;
  undefined8 uVar3;
  MethodInfo_1053344 *method_00;
  char cVar4;
  bool bVar5;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *pIVar6;
  Il2CppObject *pIVar7;
  GameManager_o *__this_02;
  VirtualInvokeData *pVVar8;
  Il2CppClass *extraout_x1;
  Il2CppClass *method_01;
  MethodInfo *method_02;
  bool bVar9;
  long lVar10;
  System_IO_FileStream_c *pSVar11;
  ulong uVar12;
  int32_t *piVar13;
  ProgressManager_o *progress;
  EventManager_o *__this_03;
  System_String_o *pSVar14;
  
  if ((bRam000000000205a3fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf2b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_SaveData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15775);
    bRam000000000205a3fa = 1;
  }
  bVar5 = System_IO_File__Exists((__this->fields)._path,(MethodInfo *)0x0);
  bVar9 = false;
  if (bVar5) {
    __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
                il2cpp_codegen_object_new(_DAT_01edbee8);
    System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor
              (__this_00,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edf2b8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    uVar3 = _DAT_01edd7b8;
    if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar14 = (__this->fields)._path;
    (__this_00->fields).m_binder =
         (System_Runtime_Serialization_SerializationBinder_o *)
         **(undefined8 **)(_DAT_01edf2b8 + 0xb8);
    __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(uVar3);
    System_IO_FileStream___ctor(__this_01,pSVar14,3,(MethodInfo *)0x0);
    pIVar6 = System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Deserialize
                       (__this_00,(System_IO_Stream_o *)__this_01,(MethodInfo *)0x0);
    if (pIVar6 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar1 = (_SaveLoadManager_SaveData_TypeInfo->_2).naturalAligment;
    if (((pIVar6->klass->_2).naturalAligment < bVar1) ||
       ((pIVar6->klass->_2).typeHierarchy[(ulong)bVar1 - 1] != _SaveLoadManager_SaveData_TypeInfo))
    {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_invalid_cast_exception(pIVar6);
    }
    progress = (ProgressManager_o *)pIVar6[1].monitor;
    method_01 = _SaveLoadManager_SaveData_TypeInfo;
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method_01 = extraout_x1;
    }
    ProgressManager__LoadProgress(progress,(MethodInfo *)method_01);
    pIVar7 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar7 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (pIVar7[4].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    InventoryManager__LoadProgress
              ((InventoryManager_o *)pIVar7[4].klass,
               (System_Collections_Generic_List_string__o *)pIVar6[2].klass,(MethodInfo *)0x0);
    pIVar7 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar7 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((HintManager_o *)pIVar7[7].monitor == (HintManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    method_02 = (MethodInfo *)0x0;
    HintManager__LoadProgress
              ((HintManager_o *)pIVar7[7].monitor,
               (System_Collections_Generic_List_string__o *)pIVar6[3].klass,(MethodInfo *)0x0);
    pIVar7 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar7 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (pIVar7[8].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    TargetManager__LoadProgress
              ((TargetManager_o *)pIVar7[8].klass,
               (System_Collections_Generic_List_string__o *)pIVar6[3].monitor,method_02);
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
    cVar4 = cRam000000000205a0c9;
    lVar10 = _SettingsManager_TypeInfo;
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(undefined4 *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) =
         *(undefined4 *)&pIVar6[4].klass;
    if (cVar4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      lVar10 = _SettingsManager_TypeInfo;
    }
    if (*(int *)(lVar10 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar10 = _SettingsManager_TypeInfo;
    }
    cVar4 = cRam000000000205a0c9;
    if (**(long **)(lVar10 + 0xb8) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(undefined4 *)(**(long **)(lVar10 + 0xb8) + 0x14) = *(undefined4 *)((long)&pIVar6[4].klass + 4)
    ;
    if (cVar4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      lVar10 = _SettingsManager_TypeInfo;
    }
    if (*(int *)(lVar10 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar10 = _SettingsManager_TypeInfo;
    }
    method_00 = _Method_Singleton<GameManager>_get_Instance__;
    if (**(long **)(lVar10 + 0xb8) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(undefined1 *)(**(long **)(lVar10 + 0xb8) + 0x10) = *(undefined1 *)&pIVar6[4].monitor;
    __this_02 = (GameManager_o *)Singleton<object>__get_Instance(method_00);
    if (__this_02 == (GameManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    GameManager__StopMenuRewarded(__this_02,(MethodInfo *)0x0);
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
    __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar10 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if (lVar10 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (__this_03 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EventManager__SendEvent(__this_03,*(System_String_o **)(lVar10 + 0x10),(MethodInfo *)0x0);
    pIVar7 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar7 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((LevelManager_o *)pIVar7[5].monitor == (LevelManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    LevelManager__LoadSavedGame
              ((LevelManager_o *)pIVar7[5].monitor,(PlayerLevel_o *)pIVar6[2].monitor,
               (MethodInfo *)0x0);
    if (__this_01 != (System_IO_FileStream_o *)0x0) {
      pSVar11 = __this_01->klass;
      uVar2._0_1_ = (pSVar11->_2).rank;
      uVar2._1_1_ = (pSVar11->_2).minimumAlignment;
      uVar12 = (ulong)uVar2;
      if (uVar12 != 0) {
        piVar13 = &((pSVar11->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2))->interfaceType == _DAT_01ede240)
          {
            pVVar8 = &(pSVar11->vtable)._0_Equals + *piVar13;
            goto LAB_00e71ae8;
          }
          uVar12 = uVar12 - 1;
          piVar13 = piVar13 + 4;
        } while (uVar12 != 0);
      }
      pVVar8 = (VirtualInvokeData *)
               il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e71ae8:
      (*pVVar8->methodPtr)(__this_01,pVVar8->method);
    }
    pSVar14 = System_String__Concat(_StringLiteral_15775,(__this->fields)._path,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar14,(MethodInfo *)0x0);
    bVar9 = true;
  }
  return bVar9;
}



// ===== SaveLoadManager$$ExistsSaveFile  @ VA 0xE71D10 (file offset 0xE6DD10)
// il2cpp signature: bool SaveLoadManager__ExistsSaveFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__ExistsSaveFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = System_IO_File__Exists((__this->fields)._path,(MethodInfo *)0x0);
  return bVar1;
}



// ===== SaveLoadManager$$Delete  @ VA 0xE71F00 (file offset 0xE6DF00)
// il2cpp signature: void SaveLoadManager__Delete (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveLoadManager__Delete(SaveLoadManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  long lVar2;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a3fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a3fb = 1;
  }
  bVar1 = System_IO_File__Exists((__this->fields)._path,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  System_IO_File__Delete((__this->fields)._path,(MethodInfo *)0x0);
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
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar2 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar2 + 0x118),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveLoadManager$$SaveGeneral  @ VA 0xE72000 (file offset 0xE6E000)
// il2cpp signature: bool SaveLoadManager__SaveGeneral (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e722f4) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__SaveGeneral(SaveLoadManager_o *__this,MethodInfo *method)

{
  ushort uVar1;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *__this_02;
  VirtualInvokeData *pVVar2;
  MethodInfo *extraout_x1;
  System_IO_FileStream_c *pSVar3;
  long lVar4;
  ulong uVar5;
  int32_t *piVar6;
  EventManager_o *__this_03;
  System_String_o *pSVar7;
  Il2CppClass *pIVar8;
  
  if ((bRam000000000205a3fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_GeneralData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15788);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_963);
    bRam000000000205a3fc = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
              il2cpp_codegen_object_new(_DAT_01edbee8,method);
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor(__this_00,(MethodInfo *)0x0)
  ;
  pSVar7 = (__this->fields)._generalPath;
  __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(_DAT_01edd7b8);
  System_IO_FileStream___ctor(__this_01,pSVar7,2,(MethodInfo *)0x0);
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
  pIVar8 = (Il2CppClass *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
  __this_02 = (Il2CppObject *)il2cpp_codegen_object_new(_SaveLoadManager_GeneralData_TypeInfo);
  System_Object___ctor(__this_02,(MethodInfo *)0x0);
  __this_02[1].klass = pIVar8;
  if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Serialize
            (__this_00,(System_IO_Stream_o *)__this_01,__this_02,(MethodInfo *)0x0);
  if (__this_01 != (System_IO_FileStream_o *)0x0) {
    pSVar3 = __this_01->klass;
    uVar1._0_1_ = (pSVar3->_2).rank;
    uVar1._1_1_ = (pSVar3->_2).minimumAlignment;
    uVar5 = (ulong)uVar1;
    if (uVar5 != 0) {
      piVar6 = &((pSVar3->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2))->interfaceType == _DAT_01ede240) {
          pVVar2 = &(pSVar3->vtable)._0_Equals + *piVar6;
          goto LAB_00e721e8;
        }
        uVar5 = uVar5 - 1;
        piVar6 = piVar6 + 4;
      } while (uVar5 != 0);
    }
    pVVar2 = (VirtualInvokeData *)
             il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e721e8:
    (*pVVar2->methodPtr)(__this_01,pVVar2->method);
  }
  pSVar7 = System_String__Concat
                     (_StringLiteral_15788,(__this->fields)._generalPath,_StringLiteral_963,
                      (MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log((Il2CppObject *)pSVar7,(MethodInfo *)0x0);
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
  __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (__this_03 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__SendEvent(__this_03,*(System_String_o **)(lVar4 + 0x108),(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$SaveGeneral  @ VA 0xE72480 (file offset 0xE6E480)
// il2cpp signature: bool SaveLoadManager__SaveGeneral (SaveLoadManager_o* __this, System_String_o* base64, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__SaveGeneral
               (SaveLoadManager_o *__this,System_String_o *base64,MethodInfo *method)

{
  System_Byte_array *bytes;
  
  if ((bRam000000000205a3fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15786);
    bRam000000000205a3fd = 1;
  }
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bytes = System_Convert__FromBase64String(base64,(MethodInfo *)0x0);
  System_IO_File__WriteAllBytes((__this->fields)._generalPath,bytes,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15786,(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$LoadGeneral  @ VA 0xE7261C (file offset 0xE6E61C)
// il2cpp signature: bool SaveLoadManager__LoadGeneral (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e72830) */
/* WARNING: Removing unreachable block (ram,0x00e7289c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__LoadGeneral(SaveLoadManager_o *__this,MethodInfo *method)

{
  byte bVar1;
  ushort uVar2;
  undefined8 uVar3;
  bool bVar4;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *pIVar5;
  VirtualInvokeData *pVVar6;
  bool bVar7;
  System_IO_FileStream_c *pSVar8;
  ulong uVar9;
  int32_t *piVar10;
  Il2CppClass *progress;
  System_String_o *pSVar11;
  
  if ((bRam000000000205a3fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_GeneralData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf2b8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15787);
    bRam000000000205a3fe = 1;
  }
  bVar4 = System_IO_File__Exists((__this->fields)._generalPath,(MethodInfo *)0x0);
  bVar7 = false;
  if (bVar4) {
    __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
                il2cpp_codegen_object_new(_DAT_01edbee8);
    System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor
              (__this_00,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edf2b8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    uVar3 = _DAT_01edd7b8;
    if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar11 = (__this->fields)._generalPath;
    (__this_00->fields).m_binder =
         (System_Runtime_Serialization_SerializationBinder_o *)
         **(undefined8 **)(_DAT_01edf2b8 + 0xb8);
    __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(uVar3);
    System_IO_FileStream___ctor(__this_01,pSVar11,3,(MethodInfo *)0x0);
    pIVar5 = System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Deserialize
                       (__this_00,(System_IO_Stream_o *)__this_01,(MethodInfo *)0x0);
    if (pIVar5 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar1 = (_SaveLoadManager_GeneralData_TypeInfo->_2).naturalAligment;
    if (((pIVar5->klass->_2).naturalAligment < bVar1) ||
       ((pIVar5->klass->_2).typeHierarchy[(ulong)bVar1 - 1] != _SaveLoadManager_GeneralData_TypeInfo
       )) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_invalid_cast_exception();
    }
    progress = pIVar5[1].klass;
    if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01eddb00);
    }
    GeneralProgressManager__LoadProgress((GeneralProgressManager_o *)progress,(MethodInfo *)0x0);
    if (__this_01 != (System_IO_FileStream_o *)0x0) {
      pSVar8 = __this_01->klass;
      uVar2._0_1_ = (pSVar8->_2).rank;
      uVar2._1_1_ = (pSVar8->_2).minimumAlignment;
      uVar9 = (ulong)uVar2;
      if (uVar9 != 0) {
        piVar10 = &((pSVar8->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType == _DAT_01ede240)
          {
            pVVar6 = &(pSVar8->vtable)._0_Equals + *piVar10;
            goto LAB_00e72818;
          }
          uVar9 = uVar9 - 1;
          piVar10 = piVar10 + 4;
        } while (uVar9 != 0);
      }
      pVVar6 = (VirtualInvokeData *)
               il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e72818:
      (*pVVar6->methodPtr)(__this_01,pVVar6->method);
    }
    pSVar11 = System_String__Concat
                        (_StringLiteral_15787,(__this->fields)._generalPath,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar11,(MethodInfo *)0x0);
    bVar7 = true;
  }
  return bVar7;
}



// ===== SaveLoadManager$$ExistsGeneralProgressFile  @ VA 0xE729B8 (file offset 0xE6E9B8)
// il2cpp signature: bool SaveLoadManager__ExistsGeneralProgressFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__ExistsGeneralProgressFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = System_IO_File__Exists((__this->fields)._generalPath,(MethodInfo *)0x0);
  return bVar1;
}



// ===== SaveLoadManager$$SaveSkin  @ VA 0xE729C4 (file offset 0xE6E9C4)
// il2cpp signature: bool SaveLoadManager__SaveSkin (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e72cc0) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__SaveSkin(SaveLoadManager_o *__this,MethodInfo *method)

{
  ushort uVar1;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *__this_02;
  VirtualInvokeData *pVVar2;
  MethodInfo *extraout_x1;
  System_IO_FileStream_c *pSVar3;
  long lVar4;
  ulong uVar5;
  int32_t *piVar6;
  EventManager_o *__this_03;
  System_String_o *pSVar7;
  Il2CppClass *pIVar8;
  
  if ((bRam000000000205a3ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_SkinData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15811);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_963);
    bRam000000000205a3ff = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
              il2cpp_codegen_object_new(_DAT_01edbee8,method);
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor(__this_00,(MethodInfo *)0x0)
  ;
  pSVar7 = (__this->fields)._skinPath;
  __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(_DAT_01edd7b8);
  System_IO_FileStream___ctor(__this_01,pSVar7,2,(MethodInfo *)0x0);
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
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pIVar8 = *(Il2CppClass **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x30);
  __this_02 = (Il2CppObject *)il2cpp_codegen_object_new(_SaveLoadManager_SkinData_TypeInfo);
  System_Object___ctor(__this_02,(MethodInfo *)0x0);
  __this_02[1].klass = pIVar8;
  if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Serialize
            (__this_00,(System_IO_Stream_o *)__this_01,__this_02,(MethodInfo *)0x0);
  if (__this_01 != (System_IO_FileStream_o *)0x0) {
    pSVar3 = __this_01->klass;
    uVar1._0_1_ = (pSVar3->_2).rank;
    uVar1._1_1_ = (pSVar3->_2).minimumAlignment;
    uVar5 = (ulong)uVar1;
    if (uVar5 != 0) {
      piVar6 = &((pSVar3->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2))->interfaceType == _DAT_01ede240) {
          pVVar2 = &(pSVar3->vtable)._0_Equals + *piVar6;
          goto LAB_00e72bb4;
        }
        uVar5 = uVar5 - 1;
        piVar6 = piVar6 + 4;
      } while (uVar5 != 0);
    }
    pVVar2 = (VirtualInvokeData *)
             il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e72bb4:
    (*pVVar2->methodPtr)(__this_01,pVVar2->method);
  }
  pSVar7 = System_String__Concat
                     (_StringLiteral_15811,(__this->fields)._skinPath,_StringLiteral_963,
                      (MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log((Il2CppObject *)pSVar7,(MethodInfo *)0x0);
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
  __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (__this_03 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__SendEvent(__this_03,*(System_String_o **)(lVar4 + 0x110),(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$SaveSkin  @ VA 0xE72E50 (file offset 0xE6EE50)
// il2cpp signature: bool SaveLoadManager__SaveSkin (SaveLoadManager_o* __this, System_String_o* base64, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__SaveSkin(SaveLoadManager_o *__this,System_String_o *base64,MethodInfo *method)

{
  System_Byte_array *bytes;
  
  if ((bRam000000000205a400 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15809);
    bRam000000000205a400 = 1;
  }
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bytes = System_Convert__FromBase64String(base64,(MethodInfo *)0x0);
  System_IO_File__WriteAllBytes((__this->fields)._skinPath,bytes,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15809,(MethodInfo *)0x0);
  return true;
}



// ===== SaveLoadManager$$LoadSkin  @ VA 0xE72FEC (file offset 0xE6EFEC)
// il2cpp signature: bool SaveLoadManager__LoadSkin (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e7323c) */
/* WARNING: Removing unreachable block (ram,0x00e732ac) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__LoadSkin(SaveLoadManager_o *__this,MethodInfo *method)

{
  byte bVar1;
  ushort uVar2;
  undefined8 uVar3;
  bool bVar4;
  System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *__this_00;
  System_IO_FileStream_o *__this_01;
  Il2CppObject *pIVar5;
  VirtualInvokeData *pVVar6;
  bool bVar7;
  System_IO_FileStream_c *pSVar8;
  ulong uVar9;
  int32_t *piVar10;
  System_String_o *pSVar11;
  
  if ((bRam000000000205a401 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbee8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd7b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf2b8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_SkinData_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15810);
    bRam000000000205a401 = 1;
  }
  bVar4 = System_IO_File__Exists((__this->fields)._skinPath,(MethodInfo *)0x0);
  bVar7 = false;
  if (bVar4) {
    __this_00 = (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)
                il2cpp_codegen_object_new(_DAT_01edbee8);
    System_Runtime_Serialization_Formatters_Binary_BinaryFormatter___ctor
              (__this_00,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edf2b8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    uVar3 = _DAT_01edd7b8;
    if (__this_00 == (System_Runtime_Serialization_Formatters_Binary_BinaryFormatter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar11 = (__this->fields)._skinPath;
    (__this_00->fields).m_binder =
         (System_Runtime_Serialization_SerializationBinder_o *)
         **(undefined8 **)(_DAT_01edf2b8 + 0xb8);
    __this_01 = (System_IO_FileStream_o *)il2cpp_codegen_object_new(uVar3);
    System_IO_FileStream___ctor(__this_01,pSVar11,3,(MethodInfo *)0x0);
    pIVar5 = System_Runtime_Serialization_Formatters_Binary_BinaryFormatter__Deserialize
                       (__this_00,(System_IO_Stream_o *)__this_01,(MethodInfo *)0x0);
    if (pIVar5 != (Il2CppObject *)0x0) {
      bVar1 = (_SaveLoadManager_SkinData_TypeInfo->_2).naturalAligment;
      if (((pIVar5->klass->_2).naturalAligment < bVar1) ||
         ((pIVar5->klass->_2).typeHierarchy[(ulong)bVar1 - 1] != _SaveLoadManager_SkinData_TypeInfo)
         ) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pIVar5);
      }
    }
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
    if (pIVar5 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(Il2CppClass **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x30) = pIVar5[1].klass;
    if (__this_01 != (System_IO_FileStream_o *)0x0) {
      pSVar8 = __this_01->klass;
      uVar2._0_1_ = (pSVar8->_2).rank;
      uVar2._1_1_ = (pSVar8->_2).minimumAlignment;
      uVar9 = (ulong)uVar2;
      if (uVar9 != 0) {
        piVar10 = &((pSVar8->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType == _DAT_01ede240)
          {
            pVVar6 = &(pSVar8->vtable)._0_Equals + *piVar10;
            goto LAB_00e73224;
          }
          uVar9 = uVar9 - 1;
          piVar10 = piVar10 + 4;
        } while (uVar9 != 0);
      }
      pVVar6 = (VirtualInvokeData *)
               il2cpp_codegen_get_interface_invoke_data(__this_01,_DAT_01ede240,0);
LAB_00e73224:
      (*pVVar6->methodPtr)(__this_01,pVVar6->method);
    }
    pSVar11 = System_String__Concat
                        (_StringLiteral_15810,(__this->fields)._skinPath,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar11,(MethodInfo *)0x0);
    bVar7 = true;
  }
  return bVar7;
}



// ===== SaveLoadManager$$ExistsSkinFile  @ VA 0xE733D4 (file offset 0xE6F3D4)
// il2cpp signature: bool SaveLoadManager__ExistsSkinFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveLoadManager__ExistsSkinFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = System_IO_File__Exists((__this->fields)._skinPath,(MethodInfo *)0x0);
  return bVar1;
}



// ===== SaveLoadManager$$GetBase64SaveFile  @ VA 0xE733E0 (file offset 0xE6F3E0)
// il2cpp signature: System_String_o* SaveLoadManager__GetBase64SaveFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * SaveLoadManager__GetBase64SaveFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  System_Byte_array *inArray;
  System_String_o *pSVar1;
  
  if ((bRam000000000205a402 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    bRam000000000205a402 = 1;
  }
  inArray = System_IO_File__ReadAllBytes((__this->fields)._path,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edc890);
  }
  pSVar1 = System_Convert__ToBase64String(inArray,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== SaveLoadManager$$GetBase64GeneralProgressFile  @ VA 0xE7344C (file offset 0xE6F44C)
// il2cpp signature: System_String_o* SaveLoadManager__GetBase64GeneralProgressFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
SaveLoadManager__GetBase64GeneralProgressFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  System_Byte_array *inArray;
  System_String_o *pSVar1;
  
  if ((bRam000000000205a403 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    bRam000000000205a403 = 1;
  }
  inArray = System_IO_File__ReadAllBytes((__this->fields)._generalPath,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edc890);
  }
  pSVar1 = System_Convert__ToBase64String(inArray,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== SaveLoadManager$$GetBase64SkinFile  @ VA 0xE734B8 (file offset 0xE6F4B8)
// il2cpp signature: System_String_o* SaveLoadManager__GetBase64SkinFile (SaveLoadManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * SaveLoadManager__GetBase64SkinFile(SaveLoadManager_o *__this,MethodInfo *method)

{
  System_Byte_array *inArray;
  System_String_o *pSVar1;
  
  if ((bRam000000000205a404 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc890);
    bRam000000000205a404 = 1;
  }
  inArray = System_IO_File__ReadAllBytes((__this->fields)._skinPath,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edc890 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edc890);
  }
  pSVar1 = System_Convert__ToBase64String(inArray,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== SaveLoadManager$$.cctor  @ VA 0xE73524 (file offset 0xE6F524)
// il2cpp signature: void SaveLoadManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveLoadManager___cctor(MethodInfo *method)

{
  undefined1 auVar1 [16];
  
  if ((bRam000000000205a405 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a405 = 1;
  }
  auVar1 = il2cpp_codegen_object_new(_SaveLoadManager_TypeInfo);
  SaveLoadManager___ctor(auVar1._0_8_,auVar1._8_8_);
  **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) = auVar1._0_8_;
  return;
}


