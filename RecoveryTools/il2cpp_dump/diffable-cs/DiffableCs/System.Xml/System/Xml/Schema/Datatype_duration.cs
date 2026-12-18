namespace System.Xml.Schema;

[Token(Token = "0x2000184")]
internal class Datatype_duration : Datatype_anySimpleType
{
	[Token(Token = "0x400081D")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400081E")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000448")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A2404", Offset = "0x16A2404", Length = "0x8")]
		[Token(Token = "0x6001008")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000444")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A22F4", Offset = "0x16A22F4", Length = "0x58")]
		[Token(Token = "0x6001004")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000447")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A23AC", Offset = "0x16A23AC", Length = "0x58")]
		[Token(Token = "0x6001007")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000445")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A234C", Offset = "0x16A234C", Length = "0x8")]
		[Token(Token = "0x6001005")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000449")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A240C", Offset = "0x16A240C", Length = "0x8")]
		[Token(Token = "0x6001009")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000446")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A2354", Offset = "0x16A2354", Length = "0x58")]
		[Token(Token = "0x6001006")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A2674", Offset = "0x16A2674", Length = "0xB0")]
	[Token(Token = "0x600100D")]
	private static Datatype_duration() { }

	[Address(RVA = "0x169C648", Offset = "0x169C648", Length = "0x54")]
	[Token(Token = "0x600100C")]
	public Datatype_duration() { }

	[Address(RVA = "0x16A2414", Offset = "0x16A2414", Length = "0xA8")]
	[Token(Token = "0x600100A")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A22E8", Offset = "0x16A22E8", Length = "0xC")]
	[Token(Token = "0x6001003")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A2404", Offset = "0x16A2404", Length = "0x8")]
	[Token(Token = "0x6001008")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A22F4", Offset = "0x16A22F4", Length = "0x58")]
	[Token(Token = "0x6001004")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A23AC", Offset = "0x16A23AC", Length = "0x58")]
	[Token(Token = "0x6001007")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A234C", Offset = "0x16A234C", Length = "0x8")]
	[Token(Token = "0x6001005")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A240C", Offset = "0x16A240C", Length = "0x8")]
	[Token(Token = "0x6001009")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A2354", Offset = "0x16A2354", Length = "0x58")]
	[Token(Token = "0x6001006")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A24BC", Offset = "0x16A24BC", Length = "0x1B8")]
	[Token(Token = "0x600100B")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

