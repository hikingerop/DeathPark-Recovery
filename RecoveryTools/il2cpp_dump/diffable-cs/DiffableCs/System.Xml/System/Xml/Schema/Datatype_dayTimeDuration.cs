namespace System.Xml.Schema;

[Token(Token = "0x2000186")]
internal class Datatype_dayTimeDuration : Datatype_duration
{

	[Token(Token = "0x1700044B")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A2AA4", Offset = "0x16A2AA4", Length = "0x8")]
		[Token(Token = "0x6001012")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D0FC", Offset = "0x169D0FC", Length = "0x54")]
	[Token(Token = "0x6001013")]
	public Datatype_dayTimeDuration() { }

	[Address(RVA = "0x16A2AA4", Offset = "0x16A2AA4", Length = "0x8")]
	[Token(Token = "0x6001012")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x16A28E8", Offset = "0x16A28E8", Length = "0x1BC")]
	[Token(Token = "0x6001011")]
	internal virtual Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

