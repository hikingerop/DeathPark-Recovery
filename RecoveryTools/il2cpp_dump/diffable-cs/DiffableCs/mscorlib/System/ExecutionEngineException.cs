namespace System;

[Obsolete("This type previously indicated an unspecified fatal error in the runtime. The runtime no longer raises this exception so this type is obsolete.")]
[Token(Token = "0x20000AC")]
public sealed class ExecutionEngineException : SystemException
{

	[Address(RVA = "0x127FC8C", Offset = "0x127FC8C", Length = "0x5C")]
	[Token(Token = "0x6000655")]
	public ExecutionEngineException() { }

	[Address(RVA = "0x127FCE8", Offset = "0x127FCE8", Length = "0x24")]
	[Token(Token = "0x6000656")]
	public ExecutionEngineException(string message) { }

	[Address(RVA = "0x127FD0C", Offset = "0x127FD0C", Length = "0x8")]
	[Token(Token = "0x6000657")]
	internal ExecutionEngineException(SerializationInfo info, StreamingContext context) { }

}

