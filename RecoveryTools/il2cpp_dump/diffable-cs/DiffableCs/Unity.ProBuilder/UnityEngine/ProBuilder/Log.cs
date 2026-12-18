namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000031")]
internal static class Log
{
	[Token(Token = "0x400009F")]
	public const string k_ProBuilderLogFileName = "ProBuilderLog.txt"; //Field offset: 0x0
	[Token(Token = "0x40000A0")]
	private static Stack<LogLevel> s_logStack; //Field offset: 0x0
	[Token(Token = "0x40000A1")]
	private static LogLevel s_LogLevel; //Field offset: 0x8
	[Token(Token = "0x40000A2")]
	private static LogOutput s_Output; //Field offset: 0xC
	[Token(Token = "0x40000A3")]
	private static string s_LogFilePath; //Field offset: 0x10

	[Address(RVA = "0x1800D58", Offset = "0x1800D58", Length = "0xBC")]
	[Token(Token = "0x6000176")]
	private static Log() { }

	[Address(RVA = "0x1800CC8", Offset = "0x1800CC8", Length = "0x90")]
	[Token(Token = "0x6000173")]
	public static void ClearLogFile() { }

	[Address(RVA = "0xF3C2AC", Offset = "0xF3C2AC", Length = "0x4")]
	[Conditional("DEBUG")]
	[Token(Token = "0x6000167")]
	public static void Debug(T value) { }

	[Address(RVA = "0x1800518", Offset = "0x1800518", Length = "0x58")]
	[Conditional("DEBUG")]
	[Token(Token = "0x6000168")]
	public static void Debug(string message) { }

	[Address(RVA = "0x1800640", Offset = "0x1800640", Length = "0x4")]
	[Conditional("DEBUG")]
	[Token(Token = "0x6000169")]
	public static void Debug(string format, Object[] values) { }

	[Address(RVA = "0x1800570", Offset = "0x1800570", Length = "0xD0")]
	[Token(Token = "0x6000171")]
	private static void DoPrint(string message, LogType type) { }

	[Address(RVA = "0x1800834", Offset = "0x1800834", Length = "0x78")]
	[Token(Token = "0x600016E")]
	public static void Error(string format, Object[] values) { }

	[Address(RVA = "0x17F448C", Offset = "0x17F448C", Length = "0x80")]
	[Token(Token = "0x600016F")]
	public static void Error(string message) { }

	[Address(RVA = "0x1800644", Offset = "0x1800644", Length = "0x78")]
	[Token(Token = "0x600016A")]
	public static void Info(string format, Object[] values) { }

	[Address(RVA = "0x18006BC", Offset = "0x18006BC", Length = "0x80")]
	[Token(Token = "0x600016B")]
	public static void Info(string message) { }

	[Address(RVA = "0xF3C2B0", Offset = "0xF3C2B0", Length = "0xF4")]
	[Token(Token = "0x6000175")]
	internal static void NotNull(T obj, string message) { }

	[Address(RVA = "0x1800374", Offset = "0x1800374", Length = "0x90")]
	[Token(Token = "0x6000163")]
	public static void PopLogLevel() { }

	[Address(RVA = "0x18008AC", Offset = "0x18008AC", Length = "0xE0")]
	[Token(Token = "0x6000174")]
	private static void PrintToConsole(string message, LogType type = 3) { }

	[Address(RVA = "0x180098C", Offset = "0x180098C", Length = "0x33C")]
	[Token(Token = "0x6000172")]
	private static void PrintToFile(string message, string path) { }

	[Address(RVA = "0x18002D4", Offset = "0x18002D4", Length = "0xA0")]
	[Token(Token = "0x6000162")]
	public static void PushLogLevel(LogLevel level) { }

	[Address(RVA = "0x18004BC", Offset = "0x18004BC", Length = "0x5C")]
	[Token(Token = "0x6000166")]
	public static void SetLogFile(string path) { }

	[Address(RVA = "0x1800404", Offset = "0x1800404", Length = "0x5C")]
	[Token(Token = "0x6000164")]
	public static void SetLogLevel(LogLevel level) { }

	[Address(RVA = "0x1800460", Offset = "0x1800460", Length = "0x5C")]
	[Token(Token = "0x6000165")]
	public static void SetOutput(LogOutput output) { }

	[Address(RVA = "0x18007B4", Offset = "0x18007B4", Length = "0x80")]
	[Token(Token = "0x600016D")]
	public static void Warning(string message) { }

	[Address(RVA = "0x180073C", Offset = "0x180073C", Length = "0x78")]
	[Token(Token = "0x600016C")]
	public static void Warning(string format, Object[] values) { }

	[Address(RVA = "0xF3C3A4", Offset = "0xF3C3A4", Length = "0x1E4")]
	[Conditional("CONSOLE_PRO_ENABLED")]
	[Token(Token = "0x6000170")]
	internal static void Watch(T key, K value) { }

}

