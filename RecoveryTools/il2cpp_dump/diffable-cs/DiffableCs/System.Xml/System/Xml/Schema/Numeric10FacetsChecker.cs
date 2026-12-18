namespace System.Xml.Schema;

[Token(Token = "0x20001BD")]
internal class Numeric10FacetsChecker : FacetsChecker
{
	[Token(Token = "0x4000863")]
	private static readonly Char[] signs; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000864")]
	private decimal maxValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000865")]
	private decimal minValue; //Field offset: 0x20

	[Address(RVA = "0x16AF7B4", Offset = "0x16AF7B4", Length = "0x94")]
	[Token(Token = "0x600114F")]
	private static Numeric10FacetsChecker() { }

	[Address(RVA = "0x16A22A8", Offset = "0x16A22A8", Length = "0x40")]
	[Token(Token = "0x6001146")]
	internal Numeric10FacetsChecker(decimal minVal, decimal maxVal) { }

	[Address(RVA = "0x16A8368", Offset = "0x16A8368", Length = "0x28C")]
	[Token(Token = "0x600114E")]
	internal Exception CheckTotalAndFractionDigits(decimal value, int totalDigits, int fractionDigits, bool checkTotal, bool checkFraction) { }

	[Address(RVA = "0x16AEE08", Offset = "0x16AEE08", Length = "0x70")]
	[Token(Token = "0x6001147")]
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AEE78", Offset = "0x16AEE78", Length = "0x5F0")]
	[Token(Token = "0x6001148")]
	internal virtual Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF58C", Offset = "0x16AF58C", Length = "0x8C")]
	[Token(Token = "0x6001149")]
	internal virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF618", Offset = "0x16AF618", Length = "0x8C")]
	[Token(Token = "0x600114A")]
	internal virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF6A4", Offset = "0x16AF6A4", Length = "0x8C")]
	[Token(Token = "0x600114B")]
	internal virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF730", Offset = "0x16AF730", Length = "0x84")]
	[Token(Token = "0x600114C")]
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AF468", Offset = "0x16AF468", Length = "0x124")]
	[Token(Token = "0x600114D")]
	internal bool MatchEnumeration(decimal value, ArrayList enumeration, XmlValueConverter valueConverter) { }

}

