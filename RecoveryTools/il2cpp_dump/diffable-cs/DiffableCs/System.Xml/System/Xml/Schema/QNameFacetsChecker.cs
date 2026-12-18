namespace System.Xml.Schema;

[Token(Token = "0x20001C2")]
internal class QNameFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x155E6A0", Offset = "0x155E6A0", Length = "0x8")]
	[Token(Token = "0x600116C")]
	public QNameFacetsChecker() { }

	[Address(RVA = "0x155E190", Offset = "0x155E190", Length = "0x120")]
	[Token(Token = "0x6001168")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155E2B0", Offset = "0x155E2B0", Length = "0x1D4")]
	[Token(Token = "0x6001169")]
	internal virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155E598", Offset = "0x155E598", Length = "0x108")]
	[Token(Token = "0x600116A")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155E484", Offset = "0x155E484", Length = "0x114")]
	[Token(Token = "0x600116B")]
	private bool MatchEnumeration(XmlQualifiedName value, ArrayList enumeration) { }

}

