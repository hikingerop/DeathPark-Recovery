namespace System.Xml.Schema;

[Token(Token = "0x20001FD")]
public class XmlSchemaAppInfo : XmlSchemaObject
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AF4")]
	private string source; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AF5")]
	private XmlNode[] markup; //Field offset: 0x40

	[Token(Token = "0x17000573")]
	[XmlAnyElement]
	[XmlText]
	public XmlNode[] Markup
	{
		[Address(RVA = "0x15B5CD0", Offset = "0x15B5CD0", Length = "0x8")]
		[Token(Token = "0x6001464")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5CD8", Offset = "0x15B5CD8", Length = "0x8")]
		[Token(Token = "0x6001465")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000572")]
	[XmlAttribute("source", DataType = "anyURI")]
	public string Source
	{
		[Address(RVA = "0x15B5CC8", Offset = "0x15B5CC8", Length = "0x8")]
		[Token(Token = "0x6001463")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B5CE0", Offset = "0x15B5CE0", Length = "0x8")]
	[Token(Token = "0x6001466")]
	public XmlSchemaAppInfo() { }

	[Address(RVA = "0x15B5CD0", Offset = "0x15B5CD0", Length = "0x8")]
	[Token(Token = "0x6001464")]
	public XmlNode[] get_Markup() { }

	[Address(RVA = "0x15B5CD8", Offset = "0x15B5CD8", Length = "0x8")]
	[Token(Token = "0x6001465")]
	public void set_Markup(XmlNode[] value) { }

	[Address(RVA = "0x15B5CC8", Offset = "0x15B5CC8", Length = "0x8")]
	[Token(Token = "0x6001463")]
	public void set_Source(string value) { }

}

