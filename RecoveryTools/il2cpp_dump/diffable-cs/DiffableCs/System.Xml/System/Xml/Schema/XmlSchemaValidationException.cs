namespace System.Xml.Schema;

[Token(Token = "0x200024B")]
public class XmlSchemaValidationException : XmlSchemaException
{

	[Address(RVA = "0x15C5F48", Offset = "0x15C5F48", Length = "0x8")]
	[Token(Token = "0x60016C9")]
	protected XmlSchemaValidationException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x15C5F58", Offset = "0x15C5F58", Length = "0xC")]
	[Token(Token = "0x60016CB")]
	public XmlSchemaValidationException() { }

	[Address(RVA = "0x15C5F64", Offset = "0x15C5F64", Length = "0xC0")]
	[Token(Token = "0x60016CC")]
	internal XmlSchemaValidationException(string res, string arg, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15C6024", Offset = "0x15C6024", Length = "0x30")]
	[Token(Token = "0x60016CD")]
	internal XmlSchemaValidationException(string res, String[] args, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15C6054", Offset = "0x15C6054", Length = "0x20")]
	[Token(Token = "0x60016CE")]
	internal XmlSchemaValidationException(string res, String[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15C5F50", Offset = "0x15C5F50", Length = "0x8")]
	[Token(Token = "0x60016CA")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

