// Ghidra 11.4.2 decompilation of IL2CPP class _2_Scripts.Helpers.UI.NewGamePanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== _2_Scripts.Helpers.UI.NewGamePanel$$Start  @ VA 0xEAC404 (file offset 0xEA8404)
// il2cpp signature: void _2_Scripts_Helpers_UI_NewGamePanel__Start (_2_Scripts_Helpers_UI_NewGamePanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void _2_Scripts_Helpers_UI_NewGamePanel__Start
               (_2_Scripts_Helpers_UI_NewGamePanel_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  Buttons_IconButton_o *__this_00;
  
  __this_00 = (__this->fields).button;
  if (__this_00 != (Buttons_IconButton_o *)0x0) {
    Buttons_IconButton__SetIconInfo(__this_00,(__this->fields).info,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== _2_Scripts.Helpers.UI.NewGamePanel$$.ctor  @ VA 0xEAC420 (file offset 0xEA8420)
// il2cpp signature: void _2_Scripts_Helpers_UI_NewGamePanel___ctor (_2_Scripts_Helpers_UI_NewGamePanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void _2_Scripts_Helpers_UI_NewGamePanel___ctor
               (_2_Scripts_Helpers_UI_NewGamePanel_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


