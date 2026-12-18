namespace System.Xml.Schema;

[Token(Token = "0x20001C1")]
internal class StringFacetsChecker : FacetsChecker
{
	[Token(Token = "0x4000866")]
	private static Regex languagePattern; //Field offset: 0x0

	[Token(Token = "0x170004C4")]
	private static Regex LanguagePattern
	{
		[Address(RVA = "0x16B0874", Offset = "0x16B0874", Length = "0xB0")]
		[Token(Token = "0x6001160")]
		private get { } //Length: 176
	}

	[Address(RVA = "0x169C178", Offset = "0x169C178", Length = "0x8")]
	[Token(Token = "0x6001167")]
	public StringFacetsChecker() { }

	[Address(RVA = "0x16B098C", Offset = "0x16B098C", Length = "0x28C")]
	[Token(Token = "0x6001166")]
	private Exception CheckBuiltInFacets(string s, XmlTypeCode typeCode, bool verifyUri) { }

	[Address(RVA = "0x16B0924", Offset = "0x16B0924", Length = "0x60")]
	[Token(Token = "0x6001161")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B0984", Offset = "0x16B0984", Length = "0x8")]
	[Token(Token = "0x6001162")]
	internal virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16A3DB0", Offset = "0x16A3DB0", Length = "0x228")]
	[Token(Token = "0x6001163")]
	internal Exception CheckValueFacets(string value, XmlSchemaDatatype datatype, bool verifyUri) { }

	[Address(RVA = "0x16B0874", Offset = "0x16B0874", Length = "0xB0")]
	[Token(Token = "0x6001160")]
	private static Regex get_LanguagePattern() { }

	[Address(RVA = "0x16B0DE8", Offset = "0x16B0DE8", Length = "0x5C")]
	[Token(Token = "0x6001164")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16B0C18", Offset = "0x16B0C18", Length = "0x1D0")]
	[Token(Token = "0x6001165")]
	private bool MatchEnumeration(string value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

