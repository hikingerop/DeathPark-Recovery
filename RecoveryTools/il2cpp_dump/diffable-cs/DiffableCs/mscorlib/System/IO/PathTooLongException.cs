namespace System.IO;

[Token(Token = "0x2000617")]
public class PathTooLongException : IOException
{

	[Address(RVA = "0x1259FD8", Offset = "0x1259FD8", Length = "0x5C")]
	[Token(Token = "0x6002D77")]
	public PathTooLongException() { }

	[Address(RVA = "0x125A034", Offset = "0x125A034", Length = "0x24")]
	[Token(Token = "0x6002D78")]
	public PathTooLongException(string message) { }

	[Address(RVA = "0x125A058", Offset = "0x125A058", Length = "0x8")]
	[Token(Token = "0x6002D79")]
	protected PathTooLongException(SerializationInfo info, StreamingContext context) { }

}

