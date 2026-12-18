namespace System.Xml.Schema;

[Token(Token = "0x200023F")]
public class XmlSchemaSimpleContent : XmlSchemaContentModel
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BD7")]
	private XmlSchemaContent content; //Field offset: 0x50

	[Token(Token = "0x17000644")]
	[XmlElement("restriction", typeof(XmlSchemaSimpleContentRestriction))]
	[XmlElement("extension", typeof(XmlSchemaSimpleContentExtension))]
	public virtual XmlSchemaContent Content
	{
		[Address(RVA = "0x15C4B94", Offset = "0x15C4B94", Length = "0x8")]
		[Token(Token = "0x6001674")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4B9C", Offset = "0x15C4B9C", Length = "0x8")]
		[Token(Token = "0x6001675")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15C4BA4", Offset = "0x15C4BA4", Length = "0x8")]
	[Token(Token = "0x6001676")]
	public XmlSchemaSimpleContent() { }

	[Address(RVA = "0x15C4B94", Offset = "0x15C4B94", Length = "0x8")]
	[Token(Token = "0x6001674")]
	public virtual XmlSchemaContent get_Content() { }

	[Address(RVA = "0x15C4B9C", Offset = "0x15C4B9C", Length = "0x8")]
	[Token(Token = "0x6001675")]
	public virtual void set_Content(XmlSchemaContent value) { }

}

