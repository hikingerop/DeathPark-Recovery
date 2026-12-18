namespace System.Security.Util;

[Token(Token = "0x20002B4")]
internal sealed class TokenizerStringBlock
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BAA")]
	internal String[] m_block; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BAB")]
	internal TokenizerStringBlock m_next; //Field offset: 0x18

	[Address(RVA = "0x11691E0", Offset = "0x11691E0", Length = "0x5C")]
	[Token(Token = "0x600174F")]
	public TokenizerStringBlock() { }

}

