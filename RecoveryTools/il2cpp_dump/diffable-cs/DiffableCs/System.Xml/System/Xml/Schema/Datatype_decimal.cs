namespace System.Xml.Schema;

[Token(Token = "0x2000183")]
internal class Datatype_decimal : Datatype_anySimpleType
{
	[Token(Token = "0x400081A")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400081B")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x400081C")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x17000442")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A1EBC", Offset = "0x16A1EBC", Length = "0x8")]
		[Token(Token = "0x6000FFD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700043E")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A1DAC", Offset = "0x16A1DAC", Length = "0x58")]
		[Token(Token = "0x6000FF9")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000441")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A1E64", Offset = "0x16A1E64", Length = "0x58")]
		[Token(Token = "0x6000FFC")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700043F")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A1E04", Offset = "0x16A1E04", Length = "0x8")]
		[Token(Token = "0x6000FFA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000443")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A1EC4", Offset = "0x16A1EC4", Length = "0x8")]
		[Token(Token = "0x6000FFE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000440")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A1E0C", Offset = "0x16A1E0C", Length = "0x58")]
		[Token(Token = "0x6000FFB")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A2134", Offset = "0x16A2134", Length = "0x174")]
	[Token(Token = "0x6001002")]
	private static Datatype_decimal() { }

	[Address(RVA = "0x169C54C", Offset = "0x169C54C", Length = "0x54")]
	[Token(Token = "0x6001001")]
	public Datatype_decimal() { }

	[Address(RVA = "0x16A1ECC", Offset = "0x16A1ECC", Length = "0xF4")]
	[Token(Token = "0x6000FFF")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A1DA0", Offset = "0x16A1DA0", Length = "0xC")]
	[Token(Token = "0x6000FF8")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A1EBC", Offset = "0x16A1EBC", Length = "0x8")]
	[Token(Token = "0x6000FFD")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A1DAC", Offset = "0x16A1DAC", Length = "0x58")]
	[Token(Token = "0x6000FF9")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A1E64", Offset = "0x16A1E64", Length = "0x58")]
	[Token(Token = "0x6000FFC")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A1E04", Offset = "0x16A1E04", Length = "0x8")]
	[Token(Token = "0x6000FFA")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A1EC4", Offset = "0x16A1EC4", Length = "0x8")]
	[Token(Token = "0x6000FFE")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A1E0C", Offset = "0x16A1E0C", Length = "0x58")]
	[Token(Token = "0x6000FFB")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A1FC0", Offset = "0x16A1FC0", Length = "0x174")]
	[Token(Token = "0x6001000")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

