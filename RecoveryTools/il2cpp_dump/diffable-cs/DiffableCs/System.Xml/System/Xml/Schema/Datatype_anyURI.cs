namespace System.Xml.Schema;

[Token(Token = "0x2000196")]
internal class Datatype_anyURI : Datatype_anySimpleType
{
	[Token(Token = "0x4000826")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000827")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x1700046A")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A3B68", Offset = "0x16A3B68", Length = "0x8")]
		[Token(Token = "0x600104E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000465")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A3A50", Offset = "0x16A3A50", Length = "0x58")]
		[Token(Token = "0x6001049")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000468")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A3B08", Offset = "0x16A3B08", Length = "0x8")]
		[Token(Token = "0x600104C")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000469")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A3B10", Offset = "0x16A3B10", Length = "0x58")]
		[Token(Token = "0x600104D")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000466")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3AA8", Offset = "0x16A3AA8", Length = "0x8")]
		[Token(Token = "0x600104A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700046B")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A3B70", Offset = "0x16A3B70", Length = "0x8")]
		[Token(Token = "0x600104F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000467")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A3AB0", Offset = "0x16A3AB0", Length = "0x58")]
		[Token(Token = "0x600104B")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A3FD8", Offset = "0x16A3FD8", Length = "0xB0")]
	[Token(Token = "0x6001053")]
	private static Datatype_anyURI() { }

	[Address(RVA = "0x169C1F0", Offset = "0x169C1F0", Length = "0x54")]
	[Token(Token = "0x6001052")]
	public Datatype_anyURI() { }

	[Address(RVA = "0x16A3B78", Offset = "0x16A3B78", Length = "0xC8")]
	[Token(Token = "0x6001050")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A3A44", Offset = "0x16A3A44", Length = "0xC")]
	[Token(Token = "0x6001048")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A3B68", Offset = "0x16A3B68", Length = "0x8")]
	[Token(Token = "0x600104E")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A3A50", Offset = "0x16A3A50", Length = "0x58")]
	[Token(Token = "0x6001049")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A3B08", Offset = "0x16A3B08", Length = "0x8")]
	[Token(Token = "0x600104C")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A3B10", Offset = "0x16A3B10", Length = "0x58")]
	[Token(Token = "0x600104D")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A3AA8", Offset = "0x16A3AA8", Length = "0x8")]
	[Token(Token = "0x600104A")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A3B70", Offset = "0x16A3B70", Length = "0x8")]
	[Token(Token = "0x600104F")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A3AB0", Offset = "0x16A3AB0", Length = "0x58")]
	[Token(Token = "0x600104B")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A3C40", Offset = "0x16A3C40", Length = "0x170")]
	[Token(Token = "0x6001051")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

