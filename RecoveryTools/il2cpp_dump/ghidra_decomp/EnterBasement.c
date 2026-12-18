// Ghidra 11.4.2 decompilation of IL2CPP class EnterBasement from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnterBasement$$Start  @ VA 0xE428C4 (file offset 0xE3E8C4)
// il2cpp signature: void EnterBasement__Start (EnterBasement_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement__Start(EnterBasement_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar2;
  EnterBasement_o *__this_00;
  MethodInfo *in_x3;
  undefined8 *puVar3;
  
  if ((bRam000000000205a238 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3c0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentsInChildren<SphereCollider>__);
    bRam000000000205a238 = 1;
  }
  if ((__this->fields).isAutomat != false) {
    return;
  }
  pUVar1 = (__this->fields).pointsFirstFloor;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    pUVar2 = UnityEngine_GameObject__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                       (pUVar1,
                        _Method_UnityEngine_GameObject_GetComponentsInChildren<SphereCollider>__);
    pUVar1 = (__this->fields).pointsBasement;
    **(undefined8 **)(_DAT_01edd3c0 + 0xb8) = pUVar2;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      pUVar2 = UnityEngine_GameObject__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                         (pUVar1,
                          _Method_UnityEngine_GameObject_GetComponentsInChildren<SphereCollider>__);
      puVar3 = *(undefined8 **)(_DAT_01edd3c0 + 0xb8);
      puVar3[1] = pUVar2;
      EnterBasement__SetActiveForChildren
                ((EnterBasement_o *)pUVar2,(UnityEngine_SphereCollider_array *)*puVar3,true,in_x3);
      EnterBasement__SetActiveForChildren
                (__this_00,
                 *(UnityEngine_SphereCollider_array **)(*(long *)(_DAT_01edd3c0 + 0xb8) + 8),false,
                 in_x3);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBasement$$SetActiveForChildren  @ VA 0xE42988 (file offset 0xE3E988)
// il2cpp signature: void EnterBasement__SetActiveForChildren (EnterBasement_o* __this, UnityEngine_SphereCollider_array* sphereColliders, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement__SetActiveForChildren
               (EnterBasement_o *__this,UnityEngine_SphereCollider_array *sphereColliders,
               bool isActive,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_GameObject_o *__this_01;
  long lVar3;
  
  if ((bRam000000000205a23b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<SphereCollider>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c70);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EnterBasement_<>c__DisplayClass9_0_<SetActiveForChildren>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&EnterBasement_<>c__DisplayClass9_0_TypeInfo);
    bRam000000000205a23b = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_EnterBasement_<>c__DisplayClass9_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    *(bool *)&__this_00[1].klass = isActive;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c70);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)sphereColliders,
                       predicate,_Method_System_Linq_Enumerable_All<SphereCollider>__);
    if (!bVar2) {
      if (sphereColliders == (UnityEngine_SphereCollider_array *)0x0) goto LAB_00e42ab0;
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
             __this_01 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e42ab0;
          UnityEngine_GameObject__SetActive
                    (__this_01,*(bool *)&__this_00[1].klass,(MethodInfo *)0x0);
          uVar1 = (uint)sphereColliders->max_length;
          lVar3 = lVar3 + 1;
        } while ((int)lVar3 < (int)uVar1);
      }
    }
    return;
  }
LAB_00e42ab0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBasement$$OnTriggerEnter  @ VA 0xE42AB8 (file offset 0xE3EAB8)
// il2cpp signature: void EnterBasement__OnTriggerEnter (EnterBasement_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement__OnTriggerEnter
               (EnterBasement_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  System_String_o *a;
  System_Collections_IEnumerator_o *routine;
  undefined8 *puVar3;
  MethodInfo *method_00;
  EnemySettings_o *pEVar4;
  StateMachine_Enemy__o *__this_00;
  Enemy_o *__this_01;
  
  if ((bRam000000000205a239 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_get_CurrentState__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a239 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[4].monitor == (void *)0x0)) goto LAB_00e42c50;
  __this_01 = *(Enemy_o **)((long)pIVar2[4].monitor + 0x18);
  (__this->fields)._isChange = false;
  if (other == (UnityEngine_Collider_o *)0x0) goto LAB_00e42c50;
  a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
  bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
  if (bVar1) {
    routine = EnterBasement__PlayerEnterInBasement(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
LAB_00e42bbc:
    if ((__this->fields)._isChange == false) {
      return;
    }
    if (__this_01 == (Enemy_o *)0x0) goto LAB_00e42c50;
  }
  else {
    bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
    if (!bVar1) goto LAB_00e42bbc;
    if ((__this_01 == (Enemy_o *)0x0) ||
       (pEVar4 = (__this_01->fields)._Settings_k__BackingField, pEVar4 == (EnemySettings_o *)0x0))
    goto LAB_00e42c50;
    if ((pEVar4->fields)._SettingsType_k__BackingField == 3) goto LAB_00e42bbc;
    pEVar4 = EnemySettings__GetSettings(3,(MethodInfo *)0x0);
    Enemy__SetSettings(__this_01,pEVar4,(MethodInfo *)0x0);
    (__this->fields)._isChange = true;
  }
  __this_00 = (__this_01->fields)._StateMachine_k__BackingField;
  if (__this_00 != (StateMachine_Enemy__o *)0x0) {
    puVar3 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this_00,
                        *(undefined8 *)
                         (**(long **)(*(long *)(_Method_StateMachine<Enemy>_get_CurrentState__ +
                                               0x20) + 0xc0) + 0x80));
    StateMachine<__Il2CppFullySharedGenericType>__ChangeState
              ((StateMachine_T__o *)__this_00,(State_T__o *)*puVar3,
               _Method_StateMachine<Enemy>_ChangeState__);
    return;
  }
LAB_00e42c50:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBasement$$PlayerEnterInBasement  @ VA 0xE42C54 (file offset 0xE3EC54)
// il2cpp signature: System_Collections_IEnumerator_o* EnterBasement__PlayerEnterInBasement (EnterBasement_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EnterBasement__PlayerEnterInBasement(EnterBasement_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a23a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EnterBasement_<PlayerEnterInBasement>d__8_TypeInfo);
    bRam000000000205a23a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_EnterBasement_<PlayerEnterInBasement>d__8_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$.ctor  @ VA 0xE42CB4 (file offset 0xE3ECB4)
// il2cpp signature: void EnterBasement__PlayerEnterInBasement_d__8___ctor (EnterBasement__PlayerEnterInBasement_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement_<PlayerEnterInBasement>d__8___ctor
               (EnterBasement__PlayerEnterInBasement_d__8_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== EnterBasement.<>c__DisplayClass9_0$$.ctor  @ VA 0xE42CDC (file offset 0xE3ECDC)
// il2cpp signature: void EnterBasement___c__DisplayClass9_0___ctor (EnterBasement___c__DisplayClass9_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement_<>c__DisplayClass9_0___ctor
               (EnterBasement___c__DisplayClass9_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnterBasement$$.ctor  @ VA 0xE42CE4 (file offset 0xE3ECE4)
// il2cpp signature: void EnterBasement___ctor (EnterBasement_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement___ctor(EnterBasement_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnterBasement.<>c__DisplayClass9_0$$<SetActiveForChildren>b__0  @ VA 0xE42CEC (file offset 0xE3ECEC)
// il2cpp signature: bool EnterBasement___c__DisplayClass9_0___SetActiveForChildren_b__0 (EnterBasement___c__DisplayClass9_0_o* __this, UnityEngine_SphereCollider_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnterBasement_<>c__DisplayClass9_0__<SetActiveForChildren>b__0
               (EnterBasement___c__DisplayClass9_0_o *__this,UnityEngine_SphereCollider_o *x,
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



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$System.IDisposable.Dispose  @ VA 0xE42D2C (file offset 0xE3ED2C)
// il2cpp signature: void EnterBasement__PlayerEnterInBasement_d__8__System_IDisposable_Dispose (EnterBasement__PlayerEnterInBasement_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement_<PlayerEnterInBasement>d__8__System_IDisposable_Dispose
               (EnterBasement__PlayerEnterInBasement_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$MoveNext  @ VA 0xE42D30 (file offset 0xE3ED30)
// il2cpp signature: bool EnterBasement__PlayerEnterInBasement_d__8__MoveNext (EnterBasement__PlayerEnterInBasement_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnterBasement_<PlayerEnterInBasement>d__8__MoveNext
               (EnterBasement__PlayerEnterInBasement_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  EnterBasement_o *__this_01;
  EnterBasement_o *__this_02;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *__this_03;
  MethodInfo *extraout_x1;
  MethodInfo *in_x3;
  EnemySettings_o *pEVar4;
  Enemy_o *__this_04;
  EnterBasement_o *pEVar5;
  
  if ((bRam000000000205a23c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd3c0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2390);
    bRam000000000205a23c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pEVar5 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (pEVar5 == (EnterBasement_o *)0x0) goto LAB_00e42ee8;
    if ((pEVar5->fields).isAutomat != false) {
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
      UnityEngine_WaitForSeconds___ctor(__this_00,2.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
  __this_01 = (EnterBasement_o *)
              Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((__this_01 != (EnterBasement_o *)0x0) && (__this_01[1].monitor != (void *)0x0)) &&
     (pEVar5 != (EnterBasement_o *)0x0)) {
    __this_04 = *(Enemy_o **)((long)__this_01[1].monitor + 0x18);
    EnterBasement__SetActiveForChildren
              (__this_01,(UnityEngine_SphereCollider_array *)**(undefined8 **)(_DAT_01edd3c0 + 0xb8)
               ,false,in_x3);
    EnterBasement__SetActiveForChildren
              (__this_02,*(UnityEngine_SphereCollider_array **)(*(long *)(_DAT_01edd3c0 + 0xb8) + 8)
               ,true,in_x3);
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) &&
       ((MusicManager_o *)pIVar3[6].monitor != (MusicManager_o *)0x0)) {
      MusicManager__PlayNextTrack
                ((MusicManager_o *)pIVar3[6].monitor,_StringLiteral_2390,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar2 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)__this_04,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar2) {
        if ((__this_04 == (Enemy_o *)0x0) ||
           (__this_03 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)__this_04,(MethodInfo *)0x0),
           __this_03 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e42ee8;
        bVar2 = UnityEngine_GameObject__get_activeSelf(__this_03,(MethodInfo *)0x0);
        if (bVar2) {
          pEVar4 = (__this_04->fields)._Settings_k__BackingField;
          if (pEVar4 == (EnemySettings_o *)0x0) goto LAB_00e42ee8;
          if ((pEVar4->fields)._SettingsType_k__BackingField != 3) {
            Enemy__SetSpeed(__this_04,6.0,(MethodInfo *)0x0);
          }
        }
      }
      return false;
    }
  }
LAB_00e42ee8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE42EEC (file offset 0xE3EEEC)
// il2cpp signature: Il2CppObject* EnterBasement__PlayerEnterInBasement_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (EnterBasement__PlayerEnterInBasement_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnterBasement_<PlayerEnterInBasement>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (EnterBasement__PlayerEnterInBasement_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE42EF4 (file offset 0xE3EEF4)
// il2cpp signature: void EnterBasement__PlayerEnterInBasement_d__8__System_Collections_IEnumerator_Reset (EnterBasement__PlayerEnterInBasement_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnterBasement_<PlayerEnterInBasement>d__8__System_Collections_IEnumerator_Reset
               (EnterBasement__PlayerEnterInBasement_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_EnterBasement_<PlayerEnterInBasement>d__8_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EnterBasement.<PlayerEnterInBasement>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE42F2C (file offset 0xE3EF2C)
// il2cpp signature: Il2CppObject* EnterBasement__PlayerEnterInBasement_d__8__System_Collections_IEnumerator_get_Current (EnterBasement__PlayerEnterInBasement_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnterBasement_<PlayerEnterInBasement>d__8__System_Collections_IEnumerator_get_Current
          (EnterBasement__PlayerEnterInBasement_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


