namespace UnityEngine;

[NativeType(CodegenOptions::Custom (1), "ScriptingJNINativeMethod")]
[Token(Token = "0x2000003")]
public struct JNINativeMethod
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000A")]
	public string name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400000B")]
	public string signature; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000C")]
	public IntPtr fnPtr; //Field offset: 0x10

}

