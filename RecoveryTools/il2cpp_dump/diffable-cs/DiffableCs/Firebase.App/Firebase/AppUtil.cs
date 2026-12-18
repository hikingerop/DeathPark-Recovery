namespace Firebase;

[Token(Token = "0x2000029")]
internal class AppUtil
{

	[Address(RVA = "0xED3104", Offset = "0xED3104", Length = "0xB4")]
	[Token(Token = "0x600013D")]
	internal static void AppEnableLogCallback(bool arg0) { }

	[Address(RVA = "0xEDF468", Offset = "0xEDF468", Length = "0xB8")]
	[Token(Token = "0x6000142")]
	public static GooglePlayServicesAvailability CheckAndroidDependencies() { }

	[Address(RVA = "0xEE0314", Offset = "0xEE0314", Length = "0x98")]
	[Token(Token = "0x6000143")]
	public static Task FixAndroidDependenciesAsync() { }

	[Address(RVA = "0xEDE410", Offset = "0xEDE410", Length = "0xC0")]
	[Token(Token = "0x6000140")]
	internal static bool GetEnabledAppCallbackByName(string arg0) { }

	[Address(RVA = "0xEDF7A8", Offset = "0xEDF7A8", Length = "0xAC")]
	[Token(Token = "0x6000144")]
	internal static void InitializePlayServicesInternal() { }

	[Address(RVA = "0xEE1D4C", Offset = "0xEE1D4C", Length = "0xAC")]
	[Token(Token = "0x600013C")]
	internal static void PollCallbacks() { }

	[Address(RVA = "0xEDE35C", Offset = "0xEDE35C", Length = "0xB4")]
	[Token(Token = "0x600013E")]
	internal static void SetEnabledAllAppCallbacks(bool arg0) { }

	[Address(RVA = "0xEDE4D0", Offset = "0xEDE4D0", Length = "0xC4")]
	[Token(Token = "0x600013F")]
	internal static void SetEnabledAppCallbackByName(string arg0, bool arg1) { }

	[Address(RVA = "0xED32E0", Offset = "0xED32E0", Length = "0xB4")]
	[Token(Token = "0x6000141")]
	internal static void SetLogFunction(LogMessageDelegate arg0) { }

	[Address(RVA = "0xEDF8B8", Offset = "0xEDF8B8", Length = "0xAC")]
	[Token(Token = "0x6000145")]
	internal static void TerminatePlayServicesInternal() { }

}

