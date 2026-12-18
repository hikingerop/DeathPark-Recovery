namespace UnityEngine.UIElements.Experimental;

[Token(Token = "0x20005F3")]
internal static class Lerp
{

	[Address(RVA = "0x1C0D744", Offset = "0x1C0D744", Length = "0x10")]
	[Token(Token = "0x6002966")]
	public static float Interpolate(float start, float end, float ratio) { }

	[Address(RVA = "0x1C0D754", Offset = "0x1C0D754", Length = "0x38")]
	[Token(Token = "0x6002967")]
	public static Color Interpolate(Color start, Color end, float ratio) { }

	[Address(RVA = "0x1C0D78C", Offset = "0x1C0D78C", Length = "0x4A4")]
	[Token(Token = "0x6002968")]
	internal static StyleValues Interpolate(StyleValues start, StyleValues end, float ratio) { }

}

