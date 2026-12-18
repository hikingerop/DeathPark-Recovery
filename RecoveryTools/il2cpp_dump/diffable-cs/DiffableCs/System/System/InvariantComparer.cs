namespace System;

[Token(Token = "0x2000076")]
internal class InvariantComparer : IComparer
{
	[Token(Token = "0x4000167")]
	internal static readonly InvariantComparer Default; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000166")]
	private CompareInfo m_compareInfo; //Field offset: 0x10

	[Address(RVA = "0x16D8E00", Offset = "0x16D8E00", Length = "0x58")]
	[Token(Token = "0x60001B4")]
	private static InvariantComparer() { }

	[Address(RVA = "0x16D8CA4", Offset = "0x16D8CA4", Length = "0x7C")]
	[Token(Token = "0x60001B2")]
	internal InvariantComparer() { }

	[Address(RVA = "0x16D8D20", Offset = "0x16D8D20", Length = "0xE0")]
	[Token(Token = "0x60001B3")]
	public override int Compare(object a, object b) { }

}

