namespace System.Xml.Schema;

[Token(Token = "0x20001A3")]
internal class Datatype_NOTATION : Datatype_anySimpleType
{
	[Token(Token = "0x400082A")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400082B")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x1700048C")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A4774", Offset = "0x16A4774", Length = "0x8")]
		[Token(Token = "0x6001085")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000486")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A4654", Offset = "0x16A4654", Length = "0x58")]
		[Token(Token = "0x600107F")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700048B")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A471C", Offset = "0x16A471C", Length = "0x58")]
		[Token(Token = "0x6001084")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000488")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A46B4", Offset = "0x16A46B4", Length = "0x8")]
		[Token(Token = "0x6001081")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000487")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A46AC", Offset = "0x16A46AC", Length = "0x8")]
		[Token(Token = "0x6001080")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000489")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A46BC", Offset = "0x16A46BC", Length = "0x8")]
		[Token(Token = "0x6001082")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700048A")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A46C4", Offset = "0x16A46C4", Length = "0x58")]
		[Token(Token = "0x6001083")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A4BD0", Offset = "0x16A4BD0", Length = "0xB0")]
	[Token(Token = "0x6001089")]
	private static Datatype_NOTATION() { }

	[Address(RVA = "0x169CB48", Offset = "0x169CB48", Length = "0x54")]
	[Token(Token = "0x6001088")]
	public Datatype_NOTATION() { }

	[Address(RVA = "0x16A4648", Offset = "0x16A4648", Length = "0xC")]
	[Token(Token = "0x600107E")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A4774", Offset = "0x16A4774", Length = "0x8")]
	[Token(Token = "0x6001085")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A4654", Offset = "0x16A4654", Length = "0x58")]
	[Token(Token = "0x600107F")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A471C", Offset = "0x16A471C", Length = "0x58")]
	[Token(Token = "0x6001084")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A46B4", Offset = "0x16A46B4", Length = "0x8")]
	[Token(Token = "0x6001081")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A46AC", Offset = "0x16A46AC", Length = "0x8")]
	[Token(Token = "0x6001080")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A46BC", Offset = "0x16A46BC", Length = "0x8")]
	[Token(Token = "0x6001082")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A46C4", Offset = "0x16A46C4", Length = "0x58")]
	[Token(Token = "0x6001083")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A477C", Offset = "0x16A477C", Length = "0x248")]
	[Token(Token = "0x6001086")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	[Address(RVA = "0x16A49C4", Offset = "0x16A49C4", Length = "0x20C")]
	[Token(Token = "0x6001087")]
	internal virtual void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller) { }

}

