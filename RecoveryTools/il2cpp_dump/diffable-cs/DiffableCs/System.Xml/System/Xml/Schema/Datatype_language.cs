namespace System.Xml.Schema;

[Token(Token = "0x200019C")]
internal class Datatype_language : Datatype_token
{

	[Token(Token = "0x1700047B")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44F4", Offset = "0x16A44F4", Length = "0x8")]
		[Token(Token = "0x600106B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CA24", Offset = "0x169CA24", Length = "0x4")]
	[Token(Token = "0x600106C")]
	public Datatype_language() { }

	[Address(RVA = "0x16A44F4", Offset = "0x16A44F4", Length = "0x8")]
	[Token(Token = "0x600106B")]
	public virtual XmlTypeCode get_TypeCode() { }

}

