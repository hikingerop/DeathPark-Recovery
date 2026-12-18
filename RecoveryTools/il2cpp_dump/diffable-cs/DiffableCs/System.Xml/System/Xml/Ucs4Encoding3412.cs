namespace System.Xml;

[Token(Token = "0x20000D4")]
internal class Ucs4Encoding3412 : Ucs4Encoding
{

	[Token(Token = "0x170002D7")]
	public virtual string EncodingName
	{
		[Address(RVA = "0x16591E0", Offset = "0x16591E0", Length = "0x40")]
		[Token(Token = "0x6000B33")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1658F44", Offset = "0x1658F44", Length = "0x60")]
	[Token(Token = "0x6000B32")]
	public Ucs4Encoding3412() { }

	[Address(RVA = "0x16591E0", Offset = "0x16591E0", Length = "0x40")]
	[Token(Token = "0x6000B33")]
	public virtual string get_EncodingName() { }

	[Address(RVA = "0x1659220", Offset = "0x1659220", Length = "0x74")]
	[Token(Token = "0x6000B34")]
	public virtual Byte[] GetPreamble() { }

}

