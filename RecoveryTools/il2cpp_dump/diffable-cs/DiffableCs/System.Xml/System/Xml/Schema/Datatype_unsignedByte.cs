namespace System.Xml.Schema;

[Token(Token = "0x20001AF")]
internal class Datatype_unsignedByte : Datatype_unsignedShort
{
	[Token(Token = "0x4000844")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000845")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000846")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x170004B3")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A6E8C", Offset = "0x16A6E8C", Length = "0x58")]
		[Token(Token = "0x60010D4")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B6")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A6FB4", Offset = "0x16A6FB4", Length = "0x58")]
		[Token(Token = "0x60010D8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B4")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A6EE4", Offset = "0x16A6EE4", Length = "0x8")]
		[Token(Token = "0x60010D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004B5")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A6F5C", Offset = "0x16A6F5C", Length = "0x58")]
		[Token(Token = "0x60010D7")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A7144", Offset = "0x16A7144", Length = "0x15C")]
	[Token(Token = "0x60010DB")]
	private static Datatype_unsignedByte() { }

	[Address(RVA = "0x169CE4C", Offset = "0x169CE4C", Length = "0x54")]
	[Token(Token = "0x60010DA")]
	public Datatype_unsignedByte() { }

	[Address(RVA = "0x16A6EEC", Offset = "0x16A6EEC", Length = "0x70")]
	[Token(Token = "0x60010D6")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A6E8C", Offset = "0x16A6E8C", Length = "0x58")]
	[Token(Token = "0x60010D4")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A6FB4", Offset = "0x16A6FB4", Length = "0x58")]
	[Token(Token = "0x60010D8")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A6EE4", Offset = "0x16A6EE4", Length = "0x8")]
	[Token(Token = "0x60010D5")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A6F5C", Offset = "0x16A6F5C", Length = "0x58")]
	[Token(Token = "0x60010D7")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A700C", Offset = "0x16A700C", Length = "0x138")]
	[Token(Token = "0x60010D9")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

