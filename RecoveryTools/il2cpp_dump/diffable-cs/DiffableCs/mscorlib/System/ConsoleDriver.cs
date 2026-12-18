namespace System;

[Token(Token = "0x200017C")]
internal static class ConsoleDriver
{
	[Token(Token = "0x4000638")]
	internal static IConsoleDriver driver; //Field offset: 0x0
	[Token(Token = "0x4000639")]
	private static bool is_console; //Field offset: 0x8
	[Token(Token = "0x400063A")]
	private static bool called_isatty; //Field offset: 0x9

	[Token(Token = "0x17000154")]
	public static bool IsConsole
	{
		[Address(RVA = "0x12DDE6C", Offset = "0x12DDE6C", Length = "0x140")]
		[Token(Token = "0x6000EE0")]
		 get { } //Length: 320
	}

	[Address(RVA = "0x12DEB78", Offset = "0x12DEB78", Length = "0xC4")]
	[Token(Token = "0x6000EDB")]
	private static ConsoleDriver() { }

	[Address(RVA = "0x12DEC3C", Offset = "0x12DEC3C", Length = "0x40")]
	[Token(Token = "0x6000EDC")]
	private static IConsoleDriver CreateNullConsoleDriver() { }

	[Address(RVA = "0x12DECD0", Offset = "0x12DECD0", Length = "0x58")]
	[Token(Token = "0x6000EDE")]
	private static IConsoleDriver CreateTermInfoDriver(string term) { }

	[Address(RVA = "0x12DEC7C", Offset = "0x12DEC7C", Length = "0x54")]
	[Token(Token = "0x6000EDD")]
	private static IConsoleDriver CreateWindowsConsoleDriver() { }

	[Address(RVA = "0x12DDE6C", Offset = "0x12DDE6C", Length = "0x140")]
	[Token(Token = "0x6000EE0")]
	public static bool get_IsConsole() { }

	[Address(RVA = "0x12DF06C", Offset = "0x12DF06C", Length = "0x4")]
	[Token(Token = "0x6000EE2")]
	internal static int InternalKeyAvailable(int ms_timeout) { }

	[Address(RVA = "0x12DF068", Offset = "0x12DF068", Length = "0x4")]
	[Token(Token = "0x6000EE1")]
	private static bool Isatty(IntPtr handle) { }

	[Address(RVA = "0x12DE644", Offset = "0x12DE644", Length = "0xD8")]
	[Token(Token = "0x6000EDF")]
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	[Address(RVA = "0x12DF074", Offset = "0x12DF074", Length = "0x4")]
	[Token(Token = "0x6000EE4")]
	internal static bool SetEcho(bool wantEcho) { }

	[Address(RVA = "0x12DF070", Offset = "0x12DF070", Length = "0x4")]
	[Token(Token = "0x6000EE3")]
	internal static bool TtySetup(string keypadXmit, string teardown, out Byte[] control_characters, out Int32* address) { }

}

