namespace System.Xml.Schema;

[Token(Token = "0x2000181")]
internal class Datatype_float : Datatype_anySimpleType
{
	[Token(Token = "0x4000816")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000817")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000436")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A17DC", Offset = "0x16A17DC", Length = "0x8")]
		[Token(Token = "0x6000FE7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000432")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A16CC", Offset = "0x16A16CC", Length = "0x58")]
		[Token(Token = "0x6000FE3")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000435")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A1784", Offset = "0x16A1784", Length = "0x58")]
		[Token(Token = "0x6000FE6")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000433")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A1724", Offset = "0x16A1724", Length = "0x8")]
		[Token(Token = "0x6000FE4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000437")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A17E4", Offset = "0x16A17E4", Length = "0x8")]
		[Token(Token = "0x6000FE8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000434")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A172C", Offset = "0x16A172C", Length = "0x58")]
		[Token(Token = "0x6000FE5")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A1994", Offset = "0x16A1994", Length = "0x9C")]
	[Token(Token = "0x6000FEC")]
	private static Datatype_float() { }

	[Address(RVA = "0x169C878", Offset = "0x169C878", Length = "0x54")]
	[Token(Token = "0x6000FEB")]
	public Datatype_float() { }

	[Address(RVA = "0x16A17EC", Offset = "0x16A17EC", Length = "0x70")]
	[Token(Token = "0x6000FE9")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A16C0", Offset = "0x16A16C0", Length = "0xC")]
	[Token(Token = "0x6000FE2")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A17DC", Offset = "0x16A17DC", Length = "0x8")]
	[Token(Token = "0x6000FE7")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A16CC", Offset = "0x16A16CC", Length = "0x58")]
	[Token(Token = "0x6000FE3")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A1784", Offset = "0x16A1784", Length = "0x58")]
	[Token(Token = "0x6000FE6")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A1724", Offset = "0x16A1724", Length = "0x8")]
	[Token(Token = "0x6000FE4")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A17E4", Offset = "0x16A17E4", Length = "0x8")]
	[Token(Token = "0x6000FE8")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A172C", Offset = "0x16A172C", Length = "0x58")]
	[Token(Token = "0x6000FE5")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A185C", Offset = "0x16A185C", Length = "0x138")]
	[Token(Token = "0x6000FEA")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

