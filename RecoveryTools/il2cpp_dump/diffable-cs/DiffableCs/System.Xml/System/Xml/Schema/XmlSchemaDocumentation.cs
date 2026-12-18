namespace System.Xml.Schema;

[Token(Token = "0x2000210")]
public class XmlSchemaDocumentation : XmlSchemaObject
{
	[Token(Token = "0x4000B47")]
	private static XmlSchemaSimpleType languageType; //Field offset: 0x0
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B44")]
	private string source; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B45")]
	private string language; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B46")]
	private XmlNode[] markup; //Field offset: 0x48

	[Token(Token = "0x170005C6")]
	[XmlAttribute("xml:lang")]
	public string Language
	{
		[Address(RVA = "0x15B977C", Offset = "0x15B977C", Length = "0xC4")]
		[Token(Token = "0x6001520")]
		 set { } //Length: 196
	}

	[Token(Token = "0x170005C7")]
	[XmlAnyElement]
	[XmlText]
	public XmlNode[] Markup
	{
		[Address(RVA = "0x15B9840", Offset = "0x15B9840", Length = "0x8")]
		[Token(Token = "0x6001521")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005C5")]
	[XmlAttribute("source", DataType = "anyURI")]
	public string Source
	{
		[Address(RVA = "0x15B9774", Offset = "0x15B9774", Length = "0x8")]
		[Token(Token = "0x600151F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B9850", Offset = "0x15B9850", Length = "0xD8")]
	[Token(Token = "0x6001523")]
	private static XmlSchemaDocumentation() { }

	[Address(RVA = "0x15B9848", Offset = "0x15B9848", Length = "0x8")]
	[Token(Token = "0x6001522")]
	public XmlSchemaDocumentation() { }

	[Address(RVA = "0x15B977C", Offset = "0x15B977C", Length = "0xC4")]
	[Token(Token = "0x6001520")]
	public void set_Language(string value) { }

	[Address(RVA = "0x15B9840", Offset = "0x15B9840", Length = "0x8")]
	[Token(Token = "0x6001521")]
	public void set_Markup(XmlNode[] value) { }

	[Address(RVA = "0x15B9774", Offset = "0x15B9774", Length = "0x8")]
	[Token(Token = "0x600151F")]
	public void set_Source(string value) { }

}

