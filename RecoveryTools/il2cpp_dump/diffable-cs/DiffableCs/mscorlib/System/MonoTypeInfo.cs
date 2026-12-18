namespace System;

[Token(Token = "0x2000175")]
internal class MonoTypeInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400060F")]
	public string full_name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000610")]
	public RuntimeConstructorInfo default_ctor; //Field offset: 0x18

	[Address(RVA = "0x12DCC04", Offset = "0x12DCC04", Length = "0x4")]
	[Token(Token = "0x6000EC0")]
	public MonoTypeInfo() { }

}

