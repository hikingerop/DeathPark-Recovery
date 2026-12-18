namespace System.Reflection;

[Token(Token = "0x20004D4")]
public sealed class TargetInvocationException : ApplicationException
{

	[Address(RVA = "0x11E9A70", Offset = "0x11E9A70", Length = "0x6C")]
	[Token(Token = "0x60022A5")]
	public TargetInvocationException(Exception inner) { }

	[Address(RVA = "0x11E9ADC", Offset = "0x11E9ADC", Length = "0x24")]
	[Token(Token = "0x60022A6")]
	public TargetInvocationException(string message, Exception inner) { }

	[Address(RVA = "0x11E9B00", Offset = "0x11E9B00", Length = "0x8")]
	[Token(Token = "0x60022A7")]
	internal TargetInvocationException(SerializationInfo info, StreamingContext context) { }

}

