namespace System.Xml.Schema;

[Token(Token = "0x20001A5")]
internal class Datatype_nonPositiveInteger : Datatype_integer
{
	[Token(Token = "0x400082C")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x0

	[Token(Token = "0x1700048E")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A4DD8", Offset = "0x16A4DD8", Length = "0x58")]
		[Token(Token = "0x600108D")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000490")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A4E38", Offset = "0x16A4E38", Length = "0x8")]
		[Token(Token = "0x600108F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700048F")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A4E30", Offset = "0x16A4E30", Length = "0x8")]
		[Token(Token = "0x600108E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16A4E40", Offset = "0x16A4E40", Length = "0x108")]
	[Token(Token = "0x6001091")]
	private static Datatype_nonPositiveInteger() { }

	[Address(RVA = "0x169CB40", Offset = "0x169CB40", Length = "0x4")]
	[Token(Token = "0x6001090")]
	public Datatype_nonPositiveInteger() { }

	[Address(RVA = "0x16A4DD8", Offset = "0x16A4DD8", Length = "0x58")]
	[Token(Token = "0x600108D")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A4E38", Offset = "0x16A4E38", Length = "0x8")]
	[Token(Token = "0x600108F")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A4E30", Offset = "0x16A4E30", Length = "0x8")]
	[Token(Token = "0x600108E")]
	public virtual XmlTypeCode get_TypeCode() { }

}

