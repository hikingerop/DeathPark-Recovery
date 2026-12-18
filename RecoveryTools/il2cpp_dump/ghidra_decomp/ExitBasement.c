// Ghidra 11.4.2 decompilation of IL2CPP class ExitBasement from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ExitBasement$$OnTriggerEnter  @ VA 0xE42F34 (file offset 0xE3EF34)
// il2cpp signature: void ExitBasement__OnTriggerEnter (ExitBasement_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExitBasement__OnTriggerEnter
               (ExitBasement_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  System_String_o *a;
  ExitBasement_o *__this_00;
  undefined8 *puVar3;
  MethodInfo *in_x3;
  EnemySettings_o *pEVar4;
  StateMachine_Enemy__o *__this_01;
  Enemy_o *__this_02;
  
  if ((bRam000000000205a23d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3c0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_get_CurrentState__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2552);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a23d = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[4].monitor == (void *)0x0)) goto LAB_00e4314c;
  __this_02 = *(Enemy_o **)((long)pIVar2[4].monitor + 0x18);
  (__this->fields)._isChange = false;
  if (other == (UnityEngine_Collider_o *)0x0) goto LAB_00e4314c;
  a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
  bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
  if (bVar1) {
    ExitBasement__SetActiveForChildren
              ((ExitBasement_o *)(ulong)bVar1,
               (UnityEngine_SphereCollider_array *)**(undefined8 **)(_DAT_01edd3c0 + 0xb8),true,
               in_x3);
    ExitBasement__SetActiveForChildren
              (__this_00,*(UnityEngine_SphereCollider_array **)(*(long *)(_DAT_01edd3c0 + 0xb8) + 8)
               ,false,in_x3);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((((pIVar2 == (Il2CppObject *)0x0) ||
         ((MusicManager_o *)pIVar2[6].monitor == (MusicManager_o *)0x0)) ||
        (MusicManager__PlayNextTrack
                   ((MusicManager_o *)pIVar2[6].monitor,_StringLiteral_2552,(MethodInfo *)0x0),
        __this_02 == (Enemy_o *)0x0)) ||
       (pEVar4 = (__this_02->fields)._Settings_k__BackingField, pEVar4 == (EnemySettings_o *)0x0))
    goto LAB_00e4314c;
    if ((pEVar4->fields)._SettingsType_k__BackingField != 2) {
      Enemy__SetSpeed(__this_02,6.0,(MethodInfo *)0x0);
    }
LAB_00e430b8:
    if ((__this->fields)._isChange == false) {
      return;
    }
    if (__this_02 == (Enemy_o *)0x0) goto LAB_00e4314c;
  }
  else {
    bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
    if (!bVar1) goto LAB_00e430b8;
    if ((__this_02 == (Enemy_o *)0x0) ||
       (pEVar4 = (__this_02->fields)._Settings_k__BackingField, pEVar4 == (EnemySettings_o *)0x0))
    goto LAB_00e4314c;
    if ((pEVar4->fields)._SettingsType_k__BackingField == 2) goto LAB_00e430b8;
    pEVar4 = EnemySettings__GetSettings(2,(MethodInfo *)0x0);
    Enemy__SetSettings(__this_02,pEVar4,(MethodInfo *)0x0);
    (__this->fields)._isChange = true;
  }
  __this_01 = (__this_02->fields)._StateMachine_k__BackingField;
  if (__this_01 != (StateMachine_Enemy__o *)0x0) {
    puVar3 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this_01,
                        *(undefined8 *)
                         (**(long **)(*(long *)(_Method_StateMachine<Enemy>_get_CurrentState__ +
                                               0x20) + 0xc0) + 0x80));
    StateMachine<__Il2CppFullySharedGenericType>__ChangeState
              ((StateMachine_T__o *)__this_01,(State_T__o *)*puVar3,
               _Method_StateMachine<Enemy>_ChangeState__);
    return;
  }
LAB_00e4314c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExitBasement$$SetActiveForChildren  @ VA 0xE43150 (file offset 0xE3F150)
// il2cpp signature: void ExitBasement__SetActiveForChildren (ExitBasement_o* __this, UnityEngine_SphereCollider_array* sphereColliders, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExitBasement__SetActiveForChildren
               (ExitBasement_o *__this,UnityEngine_SphereCollider_array *sphereColliders,
               bool isActive,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_GameObject_o *__this_01;
  long lVar3;
  
  if ((bRam000000000205a23e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<SphereCollider>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c70);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ExitBasement_<>c__DisplayClass2_0_<SetActiveForChildren>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&ExitBasement_<>c__DisplayClass2_0_TypeInfo);
    bRam000000000205a23e = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_ExitBasement_<>c__DisplayClass2_0_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    *(bool *)&__this_00[1].klass = isActive;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c70);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)sphereColliders,
                       predicate,_Method_System_Linq_Enumerable_All<SphereCollider>__);
    if (!bVar2) {
      if (sphereColliders == (UnityEngine_SphereCollider_array *)0x0) goto LAB_00e43278;
      uVar1 = (uint)sphereColliders->max_length;
      if (0 < (int)uVar1) {
        lVar3 = 0;
        do {
          if (uVar1 <= (uint)lVar3) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          if (((UnityEngine_Component_o *)sphereColliders->m_Items[lVar3] ==
               (UnityEngine_Component_o *)0x0) ||
             (__this_01 = UnityEngine_Component__get_gameObject
                                    ((UnityEngine_Component_o *)sphereColliders->m_Items[lVar3],
                                     (MethodInfo *)0x0),
             __this_01 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e43278;
          UnityEngine_GameObject__SetActive
                    (__this_01,*(bool *)&__this_00[1].klass,(MethodInfo *)0x0);
          uVar1 = (uint)sphereColliders->max_length;
          lVar3 = lVar3 + 1;
        } while ((int)lVar3 < (int)uVar1);
      }
    }
    return;
  }
LAB_00e43278:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExitBasement.<>c__DisplayClass2_0$$.ctor  @ VA 0xE43280 (file offset 0xE3F280)
// il2cpp signature: void ExitBasement___c__DisplayClass2_0___ctor (ExitBasement___c__DisplayClass2_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExitBasement_<>c__DisplayClass2_0___ctor
               (ExitBasement___c__DisplayClass2_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ExitBasement$$.ctor  @ VA 0xE43288 (file offset 0xE3F288)
// il2cpp signature: void ExitBasement___ctor (ExitBasement_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExitBasement___ctor(ExitBasement_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ExitBasement.<>c__DisplayClass2_0$$<SetActiveForChildren>b__0  @ VA 0xE43290 (file offset 0xE3F290)
// il2cpp signature: bool ExitBasement___c__DisplayClass2_0___SetActiveForChildren_b__0 (ExitBasement___c__DisplayClass2_0_o* __this, UnityEngine_SphereCollider_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ExitBasement_<>c__DisplayClass2_0__<SetActiveForChildren>b__0
               (ExitBasement___c__DisplayClass2_0_o *__this,UnityEngine_SphereCollider_o *x,
               MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  
  if ((x != (UnityEngine_SphereCollider_o *)0x0) &&
     (__this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)x,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
    return (__this->fields).isActive == bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


