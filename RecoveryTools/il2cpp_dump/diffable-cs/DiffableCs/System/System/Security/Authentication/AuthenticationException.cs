namespace System.Security.Authentication;

[Token(Token = "0x20000C4")]
public class AuthenticationException : SystemException
{

	[Address(RVA = "0x16FF538", Offset = "0x16FF538", Length = "0x58")]
	[Token(Token = "0x6000489")]
	public AuthenticationException() { }

	[Address(RVA = "0x16FF590", Offset = "0x16FF590", Length = "0x8")]
	[Token(Token = "0x600048A")]
	public AuthenticationException(string message, Exception innerException) { }

	[Address(RVA = "0x16FF598", Offset = "0x16FF598", Length = "0x8")]
	[Token(Token = "0x600048B")]
	protected AuthenticationException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

