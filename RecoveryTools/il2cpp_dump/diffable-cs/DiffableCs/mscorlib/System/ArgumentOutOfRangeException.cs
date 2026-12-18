namespace System;

[Token(Token = "0x200008B")]
public class ArgumentOutOfRangeException : ArgumentException
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001DC")]
	private object _actualValue; //Field offset: 0x98

	[Token(Token = "0x17000050")]
	public virtual string Message
	{
		[Address(RVA = "0x1226288", Offset = "0x1226288", Length = "0xAC")]
		[Token(Token = "0x60003B1")]
		 get { } //Length: 172
	}

	[Address(RVA = "0x1226060", Offset = "0x1226060", Length = "0x5C")]
	[Token(Token = "0x60003AB")]
	public ArgumentOutOfRangeException() { }

	[Address(RVA = "0x12260BC", Offset = "0x12260BC", Length = "0x6C")]
	[Token(Token = "0x60003AC")]
	public ArgumentOutOfRangeException(string paramName) { }

	[Address(RVA = "0x1221AC4", Offset = "0x1221AC4", Length = "0x38")]
	[Token(Token = "0x60003AD")]
	public ArgumentOutOfRangeException(string paramName, string message) { }

	[Address(RVA = "0x1222DD4", Offset = "0x1222DD4", Length = "0x3C")]
	[Token(Token = "0x60003AE")]
	public ArgumentOutOfRangeException(string paramName, object actualValue, string message) { }

	[Address(RVA = "0x1226128", Offset = "0x1226128", Length = "0xB0")]
	[Token(Token = "0x60003AF")]
	protected ArgumentOutOfRangeException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1226288", Offset = "0x1226288", Length = "0xAC")]
	[Token(Token = "0x60003B1")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12261D8", Offset = "0x12261D8", Length = "0xB0")]
	[Token(Token = "0x60003B0")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

