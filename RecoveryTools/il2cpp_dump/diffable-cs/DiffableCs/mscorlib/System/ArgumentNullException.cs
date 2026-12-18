namespace System;

[Token(Token = "0x200008A")]
public class ArgumentNullException : ArgumentException
{

	[Address(RVA = "0x1225FC8", Offset = "0x1225FC8", Length = "0x5C")]
	[Token(Token = "0x60003A7")]
	public ArgumentNullException() { }

	[Address(RVA = "0x121E2B0", Offset = "0x121E2B0", Length = "0x6C")]
	[Token(Token = "0x60003A8")]
	public ArgumentNullException(string paramName) { }

	[Address(RVA = "0x1226024", Offset = "0x1226024", Length = "0x38")]
	[Token(Token = "0x60003A9")]
	public ArgumentNullException(string paramName, string message) { }

	[Address(RVA = "0x122605C", Offset = "0x122605C", Length = "0x4")]
	[Token(Token = "0x60003AA")]
	protected ArgumentNullException(SerializationInfo info, StreamingContext context) { }

}

