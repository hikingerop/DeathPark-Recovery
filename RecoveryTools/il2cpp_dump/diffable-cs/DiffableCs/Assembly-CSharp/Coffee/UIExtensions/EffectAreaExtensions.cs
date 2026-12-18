namespace Coffee.UIExtensions;

[Extension]
[Token(Token = "0x2000260")]
public static class EffectAreaExtensions
{
	[Token(Token = "0x4000975")]
	private static readonly Rect rectForCharacter; //Field offset: 0x0
	[Token(Token = "0x4000976")]
	private static readonly Vector2[] splitedCharacterPosition; //Field offset: 0x10

	[Address(RVA = "0xE86A5C", Offset = "0xE86A5C", Length = "0x188")]
	[Token(Token = "0x6000C59")]
	private static EffectAreaExtensions() { }

	[Address(RVA = "0xE865E8", Offset = "0xE865E8", Length = "0x180")]
	[Extension]
	[Token(Token = "0x6000C56")]
	public static Rect GetEffectArea(EffectArea area, VertexHelper vh, Rect rectangle, float aspectRatio = -1) { }

	[Address(RVA = "0xE868F8", Offset = "0xE868F8", Length = "0x130")]
	[Extension]
	[Token(Token = "0x6000C58")]
	public static void GetNormalizedFactor(EffectArea area, int index, Matrix2x3 matrix, Vector2 position, bool isText, out Vector2 nomalizedPos) { }

	[Address(RVA = "0xE86768", Offset = "0xE86768", Length = "0x190")]
	[Extension]
	[Token(Token = "0x6000C57")]
	public static void GetPositionFactor(EffectArea area, int index, Rect rect, Vector2 position, bool isText, bool isTMPro, out float x, out float y) { }

}

