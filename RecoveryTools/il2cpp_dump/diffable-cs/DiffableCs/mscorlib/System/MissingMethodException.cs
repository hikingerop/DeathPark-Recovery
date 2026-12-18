namespace System;

[Token(Token = "0x20000E9")]
public class MissingMethodException : MissingMemberException
{

	[Token(Token = "0x1700008D")]
	public virtual string Message
	{
		[Address(RVA = "0x1299C38", Offset = "0x1299C38", Length = "0xE8")]
		[Token(Token = "0x600085F")]
		 get { } //Length: 232
	}

	[Address(RVA = "0x1299B84", Offset = "0x1299B84", Length = "0x5C")]
	[Token(Token = "0x600085B")]
	public MissingMethodException() { }

	[Address(RVA = "0x1299BE0", Offset = "0x1299BE0", Length = "0x24")]
	[Token(Token = "0x600085C")]
	public MissingMethodException(string message) { }

	[Address(RVA = "0x1299C04", Offset = "0x1299C04", Length = "0x2C")]
	[Token(Token = "0x600085D")]
	public MissingMethodException(string className, string methodName) { }

	[Address(RVA = "0x1299C30", Offset = "0x1299C30", Length = "0x8")]
	[Token(Token = "0x600085E")]
	protected MissingMethodException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1299C38", Offset = "0x1299C38", Length = "0xE8")]
	[Token(Token = "0x600085F")]
	public virtual string get_Message() { }

}

