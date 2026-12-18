namespace System.Xml.Schema;

[Token(Token = "0x2000248")]
internal class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BEC")]
	private XmlSchemaChoice choice; //Field offset: 0x48

	[Token(Token = "0x17000659")]
	[XmlIgnore]
	internal XmlSchemaChoice Choice
	{
		[Address(RVA = "0x15C56B4", Offset = "0x15C56B4", Length = "0x8")]
		[Token(Token = "0x60016A7")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x15C56BC", Offset = "0x15C56BC", Length = "0x5C")]
	[Token(Token = "0x60016A8")]
	public XmlSchemaSubstitutionGroupV1Compat() { }

	[Address(RVA = "0x15C56B4", Offset = "0x15C56B4", Length = "0x8")]
	[Token(Token = "0x60016A7")]
	internal XmlSchemaChoice get_Choice() { }

}

