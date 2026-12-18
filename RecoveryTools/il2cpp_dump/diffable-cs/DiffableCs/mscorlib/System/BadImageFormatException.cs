namespace System;

[Token(Token = "0x2000095")]
public class BadImageFormatException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001FB")]
	private string _fileName; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001FC")]
	private string _fusionLog; //Field offset: 0x98

	[Token(Token = "0x1700005C")]
	public virtual string Message
	{
		[Address(RVA = "0x1226A4C", Offset = "0x1226A4C", Length = "0x18")]
		[Token(Token = "0x60003EB")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x12267D0", Offset = "0x12267D0", Length = "0x5C")]
	[Token(Token = "0x60003E5")]
	public BadImageFormatException() { }

	[Address(RVA = "0x122682C", Offset = "0x122682C", Length = "0x24")]
	[Token(Token = "0x60003E6")]
	public BadImageFormatException(string message) { }

	[Address(RVA = "0x1226850", Offset = "0x1226850", Length = "0x24")]
	[Token(Token = "0x60003E7")]
	public BadImageFormatException(string message, Exception inner) { }

	[Address(RVA = "0x1226874", Offset = "0x1226874", Length = "0x34")]
	[Token(Token = "0x60003E8")]
	public BadImageFormatException(string message, string fileName) { }

	[Address(RVA = "0x12268A8", Offset = "0x12268A8", Length = "0xB0")]
	[Token(Token = "0x60003E9")]
	protected BadImageFormatException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1226A4C", Offset = "0x1226A4C", Length = "0x18")]
	[Token(Token = "0x60003EB")]
	public virtual string get_Message() { }

	[Address(RVA = "0x1226958", Offset = "0x1226958", Length = "0xF4")]
	[Token(Token = "0x60003EA")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1226A64", Offset = "0x1226A64", Length = "0x78")]
	[Token(Token = "0x60003EC")]
	private void SetMessageField() { }

	[Address(RVA = "0x1226ADC", Offset = "0x1226ADC", Length = "0x1E4")]
	[Token(Token = "0x60003ED")]
	public virtual string ToString() { }

}

