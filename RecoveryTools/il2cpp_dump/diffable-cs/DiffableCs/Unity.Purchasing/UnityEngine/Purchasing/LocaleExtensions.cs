namespace UnityEngine.Purchasing;

[Extension]
[Token(Token = "0x20000BE")]
public static class LocaleExtensions
{
	[Token(Token = "0x4000187")]
	private static readonly String[] Labels; //Field offset: 0x0
	[Token(Token = "0x4000188")]
	private static readonly TranslationLocale[] GoogleLocales; //Field offset: 0x8
	[Token(Token = "0x4000189")]
	private static readonly TranslationLocale[] AppleLocales; //Field offset: 0x10
	[Token(Token = "0x400018A")]
	private static String[] LabelsWithSupportedPlatforms; //Field offset: 0x18

	[Address(RVA = "0x1893FB8", Offset = "0x1893FB8", Length = "0xCF8")]
	[Token(Token = "0x6000267")]
	private static LocaleExtensions() { }

	[Address(RVA = "0x1893F60", Offset = "0x1893F60", Length = "0x58")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000266")]
	private static void ResetStaticsOnLoad() { }

}

