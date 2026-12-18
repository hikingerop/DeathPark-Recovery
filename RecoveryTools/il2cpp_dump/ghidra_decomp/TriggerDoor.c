// Ghidra 11.4.2 decompilation of IL2CPP class TriggerDoor from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TriggerDoor$$OnTriggerStay  @ VA 0xE31488 (file offset 0xE2D488)
// il2cpp signature: void TriggerDoor__OnTriggerStay (TriggerDoor_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor__OnTriggerStay
               (TriggerDoor_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  Il2CppObject *__this_00;
  UnityEngine_Transform_o *pUVar4;
  Door_o *pDVar5;
  Il2CppObject *pIVar6;
  System_Action_o *action;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *pMVar7;
  Il2CppClass *__this_01;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  undefined8 in_d1;
  undefined4 uVar13;
  undefined8 uVar12;
  float fVar14;
  float fVar15;
  undefined8 uVar16;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar17;
  UnityEngine_Vector3_o UVar18;
  UnityEngine_Vector3_o UVar19;
  UnityEngine_Object_o *pUStack_58;
  
  uVar13 = (undefined4)((ulong)in_d1 >> 0x20);
  if ((bRam000000000205a15d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Enemy>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_TriggerDoor_<>c__DisplayClass1_0_<OnTriggerStay>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&TriggerDoor_<>c__DisplayClass1_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10244);
    bRam000000000205a15d = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_TriggerDoor_<>c__DisplayClass1_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if ((__this_00 != (Il2CppObject *)0x0) &&
     (__this_00[1].klass = (Il2CppClass *)__this, other != (UnityEngine_Collider_o *)0x0)) {
    UVar17 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                       ((UnityEngine_Component_o *)other,(MethodInfo_F0B840 *)&pUStack_58);
    lVar2 = _DAT_01edfdb0;
    iVar1 = *(int *)(_DAT_01edfdb0 + 0xe4);
    __this_00[1].monitor = pUStack_58;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init(lVar2,UVar17.monitor);
    }
    bVar3 = UnityEngine_Object__op_Inequality
                      (pUStack_58,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (!bVar3) {
      return;
    }
    if (((UnityEngine_Component_o *)__this_00[1].monitor != (UnityEngine_Component_o *)0x0) &&
       (pUVar4 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this_00[1].monitor,(MethodInfo *)0x0),
       pUVar4 != (UnityEngine_Transform_o *)0x0)) {
      UVar18 = UnityEngine_Transform__get_forward(pUVar4,(MethodInfo *)0x0);
      fVar10 = UVar18.fields.z;
      fVar11 = UVar18.fields.y;
      fVar8 = UVar18.fields.x;
      pUVar4 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar4 != (UnityEngine_Transform_o *)0x0) {
        UVar18 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
        if ((Enemy_o *)__this_00[1].monitor != (Enemy_o *)0x0) {
          UVar19 = Enemy__get_Position((Enemy_o *)__this_00[1].monitor,(MethodInfo *)0x0);
          pMVar7 = extraout_x1;
          if (cRam000000000205a1e2 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata
                      (UVar19.fields.x,CONCAT44(uVar13,UVar19.fields.y),&DAT_01edf6c8);
            cRam000000000205a1e2 = '\x01';
            pMVar7 = extraout_x1_00;
          }
          fVar14 = UVar18.fields.x - UVar19.fields.x;
          fVar15 = UVar18.fields.z - UVar19.fields.z;
          if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
            pMVar7 = extraout_x1_01;
          }
          fVar9 = SQRT(fVar15 * fVar15 + fVar14 * fVar14);
          if (fVar9 <= 1e-05) {
            if (cRam000000000205a1e6 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
              cRam000000000205a1e6 = '\x01';
              pMVar7 = extraout_x1_02;
            }
            uVar16 = **(undefined8 **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
            fVar15 = *(float *)(*(undefined8 **)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 1);
          }
          else {
            fVar15 = fVar15 / fVar9;
            uVar16 = CONCAT44(0.0 / fVar9,fVar14 / fVar9);
          }
          if (cRam000000000205a1e2 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
            cRam000000000205a1e2 = '\x01';
            pMVar7 = extraout_x1_03;
          }
          if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
            pMVar7 = extraout_x1_04;
          }
          fVar14 = SQRT(fVar10 * fVar10 + fVar8 * fVar8 + fVar11 * fVar11);
          if (fVar14 <= 1e-05) {
            if (cRam000000000205a1e6 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
              cRam000000000205a1e6 = '\x01';
              pMVar7 = extraout_x1_05;
            }
            uVar12 = **(undefined8 **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
            fVar10 = *(float *)(*(undefined8 **)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 1);
          }
          else {
            fVar10 = fVar10 / fVar14;
            uVar12 = CONCAT44(fVar11 / fVar14,fVar8 / fVar14);
          }
          if (fVar15 * fVar10 +
              (float)uVar16 * (float)uVar12 +
              (float)((ulong)uVar16 >> 0x20) * (float)((ulong)uVar12 >> 0x20) < 0.9) {
            return;
          }
          pDVar5 = (__this->fields).door;
          if (pDVar5 != (Door_o *)0x0) {
            bVar3 = Door__get_IsOpen(pDVar5,pMVar7);
            if (bVar3) {
              return;
            }
            if ((Enemy_o *)__this_00[1].monitor != (Enemy_o *)0x0) {
              pMVar7 = (MethodInfo *)0x0;
              Enemy__set_IsStopped((Enemy_o *)__this_00[1].monitor,true,(MethodInfo *)0x0);
              pDVar5 = (__this->fields).door;
              if (pDVar5 != (Door_o *)0x0) {
                if ((pDVar5->fields).Locked == false) {
LAB_00e317f8:
                  Door__Operate(pDVar5,(Enemy_o *)__this_00[1].monitor,pMVar7);
                  action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                  System_Action___ctor();
                  MonoBehaviourExtention__Invoke
                            ((UnityEngine_MonoBehaviour_o *)__this,action,0.5,(MethodInfo *)0x0);
                  return;
                }
                pIVar6 = Singleton<object>__get_Instance
                                   (_Method_Singleton<GameManager>_get_Instance__);
                if ((pIVar6 != (Il2CppObject *)0x0) &&
                   ((UnityEngine_Component_o *)__this_00[1].monitor !=
                    (UnityEngine_Component_o *)0x0)) {
                  __this_01 = pIVar6[5].klass;
                  pMVar7 = (MethodInfo *)
                           UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)__this_00[1].monitor,
                                      (MethodInfo *)0x0);
                  if (__this_01 != (Il2CppClass *)0x0) {
                    AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_10244,
                                       (UnityEngine_GameObject_o *)pMVar7,false,(MethodInfo *)0x0);
                    pDVar5 = (__this->fields).door;
                    if (pDVar5 != (Door_o *)0x0) goto LAB_00e317f8;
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



// ===== TriggerDoor.<>c__DisplayClass1_0$$.ctor  @ VA 0xE31864 (file offset 0xE2D864)
// il2cpp signature: void TriggerDoor___c__DisplayClass1_0___ctor (TriggerDoor___c__DisplayClass1_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor_<>c__DisplayClass1_0___ctor
               (TriggerDoor___c__DisplayClass1_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TriggerDoor$$SetActiveEnemy  @ VA 0xE3186C (file offset 0xE2D86C)
// il2cpp signature: void TriggerDoor__SetActiveEnemy (TriggerDoor_o* __this, Enemy_o* enemy, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor__SetActiveEnemy
               (TriggerDoor_o *__this,Enemy_o *enemy,bool isActive,MethodInfo *method)

{
  if (enemy != (Enemy_o *)0x0) {
    Enemy__set_IsStopped(enemy,(bool)((isActive ^ 0xffU) & 1),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerDoor$$OnTriggerExit  @ VA 0xE3188C (file offset 0xE2D88C)
// il2cpp signature: void TriggerDoor__OnTriggerExit (TriggerDoor_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor__OnTriggerExit
               (TriggerDoor_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  Door_o *pDVar2;
  Il2CppObject *pIVar3;
  MethodInfo *method_00;
  MethodInfo *method_01;
  Il2CppClass *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Enemy_o *pEStack_28;
  
  if ((bRam000000000205a15e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Enemy>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10244);
    bRam000000000205a15e = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    UVar4 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)other,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar4.monitor);
    }
    method_01 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pEStack_28,(UnityEngine_Object_o *)0x0,
                       (MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pDVar2 = (__this->fields).door;
    if (pDVar2 != (Door_o *)0x0) {
      bVar1 = Door__get_IsOpen(pDVar2,method_00);
      if (!bVar1) {
        return;
      }
      pDVar2 = (__this->fields).door;
      if (pDVar2 != (Door_o *)0x0) {
        if ((pDVar2->fields).Locked == false) {
LAB_00e319a4:
          Door__Operate(pDVar2,pEStack_28,method_01);
          return;
        }
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 != (Il2CppObject *)0x0) && (pEStack_28 != (Enemy_o *)0x0)) {
          __this_00 = pIVar3[5].klass;
          method_01 = (MethodInfo *)
                      UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)pEStack_28,(MethodInfo *)0x0);
          if (__this_00 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_10244,
                               (UnityEngine_GameObject_o *)method_01,false,(MethodInfo *)0x0);
            pDVar2 = (__this->fields).door;
            if (pDVar2 != (Door_o *)0x0) goto LAB_00e319a4;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerDoor$$.ctor  @ VA 0xE319C0 (file offset 0xE2D9C0)
// il2cpp signature: void TriggerDoor___ctor (TriggerDoor_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor___ctor(TriggerDoor_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TriggerDoor.<>c__DisplayClass1_0$$<OnTriggerStay>b__0  @ VA 0xE319C8 (file offset 0xE2D9C8)
// il2cpp signature: void TriggerDoor___c__DisplayClass1_0___OnTriggerStay_b__0 (TriggerDoor___c__DisplayClass1_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerDoor_<>c__DisplayClass1_0__<OnTriggerStay>b__0
               (TriggerDoor___c__DisplayClass1_0_o *__this,MethodInfo *method)

{
  Enemy_o *__this_00;
  
  if (((__this->fields).__4__this != (TriggerDoor_o *)0x0) &&
     (__this_00 = (__this->fields).enemy, __this_00 != (Enemy_o *)0x0)) {
    Enemy__set_IsStopped(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


