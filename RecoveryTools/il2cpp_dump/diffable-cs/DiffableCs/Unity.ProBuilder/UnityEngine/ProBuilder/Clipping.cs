namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000015")]
internal static class Clipping
{
	[Flags]
	[Token(Token = "0x2000016")]
	private enum OutCode
	{
		Inside = 0,
		Left = 1,
		Right = 2,
		Bottom = 4,
		Top = 8,
	}


	[Address(RVA = "0x17F56A8", Offset = "0x17F56A8", Length = "0x3C")]
	[Token(Token = "0x6000080")]
	private static OutCode ComputeOutCode(Rect rect, float x, float y) { }

	[Address(RVA = "0x17F56E4", Offset = "0x17F56E4", Length = "0x210")]
	[Token(Token = "0x6000081")]
	internal static bool RectContainsLineSegment(Rect rect, float x0, float y0, float x1, float y1) { }

}

