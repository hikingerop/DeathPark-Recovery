namespace System.Xml.Schema;

[Token(Token = "0x200018F")]
internal class Datatype_yearMonth : Datatype_dateTimeBase
{

	[Token(Token = "0x17000454")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3188", Offset = "0x16A3188", Length = "0x8")]
		[Token(Token = "0x6001028")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D048", Offset = "0x169D048", Length = "0x58")]
	[Token(Token = "0x6001029")]
	internal Datatype_yearMonth() { }

	[Address(RVA = "0x16A3188", Offset = "0x16A3188", Length = "0x8")]
	[Token(Token = "0x6001028")]
	public virtual XmlTypeCode get_TypeCode() { }

}

