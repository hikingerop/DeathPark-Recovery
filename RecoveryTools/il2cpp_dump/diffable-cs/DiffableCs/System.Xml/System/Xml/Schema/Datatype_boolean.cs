namespace System.Xml.Schema;

[Token(Token = "0x2000180")]
internal class Datatype_boolean : Datatype_anySimpleType
{
	[Token(Token = "0x4000814")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000815")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000430")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A1490", Offset = "0x16A1490", Length = "0x8")]
		[Token(Token = "0x6000FDC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700042C")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A1380", Offset = "0x16A1380", Length = "0x58")]
		[Token(Token = "0x6000FD8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700042F")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A1438", Offset = "0x16A1438", Length = "0x58")]
		[Token(Token = "0x6000FDB")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700042D")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A13D8", Offset = "0x16A13D8", Length = "0x8")]
		[Token(Token = "0x6000FD9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000431")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A1498", Offset = "0x16A1498", Length = "0x8")]
		[Token(Token = "0x6000FDD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700042E")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A13E0", Offset = "0x16A13E0", Length = "0x58")]
		[Token(Token = "0x6000FDA")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A1624", Offset = "0x16A1624", Length = "0x9C")]
	[Token(Token = "0x6000FE1")]
	private static Datatype_boolean() { }

	[Address(RVA = "0x169C298", Offset = "0x169C298", Length = "0x54")]
	[Token(Token = "0x6000FE0")]
	public Datatype_boolean() { }

	[Address(RVA = "0x16A14A0", Offset = "0x16A14A0", Length = "0x84")]
	[Token(Token = "0x6000FDE")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A1374", Offset = "0x16A1374", Length = "0xC")]
	[Token(Token = "0x6000FD7")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A1490", Offset = "0x16A1490", Length = "0x8")]
	[Token(Token = "0x6000FDC")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A1380", Offset = "0x16A1380", Length = "0x58")]
	[Token(Token = "0x6000FD8")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A1438", Offset = "0x16A1438", Length = "0x58")]
	[Token(Token = "0x6000FDB")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A13D8", Offset = "0x16A13D8", Length = "0x8")]
	[Token(Token = "0x6000FD9")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A1498", Offset = "0x16A1498", Length = "0x8")]
	[Token(Token = "0x6000FDD")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A13E0", Offset = "0x16A13E0", Length = "0x58")]
	[Token(Token = "0x6000FDA")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A1524", Offset = "0x16A1524", Length = "0x100")]
	[Token(Token = "0x6000FDF")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

