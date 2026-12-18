namespace System.Xml.Schema;

[Token(Token = "0x20001C4")]
internal class BinaryFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x155EAA8", Offset = "0x155EAA8", Length = "0x8")]
	[Token(Token = "0x6001172")]
	public BinaryFacetsChecker() { }

	[Address(RVA = "0x155E6B0", Offset = "0x155E6B0", Length = "0x90")]
	[Token(Token = "0x600116E")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155E740", Offset = "0x155E740", Length = "0x1C0")]
	[Token(Token = "0x600116F")]
	internal virtual Exception CheckValueFacets(Byte[] value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155EA24", Offset = "0x155EA24", Length = "0x84")]
	[Token(Token = "0x6001170")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x155E900", Offset = "0x155E900", Length = "0x124")]
	[Token(Token = "0x6001171")]
	private bool MatchEnumeration(Byte[] value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

