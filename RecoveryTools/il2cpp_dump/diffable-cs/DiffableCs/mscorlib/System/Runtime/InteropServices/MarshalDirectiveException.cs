namespace System.Runtime.InteropServices;

[Token(Token = "0x2000414")]
public class MarshalDirectiveException : SystemException
{

	[Address(RVA = "0x11D73E0", Offset = "0x11D73E0", Length = "0x5C")]
	[Token(Token = "0x6001F60")]
	public MarshalDirectiveException() { }

	[Address(RVA = "0x11D743C", Offset = "0x11D743C", Length = "0x24")]
	[Token(Token = "0x6001F61")]
	public MarshalDirectiveException(string message) { }

	[Address(RVA = "0x11D7460", Offset = "0x11D7460", Length = "0x8")]
	[Token(Token = "0x6001F62")]
	protected MarshalDirectiveException(SerializationInfo info, StreamingContext context) { }

}

