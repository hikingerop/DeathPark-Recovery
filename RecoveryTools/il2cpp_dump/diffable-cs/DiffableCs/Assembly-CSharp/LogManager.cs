//Type is in global namespace

[Token(Token = "0x20001D5")]
public static class LogManager
{
	[Token(Token = "0x400076A")]
	private static string _path; //Field offset: 0x0

	[Address(RVA = "0xE68C6C", Offset = "0xE68C6C", Length = "0xC4")]
	[Token(Token = "0x6000935")]
	private static LogManager() { }

	[Address(RVA = "0xE68B6C", Offset = "0xE68B6C", Length = "0x100")]
	[Token(Token = "0x6000934")]
	private static string FormatLogMessage(string message, bool newLine) { }

	[Address(RVA = "0xE689D4", Offset = "0xE689D4", Length = "0x198")]
	[Token(Token = "0x6000933")]
	public static void Log(string message) { }

}

