namespace System.Xml.Schema;

[Token(Token = "0x20001A9")]
internal class Datatype_short : Datatype_int
{
	[Token(Token = "0x4000834")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000835")]
	private static readonly Type listValueType; //Field offset: 0x8
	[Token(Token = "0x4000836")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	[Token(Token = "0x1700049C")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A58A8", Offset = "0x16A58A8", Length = "0x58")]
		[Token(Token = "0x60010A7")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700049F")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A59D0", Offset = "0x16A59D0", Length = "0x58")]
		[Token(Token = "0x60010AB")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700049D")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A5900", Offset = "0x16A5900", Length = "0x8")]
		[Token(Token = "0x60010A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700049E")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A5978", Offset = "0x16A5978", Length = "0x58")]
		[Token(Token = "0x60010AA")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A5B60", Offset = "0x16A5B60", Length = "0x140")]
	[Token(Token = "0x60010AE")]
	private static Datatype_short() { }

	[Address(RVA = "0x169CC98", Offset = "0x169CC98", Length = "0x54")]
	[Token(Token = "0x60010AD")]
	public Datatype_short() { }

	[Address(RVA = "0x16A5908", Offset = "0x16A5908", Length = "0x70")]
	[Token(Token = "0x60010A9")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A58A8", Offset = "0x16A58A8", Length = "0x58")]
	[Token(Token = "0x60010A7")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A59D0", Offset = "0x16A59D0", Length = "0x58")]
	[Token(Token = "0x60010AB")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A5900", Offset = "0x16A5900", Length = "0x8")]
	[Token(Token = "0x60010A8")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A5978", Offset = "0x16A5978", Length = "0x58")]
	[Token(Token = "0x60010AA")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A5A28", Offset = "0x16A5A28", Length = "0x138")]
	[Token(Token = "0x60010AC")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

