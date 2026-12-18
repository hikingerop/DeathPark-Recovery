namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000031")]
internal static class FontAssetUtilities
{
	[Token(Token = "0x400013D")]
	private static HashSet<Int32> k_SearchedAssets; //Field offset: 0x0

	[Address(RVA = "0x1ADF778", Offset = "0x1ADF778", Length = "0x108")]
	[Token(Token = "0x600011D")]
	internal static Character GetCharacterFromFontAsset(uint unicode, FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, TextFontWeight fontWeight, out bool isAlternativeTypeface, bool populateLigatures) { }

	[Address(RVA = "0x1ADF880", Offset = "0x1ADF880", Length = "0x570")]
	[Token(Token = "0x600011E")]
	private static Character GetCharacterFromFontAsset_Internal(uint unicode, FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, TextFontWeight fontWeight, out bool isAlternativeTypeface, bool populateLigatures) { }

	[Address(RVA = "0x1ADFDF0", Offset = "0x1ADFDF0", Length = "0x158")]
	[Token(Token = "0x600011F")]
	internal static Character GetCharacterFromFontAssetsInternal(uint unicode, FontAsset sourceFontAsset, List<FontAsset> fontAssets, List<FontAsset> OSFallbackList, bool includeFallbacks, FontStyles fontStyle, TextFontWeight fontWeight, out bool isAlternativeTypeface, bool populateLigatures = true) { }

	[Address(RVA = "0x1ADFF48", Offset = "0x1ADFF48", Length = "0x1C4")]
	[Token(Token = "0x6000120")]
	private static Character GetCharacterFromFontAssetsInternal(uint unicode, List<FontAsset> fontAssets, bool includeFallbacks, FontStyles fontStyle, TextFontWeight fontWeight, out bool isAlternativeTypeface, bool populateLigatures = true) { }

	[Address(RVA = "0x1AD8538", Offset = "0x1AD8538", Length = "0x100")]
	[Token(Token = "0x6000124")]
	public static uint GetCodePoint(string text, ref int index) { }

	[Address(RVA = "0x1ADB358", Offset = "0x1ADB358", Length = "0x100")]
	[Token(Token = "0x6000125")]
	public static uint GetCodePoint(UInt32[] codesPoints, ref int index) { }

	[Address(RVA = "0x1AE0588", Offset = "0x1AE0588", Length = "0x3BC")]
	[Token(Token = "0x6000122")]
	public static SpriteCharacter GetSpriteCharacterFromSpriteAsset(uint unicode, SpriteAsset spriteAsset, bool includeFallbacks) { }

	[Address(RVA = "0x1AE03CC", Offset = "0x1AE03CC", Length = "0x1BC")]
	[Token(Token = "0x6000123")]
	private static SpriteCharacter GetSpriteCharacterFromSpriteAsset_Internal(uint unicode, SpriteAsset spriteAsset, bool includeFallbacks) { }

	[Address(RVA = "0x1AE010C", Offset = "0x1AE010C", Length = "0x2C0")]
	[Token(Token = "0x6000121")]
	internal static TextElement GetTextElementFromTextAssets(uint unicode, FontAsset sourceFontAsset, List<TextAsset> textAssets, bool includeFallbacks, FontStyles fontStyle, TextFontWeight fontWeight, out bool isAlternativeTypeface, bool populateLigatures) { }

}

