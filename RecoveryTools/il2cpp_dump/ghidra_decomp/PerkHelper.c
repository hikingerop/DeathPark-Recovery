// Ghidra 11.4.2 decompilation of IL2CPP class PerkHelper from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PerkHelper$$GetSpeedСoeff  @ VA 0xE484EC (file offset 0xE444EC)
// il2cpp signature: float PerkHelper__GetSpeed_oeff (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float PerkHelper__GetSpeedСoeff(MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  long lVar3;
  float fVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a277 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a277 = 1;
  }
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    fVar4 = 1.0;
    if (*(long *)(lVar3 + 0x28) != 0) {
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
      if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
          (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
         (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
         pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) goto LAB_00e486c8;
      auStack_2c._0_4_ = 4;
      key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
      key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
      bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                        (pSVar2,key,in_x3);
      fVar4 = 1.0;
      if (bVar1) {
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
        if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
            (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
           (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
           pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0))
        goto LAB_00e486c8;
        auStack_2c._8_4_ = 4;
        key_00.monitor = auStack_2c + 4;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_2c + 8);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  (pSVar2,key_00,
                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
        if (auStack_2c._4_4_ - 1 < 3) {
          fVar4 = *(float *)(&UNK_0062dcf4 + (ulong)(auStack_2c._4_4_ - 1) * 4);
        }
      }
    }
    return fVar4;
  }
LAB_00e486c8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PerkHelper$$GetMagnetRadius  @ VA 0xE486CC (file offset 0xE446CC)
// il2cpp signature: int32_t PerkHelper__GetMagnetRadius (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t PerkHelper__GetMagnetRadius(MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  long lVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_24 [4];
  int iStack_18;
  undefined4 uStack_14;
  
  if ((bRam000000000205a278 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a278 = 1;
  }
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    if (*(long *)(lVar3 + 0x28) != 0) {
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
      if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
          (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
         (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
         pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) goto LAB_00e4889c;
      auStack_24 = (undefined1  [4])0x3;
      key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
      key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_24;
      bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                        (pSVar2,key,in_x3);
      if (bVar1) {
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
        if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
            (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
           (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
           pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0))
        goto LAB_00e4889c;
        uStack_14 = 3;
        key_00.monitor = &stack0xffffffffffffffe8;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffffec;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  (pSVar2,key_00,
                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
        if (iStack_18 - 1U < 3) {
          return (iStack_18 - 1U) * 2 + 3;
        }
      }
    }
    return 0;
  }
LAB_00e4889c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PerkHelper$$GetGlassesСoeff  @ VA 0xE488A0 (file offset 0xE448A0)
// il2cpp signature: float PerkHelper__GetGlasses_oeff (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float PerkHelper__GetGlassesСoeff(MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  long lVar3;
  float fVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a279 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a279 = 1;
  }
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    fVar4 = 1.0;
    if (*(long *)(lVar3 + 0x28) != 0) {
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
      if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
          (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
         (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
         pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) goto LAB_00e48a7c;
      auStack_2c._0_4_ = 1;
      key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
      key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
      bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                        (pSVar2,key,in_x3);
      fVar4 = 1.0;
      if (bVar1) {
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
        if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
            (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
           (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
           pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0))
        goto LAB_00e48a7c;
        auStack_2c._8_4_ = 1;
        key_00.monitor = auStack_2c + 4;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_2c + 8);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  (pSVar2,key_00,
                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
        if (auStack_2c._4_4_ - 1 < 3) {
          fVar4 = *(float *)(&UNK_0062dd00 + (ulong)(auStack_2c._4_4_ - 1) * 4);
        }
      }
    }
    return fVar4;
  }
LAB_00e48a7c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PerkHelper$$GetHeadphonesСoeff  @ VA 0xE48A80 (file offset 0xE44A80)
// il2cpp signature: float PerkHelper__GetHeadphones_oeff (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float PerkHelper__GetHeadphonesСoeff(MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
  MethodInfo_FC8ACC *in_x3;
  long lVar3;
  float fVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a27a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a27a = 1;
  }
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
    fVar4 = 1.0;
    if (*(long *)(lVar3 + 0x28) != 0) {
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
      if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
          (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
         (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
         pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) goto LAB_00e48c5c;
      auStack_2c._0_4_ = 2;
      key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
      key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
      bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                        (pSVar2,key,in_x3);
      fVar4 = 1.0;
      if (bVar1) {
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
        if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
            (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) ||
           (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar3 + 0x28),
           pSVar2 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0))
        goto LAB_00e48c5c;
        auStack_2c._8_4_ = 2;
        key_00.monitor = auStack_2c + 4;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_2c + 8);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  (pSVar2,key_00,
                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
        if (auStack_2c._4_4_ - 1 < 3) {
          fVar4 = *(float *)(&UNK_0062dd0c + (ulong)(auStack_2c._4_4_ - 1) * 4);
        }
      }
    }
    return fVar4;
  }
LAB_00e48c5c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


