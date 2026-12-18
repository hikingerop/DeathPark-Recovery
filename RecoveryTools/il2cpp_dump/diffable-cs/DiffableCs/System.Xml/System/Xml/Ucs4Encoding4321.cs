namespace System.Xml;

[Token(Token = "0x20000D2")]
internal class Ucs4Encoding4321 : Ucs4Encoding
{

	[Token(Token = "0x170002D5")]
	public virtual string EncodingName
	{
		[Address(RVA = "0x165906C", Offset = "0x165906C", Length = "0x40")]
		[Token(Token = "0x6000B2D")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1658D34", Offset = "0x1658D34", Length = "0x60")]
	[Token(Token = "0x6000B2C")]
	public Ucs4Encoding4321() { }

	[Address(RVA = "0x165906C", Offset = "0x165906C", Length = "0x40")]
	[Token(Token = "0x6000B2D")]
	public virtual string get_EncodingName() { }

	[Address(RVA = "0x16590AC", Offset = "0x16590AC", Length = "0x74")]
	[Token(Token = "0x6000B2E")]
	public virtual Byte[] GetPreamble() { }

}

