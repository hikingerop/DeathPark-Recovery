namespace System.Xml.Schema;

[Token(Token = "0x200019F")]
internal class Datatype_NCName : Datatype_Name
{

	[Token(Token = "0x1700047F")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4514", Offset = "0x16A4514", Length = "0x8")]
		[Token(Token = "0x6001072")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CAE0", Offset = "0x169CAE0", Length = "0x4")]
	[Token(Token = "0x6001074")]
	public Datatype_NCName() { }

	[Address(RVA = "0x16A4514", Offset = "0x16A4514", Length = "0x8")]
	[Token(Token = "0x6001072")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A451C", Offset = "0x16A451C", Length = "0xFC")]
	[Token(Token = "0x6001073")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

