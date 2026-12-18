namespace System.Security.Util;

[Token(Token = "0x20002B3")]
internal sealed class TokenizerShortBlock
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BA8")]
	internal Int16[] m_block; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BA9")]
	internal TokenizerShortBlock m_next; //Field offset: 0x18

	[Address(RVA = "0x1169184", Offset = "0x1169184", Length = "0x5C")]
	[Token(Token = "0x600174E")]
	public TokenizerShortBlock() { }

}

