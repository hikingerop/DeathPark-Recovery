namespace System.Runtime.InteropServices;

[Token(Token = "0x2000412")]
public class ExternalException : SystemException
{

	[Address(RVA = "0x11D7138", Offset = "0x11D7138", Length = "0x5C")]
	[Token(Token = "0x6001F59")]
	public ExternalException() { }

	[Address(RVA = "0x11D7194", Offset = "0x11D7194", Length = "0x24")]
	[Token(Token = "0x6001F5A")]
	public ExternalException(string message) { }

	[Address(RVA = "0x11D71B8", Offset = "0x11D71B8", Length = "0x28")]
	[Token(Token = "0x6001F5B")]
	public ExternalException(string message, int errorCode) { }

	[Address(RVA = "0x11D71E0", Offset = "0x11D71E0", Length = "0x8")]
	[Token(Token = "0x6001F5C")]
	protected ExternalException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11D71E8", Offset = "0x11D71E8", Length = "0x1E8")]
	[Token(Token = "0x6001F5D")]
	public virtual string ToString() { }

}

