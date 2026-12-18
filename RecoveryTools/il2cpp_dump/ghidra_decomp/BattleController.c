// Ghidra 11.4.2 decompilation of IL2CPP class BattleController from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BattleController$$StartBattle  @ VA 0xE13548 (file offset 0xE0F548)
// il2cpp signature: void BattleController__StartBattle (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__StartBattle(BattleController_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_array *source;
  System_Linq_IOrderedEnumerable_TSource__o *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  long lVar2;
  System_Func_TSource__TKey__o *keySelector;
  
  if ((bRam0000000002059fe1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_OrderBy<GameObject,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BattleController_<>c_<StartBattle>b__15_0__);
    il2cpp_codegen_initialize_runtime_metadata(&BattleController_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7327);
    bRam0000000002059fe1 = 1;
  }
  UnityEngine_Time__set_fixedDeltaTime(0.01,(MethodInfo *)0x0);
  source = UnityEngine_GameObject__FindGameObjectsWithTag(_StringLiteral_7327,(MethodInfo *)0x0);
  if (*(int *)(_BattleController_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_BattleController_<>c_TypeInfo);
  }
  keySelector = *(System_Func_TSource__TKey__o **)
                 (*(long *)(_BattleController_<>c_TypeInfo + 0xb8) + 8);
  if (keySelector == (System_Func_TSource__TKey__o *)0x0) {
    if (*(int *)(_BattleController_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_BattleController_<>c_TypeInfo);
    }
    keySelector = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(_DAT_01ed7a00);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__TKey__o **)(*(long *)(_BattleController_<>c_TypeInfo + 0xb8) + 8) =
         keySelector;
  }
  source_00 = System_Linq_Enumerable__OrderBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)source,keySelector,
                         _Method_System_Linq_Enumerable_OrderBy<GameObject,_string>__);
  pUVar1 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                      _Method_System_Linq_Enumerable_ToArray<GameObject>__);
  if (__this != (BattleController_o *)0x0) {
    (__this->fields)._patrolPoints = (UnityEngine_GameObject_array *)pUVar1;
    routine = BattleController__StartDarkBattle(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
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
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      *(int32_t *)(lVar2 + 0x20) = (__this->fields)._tentLife;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$StartDarkBattle  @ VA 0xE13734 (file offset 0xE0F734)
// il2cpp signature: System_Collections_IEnumerator_o* BattleController__StartDarkBattle (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BattleController__StartDarkBattle(BattleController_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fe2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BattleController_<StartDarkBattle>d__16_TypeInfo);
    bRam0000000002059fe2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BattleController_<StartDarkBattle>d__16_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BattleController.<StartDarkBattle>d__16$$.ctor  @ VA 0xE13794 (file offset 0xE0F794)
// il2cpp signature: void BattleController__StartDarkBattle_d__16___ctor (BattleController__StartDarkBattle_d__16_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartDarkBattle>d__16___ctor
               (BattleController__StartDarkBattle_d__16_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BattleController$$StartHunting  @ VA 0xE137BC (file offset 0xE0F7BC)
// il2cpp signature: System_Collections_IEnumerator_o* BattleController__StartHunting (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BattleController__StartHunting(BattleController_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fe3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BattleController_<StartHunting>d__17_TypeInfo);
    bRam0000000002059fe3 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BattleController_<StartHunting>d__17_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BattleController.<StartHunting>d__17$$.ctor  @ VA 0xE1381C (file offset 0xE0F81C)
// il2cpp signature: void BattleController__StartHunting_d__17___ctor (BattleController__StartHunting_d__17_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartHunting>d__17___ctor
               (BattleController__StartHunting_d__17_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BattleController$$GetRandomPoint  @ VA 0xE13844 (file offset 0xE0F844)
// il2cpp signature: UnityEngine_GameObject_o* BattleController__GetRandomPoint (BattleController_o* __this, UnityEngine_Vector3_o playerPosition, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_o *
BattleController__GetRandomPoint
          (BattleController_o *__this,UnityEngine_Vector3_o playerPosition,MethodInfo *method)

{
  uint uVar1;
  System_Collections_Generic_List_T__o *__this_00;
  Il2CppObject *__this_01;
  UnityEngine_Transform_o *__this_02;
  System_Func_TSource__bool__o *predicate;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar2;
  MethodInfo *extraout_x1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  Il2CppClass *__this_03;
  UnityEngine_GameObject_array *pUVar4;
  uint uVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  UnityEngine_Vector3_o UVar9;
  
  if ((bRam0000000002059fe4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_BattleController_<GetRandomPoint>b__18_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToArray<BattleController_PatrolPoint>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Where<BattleController_PatrolPoint>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7e00);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<BattleController_PatrolPoint>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<BattleController_PatrolPoint>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed95b8);
    il2cpp_codegen_initialize_runtime_metadata(&BattleController_PatrolPoint_TypeInfo);
    bRam0000000002059fe4 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_T__o *)
              il2cpp_codegen_object_new(_DAT_01ed95b8,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this_00,_Method_System_Collections_Generic_List<BattleController_PatrolPoint>__ctor__
            );
  pUVar4 = (__this->fields)._patrolPoints;
  if (pUVar4 != (UnityEngine_GameObject_array *)0x0) {
    uVar1 = (uint)pUVar4->max_length;
    if (0 < (int)uVar1) {
      uVar5 = 0;
      do {
        if (uVar1 <= uVar5) goto LAB_00e13ac0;
        __this_03 = (Il2CppClass *)pUVar4->m_Items[(int)uVar5];
        __this_01 = (Il2CppObject *)
                    il2cpp_codegen_object_new(_BattleController_PatrolPoint_TypeInfo);
        System_Object___ctor(__this_01,(MethodInfo *)0x0);
        if (((__this_01 == (Il2CppObject *)0x0) ||
            (__this_01[1].klass = __this_03, __this_03 == (Il2CppClass *)0x0)) ||
           (__this_02 = UnityEngine_GameObject__get_transform
                                  ((UnityEngine_GameObject_o *)__this_03,(MethodInfo *)0x0),
           __this_02 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e13abc;
        UVar9 = UnityEngine_Transform__get_position(__this_02,(MethodInfo *)0x0);
        if (cRam000000000205a0cc == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
          cRam000000000205a0cc = '\x01';
        }
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        fVar6 = UVar9.fields.y - playerPosition.fields.y;
        fVar7 = UVar9.fields.x - playerPosition.fields.x;
        fVar8 = UVar9.fields.z - playerPosition.fields.z;
        *(float *)&__this_01[1].monitor = SQRT(fVar8 * fVar8 + fVar7 * fVar7 + fVar6 * fVar6);
        if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) goto LAB_00e13abc;
        func_0x00e271f8(__this_00,__this_01,
                        _Method_System_Collections_Generic_List<BattleController_PatrolPoint>_Add__)
        ;
        uVar1 = (uint)pUVar4->max_length;
        uVar5 = uVar5 + 1;
      } while ((int)uVar5 < (int)uVar1);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7e00);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    source = System_Linq_Enumerable__Where<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)__this_00,predicate,
                        _Method_System_Linq_Enumerable_Where<BattleController_PatrolPoint>__);
    pUVar2 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                       (source,
                        _Method_System_Linq_Enumerable_ToArray<BattleController_PatrolPoint>__);
    if (pUVar2 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
      uVar1 = UnityEngine_Random__Range(0,(int32_t)pUVar2->max_length,(MethodInfo *)0x0);
      if ((uint)pUVar2->max_length <= uVar1) {
LAB_00e13ac0:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pUVar3 = (&pUVar2->m_Items[0].klass)[(int)uVar1];
      if (pUVar3 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        return (UnityEngine_GameObject_o *)(pUVar3->_1).name;
      }
    }
  }
LAB_00e13abc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$ChangeTent  @ VA 0xE13ACC (file offset 0xE0FACC)
// il2cpp signature: void BattleController__ChangeTent (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__ChangeTent(BattleController_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  undefined8 *puVar4;
  Il2CppClass *__this_00;
  
  if ((bRam0000000002059fe5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7519);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7520);
    bRam0000000002059fe5 = 1;
  }
  pUVar2 = (__this->fields).tentBright;
  if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e13bf4;
  bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
  pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (bVar1) {
    if (pIVar3 == (Il2CppObject *)0x0) goto LAB_00e13bf4;
    __this_00 = pIVar3[5].klass;
    pUVar2 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 == (Il2CppClass *)0x0) goto LAB_00e13bf4;
    puVar4 = (undefined8 *)&StringLiteral_7519;
  }
  else {
    if (pIVar3 == (Il2CppObject *)0x0) goto LAB_00e13bf4;
    __this_00 = pIVar3[5].klass;
    pUVar2 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 == (Il2CppClass *)0x0) goto LAB_00e13bf4;
    puVar4 = (undefined8 *)&StringLiteral_7520;
  }
  AudioManager__Play((AudioManager_o *)__this_00,(System_String_o *)*puVar4,pUVar2,false,
                     (MethodInfo *)0x0);
  pUVar2 = (__this->fields).tentBright;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    UnityEngine_GameObject__SetActive(pUVar2,(bool)((bVar1 ^ 0xffU) & 1),(MethodInfo *)0x0);
    pUVar2 = (__this->fields).tentDark;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
      UnityEngine_GameObject__SetActive(pUVar2,(bool)((bVar1 ^ 0xffU) & 1),(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e13bf4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$CreateClown  @ VA 0xE13BF8 (file offset 0xE0FBF8)
// il2cpp signature: Enemy_o* BattleController__CreateClown (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Enemy_o * BattleController__CreateClown(BattleController_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Transform_o *pUVar2;
  Enemy_o *__this_01;
  BattleController_o *__this_02;
  MethodInfo *method_00;
  MethodInfo *method_01;
  EnemyManager_o *__this_03;
  UnityEngine_Vector3_o playerPosition;
  
  if ((bRam0000000002059fe6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam0000000002059fe6 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
    playerPosition =
         PlayerManager__GetPosition((PlayerManager_o *)pIVar1[3].monitor,(MethodInfo *)0x0);
    __this_00 = BattleController__GetRandomPoint(__this,playerPosition,method_00);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) && (__this_00 != (UnityEngine_GameObject_o *)0x0)) {
      __this_03 = (EnemyManager_o *)pIVar1[4].monitor;
      pUVar2 = UnityEngine_GameObject__get_transform(__this_00,(MethodInfo *)0x0);
      if (__this_03 != (EnemyManager_o *)0x0) {
        method_01 = (MethodInfo *)0x0;
        __this_01 = EnemyManager__CreateForCutscene(__this_03,pUVar2,5,(MethodInfo *)0x0);
        if ((__this_01 != (Enemy_o *)0x0) &&
           (pUVar2 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0),
           pUVar2 != (UnityEngine_Transform_o *)0x0)) {
          UnityEngine_Transform__LookAt(pUVar2,playerPosition,(MethodInfo *)0x0);
          __this_02 = (BattleController_o *)
                      UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
          BattleController__SetLightProbe
                    (__this_02,(UnityEngine_GameObject_o *)__this_02,0,method_01);
          return __this_01;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$SetLightProbe  @ VA 0xE13D00 (file offset 0xE0FD00)
// il2cpp signature: void BattleController__SetLightProbe (BattleController_o* __this, UnityEngine_GameObject_o* gameObject, int32_t lightProbe, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__SetLightProbe
               (BattleController_o *__this,UnityEngine_GameObject_o *gameObject,int32_t lightProbe,
               MethodInfo *method)

{
  undefined1 auVar1 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_Renderer_o *pUStack_28;
  
  auVar1._8_8_ = gameObject;
  auVar1._0_8_ = __this;
  if ((bRam0000000002059fe7 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__
                       );
    bRam0000000002059fe7 = 1;
  }
  if (gameObject != (UnityEngine_GameObject_o *)0x0) {
    UVar2 = UnityEngine_GameObject__GetComponentInChildren<__Il2CppFullySharedGenericType>
                      (gameObject,(MethodInfo_F2A240 *)&stack0xffffffffffffffd8);
    auVar1._8_8_ = UVar2.monitor;
    auVar1._0_8_ = pUStack_28;
    if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
      UnityEngine_Renderer__set_lightProbeUsage(pUStack_28,lightProbe,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar1._0_8_,auVar1._8_8_);
}



// ===== BattleController$$ProjectorFollowClown  @ VA 0xE13D78 (file offset 0xE0FD78)
// il2cpp signature: System_Collections_IEnumerator_o* BattleController__ProjectorFollowClown (BattleController_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BattleController__ProjectorFollowClown(BattleController_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam0000000002059fe8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&BattleController_<ProjectorFollowClown>d__23_TypeInfo);
    bRam0000000002059fe8 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BattleController_<ProjectorFollowClown>d__23_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = enemy;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BattleController.<ProjectorFollowClown>d__23$$.ctor  @ VA 0xE13DE4 (file offset 0xE0FDE4)
// il2cpp signature: void BattleController__ProjectorFollowClown_d__23___ctor (BattleController__ProjectorFollowClown_d__23_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<ProjectorFollowClown>d__23___ctor
               (BattleController__ProjectorFollowClown_d__23_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BattleController$$OnApplicationQuit  @ VA 0xE13E0C (file offset 0xE0FE0C)
// il2cpp signature: void BattleController__OnApplicationQuit (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__OnApplicationQuit(BattleController_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== BattleController$$OnEnable  @ VA 0xE13E18 (file offset 0xE0FE18)
// il2cpp signature: void BattleController__OnEnable (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__OnEnable(BattleController_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam0000000002059fe9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BattleController_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2398);
    bRam0000000002059fe9 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2398,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$OnDisable  @ VA 0xE13F88 (file offset 0xE0FF88)
// il2cpp signature: void BattleController__OnDisable (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__OnDisable(BattleController_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam0000000002059fea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BattleController_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2397);
    bRam0000000002059fea = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2397,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController$$OnTentAttack  @ VA 0xE14110 (file offset 0xE10110)
// il2cpp signature: void BattleController__OnTentAttack (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController__OnTentAttack(BattleController_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((__this->fields)._isDarkBattle != false) {
    return;
  }
  UnityEngine_MonoBehaviour__StopAllCoroutines
            ((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  routine = BattleController__StartDarkBattle(__this,method_00);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== BattleController$$.ctor  @ VA 0xE14148 (file offset 0xE10148)
// il2cpp signature: void BattleController___ctor (BattleController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController___ctor(BattleController_o *__this,MethodInfo *method)

{
  (__this->fields)._tentLife = 5;
  (__this->fields)._minDistanceToPlayer = 10.0;
  (__this->fields)._timeAttackInLight = 30.0;
  (__this->fields)._timeWaitInDark = 4.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BattleController$$<GetRandomPoint>b__18_0  @ VA 0xE1416C (file offset 0xE1016C)
// il2cpp signature: bool BattleController___GetRandomPoint_b__18_0 (BattleController_o* __this, BattleController_PatrolPoint_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BattleController__<GetRandomPoint>b__18_0
               (BattleController_o *__this,BattleController_PatrolPoint_o *x,MethodInfo *method)

{
  if (x != (BattleController_PatrolPoint_o *)0x0) {
    return (__this->fields)._minDistanceToPlayer <= (x->fields)._DistanceToPlayer_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController.<>c$$.cctor  @ VA 0xE141AC (file offset 0xE101AC)
// il2cpp signature: void BattleController___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam0000000002059feb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BattleController_<>c_TypeInfo);
    bRam0000000002059feb = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_BattleController_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_BattleController_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== BattleController.<>c$$.ctor  @ VA 0xE14208 (file offset 0xE10208)
// il2cpp signature: void BattleController___c___ctor (BattleController___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<>c___ctor(BattleController___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BattleController.<>c$$<StartBattle>b__15_0  @ VA 0xE14210 (file offset 0xE10210)
// il2cpp signature: System_String_o* BattleController___c___StartBattle_b__15_0 (BattleController___c_o* __this, UnityEngine_GameObject_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
BattleController_<>c__<StartBattle>b__15_0
          (BattleController___c_o *__this,UnityEngine_GameObject_o *x,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if (x != (UnityEngine_GameObject_o *)0x0) {
    pSVar1 = UnityEngine_Object__get_name((UnityEngine_Object_o *)x,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController.<ProjectorFollowClown>d__23$$System.IDisposable.Dispose  @ VA 0xE14228 (file offset 0xE10228)
// il2cpp signature: void BattleController__ProjectorFollowClown_d__23__System_IDisposable_Dispose (BattleController__ProjectorFollowClown_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<ProjectorFollowClown>d__23__System_IDisposable_Dispose
               (BattleController__ProjectorFollowClown_d__23_o *__this,MethodInfo *method)

{
  return;
}



// ===== BattleController.<ProjectorFollowClown>d__23$$MoveNext  @ VA 0xE1422C (file offset 0xE1022C)
// il2cpp signature: bool BattleController__ProjectorFollowClown_d__23__MoveNext (BattleController__ProjectorFollowClown_d__23_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BattleController_<ProjectorFollowClown>d__23__MoveNext
               (BattleController__ProjectorFollowClown_d__23_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  uint uVar3;
  UnityEngine_GameObject_o *pUVar4;
  Il2CppObject *pIVar5;
  Enemy_o *pEVar6;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Transform_o *target;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  BattleController_o *__this_01;
  UnityEngine_Color32_array *pUVar7;
  Il2CppClass *pIVar8;
  UnityEngine_Color_o value;
  UnityEngine_Light_o *pUStack_28;
  
  if ((bRam0000000002059fec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Light>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7519);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7520);
    bRam0000000002059fec = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((__this_01 == (BattleController_o *)0x0) ||
       (pUVar7 = (__this_01->fields).projectorColors, pUVar7 == (UnityEngine_Color32_array *)0x0))
    goto LAB_00e14470;
    uVar3 = UnityEngine_Random__Range(0,(int32_t)pUVar7->max_length,(MethodInfo *)0x0);
    if ((uint)pUVar7->max_length <= uVar3) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pUVar4 = (__this_01->fields).projector;
    if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e14470;
    uVar3 = pUVar7->m_Items[(int)uVar3].fields.rgba;
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (pUStack_28 == (UnityEngine_Light_o *)0x0) goto LAB_00e14470;
    value.fields.r = (float)(uVar3 & 0xff) / 255.0;
    value.fields.g = (float)(uVar3 >> 8 & 0xff) / 255.0;
    value.fields.b = (float)(uVar3 >> 0x10 & 0xff) / 255.0;
    value.fields.a = (float)(uVar3 >> 0x18) / 255.0;
    UnityEngine_Light__set_color(pUStack_28,value,(MethodInfo *)0x0);
    pUVar4 = (__this_01->fields).projector;
    if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e14470;
    UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
    pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar5 == (Il2CppObject *)0x0) goto LAB_00e14470;
    pIVar8 = pIVar5[5].klass;
    pUVar4 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (pIVar8 == (Il2CppClass *)0x0) goto LAB_00e14470;
    AudioManager__Play((AudioManager_o *)pIVar8,_StringLiteral_7520,pUVar4,false,(MethodInfo *)0x0);
    method = extraout_x1_00;
  }
  pEVar6 = (__this->fields).enemy;
  if (pEVar6 != (Enemy_o *)0x0) {
    bVar2 = Enemy__get_IsDestination(pEVar6,method);
    if (bVar2) {
      if ((__this_01 != (BattleController_o *)0x0) &&
         (pUVar4 = (__this_01->fields).projector, pUVar4 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar4,false,(MethodInfo *)0x0);
        pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar5 != (Il2CppObject *)0x0) {
          pIVar8 = pIVar5[5].klass;
          pUVar4 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
          if (pIVar8 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)pIVar8,_StringLiteral_7519,pUVar4,false,
                               (MethodInfo *)0x0);
            return false;
          }
        }
      }
    }
    else if ((__this_01 != (BattleController_o *)0x0) &&
            (pUVar4 = (__this_01->fields).projector, pUVar4 != (UnityEngine_GameObject_o *)0x0)) {
      __this_00 = UnityEngine_GameObject__get_transform(pUVar4,(MethodInfo *)0x0);
      pEVar6 = (__this->fields).enemy;
      if ((pEVar6 != (Enemy_o *)0x0) &&
         (target = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)pEVar6,(MethodInfo *)0x0),
         __this_00 != (UnityEngine_Transform_o *)0x0)) {
        UnityEngine_Transform__LookAt(__this_00,target,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
  }
LAB_00e14470:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController.<ProjectorFollowClown>d__23$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE144F8 (file offset 0xE104F8)
// il2cpp signature: Il2CppObject* BattleController__ProjectorFollowClown_d__23__System_Collections_Generic_IEnumerator_System_Object__get_Current (BattleController__ProjectorFollowClown_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<ProjectorFollowClown>d__23__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BattleController__ProjectorFollowClown_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BattleController.<ProjectorFollowClown>d__23$$System.Collections.IEnumerator.Reset  @ VA 0xE14500 (file offset 0xE10500)
// il2cpp signature: void BattleController__ProjectorFollowClown_d__23__System_Collections_IEnumerator_Reset (BattleController__ProjectorFollowClown_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<ProjectorFollowClown>d__23__System_Collections_IEnumerator_Reset
               (BattleController__ProjectorFollowClown_d__23_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BattleController_<ProjectorFollowClown>d__23_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BattleController.<ProjectorFollowClown>d__23$$System.Collections.IEnumerator.get_Current  @ VA 0xE14538 (file offset 0xE10538)
// il2cpp signature: Il2CppObject* BattleController__ProjectorFollowClown_d__23__System_Collections_IEnumerator_get_Current (BattleController__ProjectorFollowClown_d__23_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<ProjectorFollowClown>d__23__System_Collections_IEnumerator_get_Current
          (BattleController__ProjectorFollowClown_d__23_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BattleController.<StartDarkBattle>d__16$$System.IDisposable.Dispose  @ VA 0xE14540 (file offset 0xE10540)
// il2cpp signature: void BattleController__StartDarkBattle_d__16__System_IDisposable_Dispose (BattleController__StartDarkBattle_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartDarkBattle>d__16__System_IDisposable_Dispose
               (BattleController__StartDarkBattle_d__16_o *__this,MethodInfo *method)

{
  return;
}



// ===== BattleController.<StartDarkBattle>d__16$$MoveNext  @ VA 0xE14544 (file offset 0xE10544)
// il2cpp signature: bool BattleController__StartDarkBattle_d__16__MoveNext (BattleController__StartDarkBattle_d__16_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BattleController_<StartDarkBattle>d__16__MoveNext
               (BattleController__StartDarkBattle_d__16_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  Enemy_o *pEVar3;
  TentDarkAttackEnemyState_o *newState;
  UnityEngine_WaitForSeconds_o *pUVar4;
  BattleController_o *__this_00;
  Il2CppObject *pIVar5;
  System_Collections_IEnumerator_o *pSVar6;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  MethodInfo *in_x3;
  CageTrigger_o *pCVar7;
  int iVar8;
  int iVar9;
  BattleController_o *pBVar10;
  StateMachine_Enemy__o *__this_01;
  float fVar11;
  
  if ((bRam0000000002059fed & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7410);
    bRam0000000002059fed = 1;
    method = extraout_x1;
  }
  iVar8 = (__this->fields).__1__state;
  pBVar10 = (__this->fields).__4__this;
  if (iVar8 < 2) {
    if (iVar8 == 0) {
      (__this->fields).__1__state = -1;
      if (pBVar10 != (BattleController_o *)0x0) {
        (pBVar10->fields)._isDarkBattle = true;
        (__this->fields)._counter_5__2 = 0;
        iVar2 = UnityEngine_Random__Range(3,6,(MethodInfo *)0x0);
        pCVar7 = (pBVar10->fields).cageTrigger1;
        (pBVar10->fields)._countAttacksInDark = iVar2;
        if (pCVar7 != (CageTrigger_o *)0x0) {
          CageTrigger__HideCage(pCVar7,(MethodInfo *)0x0);
          pCVar7 = (pBVar10->fields).cageTrigger2;
          if (pCVar7 != (CageTrigger_o *)0x0) {
            CageTrigger__HideCage(pCVar7,(MethodInfo *)0x0);
            __this_00 = (BattleController_o *)
                        UnityEngine_GameObject__FindGameObjectWithTag
                                  (_StringLiteral_7410,(MethodInfo *)0x0);
            BattleController__SetLightProbe(__this_00,(UnityEngine_GameObject_o *)__this_00,0,in_x3)
            ;
            pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar5 != (Il2CppObject *)0x0) &&
               ((EnemyManager_o *)pIVar5[4].monitor != (EnemyManager_o *)0x0)) {
              EnemyManager__Remove((EnemyManager_o *)pIVar5[4].monitor,(MethodInfo *)0x0);
              if ((pBVar10->fields)._darkBattleCount == 0) {
                iVar9 = 1;
              }
              else {
                BattleController__ChangeTent(pBVar10,method_00);
                iVar9 = (pBVar10->fields)._darkBattleCount + 1;
              }
              iVar2 = (__this->fields)._counter_5__2;
              iVar8 = (pBVar10->fields)._countAttacksInDark;
              (pBVar10->fields)._darkBattleCount = iVar9;
              goto LAB_00e147c8;
            }
          }
        }
      }
    }
    else {
      if (iVar8 != 1) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (pBVar10 != (BattleController_o *)0x0) {
        pEVar3 = BattleController__CreateClown(pBVar10,method);
        (__this->fields)._enemy_5__3 = pEVar3;
        if (pEVar3 != (Enemy_o *)0x0) {
          __this_01 = (pEVar3->fields)._StateMachine_k__BackingField;
          newState = TentDarkAttackEnemyState__get_Instanse((MethodInfo *)pEVar3);
          if (__this_01 != (StateMachine_Enemy__o *)0x0) {
            StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                      ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                       _Method_StateMachine<Enemy>_ChangeState__);
            pUVar4 = (UnityEngine_WaitForSeconds_o *)
                     il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
            UnityEngine_WaitForSeconds___ctor(pUVar4,0.5,(MethodInfo *)0x0);
            (__this->fields).__2__current = (Il2CppObject *)pUVar4;
            iVar2 = 2;
            goto LAB_00e147a4;
          }
        }
      }
    }
  }
  else {
    if (iVar8 == 2) {
      (__this->fields).__1__state = -1;
      if (pBVar10 == (BattleController_o *)0x0) goto LAB_00e14824;
      pSVar6 = BattleController__ProjectorFollowClown(pBVar10,(__this->fields)._enemy_5__3,in_x2);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)pBVar10,pSVar6,(MethodInfo *)0x0);
      method = extraout_x1_00;
    }
    else {
      if (iVar8 != 3) {
        return false;
      }
      (__this->fields).__1__state = -1;
    }
    pEVar3 = (__this->fields)._enemy_5__3;
    if (pEVar3 != (Enemy_o *)0x0) {
      bVar1 = Enemy__get_IsDestination(pEVar3,method);
      if (!bVar1) {
        iVar2 = 3;
        (__this->fields).__2__current = (Il2CppObject *)0x0;
LAB_00e147a4:
        (__this->fields).__1__state = iVar2;
        return true;
      }
      pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar5 != (Il2CppObject *)0x0) &&
          ((EnemyManager_o *)pIVar5[4].monitor != (EnemyManager_o *)0x0)) &&
         (EnemyManager__Remove((EnemyManager_o *)pIVar5[4].monitor,(MethodInfo *)0x0),
         pBVar10 != (BattleController_o *)0x0)) {
        iVar2 = (__this->fields)._counter_5__2;
        iVar8 = (pBVar10->fields)._countAttacksInDark;
        if (iVar2 == iVar8) {
          pSVar6 = BattleController__StartHunting(pBVar10,method_01);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)pBVar10,pSVar6,(MethodInfo *)0x0);
          pBVar10 = (BattleController_o *)
                    UnityEngine_GameObject__FindGameObjectWithTag
                              (_StringLiteral_7410,(MethodInfo *)0x0);
          BattleController__SetLightProbe(pBVar10,(UnityEngine_GameObject_o *)pBVar10,1,in_x3);
          return false;
        }
        (__this->fields)._enemy_5__3 = (Enemy_o *)0x0;
LAB_00e147c8:
        if (iVar8 <= iVar2) {
          return false;
        }
        fVar11 = (pBVar10->fields)._timeWaitInDark;
        (__this->fields)._counter_5__2 = iVar2 + 1;
        pUVar4 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar4,fVar11 + -0.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar4;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
  }
LAB_00e14824:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController.<StartDarkBattle>d__16$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE1488C (file offset 0xE1088C)
// il2cpp signature: Il2CppObject* BattleController__StartDarkBattle_d__16__System_Collections_Generic_IEnumerator_System_Object__get_Current (BattleController__StartDarkBattle_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<StartDarkBattle>d__16__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BattleController__StartDarkBattle_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BattleController.<StartDarkBattle>d__16$$System.Collections.IEnumerator.Reset  @ VA 0xE14894 (file offset 0xE10894)
// il2cpp signature: void BattleController__StartDarkBattle_d__16__System_Collections_IEnumerator_Reset (BattleController__StartDarkBattle_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartDarkBattle>d__16__System_Collections_IEnumerator_Reset
               (BattleController__StartDarkBattle_d__16_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BattleController_<StartDarkBattle>d__16_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BattleController.<StartDarkBattle>d__16$$System.Collections.IEnumerator.get_Current  @ VA 0xE148CC (file offset 0xE108CC)
// il2cpp signature: Il2CppObject* BattleController__StartDarkBattle_d__16__System_Collections_IEnumerator_get_Current (BattleController__StartDarkBattle_d__16_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<StartDarkBattle>d__16__System_Collections_IEnumerator_get_Current
          (BattleController__StartDarkBattle_d__16_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BattleController.<StartHunting>d__17$$System.IDisposable.Dispose  @ VA 0xE148D4 (file offset 0xE108D4)
// il2cpp signature: void BattleController__StartHunting_d__17__System_IDisposable_Dispose (BattleController__StartHunting_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartHunting>d__17__System_IDisposable_Dispose
               (BattleController__StartHunting_d__17_o *__this,MethodInfo *method)

{
  return;
}



// ===== BattleController.<StartHunting>d__17$$MoveNext  @ VA 0xE148D8 (file offset 0xE108D8)
// il2cpp signature: bool BattleController__StartHunting_d__17__MoveNext (BattleController__StartHunting_d__17_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BattleController_<StartHunting>d__17__MoveNext
               (BattleController__StartHunting_d__17_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitForSeconds_o *pUVar3;
  System_Collections_IEnumerator_o *routine;
  CageTrigger_o *__this_00;
  Enemy_o *pEVar4;
  TentHuntingEnemyState_o *newState;
  BattleController_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *in_x3;
  int32_t iVar5;
  BattleController_o *__this_02;
  StateMachine_Enemy__o *__this_03;
  float fVar6;
  
  if ((bRam0000000002059fee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam0000000002059fee = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 - 2U < 2) {
    pEVar4 = (__this->fields)._enemy_5__2;
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
    }
    bVar2 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pEVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    pEVar4 = (__this->fields)._enemy_5__2;
    if (bVar2) {
      if (pEVar4 == (Enemy_o *)0x0) goto LAB_00e14af8;
      if ((pEVar4->fields).canDead != false) {
        iVar5 = 3;
        (__this->fields).__2__current = (Il2CppObject *)0x0;
LAB_00e14adc:
        (__this->fields).__1__state = iVar5;
        return true;
      }
    }
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar2 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pEVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    if (bVar2) {
      if (__this_02 == (BattleController_o *)0x0) goto LAB_00e14af8;
      routine = BattleController__StartDarkBattle(__this_02,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_02,routine,(MethodInfo *)0x0);
    }
    return false;
  }
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (((__this_02 != (BattleController_o *)0x0) &&
        (__this_00 = (__this_02->fields).cageTrigger1, __this_00 != (CageTrigger_o *)0x0)) &&
       (((__this_00->fields).playerInside == false ||
        (__this_00 = (__this_02->fields).cageTrigger2, __this_00 != (CageTrigger_o *)0x0)))) {
      CageTrigger__ShowCage(__this_00,(MethodInfo *)0x0);
      pEVar4 = BattleController__CreateClown(__this_02,method_01);
      (__this->fields)._enemy_5__2 = pEVar4;
      if (pEVar4 != (Enemy_o *)0x0) {
        __this_03 = (pEVar4->fields)._StateMachine_k__BackingField;
        newState = TentHuntingEnemyState__get_Instanse((MethodInfo *)pEVar4);
        if (__this_03 != (StateMachine_Enemy__o *)0x0) {
          StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                    ((StateMachine_T__o *)__this_03,(State_T__o *)newState,
                     _Method_StateMachine<Enemy>_ChangeState__);
          BattleController__ChangeTent(__this_02,method_02);
          pEVar4 = (__this->fields)._enemy_5__2;
          if (pEVar4 != (Enemy_o *)0x0) {
            __this_01 = (BattleController_o *)
                        UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)pEVar4,(MethodInfo *)0x0);
            BattleController__SetLightProbe(__this_01,(UnityEngine_GameObject_o *)__this_01,1,in_x3)
            ;
            fVar6 = (__this_02->fields)._timeAttackInLight;
            pUVar3 = (UnityEngine_WaitForSeconds_o *)
                     il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
            UnityEngine_WaitForSeconds___ctor(pUVar3,fVar6,(MethodInfo *)0x0);
            iVar5 = 2;
            (__this->fields).__2__current = (Il2CppObject *)pUVar3;
            goto LAB_00e14adc;
          }
        }
      }
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_02 != (BattleController_o *)0x0) {
      fVar6 = (__this_02->fields)._timeWaitInDark;
      (__this_02->fields)._isDarkBattle = false;
      pUVar3 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar3,fVar6,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar3;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
LAB_00e14af8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BattleController.<StartHunting>d__17$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE14B60 (file offset 0xE10B60)
// il2cpp signature: Il2CppObject* BattleController__StartHunting_d__17__System_Collections_Generic_IEnumerator_System_Object__get_Current (BattleController__StartHunting_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<StartHunting>d__17__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BattleController__StartHunting_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BattleController.<StartHunting>d__17$$System.Collections.IEnumerator.Reset  @ VA 0xE14B68 (file offset 0xE10B68)
// il2cpp signature: void BattleController__StartHunting_d__17__System_Collections_IEnumerator_Reset (BattleController__StartHunting_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BattleController_<StartHunting>d__17__System_Collections_IEnumerator_Reset
               (BattleController__StartHunting_d__17_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BattleController_<StartHunting>d__17_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BattleController.<StartHunting>d__17$$System.Collections.IEnumerator.get_Current  @ VA 0xE14BA0 (file offset 0xE10BA0)
// il2cpp signature: Il2CppObject* BattleController__StartHunting_d__17__System_Collections_IEnumerator_get_Current (BattleController__StartHunting_d__17_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BattleController_<StartHunting>d__17__System_Collections_IEnumerator_get_Current
          (BattleController__StartHunting_d__17_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


