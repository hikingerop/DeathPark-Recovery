namespace System.Xml.Schema;

[Token(Token = "0x20001BE")]
internal class Numeric2FacetsChecker : FacetsChecker
{

	[Address(RVA = "0x169C180", Offset = "0x169C180", Length = "0x8")]
	[Token(Token = "0x6001155")]
	public Numeric2FacetsChecker() { }

	[Address(RVA = "0x16AF848", Offset = "0x16AF848", Length = "0x60")]
	[Token(Token = "0x6001150")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF8A8", Offset = "0x16AF8A8", Length = "0x2AC")]
	[Token(Token = "0x6001151")]
	internal virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AFC18", Offset = "0x16AFC18", Length = "0x10")]
	[Token(Token = "0x6001152")]
	internal virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AFC28", Offset = "0x16AFC28", Length = "0x78")]
	[Token(Token = "0x6001153")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AFB54", Offset = "0x16AFB54", Length = "0xC4")]
	[Token(Token = "0x6001154")]
	private bool MatchEnumeration(double value, ArrayList enumeration, XmlValueConverter valueConverter) { }

}

