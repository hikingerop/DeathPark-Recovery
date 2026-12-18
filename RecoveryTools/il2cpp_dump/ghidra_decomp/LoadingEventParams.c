// Ghidra 11.4.2 decompilation of IL2CPP class LoadingEventParams from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LoadingEventParams$$.ctor  @ VA 0xE16938 (file offset 0xE12938)
// il2cpp signature: void LoadingEventParams___ctor (LoadingEventParams_o* __this, bool isActive, int32_t level, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingEventParams___ctor
               (LoadingEventParams_o *__this,bool isActive,int32_t level,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).isActive = isActive;
  (__this->fields).level = level;
  return;
}



// ===== LoadingEventParams$$.ctor  @ VA 0xE16968 (file offset 0xE12968)
// il2cpp signature: void LoadingEventParams___ctor (LoadingEventParams_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingEventParams___ctor(LoadingEventParams_o *__this,bool isActive,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).isActive = isActive;
  return;
}


