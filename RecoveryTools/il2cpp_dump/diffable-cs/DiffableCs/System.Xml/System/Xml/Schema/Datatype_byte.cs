namespace System.Xml.Schema;

[Token(Token = "0x20001AA")]
internal class Datatype_byte : Datatype_short
{
	[Token(Token = "0x4000837")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000838")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000839")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x170004A0")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A5CA0", Offset = "0x16A5CA0", Length = "0x58")]
		[Token(Token = "0x60010AF")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004A3")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A5DC8", Offset = "0x16A5DC8", Length = "0x58")]
		[Token(Token = "0x60010B3")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004A1")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A5CF8", Offset = "0x16A5CF8", Length = "0x8")]
		[Token(Token = "0x60010B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004A2")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A5D70", Offset = "0x16A5D70", Length = "0x58")]
		[Token(Token = "0x60010B2")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A5F58", Offset = "0x16A5F58", Length = "0x140")]
	[Token(Token = "0x60010B6")]
	private static Datatype_byte() { }

	[Address(RVA = "0x169C2EC", Offset = "0x169C2EC", Length = "0x54")]
	[Token(Token = "0x60010B5")]
	public Datatype_byte() { }

	[Address(RVA = "0x16A5D00", Offset = "0x16A5D00", Length = "0x70")]
	[Token(Token = "0x60010B1")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A5CA0", Offset = "0x16A5CA0", Length = "0x58")]
	[Token(Token = "0x60010AF")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A5DC8", Offset = "0x16A5DC8", Length = "0x58")]
	[Token(Token = "0x60010B3")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A5CF8", Offset = "0x16A5CF8", Length = "0x8")]
	[Token(Token = "0x60010B0")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A5D70", Offset = "0x16A5D70", Length = "0x58")]
	[Token(Token = "0x60010B2")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A5E20", Offset = "0x16A5E20", Length = "0x138")]
	[Token(Token = "0x60010B4")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

