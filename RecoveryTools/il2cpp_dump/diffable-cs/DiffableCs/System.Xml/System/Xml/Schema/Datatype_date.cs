namespace System.Xml.Schema;

[Token(Token = "0x200018E")]
internal class Datatype_date : Datatype_dateTimeBase
{

	[Token(Token = "0x17000453")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3180", Offset = "0x16A3180", Length = "0x8")]
		[Token(Token = "0x6001026")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169C394", Offset = "0x169C394", Length = "0x58")]
	[Token(Token = "0x6001027")]
	internal Datatype_date() { }

	[Address(RVA = "0x16A3180", Offset = "0x16A3180", Length = "0x8")]
	[Token(Token = "0x6001026")]
	public virtual XmlTypeCode get_TypeCode() { }

}

