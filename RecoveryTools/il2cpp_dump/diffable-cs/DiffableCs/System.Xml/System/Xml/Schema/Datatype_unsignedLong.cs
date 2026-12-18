namespace System.Xml.Schema;

[Token(Token = "0x20001AC")]
internal class Datatype_unsignedLong : Datatype_nonNegativeInteger
{
	[Token(Token = "0x400083B")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400083C")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x400083D")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x170004A7")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A6208", Offset = "0x16A6208", Length = "0x58")]
		[Token(Token = "0x60010BC")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004AA")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A6330", Offset = "0x16A6330", Length = "0x58")]
		[Token(Token = "0x60010C0")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004A8")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A6260", Offset = "0x16A6260", Length = "0x8")]
		[Token(Token = "0x60010BD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004A9")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A62D8", Offset = "0x16A62D8", Length = "0x58")]
		[Token(Token = "0x60010BF")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A6508", Offset = "0x16A6508", Length = "0x15C")]
	[Token(Token = "0x60010C3")]
	private static Datatype_unsignedLong() { }

	[Address(RVA = "0x169CEF4", Offset = "0x169CEF4", Length = "0x54")]
	[Token(Token = "0x60010C2")]
	public Datatype_unsignedLong() { }

	[Address(RVA = "0x16A6268", Offset = "0x16A6268", Length = "0x70")]
	[Token(Token = "0x60010BE")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A6208", Offset = "0x16A6208", Length = "0x58")]
	[Token(Token = "0x60010BC")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A6330", Offset = "0x16A6330", Length = "0x58")]
	[Token(Token = "0x60010C0")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A6260", Offset = "0x16A6260", Length = "0x8")]
	[Token(Token = "0x60010BD")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A62D8", Offset = "0x16A62D8", Length = "0x58")]
	[Token(Token = "0x60010BF")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A6388", Offset = "0x16A6388", Length = "0x180")]
	[Token(Token = "0x60010C1")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

