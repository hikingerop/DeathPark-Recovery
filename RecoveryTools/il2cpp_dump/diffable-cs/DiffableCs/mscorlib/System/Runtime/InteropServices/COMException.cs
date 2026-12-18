namespace System.Runtime.InteropServices;

[Token(Token = "0x2000418")]
public class COMException : ExternalException
{

	[Address(RVA = "0x11D7780", Offset = "0x11D7780", Length = "0x4")]
	[Token(Token = "0x6001F70")]
	public COMException() { }

	[Address(RVA = "0x11D7784", Offset = "0x11D7784", Length = "0x8")]
	[Token(Token = "0x6001F71")]
	protected COMException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11D778C", Offset = "0x11D778C", Length = "0x1E8")]
	[Token(Token = "0x6001F72")]
	public virtual string ToString() { }

}

