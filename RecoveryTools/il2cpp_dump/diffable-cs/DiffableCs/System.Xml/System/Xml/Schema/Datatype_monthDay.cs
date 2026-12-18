namespace System.Xml.Schema;

[Token(Token = "0x2000191")]
internal class Datatype_monthDay : Datatype_dateTimeBase
{

	[Token(Token = "0x17000456")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A3198", Offset = "0x16A3198", Length = "0x8")]
		[Token(Token = "0x600102C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CA84", Offset = "0x169CA84", Length = "0x58")]
	[Token(Token = "0x600102D")]
	internal Datatype_monthDay() { }

	[Address(RVA = "0x16A3198", Offset = "0x16A3198", Length = "0x8")]
	[Token(Token = "0x600102C")]
	public virtual XmlTypeCode get_TypeCode() { }

}

