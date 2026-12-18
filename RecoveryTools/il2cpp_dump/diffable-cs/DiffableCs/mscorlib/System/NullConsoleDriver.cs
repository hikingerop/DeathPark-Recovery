namespace System;

[Token(Token = "0x2000194")]
internal class NullConsoleDriver : IConsoleDriver
{
	[Token(Token = "0x400066D")]
	private static readonly ConsoleKeyInfo EmptyConsoleKeyInfo; //Field offset: 0x0

	[Address(RVA = "0x12E597C", Offset = "0x12E597C", Length = "0x84")]
	[Token(Token = "0x6000F52")]
	private static NullConsoleDriver() { }

	[Address(RVA = "0x12DED28", Offset = "0x12DED28", Length = "0x4")]
	[Token(Token = "0x6000F51")]
	public NullConsoleDriver() { }

	[Address(RVA = "0x12E5920", Offset = "0x12E5920", Length = "0x5C")]
	[Token(Token = "0x6000F50")]
	public override ConsoleKeyInfo ReadKey(bool intercept) { }

}

