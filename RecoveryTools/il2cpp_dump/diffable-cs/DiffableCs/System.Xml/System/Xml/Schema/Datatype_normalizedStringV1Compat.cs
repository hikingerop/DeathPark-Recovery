namespace System.Xml.Schema;

[Token(Token = "0x2000199")]
internal class Datatype_normalizedStringV1Compat : Datatype_string
{

	[Token(Token = "0x17000477")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A44D4", Offset = "0x16A44D4", Length = "0x8")]
		[Token(Token = "0x6001064")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000476")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44CC", Offset = "0x16A44CC", Length = "0x8")]
		[Token(Token = "0x6001063")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D0A0", Offset = "0x169D0A0", Length = "0x4")]
	[Token(Token = "0x6001065")]
	public Datatype_normalizedStringV1Compat() { }

	[Address(RVA = "0x16A44D4", Offset = "0x16A44D4", Length = "0x8")]
	[Token(Token = "0x6001064")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A44CC", Offset = "0x16A44CC", Length = "0x8")]
	[Token(Token = "0x6001063")]
	public virtual XmlTypeCode get_TypeCode() { }

}

