// Ghidra 11.4.2 decompilation of IL2CPP class LoadingChangeLevel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LoadingChangeLevel$$SetBackground  @ VA 0xE7A84C (file offset 0xE7684C)
// il2cpp signature: void LoadingChangeLevel__SetBackground (LoadingChangeLevel_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingChangeLevel__SetBackground
               (LoadingChangeLevel_o *__this,int32_t level,MethodInfo *method)

{
  uint uVar1;
  int32_t index;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  UnityEngine_Sprite_o **ppUVar2;
  UnityEngine_UI_Text_array *pUVar3;
  UnityEngine_UI_Image_c *pUVar4;
  uint uVar5;
  UnityEngine_UI_Text_o *pUVar6;
  long lVar7;
  UnityEngine_UI_RectMask2D_c *__this_01;
  System_Collections_Generic_List_string__o *__this_02;
  uint uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar11;
  System_String_o *pSStack_58;
  
  if ((bRam000000000205a484 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    bRam000000000205a484 = 1;
  }
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
              (__this->fields).CurrentImage;
  if (level < 2) {
    if ((level == 0) || (level != 1)) {
LAB_00e7a8f0:
      if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
      goto LAB_00e7aa40;
      uVar8 = 0;
      ppUVar2 = &(__this->fields).ParkImage;
    }
    else {
      if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
      goto LAB_00e7aa40;
      ppUVar2 = &(__this->fields).BuildingImage;
      uVar8 = 1;
    }
  }
  else if (level == 2) {
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e7aa40;
    ppUVar2 = &(__this->fields).LabyrinthImage;
    uVar8 = 2;
  }
  else {
    if (level != 3) goto LAB_00e7a8f0;
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e7aa40;
    ppUVar2 = &(__this->fields).TentImage;
    uVar8 = 3;
  }
  UnityEngine_UI_Image__set_sprite((UnityEngine_UI_Image_o *)__this_00,*ppUVar2,(MethodInfo *)0x0);
  pUVar6 = (__this->fields).CurrentHint;
  if (*(int *)&(_DAT_01edf848->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cf == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    cRam000000000205a0cf = '\x01';
  }
  if (*(int *)&(_DAT_01edf848->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_02 = (__this->fields).Hints;
  __this_00 = _DAT_01edf848;
  if (__this_02 != (System_Collections_Generic_List_string__o *)0x0) {
    __this_01 = ((UnityEngine_UI_RectMask2D_o *)_DAT_01edf848->static_fields)->klass;
    index = UnityEngine_Random__Range(0,(__this_02->fields)._size,(MethodInfo *)0x0);
    UVar11 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                       ((System_Collections_Generic_List_T__o *)__this_02,index,
                        (MethodInfo_10161CC *)&pSStack_58);
    __this_00 = UVar11.klass;
    if ((__this_01 != (UnityEngine_UI_RectMask2D_c *)0x0) &&
       (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    MessageManager__GetMessageByPhraseName
                              ((MessageManager_o *)__this_01,pSStack_58,(MethodInfo *)0x0),
       pUVar6 != (UnityEngine_UI_Text_o *)0x0)) {
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  (*(pUVar6->klass->vtable)._75_set_text.methodPtr)
                            (pUVar6,__this_00,(pUVar6->klass->vtable)._75_set_text.method);
      pUVar3 = (__this->fields).LevelNames;
      if (pUVar3 != (UnityEngine_UI_Text_array *)0x0) {
        lVar7 = 0;
        do {
          uVar1 = (uint)pUVar3->max_length;
          uVar5 = (uint)lVar7;
          if ((int)uVar1 <= (int)uVar5) {
            return;
          }
          uVar9 = 0x3f800000;
          if (uVar8 != uVar5) {
            uVar9 = 0x3f000000;
          }
          uVar10 = 0;
          if (uVar8 != uVar5) {
            uVar10 = 0x3f000000;
          }
          if (uVar1 <= uVar5) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception(uVar9);
          }
          __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      pUVar3->m_Items[lVar7];
          if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) break;
          pUVar4 = (UnityEngine_UI_Image_c *)(__this_00->_1).image;
          __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      (*(pUVar4->vtable)._23_set_color.methodPtr)
                                (uVar9,uVar10,uVar10,0x3f800000,__this_00,
                                 (pUVar4->vtable)._23_set_color.method);
          pUVar3 = (__this->fields).LevelNames;
          lVar7 = lVar7 + 1;
        } while (pUVar3 != (UnityEngine_UI_Text_array *)0x0);
      }
    }
  }
LAB_00e7aa40:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== LoadingChangeLevel$$Update  @ VA 0xE7DF78 (file offset 0xE79F78)
// il2cpp signature: void LoadingChangeLevel__Update (LoadingChangeLevel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingChangeLevel__Update(LoadingChangeLevel_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Vector3_o UVar1;
  
  __this_00 = (__this->fields).LoadingIcon;
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UVar1 = UnityEngine_Transform__get_eulerAngles(__this_00,(MethodInfo *)0x0);
    TransformExtention__SetEulerAngles
              (__this_00,0.0,0.0,UVar1.fields.z - (__this->fields).iconRotationSpeed,
               (MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LoadingChangeLevel$$.ctor  @ VA 0xE7DFC0 (file offset 0xE79FC0)
// il2cpp signature: void LoadingChangeLevel___ctor (LoadingChangeLevel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingChangeLevel___ctor(LoadingChangeLevel_o *__this,MethodInfo *method)

{
  (__this->fields).iconRotationSpeed = 1.5;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


