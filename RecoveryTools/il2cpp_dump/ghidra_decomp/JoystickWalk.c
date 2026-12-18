// Ghidra 11.4.2 decompilation of IL2CPP class JoystickWalk from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== JoystickWalk$$get_Horizontal  @ VA 0xE56CF0 (file offset 0xE52CF0)
// il2cpp signature: float JoystickWalk__get_Horizontal (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float JoystickWalk__get_Horizontal(JoystickWalk_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  float fVar1;
  
  fVar1 = (__this->fields).input.fields.x;
  if ((__this->fields).snapX != false) {
    fVar1 = JoystickWalk__SnapFloat(__this,fVar1,1,in_x2);
    return fVar1;
  }
  return fVar1;
}



// ===== JoystickWalk$$get_Vertical  @ VA 0xE56D08 (file offset 0xE52D08)
// il2cpp signature: float JoystickWalk__get_Vertical (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float JoystickWalk__get_Vertical(JoystickWalk_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  float fVar1;
  
  fVar1 = (__this->fields).input.fields.y;
  if ((__this->fields).snapY != false) {
    fVar1 = JoystickWalk__SnapFloat(__this,fVar1,2,in_x2);
    return fVar1;
  }
  return fVar1;
}



// ===== JoystickWalk$$SnapFloat  @ VA 0xE57FD4 (file offset 0xE53FD4)
// il2cpp signature: float JoystickWalk__SnapFloat (JoystickWalk_o* __this, float value, int32_t snapAxis, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float JoystickWalk__SnapFloat
                (JoystickWalk_o *__this,float value,int32_t snapAxis,MethodInfo *method)

{
  bool bVar1;
  bool bVar2;
  float fVar3;
  double dVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  
  if (value != 0.0) {
    if ((__this->fields).axisOptions == 0) {
      fVar6 = (__this->fields).input.fields.x;
      fVar7 = (__this->fields).input.fields.y;
      if (cRam000000000205a3d7 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
        cRam000000000205a3d7 = '\x01';
      }
      fVar8 = *(float *)(*(long *)(_UnityEngine_Vector2_TypeInfo + 0xb8) + 0x10);
      fVar9 = *(float *)(*(long *)(_UnityEngine_Vector2_TypeInfo + 0xb8) + 0x14);
      if (cRam000000000205a3d8 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
        cRam000000000205a3d8 = '\x01';
      }
      if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      fVar5 = 0.0;
      fVar3 = SQRT((fVar6 * fVar6 + fVar7 * fVar7) * (fVar8 * fVar8 + fVar9 * fVar9));
      if (1e-15 <= fVar3) {
        fVar3 = (fVar6 * fVar8 + fVar7 * fVar9) / fVar3;
        fVar6 = 1.0;
        if (fVar3 <= 1.0) {
          fVar6 = fVar3;
        }
        fVar7 = -1.0;
        if (-1.0 <= fVar3) {
          fVar7 = fVar6;
        }
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        dVar4 = (double)func_0x01d1c600((double)fVar7);
        fVar5 = (float)dVar4 * 57.29578;
      }
      if (snapAxis == 2) {
        if ((67.5 < fVar5) && (fVar5 < 112.5)) {
          return 0.0;
        }
      }
      else {
        if (snapAxis != 1) {
          return value;
        }
        if (fVar5 < 22.5) {
          return 0.0;
        }
        if (157.5 < fVar5) {
          return 0.0;
        }
      }
      bVar1 = value <= 0.0;
      value = 1.0;
      if (bVar1) {
        value = -1.0;
      }
    }
    else {
      bVar2 = value < 0.0;
      bVar1 = value <= 0.0;
      value = 1.0;
      if ((bVar1) && (value = 0.0, bVar2)) {
        value = -1.0;
      }
    }
  }
  return value;
}



// ===== JoystickWalk$$get_Direction  @ VA 0xE581A4 (file offset 0xE541A4)
// il2cpp signature: UnityEngine_Vector2_o JoystickWalk__get_Direction (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o JoystickWalk__get_Direction(JoystickWalk_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  float value;
  float value_00;
  UnityEngine_Vector2_o UVar1;
  
  value_00 = (__this->fields).input.fields.x;
  if ((__this->fields).snapX != false) {
    value_00 = JoystickWalk__SnapFloat(__this,value_00,1,in_x2);
  }
  value = (__this->fields).input.fields.y;
  if ((__this->fields).snapY != false) {
    value = JoystickWalk__SnapFloat(__this,value,2,in_x2);
  }
  UVar1.fields.y = value;
  UVar1.fields.x = value_00;
  return (UnityEngine_Vector2_o)UVar1.fields;
}



// ===== JoystickWalk$$get_HandleRange  @ VA 0xE58200 (file offset 0xE54200)
// il2cpp signature: float JoystickWalk__get_HandleRange (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float JoystickWalk__get_HandleRange(JoystickWalk_o *__this,MethodInfo *method)

{
  return (__this->fields).handleRange;
}



// ===== JoystickWalk$$set_HandleRange  @ VA 0xE58208 (file offset 0xE54208)
// il2cpp signature: void JoystickWalk__set_HandleRange (JoystickWalk_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__set_HandleRange(JoystickWalk_o *__this,float value,MethodInfo *method)

{
  (__this->fields).handleRange = ABS(value);
  return;
}



// ===== JoystickWalk$$get_DeadZone  @ VA 0xE58214 (file offset 0xE54214)
// il2cpp signature: float JoystickWalk__get_DeadZone (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float JoystickWalk__get_DeadZone(JoystickWalk_o *__this,MethodInfo *method)

{
  return (__this->fields).deadZone;
}



// ===== JoystickWalk$$set_DeadZone  @ VA 0xE5821C (file offset 0xE5421C)
// il2cpp signature: void JoystickWalk__set_DeadZone (JoystickWalk_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__set_DeadZone(JoystickWalk_o *__this,float value,MethodInfo *method)

{
  (__this->fields).deadZone = ABS(value);
  return;
}



// ===== JoystickWalk$$get_AxisOptions  @ VA 0xE58228 (file offset 0xE54228)
// il2cpp signature: int32_t JoystickWalk__get_AxisOptions (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t JoystickWalk__get_AxisOptions(JoystickWalk_o *__this,MethodInfo *method)

{
  return (int32_t)__this;
}



// ===== JoystickWalk$$set_AxisOptions  @ VA 0xE5822C (file offset 0xE5422C)
// il2cpp signature: void JoystickWalk__set_AxisOptions (JoystickWalk_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__set_AxisOptions(JoystickWalk_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields).axisOptions = value;
  return;
}



// ===== JoystickWalk$$get_SnapX  @ VA 0xE58234 (file offset 0xE54234)
// il2cpp signature: bool JoystickWalk__get_SnapX (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool JoystickWalk__get_SnapX(JoystickWalk_o *__this,MethodInfo *method)

{
  return (__this->fields).snapX;
}



// ===== JoystickWalk$$set_SnapX  @ VA 0xE5823C (file offset 0xE5423C)
// il2cpp signature: void JoystickWalk__set_SnapX (JoystickWalk_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__set_SnapX(JoystickWalk_o *__this,bool value,MethodInfo *method)

{
  (__this->fields).snapX = value;
  return;
}



// ===== JoystickWalk$$get_SnapY  @ VA 0xE58244 (file offset 0xE54244)
// il2cpp signature: bool JoystickWalk__get_SnapY (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool JoystickWalk__get_SnapY(JoystickWalk_o *__this,MethodInfo *method)

{
  return (__this->fields).snapY;
}



// ===== JoystickWalk$$set_SnapY  @ VA 0xE5824C (file offset 0xE5424C)
// il2cpp signature: void JoystickWalk__set_SnapY (JoystickWalk_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__set_SnapY(JoystickWalk_o *__this,bool value,MethodInfo *method)

{
  (__this->fields).snapY = value;
  return;
}



// ===== JoystickWalk$$Start  @ VA 0xE58254 (file offset 0xE54254)
// il2cpp signature: void JoystickWalk__Start (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__Start(JoystickWalk_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  UnityEngine_RectTransform_o *pUVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  UnityEngine_RectTransform_o *pUStack_38;
  
  if ((bRam000000000205a2f6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInParent<Canvas>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<RectTransform>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8897);
    bRam000000000205a2f6 = 1;
  }
  uVar4 = (__this->fields).handleRange;
  uVar5 = (__this->fields).deadZone;
  (__this->fields).handleRange = ABS((float)uVar4);
  (__this->fields).deadZone = ABS((float)uVar5);
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
  (__this->fields).baseRect = pUStack_38;
  UVar6 = UnityEngine_Component__GetComponentInParent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0BBD8 *)&stack0xffffffffffffffc8
                    );
  lVar1 = _DAT_01edfdb0;
  (__this->fields).canvas = (UnityEngine_Canvas_o *)pUStack_38;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,UVar6.monitor);
  }
  bVar2 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pUStack_38,(UnityEngine_Object_o *)0x0,
                     (MethodInfo *)0x0);
  if (bVar2) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__LogError(_StringLiteral_8897,(MethodInfo *)0x0);
  }
  pUVar3 = (__this->fields).background;
  if (pUVar3 != (UnityEngine_RectTransform_o *)0x0) {
    UnityEngine_RectTransform__set_pivot
              (pUVar3,(UnityEngine_Vector2_o)0x3f0000003f000000,(MethodInfo *)0x0);
    pUVar3 = (__this->fields).handle;
    if (pUVar3 != (UnityEngine_RectTransform_o *)0x0) {
      UnityEngine_RectTransform__set_anchorMin
                (pUVar3,(UnityEngine_Vector2_o)0x3f0000003f000000,(MethodInfo *)0x0);
      pUVar3 = (__this->fields).handle;
      if (pUVar3 != (UnityEngine_RectTransform_o *)0x0) {
        UnityEngine_RectTransform__set_anchorMax
                  (pUVar3,(UnityEngine_Vector2_o)0x3f0000003f000000,(MethodInfo *)0x0);
        pUVar3 = (__this->fields).handle;
        if (pUVar3 != (UnityEngine_RectTransform_o *)0x0) {
          UnityEngine_RectTransform__set_pivot
                    (pUVar3,(UnityEngine_Vector2_o)0x3f0000003f000000,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).handle;
          if (cRam000000000205a3d5 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
            cRam000000000205a3d5 = '\x01';
          }
          if (pUVar3 != (UnityEngine_RectTransform_o *)0x0) {
            UnityEngine_RectTransform__set_anchoredPosition
                      (pUVar3,(UnityEngine_Vector2_o)
                              **(UnityEngine_Vector2_Fields **)
                                (_UnityEngine_Vector2_TypeInfo + 0xb8),(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== JoystickWalk$$OnPointerDown  @ VA 0xE5841C (file offset 0xE5441C)
// il2cpp signature: void JoystickWalk__OnPointerDown (JoystickWalk_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__OnPointerDown
               (JoystickWalk_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  JoystickWalk__OnDrag(__this,eventData,method);
  return;
}



// ===== JoystickWalk$$OnDrag  @ VA 0xE58420 (file offset 0xE54420)
// il2cpp signature: void JoystickWalk__OnDrag (JoystickWalk_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__OnDrag
               (JoystickWalk_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  UnityEngine_Canvas_o *pUVar3;
  UnityEngine_Camera_o *cam;
  UnityEngine_RectTransform_o *pUVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  UnityEngine_Vector2_o UVar11;
  UnityEngine_Vector2_o UVar12;
  UnityEngine_Vector3_o worldPoint;
  
  if ((bRam000000000205a2f7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_RectTransformUtility_TypeInfo);
    bRam000000000205a2f7 = 1;
  }
  pUVar3 = (__this->fields).canvas;
  (__this->fields).cam = (UnityEngine_Camera_o *)0x0;
  if (pUVar3 != (UnityEngine_Canvas_o *)0x0) {
    iVar2 = UnityEngine_Canvas__get_renderMode(pUVar3,(MethodInfo *)0x0);
    if (iVar2 == 1) {
      pUVar3 = (__this->fields).canvas;
      if (pUVar3 == (UnityEngine_Canvas_o *)0x0) goto LAB_00e586bc;
      cam = UnityEngine_Canvas__get_worldCamera(pUVar3,(MethodInfo *)0x0);
      (__this->fields).cam = cam;
    }
    else {
      cam = (__this->fields).cam;
    }
    pUVar4 = (__this->fields).background;
    if (pUVar4 != (UnityEngine_RectTransform_o *)0x0) {
      worldPoint = UnityEngine_Transform__get_position
                             ((UnityEngine_Transform_o *)pUVar4,(MethodInfo *)0x0);
      if (*(int *)(_UnityEngine_RectTransformUtility_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UVar11 = UnityEngine_RectTransformUtility__WorldToScreenPoint
                         (cam,worldPoint,(MethodInfo *)0x0);
      pUVar4 = (__this->fields).background;
      if (pUVar4 != (UnityEngine_RectTransform_o *)0x0) {
        UVar12 = UnityEngine_RectTransform__get_sizeDelta(pUVar4,(MethodInfo *)0x0);
        if ((eventData != (UnityEngine_EventSystems_PointerEventData_o *)0x0) &&
           (pUVar3 = (__this->fields).canvas, pUVar3 != (UnityEngine_Canvas_o *)0x0)) {
          fVar7 = (eventData->fields)._position_k__BackingField.fields.y;
          fVar8 = (eventData->fields)._position_k__BackingField.fields.x;
          fVar9 = UVar12.fields.x * 0.5;
          fVar10 = UVar12.fields.y * 0.5;
          fVar5 = UnityEngine_Canvas__get_scaleFactor(pUVar3,(MethodInfo *)0x0);
          iVar1 = (__this->fields).axisOptions;
          fVar8 = (fVar8 - UVar11.fields.x) / (fVar9 * fVar5);
          fVar5 = (fVar7 - UVar11.fields.y) / (fVar10 * fVar5);
          (__this->fields).input.fields.x = fVar8;
          (__this->fields).input.fields.y = fVar5;
          if (iVar1 == 2) {
            fVar8 = 0.0;
            (__this->fields).input.fields.x = 0.0;
          }
          else if (iVar1 == 1) {
            fVar5 = 0.0;
            (__this->fields).input.fields.y = 0.0;
          }
          if (cRam000000000205a3d6 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
            fVar8 = (__this->fields).input.fields.x;
            fVar5 = (__this->fields).input.fields.y;
            cRam000000000205a3d6 = '\x01';
          }
          if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
            fVar7 = fVar8 * fVar8;
            fVar6 = fVar5 * fVar5;
            fVar8 = (__this->fields).input.fields.x;
            fVar5 = (__this->fields).input.fields.y;
            fVar7 = SQRT(fVar7 + fVar6);
            if (cRam000000000205a3d6 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
              cRam000000000205a3d6 = '\x01';
            }
          }
          else {
            fVar7 = SQRT(fVar8 * fVar8 + fVar5 * fVar5);
          }
          if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          fVar6 = SQRT(fVar8 * fVar8 + fVar5 * fVar5);
          if (fVar6 <= 1e-05) {
            if (cRam000000000205a3d5 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
              cRam000000000205a3d5 = '\x01';
            }
            fVar8 = **(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
            fVar5 = (*(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8))[1];
          }
          else {
            fVar8 = fVar8 / fVar6;
            fVar5 = fVar5 / fVar6;
          }
          (*(__this->klass->vtable)._9_HandleInput.methodPtr)
                    (fVar7,fVar8,fVar5,fVar9,fVar10,__this,(__this->fields).cam,
                     (__this->klass->vtable)._9_HandleInput.method);
          pUVar4 = (__this->fields).handle;
          if (pUVar4 != (UnityEngine_RectTransform_o *)0x0) {
            fVar5 = (__this->fields).handleRange;
            UVar11.fields.y = fVar10 * (__this->fields).input.fields.y * fVar5;
            UVar11.fields.x = fVar5 * fVar9 * (__this->fields).input.fields.x;
            UnityEngine_RectTransform__set_anchoredPosition(pUVar4,UVar11,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e586bc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== JoystickWalk$$FormatInput  @ VA 0xE586C0 (file offset 0xE546C0)
// il2cpp signature: void JoystickWalk__FormatInput (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__FormatInput(JoystickWalk_o *__this,MethodInfo *method)

{
  int iVar1;
  
  iVar1 = (__this->fields).axisOptions;
  if (iVar1 == 2) {
    (__this->fields).input.fields.x = 0.0;
  }
  else if (iVar1 == 1) {
    (__this->fields).input.fields.y = 0.0;
    return;
  }
  return;
}



// ===== JoystickWalk$$HandleInput  @ VA 0xE586E4 (file offset 0xE546E4)
// il2cpp signature: void JoystickWalk__HandleInput (JoystickWalk_o* __this, float magnitude, UnityEngine_Vector2_o normalised, UnityEngine_Vector2_o radius, UnityEngine_Camera_o* cam, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__HandleInput
               (JoystickWalk_o *__this,float magnitude,UnityEngine_Vector2_o normalised,
               UnityEngine_Vector2_o radius,UnityEngine_Camera_o *cam,MethodInfo *method)

{
  float fVar1;
  float fVar2;
  
  fVar2 = normalised.fields.y;
  fVar1 = normalised.fields.x;
  if (magnitude <= (__this->fields).deadZone) {
    if (cRam000000000205a3d5 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
      cRam000000000205a3d5 = '\x01';
    }
    fVar1 = **(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
    fVar2 = (*(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8))[1];
  }
  else if (magnitude <= 1.0) {
    return;
  }
  (__this->fields).input.fields.x = fVar1;
  (__this->fields).input.fields.y = fVar2;
  return;
}



// ===== JoystickWalk$$OnPointerUp  @ VA 0xE58750 (file offset 0xE54750)
// il2cpp signature: void JoystickWalk__OnPointerUp (JoystickWalk_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__OnPointerUp
               (JoystickWalk_o *__this,UnityEngine_EventSystems_PointerEventData_o *eventData,
               MethodInfo *method)

{
  long lVar1;
  UnityEngine_RectTransform_o *__this_00;
  UnityEngine_EventSystems_PointerEventData_o *extraout_x1;
  
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
    eventData = extraout_x1;
  }
  lVar1 = _UnityEngine_Vector2_TypeInfo;
  __this_00 = (__this->fields).handle;
  (__this->fields).input.fields =
       **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  if (__this_00 != (UnityEngine_RectTransform_o *)0x0) {
    UnityEngine_RectTransform__set_anchoredPosition
              (__this_00,(UnityEngine_Vector2_o)**(UnityEngine_Vector2_Fields **)(lVar1 + 0xb8),
               (MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,eventData);
}



// ===== JoystickWalk$$ScreenPointToAnchoredPosition  @ VA 0xE587B8 (file offset 0xE547B8)
// il2cpp signature: UnityEngine_Vector2_o JoystickWalk__ScreenPointToAnchoredPosition (JoystickWalk_o* __this, UnityEngine_Vector2_o screenPosition, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o
JoystickWalk__ScreenPointToAnchoredPosition
          (JoystickWalk_o *__this,UnityEngine_Vector2_o screenPosition,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  UnityEngine_Camera_o *cam;
  UnityEngine_RectTransform_o *pUVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Vector2_o UVar5;
  UnityEngine_Vector2_o UVar6;
  UnityEngine_Vector2_o UVar7;
  UnityEngine_Vector2_o UVar8;
  UnityEngine_Vector2_Fields UStack_78;
  
  if ((bRam000000000205a2f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_RectTransformUtility_TypeInfo);
    bRam000000000205a2f8 = 1;
    method = extraout_x1;
  }
  UStack_78.x = 0.0;
  UStack_78.y = 0.0;
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo,method);
    cRam000000000205a3d5 = '\x01';
  }
  pUVar2 = (__this->fields).baseRect;
  cam = (__this->fields).cam;
  UStack_78 = **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  if (*(int *)(_UnityEngine_RectTransformUtility_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_RectTransformUtility__ScreenPointToLocalPointInRectangle
                    (pUVar2,screenPosition,cam,(UnityEngine_Vector2_o *)&UStack_78,(MethodInfo *)0x0
                    );
  if (bVar1) {
    pUVar2 = (__this->fields).baseRect;
    if (pUVar2 != (UnityEngine_RectTransform_o *)0x0) {
      UVar5 = UnityEngine_RectTransform__get_pivot(pUVar2,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).baseRect;
      if (pUVar2 != (UnityEngine_RectTransform_o *)0x0) {
        UVar6 = UnityEngine_RectTransform__get_sizeDelta(pUVar2,(MethodInfo *)0x0);
        pUVar2 = (__this->fields).background;
        if (pUVar2 != (UnityEngine_RectTransform_o *)0x0) {
          fVar3 = UStack_78.x;
          fVar4 = UStack_78.y;
          UVar7 = UnityEngine_RectTransform__get_anchorMax(pUVar2,(MethodInfo *)0x0);
          pUVar2 = (__this->fields).baseRect;
          if (pUVar2 != (UnityEngine_RectTransform_o *)0x0) {
            UVar8 = UnityEngine_RectTransform__get_sizeDelta(pUVar2,(MethodInfo *)0x0);
            fVar3 = UVar5.fields.x * UVar6.fields.x + (fVar3 - UVar7.fields.x * UVar8.fields.x);
            fVar4 = UVar5.fields.y * UVar6.fields.y + (fVar4 - UVar7.fields.y * UVar8.fields.y);
            goto LAB_00e58928;
          }
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
  }
  fVar3 = **(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  fVar4 = (*(float **)(_UnityEngine_Vector2_TypeInfo + 0xb8))[1];
LAB_00e58928:
  UVar5.fields.y = fVar4;
  UVar5.fields.x = fVar3;
  return (UnityEngine_Vector2_o)UVar5.fields;
}



// ===== JoystickWalk$$OnEnable  @ VA 0xE58950 (file offset 0xE54950)
// il2cpp signature: void JoystickWalk__OnEnable (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk__OnEnable(JoystickWalk_o *__this,MethodInfo *method)

{
  long lVar1;
  UnityEngine_RectTransform_o *__this_00;
  MethodInfo *extraout_x1;
  
  if (cRam000000000205a3d5 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
    method = extraout_x1;
  }
  lVar1 = _UnityEngine_Vector2_TypeInfo;
  __this_00 = (__this->fields).handle;
  (__this->fields).input.fields =
       **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  if (__this_00 != (UnityEngine_RectTransform_o *)0x0) {
    UnityEngine_RectTransform__set_anchoredPosition
              (__this_00,(UnityEngine_Vector2_o)**(UnityEngine_Vector2_Fields **)(lVar1 + 0xb8),
               (MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== JoystickWalk$$.ctor  @ VA 0xE589B8 (file offset 0xE549B8)
// il2cpp signature: void JoystickWalk___ctor (JoystickWalk_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void JoystickWalk___ctor(JoystickWalk_o *__this,MethodInfo *method)

{
  char cVar1;
  
  cVar1 = cRam000000000205a3d5;
  (__this->fields).handleRange = 1.0;
  if (cVar1 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector2_TypeInfo);
    cRam000000000205a3d5 = '\x01';
  }
  (__this->fields).input.fields =
       **(UnityEngine_Vector2_Fields **)(_UnityEngine_Vector2_TypeInfo + 0xb8);
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


