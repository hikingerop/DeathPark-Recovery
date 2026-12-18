namespace Firebase.Platform;

[Token(Token = "0x2000015")]
internal static class Services
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400001D")]
	private static IAppConfigExtensions <AppConfig>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400001E")]
	private static IClockService <Clock>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400001F")]
	private static ILoggingService <Logging>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000009")]
	internal static IAppConfigExtensions AppConfig
	{
		[Address(RVA = "0xEE3C44", Offset = "0xEE3C44", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		internal set { } //Length: 92
	}

	[Token(Token = "0x1700000A")]
	internal static IClockService Clock
	{
		[Address(RVA = "0xEE3CA0", Offset = "0xEE3CA0", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		internal set { } //Length: 92
	}

	[Token(Token = "0x1700000B")]
	internal static ILoggingService Logging
	{
		[Address(RVA = "0xEE3CFC", Offset = "0xEE3CFC", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000034")]
		internal set { } //Length: 92
	}

	[Address(RVA = "0xEE3A7C", Offset = "0xEE3A7C", Length = "0x170")]
	[Token(Token = "0x6000031")]
	private static Services() { }

	[Address(RVA = "0xEE3C44", Offset = "0xEE3C44", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000032")]
	internal static void set_AppConfig(IAppConfigExtensions value) { }

	[Address(RVA = "0xEE3CA0", Offset = "0xEE3CA0", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000033")]
	internal static void set_Clock(IClockService value) { }

	[Address(RVA = "0xEE3CFC", Offset = "0xEE3CFC", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000034")]
	internal static void set_Logging(ILoggingService value) { }

}

