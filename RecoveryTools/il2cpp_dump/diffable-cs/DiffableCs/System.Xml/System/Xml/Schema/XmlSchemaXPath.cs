namespace System.Xml.Schema;

[Token(Token = "0x2000228")]
public class XmlSchemaXPath : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B8D")]
	private string xpath; //Field offset: 0x50

	[DefaultValue(null)]
	[Token(Token = "0x17000601")]
	[XmlAttribute("xpath")]
	public string XPath
	{
		[Address(RVA = "0x15BAC80", Offset = "0x15BAC80", Length = "0x8")]
		[Token(Token = "0x60015B5")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAC88", Offset = "0x15BAC88", Length = "0x8")]
		[Token(Token = "0x60015B6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BAC90", Offset = "0x15BAC90", Length = "0x8")]
	[Token(Token = "0x60015B7")]
	public XmlSchemaXPath() { }

	[Address(RVA = "0x15BAC80", Offset = "0x15BAC80", Length = "0x8")]
	[Token(Token = "0x60015B5")]
	public string get_XPath() { }

	[Address(RVA = "0x15BAC88", Offset = "0x15BAC88", Length = "0x8")]
	[Token(Token = "0x60015B6")]
	public void set_XPath(string value) { }

}

