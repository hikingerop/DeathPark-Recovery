namespace System.Xml.Schema;

[Token(Token = "0x200019A")]
internal class Datatype_token : Datatype_normalizedString
{

	[Token(Token = "0x17000479")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A44E4", Offset = "0x16A44E4", Length = "0x8")]
		[Token(Token = "0x6001067")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000478")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A44DC", Offset = "0x16A44DC", Length = "0x8")]
		[Token(Token = "0x6001066")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169CE48", Offset = "0x169CE48", Length = "0x4")]
	[Token(Token = "0x6001068")]
	public Datatype_token() { }

	[Address(RVA = "0x16A44E4", Offset = "0x16A44E4", Length = "0x8")]
	[Token(Token = "0x6001067")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A44DC", Offset = "0x16A44DC", Length = "0x8")]
	[Token(Token = "0x6001066")]
	public virtual XmlTypeCode get_TypeCode() { }

}

