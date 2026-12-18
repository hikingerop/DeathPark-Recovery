// Ghidra 11.4.2 decompilation of IL2CPP class Menu.Version from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Menu.Version$$Start  @ VA 0xEA9D88 (file offset 0xEA5D88)
// il2cpp signature: void Menu_Version__Start (Menu_Version_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_Version__Start(Menu_Version_o *__this,MethodInfo *method)

{
  System_String_o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  Il2CppMethodPointer pIStack_28;
  
  if ((bRam000000000205a694 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Text>__);
    bRam000000000205a694 = 1;
  }
  UVar2 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edba30,UVar2.monitor);
  }
  pSVar1 = UnityEngine_Application__get_version((MethodInfo *)0x0);
  if (pIStack_28 != (Il2CppMethodPointer)0x0) {
    (**(code **)(*(long *)pIStack_28 + 0x5e8))
              (pIStack_28,pSVar1,*(undefined8 *)(*(long *)pIStack_28 + 0x5f0));
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.Version$$.ctor  @ VA 0xEA9E30 (file offset 0xEA5E30)
// il2cpp signature: void Menu_Version___ctor (Menu_Version_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_Version___ctor(Menu_Version_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


