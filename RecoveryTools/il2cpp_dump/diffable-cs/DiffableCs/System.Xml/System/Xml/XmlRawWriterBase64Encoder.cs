namespace System.Xml;

[Token(Token = "0x2000009")]
internal class XmlRawWriterBase64Encoder : Base64Encoder
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000A")]
	private XmlRawWriter rawWriter; //Field offset: 0x28

	[Address(RVA = "0x1533A48", Offset = "0x1533A48", Length = "0x24")]
	[Token(Token = "0x600000B")]
	internal XmlRawWriterBase64Encoder(XmlRawWriter rawWriter) { }

	[Address(RVA = "0x1533A6C", Offset = "0x1533A6C", Length = "0x20")]
	[Token(Token = "0x600000C")]
	internal virtual void WriteChars(Char[] chars, int index, int count) { }

}

