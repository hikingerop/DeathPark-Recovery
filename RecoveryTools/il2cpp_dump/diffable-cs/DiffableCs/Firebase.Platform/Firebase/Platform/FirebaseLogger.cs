namespace Firebase.Platform;

[Token(Token = "0x2000020")]
internal class FirebaseLogger
{
	[Token(Token = "0x400003D")]
	private static MainThreadProperty<Boolean> incompatibleStackUnwindingEnabled; //Field offset: 0x0

	[Token(Token = "0x1700001B")]
	internal static bool CanRedirectNativeLogs
	{
		[Address(RVA = "0xEE59C8", Offset = "0xEE59C8", Length = "0x184")]
		[Token(Token = "0x6000069")]
		internal get { } //Length: 388
	}

	[Address(RVA = "0xEE5B4C", Offset = "0xEE5B4C", Length = "0xDC")]
	[Token(Token = "0x600006B")]
	private static FirebaseLogger() { }

	[Address(RVA = "0xEE5770", Offset = "0xEE5770", Length = "0x258")]
	[Token(Token = "0x6000068")]
	private static bool CurrentStackTraceLogTypeIsIncompatibleWithNativeLogs() { }

	[Address(RVA = "0xEE59C8", Offset = "0xEE59C8", Length = "0x184")]
	[Token(Token = "0x6000069")]
	internal static bool get_CanRedirectNativeLogs() { }

	[Address(RVA = "0xEE5764", Offset = "0xEE5764", Length = "0xC")]
	[Token(Token = "0x6000067")]
	private static bool IsStackTraceLogTypeIncompatibleWithNativeLogs(StackTraceLogType logType) { }

	[Address(RVA = "0xEE25A8", Offset = "0xEE25A8", Length = "0x1C8")]
	[Token(Token = "0x600006A")]
	internal static void LogMessage(PlatformLogLevel logLevel, string message) { }

}

