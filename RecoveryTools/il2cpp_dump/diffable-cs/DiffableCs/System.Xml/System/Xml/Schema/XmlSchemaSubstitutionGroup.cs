namespace System.Xml.Schema;

[Token(Token = "0x2000247")]
internal class XmlSchemaSubstitutionGroup : XmlSchemaObject
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BEA")]
	private ArrayList membersList; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BEB")]
	private XmlQualifiedName examplar; //Field offset: 0x40

	[Token(Token = "0x17000658")]
	[XmlIgnore]
	internal XmlQualifiedName Examplar
	{
		[Address(RVA = "0x15C5608", Offset = "0x15C5608", Length = "0x8")]
		[Token(Token = "0x60016A4")]
		internal get { } //Length: 8
		[Address(RVA = "0x15C5610", Offset = "0x15C5610", Length = "0x8")]
		[Token(Token = "0x60016A5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000657")]
	[XmlIgnore]
	internal ArrayList Members
	{
		[Address(RVA = "0x15C5600", Offset = "0x15C5600", Length = "0x8")]
		[Token(Token = "0x60016A3")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x15C5618", Offset = "0x15C5618", Length = "0x9C")]
	[Token(Token = "0x60016A6")]
	public XmlSchemaSubstitutionGroup() { }

	[Address(RVA = "0x15C5608", Offset = "0x15C5608", Length = "0x8")]
	[Token(Token = "0x60016A4")]
	internal XmlQualifiedName get_Examplar() { }

	[Address(RVA = "0x15C5600", Offset = "0x15C5600", Length = "0x8")]
	[Token(Token = "0x60016A3")]
	internal ArrayList get_Members() { }

	[Address(RVA = "0x15C5610", Offset = "0x15C5610", Length = "0x8")]
	[Token(Token = "0x60016A5")]
	internal void set_Examplar(XmlQualifiedName value) { }

}

