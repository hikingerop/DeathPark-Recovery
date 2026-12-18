namespace System.Xml.Schema;

[Token(Token = "0x20001BF")]
internal class DurationFacetsChecker : FacetsChecker
{

	[Address(RVA = "0x169C190", Offset = "0x169C190", Length = "0x8")]
	[Token(Token = "0x600115A")]
	public DurationFacetsChecker() { }

	[Address(RVA = "0x16AFCA0", Offset = "0x16AFCA0", Length = "0x108")]
	[Token(Token = "0x6001156")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AFDA8", Offset = "0x16AFDA8", Length = "0x354")]
	[Token(Token = "0x6001157")]
	internal virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B0214", Offset = "0x16B0214", Length = "0x78")]
	[Token(Token = "0x6001158")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B00FC", Offset = "0x16B00FC", Length = "0x118")]
	[Token(Token = "0x6001159")]
	private bool MatchEnumeration(TimeSpan value, ArrayList enumeration) { }

}

