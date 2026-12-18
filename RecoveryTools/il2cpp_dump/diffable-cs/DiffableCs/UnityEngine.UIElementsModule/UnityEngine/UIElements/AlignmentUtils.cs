namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x2000004")]
public static class AlignmentUtils
{

	[Address(RVA = "0x1B1FFAC", Offset = "0x1B1FFAC", Length = "0x14")]
	[Token(Token = "0x6000004")]
	internal static float CeilToPixelGrid(float v, float pixelsPerPoint, float offset = -0.02) { }

	[Address(RVA = "0x1B1FFC0", Offset = "0x1B1FFC0", Length = "0x48")]
	[Extension]
	[Token(Token = "0x6000005")]
	public static float RoundToPanelPixelSize(VisualElement ve, float v) { }

	[Address(RVA = "0x1B1FF90", Offset = "0x1B1FF90", Length = "0x1C")]
	[Token(Token = "0x6000003")]
	internal static float RoundToPixelGrid(float v, float pixelsPerPoint, float offset = 0.02) { }

}

