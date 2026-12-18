namespace System.Xml.Schema;

[Token(Token = "0x20001B6")]
internal class Datatype_fixed : Datatype_decimal
{

	[Address(RVA = "0x169C824", Offset = "0x169C824", Length = "0x54")]
	[Token(Token = "0x60010F6")]
	public Datatype_fixed() { }

	[Address(RVA = "0x16A8050", Offset = "0x16A8050", Length = "0x318")]
	[Token(Token = "0x60010F4")]
	public virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	[Address(RVA = "0x16A85F4", Offset = "0x16A85F4", Length = "0x168")]
	[Token(Token = "0x60010F5")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

