// Ghidra 11.4.2 decompilation of IL2CPP class ArenaLeverArm from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ArenaLeverArm$$get_TurnedOn  @ VA 0xE122A0 (file offset 0xE0E2A0)
// il2cpp signature: bool ArenaLeverArm__get_TurnedOn (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ArenaLeverArm__get_TurnedOn(ArenaLeverArm_o *__this,MethodInfo *method)

{
  return (__this->fields)._TurnedOn_k__BackingField;
}



// ===== ArenaLeverArm$$set_TurnedOn  @ VA 0xE122A8 (file offset 0xE0E2A8)
// il2cpp signature: void ArenaLeverArm__set_TurnedOn (ArenaLeverArm_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__set_TurnedOn(ArenaLeverArm_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._TurnedOn_k__BackingField = value;
  return;
}



// ===== ArenaLeverArm$$Awake  @ VA 0xE122B0 (file offset 0xE0E2B0)
// il2cpp signature: void ArenaLeverArm__Awake (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__Awake(ArenaLeverArm_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  long lVar4;
  bool bVar5;
  UnityEngine_Transform_o *pUVar6;
  System_Action_PlayableDirector__o *pSVar7;
  UnityEngine_Playables_PlayableDirector_o *pUVar8;
  float fVar9;
  float fVar10;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  float fVar11;
  undefined8 uVar12;
  undefined1 auVar13 [16];
  float fVar14;
  float fVar15;
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  float fVar19;
  float fVar20;
  float fVar21;
  undefined1 auVar22 [16];
  UnityEngine_Vector3_o UVar23;
  UnityEngine_Quaternion_o UVar24;
  UnityEngine_Quaternion_o UVar25;
  
  if ((bRam0000000002059fd4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ArenaLeverArm_CutsceneStopped__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam0000000002059fd4 = 1;
  }
  pUVar6 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
    UVar24 = UnityEngine_Transform__get_rotation(pUVar6,(MethodInfo *)0x0);
    (__this->fields)._offPosition.fields.x = UVar24.fields.x;
    (__this->fields)._offPosition.fields.y = UVar24.fields.y;
    (__this->fields)._offPosition.fields.z = UVar24.fields.z;
    (__this->fields)._offPosition.fields.w = UVar24.fields.w;
    pUVar6 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
      UVar24 = UnityEngine_Transform__get_rotation(pUVar6,(MethodInfo *)0x0);
      fVar19 = UVar24.fields.w;
      fVar21 = UVar24.fields.y;
      fVar15 = UVar24.fields.x;
      if (cRam000000000205a0c7 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
        cRam000000000205a0c7 = '\x01';
      }
      fVar9 = (__this->fields)._angle;
      uVar12 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x48);
      UVar23.fields.x = (float)uVar12 * fVar9 * 0.017453292;
      UVar23.fields.z =
           *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x50) * fVar9 * 0.017453292;
      UVar23.fields.y = (float)((ulong)uVar12 >> 0x20) * fVar9 * 0.017453292;
      UVar25 = UnityEngine_Quaternion__Internal_FromEulerRad(UVar23,(MethodInfo *)0x0);
      fVar20 = UVar25.fields.w;
      fVar14 = UVar25.fields.z;
      fVar11 = UVar25.fields.y;
      fVar10 = UVar25.fields.x;
      pUVar6 = (__this->fields).target;
      auVar22._4_4_ = fVar20;
      auVar22._0_4_ = fVar20;
      auVar22._8_4_ = fVar20;
      auVar22._12_4_ = fVar20;
      auVar13._4_4_ = fVar20;
      auVar13._0_4_ = fVar10;
      auVar13._8_4_ = extraout_var;
      auVar13._12_4_ = extraout_var_00;
      auVar22 = NEON_ext(auVar22,auVar13,4,1);
      auVar16._4_4_ = fVar20;
      auVar16._0_4_ = fVar10;
      auVar16._8_4_ = fVar14;
      auVar16._12_4_ = extraout_var_00;
      auVar18._4_4_ = fVar20;
      auVar18._0_4_ = fVar10;
      auVar18._8_4_ = fVar14;
      auVar18._12_4_ = extraout_var_00;
      auVar16 = NEON_ext(auVar16,auVar18,4,1);
      fVar9 = auVar16._4_4_;
      uVar12 = UVar24.fields._4_8_;
      auVar1._8_4_ = fVar15;
      auVar1._0_8_ = uVar12;
      auVar1._12_4_ = fVar21;
      auVar2._8_4_ = fVar15;
      auVar2._0_8_ = uVar12;
      auVar2._12_4_ = fVar21;
      auVar13 = NEON_ext(auVar1,auVar2,0xc,1);
      auVar17._4_4_ = fVar11;
      auVar17._0_4_ = fVar9;
      auVar17._8_4_ = fVar9;
      auVar17._12_4_ = auVar16._12_4_;
      auVar3._8_4_ = fVar15;
      auVar3._0_8_ = uVar12;
      auVar3._12_4_ = fVar21;
      auVar13 = NEON_ext(auVar13,auVar3,8,1);
      auVar18 = NEON_rev64(auVar17,4);
      (__this->fields)._onPosition.fields.z =
           (fVar19 * fVar14 + UVar24.fields.z * auVar22._8_4_ + fVar15 * fVar11) -
           auVar13._8_4_ * auVar18._8_4_;
      (__this->fields)._onPosition.fields.w =
           ((fVar19 * fVar20 - fVar15 * auVar22._12_4_) - fVar21 * fVar11) -
           auVar13._12_4_ * auVar18._12_4_;
      (__this->fields)._onPosition.fields.x =
           (fVar19 * fVar10 + fVar15 * auVar22._0_4_ + fVar21 * fVar9) -
           auVar13._0_4_ * auVar18._0_4_;
      (__this->fields)._onPosition.fields.y =
           (fVar21 * fVar20 + fVar19 * fVar11 + UVar24.fields.z * auVar16._12_4_) -
           auVar13._4_4_ * auVar18._4_4_;
      if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
        UVar23 = UnityEngine_Transform__get_position(pUVar6,(MethodInfo *)0x0);
        pUVar6 = (__this->fields).target;
        (__this->fields)._targetOffPosition.fields.x = UVar23.fields.x;
        (__this->fields)._targetOffPosition.fields.y = UVar23.fields.y;
        (__this->fields)._targetOffPosition.fields.z = UVar23.fields.z;
        if (pUVar6 != (UnityEngine_Transform_o *)0x0) {
          UVar23 = UnityEngine_Transform__get_position(pUVar6,(MethodInfo *)0x0);
          if (cRam000000000205a0c8 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
            cRam000000000205a0c8 = '\x01';
          }
          lVar4 = _DAT_01edfdb0;
          fVar21 = (__this->fields).distance;
          pUVar8 = (__this->fields).director;
          uVar12 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x24);
          fVar15 = *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x2c);
          (__this->fields)._targetOnPosition.fields.x = UVar23.fields.x + (float)uVar12 * fVar21;
          (__this->fields)._targetOnPosition.fields.y =
               UVar23.fields.y + (float)((ulong)uVar12 >> 0x20) * fVar21;
          (__this->fields)._targetOnPosition.fields.z = UVar23.fields.z + fVar15 * fVar21;
          if (*(int *)(lVar4 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          bVar5 = UnityEngine_Object__op_Inequality
                            ((UnityEngine_Object_o *)pUVar8,(UnityEngine_Object_o *)0x0,
                             (MethodInfo *)0x0);
          if (!bVar5) {
            return;
          }
          pUVar8 = (__this->fields).director;
          pSVar7 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
          System_Action<__Il2CppFullySharedGenericType>___ctor();
          if (pUVar8 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
            UnityEngine_Playables_PlayableDirector__add_stopped(pUVar8,pSVar7,(MethodInfo *)0x0);
            pUVar8 = (__this->fields).directorPenny;
            pSVar7 = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pUVar8 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
              UnityEngine_Playables_PlayableDirector__add_stopped(pUVar8,pSVar7,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm$$OnEnable  @ VA 0xE125AC (file offset 0xE0E5AC)
// il2cpp signature: void ArenaLeverArm__OnEnable (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__OnEnable(ArenaLeverArm_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  
  pUVar1 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_rotation
              (pUVar1,(UnityEngine_Quaternion_o)(__this->fields)._offPosition.fields,
               (MethodInfo *)0x0);
    pUVar1 = (__this->fields).target;
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_position
                (pUVar1,(UnityEngine_Vector3_o)(__this->fields)._targetOffPosition.fields,
                 (MethodInfo *)0x0);
      (__this->fields)._TurnedOn_k__BackingField = false;
      (__this->fields)._canUse = true;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm$$Operate  @ VA 0xE12600 (file offset 0xE0E600)
// il2cpp signature: void ArenaLeverArm__Operate (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__Operate(ArenaLeverArm_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *pUVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  long lVar5;
  ArenaLeverArm_o *pAVar6;
  UnityEngine_Playables_PlayableDirector_o *pUVar7;
  
  if ((bRam0000000002059fd5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15783);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15790);
    bRam0000000002059fd5 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._canUse == false) {
    return;
  }
  if ((__this->fields)._TurnedOn_k__BackingField != false) {
    ArenaLeverArm__TurnOff(__this,method);
    (__this->fields)._TurnedOn_k__BackingField = false;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15790,(MethodInfo *)0x0);
    return;
  }
  pAVar6 = (__this->fields).doorCage1;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pAVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    pAVar6 = (__this->fields).doorCage1;
    if (pAVar6 == (ArenaLeverArm_o *)0x0) goto LAB_00e128c4;
    if ((pAVar6->fields)._TurnedOn_k__BackingField == false) {
      return;
    }
  }
  pAVar6 = (__this->fields).doorCage2;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pAVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    pAVar6 = (__this->fields).doorCage2;
    if (pAVar6 == (ArenaLeverArm_o *)0x0) goto LAB_00e128c4;
    if ((pAVar6->fields)._TurnedOn_k__BackingField == false) {
      return;
    }
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15783,(MethodInfo *)0x0);
  pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[4].monitor == (void *)0x0)) ||
     (lVar5 = *(long *)((long)pIVar3[4].monitor + 0x18), lVar5 == 0)) goto LAB_00e128c4;
  method_00 = extraout_x1_00;
  if (*(char *)(lVar5 + 0x78) != '\0') {
    pUVar7 = (__this->fields).director;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pUVar7,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    method_00 = extraout_x1_01;
    if (bVar1) {
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) ||
         ((EnemyManager_o *)pIVar3[4].monitor == (EnemyManager_o *)0x0)) {
LAB_00e128c4:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      EnemyManager__Remove((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
      pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar3 == (Il2CppObject *)0x0) ||
         ((PlayerManager_o *)pIVar3[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e128c4;
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar3[3].monitor,false,(MethodInfo *)0x0);
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) ==
          (SettingsManager_o *)0x0) goto LAB_00e128c4;
      iVar2 = SettingsManager__get_CurrentEnemySkin
                        ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                         (MethodInfo *)0x0);
      if (iVar2 == 2) {
        pUVar4 = (__this->fields).pennyInCage;
        if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e128c4;
        UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
        pUVar7 = (__this->fields).directorPenny;
      }
      else {
        pUVar4 = (__this->fields).clownInCage;
        if (pUVar4 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e128c4;
        UnityEngine_GameObject__SetActive(pUVar4,true,(MethodInfo *)0x0);
        pUVar7 = (__this->fields).director;
      }
      if (pUVar7 == (UnityEngine_Playables_PlayableDirector_o *)0x0) goto LAB_00e128c4;
      UnityEngine_Playables_PlayableDirector__Play(pUVar7,(MethodInfo *)0x0);
      goto LAB_00e128ac;
    }
  }
  ArenaLeverArm__TurnOn(__this,method_00);
LAB_00e128ac:
  (__this->fields)._TurnedOn_k__BackingField = true;
  return;
}



// ===== ArenaLeverArm$$TurnOff  @ VA 0xE128C8 (file offset 0xE0E8C8)
// il2cpp signature: void ArenaLeverArm__TurnOff (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__TurnOff(ArenaLeverArm_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  Il2CppClass *__this_00;
  
  if ((bRam0000000002059fd8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6099);
    bRam0000000002059fd8 = 1;
    method = extraout_x1;
  }
  routine = ArenaLeverArm__TurnOffCoroutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6099,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm$$TurnOn  @ VA 0xE1296C (file offset 0xE0E96C)
// il2cpp signature: void ArenaLeverArm__TurnOn (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__TurnOn(ArenaLeverArm_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  Il2CppClass *__this_00;
  
  if ((bRam0000000002059fd6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6098);
    bRam0000000002059fd6 = 1;
    method = extraout_x1;
  }
  routine = ArenaLeverArm__TurnOnCoroutine(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6098,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm$$TurnOnCoroutine  @ VA 0xE12A10 (file offset 0xE0EA10)
// il2cpp signature: System_Collections_IEnumerator_o* ArenaLeverArm__TurnOnCoroutine (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ArenaLeverArm__TurnOnCoroutine(ArenaLeverArm_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fd7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ArenaLeverArm_<TurnOnCoroutine>d__27_TypeInfo);
    bRam0000000002059fd7 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ArenaLeverArm_<TurnOnCoroutine>d__27_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$.ctor  @ VA 0xE12A70 (file offset 0xE0EA70)
// il2cpp signature: void ArenaLeverArm__TurnOnCoroutine_d__27___ctor (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOnCoroutine>d__27___ctor
               (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ArenaLeverArm$$TurnOffCoroutine  @ VA 0xE12A98 (file offset 0xE0EA98)
// il2cpp signature: System_Collections_IEnumerator_o* ArenaLeverArm__TurnOffCoroutine (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ArenaLeverArm__TurnOffCoroutine(ArenaLeverArm_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fd9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ArenaLeverArm_<TurnOffCoroutine>d__29_TypeInfo);
    bRam0000000002059fd9 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ArenaLeverArm_<TurnOffCoroutine>d__29_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$.ctor  @ VA 0xE12AF8 (file offset 0xE0EAF8)
// il2cpp signature: void ArenaLeverArm__TurnOffCoroutine_d__29___ctor (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOffCoroutine>d__29___ctor
               (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ArenaLeverArm$$CutsceneStopped  @ VA 0xE12B20 (file offset 0xE0EB20)
// il2cpp signature: void ArenaLeverArm__CutsceneStopped (ArenaLeverArm_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm__CutsceneStopped
               (ArenaLeverArm_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  char cVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_GameObject_o *pUVar3;
  long lVar4;
  long lVar5;
  EventManager_o *__this_01;
  
  if ((bRam0000000002059fda & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam0000000002059fda = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActiveOnlyCamera((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
    __this_00 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation
                (__this_00,(UnityEngine_Quaternion_o)(__this->fields)._onPosition.fields,
                 (MethodInfo *)0x0);
      pUVar3 = (__this->fields).clownInCage;
      if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
        pUVar3 = (__this->fields).pennyInCage;
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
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
          cVar1 = cRam000000000205a0ca;
          lVar5 = _DAT_01ee0538;
          if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
             (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
            *(undefined1 *)(lVar4 + 0x24) = 1;
            if (cVar1 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
              cRam000000000205a0ca = '\x01';
              lVar5 = _DAT_01ee0538;
            }
            if (*(int *)(lVar5 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
              lVar5 = _DAT_01ee0538;
            }
            lVar4 = _DAT_01edd5a0;
            if ((**(long **)(lVar5 + 0xb8) != 0) &&
               (lVar5 = *(long *)(**(long **)(lVar5 + 0xb8) + 0x30), lVar5 != 0)) {
              *(int *)(lVar5 + 0x10) = *(int *)(lVar5 + 0x10) + 1;
              if (*(int *)(lVar4 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
              if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
              }
              if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0))
              {
                EventManager__SendEvent
                          (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58)
                           ,(MethodInfo *)0x0);
                UnityEngine_Time__set_fixedDeltaTime(0.02,(MethodInfo *)0x0);
                return;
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



// ===== ArenaLeverArm$$.ctor  @ VA 0xE12D40 (file offset 0xE0ED40)
// il2cpp signature: void ArenaLeverArm___ctor (ArenaLeverArm_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm___ctor(ArenaLeverArm_o *__this,MethodInfo *method)

{
  (__this->fields)._canUse = true;
  (__this->fields)._durationOff = 1.5;
  (__this->fields)._angle = -75.0;
  (__this->fields)._durationLever = 1.5;
  (__this->fields)._durationOn = 0.35;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$System.IDisposable.Dispose  @ VA 0xE12D5C (file offset 0xE0ED5C)
// il2cpp signature: void ArenaLeverArm__TurnOffCoroutine_d__29__System_IDisposable_Dispose (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOffCoroutine>d__29__System_IDisposable_Dispose
               (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,MethodInfo *method)

{
  return;
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$MoveNext  @ VA 0xE12D60 (file offset 0xE0ED60)
// il2cpp signature: bool ArenaLeverArm__TurnOffCoroutine_d__29__MoveNext (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ArenaLeverArm_<TurnOffCoroutine>d__29__MoveNext
               (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_GameObject_o *sourceObject;
  ArenaLeverArm_o *__this_00;
  Il2CppClass *__this_01;
  System_String_o *name;
  float fVar4;
  float fVar5;
  UnityEngine_Vector3_o value;
  UnityEngine_Quaternion_o value_00;
  UnityEngine_AI_NavMeshObstacle_o *pUStack_28;
  
  if ((bRam0000000002059fdb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<NavMeshObstacle>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam0000000002059fdb = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_00 == (ArenaLeverArm_o *)0x0) goto LAB_00e12f44;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_00 == (ArenaLeverArm_o *)0x0) goto LAB_00e12f44;
    (__this_00->fields)._canUse = false;
    (__this->fields)._elapsed_5__2 = 0.0;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) ||
       (pUVar3 = (__this_00->fields).target, pUVar3 == (UnityEngine_Transform_o *)0x0))
    goto LAB_00e12f44;
    __this_01 = pIVar2[5].klass;
    name = (__this_00->fields).soundUp;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0);
    if (__this_01 == (Il2CppClass *)0x0) goto LAB_00e12f44;
    AudioManager__Play((AudioManager_o *)__this_01,name,sourceObject,false,(MethodInfo *)0x0);
  }
  fVar4 = (__this->fields)._elapsed_5__2;
  fVar5 = (__this_00->fields)._durationLever;
  pUVar3 = UnityEngine_Component__get_transform
                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
  if (fVar4 < fVar5) {
    value_00 = UnityEngine_Quaternion__Slerp
                         ((__this_00->fields)._onPosition.fields,
                          (__this_00->fields)._offPosition.fields,
                          (__this->fields)._elapsed_5__2 / (__this_00->fields)._durationLever,
                          (MethodInfo *)0x0);
    if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation(pUVar3,value_00,(MethodInfo *)0x0);
      pUVar3 = (__this_00->fields).target;
      value = UnityEngine_Vector3__Slerp
                        ((__this_00->fields)._targetOnPosition.fields,
                         (__this_00->fields)._targetOffPosition.fields,
                         (__this->fields)._elapsed_5__2 / (__this_00->fields)._durationOff,
                         (MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_position(pUVar3,value,(MethodInfo *)0x0);
        fVar5 = (__this->fields)._elapsed_5__2;
        fVar4 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        (__this->fields)._elapsed_5__2 = fVar5 + fVar4;
        return true;
      }
    }
  }
  else if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_rotation
              (pUVar3,(UnityEngine_Quaternion_o)(__this_00->fields)._offPosition.fields,
               (MethodInfo *)0x0);
    pUVar3 = (__this_00->fields).target;
    (__this_00->fields)._canUse = true;
    if ((pUVar3 != (UnityEngine_Transform_o *)0x0) &&
       (UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)pUVar3,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8),
       pUStack_28 != (UnityEngine_AI_NavMeshObstacle_o *)0x0)) {
      UnityEngine_AI_NavMeshObstacle__set_carving(pUStack_28,false,(MethodInfo *)0x0);
      return false;
    }
  }
LAB_00e12f44:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE12F48 (file offset 0xE0EF48)
// il2cpp signature: Il2CppObject* ArenaLeverArm__TurnOffCoroutine_d__29__System_Collections_Generic_IEnumerator_System_Object__get_Current (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ArenaLeverArm_<TurnOffCoroutine>d__29__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$System.Collections.IEnumerator.Reset  @ VA 0xE12F50 (file offset 0xE0EF50)
// il2cpp signature: void ArenaLeverArm__TurnOffCoroutine_d__29__System_Collections_IEnumerator_Reset (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOffCoroutine>d__29__System_Collections_IEnumerator_Reset
               (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_ArenaLeverArm_<TurnOffCoroutine>d__29_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ArenaLeverArm.<TurnOffCoroutine>d__29$$System.Collections.IEnumerator.get_Current  @ VA 0xE12F88 (file offset 0xE0EF88)
// il2cpp signature: Il2CppObject* ArenaLeverArm__TurnOffCoroutine_d__29__System_Collections_IEnumerator_get_Current (ArenaLeverArm__TurnOffCoroutine_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ArenaLeverArm_<TurnOffCoroutine>d__29__System_Collections_IEnumerator_get_Current
          (ArenaLeverArm__TurnOffCoroutine_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$System.IDisposable.Dispose  @ VA 0xE12F90 (file offset 0xE0EF90)
// il2cpp signature: void ArenaLeverArm__TurnOnCoroutine_d__27__System_IDisposable_Dispose (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOnCoroutine>d__27__System_IDisposable_Dispose
               (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,MethodInfo *method)

{
  return;
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$MoveNext  @ VA 0xE12F94 (file offset 0xE0EF94)
// il2cpp signature: bool ArenaLeverArm__TurnOnCoroutine_d__27__MoveNext (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ArenaLeverArm_<TurnOnCoroutine>d__27__MoveNext
               (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_GameObject_o *sourceObject;
  long lVar4;
  ArenaLeverArm_o *__this_00;
  Il2CppClass *__this_01;
  System_String_o *name;
  float fVar5;
  float fVar6;
  UnityEngine_Vector3_o value;
  UnityEngine_Quaternion_o value_00;
  UnityEngine_AI_NavMeshObstacle_o *pUStack_28;
  
  if ((bRam0000000002059fdc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<NavMeshObstacle>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam0000000002059fdc = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_00 == (ArenaLeverArm_o *)0x0) goto LAB_00e131a4;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_00 == (ArenaLeverArm_o *)0x0) goto LAB_00e131a4;
    (__this_00->fields)._canUse = false;
    (__this->fields)._elapsed_5__2 = 0.0;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) ||
       (pUVar3 = (__this_00->fields).target, pUVar3 == (UnityEngine_Transform_o *)0x0))
    goto LAB_00e131a4;
    __this_01 = pIVar2[5].klass;
    name = (__this_00->fields).soundDown;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0);
    if (__this_01 == (Il2CppClass *)0x0) goto LAB_00e131a4;
    AudioManager__Play((AudioManager_o *)__this_01,name,sourceObject,false,(MethodInfo *)0x0);
  }
  fVar5 = (__this->fields)._elapsed_5__2;
  fVar6 = (__this_00->fields)._durationLever;
  pUVar3 = UnityEngine_Component__get_transform
                     ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
  if (fVar5 < fVar6) {
    value_00 = UnityEngine_Quaternion__Slerp
                         ((__this_00->fields)._offPosition.fields,
                          (__this_00->fields)._onPosition.fields,
                          (__this->fields)._elapsed_5__2 / (__this_00->fields)._durationLever,
                          (MethodInfo *)0x0);
    if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation(pUVar3,value_00,(MethodInfo *)0x0);
      pUVar3 = (__this_00->fields).target;
      value = UnityEngine_Vector3__Slerp
                        ((__this_00->fields)._targetOffPosition.fields,
                         (__this_00->fields)._targetOnPosition.fields,
                         (__this->fields)._elapsed_5__2 / (__this_00->fields)._durationOn,
                         (MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_position(pUVar3,value,(MethodInfo *)0x0);
        fVar6 = (__this->fields)._elapsed_5__2;
        fVar5 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        (__this->fields)._elapsed_5__2 = fVar6 + fVar5;
        return true;
      }
    }
  }
  else if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_rotation
              (pUVar3,(UnityEngine_Quaternion_o)(__this_00->fields)._onPosition.fields,
               (MethodInfo *)0x0);
    (__this_00->fields)._canUse = true;
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].monitor != (void *)0x0)) &&
       (lVar4 = *(long *)((long)pIVar2[4].monitor + 0x18), lVar4 != 0)) {
      if (*(char *)(lVar4 + 0x78) != '\0') {
        pUVar3 = (__this_00->fields).target;
        if ((pUVar3 == (UnityEngine_Transform_o *)0x0) ||
           (UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)pUVar3,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8),
           pUStack_28 == (UnityEngine_AI_NavMeshObstacle_o *)0x0)) goto LAB_00e131a4;
        UnityEngine_AI_NavMeshObstacle__set_carving(pUStack_28,true,(MethodInfo *)0x0);
      }
      return false;
    }
  }
LAB_00e131a4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE131A8 (file offset 0xE0F1A8)
// il2cpp signature: Il2CppObject* ArenaLeverArm__TurnOnCoroutine_d__27__System_Collections_Generic_IEnumerator_System_Object__get_Current (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ArenaLeverArm_<TurnOnCoroutine>d__27__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$System.Collections.IEnumerator.Reset  @ VA 0xE131B0 (file offset 0xE0F1B0)
// il2cpp signature: void ArenaLeverArm__TurnOnCoroutine_d__27__System_Collections_IEnumerator_Reset (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ArenaLeverArm_<TurnOnCoroutine>d__27__System_Collections_IEnumerator_Reset
               (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_ArenaLeverArm_<TurnOnCoroutine>d__27_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ArenaLeverArm.<TurnOnCoroutine>d__27$$System.Collections.IEnumerator.get_Current  @ VA 0xE131E8 (file offset 0xE0F1E8)
// il2cpp signature: Il2CppObject* ArenaLeverArm__TurnOnCoroutine_d__27__System_Collections_IEnumerator_get_Current (ArenaLeverArm__TurnOnCoroutine_d__27_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ArenaLeverArm_<TurnOnCoroutine>d__27__System_Collections_IEnumerator_get_Current
          (ArenaLeverArm__TurnOnCoroutine_d__27_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


