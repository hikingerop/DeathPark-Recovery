namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000017")]
internal class TriangulationUtil
{
	[Token(Token = "0x4000040")]
	public static double EPSILON; //Field offset: 0x0

	[Address(RVA = "0x17EFFAC", Offset = "0x17EFFAC", Length = "0x58")]
	[Token(Token = "0x6000097")]
	private static TriangulationUtil() { }

	[Address(RVA = "0x17EE3C0", Offset = "0x17EE3C0", Length = "0x78")]
	[Token(Token = "0x6000095")]
	public static bool InScanArea(TriangulationPoint pa, TriangulationPoint pb, TriangulationPoint pc, TriangulationPoint pd) { }

	[Address(RVA = "0x17ECD3C", Offset = "0x17ECD3C", Length = "0xE8")]
	[Token(Token = "0x6000096")]
	public static Orientation Orient2d(TriangulationPoint pa, TriangulationPoint pb, TriangulationPoint pc) { }

	[Address(RVA = "0x17EECB4", Offset = "0x17EECB4", Length = "0xC4")]
	[Token(Token = "0x6000094")]
	public static bool SmartIncircle(TriangulationPoint pa, TriangulationPoint pb, TriangulationPoint pc, TriangulationPoint pd) { }

}

