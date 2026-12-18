namespace System.Xml.Schema;

[Token(Token = "0x20001C5")]
internal class ListFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x155ED84", Offset = "0x155ED84", Length = "0x8")]
	[Token(Token = "0x6001175")]
	public ListFacetsChecker() { }

	[Address(RVA = "0x155EAB0", Offset = "0x155EAB0", Length = "0x218")]
	[Token(Token = "0x6001173")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155ECC8", Offset = "0x155ECC8", Length = "0xBC")]
	[Token(Token = "0x6001174")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

