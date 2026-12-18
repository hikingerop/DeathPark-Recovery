namespace System.Xml.Schema;

[Token(Token = "0x2000193")]
internal class Datatype_month : Datatype_dateTimeBase
{

	[Token(Token = "0x17000458")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A31A8", Offset = "0x16A31A8", Length = "0x8")]
		[Token(Token = "0x6001030")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CA2C", Offset = "0x169CA2C", Length = "0x58")]
	[Token(Token = "0x6001031")]
	internal Datatype_month() { }

	[Address(RVA = "0x16A31A8", Offset = "0x16A31A8", Length = "0x8")]
	[Token(Token = "0x6001030")]
	public virtual XmlTypeCode get_TypeCode() { }

}

