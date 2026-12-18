namespace System.Xml.Schema;

[Token(Token = "0x20001AB")]
internal class Datatype_nonNegativeInteger : Datatype_integer
{
	[Token(Token = "0x400083A")]
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x0

	[Token(Token = "0x170004A4")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x16A6098", Offset = "0x16A6098", Length = "0x58")]
		[Token(Token = "0x60010B7")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170004A6")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x16A60F8", Offset = "0x16A60F8", Length = "0x8")]
		[Token(Token = "0x60010B9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004A5")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A60F0", Offset = "0x16A60F0", Length = "0x8")]
		[Token(Token = "0x60010B8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16A6100", Offset = "0x16A6100", Length = "0x108")]
	[Token(Token = "0x60010BB")]
	private static Datatype_nonNegativeInteger() { }

	[Address(RVA = "0x169CB3C", Offset = "0x169CB3C", Length = "0x4")]
	[Token(Token = "0x60010BA")]
	public Datatype_nonNegativeInteger() { }

	[Address(RVA = "0x16A6098", Offset = "0x16A6098", Length = "0x58")]
	[Token(Token = "0x60010B7")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x16A60F8", Offset = "0x16A60F8", Length = "0x8")]
	[Token(Token = "0x60010B9")]
	internal virtual bool get_HasValueFacets() { }

	[Address(RVA = "0x16A60F0", Offset = "0x16A60F0", Length = "0x8")]
	[Token(Token = "0x60010B8")]
	public virtual XmlTypeCode get_TypeCode() { }

}

