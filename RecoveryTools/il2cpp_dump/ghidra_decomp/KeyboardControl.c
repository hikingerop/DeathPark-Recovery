// Ghidra 11.4.2 decompilation of IL2CPP class KeyboardControl from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== KeyboardControl$$Update  @ VA 0xE58A18 (file offset 0xE54A18)
// il2cpp signature: void KeyboardControl__Update (KeyboardControl_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void KeyboardControl__Update(KeyboardControl_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  MethodInfo *in_x2;
  long lVar3;
  EventManager_o *pEVar4;
  
  if ((bRam000000000205a2f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2f9 = 1;
  }
  bVar1 = UnityEngine_Input__GetKeyDown(0x69,(MethodInfo *)0x0);
  if (bVar1) {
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
    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar3 == 0) || (pEVar4 == (EventManager_o *)0x0)) goto LAB_00e58d94;
    EventManager__SendEvent(pEVar4,*(System_String_o **)(lVar3 + 0x20),in_x2);
  }
  bVar1 = UnityEngine_Input__GetKeyDown(0x71,(MethodInfo *)0x0);
  if (bVar1) {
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
    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (pEVar4 == (EventManager_o *)0x0))
    goto LAB_00e58d94;
    EventManager__SendEvent
              (pEVar4,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48),in_x2);
  }
  bVar1 = UnityEngine_Input__GetKeyDown(0x132,(MethodInfo *)0x0);
  if (bVar1) {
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
    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (pEVar4 == (EventManager_o *)0x0))
    goto LAB_00e58d94;
    EventManager__SendEvent
              (pEVar4,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30),in_x2);
  }
  bVar1 = UnityEngine_Input__GetKeyDown(0x7a,(MethodInfo *)0x0);
  if (bVar1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 == (Il2CppObject *)0x0) goto LAB_00e58d94;
    if (*(char *)&pIVar2[2].klass == '\0') {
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
      pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (pEVar4 == (EventManager_o *)0x0))
      goto LAB_00e58d94;
      EventManager__SendEvent
                (pEVar4,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58),in_x2);
    }
    else {
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 == (Il2CppObject *)0x0) ||
         ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00e58d94;
      in_x2 = (MethodInfo *)0x0;
      PlayerManager__Create((PlayerManager_o *)pIVar2[3].monitor,8,0,true,(MethodInfo *)0x0);
    }
  }
  bVar1 = UnityEngine_Input__GetKeyDown(0x65,(MethodInfo *)0x0);
  if (!bVar1) {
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar4 != (EventManager_o *)0x0)) {
    EventManager__SendEvent
              (pEVar4,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x28),in_x2);
    return;
  }
LAB_00e58d94:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== KeyboardControl$$.ctor  @ VA 0xE58D98 (file offset 0xE54D98)
// il2cpp signature: void KeyboardControl___ctor (KeyboardControl_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void KeyboardControl___ctor(KeyboardControl_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


