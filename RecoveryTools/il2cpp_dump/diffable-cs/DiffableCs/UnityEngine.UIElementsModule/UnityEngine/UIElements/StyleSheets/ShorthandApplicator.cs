namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005BD")]
[VisibleToOtherModules]
internal static class ShorthandApplicator
{
	[Token(Token = "0x40014BB")]
	private static List<TimeValue> s_TransitionDelayList; //Field offset: 0x0
	[Token(Token = "0x40014BC")]
	private static List<TimeValue> s_TransitionDurationList; //Field offset: 0x8
	[Token(Token = "0x40014BD")]
	private static List<StylePropertyName> s_TransitionPropertyList; //Field offset: 0x10
	[Token(Token = "0x40014BE")]
	private static List<EasingFunction> s_TransitionTimingFunctionList; //Field offset: 0x18

	[Address(RVA = "0x1BFA214", Offset = "0x1BFA214", Length = "0x14C")]
	[Token(Token = "0x600283A")]
	private static ShorthandApplicator() { }

	[Address(RVA = "0x1BF90C8", Offset = "0x1BF90C8", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x600283B")]
	internal static void <CompileBackgroundPosition>g__SwapKeyword|16_0(ref BackgroundPositionKeyword a, ref BackgroundPositionKeyword b) { }

	[Address(RVA = "0x1BF71BC", Offset = "0x1BF71BC", Length = "0xD0")]
	[Token(Token = "0x6002827")]
	public static void ApplyBackgroundPosition(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF7958", Offset = "0x1BF7958", Length = "0xF0")]
	[Token(Token = "0x6002828")]
	public static void ApplyBorderColor(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF7BDC", Offset = "0x1BF7BDC", Length = "0xEC")]
	[Token(Token = "0x6002829")]
	public static void ApplyBorderRadius(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF7E10", Offset = "0x1BF7E10", Length = "0xE8")]
	[Token(Token = "0x600282A")]
	public static void ApplyBorderWidth(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF7FB0", Offset = "0x1BF7FB0", Length = "0xD0")]
	[Token(Token = "0x600282B")]
	public static void ApplyFlex(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF826C", Offset = "0x1BF826C", Length = "0xEC")]
	[Token(Token = "0x600282C")]
	public static void ApplyMargin(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF84E0", Offset = "0x1BF84E0", Length = "0xEC")]
	[Token(Token = "0x600282D")]
	public static void ApplyPadding(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF85CC", Offset = "0x1BF85CC", Length = "0x14C")]
	[Token(Token = "0x600282E")]
	public static void ApplyTransition(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF8DA4", Offset = "0x1BF8DA4", Length = "0x118")]
	[Token(Token = "0x600282F")]
	public static void ApplyUnityBackgroundScaleMode(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF8F60", Offset = "0x1BF8F60", Length = "0xBC")]
	[Token(Token = "0x6002830")]
	public static void ApplyUnityTextOutline(StylePropertyReader reader, ref ComputedStyle computedStyle) { }

	[Address(RVA = "0x1BF728C", Offset = "0x1BF728C", Length = "0x6CC")]
	[Token(Token = "0x6002833")]
	private static void CompileBackgroundPosition(StylePropertyReader reader, out BackgroundPosition backgroundPositionX, out BackgroundPosition backgroundPositionY) { }

	[Address(RVA = "0x1BF7CC8", Offset = "0x1BF7CC8", Length = "0x148")]
	[Token(Token = "0x6002832")]
	private static void CompileBorderRadius(StylePropertyReader reader, out Length top, out Length right, out Length bottom, out Length left) { }

	[Address(RVA = "0x1BF8358", Offset = "0x1BF8358", Length = "0x188")]
	[Token(Token = "0x6002835")]
	private static void CompileBoxArea(StylePropertyReader reader, out Length top, out Length right, out Length bottom, out Length left) { }

	[Address(RVA = "0x1BF7EF8", Offset = "0x1BF7EF8", Length = "0xB8")]
	[Token(Token = "0x6002836")]
	private static void CompileBoxArea(StylePropertyReader reader, out float top, out float right, out float bottom, out float left) { }

	[Address(RVA = "0x1BF7A48", Offset = "0x1BF7A48", Length = "0x194")]
	[Token(Token = "0x6002837")]
	private static void CompileBoxArea(StylePropertyReader reader, out Color top, out Color right, out Color bottom, out Color left) { }

	[Address(RVA = "0x1BF8080", Offset = "0x1BF8080", Length = "0x1EC")]
	[Token(Token = "0x6002831")]
	private static bool CompileFlexShorthand(StylePropertyReader reader, out float grow, out float shrink, out Length basis) { }

	[Address(RVA = "0x1BF901C", Offset = "0x1BF901C", Length = "0xAC")]
	[Token(Token = "0x6002838")]
	private static void CompileTextOutline(StylePropertyReader reader, out Color outlineColor, out float outlineWidth) { }

	[Address(RVA = "0x1BF8718", Offset = "0x1BF8718", Length = "0x68C")]
	[Token(Token = "0x6002839")]
	private static void CompileTransition(StylePropertyReader reader, out List<TimeValue>& outDelay, out List<TimeValue>& outDuration, out List<StylePropertyName>& outProperty, out List<EasingFunction>& outTimingFunction) { }

	[Address(RVA = "0x1BF8EBC", Offset = "0x1BF8EBC", Length = "0xA4")]
	[Token(Token = "0x6002834")]
	public static void CompileUnityBackgroundScaleMode(StylePropertyReader reader, out BackgroundPosition backgroundPositionX, out BackgroundPosition backgroundPositionY, out BackgroundRepeat backgroundRepeat, out BackgroundSize backgroundSize) { }

}

