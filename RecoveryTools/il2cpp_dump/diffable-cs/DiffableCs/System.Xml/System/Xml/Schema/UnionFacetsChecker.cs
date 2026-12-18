namespace System.Xml.Schema;

[Token(Token = "0x20001C6")]
internal class UnionFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x155EF34", Offset = "0x155EF34", Length = "0x8")]
	[Token(Token = "0x6001178")]
	public UnionFacetsChecker() { }

	[Address(RVA = "0x155ED8C", Offset = "0x155ED8C", Length = "0xEC")]
	[Token(Token = "0x6001176")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155EE78", Offset = "0x155EE78", Length = "0xBC")]
	[Token(Token = "0x6001177")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

