namespace System.Xml.Schema;

[Token(Token = "0x20001C0")]
internal class DateTimeFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x169C188", Offset = "0x169C188", Length = "0x8")]
	[Token(Token = "0x600115F")]
	public DateTimeFacetsChecker() { }

	[Address(RVA = "0x16B028C", Offset = "0x16B028C", Length = "0x64")]
	[Token(Token = "0x600115B")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B02F0", Offset = "0x16B02F0", Length = "0x3E8")]
	[Token(Token = "0x600115C")]
	internal virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B0818", Offset = "0x16B0818", Length = "0x5C")]
	[Token(Token = "0x600115D")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B06D8", Offset = "0x16B06D8", Length = "0x140")]
	[Token(Token = "0x600115E")]
	private bool MatchEnumeration(DateTime value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

