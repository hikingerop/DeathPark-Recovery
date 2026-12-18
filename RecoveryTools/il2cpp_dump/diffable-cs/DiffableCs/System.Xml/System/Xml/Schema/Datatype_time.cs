namespace System.Xml.Schema;

[Token(Token = "0x200018D")]
internal class Datatype_time : Datatype_dateTimeBase
{

	[Token(Token = "0x17000452")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3178", Offset = "0x16A3178", Length = "0x8")]
		[Token(Token = "0x6001024")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CD40", Offset = "0x169CD40", Length = "0x58")]
	[Token(Token = "0x6001025")]
	internal Datatype_time() { }

	[Address(RVA = "0x16A3178", Offset = "0x16A3178", Length = "0x8")]
	[Token(Token = "0x6001024")]
	public virtual XmlTypeCode get_TypeCode() { }

}

