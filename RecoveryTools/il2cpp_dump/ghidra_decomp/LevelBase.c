// Ghidra 11.4.2 decompilation of IL2CPP class LevelBase from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LevelBase$$.ctor  @ VA 0xE5C880 (file offset 0xE58880)
// il2cpp signature: void LevelBase___ctor (LevelBase_o* __this, int32_t level, bool dontUnload, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelBase___ctor(LevelBase_o *__this,int32_t level,bool dontUnload,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._Level_k__BackingField = level;
  (__this->fields)._DontUnload_k__BackingField = dontUnload;
  return;
}



// ===== LevelBase$$.ctor  @ VA 0xE5C9C4 (file offset 0xE589C4)
// il2cpp signature: void LevelBase___ctor (LevelBase_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LevelBase___ctor(LevelBase_o *__this,int32_t level,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._Level_k__BackingField = level;
  (__this->fields)._DontUnload_k__BackingField = false;
  return;
}



// ===== LevelBase$$get_Level  @ VA 0xE5D068 (file offset 0xE59068)
// il2cpp signature: int32_t LevelBase__get_Level (LevelBase_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t LevelBase__get_Level(LevelBase_o *__this,MethodInfo *method)

{
  return (__this->fields)._Level_k__BackingField;
}



// ===== LevelBase$$get_DontUnload  @ VA 0xE5D070 (file offset 0xE59070)
// il2cpp signature: bool LevelBase__get_DontUnload (LevelBase_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LevelBase__get_DontUnload(LevelBase_o *__this,MethodInfo *method)

{
  return (__this->fields)._DontUnload_k__BackingField;
}



// ===== LevelBase$$GetLevel  @ VA 0xE5D078 (file offset 0xE59078)
// il2cpp signature: LevelBase_o* LevelBase__GetLevel (int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

LevelBase_o * LevelBase__GetLevel(int32_t level,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *in_x2;
  BedroomLevel_o *__this;
  
  if ((bRam000000000205a31e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbe10);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc170);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd390);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd398);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3a8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3b0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf160);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0030);
    il2cpp_codegen_initialize_runtime_metadata(&TentLevel_TypeInfo);
    bRam000000000205a31e = 1;
    method = extraout_x1;
  }
  __this = (BedroomLevel_o *)0x0;
  if (level < 5) {
    if (level < 2) {
      if (level == 0) {
        __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01ee0030,method);
        ParkLevel___ctor((ParkLevel_o *)__this,0,in_x2);
      }
      else if (level == 1) {
        __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edc170,method);
        BuildingLevel___ctor((BuildingLevel_o *)__this,1,in_x2);
      }
    }
    else if (level == 2) {
      __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edf160,method);
      LabyrinthLevel___ctor((LabyrinthLevel_o *)__this,2,in_x2);
    }
    else if (level == 3) {
      __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_TentLevel_TypeInfo,method);
      TentLevel___ctor((TentLevel_o *)__this,3,in_x2);
    }
    else if (level == 4) {
      __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edbe10,method);
      BedroomLevel___ctor(__this,4,in_x2);
    }
  }
  else if (level < 7) {
    if (level == 5) {
      __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3a8,method);
      EndGoodLevel___ctor((EndGoodLevel_o *)__this,5,in_x2);
    }
    else if (level == 6) {
      __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3b0,method);
      EndMediumLevel___ctor((EndMediumLevel_o *)__this,6,in_x2);
    }
  }
  else if (level == 7) {
    __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edd390,method);
    EndBadLevel___ctor((EndBadLevel_o *)__this,7,in_x2);
  }
  else if (level == 8) {
    __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edd398,method);
    EndBonusJackLevel___ctor((EndBonusJackLevel_o *)__this,8,in_x2);
  }
  else if (level == 9) {
    __this = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3a0,method);
    EndEasyAfterGhostLevel___ctor((EndEasyAfterGhostLevel_o *)__this,9,in_x2);
  }
  return (LevelBase_o *)__this;
}



// ===== LevelBase$$GetAllLevels  @ VA 0xE5D4DC (file offset 0xE594DC)
// il2cpp signature: System_Collections_Generic_IList_LevelBase__o* LevelBase__GetAllLevels (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IList_LevelBase__o * LevelBase__GetAllLevels(MethodInfo *method)

{
  System_Collections_Generic_List_T__o *__this;
  ParkLevel_o *__this_00;
  BuildingLevel_o *__this_01;
  LabyrinthLevel_o *__this_02;
  TentLevel_o *__this_03;
  BedroomLevel_o *__this_04;
  EndGoodLevel_o *__this_05;
  EndMediumLevel_o *__this_06;
  EndBadLevel_o *__this_07;
  EndBonusJackLevel_o *__this_08;
  EndEasyAfterGhostLevel_o *__this_09;
  MethodInfo *in_x2;
  MethodInfo *pMVar1;
  
  if ((bRam000000000205a31f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbe10);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc170);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd390);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd398);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3a8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3b0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf160);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LevelBase>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<LevelBase>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9028);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0030);
    il2cpp_codegen_initialize_runtime_metadata(&TentLevel_TypeInfo);
    bRam000000000205a31f = 1;
  }
  __this = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed9028);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this,_Method_System_Collections_Generic_List<LevelBase>__ctor__);
  __this_00 = (ParkLevel_o *)il2cpp_codegen_object_new(_DAT_01ee0030);
  ParkLevel___ctor(__this_00,0,in_x2);
  if (__this != (System_Collections_Generic_List_T__o *)0x0) {
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_00);
    __this_01 = (BuildingLevel_o *)il2cpp_codegen_object_new(_DAT_01edc170);
    BuildingLevel___ctor(__this_01,1,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_01);
    __this_02 = (LabyrinthLevel_o *)il2cpp_codegen_object_new(_DAT_01edf160);
    LabyrinthLevel___ctor(__this_02,2,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_02);
    __this_03 = (TentLevel_o *)il2cpp_codegen_object_new(_TentLevel_TypeInfo);
    TentLevel___ctor(__this_03,3,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_03);
    __this_04 = (BedroomLevel_o *)il2cpp_codegen_object_new(_DAT_01edbe10);
    BedroomLevel___ctor(__this_04,4,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_04);
    __this_05 = (EndGoodLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3a8);
    EndGoodLevel___ctor(__this_05,5,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_05);
    __this_06 = (EndMediumLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3b0);
    EndMediumLevel___ctor(__this_06,6,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_06);
    __this_07 = (EndBadLevel_o *)il2cpp_codegen_object_new(_DAT_01edd390);
    EndBadLevel___ctor(__this_07,7,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_07);
    __this_08 = (EndBonusJackLevel_o *)il2cpp_codegen_object_new(_DAT_01edd398);
    EndBonusJackLevel___ctor(__this_08,8,pMVar1);
    pMVar1 = _Method_System_Collections_Generic_List<LevelBase>_Add__;
    func_0x00e271f8(__this,__this_08);
    __this_09 = (EndEasyAfterGhostLevel_o *)il2cpp_codegen_object_new(_DAT_01edd3a0);
    EndEasyAfterGhostLevel___ctor(__this_09,9,pMVar1);
    func_0x00e271f8(__this,__this_09,_Method_System_Collections_Generic_List<LevelBase>_Add__);
    return (System_Collections_Generic_IList_LevelBase__o *)__this;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


