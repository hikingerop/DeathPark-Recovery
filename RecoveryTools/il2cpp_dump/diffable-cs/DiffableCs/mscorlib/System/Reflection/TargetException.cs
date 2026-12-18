namespace System.Reflection;

[Token(Token = "0x20004D3")]
public class TargetException : ApplicationException
{

	[Address(RVA = "0x11E9A18", Offset = "0x11E9A18", Length = "0x2C")]
	[Token(Token = "0x60022A1")]
	public TargetException() { }

	[Address(RVA = "0x11E4004", Offset = "0x11E4004", Length = "0x28")]
	[Token(Token = "0x60022A2")]
	public TargetException(string message) { }

	[Address(RVA = "0x11E9A44", Offset = "0x11E9A44", Length = "0x24")]
	[Token(Token = "0x60022A3")]
	public TargetException(string message, Exception inner) { }

	[Address(RVA = "0x11E9A68", Offset = "0x11E9A68", Length = "0x8")]
	[Token(Token = "0x60022A4")]
	protected TargetException(SerializationInfo info, StreamingContext context) { }

}

