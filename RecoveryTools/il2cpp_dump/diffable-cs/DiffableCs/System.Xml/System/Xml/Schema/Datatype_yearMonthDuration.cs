namespace System.Xml.Schema;

[Token(Token = "0x2000185")]
internal class Datatype_yearMonthDuration : Datatype_duration
{

	[Token(Token = "0x1700044A")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A28E0", Offset = "0x16A28E0", Length = "0x8")]
		[Token(Token = "0x600100F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D154", Offset = "0x169D154", Length = "0x54")]
	[Token(Token = "0x6001010")]
	public Datatype_yearMonthDuration() { }

	[Address(RVA = "0x16A28E0", Offset = "0x16A28E0", Length = "0x8")]
	[Token(Token = "0x600100F")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A2724", Offset = "0x16A2724", Length = "0x1BC")]
	[Token(Token = "0x600100E")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

