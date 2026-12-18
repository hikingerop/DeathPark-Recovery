// Ghidra 11.4.2 decompilation of IL2CPP class GameOverMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GameOverMenu$$Awake  @ VA 0xE7BEE4 (file offset 0xE77EE4)
// il2cpp signature: void GameOverMenu__Awake (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu__Awake(GameOverMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  UnityEngine_UI_Button_o *pUVar1;
  UnityEngine_Events_UnityEvent_o *__this_00;
  
  if ((bRam000000000205a470 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameOverMenu_OnLoadClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a470 = 1;
    method = extraout_x1;
  }
  pUVar1 = (__this->fields).loadGame;
  if (pUVar1 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUVar1->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      GameOverMenu__ResetMenu(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameOverMenu$$ResetMenu  @ VA 0xE7BF7C (file offset 0xE77F7C)
// il2cpp signature: void GameOverMenu__ResetMenu (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu__ResetMenu(GameOverMenu_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUVar1;
  UnityEngine_UI_Image_o *pUVar2;
  MethodInfo *method_00;
  
  pUVar1 = (__this->fields).gameOver;
  if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar1,false,(MethodInfo *)0x0);
    pUVar2 = (__this->fields).line;
    if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
      UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar2,false,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).mainButton;
      if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)pUVar2,false,(MethodInfo *)0x0);
        pUVar1 = (__this->fields).mainText;
        if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
          UnityEngine_Behaviour__set_enabled
                    ((UnityEngine_Behaviour_o *)pUVar1,false,(MethodInfo *)0x0);
          pUVar1 = (__this->fields).loadText;
          if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
            UnityEngine_Behaviour__set_enabled
                      ((UnityEngine_Behaviour_o *)pUVar1,false,(MethodInfo *)0x0);
            GameOverMenu__UpdateContinueButton(__this,method_00);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameOverMenu$$OnLoadClick  @ VA 0xE7BFF8 (file offset 0xE77FF8)
// il2cpp signature: void GameOverMenu__OnLoadClick (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu__OnLoadClick(GameOverMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  
  if ((bRam000000000205a471 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a471 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
      (SaveLoadManager_o *)0x0) {
    SaveLoadManager__Load
              ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),method);
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameOverMenu$$OnDisable  @ VA 0xE7C0A8 (file offset 0xE780A8)
// il2cpp signature: void GameOverMenu__OnDisable (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu__OnDisable(GameOverMenu_o *__this,MethodInfo *method)

{
  GameOverMenu__ResetMenu(__this,method);
  return;
}



// ===== GameOverMenu$$UpdateContinueButton  @ VA 0xE7C0AC (file offset 0xE780AC)
// il2cpp signature: void GameOverMenu__UpdateContinueButton (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu__UpdateContinueButton(GameOverMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_UI_ColorBlock_o UStack_c8;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a472 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc590);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a472 = 1;
  }
  pUVar2 = (__this->fields).loadGame;
  uStack_30 = 0;
  uStack_68 = 0;
  uStack_70 = 0;
  uStack_58 = 0;
  uStack_60 = 0;
  uStack_48 = 0;
  uStack_50 = 0;
  uStack_38 = 0;
  uStack_40 = 0;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    func_0x01d1c5e0(&uStack_70,&(pUVar2->fields).super.m_Colors.fields.m_HighlightedColor,0x48);
    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a2d4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
      cRam000000000205a2d4 = '\x01';
    }
    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (**(long **)(_SaveLoadManager_TypeInfo + 0xb8) != 0) {
      bVar1 = System_IO_File__Exists
                        (*(System_String_o **)(**(long **)(_SaveLoadManager_TypeInfo + 0xb8) + 0x10)
                         ,(MethodInfo *)0x0);
      if (bVar1) {
        if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pUVar2 = (__this->fields).loadGame;
        if (pUVar2 == (UnityEngine_UI_Button_o *)0x0) goto LAB_00e7c224;
        UnityEngine_UI_Selectable__set_interactable
                  ((UnityEngine_UI_Selectable_o *)pUVar2,true,(MethodInfo *)0x0);
        UStack_c8.fields.m_NormalColor.fields.a = 1.0;
      }
      else {
        if (*(int *)(_DAT_01edc590 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pUVar2 = (__this->fields).loadGame;
        if (pUVar2 == (UnityEngine_UI_Button_o *)0x0) goto LAB_00e7c224;
        UnityEngine_UI_Selectable__set_interactable
                  ((UnityEngine_UI_Selectable_o *)pUVar2,false,(MethodInfo *)0x0);
        UStack_c8.fields.m_NormalColor.fields.a = 0.39215687;
      }
      pUVar2 = (__this->fields).loadGame;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        UStack_c8.fields.m_NormalColor.fields._0_8_ = NEON_fmov(0x3f800000,4);
        UStack_c8.fields.m_NormalColor.fields.b = 1.0;
        func_0x01d1c5e0(&UStack_c8.fields.m_HighlightedColor,&uStack_70,0x48);
        UnityEngine_UI_Selectable__set_colors
                  ((UnityEngine_UI_Selectable_o *)pUVar2,&UStack_c8,(MethodInfo *)0x0);
        return;
      }
    }
  }
LAB_00e7c224:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameOverMenu$$.ctor  @ VA 0xE7C228 (file offset 0xE78228)
// il2cpp signature: void GameOverMenu___ctor (GameOverMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameOverMenu___ctor(GameOverMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


