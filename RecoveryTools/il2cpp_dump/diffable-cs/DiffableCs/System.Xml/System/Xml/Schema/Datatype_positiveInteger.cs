namespace System.Xml.Schema;

[Token(Token = "0x20001B0")]
internal class Datatype_positiveInteger : Datatype_nonNegativeInteger
{
	[Token(Token = "0x4000847")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x0

	[Token(Token = "0x170004B7")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A72A0", Offset = "0x16A72A0", Length = "0x58")]
		[Token(Token = "0x60010DC")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004B8")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A72F8", Offset = "0x16A72F8", Length = "0x8")]
		[Token(Token = "0x60010DD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16A7300", Offset = "0x16A7300", Length = "0x108")]
	[Token(Token = "0x60010DF")]
	private static Datatype_positiveInteger() { }

	[Address(RVA = "0x169CB9C", Offset = "0x169CB9C", Length = "0x54")]
	[Token(Token = "0x60010DE")]
	public Datatype_positiveInteger() { }

	[Address(RVA = "0x16A72A0", Offset = "0x16A72A0", Length = "0x58")]
	[Token(Token = "0x60010DC")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A72F8", Offset = "0x16A72F8", Length = "0x8")]
	[Token(Token = "0x60010DD")]
	public virtual XmlTypeCode get_TypeCode() { }

}

