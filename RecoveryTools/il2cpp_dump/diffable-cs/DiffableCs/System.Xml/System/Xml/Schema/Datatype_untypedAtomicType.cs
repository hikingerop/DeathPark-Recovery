namespace System.Xml.Schema;

[Token(Token = "0x200017E")]
internal class Datatype_untypedAtomicType : Datatype_anyAtomicType
{

	[Token(Token = "0x17000425")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A120C", Offset = "0x16A120C", Length = "0x8")]
		[Token(Token = "0x6000FCC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000426")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A1214", Offset = "0x16A1214", Length = "0x8")]
		[Token(Token = "0x6000FCD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D150", Offset = "0x169D150", Length = "0x4")]
	[Token(Token = "0x6000FCE")]
	public Datatype_untypedAtomicType() { }

	[Address(RVA = "0x16A11B4", Offset = "0x16A11B4", Length = "0x58")]
	[Token(Token = "0x6000FCB")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A120C", Offset = "0x16A120C", Length = "0x8")]
	[Token(Token = "0x6000FCC")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A1214", Offset = "0x16A1214", Length = "0x8")]
	[Token(Token = "0x6000FCD")]
	public virtual XmlTypeCode get_TypeCode() { }

}

