// Ghidra 11.4.2 decompilation of IL2CPP class Teleport from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Teleport$$LocalMove  @ VA 0xE3F244 (file offset 0xE3B244)
// il2cpp signature: void Teleport__LocalMove (UnityEngine_GameObject_o* gameObject, UnityEngine_GameObject_o* from, UnityEngine_GameObject_o* to, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Teleport__LocalMove(UnityEngine_GameObject_o *gameObject,UnityEngine_GameObject_o *from,
                        UnityEngine_GameObject_o *to,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_Vector3_o value;
  UnityEngine_Object_o *pUStack_58;
  
  if ((bRam000000000205a27d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<CharacterController>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a27d = 1;
  }
  if (gameObject != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (gameObject,(MethodInfo_F2A0E4 *)&pUStack_58);
    pUVar2 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      pUVar2 = UnityEngine_Transform__get_parent(pUVar2,(MethodInfo *)0x0);
      pUVar3 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
      if ((from != (UnityEngine_GameObject_o *)0x0) &&
         (pUVar4 = UnityEngine_GameObject__get_transform(from,(MethodInfo *)0x0),
         pUVar3 != (UnityEngine_Transform_o *)0x0)) {
        UnityEngine_Transform__SetParent(pUVar3,pUVar4,(MethodInfo *)0x0);
        pUVar3 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
          value = UnityEngine_Transform__get_localPosition(pUVar3,(MethodInfo *)0x0);
          pUVar3 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
          if ((to != (UnityEngine_GameObject_o *)0x0) &&
             (pUVar4 = UnityEngine_GameObject__get_transform(to,(MethodInfo *)0x0),
             pUVar3 != (UnityEngine_Transform_o *)0x0)) {
            UnityEngine_Transform__SetParent(pUVar3,pUVar4,(MethodInfo *)0x0);
            if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            bVar1 = UnityEngine_Object__op_Inequality
                              (pUStack_58,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
            if (bVar1) {
              if (pUStack_58 == (UnityEngine_Object_o *)0x0) goto LAB_00e3f438;
              UnityEngine_Collider__set_enabled
                        ((UnityEngine_Collider_o *)pUStack_58,false,(MethodInfo *)0x0);
            }
            pUVar3 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
            if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
              UnityEngine_Transform__set_localPosition(pUVar3,value,(MethodInfo *)0x0);
              if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              bVar1 = UnityEngine_Object__op_Inequality
                                (pUStack_58,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
              if (bVar1) {
                if (pUStack_58 == (UnityEngine_Object_o *)0x0) goto LAB_00e3f438;
                UnityEngine_Collider__set_enabled
                          ((UnityEngine_Collider_o *)pUStack_58,true,(MethodInfo *)0x0);
              }
              pUVar3 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
              if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
                UnityEngine_Transform__SetParent(pUVar3,pUVar2,(MethodInfo *)0x0);
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e3f438:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Teleport$$Move  @ VA 0xE3FC34 (file offset 0xE3BC34)
// il2cpp signature: void Teleport__Move (UnityEngine_GameObject_o* gameObject, UnityEngine_GameObject_o* from, UnityEngine_GameObject_o* to, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Teleport__Move(UnityEngine_GameObject_o *gameObject,UnityEngine_GameObject_o *from,
                   UnityEngine_GameObject_o *to,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Transform_o *__this;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o UVar5;
  UnityEngine_Vector3_o value;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a27b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<CharacterController>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a27b = 1;
  }
  if (gameObject != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (gameObject,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (from != (UnityEngine_GameObject_o *)0x0) {
      pUVar2 = UnityEngine_GameObject__get_transform(from,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
        UVar3 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
        if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
          UVar4 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          bVar1 = UnityEngine_Object__op_Inequality
                            (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
          if (bVar1) {
            if (pUStack_28 == (UnityEngine_Object_o *)0x0) goto LAB_00e3fdd8;
            UnityEngine_Collider__set_enabled
                      ((UnityEngine_Collider_o *)pUStack_28,false,(MethodInfo *)0x0);
          }
          pUVar2 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
          if ((to != (UnityEngine_GameObject_o *)0x0) &&
             (__this = UnityEngine_GameObject__get_transform(to,(MethodInfo *)0x0),
             __this != (UnityEngine_Transform_o *)0x0)) {
            UVar5 = UnityEngine_Transform__get_position(__this,(MethodInfo *)0x0);
            if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
              value.fields.y = UVar5.fields.y - (UVar3.fields.y - UVar4.fields.y);
              value.fields.x = UVar5.fields.x - (UVar3.fields.x - UVar4.fields.x);
              value.fields.z = UVar5.fields.z - (UVar3.fields.z - UVar4.fields.z);
              UnityEngine_Transform__set_position(pUVar2,value,(MethodInfo *)0x0);
              if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              bVar1 = UnityEngine_Object__op_Inequality
                                (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
              if (bVar1) {
                if (pUStack_28 == (UnityEngine_Object_o *)0x0) goto LAB_00e3fdd8;
                UnityEngine_Collider__set_enabled
                          ((UnityEngine_Collider_o *)pUStack_28,true,(MethodInfo *)0x0);
              }
              return;
            }
          }
        }
      }
    }
  }
LAB_00e3fdd8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Teleport$$Move  @ VA 0xE3FDDC (file offset 0xE3BDDC)
// il2cpp signature: void Teleport__Move (UnityEngine_GameObject_o* gameObject, UnityEngine_GameObject_o* from, UnityEngine_GameObject_o* to, UnityEngine_Vector3_o invert, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Teleport__Move(UnityEngine_GameObject_o *gameObject,UnityEngine_GameObject_o *from,
                   UnityEngine_GameObject_o *to,UnityEngine_Vector3_o invert,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Transform_o *__this;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o UVar5;
  UnityEngine_Vector3_o value;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a27c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<CharacterController>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a27c = 1;
  }
  if (gameObject != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (gameObject,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (from != (UnityEngine_GameObject_o *)0x0) {
      pUVar2 = UnityEngine_GameObject__get_transform(from,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
        UVar3 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
        if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
          UVar4 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          bVar1 = UnityEngine_Object__op_Inequality
                            (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
          if (bVar1) {
            if (pUStack_28 == (UnityEngine_Object_o *)0x0) goto LAB_00e3ffb0;
            UnityEngine_Collider__set_enabled
                      ((UnityEngine_Collider_o *)pUStack_28,false,(MethodInfo *)0x0);
          }
          pUVar2 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
          if ((to != (UnityEngine_GameObject_o *)0x0) &&
             (__this = UnityEngine_GameObject__get_transform(to,(MethodInfo *)0x0),
             __this != (UnityEngine_Transform_o *)0x0)) {
            UVar5 = UnityEngine_Transform__get_position(__this,(MethodInfo *)0x0);
            if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
              value.fields.y = UVar5.fields.y - invert.fields.y * (UVar3.fields.y - UVar4.fields.y);
              value.fields.x = UVar5.fields.x - invert.fields.x * (UVar3.fields.x - UVar4.fields.x);
              value.fields.z = UVar5.fields.z - invert.fields.z * (UVar3.fields.z - UVar4.fields.z);
              UnityEngine_Transform__set_position(pUVar2,value,(MethodInfo *)0x0);
              if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              bVar1 = UnityEngine_Object__op_Inequality
                                (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
              if (bVar1) {
                if (pUStack_28 == (UnityEngine_Object_o *)0x0) goto LAB_00e3ffb0;
                UnityEngine_Collider__set_enabled
                          ((UnityEngine_Collider_o *)pUStack_28,true,(MethodInfo *)0x0);
              }
              return;
            }
          }
        }
      }
    }
  }
LAB_00e3ffb0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Teleport$$Move  @ VA 0xE48C60 (file offset 0xE44C60)
// il2cpp signature: void Teleport__Move (UnityEngine_GameObject_o* gameObject, UnityEngine_Vector3_o destination, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Teleport__Move(UnityEngine_GameObject_o *gameObject,UnityEngine_Vector3_o destination,
                   MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *__this;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_Object_o *pUStack_38;
  
  if ((bRam000000000205a27e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<CharacterController>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a27e = 1;
  }
  if (gameObject != (UnityEngine_GameObject_o *)0x0) {
    UVar2 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (gameObject,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar2.monitor);
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      (pUStack_38,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      if (pUStack_38 == (UnityEngine_Object_o *)0x0) goto LAB_00e48d7c;
      UnityEngine_Collider__set_enabled
                ((UnityEngine_Collider_o *)pUStack_38,false,(MethodInfo *)0x0);
    }
    __this = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
    if (__this != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_position(__this,destination,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        (pUStack_38,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (bVar1) {
        if (pUStack_38 == (UnityEngine_Object_o *)0x0) goto LAB_00e48d7c;
        UnityEngine_Collider__set_enabled
                  ((UnityEngine_Collider_o *)pUStack_38,true,(MethodInfo *)0x0);
      }
      return;
    }
  }
LAB_00e48d7c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


