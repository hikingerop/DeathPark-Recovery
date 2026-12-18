// Ghidra 11.4.2 decompilation of IL2CPP class JoystickLook from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== JoystickLook$$get_Delta  @ VA 0xE57EF4 (file offset 0xE53EF4)
// il2cpp signature: UnityEngine_Vector2_o JoystickLook__get_Delta (JoystickLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o JoystickLook__get_Delta(JoystickLook_o *__this,MethodInfo *method)

{
  return (UnityEngine_Vector2_o)(__this->fields)._Delta_k__BackingField.fields;
}



// ===== JoystickLook$$set_Delta  @ VA 0xE57EFC (file offset 0xE53EFC)
// il2cpp signature: void JoystickLook__set_Delta (JoystickLook_o* __this, UnityEngine_Vector2_o value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickLook__set_Delta(JoystickLook_o *__this,UnityEngine_Vector2_o value,MethodInfo *method)

{
  (__this->fields)._Delta_k__BackingField.fields.x = value.fields.x;
  (__this->fields)._Delta_k__BackingField.fields.y = value.fields.y;
  return;
}



// ===== JoystickLook$$OnBeginDrag  @ VA 0xE57F04 (file offset 0xE53F04)
// il2cpp signature: void JoystickLook__OnBeginDrag (JoystickLook_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickLook__OnBeginDrag
               (JoystickLook_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  return;
}



// ===== JoystickLook$$OnDrag  @ VA 0xE57F08 (file offset 0xE53F08)
// il2cpp signature: void JoystickLook__OnDrag (JoystickLook_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickLook__OnDrag
               (JoystickLook_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  if (eventData != (UnityEngine_EventSystems_PointerEventData_o *)0x0) {
    if ((eventData->fields)._dragging_k__BackingField != false) {
      (__this->fields)._Delta_k__BackingField.fields =
           (eventData->fields)._delta_k__BackingField.fields;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== JoystickLook$$OnEndDrag  @ VA 0xE57F2C (file offset 0xE53F2C)
// il2cpp signature: void JoystickLook__OnEndDrag (JoystickLook_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickLook__OnEndDrag
               (JoystickLook_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
  }
  (__this->fields)._Delta_k__BackingField.fields =
       **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  return;
}



// ===== JoystickLook$$.ctor  @ VA 0xE57F7C (file offset 0xE53F7C)
// il2cpp signature: void JoystickLook___ctor (JoystickLook_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickLook___ctor(JoystickLook_o *__this,MethodInfo *method)

{
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
  }
  (__this->fields)._Delta_k__BackingField.fields =
       **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


