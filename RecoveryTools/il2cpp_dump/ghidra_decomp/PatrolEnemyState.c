// Ghidra 11.4.2 decompilation of IL2CPP class PatrolEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PatrolEnemyState$$get_Instanse  @ VA 0xE1E234 (file offset 0xE1A234)
// il2cpp signature: PatrolEnemyState_o* PatrolEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PatrolEnemyState_o * PatrolEnemyState__get_Instanse(MethodInfo *method)

{
  PatrolEnemyState_o *pPVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a080 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0088);
    bRam000000000205a080 = 1;
  }
  pPVar1 = (PatrolEnemyState_o *)**(undefined8 **)(_DAT_01ee0088 + 0xb8);
  if (pPVar1 == (PatrolEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    PatrolEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pPVar1 = (PatrolEnemyState_o *)**(undefined8 **)(_DAT_01ee0088 + 0xb8);
  }
  return pPVar1;
}



// ===== PatrolEnemyState$$.ctor  @ VA 0xE22330 (file offset 0xE1E330)
// il2cpp signature: void PatrolEnemyState___ctor (PatrolEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState___ctor(PatrolEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a07f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0088);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a07f = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_DAT_01ee0088 + 0xb8) == 0) {
    **(long **)(_DAT_01ee0088 + 0xb8) = (long)__this;
  }
  return;
}



// ===== PatrolEnemyState$$EnterState  @ VA 0xE223AC (file offset 0xE1E3AC)
// il2cpp signature: void PatrolEnemyState__EnterState (PatrolEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState__EnterState(PatrolEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  UnityEngine_GameObject_array *pUVar2;
  MethodInfo *method_00;
  float speed;
  
  if ((bRam000000000205a081 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edade0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15738);
    bRam000000000205a081 = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15738,(MethodInfo *)0x0);
  if ((enemy != (Enemy_o *)0x0) &&
     (pEVar1 = (enemy->fields)._Settings_k__BackingField, pEVar1 != (EnemySettings_o *)0x0)) {
    speed = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    Enemy__SetSpeed(enemy,speed,method_00);
    pUVar2 = (UnityEngine_GameObject_array *)il2cpp_codegen_array_new(_DAT_01edade0,2);
    (__this->fields)._currentPoint = (UnityEngine_GameObject_o *)0x0;
    (__this->fields)._lastIndex = 0;
    (__this->fields)._startLookAroundPoint = 0.0;
    (__this->fields)._lastPatrolPoints = pUVar2;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PatrolEnemyState$$UpdateState  @ VA 0xE22474 (file offset 0xE1E474)
// il2cpp signature: void PatrolEnemyState__UpdateState (PatrolEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState__UpdateState(PatrolEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  bool bVar1;
  EnemyLook_o *__this_00;
  HuntingEnemyState_o *newState;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Animator_o *pUVar2;
  Enemy_o *extraout_x1;
  Enemy_o *method_00;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_01;
  MethodInfo *pMVar3;
  EnemyEars_o *pEVar4;
  StateMachine_Enemy__o *__this_02;
  UnityEngine_Object_o *x;
  float fVar5;
  
  method_00 = enemy;
  if ((bRam000000000205a082 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6242);
    bRam000000000205a082 = 1;
    method_00 = extraout_x1;
  }
  if ((enemy == (Enemy_o *)0x0) ||
     (__this_00 = (enemy->fields).enemyLook, __this_00 == (EnemyLook_o *)0x0)) goto LAB_00e22688;
  bVar1 = EnemyLook__LookingAtPlayer(__this_00,(MethodInfo *)method_00);
  if (bVar1) {
LAB_00e224f0:
    if (*(int *)((long)&_SettingsManager_TypeInfo[2].parameters + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)((long)&_SettingsManager_TypeInfo[2].parameters + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (*(long *)_SettingsManager_TypeInfo[2].virtualMethodPointer == 0) goto LAB_00e22688;
    if (*(int *)(*(long *)_SettingsManager_TypeInfo[2].virtualMethodPointer + 0x18) != 0) {
      __this_02 = (enemy->fields)._StateMachine_k__BackingField;
      newState = HuntingEnemyState__get_Instanse(_SettingsManager_TypeInfo);
      if (__this_02 != (StateMachine_Enemy__o *)0x0) {
        StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                  ((StateMachine_T__o *)__this_02,(State_T__o *)newState,
                   _Method_StateMachine<Enemy>_ChangeState__);
        return;
      }
      goto LAB_00e22688;
    }
  }
  else {
    pEVar4 = (enemy->fields)._enemyEars;
    if (pEVar4 == (EnemyEars_o *)0x0) goto LAB_00e22688;
    if ((pEVar4->fields)._isHearing != false) goto LAB_00e224f0;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._currentPoint;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pMVar3 = (MethodInfo *)0x0;
  bVar1 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
LAB_00e225c4:
    PatrolEnemyState__ChooseNewPatrolPoint(__this,enemy,pMVar3);
    method_01 = extraout_x1_01;
  }
  else {
    __this_01 = (__this->fields)._currentPoint;
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e22688;
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_01,(MethodInfo *)0x0);
    method_01 = extraout_x1_00;
    if (!bVar1) goto LAB_00e225c4;
  }
  bVar1 = Enemy__get_IsDestination(enemy,method_01);
  if (!bVar1) {
    return;
  }
  fVar5 = (__this->fields)._startLookAroundPoint;
  if (fVar5 == 0.0) {
    fVar5 = UnityEngine_Time__get_time((MethodInfo *)0x0);
  }
  (__this->fields)._startLookAroundPoint = fVar5;
  fVar5 = UnityEngine_Time__get_time((MethodInfo *)0x0);
  if ((enemy->fields).lookAroundPointTime <= fVar5 - (__this->fields)._startLookAroundPoint) {
    pUVar2 = (enemy->fields).animator;
    (__this->fields)._startLookAroundPoint = 0.0;
    if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
      pMVar3 = (MethodInfo *)0x0;
      UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6242,false,(MethodInfo *)0x0);
      PatrolEnemyState__ChooseNewPatrolPoint(__this,enemy,pMVar3);
      return;
    }
  }
  else {
    pUVar2 = (enemy->fields).animator;
    if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
      UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6242,true,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e22688:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PatrolEnemyState$$ChooseNewPatrolPoint  @ VA 0xE2268C (file offset 0xE1E68C)
// il2cpp signature: void PatrolEnemyState__ChooseNewPatrolPoint (PatrolEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState__ChooseNewPatrolPoint
               (PatrolEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  bool bVar1;
  uint uVar2;
  UnityEngine_GameObject_array *pUVar3;
  UnityEngine_Transform_o *__this_00;
  MethodInfo *method_00;
  UnityEngine_Object_o *x;
  UnityEngine_Object_o *y;
  UnityEngine_Vector3_o target;
  
  if ((bRam000000000205a084 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7327);
    bRam000000000205a084 = 1;
  }
  pUVar3 = UnityEngine_GameObject__FindGameObjectsWithTag(_StringLiteral_7327,(MethodInfo *)0x0);
  if (pUVar3 == (UnityEngine_GameObject_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  do {
    uVar2 = UnityEngine_Random__Range(0,(int32_t)pUVar3->max_length,(MethodInfo *)0x0);
    if ((uint)pUVar3->max_length <= uVar2) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    y = (UnityEngine_Object_o *)(__this->fields)._currentPoint;
    x = (UnityEngine_Object_o *)pUVar3->m_Items[(int)uVar2];
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar1 = UnityEngine_Object__op_Equality(x,y,(MethodInfo *)0x0);
  } while (bVar1);
  (__this->fields)._currentPoint = (UnityEngine_GameObject_o *)x;
  if (x == (UnityEngine_Object_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  __this_00 = UnityEngine_GameObject__get_transform((UnityEngine_GameObject_o *)x,(MethodInfo *)0x0)
  ;
  if (__this_00 == (UnityEngine_Transform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  target = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
  if (enemy == (Enemy_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  Enemy__SetDestination(enemy,target,method_00);
  pUVar3 = (__this->fields)._lastPatrolPoints;
  if (pUVar3 == (UnityEngine_GameObject_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  uVar2 = (__this->fields)._lastIndex;
  if ((uint)pUVar3->max_length <= uVar2) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  (__this->fields)._lastIndex = (uint)(uVar2 != 1);
  pUVar3->m_Items[(int)uVar2] = (__this->fields)._currentPoint;
  return;
}



// ===== PatrolEnemyState$$ExitState  @ VA 0xE22874 (file offset 0xE1E874)
// il2cpp signature: void PatrolEnemyState__ExitState (PatrolEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState__ExitState(PatrolEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a083 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15750);
    bRam000000000205a083 = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15750,(MethodInfo *)0x0);
  return;
}



// ===== PatrolEnemyState$$GetNearestPoints  @ VA 0xE228DC (file offset 0xE1E8DC)
// il2cpp signature: UnityEngine_GameObject_array* PatrolEnemyState__GetNearestPoints (PatrolEnemyState_o* __this, UnityEngine_GameObject_array* gameObjects, int32_t countPoints, UnityEngine_Vector3_o playerPosition, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_array *
PatrolEnemyState__GetNearestPoints
          (PatrolEnemyState_o *__this,UnityEngine_GameObject_array *gameObjects,int32_t countPoints,
          UnityEngine_Vector3_o playerPosition,MethodInfo *method)

{
  uint uVar1;
  System_Collections_Generic_List_T__o *__this_00;
  Il2CppObject *__this_01;
  UnityEngine_Transform_o *__this_02;
  System_Linq_IOrderedEnumerable_TSource__o *source;
  System_Collections_Generic_IEnumerable_TSource__o *source_00;
  System_Collections_Generic_IEnumerable_TResult__o *source_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar2;
  System_Func_TSource__TKey__o *keySelector;
  System_Func_TSource__TResult__o *selector;
  Il2CppClass *__this_03;
  uint uVar3;
  float fVar4;
  float fVar5;
  float fVar6;
  UnityEngine_Vector3_o UVar7;
  
  if ((bRam000000000205a085 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_OrderBy<PatrolEnemyState_PatrolPoint,_float>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<PatrolEnemyState_PatrolPoint,_GameObject>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Take<PatrolEnemyState_PatrolPoint>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7e48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7e40);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<PatrolEnemyState_PatrolPoint>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<PatrolEnemyState_PatrolPoint>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed96c8);
    il2cpp_codegen_initialize_runtime_metadata(&PatrolEnemyState_PatrolPoint_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_PatrolEnemyState_<>c_<GetNearestPoints>b__12_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_PatrolEnemyState_<>c_<GetNearestPoints>b__12_1__);
    il2cpp_codegen_initialize_runtime_metadata(&PatrolEnemyState_<>c_TypeInfo);
    bRam000000000205a085 = 1;
  }
  __this_00 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed96c8);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this_00,_Method_System_Collections_Generic_List<PatrolEnemyState_PatrolPoint>__ctor__
            );
  if (gameObjects != (UnityEngine_GameObject_array *)0x0) {
    uVar1 = (uint)gameObjects->max_length;
    if (0 < (int)uVar1) {
      uVar3 = 0;
      do {
        if (uVar1 <= uVar3) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        __this_03 = (Il2CppClass *)gameObjects->m_Items[(int)uVar3];
        __this_01 = (Il2CppObject *)
                    il2cpp_codegen_object_new(_PatrolEnemyState_PatrolPoint_TypeInfo);
        System_Object___ctor(__this_01,(MethodInfo *)0x0);
        if (((__this_01 == (Il2CppObject *)0x0) ||
            (__this_01[1].klass = __this_03, __this_03 == (Il2CppClass *)0x0)) ||
           (__this_02 = UnityEngine_GameObject__get_transform
                                  ((UnityEngine_GameObject_o *)__this_03,(MethodInfo *)0x0),
           __this_02 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e22c4c;
        UVar7 = UnityEngine_Transform__get_position(__this_02,(MethodInfo *)0x0);
        if (cRam000000000205a0cc == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
          cRam000000000205a0cc = '\x01';
        }
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        fVar4 = UVar7.fields.y - playerPosition.fields.y;
        fVar5 = UVar7.fields.x - playerPosition.fields.x;
        fVar6 = UVar7.fields.z - playerPosition.fields.z;
        *(float *)&__this_01[1].monitor = SQRT(fVar6 * fVar6 + fVar5 * fVar5 + fVar4 * fVar4);
        if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) goto LAB_00e22c4c;
        func_0x00e271f8(__this_00,__this_01,
                        _Method_System_Collections_Generic_List<PatrolEnemyState_PatrolPoint>_Add__)
        ;
        uVar1 = (uint)gameObjects->max_length;
        uVar3 = uVar3 + 1;
      } while ((int)uVar3 < (int)uVar1);
    }
    if (*(int *)(_PatrolEnemyState_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    keySelector = *(System_Func_TSource__TKey__o **)
                   (*(long *)(_PatrolEnemyState_<>c_TypeInfo + 0xb8) + 8);
    if (keySelector == (System_Func_TSource__TKey__o *)0x0) {
      if (*(int *)(_PatrolEnemyState_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      keySelector = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(_DAT_01ed7e48);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__TKey__o **)(*(long *)(_PatrolEnemyState_<>c_TypeInfo + 0xb8) + 8) =
           keySelector;
    }
    source = System_Linq_Enumerable__OrderBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)__this_00,keySelector,
                        _Method_System_Linq_Enumerable_OrderBy<PatrolEnemyState_PatrolPoint,_float>__
                       );
    source_00 = System_Linq_Enumerable__Take<__Il2CppFullySharedGenericType>
                          ((System_Collections_Generic_IEnumerable_TSource__o *)source,countPoints,
                           _Method_System_Linq_Enumerable_Take<PatrolEnemyState_PatrolPoint>__);
    if (*(int *)(_PatrolEnemyState_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_PatrolEnemyState_<>c_TypeInfo);
    }
    selector = *(System_Func_TSource__TResult__o **)
                (*(long *)(_PatrolEnemyState_<>c_TypeInfo + 0xb8) + 0x10);
    if (selector == (System_Func_TSource__TResult__o *)0x0) {
      if (*(int *)(_PatrolEnemyState_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_PatrolEnemyState_<>c_TypeInfo);
      }
      selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7e40);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__TResult__o **)(*(long *)(_PatrolEnemyState_<>c_TypeInfo + 0xb8) + 0x10)
           = selector;
    }
    source_01 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                          (source_00,selector,
                           _Method_System_Linq_Enumerable_Select<PatrolEnemyState_PatrolPoint,_GameObject>__
                          );
    pUVar2 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)source_01,
                        _Method_System_Linq_Enumerable_ToArray<GameObject>__);
    return (UnityEngine_GameObject_array *)pUVar2;
  }
LAB_00e22c4c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PatrolEnemyState.<>c$$.cctor  @ VA 0xE22C7C (file offset 0xE1EC7C)
// il2cpp signature: void PatrolEnemyState___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a086 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&PatrolEnemyState_<>c_TypeInfo);
    bRam000000000205a086 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_PatrolEnemyState_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_PatrolEnemyState_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== PatrolEnemyState.<>c$$.ctor  @ VA 0xE22CD8 (file offset 0xE1ECD8)
// il2cpp signature: void PatrolEnemyState___c___ctor (PatrolEnemyState___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PatrolEnemyState_<>c___ctor(PatrolEnemyState___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== PatrolEnemyState.<>c$$<GetNearestPoints>b__12_0  @ VA 0xE22CE0 (file offset 0xE1ECE0)
// il2cpp signature: float PatrolEnemyState___c___GetNearestPoints_b__12_0 (PatrolEnemyState___c_o* __this, PatrolEnemyState_PatrolPoint_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float PatrolEnemyState_<>c__<GetNearestPoints>b__12_0
                (PatrolEnemyState___c_o *__this,PatrolEnemyState_PatrolPoint_o *x,MethodInfo *method
                )

{
  if (x != (PatrolEnemyState_PatrolPoint_o *)0x0) {
    return (x->fields)._DistanceToPlayer_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PatrolEnemyState.<>c$$<GetNearestPoints>b__12_1  @ VA 0xE22CF4 (file offset 0xE1ECF4)
// il2cpp signature: UnityEngine_GameObject_o* PatrolEnemyState___c___GetNearestPoints_b__12_1 (PatrolEnemyState___c_o* __this, PatrolEnemyState_PatrolPoint_o* s, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_o *
PatrolEnemyState_<>c__<GetNearestPoints>b__12_1
          (PatrolEnemyState___c_o *__this,PatrolEnemyState_PatrolPoint_o *s,MethodInfo *method)

{
  if (s != (PatrolEnemyState_PatrolPoint_o *)0x0) {
    return (s->fields)._Point_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


