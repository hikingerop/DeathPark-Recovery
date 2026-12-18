// Ghidra 11.4.2 decompilation of IL2CPP class Events.EventsParams.Game.HapticVibration from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Events.EventsParams.Game.HapticVibration$$.ctor  @ VA 0xEAC5D8 (file offset 0xEA85D8)
// il2cpp signature: void Events_EventsParams_Game_HapticVibration___ctor (Events_EventsParams_Game_HapticVibration_o* __this, int32_t hapticType, float delay, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Events_EventsParams_Game_HapticVibration___ctor
               (Events_EventsParams_Game_HapticVibration_o *__this,int32_t hapticType,float delay,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).hapticType = hapticType;
  (__this->fields).delay = delay;
  return;
}


