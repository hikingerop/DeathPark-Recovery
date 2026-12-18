namespace System.Xml.Schema;

[Token(Token = "0x2000242")]
public class XmlSchemaSimpleType : XmlSchemaType
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000BE0")]
	private XmlSchemaSimpleTypeContent content; //Field offset: 0x98

	[Token(Token = "0x1700064D")]
	[XmlElement("restriction", typeof(XmlSchemaSimpleTypeRestriction))]
	[XmlElement("list", typeof(XmlSchemaSimpleTypeList))]
	[XmlElement("union", typeof(XmlSchemaSimpleTypeUnion))]
	public XmlSchemaSimpleTypeContent Content
	{
		[Address(RVA = "0x15C4F04", Offset = "0x15C4F04", Length = "0x8")]
		[Token(Token = "0x6001689")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4F0C", Offset = "0x15C4F0C", Length = "0x8")]
		[Token(Token = "0x600168A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15C4E8C", Offset = "0x15C4E8C", Length = "0x4")]
	[Token(Token = "0x6001688")]
	public XmlSchemaSimpleType() { }

	[Address(RVA = "0x15C4F14", Offset = "0x15C4F14", Length = "0xF4")]
	[Token(Token = "0x600168B")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15C4F04", Offset = "0x15C4F04", Length = "0x8")]
	[Token(Token = "0x6001689")]
	public XmlSchemaSimpleTypeContent get_Content() { }

	[Address(RVA = "0x15C4F0C", Offset = "0x15C4F0C", Length = "0x8")]
	[Token(Token = "0x600168A")]
	public void set_Content(XmlSchemaSimpleTypeContent value) { }

}

