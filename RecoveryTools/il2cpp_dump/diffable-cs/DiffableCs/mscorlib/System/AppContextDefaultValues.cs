namespace System;

[Token(Token = "0x200016F")]
internal static class AppContextDefaultValues
{
	[Token(Token = "0x40005BF")]
	internal static readonly string SwitchEnforceJapaneseEraYearRanges; //Field offset: 0x0
	[Token(Token = "0x40005C0")]
	internal static readonly string SwitchFormatJapaneseFirstYearAsANumber; //Field offset: 0x8
	[Token(Token = "0x40005C1")]
	internal static readonly string SwitchEnforceLegacyJapaneseDateParsing; //Field offset: 0x10

	[Address(RVA = "0x12DA958", Offset = "0x12DA958", Length = "0xA4")]
	[Token(Token = "0x6000E75")]
	private static AppContextDefaultValues() { }

	[Address(RVA = "0x12DA948", Offset = "0x12DA948", Length = "0x4")]
	[Token(Token = "0x6000E73")]
	public static void PopulateDefaultValues() { }

	[Address(RVA = "0x12DA94C", Offset = "0x12DA94C", Length = "0xC")]
	[Token(Token = "0x6000E74")]
	public static bool TryGetSwitchOverride(string switchName, out bool overrideValue) { }

}

