namespace System.Xml.Schema;

[Token(Token = "0x200017F")]
internal class Datatype_string : Datatype_anySimpleType
{

	[Token(Token = "0x17000427")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A1228", Offset = "0x16A1228", Length = "0x8")]
		[Token(Token = "0x6000FD0")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000428")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A1230", Offset = "0x16A1230", Length = "0x58")]
		[Token(Token = "0x6000FD1")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700042A")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A1290", Offset = "0x16A1290", Length = "0x8")]
		[Token(Token = "0x6000FD3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000429")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A1288", Offset = "0x16A1288", Length = "0x8")]
		[Token(Token = "0x6000FD2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700042B")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A1298", Offset = "0x16A1298", Length = "0x8")]
		[Token(Token = "0x6000FD4")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x169CCEC", Offset = "0x169CCEC", Length = "0x54")]
	[Token(Token = "0x6000FD6")]
	public Datatype_string() { }

	[Address(RVA = "0x16A121C", Offset = "0x16A121C", Length = "0xC")]
	[Token(Token = "0x6000FCF")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A1228", Offset = "0x16A1228", Length = "0x8")]
	[Token(Token = "0x6000FD0")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A1230", Offset = "0x16A1230", Length = "0x58")]
	[Token(Token = "0x6000FD1")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A1290", Offset = "0x16A1290", Length = "0x8")]
	[Token(Token = "0x6000FD3")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A1288", Offset = "0x16A1288", Length = "0x8")]
	[Token(Token = "0x6000FD2")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A1298", Offset = "0x16A1298", Length = "0x8")]
	[Token(Token = "0x6000FD4")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A12A0", Offset = "0x16A12A0", Length = "0xD4")]
	[Token(Token = "0x6000FD5")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

