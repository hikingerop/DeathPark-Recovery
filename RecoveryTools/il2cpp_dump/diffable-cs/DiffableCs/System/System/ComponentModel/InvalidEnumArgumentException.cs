namespace System.ComponentModel;

[Token(Token = "0x2000105")]
public class InvalidEnumArgumentException : ArgumentException
{

	[Address(RVA = "0x17135AC", Offset = "0x17135AC", Length = "0xC")]
	[Token(Token = "0x600063D")]
	public InvalidEnumArgumentException() { }

	[Address(RVA = "0x17135B8", Offset = "0x17135B8", Length = "0x8")]
	[Token(Token = "0x600063E")]
	public InvalidEnumArgumentException(string message) { }

	[Address(RVA = "0x17135C0", Offset = "0x17135C0", Length = "0x8")]
	[Token(Token = "0x600063F")]
	protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context) { }

}

