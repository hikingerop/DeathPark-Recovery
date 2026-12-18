namespace System;

[Token(Token = "0x20000ED")]
public class NotSupportedException : SystemException
{

	[Address(RVA = "0x1299E38", Offset = "0x1299E38", Length = "0x5C")]
	[Token(Token = "0x6000867")]
	public NotSupportedException() { }

	[Address(RVA = "0x1292AFC", Offset = "0x1292AFC", Length = "0x24")]
	[Token(Token = "0x6000868")]
	public NotSupportedException(string message) { }

	[Address(RVA = "0x1299E94", Offset = "0x1299E94", Length = "0x24")]
	[Token(Token = "0x6000869")]
	public NotSupportedException(string message, Exception innerException) { }

	[Address(RVA = "0x1299EB8", Offset = "0x1299EB8", Length = "0x8")]
	[Token(Token = "0x600086A")]
	protected NotSupportedException(SerializationInfo info, StreamingContext context) { }

}

