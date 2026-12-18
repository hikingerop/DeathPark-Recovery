namespace System.Xml.Schema;

[Token(Token = "0x200019B")]
internal class Datatype_tokenV1Compat : Datatype_normalizedStringV1Compat
{

	[Token(Token = "0x1700047A")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44EC", Offset = "0x16A44EC", Length = "0x8")]
		[Token(Token = "0x6001069")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D0A4", Offset = "0x169D0A4", Length = "0x4")]
	[Token(Token = "0x600106A")]
	public Datatype_tokenV1Compat() { }

	[Address(RVA = "0x16A44EC", Offset = "0x16A44EC", Length = "0x8")]
	[Token(Token = "0x6001069")]
	public virtual XmlTypeCode get_TypeCode() { }

}

