// Ghidra 11.4.2 decompilation of IL2CPP class EnemyPerks from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyPerks$$Start  @ VA 0xE20140 (file offset 0xE1C140)
// il2cpp signature: void EnemyPerks__Start (EnemyPerks_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyPerks__Start(EnemyPerks_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  Il2CppClass *x;
  bool bVar3;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  Il2CppObject *__this_01;
  long lVar4;
  long lVar5;
  undefined8 uVar6;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_GameObject_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  long lVar7;
  PerkInfo_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  System_Collections_Generic_Dictionary_TKey__TValue__c *pSStack_b0;
  Il2CppType *pIStack_a8;
  Il2CppObject *pIStack_a0;
  Il2CppRGCTXData *pIStack_98;
  undefined1 auStack_90 [8];
  Il2CppType *pIStack_88;
  Il2CppObject *pIStack_80;
  Il2CppRGCTXData *pIStack_78;
  Il2CppClass *pIStack_68;
  
  if ((bRam000000000205a05f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<PerkInfo>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_get_Current__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7bc0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EnemyPerks_<>c__DisplayClass1_0_<Start>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&EnemyPerks_<>c__DisplayClass1_0_TypeInfo);
    bRam000000000205a05f = 1;
    method = extraout_x1;
  }
  pIStack_88 = (Il2CppType *)0x0;
  auStack_90 = (undefined1  [8])0x0;
  pIStack_78 = (Il2CppRGCTXData *)0x0;
  pIStack_80 = (Il2CppObject *)0x0;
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
  if (((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
      (lVar7 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar7 == 0)) ||
     (__this_00 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar7 + 0x28),
     __this_00 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
             &Method_System_Collections_Generic_Dictionary<PerkType,_int>_GetEnumerator__,__this_00,
             (MethodInfo_FC93D0 *)&pSStack_b0);
  auStack_90 = (undefined1  [8])pSStack_b0;
  pSStack_b0 = (System_Collections_Generic_Dictionary_TKey__TValue__c *)0x0;
  pIStack_88 = pIStack_a8;
  pIStack_78 = pIStack_98;
  pIStack_80 = pIStack_a0;
  pIStack_a8 = (Il2CppType *)auStack_90;
  while( true ) {
    do {
      bVar3 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                        ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                         auStack_90,
                         _Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_MoveNext__
                        );
      if (!bVar3) {
        System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
                  ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)auStack_90,
                   _Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_Dispose__
                  );
        return;
      }
      __this_01 = (Il2CppObject *)
                  il2cpp_codegen_object_new(_EnemyPerks_<>c__DisplayClass1_0_TypeInfo);
      System_Object___ctor(__this_01,(MethodInfo *)0x0);
      lVar7 = _Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_get_Current__;
      lVar4 = *(long *)(
                       _Method_System_Collections_Generic_Dictionary_Enumerator<PerkType,_int>_get_Current__
                       + 0x20);
      uVar2 = *(ushort *)(lVar4 + 0x135);
      lVar5 = lVar4;
      if ((uVar2 & 1) == 0) {
        lVar5 = func_0x00d58bd8();
        lVar4 = *(long *)(lVar7 + 0x20);
        uVar2 = *(ushort *)(lVar4 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar4 = func_0x00d58bd8();
      }
      uVar6 = il2cpp_codegen_get_instance_field_address
                        (auStack_90,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x60)
      ;
      func_0x01d1c5e0(&pIStack_68,uVar6,uVar1);
      uVar6 = _DAT_01ed7bc0;
      if (__this_01 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      __this_01[1].klass = pIStack_68;
      source = (__this->fields).perks;
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar6);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      UVar8 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                         (MethodInfo_F1B3C8 *)&pIStack_68);
      x = pIStack_68;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar8.monitor);
      }
      bVar3 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    } while (!bVar3);
    if (x == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_02 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)x,(MethodInfo *)0x0);
    if (__this_02 == (UnityEngine_GameObject_o *)0x0) break;
    UnityEngine_GameObject__SetActive(__this_02,true,(MethodInfo *)0x0);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyPerks.<>c__DisplayClass1_0$$.ctor  @ VA 0xE20498 (file offset 0xE1C498)
// il2cpp signature: void EnemyPerks___c__DisplayClass1_0___ctor (EnemyPerks___c__DisplayClass1_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyPerks_<>c__DisplayClass1_0___ctor
               (EnemyPerks___c__DisplayClass1_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnemyPerks$$.ctor  @ VA 0xE204A0 (file offset 0xE1C4A0)
// il2cpp signature: void EnemyPerks___ctor (EnemyPerks_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyPerks___ctor(EnemyPerks_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnemyPerks.<>c__DisplayClass1_0$$<Start>b__0  @ VA 0xE204A8 (file offset 0xE1C4A8)
// il2cpp signature: bool EnemyPerks___c__DisplayClass1_0___Start_b__0 (EnemyPerks___c__DisplayClass1_0_o* __this, PerkInfo_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyPerks_<>c__DisplayClass1_0__<Start>b__0
               (EnemyPerks___c__DisplayClass1_0_o *__this,PerkInfo_o *x,MethodInfo *method)

{
  int iVar1;
  undefined4 uVar2;
  ushort uVar3;
  long lVar4;
  long lVar5;
  undefined8 uVar6;
  long lVar7;
  int iStack_24;
  
  if ((bRam000000000205a060 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__);
    bRam000000000205a060 = 1;
  }
  lVar4 = _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__;
  if (x == (PerkInfo_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  iVar1 = (x->fields).perkType;
  lVar7 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Key__ + 0x20)
  ;
  uVar3 = *(ushort *)(lVar7 + 0x135);
  lVar5 = lVar7;
  if ((uVar3 & 1) == 0) {
    lVar7 = func_0x00d58bd8(lVar7);
    uVar3 = *(ushort *)(*(long *)(lVar4 + 0x20) + 0x135);
    lVar5 = *(long *)(lVar4 + 0x20);
  }
  uVar2 = *(undefined4 *)(**(long **)(lVar7 + 0xc0) + 0xfc);
  if ((uVar3 & 1) == 0) {
    lVar5 = func_0x00d58bd8(lVar5);
  }
  uVar6 = il2cpp_codegen_get_instance_field_address
                    (&__this->fields,*(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80))
  ;
  func_0x01d1c5e0(&iStack_24,uVar6,uVar2);
  return iVar1 == iStack_24;
}


