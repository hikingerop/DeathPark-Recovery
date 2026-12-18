namespace System;

[AttributeUsage(6140, Inherited = False)]
[Token(Token = "0x20000F5")]
public sealed class ObsoleteAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000383")]
	private string _message; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000384")]
	private bool _error; //Field offset: 0x18

	[Token(Token = "0x17000095")]
	public bool IsError
	{
		[Address(RVA = "0x12A6DE4", Offset = "0x12A6DE4", Length = "0x8")]
		[Token(Token = "0x60008E5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000094")]
	public string Message
	{
		[Address(RVA = "0x12A6DDC", Offset = "0x12A6DDC", Length = "0x8")]
		[Token(Token = "0x60008E4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12A6D60", Offset = "0x12A6D60", Length = "0x20")]
	[Token(Token = "0x60008E1")]
	public ObsoleteAttribute() { }

	[Address(RVA = "0x12A6D80", Offset = "0x12A6D80", Length = "0x2C")]
	[Token(Token = "0x60008E2")]
	public ObsoleteAttribute(string message) { }

	[Address(RVA = "0x12A6DAC", Offset = "0x12A6DAC", Length = "0x30")]
	[Token(Token = "0x60008E3")]
	public ObsoleteAttribute(string message, bool error) { }

	[Address(RVA = "0x12A6DE4", Offset = "0x12A6DE4", Length = "0x8")]
	[Token(Token = "0x60008E5")]
	public bool get_IsError() { }

	[Address(RVA = "0x12A6DDC", Offset = "0x12A6DDC", Length = "0x8")]
	[Token(Token = "0x60008E4")]
	public string get_Message() { }

}

