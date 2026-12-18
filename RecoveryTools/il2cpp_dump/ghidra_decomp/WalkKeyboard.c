// Ghidra 11.4.2 decompilation of IL2CPP class WalkKeyboard from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WalkKeyboard$$GetDeltaMovement  @ VA 0xE56D28 (file offset 0xE52D28)
// il2cpp signature: UnityEngine_Vector2_o WalkKeyboard__GetDeltaMovement (WalkKeyboard_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o WalkKeyboard__GetDeltaMovement(WalkKeyboard_o *__this,MethodInfo *method)

{
  bool bVar1;
  float fVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Vector2_o UVar5;
  
  bVar1 = UnityEngine_Input__GetKey(0x77,(MethodInfo *)0x0);
  fVar2 = 1.0;
  if (!bVar1) {
    fVar2 = 0.0;
  }
  bVar1 = UnityEngine_Input__GetKey(0x73,(MethodInfo *)0x0);
  fVar4 = -1.0;
  fVar3 = fVar4;
  if (!bVar1) {
    fVar3 = fVar2;
  }
  bVar1 = UnityEngine_Input__GetKey(0x61,(MethodInfo *)0x0);
  if (!bVar1) {
    fVar4 = 0.0;
  }
  bVar1 = UnityEngine_Input__GetKey(100,(MethodInfo *)0x0);
  fVar2 = 1.0;
  if (!bVar1) {
    fVar2 = fVar4;
  }
  UVar5.fields.y = fVar3;
  UVar5.fields.x = fVar2;
  return (UnityEngine_Vector2_o)UVar5.fields;
}



// ===== WalkKeyboard$$.ctor  @ VA 0xE56DA4 (file offset 0xE52DA4)
// il2cpp signature: void WalkKeyboard___ctor (WalkKeyboard_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WalkKeyboard___ctor(WalkKeyboard_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


