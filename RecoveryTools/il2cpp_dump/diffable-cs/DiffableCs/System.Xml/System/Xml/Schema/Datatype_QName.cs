namespace System.Xml.Schema;

[Token(Token = "0x2000197")]
internal class Datatype_QName : Datatype_anySimpleType
{
	[Token(Token = "0x4000828")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000829")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000472")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A41B4", Offset = "0x16A41B4", Length = "0x8")]
		[Token(Token = "0x600105B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700046C")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A4094", Offset = "0x16A4094", Length = "0x58")]
		[Token(Token = "0x6001055")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000471")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A415C", Offset = "0x16A415C", Length = "0x58")]
		[Token(Token = "0x600105A")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700046E")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A40F4", Offset = "0x16A40F4", Length = "0x8")]
		[Token(Token = "0x6001057")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700046D")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A40EC", Offset = "0x16A40EC", Length = "0x8")]
		[Token(Token = "0x6001056")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700046F")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A40FC", Offset = "0x16A40FC", Length = "0x8")]
		[Token(Token = "0x6001058")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000470")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A4104", Offset = "0x16A4104", Length = "0x58")]
		[Token(Token = "0x6001059")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A4404", Offset = "0x16A4404", Length = "0xB0")]
	[Token(Token = "0x600105E")]
	private static Datatype_QName() { }

	[Address(RVA = "0x169CBF0", Offset = "0x169CBF0", Length = "0x54")]
	[Token(Token = "0x600105D")]
	public Datatype_QName() { }

	[Address(RVA = "0x16A4088", Offset = "0x16A4088", Length = "0xC")]
	[Token(Token = "0x6001054")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A41B4", Offset = "0x16A41B4", Length = "0x8")]
	[Token(Token = "0x600105B")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A4094", Offset = "0x16A4094", Length = "0x58")]
	[Token(Token = "0x6001055")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A415C", Offset = "0x16A415C", Length = "0x58")]
	[Token(Token = "0x600105A")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A40F4", Offset = "0x16A40F4", Length = "0x8")]
	[Token(Token = "0x6001057")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A40EC", Offset = "0x16A40EC", Length = "0x8")]
	[Token(Token = "0x6001056")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A40FC", Offset = "0x16A40FC", Length = "0x8")]
	[Token(Token = "0x6001058")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A4104", Offset = "0x16A4104", Length = "0x58")]
	[Token(Token = "0x6001059")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A41BC", Offset = "0x16A41BC", Length = "0x248")]
	[Token(Token = "0x600105C")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

