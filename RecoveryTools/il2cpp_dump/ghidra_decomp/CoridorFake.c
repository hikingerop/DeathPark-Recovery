// Ghidra 11.4.2 decompilation of IL2CPP class CoridorFake from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CoridorFake$$OnTriggerStay  @ VA 0xE3FFBC (file offset 0xE3BFBC)
// il2cpp signature: void CoridorFake__OnTriggerStay (CoridorFake_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CoridorFake__OnTriggerStay
               (CoridorFake_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  UnityEngine_Component_o *pUVar4;
  UnityEngine_Transform_o *__this_00;
  TriggerOnEnterFive_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  float fVar5;
  UnityEngine_Vector3_o invert;
  UnityEngine_Quaternion_o UVar6;
  UnityEngine_Quaternion_o UVar7;
  UnityEngine_Quaternion_o UVar8;
  
  if ((bRam000000000205a211 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7823);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a211 = 1;
  }
  if ((collider != (UnityEngine_Collider_o *)0x0) &&
     (pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)collider,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    method_00 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar2,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      bVar1 = CoridorFake__СheckVisible
                        ((CoridorFake_o *)(ulong)bVar1,(__this->fields).doorCoridorThis,method_00);
      if ((!bVar1) &&
         (bVar1 = CoridorFake__СheckVisible
                            ((CoridorFake_o *)(ulong)bVar1,(__this->fields).enterPlace,method_00),
         !bVar1)) {
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 != (Il2CppObject *)0x0) &&
           ((pIVar3[3].monitor != (void *)0x0 &&
            (pUVar4 = *(UnityEngine_Component_o **)((long)pIVar3[3].monitor + 0x18),
            pUVar4 != (UnityEngine_Component_o *)0x0)))) {
          pUVar2 = UnityEngine_Component__get_gameObject(pUVar4,(MethodInfo *)0x0);
          invert.fields.z = (__this->fields).invertZ;
          invert.fields.x = (__this->fields).invertX;
          invert.fields.y = 1.0;
          Teleport__Move(pUVar2,(__this->fields).thisCoridor,(__this->fields).coridorToSecondRoom,
                         invert,in_x3);
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 != (Il2CppObject *)0x0) &&
             (((pIVar3[3].monitor != (void *)0x0 &&
               (pUVar4 = *(UnityEngine_Component_o **)((long)pIVar3[3].monitor + 0x18),
               pUVar4 != (UnityEngine_Component_o *)0x0)) &&
              (__this_00 = UnityEngine_Component__get_transform(pUVar4,(MethodInfo *)0x0),
              __this_00 != (UnityEngine_Transform_o *)0x0)))) {
            UVar6 = UnityEngine_Transform__get_rotation(__this_00,(MethodInfo *)0x0);
            UVar7 = UnityEngine_Transform__get_rotation(__this_00,(MethodInfo *)0x0);
            fVar5 = (__this->fields).rotateY;
            UVar8 = UnityEngine_Transform__get_rotation(__this_00,(MethodInfo *)0x0);
            UnityEngine_Transform__Rotate
                      (__this_00,UVar6.fields.x,UVar7.fields.y + fVar5,UVar8.fields.z,
                       (MethodInfo *)0x0);
            __this_01 = (__this->fields).triggerOnEnterFive;
            if (__this_01 != (TriggerOnEnterFive_o *)0x0) {
              UnityEngine_MonoBehaviour__StartCoroutine
                        ((UnityEngine_MonoBehaviour_o *)__this_01,_StringLiteral_7823,
                         (MethodInfo *)0x0);
              return;
            }
          }
        }
        goto LAB_00e40138;
      }
    }
    return;
  }
LAB_00e40138:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CoridorFake$$СheckVisible  @ VA 0xE4013C (file offset 0xE3C13C)
// il2cpp signature: bool CoridorFake___heckVisible (CoridorFake_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CoridorFake__СheckVisible
               (CoridorFake_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a212 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a212 = 1;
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



// ===== CoridorFake$$.ctor  @ VA 0xE4019C (file offset 0xE3C19C)
// il2cpp signature: void CoridorFake___ctor (CoridorFake_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CoridorFake___ctor(CoridorFake_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


