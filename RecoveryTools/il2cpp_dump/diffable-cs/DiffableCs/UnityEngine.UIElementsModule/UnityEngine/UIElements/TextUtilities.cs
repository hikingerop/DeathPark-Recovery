namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x200045B")]
internal static class TextUtilities
{

	[Address(RVA = "0x1B91100", Offset = "0x1B91100", Length = "0x19C")]
	[Token(Token = "0x600206C")]
	internal static FontAsset GetFontAsset(VisualElement ve) { }

	[Address(RVA = "0x1B98330", Offset = "0x1B98330", Length = "0x420")]
	[Token(Token = "0x6002070")]
	internal static TextCoreSettings GetTextCoreSettingsForElement(VisualElement ve, bool ignoreColors) { }

	[Address(RVA = "0x1B9129C", Offset = "0x1B9129C", Length = "0xA0")]
	[Token(Token = "0x600206E")]
	internal static TextSettings GetTextSettingsFrom(VisualElement ve) { }

	[Address(RVA = "0x1B91BB4", Offset = "0x1B91BB4", Length = "0x10C")]
	[Token(Token = "0x600206F")]
	internal static bool IsAdvancedTextEnabledForElement(VisualElement ve) { }

	[Address(RVA = "0x1B98268", Offset = "0x1B98268", Length = "0xC8")]
	[Token(Token = "0x600206D")]
	internal static bool IsFontAssigned(VisualElement ve) { }

	[Address(RVA = "0x1B980B8", Offset = "0x1B980B8", Length = "0x1B0")]
	[Token(Token = "0x600206B")]
	internal static Vector2 MeasureVisualElementTextSize(TextElement te, in RenderedText textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode) { }

	[Address(RVA = "0x1B9136C", Offset = "0x1B9136C", Length = "0x34")]
	[Extension]
	[Token(Token = "0x6002072")]
	public static WhiteSpace toTextCore(WhiteSpace whiteSpace, bool isInputField) { }

	[Address(RVA = "0x1B913A0", Offset = "0x1B913A0", Length = "0x10")]
	[Extension]
	[Token(Token = "0x6002073")]
	public static TextOverflow toTextCore(TextOverflow textOverflow, OverflowInternal overflow) { }

	[Address(RVA = "0x1B929F4", Offset = "0x1B929F4", Length = "0x44")]
	[Extension]
	[Token(Token = "0x6002071")]
	public static TextWrappingMode toTextWrappingMode(WhiteSpace whiteSpace, bool isSingleLineInputField) { }

}

