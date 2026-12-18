namespace System.Runtime;

[Token(Token = "0x2000319")]
public sealed class AmbiguousImplementationException : Exception
{

	[Address(RVA = "0x118B978", Offset = "0x118B978", Length = "0x80")]
	[Token(Token = "0x60019BF")]
	public AmbiguousImplementationException() { }

	[Address(RVA = "0x118B9F8", Offset = "0x118B9F8", Length = "0x78")]
	[Token(Token = "0x60019C0")]
	public AmbiguousImplementationException(string message) { }

	[Address(RVA = "0x118BA70", Offset = "0x118BA70", Length = "0x80")]
	[Token(Token = "0x60019C1")]
	private AmbiguousImplementationException(SerializationInfo info, StreamingContext context) { }

}

