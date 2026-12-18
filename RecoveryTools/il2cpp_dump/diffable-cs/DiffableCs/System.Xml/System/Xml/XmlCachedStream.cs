namespace System.Xml;

[Token(Token = "0x20000CD")]
internal class XmlCachedStream : MemoryStream
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400056E")]
	private Uri uri; //Field offset: 0x50

	[Address(RVA = "0x16574B4", Offset = "0x16574B4", Length = "0x164")]
	[Token(Token = "0x6000B0F")]
	internal XmlCachedStream(Uri uri, Stream stream) { }

}

