namespace System.Xml.Schema;

[Token(Token = "0x200017B")]
internal class Datatype_union : Datatype_anySimpleType
{
	[Token(Token = "0x400080F")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000810")]
	private static readonly Type listValueType; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000811")]
	private XmlSchemaSimpleType[] types; //Field offset: 0x38

	[Token(Token = "0x1700041B")]
	internal XmlSchemaSimpleType[] BaseMemberTypes
	{
		[Address(RVA = "0x16A0788", Offset = "0x16A0788", Length = "0x8")]
		[Token(Token = "0x6000FB5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000418")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A06D0", Offset = "0x16A06D0", Length = "0x58")]
		[Token(Token = "0x6000FB2")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000419")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A0728", Offset = "0x16A0728", Length = "0x58")]
		[Token(Token = "0x6000FB3")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000417")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A06C8", Offset = "0x16A06C8", Length = "0x8")]
		[Token(Token = "0x6000FB1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700041A")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A0780", Offset = "0x16A0780", Length = "0x8")]
		[Token(Token = "0x6000FB4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000416")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A0670", Offset = "0x16A0670", Length = "0x58")]
		[Token(Token = "0x6000FB0")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A0E10", Offset = "0x16A0E10", Length = "0x9C")]
	[Token(Token = "0x6000FBA")]
	private static Datatype_union() { }

	[Address(RVA = "0x169E814", Offset = "0x169E814", Length = "0x68")]
	[Token(Token = "0x6000FAE")]
	internal Datatype_union(XmlSchemaSimpleType[] types) { }

	[Address(RVA = "0x16A056C", Offset = "0x16A056C", Length = "0x104")]
	[Token(Token = "0x6000FAF")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A0560", Offset = "0x16A0560", Length = "0xC")]
	[Token(Token = "0x6000FAD")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A0788", Offset = "0x16A0788", Length = "0x8")]
	[Token(Token = "0x6000FB5")]
	internal XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	[Address(RVA = "0x16A06D0", Offset = "0x16A06D0", Length = "0x58")]
	[Token(Token = "0x6000FB2")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A0728", Offset = "0x16A0728", Length = "0x58")]
	[Token(Token = "0x6000FB3")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A06C8", Offset = "0x16A06C8", Length = "0x8")]
	[Token(Token = "0x6000FB1")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A0780", Offset = "0x16A0780", Length = "0x8")]
	[Token(Token = "0x6000FB4")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A0670", Offset = "0x16A0670", Length = "0x58")]
	[Token(Token = "0x6000FB0")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x169E67C", Offset = "0x169E67C", Length = "0x7C")]
	[Token(Token = "0x6000FB6")]
	internal bool HasAtomicMembers() { }

	[Address(RVA = "0x169EA70", Offset = "0x169EA70", Length = "0x88")]
	[Token(Token = "0x6000FB7")]
	internal bool IsUnionBaseOf(DatatypeImplementation derivedType) { }

	[Address(RVA = "0x16A0790", Offset = "0x16A0790", Length = "0x1EC")]
	[Token(Token = "0x6000FB8")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	[Address(RVA = "0x16A097C", Offset = "0x16A097C", Length = "0x494")]
	[Token(Token = "0x6000FB9")]
	internal virtual Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

