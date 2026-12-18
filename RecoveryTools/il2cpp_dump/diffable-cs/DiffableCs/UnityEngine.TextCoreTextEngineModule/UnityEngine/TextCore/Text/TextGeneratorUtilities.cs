namespace UnityEngine.TextCore.Text;

[Extension]
[Token(Token = "0x2000055")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal static class TextGeneratorUtilities
{
	[Token(Token = "0x4000339")]
	public static readonly Vector2 largePositiveVector2; //Field offset: 0x0
	[Token(Token = "0x400033A")]
	public static readonly Vector2 largeNegativeVector2; //Field offset: 0x8
	[Token(Token = "0x400033B")]
	private static readonly HashSet<UInt32> k_EmojiLookup; //Field offset: 0x10
	[Token(Token = "0x400033C")]
	private static readonly HashSet<UInt32> k_EmojiPresentationFormLookup; //Field offset: 0x18

	[Address(RVA = "0x1B003DC", Offset = "0x1B003DC", Length = "0x158")]
	[Token(Token = "0x6000238")]
	private static TextGeneratorUtilities() { }

	[Address(RVA = "0x1AFF6BC", Offset = "0x1AFF6BC", Length = "0x180")]
	[Token(Token = "0x6000220")]
	public static void AdjustLineOffset(int startIndex, int endIndex, float offset, TextInfo textInfo) { }

	[Address(RVA = "0x1AFCB1C", Offset = "0x1AFCB1C", Length = "0x28")]
	[Token(Token = "0x6000208")]
	public static bool Approximately(float a, float b) { }

	[Address(RVA = "0x1AFCF98", Offset = "0x1AFCF98", Length = "0x80")]
	[Token(Token = "0x600020B")]
	public static float ConvertToFloat(Char[] chars, int startIndex, int length) { }

	[Address(RVA = "0x1AFD018", Offset = "0x1AFD018", Length = "0x15C")]
	[Token(Token = "0x600020C")]
	public static float ConvertToFloat(Char[] chars, int startIndex, int length, out int lastIndex) { }

	[Address(RVA = "0x1AFFA5C", Offset = "0x1AFFA5C", Length = "0x14")]
	[Token(Token = "0x6000226")]
	public static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate) { }

	[Address(RVA = "0x1AFE628", Offset = "0x1AFE628", Length = "0x850")]
	[Token(Token = "0x600021E")]
	public static void FillCharacterVertexBuffers(int i, bool convertToLinearSpace, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AFEF0C", Offset = "0x1AFEF0C", Length = "0x7B0")]
	[Token(Token = "0x600021F")]
	public static void FillSpriteVertexBuffers(int i, bool convertToLinearSpace, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[Address(RVA = "0x1AFFEF4", Offset = "0x1AFFEF4", Length = "0xA0")]
	[Token(Token = "0x6000231")]
	private static byte GammaToLinear(byte value) { }

	[Address(RVA = "0x1AFEE78", Offset = "0x1AFEE78", Length = "0x94")]
	[Token(Token = "0x6000230")]
	internal static Color32 GammaToLinear(Color32 c) { }

	[Address(RVA = "0x1AFFC48", Offset = "0x1AFFC48", Length = "0xEC")]
	[Token(Token = "0x600022C")]
	public static int GetAttributeParameters(Char[] chars, int startIndex, int length, ref Single[] parameters) { }

	[Address(RVA = "0x1AFFA14", Offset = "0x1AFFA14", Length = "0x24")]
	[Token(Token = "0x6000224")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static HorizontalAlignment GetHorizontalAlignment(TextAnchor anchor) { }

	[Address(RVA = "0x1AFE2EC", Offset = "0x1AFE2EC", Length = "0x100")]
	[Token(Token = "0x6000228")]
	public static int GetMarkupTagHashCode(UInt32[] styleDefinition, int readIndex) { }

	[Address(RVA = "0x1AFFA70", Offset = "0x1AFFA70", Length = "0xF0")]
	[Token(Token = "0x6000227")]
	public static int GetMarkupTagHashCode(TextBackingContainer styleDefinition, int readIndex) { }

	[Address(RVA = "0x1AFDA8C", Offset = "0x1AFDA8C", Length = "0xC8")]
	[Token(Token = "0x6000217")]
	public static TextStyle GetStyle(TextGenerationSettings generationSetting, int hashCode) { }

	[Address(RVA = "0x1AFDCB4", Offset = "0x1AFDCB4", Length = "0xD0")]
	[Token(Token = "0x6000218")]
	public static int GetStyleHashCode(ref UInt32[] text, int index, out int closeIndex) { }

	[Address(RVA = "0x1AFD9A0", Offset = "0x1AFD9A0", Length = "0xEC")]
	[Token(Token = "0x6000219")]
	public static int GetStyleHashCode(ref TextBackingContainer text, int index, out int closeIndex) { }

	[Address(RVA = "0x1AFE084", Offset = "0x1AFE084", Length = "0xE8")]
	[Token(Token = "0x600021A")]
	public static uint GetUTF16(UInt32[] text, int i) { }

	[Address(RVA = "0x1AFE460", Offset = "0x1AFE460", Length = "0xBC")]
	[Token(Token = "0x600021B")]
	public static uint GetUTF16(TextBackingContainer text, int i) { }

	[Address(RVA = "0x1AFE51C", Offset = "0x1AFE51C", Length = "0x10C")]
	[Token(Token = "0x600021D")]
	public static uint GetUTF32(TextBackingContainer text, int i) { }

	[Address(RVA = "0x1AFE16C", Offset = "0x1AFE16C", Length = "0x180")]
	[Token(Token = "0x600021C")]
	public static uint GetUTF32(UInt32[] text, int i) { }

	[Address(RVA = "0x1AFFA38", Offset = "0x1AFFA38", Length = "0x24")]
	[Token(Token = "0x6000225")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static VerticalAlignment GetVerticalAlignment(TextAnchor anchor) { }

	[Address(RVA = "0x1AFCB44", Offset = "0x1AFCB44", Length = "0x428")]
	[Token(Token = "0x6000209")]
	public static Color32 HexCharsToColor(Char[] hexChars, int startIndex, int tagCount) { }

	[Address(RVA = "0x1AFCF6C", Offset = "0x1AFCF6C", Length = "0x2C")]
	[Token(Token = "0x600020A")]
	public static uint HexToInt(char hex) { }

	[Address(RVA = "0x1AFDF98", Offset = "0x1AFDF98", Length = "0xEC")]
	[Token(Token = "0x6000215")]
	internal static void InsertClosingStyleTag(ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFD738", Offset = "0x1AFD738", Length = "0x108")]
	[Token(Token = "0x6000210")]
	internal static void InsertClosingTextStyle(TextStyle style, ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFDEB0", Offset = "0x1AFDEB0", Length = "0xE8")]
	[Token(Token = "0x6000214")]
	internal static void InsertOpeningStyleTag(TextStyle style, ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFD174", Offset = "0x1AFD174", Length = "0x108")]
	[Token(Token = "0x600020F")]
	internal static void InsertOpeningTextStyle(TextStyle style, ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFD27C", Offset = "0x1AFD27C", Length = "0x4BC")]
	[Token(Token = "0x6000216")]
	private static void InsertTextStyleInTextProcessingArray(ref TextProcessingElement[] charBuffer, ref int writeIndex, UInt32[] styleDefinition, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFFD68", Offset = "0x1AFFD68", Length = "0x180")]
	[Token(Token = "0x600022E")]
	public static bool IsBaseGlyph(uint c) { }

	[Address(RVA = "0x1AFFD34", Offset = "0x1AFFD34", Length = "0x34")]
	[Token(Token = "0x600022D")]
	public static bool IsBitmapRendering(GlyphRenderMode glyphRenderMode) { }

	[Address(RVA = "0x1B00288", Offset = "0x1B00288", Length = "0x154")]
	[Token(Token = "0x6000237")]
	internal static bool IsCJK(uint c) { }

	[Address(RVA = "0x1B000CC", Offset = "0x1B000CC", Length = "0x94")]
	[Token(Token = "0x6000234")]
	internal static bool IsEmoji(uint c) { }

	[Address(RVA = "0x1B00160", Offset = "0x1B00160", Length = "0x94")]
	[Token(Token = "0x6000235")]
	internal static bool IsEmojiPresentationForm(uint c) { }

	[Address(RVA = "0x1B001F4", Offset = "0x1B001F4", Length = "0x94")]
	[Token(Token = "0x6000236")]
	internal static bool IsHangul(uint c) { }

	[Address(RVA = "0x1AFFF94", Offset = "0x1AFFF94", Length = "0x9C")]
	[Token(Token = "0x6000232")]
	public static bool IsValidUTF16(TextBackingContainer text, int index) { }

	[Address(RVA = "0x1B00030", Offset = "0x1B00030", Length = "0x9C")]
	[Token(Token = "0x6000233")]
	public static bool IsValidUTF32(TextBackingContainer text, int index) { }

	[Address(RVA = "0x1AFF9F0", Offset = "0x1AFF9F0", Length = "0x24")]
	[Token(Token = "0x6000223")]
	public static TextAlignment LegacyAlignmentToNewAlignment(TextAnchor anchor) { }

	[Address(RVA = "0x1AFF9E0", Offset = "0x1AFF9E0", Length = "0x10")]
	[Token(Token = "0x6000222")]
	public static FontStyles LegacyStyleToNewStyle(FontStyle fontStyle) { }

	[Address(RVA = "0x1AFFEE8", Offset = "0x1AFFEE8", Length = "0xC")]
	[Extension]
	[Token(Token = "0x600022F")]
	public static Color MinAlpha(Color c1, Color c2) { }

	[Address(RVA = "0x1AFDD84", Offset = "0x1AFDD84", Length = "0x12C")]
	[Token(Token = "0x6000213")]
	public static void ReplaceClosingStyleTag(ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFDB54", Offset = "0x1AFDB54", Length = "0x160")]
	[Token(Token = "0x6000212")]
	private static bool ReplaceOpeningStyleTag(ref UInt32[] sourceText, int srcIndex, out int srcOffset, ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0x1AFD840", Offset = "0x1AFD840", Length = "0x160")]
	[Token(Token = "0x6000211")]
	public static bool ReplaceOpeningStyleTag(ref TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref TextProcessingElement[] charBuffer, ref int writeIndex, ref int textStyleStackDepth, ref TextProcessingStack<Int32>[]& textStyleStacks, ref TextGenerationSettings generationSettings) { }

	[Address(RVA = "0xF56C10", Offset = "0xF56C10", Length = "0x54")]
	[Token(Token = "0x600020E")]
	public static void ResizeInternalArray(ref T[] array, int size) { }

	[Address(RVA = "0xF56BB0", Offset = "0xF56BB0", Length = "0x60")]
	[Token(Token = "0x600020D")]
	public static void ResizeInternalArray(ref T[] array) { }

	[Address(RVA = "0x1AFF83C", Offset = "0x1AFF83C", Length = "0x1A4")]
	[Token(Token = "0x6000221")]
	public static void ResizeLineExtents(int size, TextInfo textInfo) { }

	[Address(RVA = "0x1AFFB60", Offset = "0x1AFFB60", Length = "0x74")]
	[Token(Token = "0x600022A")]
	public static uint ToUpperASCIIFast(uint c) { }

	[Address(RVA = "0x1AFE3EC", Offset = "0x1AFE3EC", Length = "0x74")]
	[Token(Token = "0x6000229")]
	public static char ToUpperASCIIFast(char c) { }

	[Address(RVA = "0x1AFFBD4", Offset = "0x1AFFBD4", Length = "0x74")]
	[Token(Token = "0x600022B")]
	public static char ToUpperFast(char c) { }

}

