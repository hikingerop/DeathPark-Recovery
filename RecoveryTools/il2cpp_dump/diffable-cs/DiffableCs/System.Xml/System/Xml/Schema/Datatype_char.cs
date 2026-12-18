namespace System.Xml.Schema;

[Token(Token = "0x20001B5")]
internal class Datatype_char : Datatype_anySimpleType
{
	[Token(Token = "0x400084A")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400084B")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x170004BE")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A7C30", Offset = "0x16A7C30", Length = "0x58")]
		[Token(Token = "0x60010ED")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004BF")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A7C88", Offset = "0x16A7C88", Length = "0x8")]
		[Token(Token = "0x60010EE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004BD")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A7BD8", Offset = "0x16A7BD8", Length = "0x58")]
		[Token(Token = "0x60010EC")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A7FB4", Offset = "0x16A7FB4", Length = "0x9C")]
	[Token(Token = "0x60010F3")]
	private static Datatype_char() { }

	[Address(RVA = "0x169C340", Offset = "0x169C340", Length = "0x54")]
	[Token(Token = "0x60010F2")]
	public Datatype_char() { }

	[Address(RVA = "0x16A7C90", Offset = "0x16A7C90", Length = "0x84")]
	[Token(Token = "0x60010EF")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A7C30", Offset = "0x16A7C30", Length = "0x58")]
	[Token(Token = "0x60010ED")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A7C88", Offset = "0x16A7C88", Length = "0x8")]
	[Token(Token = "0x60010EE")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A7BD8", Offset = "0x16A7BD8", Length = "0x58")]
	[Token(Token = "0x60010EC")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A7D14", Offset = "0x16A7D14", Length = "0x200")]
	[Token(Token = "0x60010F0")]
	public virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	[Address(RVA = "0x16A7F14", Offset = "0x16A7F14", Length = "0xA0")]
	[Token(Token = "0x60010F1")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

