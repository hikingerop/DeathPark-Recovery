namespace System.Xml.Schema;

[Token(Token = "0x200017D")]
internal class Datatype_anyAtomicType : Datatype_anySimpleType
{

	[Token(Token = "0x17000423")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x16A11A4", Offset = "0x16A11A4", Length = "0x8")]
		[Token(Token = "0x6000FC8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000424")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x16A11AC", Offset = "0x16A11AC", Length = "0x8")]
		[Token(Token = "0x6000FC9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169D0A8", Offset = "0x169D0A8", Length = "0x54")]
	[Token(Token = "0x6000FCA")]
	public Datatype_anyAtomicType() { }

	[Address(RVA = "0x16A114C", Offset = "0x16A114C", Length = "0x58")]
	[Token(Token = "0x6000FC7")]
	internal virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x16A11A4", Offset = "0x16A11A4", Length = "0x8")]
	[Token(Token = "0x6000FC8")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x16A11AC", Offset = "0x16A11AC", Length = "0x8")]
	[Token(Token = "0x6000FC9")]
	public virtual XmlTypeCode get_TypeCode() { }

}

