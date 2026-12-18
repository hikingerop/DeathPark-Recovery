namespace System.Xml.Schema;

[Token(Token = "0x200017A")]
internal class Datatype_List : Datatype_anySimpleType
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400080D")]
	private DatatypeImplementation itemType; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400080E")]
	private int minListSize; //Field offset: 0x40

	[Token(Token = "0x17000413")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x169FAF4", Offset = "0x169FAF4", Length = "0x58")]
		[Token(Token = "0x6000FA8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000412")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x169FAD4", Offset = "0x169FAD4", Length = "0x20")]
		[Token(Token = "0x6000FA7")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x17000411")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x169FAB8", Offset = "0x169FAB8", Length = "0x1C")]
		[Token(Token = "0x6000FA6")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000414")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x169FB4C", Offset = "0x169FB4C", Length = "0x1C")]
		[Token(Token = "0x6000FA9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000415")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x169FB68", Offset = "0x169FB68", Length = "0x8")]
		[Token(Token = "0x6000FAA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000410")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x169FAA8", Offset = "0x169FAA8", Length = "0x10")]
		[Token(Token = "0x6000FA5")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x169E6F8", Offset = "0x169E6F8", Length = "0x70")]
	[Token(Token = "0x6000FA3")]
	internal Datatype_List(DatatypeImplementation type, int minListSize) { }

	[Address(RVA = "0x169F804", Offset = "0x169F804", Length = "0x2A4")]
	[Token(Token = "0x6000FA4")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x169F568", Offset = "0x169F568", Length = "0x29C")]
	[Token(Token = "0x6000FA2")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x169FAF4", Offset = "0x169FAF4", Length = "0x58")]
	[Token(Token = "0x6000FA8")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x169FAD4", Offset = "0x169FAD4", Length = "0x20")]
	[Token(Token = "0x6000FA7")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x169FAB8", Offset = "0x169FAB8", Length = "0x1C")]
	[Token(Token = "0x6000FA6")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x169FB4C", Offset = "0x169FB4C", Length = "0x1C")]
	[Token(Token = "0x6000FA9")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x169FB68", Offset = "0x169FB68", Length = "0x8")]
	[Token(Token = "0x6000FAA")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x169FAA8", Offset = "0x169FAA8", Length = "0x10")]
	[Token(Token = "0x6000FA5")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x169FB70", Offset = "0x169FB70", Length = "0x5CC")]
	[Token(Token = "0x6000FAB")]
	internal virtual Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue) { }

	[Address(RVA = "0x16A013C", Offset = "0x16A013C", Length = "0x424")]
	[Token(Token = "0x6000FAC")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

