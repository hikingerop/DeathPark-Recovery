namespace System.Xml.Schema;

[Token(Token = "0x20001B7")]
internal class Datatype_uuid : Datatype_anySimpleType
{
	[Token(Token = "0x400084C")]
	private static readonly Type atomicValueType; //Field offset: 0x0
	[Token(Token = "0x400084D")]
	private static readonly Type listValueType; //Field offset: 0x8

	[Token(Token = "0x170004C1")]
	internal virtual Type ListValueType
	{
		[Address(RVA = "0x16A87B4", Offset = "0x16A87B4", Length = "0x58")]
		[Token(Token = "0x60010F8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004C2")]
	internal virtual RestrictionFlags ValidRestrictionFlags
	{
		[Address(RVA = "0x16A880C", Offset = "0x16A880C", Length = "0x8")]
		[Token(Token = "0x60010F9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004C0")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x16A875C", Offset = "0x16A875C", Length = "0x58")]
		[Token(Token = "0x60010F7")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x16A8B70", Offset = "0x16A8B70", Length = "0xB0")]
	[Token(Token = "0x60010FE")]
	private static Datatype_uuid() { }

	[Address(RVA = "0x169CF9C", Offset = "0x169CF9C", Length = "0x54")]
	[Token(Token = "0x60010FD")]
	public Datatype_uuid() { }

	[Address(RVA = "0x16A8814", Offset = "0x16A8814", Length = "0x9C")]
	[Token(Token = "0x60010FA")]
	internal virtual int Compare(object value1, object value2) { }

	[Address(RVA = "0x16A87B4", Offset = "0x16A87B4", Length = "0x58")]
	[Token(Token = "0x60010F8")]
	internal virtual Type get_ListValueType() { }

	[Address(RVA = "0x16A880C", Offset = "0x16A880C", Length = "0x8")]
	[Token(Token = "0x60010F9")]
	internal virtual RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x16A875C", Offset = "0x16A875C", Length = "0x58")]
	[Token(Token = "0x60010F7")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16A88B0", Offset = "0x16A88B0", Length = "0x20C")]
	[Token(Token = "0x60010FB")]
	public virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	[Address(RVA = "0x16A8ABC", Offset = "0x16A8ABC", Length = "0xB4")]
	[Token(Token = "0x60010FC")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

