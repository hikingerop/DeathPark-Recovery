namespace System.Xml.Schema;

[Token(Token = "0x2000200")]
public class XmlSchemaAttributeGroupRef : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B09")]
	private XmlQualifiedName refName; //Field offset: 0x50

	[Token(Token = "0x1700058B")]
	[XmlAttribute("ref")]
	public XmlQualifiedName RefName
	{
		[Address(RVA = "0x15B6654", Offset = "0x15B6654", Length = "0x8")]
		[Token(Token = "0x6001495")]
		 get { } //Length: 8
		[Address(RVA = "0x15B665C", Offset = "0x15B665C", Length = "0x98")]
		[Token(Token = "0x6001496")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15B66F4", Offset = "0x15B66F4", Length = "0x68")]
	[Token(Token = "0x6001497")]
	public XmlSchemaAttributeGroupRef() { }

	[Address(RVA = "0x15B6654", Offset = "0x15B6654", Length = "0x8")]
	[Token(Token = "0x6001495")]
	public XmlQualifiedName get_RefName() { }

	[Address(RVA = "0x15B665C", Offset = "0x15B665C", Length = "0x98")]
	[Token(Token = "0x6001496")]
	public void set_RefName(XmlQualifiedName value) { }

}

