// Ghidra 11.4.2 decompilation of IL2CPP class FlashlightOnOff from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FlashlightOnOff$$OnTriggerEnter  @ VA 0xE43754 (file offset 0xE3F754)
// il2cpp signature: void FlashlightOnOff__OnTriggerEnter (FlashlightOnOff_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FlashlightOnOff__OnTriggerEnter
               (FlashlightOnOff_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  undefined8 *puVar3;
  Player_o *__this_00;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a242 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a242 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].monitor != (void *)0x0)) {
      __this_00 = *(Player_o **)((long)pIVar2[3].monitor + 0x18);
      if ((__this->fields).turnOnWhenInside == false) {
        if (__this_00 != (Player_o *)0x0) {
          bVar1 = Player__HaveFlashlight(__this_00,(MethodInfo *)0x0);
          if (!bVar1) {
            return;
          }
          if ((__this_00->fields)._FlashlightOn_k__BackingField == false) {
            return;
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_01 = (EventManager_o *)func_0x00e52d2c(0);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
            puVar3 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68);
            goto LAB_00e43914;
          }
        }
      }
      else if (__this_00 != (Player_o *)0x0) {
        bVar1 = Player__HaveFlashlight(__this_00,(MethodInfo *)0x0);
        if (!bVar1) {
          return;
        }
        if ((__this_00->fields)._FlashlightOn_k__BackingField != false) {
          return;
        }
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
        __this_01 = (EventManager_o *)**(long **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
          puVar3 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
LAB_00e43914:
          EventManager__SendEvent(__this_01,(System_String_o *)*puVar3,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FlashlightOnOff$$OnTriggerExit  @ VA 0xE4393C (file offset 0xE3F93C)
// il2cpp signature: void FlashlightOnOff__OnTriggerExit (FlashlightOnOff_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FlashlightOnOff__OnTriggerExit
               (FlashlightOnOff_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  undefined8 *puVar3;
  Player_o *__this_00;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a243 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a243 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].monitor != (void *)0x0)) {
      __this_00 = *(Player_o **)((long)pIVar2[3].monitor + 0x18);
      if ((__this->fields).turnOnWhenInside == false) {
        if (__this_00 != (Player_o *)0x0) {
          bVar1 = Player__HaveFlashlight(__this_00,(MethodInfo *)0x0);
          if (!bVar1) {
            return;
          }
          if ((__this_00->fields)._FlashlightOn_k__BackingField != false) {
            return;
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_01 = (EventManager_o *)func_0x00e52d2c(0);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
            puVar3 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
            goto LAB_00e43b08;
          }
        }
      }
      else if (__this_00 != (Player_o *)0x0) {
        bVar1 = Player__HaveFlashlight(__this_00,(MethodInfo *)0x0);
        if (!bVar1) {
          return;
        }
        if ((__this_00->fields)._FlashlightOn_k__BackingField == false) {
          return;
        }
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
        __this_01 = (EventManager_o *)**(long **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
          puVar3 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68);
LAB_00e43b08:
          EventManager__SendEvent(__this_01,(System_String_o *)*puVar3,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== FlashlightOnOff$$.ctor  @ VA 0xE43B24 (file offset 0xE3FB24)
// il2cpp signature: void FlashlightOnOff___ctor (FlashlightOnOff_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FlashlightOnOff___ctor(FlashlightOnOff_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


