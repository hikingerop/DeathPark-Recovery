namespace System.Xml.Schema;

[Token(Token = "0x20001A7")]
internal class Datatype_long : Datatype_integer
{
	[Token(Token = "0x400082E")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400082F")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000830")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x17000493")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A50B0", Offset = "0x16A50B0", Length = "0x58")]
		[Token(Token = "0x6001096")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000494")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A5108", Offset = "0x16A5108", Length = "0x8")]
		[Token(Token = "0x6001097")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000497")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A51E0", Offset = "0x16A51E0", Length = "0x58")]
		[Token(Token = "0x600109B")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000495")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A5110", Offset = "0x16A5110", Length = "0x8")]
		[Token(Token = "0x6001098")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000496")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A5188", Offset = "0x16A5188", Length = "0x58")]
		[Token(Token = "0x600109A")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A5370", Offset = "0x16A5370", Length = "0x140")]
	[Token(Token = "0x600109E")]
	private static Datatype_long() { }

	[Address(RVA = "0x169CA28", Offset = "0x169CA28", Length = "0x4")]
	[Token(Token = "0x600109D")]
	public Datatype_long() { }

	[Address(RVA = "0x16A5118", Offset = "0x16A5118", Length = "0x70")]
	[Token(Token = "0x6001099")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A50B0", Offset = "0x16A50B0", Length = "0x58")]
	[Token(Token = "0x6001096")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A5108", Offset = "0x16A5108", Length = "0x8")]
	[Token(Token = "0x6001097")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A51E0", Offset = "0x16A51E0", Length = "0x58")]
	[Token(Token = "0x600109B")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A5110", Offset = "0x16A5110", Length = "0x8")]
	[Token(Token = "0x6001098")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A5188", Offset = "0x16A5188", Length = "0x58")]
	[Token(Token = "0x600109A")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A5238", Offset = "0x16A5238", Length = "0x138")]
	[Token(Token = "0x600109C")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

