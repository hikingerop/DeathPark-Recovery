namespace System.Xml.Schema;

[Token(Token = "0x20001B3")]
internal class Datatype_QNameXdr : Datatype_anySimpleType
{
	[Token(Token = "0x4000848")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x4000849")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x170004BB")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A7AC8", Offset = "0x16A7AC8", Length = "0x58")]
		[Token(Token = "0x60010E7")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B9")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A77C0", Offset = "0x16A77C0", Length = "0x8")]
		[Token(Token = "0x60010E4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004BA")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A7A70", Offset = "0x16A7A70", Length = "0x58")]
		[Token(Token = "0x60010E6")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A7B20", Offset = "0x16A7B20", Length = "0xB0")]
	[Token(Token = "0x60010E9")]
	private static Datatype_QNameXdr() { }

	[Address(RVA = "0x169CC44", Offset = "0x169CC44", Length = "0x54")]
	[Token(Token = "0x60010E8")]
	public Datatype_QNameXdr() { }

	[Address(RVA = "0x16A7AC8", Offset = "0x16A7AC8", Length = "0x58")]
	[Token(Token = "0x60010E7")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A77C0", Offset = "0x16A77C0", Length = "0x8")]
	[Token(Token = "0x60010E4")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A7A70", Offset = "0x16A7A70", Length = "0x58")]
	[Token(Token = "0x60010E6")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A77C8", Offset = "0x16A77C8", Length = "0x2A8")]
	[Token(Token = "0x60010E5")]
	public virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

}

