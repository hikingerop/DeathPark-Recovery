namespace Unity.Services.Core;

[Token(Token = "0x2000004")]
public class ServicesInitializationException : Exception
{

	[Address(RVA = "0x1999AB0", Offset = "0x1999AB0", Length = "0x58")]
	[Token(Token = "0x6000007")]
	public ServicesInitializationException() { }

	[Address(RVA = "0x1999B08", Offset = "0x1999B08", Length = "0x68")]
	[Token(Token = "0x6000008")]
	public ServicesInitializationException(string message) { }

	[Address(RVA = "0x1999B70", Offset = "0x1999B70", Length = "0x70")]
	[Token(Token = "0x6000009")]
	public ServicesInitializationException(string message, Exception innerException) { }

}

