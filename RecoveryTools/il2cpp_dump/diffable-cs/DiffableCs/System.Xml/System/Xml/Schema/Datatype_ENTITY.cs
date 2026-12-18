namespace System.Xml.Schema;

[Token(Token = "0x20001A2")]
internal class Datatype_ENTITY : Datatype_NCName
{

	[Token(Token = "0x17000485")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A4640", Offset = "0x16A4640", Length = "0x8")]
		[Token(Token = "0x600107C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000484")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4638", Offset = "0x16A4638", Length = "0x8")]
		[Token(Token = "0x600107B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169C69C", Offset = "0x169C69C", Length = "0x4")]
	[Token(Token = "0x600107D")]
	public Datatype_ENTITY() { }

	[Address(RVA = "0x16A4640", Offset = "0x16A4640", Length = "0x8")]
	[Token(Token = "0x600107C")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A4638", Offset = "0x16A4638", Length = "0x8")]
	[Token(Token = "0x600107B")]
	public virtual XmlTypeCode get_TypeCode() { }

}

