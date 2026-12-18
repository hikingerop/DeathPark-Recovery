// Ghidra 11.4.2 decompilation of IL2CPP class MainMenuButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MainMenuButton$$Start  @ VA 0xE4D928 (file offset 0xE49928)
// il2cpp signature: void MainMenuButton__Start (MainMenuButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenuButton__Start(MainMenuButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a2a8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_MainMenuButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2a8 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._button = pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUStack_28->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar1.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenuButton$$OnClick  @ VA 0xE4D9EC (file offset 0xE499EC)
// il2cpp signature: void MainMenuButton__OnClick (MainMenuButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenuButton__OnClick(MainMenuButton_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  GameManager_o *__this_01;
  
  if ((bRam000000000205a2a9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2a9 = 1;
  }
  __this_00 = (__this->fields).currentMenu;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    __this_01 = (GameManager_o *)
                Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (__this_01 != (GameManager_o *)0x0) {
      GameManager__RestartGame(__this_01,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MainMenuButton$$.ctor  @ VA 0xE4DA54 (file offset 0xE49A54)
// il2cpp signature: void MainMenuButton___ctor (MainMenuButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MainMenuButton___ctor(MainMenuButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


