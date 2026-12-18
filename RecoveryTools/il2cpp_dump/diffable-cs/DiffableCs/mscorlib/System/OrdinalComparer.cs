namespace System;

[Token(Token = "0x200010B")]
public class OrdinalComparer : StringComparer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A3")]
	private readonly bool _ignoreCase; //Field offset: 0x10

	[Address(RVA = "0x12AE0DC", Offset = "0x12AE0DC", Length = "0x70")]
	[Token(Token = "0x60009BD")]
	internal OrdinalComparer(bool ignoreCase) { }

	[Address(RVA = "0x12AE14C", Offset = "0x12AE14C", Length = "0x54")]
	[Token(Token = "0x60009BE")]
	public virtual int Compare(string x, string y) { }

	[Address(RVA = "0x12AE1A0", Offset = "0x12AE1A0", Length = "0x78")]
	[Token(Token = "0x60009BF")]
	public virtual bool Equals(string x, string y) { }

	[Address(RVA = "0x12AE2A0", Offset = "0x12AE2A0", Length = "0x8C")]
	[Token(Token = "0x60009C1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12AE218", Offset = "0x12AE218", Length = "0x88")]
	[Token(Token = "0x60009C0")]
	public virtual int GetHashCode(string obj) { }

	[Address(RVA = "0x12AE32C", Offset = "0x12AE32C", Length = "0x64")]
	[Token(Token = "0x60009C2")]
	public virtual int GetHashCode() { }

}

