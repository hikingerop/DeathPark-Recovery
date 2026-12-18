namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x200018C")]
public class UnityException : Exception
{

	[Address(RVA = "0x1A35CA4", Offset = "0x1A35CA4", Length = "0x80")]
	[Token(Token = "0x6000AD1")]
	public UnityException() { }

	[Address(RVA = "0x1A33834", Offset = "0x1A33834", Length = "0x78")]
	[Token(Token = "0x6000AD2")]
	public UnityException(string message) { }

	[Address(RVA = "0x1A35D24", Offset = "0x1A35D24", Length = "0x80")]
	[Token(Token = "0x6000AD3")]
	protected UnityException(SerializationInfo info, StreamingContext context) { }

}

