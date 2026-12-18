namespace System.Xml.Schema;

[Token(Token = "0x200022D")]
public class XmlSchemaInclude : XmlSchemaExternal
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B91")]
	private XmlSchemaAnnotation annotation; //Field offset: 0x68

	[Address(RVA = "0x15BADDC", Offset = "0x15BADDC", Length = "0x20")]
	[Token(Token = "0x60015C1")]
	public XmlSchemaInclude() { }

	[Address(RVA = "0x15BADFC", Offset = "0x15BADFC", Length = "0x8")]
	[Token(Token = "0x60015C2")]
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

}

