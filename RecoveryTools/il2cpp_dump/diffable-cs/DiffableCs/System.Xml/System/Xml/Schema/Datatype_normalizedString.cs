namespace System.Xml.Schema;

[Token(Token = "0x2000198")]
internal class Datatype_normalizedString : Datatype_string
{

	[Token(Token = "0x17000474")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A44BC", Offset = "0x16A44BC", Length = "0x8")]
		[Token(Token = "0x6001060")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000475")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A44C4", Offset = "0x16A44C4", Length = "0x8")]
		[Token(Token = "0x6001061")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000473")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44B4", Offset = "0x16A44B4", Length = "0x8")]
		[Token(Token = "0x600105F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CB44", Offset = "0x169CB44", Length = "0x4")]
	[Token(Token = "0x6001062")]
	public Datatype_normalizedString() { }

	[Address(RVA = "0x16A44BC", Offset = "0x16A44BC", Length = "0x8")]
	[Token(Token = "0x6001060")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A44C4", Offset = "0x16A44C4", Length = "0x8")]
	[Token(Token = "0x6001061")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A44B4", Offset = "0x16A44B4", Length = "0x8")]
	[Token(Token = "0x600105F")]
	public virtual XmlTypeCode get_TypeCode() { }

}

