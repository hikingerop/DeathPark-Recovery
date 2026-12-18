namespace System.Xml.Schema;

[Token(Token = "0x20001AE")]
internal class Datatype_unsignedShort : Datatype_unsignedInt
{
	[Token(Token = "0x4000841")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000842")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000843")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x170004AF")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A6A78", Offset = "0x16A6A78", Length = "0x58")]
		[Token(Token = "0x60010CC")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B2")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A6BA0", Offset = "0x16A6BA0", Length = "0x58")]
		[Token(Token = "0x60010D0")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B0")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A6AD0", Offset = "0x16A6AD0", Length = "0x8")]
		[Token(Token = "0x60010CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004B1")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A6B48", Offset = "0x16A6B48", Length = "0x58")]
		[Token(Token = "0x60010CF")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A6D30", Offset = "0x16A6D30", Length = "0x15C")]
	[Token(Token = "0x60010D3")]
	private static Datatype_unsignedShort() { }

	[Address(RVA = "0x169CF48", Offset = "0x169CF48", Length = "0x54")]
	[Token(Token = "0x60010D2")]
	public Datatype_unsignedShort() { }

	[Address(RVA = "0x16A6AD8", Offset = "0x16A6AD8", Length = "0x70")]
	[Token(Token = "0x60010CE")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A6A78", Offset = "0x16A6A78", Length = "0x58")]
	[Token(Token = "0x60010CC")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A6BA0", Offset = "0x16A6BA0", Length = "0x58")]
	[Token(Token = "0x60010D0")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A6AD0", Offset = "0x16A6AD0", Length = "0x8")]
	[Token(Token = "0x60010CD")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A6B48", Offset = "0x16A6B48", Length = "0x58")]
	[Token(Token = "0x60010CF")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A6BF8", Offset = "0x16A6BF8", Length = "0x138")]
	[Token(Token = "0x60010D1")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

