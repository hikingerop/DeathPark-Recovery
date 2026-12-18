// Ghidra 11.4.2 decompilation of IL2CPP class HiddenObject from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HiddenObject$$.ctor  @ VA 0xE2E004 (file offset 0xE2A004)
// il2cpp signature: void HiddenObject___ctor (HiddenObject_o* __this, ItemData_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HiddenObject___ctor(HiddenObject_o *__this,ItemData_o *item,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  if (item != (ItemData_o *)0x0) {
    pSVar1 = (item->fields).name;
    (__this->fields).image = (item->fields).image;
    (__this->fields).name = pSVar1;
    (__this->fields).messageOnPickup = (item->fields).messageOnPickup;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


