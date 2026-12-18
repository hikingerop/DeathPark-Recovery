namespace System.Xml.Schema;

[Token(Token = "0x20001A8")]
internal class Datatype_int : Datatype_long
{
	[Token(Token = "0x4000831")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000832")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000833")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x17000498")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A54B0", Offset = "0x16A54B0", Length = "0x58")]
		[Token(Token = "0x600109F")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700049B")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A55D8", Offset = "0x16A55D8", Length = "0x58")]
		[Token(Token = "0x60010A3")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000499")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A5508", Offset = "0x16A5508", Length = "0x8")]
		[Token(Token = "0x60010A0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700049A")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A5580", Offset = "0x16A5580", Length = "0x58")]
		[Token(Token = "0x60010A2")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A5768", Offset = "0x16A5768", Length = "0x140")]
	[Token(Token = "0x60010A6")]
	private static Datatype_int() { }

	[Address(RVA = "0x169C97C", Offset = "0x169C97C", Length = "0x54")]
	[Token(Token = "0x60010A5")]
	public Datatype_int() { }

	[Address(RVA = "0x16A5510", Offset = "0x16A5510", Length = "0x70")]
	[Token(Token = "0x60010A1")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A54B0", Offset = "0x16A54B0", Length = "0x58")]
	[Token(Token = "0x600109F")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A55D8", Offset = "0x16A55D8", Length = "0x58")]
	[Token(Token = "0x60010A3")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A5508", Offset = "0x16A5508", Length = "0x8")]
	[Token(Token = "0x60010A0")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A5580", Offset = "0x16A5580", Length = "0x58")]
	[Token(Token = "0x60010A2")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A5630", Offset = "0x16A5630", Length = "0x138")]
	[Token(Token = "0x60010A4")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

