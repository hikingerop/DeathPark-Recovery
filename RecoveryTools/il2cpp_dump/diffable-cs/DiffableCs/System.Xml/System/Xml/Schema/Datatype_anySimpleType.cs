namespace System.Xml.Schema;

[Token(Token = "0x200017C")]
internal class Datatype_anySimpleType : DatatypeImplementation
{
	[Token(Token = "0x4000812")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000813")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x17000422")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A1024", Offset = "0x16A1024", Length = "0x8")]
		[Token(Token = "0x6000FC2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700041C")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A0F04", Offset = "0x16A0F04", Length = "0x58")]
		[Token(Token = "0x6000FBC")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700041F")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A0FBC", Offset = "0x16A0FBC", Length = "0x58")]
		[Token(Token = "0x6000FBF")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000420")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A1014", Offset = "0x16A1014", Length = "0x8")]
		[Token(Token = "0x6000FC0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700041E")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A0FB4", Offset = "0x16A0FB4", Length = "0x8")]
		[Token(Token = "0x6000FBE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000421")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A101C", Offset = "0x16A101C", Length = "0x8")]
		[Token(Token = "0x6000FC1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700041D")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A0F5C", Offset = "0x16A0F5C", Length = "0x58")]
		[Token(Token = "0x6000FBD")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A10B0", Offset = "0x16A10B0", Length = "0x9C")]
	[Token(Token = "0x6000FC6")]
	private static Datatype_anySimpleType() { }

	[Address(RVA = "0x169C198", Offset = "0x169C198", Length = "0x58")]
	[Token(Token = "0x6000FC5")]
	public Datatype_anySimpleType() { }

	[Address(RVA = "0x16A102C", Offset = "0x16A102C", Length = "0x5C")]
	[Token(Token = "0x6000FC3")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A0EAC", Offset = "0x16A0EAC", Length = "0x58")]
	[Token(Token = "0x6000FBB")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A1024", Offset = "0x16A1024", Length = "0x8")]
	[Token(Token = "0x6000FC2")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A0F04", Offset = "0x16A0F04", Length = "0x58")]
	[Token(Token = "0x6000FBC")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A0FBC", Offset = "0x16A0FBC", Length = "0x58")]
	[Token(Token = "0x6000FBF")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A1014", Offset = "0x16A1014", Length = "0x8")]
	[Token(Token = "0x6000FC0")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A0FB4", Offset = "0x16A0FB4", Length = "0x8")]
	[Token(Token = "0x6000FBE")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A101C", Offset = "0x16A101C", Length = "0x8")]
	[Token(Token = "0x6000FC1")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A0F5C", Offset = "0x16A0F5C", Length = "0x58")]
	[Token(Token = "0x6000FBD")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A1088", Offset = "0x16A1088", Length = "0x28")]
	[Token(Token = "0x6000FC4")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

