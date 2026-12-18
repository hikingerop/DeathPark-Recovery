namespace Mono.Xml;

[Token(Token = "0x200002E")]
internal class SmallXmlParserException : SystemException
{
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000CE")]
	private int line; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000CF")]
	private int column; //Field offset: 0x90

	[Address(RVA = "0x1128C04", Offset = "0x1128C04", Length = "0xC0")]
	[Token(Token = "0x6000098")]
	public SmallXmlParserException(string msg, int line, int column) { }

}

