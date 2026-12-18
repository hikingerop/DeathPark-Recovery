namespace System;

[Token(Token = "0x200014A")]
public static class AppContext
{
	[Flags]
	[Token(Token = "0x200014B")]
	private enum SwitchValueState
	{
		HasFalseValue = 1,
		HasTrueValue = 2,
		HasLookedForOverride = 4,
		UnknownValue = 8,
	}

	[Token(Token = "0x40004C0")]
	private static readonly Dictionary<String, SwitchValueState> s_switchMap; //Field offset: 0x0
	[Token(Token = "0x40004C1")]
	private static bool s_defaultsInitialized; //Field offset: 0x8

	[Address(RVA = "0x12BFE84", Offset = "0x12BFE84", Length = "0x9C")]
	[Token(Token = "0x6000CE0")]
	private static AppContext() { }

	[Address(RVA = "0x12BF8D8", Offset = "0x12BF8D8", Length = "0x17C")]
	[Token(Token = "0x6000CDE")]
	private static void InitializeDefaultSwitchValues() { }

	[Address(RVA = "0x12BFA54", Offset = "0x12BFA54", Length = "0x430")]
	[Token(Token = "0x6000CDF")]
	public static bool TryGetSwitch(string switchName, out bool isEnabled) { }

}

