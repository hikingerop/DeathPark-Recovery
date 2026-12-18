namespace System;

[Token(Token = "0x2000178")]
public struct ArgIterator
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400062B")]
	private IntPtr sig; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400062C")]
	private IntPtr args; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400062D")]
	private int next_arg; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400062E")]
	private int num_args; //Field offset: 0x14

	[Address(RVA = "0x12DD778", Offset = "0x12DD778", Length = "0x4C")]
	[Token(Token = "0x6000EC3")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x12DD7C4", Offset = "0x12DD7C4", Length = "0x8")]
	[Token(Token = "0x6000EC4")]
	public virtual int GetHashCode() { }

}

