// Ghidra 11.4.2 decompilation of IL2CPP class SceneInfo from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SceneInfo$$.ctor  @ VA 0xE5C850 (file offset 0xE58850)
// il2cpp signature: void SceneInfo___ctor (SceneInfo_o* __this, System_String_o* sceneName, bool isMainScene, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SceneInfo___ctor(SceneInfo_o *__this,System_String_o *sceneName,bool isMainScene,
                     MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._Name_k__BackingField = sceneName;
  (__this->fields)._IsMain_k__BackingField = isMainScene;
  return;
}



// ===== SceneInfo$$get_Name  @ VA 0xE5D7B8 (file offset 0xE597B8)
// il2cpp signature: System_String_o* SceneInfo__get_Name (SceneInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * SceneInfo__get_Name(SceneInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._Name_k__BackingField;
}



// ===== SceneInfo$$set_Name  @ VA 0xE5D7C0 (file offset 0xE597C0)
// il2cpp signature: void SceneInfo__set_Name (SceneInfo_o* __this, System_String_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SceneInfo__set_Name(SceneInfo_o *__this,System_String_o *value,MethodInfo *method)

{
  (__this->fields)._Name_k__BackingField = value;
  return;
}



// ===== SceneInfo$$get_IsMain  @ VA 0xE5D7C8 (file offset 0xE597C8)
// il2cpp signature: bool SceneInfo__get_IsMain (SceneInfo_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SceneInfo__get_IsMain(SceneInfo_o *__this,MethodInfo *method)

{
  return (__this->fields)._IsMain_k__BackingField;
}



// ===== SceneInfo$$set_IsMain  @ VA 0xE5D7D0 (file offset 0xE597D0)
// il2cpp signature: void SceneInfo__set_IsMain (SceneInfo_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SceneInfo__set_IsMain(SceneInfo_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._IsMain_k__BackingField = value;
  return;
}


