namespace System;

[Token(Token = "0x2000089")]
public class ArgumentException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001DB")]
	private string _paramName; //Field offset: 0x90

	[Token(Token = "0x1700004F")]
	public virtual string Message
	{
		[Address(RVA = "0x1225F28", Offset = "0x1225F28", Length = "0xA0")]
		[Token(Token = "0x60003A6")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x1225D34", Offset = "0x1225D34", Length = "0x5C")]
	[Token(Token = "0x600039F")]
	public ArgumentException() { }

	[Address(RVA = "0x1224B4C", Offset = "0x1224B4C", Length = "0x24")]
	[Token(Token = "0x60003A0")]
	public ArgumentException(string message) { }

	[Address(RVA = "0x1225D90", Offset = "0x1225D90", Length = "0x24")]
	[Token(Token = "0x60003A1")]
	public ArgumentException(string message, Exception innerException) { }

	[Address(RVA = "0x1225DB4", Offset = "0x1225DB4", Length = "0x38")]
	[Token(Token = "0x60003A2")]
	public ArgumentException(string message, string paramName, Exception innerException) { }

	[Address(RVA = "0x121E31C", Offset = "0x121E31C", Length = "0x34")]
	[Token(Token = "0x60003A3")]
	public ArgumentException(string message, string paramName) { }

	[Address(RVA = "0x1225DEC", Offset = "0x1225DEC", Length = "0x88")]
	[Token(Token = "0x60003A4")]
	protected ArgumentException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1225F28", Offset = "0x1225F28", Length = "0xA0")]
	[Token(Token = "0x60003A6")]
	public virtual string get_Message() { }

	[Address(RVA = "0x1225E74", Offset = "0x1225E74", Length = "0xB4")]
	[Token(Token = "0x60003A5")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

