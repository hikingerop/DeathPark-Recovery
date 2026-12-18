// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.StringExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$Chunk  @ VA 0xEB1DEC (file offset 0xEADDEC)
// il2cpp signature: System_Collections_Generic_IEnumerable_string__o* EuphoriaGames_DeathPark_Utils_StringExtension__Chunk (System_String_o* value, int32_t chunkSize, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_IEnumerable_string__o *
EuphoriaGames_DeathPark_Utils_StringExtension__Chunk
          (System_String_o *value,int32_t chunkSize,MethodInfo *method)

{
  int32_t iVar1;
  Il2CppObject *__this;
  
  if ((bRam000000000205a6f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1_TypeInfo);
    bRam000000000205a6f9 = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  *(undefined4 *)&__this[1].klass = 0xfffffffe;
  iVar1 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
  __this[3].klass = (Il2CppClass *)value;
  *(int32_t *)&__this[2].klass = iVar1;
  *(int32_t *)((long)&__this[3].monitor + 4) = chunkSize;
  return (System_Collections_Generic_IEnumerable_string__o *)__this;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$.ctor  @ VA 0xEB1E6C (file offset 0xEADE6C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1___ctor (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1___ctor
               (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,
               int32_t __1__state,MethodInfo *method)

{
  int32_t iVar1;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  iVar1 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
  (__this->fields).__l__initialThreadId = iVar1;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$Random  @ VA 0xEB1EA0 (file offset 0xEADEA0)
// il2cpp signature: uint16_t EuphoriaGames_DeathPark_Utils_StringExtension__Random (System_String_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

uint16_t EuphoriaGames_DeathPark_Utils_StringExtension__Random
                   (System_String_o *value,MethodInfo *method)

{
  uint16_t uVar1;
  int32_t index;
  long *plVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a6fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo);
    bRam000000000205a6fa = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo,method);
  }
  if ((value != (System_String_o *)0x0) &&
     (plVar2 = (long *)**(long **)(_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo + 0xb8),
     plVar2 != (long *)0x0)) {
    index = (**(code **)(*plVar2 + 0x198))
                      (plVar2,0,(value->fields)._stringLength,*(undefined8 *)(*plVar2 + 0x1a0));
    uVar1 = System_String__get_Chars(value,index,(MethodInfo *)0x0);
    return uVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$CapitalizeFirstLetter  @ VA 0xEB1F28 (file offset 0xEADF28)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_StringExtension__CapitalizeFirstLetter (System_String_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_StringExtension__CapitalizeFirstLetter
          (System_String_o *value,MethodInfo *method)

{
  uint16_t uVar1;
  System_Char_array *val;
  System_String_o *pSVar2;
  
  if ((value == (System_String_o *)0x0) ||
     (val = System_String__ToCharArray(value,(MethodInfo *)0x0), val == (System_Char_array *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((int)val->max_length != 0) {
    uVar1 = val->m_Items[0];
    if (*(int *)(lRam00000000020673c0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    uVar1 = System_Char__ToUpper(uVar1,(MethodInfo *)0x0);
    if ((int)val->max_length != 0) {
      val->m_Items[0] = uVar1;
      pSVar2 = System_String__CreateString((System_String_o *)0x0,val,(MethodInfo *)0x0);
      return pSVar2;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$ToPascalCase  @ VA 0xEB1FA4 (file offset 0xEADFA4)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_StringExtension__ToPascalCase (System_String_o* input, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_StringExtension__ToPascalCase
          (System_String_o *input,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  System_String_array *values;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  ulong uVar3;
  System_String_o *pSVar4;
  ulong uVar5;
  
  if ((bRam000000000205a6fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_109);
    bRam000000000205a6fb = 1;
  }
  bVar2 = System_String__IsNullOrEmpty(input,(MethodInfo *)0x0);
  if (bVar2) {
    return input;
  }
  if ((input == (System_String_o *)0x0) ||
     (values = System_String__Split(input,_StringLiteral_109,1,(MethodInfo *)0x0),
     values == (System_String_array *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (0 < (int)values->max_length) {
    uVar5 = 0;
    uVar3 = values->max_length & 0xffffffff;
    method_00 = extraout_x1;
    do {
      if (uVar3 <= uVar5) {
LAB_00eb20a4:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar4 = values->m_Items[uVar5];
      if (*(int *)(_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_00;
      }
      pSVar4 = EuphoriaGames_DeathPark_Utils_StringExtension__CapitalizeFirstLetter
                         (pSVar4,method_00);
      uVar1 = (uint)values->max_length;
      uVar3 = (ulong)uVar1;
      if (uVar3 <= uVar5) goto LAB_00eb20a4;
      values->m_Items[uVar5] = pSVar4;
      uVar5 = uVar5 + 1;
      method_00 = extraout_x1_01;
    } while ((long)uVar5 < (long)(int)uVar1);
  }
  pSVar4 = System_String__Concat(values,(MethodInfo *)0x0);
  return pSVar4;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$Contains  @ VA 0xEB20AC (file offset 0xEAE0AC)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_StringExtension__Contains (System_String_o* source, System_String_o* value, int32_t comparison, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_StringExtension__Contains
               (System_String_o *source,System_String_o *value,int32_t comparison,MethodInfo *method
               )

{
  uint uVar1;
  
  if (source != (System_String_o *)0x0) {
    uVar1 = System_String__IndexOf(source,value,comparison,(MethodInfo *)0x0);
    source = (System_String_o *)(ulong)(~uVar1 >> 0x1f);
  }
  return SUB81(source,0);
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$Truncate  @ VA 0xEB20CC (file offset 0xEAE0CC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_StringExtension__Truncate (System_String_o* value, int32_t maxLength, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_StringExtension__Truncate
          (System_String_o *value,int32_t maxLength,MethodInfo *method)

{
  bool bVar1;
  System_String_o *arg0;
  Il2CppObject *arg1;
  int iStack_24;
  
  if ((bRam000000000205a6fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15691);
    bRam000000000205a6fc = 1;
  }
  bVar1 = System_String__IsNullOrEmpty(value,(MethodInfo *)0x0);
  if (!bVar1) {
    if (value == (System_String_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (maxLength < (value->fields)._stringLength) {
      arg0 = System_String__Substring(value,0,maxLength,(MethodInfo *)0x0);
      iStack_24 = (value->fields)._stringLength - maxLength;
      arg1 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_24);
      value = System_String__Format
                        (_StringLiteral_15691,(Il2CppObject *)arg0,arg1,(MethodInfo *)0x0);
    }
  }
  return value;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$RemoveWhitespaces  @ VA 0xEB2194 (file offset 0xEAE194)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_StringExtension__RemoveWhitespaces (System_String_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_StringExtension__RemoveWhitespaces
          (System_String_o *value,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  uint16_t c;
  System_Char_array *val;
  System_String_o *pSVar3;
  uint length;
  int index;
  
  if ((bRam000000000205a6fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabf0);
    bRam000000000205a6fd = 1;
  }
  bVar2 = System_String__IsNullOrEmpty(value,(MethodInfo *)0x0);
  if (bVar2) {
    return value;
  }
  if (value != (System_String_o *)0x0) {
    val = (System_Char_array *)il2cpp_codegen_array_new(_DAT_01edabf0,(value->fields)._stringLength)
    ;
    length = 0;
    if (0 < (value->fields)._stringLength) {
      index = 0;
      do {
        c = System_String__get_Chars(value,index,(MethodInfo *)0x0);
        if (*(int *)(lRam00000000020673c0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(lRam00000000020673c0);
        }
        bVar2 = System_Char__IsWhiteSpace(c,(MethodInfo *)0x0);
        if (!bVar2) {
          if (val == (System_Char_array *)0x0) goto LAB_00eb22b4;
          if ((uint)val->max_length <= length) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          lVar1 = (long)(int)length;
          length = length + 1;
          val->m_Items[lVar1] = c;
        }
        index = index + 1;
      } while (index < (value->fields)._stringLength);
    }
    pSVar3 = System_String__CreateString((System_String_o *)0x0,val,0,length,(MethodInfo *)0x0);
    return pSVar3;
  }
LAB_00eb22b4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension$$.cctor  @ VA 0xEB22BC (file offset 0xEAE2BC)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_StringExtension___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_StringExtension___cctor(MethodInfo *method)

{
  System_Random_o *__this;
  
  if ((bRam000000000205a6fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee07a8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo);
    bRam000000000205a6fe = 1;
  }
  __this = (System_Random_o *)il2cpp_codegen_object_new(_DAT_01ee07a8);
  System_Random___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo + 0xb8) = __this;
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.IDisposable.Dispose  @ VA 0xEB232C (file offset 0xEAE32C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_IDisposable_Dispose (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_IDisposable_Dispose
               (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,
               MethodInfo *method)

{
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$MoveNext  @ VA 0xEB2330 (file offset 0xEAE330)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__MoveNext (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__MoveNext
               (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,
               MethodInfo *method)

{
  int iVar1;
  int val2;
  int32_t iVar2;
  int iVar3;
  System_String_o *pSVar4;
  undefined1 auVar5 [16];
  
  auVar5._8_8_ = method;
  auVar5._0_8_ = __this;
  if ((bRam000000000205a6ff & 1) == 0) {
    auVar5 = il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
    bRam000000000205a6ff = 1;
  }
  iVar3 = (__this->fields).__1__state;
  if (iVar3 == 1) {
    (__this->fields).__1__state = -1;
    iVar3 = (__this->fields).chunkSize + (__this->fields)._i_5__2;
    (__this->fields)._i_5__2 = iVar3;
  }
  else {
    if (iVar3 != 0) {
      return false;
    }
    iVar3 = 0;
    (__this->fields)._i_5__2 = 0;
    (__this->fields).__1__state = -1;
  }
  pSVar4 = (__this->fields).value;
  if (pSVar4 != (System_String_o *)0x0) {
    iVar1 = (pSVar4->fields)._stringLength;
    val2 = iVar1 - iVar3;
    if (val2 == 0 || iVar1 < iVar3) {
      return false;
    }
    iVar2 = (__this->fields).chunkSize;
    if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iVar2 = System_Math__Min(iVar2,val2,(MethodInfo *)0x0);
    pSVar4 = System_String__Substring(pSVar4,iVar3,iVar2,(MethodInfo *)0x0);
    (__this->fields).__2__current = pSVar4;
    (__this->fields).__1__state = 1;
    return true;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar5._0_8_,auVar5._8_8_);
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.Collections.Generic.IEnumerator<System.String>.get_Current  @ VA 0xEB241C (file offset 0xEAE41C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_Collections_Generic_IEnumerator_System_String__get_Current (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_Generic_IEnumerator<System_String>_get_Current
          (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.Collections.IEnumerator.Reset  @ VA 0xEB2424 (file offset 0xEAE424)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_Collections_IEnumerator_Reset (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_IEnumerator_Reset
               (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,
               MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.Collections.IEnumerator.get_Current  @ VA 0xEB245C (file offset 0xEAE45C)
// il2cpp signature: Il2CppObject* EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_Collections_IEnumerator_get_Current (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_IEnumerator_get_Current
          (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,MethodInfo *method)

{
  return (Il2CppObject *)(__this->fields).__2__current;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.Collections.Generic.IEnumerable<System.String>.GetEnumerator  @ VA 0xEB2464 (file offset 0xEAE464)
// il2cpp signature: System_Collections_Generic_IEnumerator_string__o* EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_Collections_Generic_IEnumerable_System_String__GetEnumerator (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_Generic_IEnumerable<System_String>_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this_00;
  
  if ((bRam000000000205a700 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1_TypeInfo);
    bRam000000000205a700 = 1;
  }
  if (((__this->fields).__1__state == -2) &&
     (iVar1 = (__this->fields).__l__initialThreadId,
     iVar2 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0), iVar1 == iVar2)) {
    (__this->fields).__1__state = 0;
    __this_00 = __this;
  }
  else {
    __this_00 = (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *)
                il2cpp_codegen_object_new
                          (_EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1_TypeInfo);
    System_Object___ctor((Il2CppObject *)__this_00,(MethodInfo *)0x0);
    (__this_00->fields).__1__state = 0;
    iVar2 = System_Environment__get_CurrentManagedThreadId((MethodInfo *)0x0);
    (__this_00->fields).__l__initialThreadId = iVar2;
  }
  iVar2 = (__this->fields).__3__chunkSize;
  (__this_00->fields).value = (__this->fields).__3__value;
  (__this_00->fields).chunkSize = iVar2;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EuphoriaGames.DeathPark.Utils.StringExtension.<Chunk>d__1$$System.Collections.IEnumerable.GetEnumerator  @ VA 0xEB2508 (file offset 0xEAE508)
// il2cpp signature: System_Collections_IEnumerator_o* EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1__System_Collections_IEnumerable_GetEnumerator (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_IEnumerable_GetEnumerator
          (EuphoriaGames_DeathPark_Utils_StringExtension__Chunk_d__1_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *pSVar1;
  
  pSVar1 = EuphoriaGames_DeathPark_Utils_StringExtension_<Chunk>d__1__System_Collections_Generic_IEnumerable<System_String>_GetEnumerator
                     (__this,method);
  return pSVar1;
}


