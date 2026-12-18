namespace System.Xml.Schema;

[Token(Token = "0x200019D")]
internal class Datatype_NMTOKEN : Datatype_token
{

	[Token(Token = "0x1700047D")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A4504", Offset = "0x16A4504", Length = "0x8")]
		[Token(Token = "0x600106E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700047C")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44FC", Offset = "0x16A44FC", Length = "0x8")]
		[Token(Token = "0x600106D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CB38", Offset = "0x169CB38", Length = "0x4")]
	[Token(Token = "0x600106F")]
	public Datatype_NMTOKEN() { }

	[Address(RVA = "0x16A4504", Offset = "0x16A4504", Length = "0x8")]
	[Token(Token = "0x600106E")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A44FC", Offset = "0x16A44FC", Length = "0x8")]
	[Token(Token = "0x600106D")]
	public virtual XmlTypeCode get_TypeCode() { }

}

