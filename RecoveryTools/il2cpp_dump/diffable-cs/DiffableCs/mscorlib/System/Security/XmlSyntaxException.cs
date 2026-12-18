namespace System.Security;

[Token(Token = "0x20002A2")]
public sealed class XmlSyntaxException : SystemException
{

	[Address(RVA = "0x11634A4", Offset = "0x11634A4", Length = "0x8")]
	[Token(Token = "0x60016E1")]
	public XmlSyntaxException() { }

	[Address(RVA = "0x11634AC", Offset = "0x11634AC", Length = "0x8")]
	[Token(Token = "0x60016E2")]
	public XmlSyntaxException(int lineNumber) { }

	[Address(RVA = "0x11634B4", Offset = "0x11634B4", Length = "0x8")]
	[Token(Token = "0x60016E3")]
	public XmlSyntaxException(int lineNumber, string message) { }

	[Address(RVA = "0x11634BC", Offset = "0x11634BC", Length = "0x8")]
	[Token(Token = "0x60016E4")]
	private XmlSyntaxException(SerializationInfo info, StreamingContext context) { }

}

