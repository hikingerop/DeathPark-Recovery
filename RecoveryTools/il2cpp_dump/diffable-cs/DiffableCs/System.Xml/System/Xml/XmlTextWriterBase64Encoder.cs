namespace System.Xml;

[Token(Token = "0x200000A")]
internal class XmlTextWriterBase64Encoder : Base64Encoder
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000B")]
	private XmlTextEncoder xmlTextEncoder; //Field offset: 0x28

	[Address(RVA = "0x1533A8C", Offset = "0x1533A8C", Length = "0x24")]
	[Token(Token = "0x600000D")]
	internal XmlTextWriterBase64Encoder(XmlTextEncoder xmlTextEncoder) { }

	[Address(RVA = "0x1533AB0", Offset = "0x1533AB0", Length = "0x18")]
	[Token(Token = "0x600000E")]
	internal virtual void WriteChars(Char[] chars, int index, int count) { }

}

