namespace System.Xml.Schema;

[Token(Token = "0x2000194")]
internal class Datatype_hexBinary : Datatype_anySimpleType
{
	[Token(Token = "0x4000822")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000823")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x1700045D")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A32CC", Offset = "0x16A32CC", Length = "0x8")]
		[Token(Token = "0x6001037")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000459")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A31BC", Offset = "0x16A31BC", Length = "0x58")]
		[Token(Token = "0x6001033")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700045C")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A3274", Offset = "0x16A3274", Length = "0x58")]
		[Token(Token = "0x6001036")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700045A")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3214", Offset = "0x16A3214", Length = "0x8")]
		[Token(Token = "0x6001034")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700045E")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A32D4", Offset = "0x16A32D4", Length = "0x8")]
		[Token(Token = "0x6001038")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700045B")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A321C", Offset = "0x16A321C", Length = "0x58")]
		[Token(Token = "0x6001035")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A354C", Offset = "0x16A354C", Length = "0xB0")]
	[Token(Token = "0x600103C")]
	private static Datatype_hexBinary() { }

	[Address(RVA = "0x169C920", Offset = "0x169C920", Length = "0x54")]
	[Token(Token = "0x600103B")]
	public Datatype_hexBinary() { }

	[Address(RVA = "0x16A32DC", Offset = "0x16A32DC", Length = "0xA8")]
	[Token(Token = "0x6001039")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A31B0", Offset = "0x16A31B0", Length = "0xC")]
	[Token(Token = "0x6001032")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A32CC", Offset = "0x16A32CC", Length = "0x8")]
	[Token(Token = "0x6001037")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A31BC", Offset = "0x16A31BC", Length = "0x58")]
	[Token(Token = "0x6001033")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A3274", Offset = "0x16A3274", Length = "0x58")]
	[Token(Token = "0x6001036")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A3214", Offset = "0x16A3214", Length = "0x8")]
	[Token(Token = "0x6001034")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A32D4", Offset = "0x16A32D4", Length = "0x8")]
	[Token(Token = "0x6001038")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A321C", Offset = "0x16A321C", Length = "0x58")]
	[Token(Token = "0x6001035")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A3384", Offset = "0x16A3384", Length = "0x1C8")]
	[Token(Token = "0x600103A")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

