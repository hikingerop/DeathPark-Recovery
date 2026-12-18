namespace System;

[Token(Token = "0x20001AA")]
internal class ArraySpec : ModifierSpec
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000864")]
	private int dimensions; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000865")]
	private bool bound; //Field offset: 0x14

	[Address(RVA = "0x12ED11C", Offset = "0x12ED11C", Length = "0xC")]
	[Token(Token = "0x6000FEC")]
	internal ArraySpec(int dimensions, bool bound) { }

	[Address(RVA = "0x12ED1A0", Offset = "0x12ED1A0", Length = "0xA4")]
	[Token(Token = "0x6000FEE")]
	public override StringBuilder Append(StringBuilder sb) { }

	[Address(RVA = "0x12ED128", Offset = "0x12ED128", Length = "0x78")]
	[Token(Token = "0x6000FED")]
	public override Type Resolve(Type type) { }

	[Address(RVA = "0x12ED244", Offset = "0x12ED244", Length = "0x70")]
	[Token(Token = "0x6000FEF")]
	public virtual string ToString() { }

}

