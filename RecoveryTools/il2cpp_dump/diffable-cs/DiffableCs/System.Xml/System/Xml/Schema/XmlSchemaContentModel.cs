namespace System.Xml.Schema;

[Token(Token = "0x200020B")]
public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
{

	[Token(Token = "0x170005B9")]
	[XmlIgnore]
	public abstract XmlSchemaContent Content
	{
		[Token(Token = "0x60014FE")]
		 get { } //Length: 0
		[Token(Token = "0x60014FF")]
		 set { } //Length: 0
	}

	[Address(RVA = "0x15B7334", Offset = "0x15B7334", Length = "0x8")]
	[Token(Token = "0x6001500")]
	protected XmlSchemaContentModel() { }

	[Token(Token = "0x60014FE")]
	public abstract XmlSchemaContent get_Content() { }

	[Token(Token = "0x60014FF")]
	public abstract void set_Content(XmlSchemaContent value) { }

}

