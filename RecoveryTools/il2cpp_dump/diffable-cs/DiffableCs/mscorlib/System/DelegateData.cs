namespace System;

[Token(Token = "0x200017D")]
internal sealed class DelegateData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400063B")]
	public Type target_type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400063C")]
	public string method_name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400063D")]
	public bool curried_first_arg; //Field offset: 0x20

	[Address(RVA = "0x12DF078", Offset = "0x12DF078", Length = "0x4")]
	[Token(Token = "0x6000EE5")]
	public DelegateData() { }

}

