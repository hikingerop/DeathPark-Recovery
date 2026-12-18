namespace System.Xml.Schema;

[Token(Token = "0x2000182")]
internal class Datatype_double : Datatype_anySimpleType
{
	[Token(Token = "0x4000818")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000819")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x1700043C")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A1B4C", Offset = "0x16A1B4C", Length = "0x8")]
		[Token(Token = "0x6000FF2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000438")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A1A3C", Offset = "0x16A1A3C", Length = "0x58")]
		[Token(Token = "0x6000FEE")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700043B")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A1AF4", Offset = "0x16A1AF4", Length = "0x58")]
		[Token(Token = "0x6000FF1")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000439")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A1A94", Offset = "0x16A1A94", Length = "0x8")]
		[Token(Token = "0x6000FEF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700043D")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A1B54", Offset = "0x16A1B54", Length = "0x8")]
		[Token(Token = "0x6000FF3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700043A")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A1A9C", Offset = "0x16A1A9C", Length = "0x58")]
		[Token(Token = "0x6000FF0")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A1D04", Offset = "0x16A1D04", Length = "0x9C")]
	[Token(Token = "0x6000FF7")]
	private static Datatype_double() { }

	[Address(RVA = "0x169C5A0", Offset = "0x169C5A0", Length = "0x54")]
	[Token(Token = "0x6000FF6")]
	public Datatype_double() { }

	[Address(RVA = "0x16A1B5C", Offset = "0x16A1B5C", Length = "0x70")]
	[Token(Token = "0x6000FF4")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A1A30", Offset = "0x16A1A30", Length = "0xC")]
	[Token(Token = "0x6000FED")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A1B4C", Offset = "0x16A1B4C", Length = "0x8")]
	[Token(Token = "0x6000FF2")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A1A3C", Offset = "0x16A1A3C", Length = "0x58")]
	[Token(Token = "0x6000FEE")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A1AF4", Offset = "0x16A1AF4", Length = "0x58")]
	[Token(Token = "0x6000FF1")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A1A94", Offset = "0x16A1A94", Length = "0x8")]
	[Token(Token = "0x6000FEF")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A1B54", Offset = "0x16A1B54", Length = "0x8")]
	[Token(Token = "0x6000FF3")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A1A9C", Offset = "0x16A1A9C", Length = "0x58")]
	[Token(Token = "0x6000FF0")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A1BCC", Offset = "0x16A1BCC", Length = "0x138")]
	[Token(Token = "0x6000FF5")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

