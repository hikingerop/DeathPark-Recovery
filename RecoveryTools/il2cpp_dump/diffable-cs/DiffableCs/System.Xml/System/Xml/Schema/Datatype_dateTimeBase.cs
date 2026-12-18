namespace System.Xml.Schema;

[Token(Token = "0x2000187")]
internal class Datatype_dateTimeBase : Datatype_anySimpleType
{
	[Token(Token = "0x400081F")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000820")]
	private static readonly Type listValueType; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000821")]
	private XsdDateTimeFlags dateTimeFlags; //Field offset: 0x38

	[Token(Token = "0x17000450")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A2C30", Offset = "0x16A2C30", Length = "0x8")]
		[Token(Token = "0x600101A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700044C")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A2AB8", Offset = "0x16A2AB8", Length = "0x58")]
		[Token(Token = "0x6001015")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700044F")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A2BD8", Offset = "0x16A2BD8", Length = "0x58")]
		[Token(Token = "0x6001019")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700044D")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A2B10", Offset = "0x16A2B10", Length = "0x8")]
		[Token(Token = "0x6001016")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000451")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A2C38", Offset = "0x16A2C38", Length = "0x8")]
		[Token(Token = "0x600101B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700044E")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A2B80", Offset = "0x16A2B80", Length = "0x58")]
		[Token(Token = "0x6001018")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A30C8", Offset = "0x16A30C8", Length = "0xB0")]
	[Token(Token = "0x600101E")]
	private static Datatype_dateTimeBase() { }

	[Address(RVA = "0x16A2B18", Offset = "0x16A2B18", Length = "0x68")]
	[Token(Token = "0x6001017")]
	internal Datatype_dateTimeBase(XsdDateTimeFlags dateTimeFlags) { }

	[Address(RVA = "0x16A2C40", Offset = "0x16A2C40", Length = "0x14C")]
	[Token(Token = "0x600101C")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A2AAC", Offset = "0x16A2AAC", Length = "0xC")]
	[Token(Token = "0x6001014")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A2C30", Offset = "0x16A2C30", Length = "0x8")]
	[Token(Token = "0x600101A")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A2AB8", Offset = "0x16A2AB8", Length = "0x58")]
	[Token(Token = "0x6001015")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A2BD8", Offset = "0x16A2BD8", Length = "0x58")]
	[Token(Token = "0x6001019")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A2B10", Offset = "0x16A2B10", Length = "0x8")]
	[Token(Token = "0x6001016")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A2C38", Offset = "0x16A2C38", Length = "0x8")]
	[Token(Token = "0x600101B")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A2B80", Offset = "0x16A2B80", Length = "0x58")]
	[Token(Token = "0x6001018")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A2D8C", Offset = "0x16A2D8C", Length = "0x33C")]
	[Token(Token = "0x600101D")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

