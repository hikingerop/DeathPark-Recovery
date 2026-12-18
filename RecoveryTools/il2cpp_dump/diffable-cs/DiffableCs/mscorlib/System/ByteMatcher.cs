namespace System;

[Token(Token = "0x200019F")]
internal class ByteMatcher
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006AB")]
	private Hashtable map; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AC")]
	private Hashtable starts; //Field offset: 0x18

	[Address(RVA = "0x12EB7B4", Offset = "0x12EB7B4", Length = "0x70")]
	[Token(Token = "0x6000FD2")]
	public ByteMatcher() { }

	[Address(RVA = "0x12EB870", Offset = "0x12EB870", Length = "0x100")]
	[Token(Token = "0x6000FCE")]
	public void AddMapping(TermInfoStrings key, Byte[] val) { }

	[Address(RVA = "0x12E893C", Offset = "0x12E893C", Length = "0x44C")]
	[Token(Token = "0x6000FD1")]
	public TermInfoStrings Match(Char[] buffer, int offset, int length, out int used) { }

	[Address(RVA = "0x12EB970", Offset = "0x12EB970", Length = "0x4")]
	[Token(Token = "0x6000FCF")]
	public void Sort() { }

	[Address(RVA = "0x12E88E4", Offset = "0x12E88E4", Length = "0x58")]
	[Token(Token = "0x6000FD0")]
	public bool StartsWith(int c) { }

}

