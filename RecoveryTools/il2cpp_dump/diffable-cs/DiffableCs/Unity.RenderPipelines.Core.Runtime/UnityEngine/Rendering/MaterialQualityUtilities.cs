namespace UnityEngine.Rendering;

[Extension]
[MovedFrom("Utilities")]
[Token(Token = "0x20001D8")]
public static class MaterialQualityUtilities
{
	[Token(Token = "0x4000913")]
	public static String[] KeywordNames; //Field offset: 0x0
	[Token(Token = "0x4000914")]
	public static String[] EnumNames; //Field offset: 0x8
	[Token(Token = "0x4000915")]
	public static ShaderKeyword[] Keywords; //Field offset: 0x10

	[Address(RVA = "0x1953D70", Offset = "0x1953D70", Length = "0x25C")]
	[Token(Token = "0x6000DA3")]
	private static MaterialQualityUtilities() { }

	[Address(RVA = "0x1953B58", Offset = "0x1953B58", Length = "0xC")]
	[Token(Token = "0x6000DA2")]
	public static MaterialQuality FromIndex(int index) { }

	[Address(RVA = "0x195399C", Offset = "0x195399C", Length = "0x130")]
	[Extension]
	[Token(Token = "0x6000D9E")]
	public static MaterialQuality GetClosestQuality(MaterialQuality availableLevels, MaterialQuality requestedLevel) { }

	[Address(RVA = "0x1953910", Offset = "0x1953910", Length = "0x8C")]
	[Extension]
	[Token(Token = "0x6000D9D")]
	public static MaterialQuality GetHighestQuality(MaterialQuality levels) { }

	[Address(RVA = "0x1953B64", Offset = "0x1953B64", Length = "0xF8")]
	[Extension]
	[Token(Token = "0x6000D9F")]
	public static void SetGlobalShaderKeywords(MaterialQuality level) { }

	[Address(RVA = "0x1953C5C", Offset = "0x1953C5C", Length = "0x114")]
	[Extension]
	[Token(Token = "0x6000DA0")]
	public static void SetGlobalShaderKeywords(MaterialQuality level, CommandBuffer cmd) { }

	[Address(RVA = "0x1953ACC", Offset = "0x1953ACC", Length = "0x8C")]
	[Extension]
	[Token(Token = "0x6000DA1")]
	public static int ToFirstIndex(MaterialQuality level) { }

}

