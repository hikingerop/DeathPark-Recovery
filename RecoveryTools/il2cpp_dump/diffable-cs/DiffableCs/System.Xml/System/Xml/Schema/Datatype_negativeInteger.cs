namespace System.Xml.Schema;

[Token(Token = "0x20001A6")]
internal class Datatype_negativeInteger : Datatype_nonPositiveInteger
{
	[Token(Token = "0x400082D")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x0

	[Token(Token = "0x17000491")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A4F48", Offset = "0x16A4F48", Length = "0x58")]
		[Token(Token = "0x6001092")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000492")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4FA0", Offset = "0x16A4FA0", Length = "0x8")]
		[Token(Token = "0x6001093")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16A4FA8", Offset = "0x16A4FA8", Length = "0x108")]
	[Token(Token = "0x6001095")]
	private static Datatype_negativeInteger() { }

	[Address(RVA = "0x169CAE4", Offset = "0x169CAE4", Length = "0x54")]
	[Token(Token = "0x6001094")]
	public Datatype_negativeInteger() { }

	[Address(RVA = "0x16A4F48", Offset = "0x16A4F48", Length = "0x58")]
	[Token(Token = "0x6001092")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A4FA0", Offset = "0x16A4FA0", Length = "0x8")]
	[Token(Token = "0x6001093")]
	public virtual XmlTypeCode get_TypeCode() { }

}

