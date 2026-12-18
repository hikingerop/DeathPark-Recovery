namespace System.Xml.Schema;

[Token(Token = "0x200019E")]
internal class Datatype_Name : Datatype_token
{

	[Token(Token = "0x1700047E")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A450C", Offset = "0x16A450C", Length = "0x8")]
		[Token(Token = "0x6001070")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CADC", Offset = "0x169CADC", Length = "0x4")]
	[Token(Token = "0x6001071")]
	public Datatype_Name() { }

	[Address(RVA = "0x16A450C", Offset = "0x16A450C", Length = "0x8")]
	[Token(Token = "0x6001070")]
	public virtual XmlTypeCode get_TypeCode() { }

}

