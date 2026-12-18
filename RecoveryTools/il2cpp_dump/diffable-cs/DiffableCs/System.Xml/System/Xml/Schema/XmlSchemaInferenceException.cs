namespace System.Xml.Schema;

[Token(Token = "0x20001CA")]
public class XmlSchemaInferenceException : XmlSchemaException
{

	[Address(RVA = "0x1568720", Offset = "0x1568720", Length = "0x8")]
	[Token(Token = "0x600119E")]
	protected XmlSchemaInferenceException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1568730", Offset = "0x1568730", Length = "0xC")]
	[Token(Token = "0x60011A0")]
	public XmlSchemaInferenceException() { }

	[Address(RVA = "0x1566514", Offset = "0x1566514", Length = "0xA4")]
	[Token(Token = "0x60011A1")]
	internal XmlSchemaInferenceException(string res, string arg) { }

	[Address(RVA = "0x155FA3C", Offset = "0x155FA3C", Length = "0x34")]
	[Token(Token = "0x60011A2")]
	internal XmlSchemaInferenceException(string res, int lineNumber, int linePosition) { }

	[Address(RVA = "0x1568728", Offset = "0x1568728", Length = "0x8")]
	[Token(Token = "0x600119F")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

