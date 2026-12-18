namespace System.Xml.Schema;

[Token(Token = "0x2000195")]
internal class Datatype_base64Binary : Datatype_anySimpleType
{
	[Token(Token = "0x4000824")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000825")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000463")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A3718", Offset = "0x16A3718", Length = "0x8")]
		[Token(Token = "0x6001042")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700045F")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A3608", Offset = "0x16A3608", Length = "0x58")]
		[Token(Token = "0x600103E")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000462")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A36C0", Offset = "0x16A36C0", Length = "0x58")]
		[Token(Token = "0x6001041")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000460")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3660", Offset = "0x16A3660", Length = "0x8")]
		[Token(Token = "0x600103F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000464")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A3720", Offset = "0x16A3720", Length = "0x8")]
		[Token(Token = "0x6001043")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000461")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A3668", Offset = "0x16A3668", Length = "0x58")]
		[Token(Token = "0x6001040")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A3994", Offset = "0x16A3994", Length = "0xB0")]
	[Token(Token = "0x6001047")]
	private static Datatype_base64Binary() { }

	[Address(RVA = "0x169C244", Offset = "0x169C244", Length = "0x54")]
	[Token(Token = "0x6001046")]
	public Datatype_base64Binary() { }

	[Address(RVA = "0x16A3728", Offset = "0x16A3728", Length = "0xA8")]
	[Token(Token = "0x6001044")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A35FC", Offset = "0x16A35FC", Length = "0xC")]
	[Token(Token = "0x600103D")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A3718", Offset = "0x16A3718", Length = "0x8")]
	[Token(Token = "0x6001042")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A3608", Offset = "0x16A3608", Length = "0x58")]
	[Token(Token = "0x600103E")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A36C0", Offset = "0x16A36C0", Length = "0x58")]
	[Token(Token = "0x6001041")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A3660", Offset = "0x16A3660", Length = "0x8")]
	[Token(Token = "0x600103F")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A3720", Offset = "0x16A3720", Length = "0x8")]
	[Token(Token = "0x6001043")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A3668", Offset = "0x16A3668", Length = "0x58")]
	[Token(Token = "0x6001040")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A37D0", Offset = "0x16A37D0", Length = "0x1C4")]
	[Token(Token = "0x6001045")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

