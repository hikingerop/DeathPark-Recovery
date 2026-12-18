// Ghidra 11.4.2 decompilation of IL2CPP class Managers.IconManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Managers.IconManager$$OnEnable  @ VA 0xEABBF4 (file offset 0xEA7BF4)
// il2cpp signature: void Managers_IconManager__OnEnable (Managers_IconManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Managers_IconManager__OnEnable(Managers_IconManager_o *__this,MethodInfo *method)

{
  uint uVar1;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  Buttons_IconButton_array *pBVar4;
  uint uVar5;
  Managers_IconInfo_array *source;
  System_Func_TSource__bool__o *predicate;
  long lVar6;
  
  if ((bRam000000000205a6a8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Take<IconInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<IconInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Where<IconInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a88);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Managers_IconManager_<>c_<OnEnable>b__2_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Managers_IconManager_<>c_TypeInfo);
    bRam000000000205a6a8 = 1;
    method = extraout_x1;
  }
  source = (__this->fields).icons;
  if (*(int *)(_Managers_IconManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_Managers_IconManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)
               (*(long *)(_Managers_IconManager_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_Managers_IconManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_Managers_IconManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7a88);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_Managers_IconManager_<>c_TypeInfo + 0xb8) + 8) =
         predicate;
  }
  pSVar2 = System_Linq_Enumerable__Where<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                      _Method_System_Linq_Enumerable_Where<IconInfo>__);
  pBVar4 = (__this->fields).buttons;
  if (pBVar4 != (Buttons_IconButton_array *)0x0) {
    method_00 = _Method_System_Linq_Enumerable_Take<IconInfo>__;
    pSVar2 = System_Linq_Enumerable__Take<__Il2CppFullySharedGenericType>
                       (pSVar2,(int32_t)pBVar4->max_length,
                        (MethodInfo_F1F6CC *)_Method_System_Linq_Enumerable_Take<IconInfo>__);
    pUVar3 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                       (pSVar2,_Method_System_Linq_Enumerable_ToArray<IconInfo>__);
    if (pUVar3 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
      uVar1 = (uint)pUVar3->max_length;
      if (0 < (int)uVar1) {
        lVar6 = 4;
        do {
          pBVar4 = (__this->fields).buttons;
          if (pBVar4 == (Buttons_IconButton_array *)0x0) goto LAB_00eabd94;
          uVar5 = (int)lVar6 - 4;
          if (((uint)pBVar4->max_length <= uVar5) || (uVar1 <= uVar5)) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          if (pBVar4->m_Items[lVar6 + -4] == (Buttons_IconButton_o *)0x0) goto LAB_00eabd94;
          Buttons_IconButton__SetIconInfo
                    (pBVar4->m_Items[lVar6 + -4],
                     (Managers_IconInfo_o *)
                     (&(((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)
                        (pUVar3->m_Items + -2))->obj).klass)[lVar6],method_00);
          uVar1 = (uint)pUVar3->max_length;
          lVar6 = lVar6 + 1;
        } while ((int)lVar6 + -4 < (int)uVar1);
      }
      return;
    }
  }
LAB_00eabd94:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Managers.IconManager$$.ctor  @ VA 0xEABE78 (file offset 0xEA7E78)
// il2cpp signature: void Managers_IconManager___ctor (Managers_IconManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Managers_IconManager___ctor(Managers_IconManager_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Managers.IconManager.<>c$$.cctor  @ VA 0xEABE80 (file offset 0xEA7E80)
// il2cpp signature: void Managers_IconManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Managers_IconManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a6a9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Managers_IconManager_<>c_TypeInfo);
    bRam000000000205a6a9 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Managers_IconManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Managers_IconManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Managers.IconManager.<>c$$.ctor  @ VA 0xEABEDC (file offset 0xEA7EDC)
// il2cpp signature: void Managers_IconManager___c___ctor (Managers_IconManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Managers_IconManager_<>c___ctor(Managers_IconManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Managers.IconManager.<>c$$<OnEnable>b__2_0  @ VA 0xEABEE4 (file offset 0xEA7EE4)
// il2cpp signature: bool Managers_IconManager___c___OnEnable_b__2_0 (Managers_IconManager___c_o* __this, Managers_IconInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Managers_IconManager_<>c__<OnEnable>b__2_0
               (Managers_IconManager___c_o *__this,Managers_IconInfo_o *x,MethodInfo *method)

{
  bool bVar1;
  System_String_o *value;
  
  if (x != (Managers_IconInfo_o *)0x0) {
    value = Managers_IconInfo__get_Link(x,(MethodInfo *)x);
    bVar1 = System_String__IsNullOrEmpty(value,(MethodInfo *)0x0);
    return (bool)((bVar1 ^ 0xffU) & 1);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


