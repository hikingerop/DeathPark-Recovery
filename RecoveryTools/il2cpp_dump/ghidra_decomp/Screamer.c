// Ghidra 11.4.2 decompilation of IL2CPP class Screamer from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Screamer$$Start  @ VA 0xE8577C (file offset 0xE8177C)
// il2cpp signature: void Screamer__Start (Screamer_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Screamer__Start(Screamer_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *__this_00;
  ProgressManager_o *__this_01;
  ProgressInfo_o *pPVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x3;
  System_Boolean_array *pSVar2;
  long lVar3;
  
  if ((bRam000000000205a4f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabb8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a4f3 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  lVar3 = **(long **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((__this_00 == (UnityEngine_Object_o *)0x0) ||
     (__this_01 = (ProgressManager_o *)UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0),
     lVar3 == 0)) {
LAB_00e8587c:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pPVar1 = ProgressManager__GetProgressInfo
                     (__this_01,
                      *(System_Collections_Generic_Dictionary_string__ProgressInfo__o **)
                       (lVar3 + 0x20),(System_String_o *)__this_01,in_x3);
  if ((pPVar1 == (ProgressInfo_o *)0x0) ||
     (pSVar2 = (pPVar1->fields)._UsedList_k__BackingField, pSVar2 == (System_Boolean_array *)0x0)) {
    pSVar2 = (__this->fields).usedList;
    if (pSVar2 == (System_Boolean_array *)0x0) goto LAB_00e85858;
  }
  else {
    if (__this == (Screamer_o *)0x0) goto LAB_00e8587c;
    (__this->fields).usedList = pSVar2;
  }
  if (pSVar2->max_length != 0) {
    return;
  }
LAB_00e85858:
  pSVar2 = (System_Boolean_array *)il2cpp_codegen_array_new(_DAT_01edabb8,1);
  (__this->fields).usedList = pSVar2;
  return;
}



// ===== Screamer$$SaveChanges  @ VA 0xE85B7C (file offset 0xE81B7C)
// il2cpp signature: void Screamer__SaveChanges (Screamer_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Screamer__SaveChanges(Screamer_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *__this_01;
  ProgressManager_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x4;
  long lVar1;
  
  if ((bRam000000000205a4f4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a4f4 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  lVar1 = **(long **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Object_o *)0x0) {
    name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0);
    __this_01 = (ProgressInfo_o *)il2cpp_codegen_object_new(_DAT_01ee0530);
    ProgressInfo___ctor(__this_01,(MethodInfo *)0x0);
    if ((__this_01 != (ProgressInfo_o *)0x0) &&
       ((__this_01->fields)._UsedList_k__BackingField = (__this->fields).usedList, lVar1 != 0)) {
      ProgressManager__AddProgressInfo
                (__this_02,
                 *(System_Collections_Generic_Dictionary_string__ProgressInfo__o **)(lVar1 + 0x20),
                 name,__this_01,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Screamer$$.ctor  @ VA 0xE85CD0 (file offset 0xE81CD0)
// il2cpp signature: void Screamer___ctor (Screamer_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Screamer___ctor(Screamer_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


