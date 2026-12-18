namespace System.Xml.Schema;

[Token(Token = "0x2000190")]
internal class Datatype_year : Datatype_dateTimeBase
{

	[Token(Token = "0x17000455")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3190", Offset = "0x16A3190", Length = "0x8")]
		[Token(Token = "0x600102A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CFF0", Offset = "0x169CFF0", Length = "0x58")]
	[Token(Token = "0x600102B")]
	internal Datatype_year() { }

	[Address(RVA = "0x16A3190", Offset = "0x16A3190", Length = "0x8")]
	[Token(Token = "0x600102A")]
	public virtual XmlTypeCode get_TypeCode() { }

}

