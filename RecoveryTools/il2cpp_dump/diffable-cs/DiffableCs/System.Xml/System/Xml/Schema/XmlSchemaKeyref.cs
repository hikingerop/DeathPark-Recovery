namespace System.Xml.Schema;

[Token(Token = "0x200022B")]
public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B8E")]
	private XmlQualifiedName refer; //Field offset: 0x78

	[Token(Token = "0x17000602")]
	[XmlAttribute("refer")]
	public XmlQualifiedName Refer
	{
		[Address(RVA = "0x15BACA0", Offset = "0x15BACA0", Length = "0x8")]
		[Token(Token = "0x60015BA")]
		 get { } //Length: 8
		[Address(RVA = "0x15BACA8", Offset = "0x15BACA8", Length = "0x98")]
		[Token(Token = "0x60015BB")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15BAD40", Offset = "0x15BAD40", Length = "0x64")]
	[Token(Token = "0x60015BC")]
	public XmlSchemaKeyref() { }

	[Address(RVA = "0x15BACA0", Offset = "0x15BACA0", Length = "0x8")]
	[Token(Token = "0x60015BA")]
	public XmlQualifiedName get_Refer() { }

	[Address(RVA = "0x15BACA8", Offset = "0x15BACA8", Length = "0x98")]
	[Token(Token = "0x60015BB")]
	public void set_Refer(XmlQualifiedName value) { }

}

