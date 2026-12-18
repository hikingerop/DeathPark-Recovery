namespace System.IO;

[Token(Token = "0x200060C")]
public class EndOfStreamException : IOException
{

	[Address(RVA = "0x12565C8", Offset = "0x12565C8", Length = "0x5C")]
	[Token(Token = "0x6002D29")]
	public EndOfStreamException() { }

	[Address(RVA = "0x1256624", Offset = "0x1256624", Length = "0x24")]
	[Token(Token = "0x6002D2A")]
	public EndOfStreamException(string message) { }

	[Address(RVA = "0x1256648", Offset = "0x1256648", Length = "0x8")]
	[Token(Token = "0x6002D2B")]
	protected EndOfStreamException(SerializationInfo info, StreamingContext context) { }

}

