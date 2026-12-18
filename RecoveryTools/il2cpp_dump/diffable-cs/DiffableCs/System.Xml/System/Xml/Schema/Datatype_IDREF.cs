namespace System.Xml.Schema;

[Token(Token = "0x20001A1")]
internal class Datatype_IDREF : Datatype_NCName
{

	[Token(Token = "0x17000483")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A4630", Offset = "0x16A4630", Length = "0x8")]
		[Token(Token = "0x6001079")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000482")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4628", Offset = "0x16A4628", Length = "0x8")]
		[Token(Token = "0x6001078")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169C978", Offset = "0x169C978", Length = "0x4")]
	[Token(Token = "0x600107A")]
	public Datatype_IDREF() { }

	[Address(RVA = "0x16A4630", Offset = "0x16A4630", Length = "0x8")]
	[Token(Token = "0x6001079")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A4628", Offset = "0x16A4628", Length = "0x8")]
	[Token(Token = "0x6001078")]
	public virtual XmlTypeCode get_TypeCode() { }

}

