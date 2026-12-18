namespace System;

[Token(Token = "0x20000A6")]
public class DllNotFoundException : TypeLoadException
{

	[Address(RVA = "0x127E82C", Offset = "0x127E82C", Length = "0x5C")]
	[Token(Token = "0x6000623")]
	public DllNotFoundException() { }

	[Address(RVA = "0x127E888", Offset = "0x127E888", Length = "0x24")]
	[Token(Token = "0x6000624")]
	public DllNotFoundException(string message) { }

	[Address(RVA = "0x127E8AC", Offset = "0x127E8AC", Length = "0x8")]
	[Token(Token = "0x6000625")]
	protected DllNotFoundException(SerializationInfo info, StreamingContext context) { }

}

