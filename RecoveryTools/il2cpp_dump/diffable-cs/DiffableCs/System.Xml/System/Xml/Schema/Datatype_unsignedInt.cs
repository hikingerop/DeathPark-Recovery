namespace System.Xml.Schema;

[Token(Token = "0x20001AD")]
internal class Datatype_unsignedInt : Datatype_unsignedLong
{
	[Token(Token = "0x400083E")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400083F")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000840")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x170004AB")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A6664", Offset = "0x16A6664", Length = "0x58")]
		[Token(Token = "0x60010C4")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004AE")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A678C", Offset = "0x16A678C", Length = "0x58")]
		[Token(Token = "0x60010C8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004AC")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A66BC", Offset = "0x16A66BC", Length = "0x8")]
		[Token(Token = "0x60010C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004AD")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A6734", Offset = "0x16A6734", Length = "0x58")]
		[Token(Token = "0x60010C7")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A691C", Offset = "0x16A691C", Length = "0x15C")]
	[Token(Token = "0x60010CB")]
	private static Datatype_unsignedInt() { }

	[Address(RVA = "0x169CEA0", Offset = "0x169CEA0", Length = "0x54")]
	[Token(Token = "0x60010CA")]
	public Datatype_unsignedInt() { }

	[Address(RVA = "0x16A66C4", Offset = "0x16A66C4", Length = "0x70")]
	[Token(Token = "0x60010C6")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A6664", Offset = "0x16A6664", Length = "0x58")]
	[Token(Token = "0x60010C4")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A678C", Offset = "0x16A678C", Length = "0x58")]
	[Token(Token = "0x60010C8")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A66BC", Offset = "0x16A66BC", Length = "0x8")]
	[Token(Token = "0x60010C5")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A6734", Offset = "0x16A6734", Length = "0x58")]
	[Token(Token = "0x60010C7")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A67E4", Offset = "0x16A67E4", Length = "0x138")]
	[Token(Token = "0x60010C9")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

