namespace Mono.Security.Interface;

[Token(Token = "0x2000033")]
public sealed class TlsException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001F5")]
	private Alert alert; //Field offset: 0x90

	[Address(RVA = "0x110928C", Offset = "0x110928C", Length = "0x74")]
	[Token(Token = "0x6000157")]
	public TlsException(Alert alert, string message) { }

	[Address(RVA = "0x1109300", Offset = "0x1109300", Length = "0x74")]
	[Token(Token = "0x6000158")]
	public TlsException(AlertDescription description, string message) { }

}

