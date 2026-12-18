namespace System;

[Token(Token = "0x200018A")]
internal interface IConsoleDriver
{

	[Token(Token = "0x6000F0C")]
	public ConsoleKeyInfo ReadKey(bool intercept) { }

}

