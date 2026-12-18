namespace System.Xml.Schema;

[Token(Token = "0x20001A4")]
internal class Datatype_integer : Datatype_decimal
{

	[Token(Token = "0x1700048D")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4C80", Offset = "0x16A4C80", Length = "0x8")]
		[Token(Token = "0x600108A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169C9D0", Offset = "0x169C9D0", Length = "0x54")]
	[Token(Token = "0x600108C")]
	public Datatype_integer() { }

	[Address(RVA = "0x16A4C80", Offset = "0x16A4C80", Length = "0x8")]
	[Token(Token = "0x600108A")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A4C88", Offset = "0x16A4C88", Length = "0x150")]
	[Token(Token = "0x600108B")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

