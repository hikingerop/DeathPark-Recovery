// Ghidra 11.4.2 decompilation of IL2CPP class Coridor from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Coridor$$OnTriggerStay  @ VA 0xE3F868 (file offset 0xE3B868)
// il2cpp signature: void Coridor__OnTriggerStay (Coridor_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Coridor__OnTriggerStay(Coridor_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_c *__this_00;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  TriggerOnEnterFive_o *pTVar2;
  UnityEngine_GameObject_o *pUVar3;
  long lVar4;
  UnityEngine_Object_o *x;
  float fVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  UnityEngine_Vector3_o invert;
  UnityEngine_Quaternion_o UVar7;
  UnityEngine_Quaternion_o UVar8;
  UnityEngine_Quaternion_o UVar9;
  Il2CppMethodPointer pIStack_38;
  
  __this_00 = (UnityEngine_GameObject_c *)__this;
  if ((bRam000000000205a20f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Coridor>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8314);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7823);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3946);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15814);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    __this_00 = (UnityEngine_GameObject_c *)
                il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7822);
    bRam000000000205a20f = 1;
  }
  if ((collider != (UnityEngine_Collider_o *)0x0) &&
     (__this_00 = (UnityEngine_GameObject_c *)
                  UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)collider,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_GameObject_c *)0x0)) {
    method_00 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag
                      ((UnityEngine_GameObject_o *)__this_00,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      bVar1 = Coridor__СheckVisible
                        ((Coridor_o *)(ulong)bVar1,(__this->fields).doorCoridorThis,method_00);
      if ((!bVar1) &&
         (bVar1 = Coridor__СheckVisible
                            ((Coridor_o *)(ulong)bVar1,(__this->fields).enterPlace,method_00),
         !bVar1)) {
        if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        UnityEngine_Debug__Log(_StringLiteral_15814,(MethodInfo *)0x0);
        __this_00 = (UnityEngine_GameObject_c *)(__this->fields).triggerOnEnterFive;
        if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
          __this_00 = (UnityEngine_GameObject_c *)
                      UnityEngine_MonoBehaviour__StartCoroutine
                                ((UnityEngine_MonoBehaviour_o *)__this_00,_StringLiteral_7822,
                                 (MethodInfo *)0x0);
          pTVar2 = (__this->fields).triggerOnEnterFive;
          if (pTVar2 != (TriggerOnEnterFive_o *)0x0) {
            bVar1 = System_String__op_Equality
                              ((__this->fields).currentCoridorName,(pTVar2->fields).currentCoridor,
                               (MethodInfo *)0x0);
            __this_00 = (UnityEngine_GameObject_c *)
                        Singleton<object>__get_Instance
                                  (_Method_Singleton<GameManager>_get_Instance__);
            if (bVar1) {
              if (((__this_00 != (UnityEngine_GameObject_c *)0x0) &&
                  (pUVar3 = *(UnityEngine_GameObject_o **)&(__this_00->_1).this_arg.bits,
                  pUVar3 != (UnityEngine_GameObject_o *)0x0)) &&
                 (__this_00 = pUVar3[1].klass, __this_00 != (UnityEngine_GameObject_c *)0x0)) {
                pUVar3 = UnityEngine_Component__get_gameObject
                                   ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                Teleport__Move(pUVar3,(__this->fields).thisCoridor,(__this->fields).nextCoridor,
                               in_x3);
                __this_00 = (UnityEngine_GameObject_c *)
                            Singleton<object>__get_Instance
                                      (_Method_Singleton<GameManager>_get_Instance__);
                if (((__this_00 != (UnityEngine_GameObject_c *)0x0) &&
                    (lVar4 = *(long *)&(__this_00->_1).this_arg.bits, lVar4 != 0)) &&
                   (__this_00 = *(UnityEngine_GameObject_c **)(lVar4 + 0x18),
                   __this_00 != (UnityEngine_GameObject_c *)0x0)) {
                  __this_00 = (UnityEngine_GameObject_c *)
                              UnityEngine_Component__get_transform
                                        ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                  lVar4 = _DAT_01edfdb0;
                  pTVar2 = (__this->fields).triggerOnEnterFive;
                  if (pTVar2 != (TriggerOnEnterFive_o *)0x0) {
                    (pTVar2->fields).currentCoridor = (__this->fields).nextCoridorName;
                    x = (UnityEngine_Object_o *)(__this->fields).nextCoridorTrigger;
                    if (*(int *)(lVar4 + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    bVar1 = UnityEngine_Object__op_Inequality
                                      (x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
                    if (!bVar1) {
                      return;
                    }
                    __this_00 = (UnityEngine_GameObject_c *)(__this->fields).nextCoridorTrigger;
                    if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
                      pTVar2 = (__this->fields).triggerOnEnterFive;
                      UVar6 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                        ((UnityEngine_GameObject_o *)__this_00,
                                         (MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
                      __this_00 = (UnityEngine_GameObject_c *)UVar6.klass;
                      if ((pIStack_38 != (Il2CppMethodPointer)0x0) &&
                         (pTVar2 != (TriggerOnEnterFive_o *)0x0)) {
                        (pTVar2->fields).doorOnRightExit =
                             *(UnityEngine_GameObject_o **)(pIStack_38 + 0x20);
                        __this_00 = (UnityEngine_GameObject_c *)(__this->fields).nextCoridorTrigger;
                        if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
                          pTVar2 = (__this->fields).triggerOnEnterFive;
                          UVar6 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                            ((UnityEngine_GameObject_o *)__this_00,
                                             (MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
                          __this_00 = (UnityEngine_GameObject_c *)UVar6.klass;
                          if ((pIStack_38 != (Il2CppMethodPointer)0x0) &&
                             (pTVar2 != (TriggerOnEnterFive_o *)0x0)) {
                            (pTVar2->fields).doorHoleOnRightExit =
                                 *(UnityEngine_GameObject_o **)(pIStack_38 + 0x28);
                            __this_00 = (UnityEngine_GameObject_c *)
                                        (__this->fields).triggerOnEnterFive;
                            if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
                              UnityEngine_MonoBehaviour__StartCoroutine
                                        ((UnityEngine_MonoBehaviour_o *)__this_00,
                                         _StringLiteral_8314,
                                         (Il2CppObject *)(__this->fields).nextGraffity,
                                         (MethodInfo *)0x0);
                              __this_00 = (UnityEngine_GameObject_c *)
                                          (__this->fields).triggerOnEnterFive;
                              if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
                                UnityEngine_MonoBehaviour__StartCoroutine
                                          ((UnityEngine_MonoBehaviour_o *)__this_00,
                                           _StringLiteral_3946,(MethodInfo *)0x0);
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
            else if (((__this_00 != (UnityEngine_GameObject_c *)0x0) &&
                     (pUVar3 = *(UnityEngine_GameObject_o **)&(__this_00->_1).this_arg.bits,
                     pUVar3 != (UnityEngine_GameObject_o *)0x0)) &&
                    (__this_00 = pUVar3[1].klass, __this_00 != (UnityEngine_GameObject_c *)0x0)) {
              pUVar3 = UnityEngine_Component__get_gameObject
                                 ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
              invert.fields.z = (__this->fields).invertZ;
              invert.fields.x = (__this->fields).invertX;
              invert.fields.y = 1.0;
              Teleport__Move(pUVar3,(__this->fields).thisCoridor,
                             (__this->fields).coridorToSecondRoom,invert,in_x3);
              __this_00 = (UnityEngine_GameObject_c *)
                          Singleton<object>__get_Instance
                                    (_Method_Singleton<GameManager>_get_Instance__);
              if (((__this_00 != (UnityEngine_GameObject_c *)0x0) &&
                  (lVar4 = *(long *)&(__this_00->_1).this_arg.bits, lVar4 != 0)) &&
                 ((__this_00 = *(UnityEngine_GameObject_c **)(lVar4 + 0x18),
                  __this_00 != (UnityEngine_GameObject_c *)0x0 &&
                  (__this_00 = (UnityEngine_GameObject_c *)
                               UnityEngine_Component__get_transform
                                         ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
                  __this_00 != (UnityEngine_GameObject_c *)0x0)))) {
                UVar7 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                UVar8 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                fVar5 = (__this->fields).rotateY;
                UVar9 = UnityEngine_Transform__get_rotation
                                  ((UnityEngine_Transform_o *)__this_00,(MethodInfo *)0x0);
                UnityEngine_Transform__Rotate
                          ((UnityEngine_Transform_o *)__this_00,UVar7.fields.x,
                           UVar8.fields.y + fVar5,UVar9.fields.z,(MethodInfo *)0x0);
                __this_00 = (UnityEngine_GameObject_c *)(__this->fields).triggerOnEnterFive;
                if (__this_00 != (UnityEngine_GameObject_c *)0x0) {
                  UnityEngine_MonoBehaviour__StartCoroutine
                            ((UnityEngine_MonoBehaviour_o *)__this_00,_StringLiteral_7823,
                             (MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
        goto LAB_00e3fbd0;
      }
    }
    return;
  }
LAB_00e3fbd0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== Coridor$$СheckVisible  @ VA 0xE3FBD4 (file offset 0xE3BBD4)
// il2cpp signature: bool Coridor___heckVisible (Coridor_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Coridor__СheckVisible(Coridor_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a210 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a210 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
    bVar1 = PlayerManager__СheckVisible
                      ((PlayerManager_o *)pIVar2[3].monitor,target,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Coridor$$.ctor  @ VA 0xE3FFB4 (file offset 0xE3BFB4)
// il2cpp signature: void Coridor___ctor (Coridor_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Coridor___ctor(Coridor_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


