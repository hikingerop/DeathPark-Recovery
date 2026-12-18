// Ghidra 11.4.2 decompilation of IL2CPP class SuccessBoard from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SuccessBoard$$OnEnable  @ VA 0xE1AB14 (file offset 0xE16B14)
// il2cpp signature: void SuccessBoard__OnEnable (SuccessBoard_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SuccessBoard__OnEnable(SuccessBoard_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  UnityEngine_GameObject_o *pUVar3;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a025 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_All<KeyValuePair<PerkType,_int>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7758);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SuccessBoard_<>c_<OnEnable>b__13_0__);
    il2cpp_codegen_initialize_runtime_metadata(&SuccessBoard_<>c_TypeInfo);
    bRam000000000205a025 = 1;
    method = extraout_x1;
  }
  pUVar3 = (__this->fields).completeGhost;
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0d0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a0d0 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
  }
  if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
      (GeneralProgressManager_o *)0x0) {
    bVar1 = GeneralProgressManager__IsCompletedGame
                      ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),0,
                       (MethodInfo *)0x0);
    if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
      pUVar3 = (__this->fields).completeEasy;
      if (cRam000000000205a0d0 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
        cRam000000000205a0d0 = '\x01';
      }
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
          (GeneralProgressManager_o *)0x0) {
        bVar1 = GeneralProgressManager__IsCompletedGame
                          ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),1,
                           (MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).completeNormal;
          if (cRam000000000205a0d0 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
            cRam000000000205a0d0 = '\x01';
          }
          if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
              (GeneralProgressManager_o *)0x0) {
            bVar1 = GeneralProgressManager__IsCompletedGame
                              ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),2
                               ,(MethodInfo *)0x0);
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
              pUVar3 = (__this->fields).completeHard;
              if (cRam000000000205a0d0 == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                cRam000000000205a0d0 = '\x01';
              }
              if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                  (GeneralProgressManager_o *)0x0) {
                bVar1 = GeneralProgressManager__IsCompletedGame
                                  ((GeneralProgressManager_o *)
                                   **(undefined8 **)(_DAT_01eddb00 + 0xb8),3,(MethodInfo *)0x0);
                if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                  UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
                  pUVar3 = (__this->fields).completeExtreme;
                  if (cRam000000000205a0d0 == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                    cRam000000000205a0d0 = '\x01';
                  }
                  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                      (GeneralProgressManager_o *)0x0) {
                    bVar1 = GeneralProgressManager__IsCompletedGame
                                      ((GeneralProgressManager_o *)
                                       **(undefined8 **)(_DAT_01eddb00 + 0xb8),4,(MethodInfo *)0x0);
                    if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                      UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
                      pUVar3 = (__this->fields).endingDeath;
                      if (cRam000000000205a0d0 == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                        cRam000000000205a0d0 = '\x01';
                      }
                      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                          (GeneralProgressManager_o *)0x0) {
                        bVar1 = GeneralProgressManager__IsCompletedEnding
                                          ((GeneralProgressManager_o *)
                                           **(undefined8 **)(_DAT_01eddb00 + 0xb8),7,
                                           (MethodInfo *)0x0);
                        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                          UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
                          pUVar3 = (__this->fields).endingGood;
                          if (cRam000000000205a0d0 == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                            cRam000000000205a0d0 = '\x01';
                          }
                          if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                              (GeneralProgressManager_o *)0x0) {
                            bVar1 = GeneralProgressManager__IsCompletedEnding
                                              ((GeneralProgressManager_o *)
                                               **(undefined8 **)(_DAT_01eddb00 + 0xb8),5,
                                               (MethodInfo *)0x0);
                            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                              UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
                              pUVar3 = (__this->fields).endingBad;
                              if (cRam000000000205a0d0 == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                                cRam000000000205a0d0 = '\x01';
                              }
                              if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if ((GeneralProgressManager_o *)
                                  **(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                                  (GeneralProgressManager_o *)0x0) {
                                bVar1 = GeneralProgressManager__IsCompletedEnding
                                                  ((GeneralProgressManager_o *)
                                                   **(undefined8 **)(_DAT_01eddb00 + 0xb8),6,
                                                   (MethodInfo *)0x0);
                                if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                  UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
                                  pUVar3 = (__this->fields).endingHide1;
                                  if (cRam000000000205a0d0 == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                                    cRam000000000205a0d0 = '\x01';
                                  }
                                  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  if ((GeneralProgressManager_o *)
                                      **(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                                      (GeneralProgressManager_o *)0x0) {
                                    bVar1 = GeneralProgressManager__IsCompletedEnding
                                                      ((GeneralProgressManager_o *)
                                                       **(undefined8 **)(_DAT_01eddb00 + 0xb8),8,
                                                       (MethodInfo *)0x0);
                                    if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                      UnityEngine_GameObject__SetActive
                                                (pUVar3,bVar1,(MethodInfo *)0x0);
                                      pUVar3 = (__this->fields).endingHide2;
                                      if (cRam000000000205a0d0 == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                                        cRam000000000205a0d0 = '\x01';
                                      }
                                      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      if ((GeneralProgressManager_o *)
                                          **(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                                          (GeneralProgressManager_o *)0x0) {
                                        bVar1 = GeneralProgressManager__IsCompletedEnding
                                                          ((GeneralProgressManager_o *)
                                                           **(undefined8 **)(_DAT_01eddb00 + 0xb8),9
                                                           ,(MethodInfo *)0x0);
                                        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                          UnityEngine_GameObject__SetActive
                                                    (pUVar3,bVar1,(MethodInfo *)0x0);
                                          pUVar3 = (__this->fields).collectAllHiding;
                                          if (cRam000000000205a0d0 == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01eddb00);
                                            cRam000000000205a0d0 = '\x01';
                                          }
                                          if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          if ((GeneralProgressManager_o *)
                                              **(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                                              (GeneralProgressManager_o *)0x0) {
                                            bVar1 = GeneralProgressManager__get_AllJacks
                                                              ((GeneralProgressManager_o *)
                                                               **(undefined8 **)
                                                                 (_DAT_01eddb00 + 0xb8),
                                                               (MethodInfo *)0x0);
                                            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                              UnityEngine_GameObject__SetActive
                                                        (pUVar3,bVar1,(MethodInfo *)0x0);
                                              pUVar3 = (__this->fields).stunClown10;
                                              if (cRam000000000205a0d0 == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01eddb00);
                                                cRam000000000205a0d0 = '\x01';
                                              }
                                              if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              if ((**(long **)(_DAT_01eddb00 + 0xb8) != 0) &&
                                                 (pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
                                                UnityEngine_GameObject__SetActive
                                                          (pUVar3,9 < *(int *)(**(long **)(
                                                  _DAT_01eddb00 + 0xb8) + 0x40),(MethodInfo *)0x0);
                                                if (cRam000000000205a0d0 == '\0') {
                                                  il2cpp_codegen_initialize_runtime_metadata
                                                            (&DAT_01eddb00);
                                                  cRam000000000205a0d0 = '\x01';
                                                }
                                                if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                                                  il2cpp_codegen_runtime_class_init();
                                                }
                                                if ((**(long **)(_DAT_01eddb00 + 0xb8) != 0) &&
                                                   (__this_00 = *(
                                                  System_Collections_Generic_Dictionary_TKey__TValue__o
                                                  **)(**(long **)(_DAT_01eddb00 + 0xb8) + 0x30),
                                                  __this_00 !=
                                                  (
                                                  System_Collections_Generic_Dictionary_TKey__TValue__o
                                                  *)0x0)) {
                                                  pUVar3 = (__this->fields).allPerks;
                                                  iVar2 = 
                                                  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                                                            (__this_00,
                                                                                                                          
                                                  _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Count__
                                                  );
                                                  if (iVar2 == 4) {
                                                    if (*(int *)(_SuccessBoard_<>c_TypeInfo + 0xe4)
                                                        == 0) {
                                                      il2cpp_codegen_runtime_class_init();
                                                    }
                                                    predicate = *(System_Func_TSource__bool__o **)
                                                                 (*(long *)(
                                                  _SuccessBoard_<>c_TypeInfo + 0xb8) + 8);
                                                  if (predicate ==
                                                      (System_Func_TSource__bool__o *)0x0) {
                                                    if (*(int *)(_SuccessBoard_<>c_TypeInfo + 0xe4)
                                                        == 0) {
                                                      il2cpp_codegen_runtime_class_init();
                                                    }
                                                    predicate = (System_Func_TSource__bool__o *)
                                                                il2cpp_codegen_object_new
                                                                          (_DAT_01ed7758);
                                                                                                        
                                                  System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  *(System_Func_TSource__bool__o **)
                                                   (*(long *)(_SuccessBoard_<>c_TypeInfo + 0xb8) + 8
                                                   ) = predicate;
                                                  }
                                                  bVar1 = 
                                                  System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                                                            ((
                                                  System_Collections_Generic_IEnumerable_TSource__o
                                                  *)__this_00,predicate,
                                                  _Method_System_Linq_Enumerable_All<KeyValuePair<PerkType,_int>>__
                                                  );
                                                  }
                                                  else {
                                                    bVar1 = false;
                                                  }
                                                  if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                                                    UnityEngine_GameObject__SetActive
                                                              (pUVar3,bVar1,(MethodInfo *)0x0);
                                                    return;
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SuccessBoard$$.ctor  @ VA 0xE1B134 (file offset 0xE17134)
// il2cpp signature: void SuccessBoard___ctor (SuccessBoard_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SuccessBoard___ctor(SuccessBoard_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SuccessBoard.<>c$$.cctor  @ VA 0xE1B13C (file offset 0xE1713C)
// il2cpp signature: void SuccessBoard___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SuccessBoard_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a026 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SuccessBoard_<>c_TypeInfo);
    bRam000000000205a026 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_SuccessBoard_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_SuccessBoard_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== SuccessBoard.<>c$$.ctor  @ VA 0xE1B198 (file offset 0xE17198)
// il2cpp signature: void SuccessBoard___c___ctor (SuccessBoard___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SuccessBoard_<>c___ctor(SuccessBoard___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SuccessBoard.<>c$$<OnEnable>b__13_0  @ VA 0xE1B1A0 (file offset 0xE171A0)
// il2cpp signature: bool SuccessBoard___c___OnEnable_b__13_0 (SuccessBoard___c_o* __this, System_Collections_Generic_KeyValuePair_PerkType__int__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SuccessBoard_<>c__<OnEnable>b__13_0
               (SuccessBoard___c_o *__this,
               System_Collections_Generic_KeyValuePair_PerkType__int__o x,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_Collections_Generic_KeyValuePair_PerkType__int__Fields SStack_28;
  int iStack_14;
  
  SStack_28 = x.fields;
  if ((bRam000000000205a027 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__);
    bRam000000000205a027 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<PerkType,_int>_get_Value__ +
                   0x20);
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&SStack_28,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&iStack_14,uVar5,uVar1);
  return iStack_14 == 3;
}


