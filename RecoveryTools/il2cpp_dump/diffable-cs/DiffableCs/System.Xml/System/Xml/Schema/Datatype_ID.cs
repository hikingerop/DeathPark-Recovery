namespace System.Xml.Schema;

[Token(Token = "0x20001A0")]
internal class Datatype_ID : Datatype_NCName
{

	[Token(Token = "0x17000481")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x16A4620", Offset = "0x16A4620", Length = "0x8")]
		[Token(Token = "0x6001076")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000480")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4618", Offset = "0x16A4618", Length = "0x8")]
		[Token(Token = "0x6001075")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169C974", Offset = "0x169C974", Length = "0x4")]
	[Token(Token = "0x6001077")]
	public Datatype_ID() { }

	[Address(RVA = "0x16A4620", Offset = "0x16A4620", Length = "0x8")]
	[Token(Token = "0x6001076")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x16A4618", Offset = "0x16A4618", Length = "0x8")]
	[Token(Token = "0x6001075")]
	public virtual XmlTypeCode get_TypeCode() { }

}

