// Ghidra 11.4.2 decompilation of IL2CPP class Sound from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Sound$$.ctor  @ VA 0xE131F0 (file offset 0xE0F1F0)
// il2cpp signature: void Sound___ctor (Sound_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Sound___ctor(Sound_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  
  uVar1 = NEON_fmov(0x3f800000,4);
  (__this->fields).spatialBlend = 1.0;
  (__this->fields).reverb = 1.0;
  (__this->fields).maxDistance = 500.0;
  (__this->fields).volume = (float)(int)uVar1;
  (__this->fields).pitch = (float)(int)((ulong)uVar1 >> 0x20);
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}


