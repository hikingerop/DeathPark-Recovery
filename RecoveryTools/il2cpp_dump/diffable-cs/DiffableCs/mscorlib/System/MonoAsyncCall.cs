namespace System;

[Token(Token = "0x200018E")]
internal class MonoAsyncCall
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400065F")]
	private object msg; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000660")]
	private IntPtr cb_method; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000661")]
	private object cb_target; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000662")]
	private object state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000663")]
	private object res; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000664")]
	private object out_args; //Field offset: 0x38

	[Address(RVA = "0x12E14DC", Offset = "0x12E14DC", Length = "0x4")]
	[Token(Token = "0x6000F2E")]
	public MonoAsyncCall() { }

}

