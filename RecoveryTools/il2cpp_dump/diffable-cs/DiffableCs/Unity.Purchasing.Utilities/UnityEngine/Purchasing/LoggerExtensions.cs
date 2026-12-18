namespace UnityEngine.Purchasing;

[Extension]
[Token(Token = "0x200000F")]
internal static class LoggerExtensions
{

	[Address(RVA = "0x18D2AC8", Offset = "0x18D2AC8", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x6000029")]
	public static void LogIAP(ILogger logger, string message) { }

	[Address(RVA = "0x18D2B8C", Offset = "0x18D2B8C", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600002A")]
	public static void LogIAPError(ILogger logger, string message) { }

	[Address(RVA = "0x18D2C50", Offset = "0x18D2C50", Length = "0x16C")]
	[Extension]
	[Token(Token = "0x600002B")]
	public static void LogIAPException(ILogger logger, Exception exception) { }

	[Address(RVA = "0x18D2DBC", Offset = "0x18D2DBC", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600002C")]
	public static void LogIAPWarning(ILogger logger, string message) { }

}

