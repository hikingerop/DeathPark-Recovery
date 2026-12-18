namespace System.Xml.Schema;

[Token(Token = "0x200022C")]
public class XmlSchemaImport : XmlSchemaExternal
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B8F")]
	private string ns; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B90")]
	private XmlSchemaAnnotation annotation; //Field offset: 0x70

	[Token(Token = "0x17000603")]
	[XmlAttribute("namespace", DataType = "anyURI")]
	public string Namespace
	{
		[Address(RVA = "0x15BADC4", Offset = "0x15BADC4", Length = "0x8")]
		[Token(Token = "0x60015BE")]
		 get { } //Length: 8
		[Address(RVA = "0x15BADCC", Offset = "0x15BADCC", Length = "0x8")]
		[Token(Token = "0x60015BF")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15BADA4", Offset = "0x15BADA4", Length = "0x20")]
	[Token(Token = "0x60015BD")]
	public XmlSchemaImport() { }

	[Address(RVA = "0x15BADD4", Offset = "0x15BADD4", Length = "0x8")]
	[Token(Token = "0x60015C0")]
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x15BADC4", Offset = "0x15BADC4", Length = "0x8")]
	[Token(Token = "0x60015BE")]
	public string get_Namespace() { }

	[Address(RVA = "0x15BADCC", Offset = "0x15BADCC", Length = "0x8")]
	[Token(Token = "0x60015BF")]
	public void set_Namespace(string value) { }

}

