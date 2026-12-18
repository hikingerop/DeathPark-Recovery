namespace System.Xml;

[Token(Token = "0x20000D1")]
internal class Ucs4Encoding1234 : Ucs4Encoding
{

	[Token(Token = "0x170002D4")]
	public virtual string EncodingName
	{
		[Address(RVA = "0x1658FB0", Offset = "0x1658FB0", Length = "0x40")]
		[Token(Token = "0x6000B2A")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1658DE4", Offset = "0x1658DE4", Length = "0x60")]
	[Token(Token = "0x6000B29")]
	public Ucs4Encoding1234() { }

	[Address(RVA = "0x1658FB0", Offset = "0x1658FB0", Length = "0x40")]
	[Token(Token = "0x6000B2A")]
	public virtual string get_EncodingName() { }

	[Address(RVA = "0x1658FF0", Offset = "0x1658FF0", Length = "0x78")]
	[Token(Token = "0x6000B2B")]
	public virtual Byte[] GetPreamble() { }

}

