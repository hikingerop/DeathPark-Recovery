namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000007")]
internal static class DTSweep
{

	[Address(RVA = "0x17EE8A0", Offset = "0x17EE8A0", Length = "0x98")]
	[Token(Token = "0x600004D")]
	private static double BasinAngle(AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED548", Offset = "0x17ED548", Length = "0x1DC")]
	[Token(Token = "0x6000043")]
	private static void EdgeEvent(DTSweepContext tcx, TriangulationPoint ep, TriangulationPoint eq, DelaunayTriangle triangle, TriangulationPoint point) { }

	[Address(RVA = "0x17EC32C", Offset = "0x17EC32C", Length = "0x184")]
	[Token(Token = "0x6000038")]
	private static void EdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ECE24", Offset = "0x17ECE24", Length = "0x130")]
	[Token(Token = "0x600004E")]
	private static void Fill(DTSweepContext tcx, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED0E4", Offset = "0x17ED0E4", Length = "0xF8")]
	[Token(Token = "0x6000048")]
	private static void FillAdvancingFront(DTSweepContext tcx, AdvancingFrontNode n) { }

	[Address(RVA = "0x17EE938", Offset = "0x17EE938", Length = "0x190")]
	[Token(Token = "0x6000049")]
	private static void FillBasin(DTSweepContext tcx, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EEAC8", Offset = "0x17EEAC8", Length = "0x174")]
	[Token(Token = "0x600004A")]
	private static void FillBasinReq(DTSweepContext tcx, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED51C", Offset = "0x17ED51C", Length = "0x2C")]
	[Token(Token = "0x6000039")]
	private static void FillEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED830", Offset = "0x17ED830", Length = "0x108")]
	[Token(Token = "0x6000041")]
	private static void FillLeftAboveEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EDE8C", Offset = "0x17EDE8C", Length = "0x128")]
	[Token(Token = "0x6000040")]
	private static void FillLeftBelowEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EDD98", Offset = "0x17EDD98", Length = "0xF4")]
	[Token(Token = "0x600003F")]
	private static void FillLeftConcaveEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EDC80", Offset = "0x17EDC80", Length = "0x118")]
	[Token(Token = "0x600003E")]
	private static void FillLeftConvexEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED724", Offset = "0x17ED724", Length = "0x10C")]
	[Token(Token = "0x600003D")]
	private static void FillRightAboveEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EDB54", Offset = "0x17EDB54", Length = "0x12C")]
	[Token(Token = "0x600003C")]
	private static void FillRightBelowEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED938", Offset = "0x17ED938", Length = "0xFC")]
	[Token(Token = "0x600003A")]
	private static void FillRightConcaveEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EDA34", Offset = "0x17EDA34", Length = "0x120")]
	[Token(Token = "0x600003B")]
	private static void FillRightConvexEdgeEvent(DTSweepContext tcx, DTSweepConstraint edge, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EBEB8", Offset = "0x17EBEB8", Length = "0x280")]
	[Token(Token = "0x6000033")]
	private static void FinalizationConvexHull(DTSweepContext tcx) { }

	[Address(RVA = "0x17EBE14", Offset = "0x17EBE14", Length = "0xA4")]
	[Token(Token = "0x6000035")]
	private static void FinalizationPolygon(DTSweepContext tcx) { }

	[Address(RVA = "0x17EDFF0", Offset = "0x17EDFF0", Length = "0x384")]
	[Token(Token = "0x6000044")]
	private static void FlipEdgeEvent(DTSweepContext tcx, TriangulationPoint ep, TriangulationPoint eq, DelaunayTriangle t, TriangulationPoint p) { }

	[Address(RVA = "0x17EE634", Offset = "0x17EE634", Length = "0x1A0")]
	[Token(Token = "0x6000047")]
	private static void FlipScanEdgeEvent(DTSweepContext tcx, TriangulationPoint ep, TriangulationPoint eq, DelaunayTriangle flipTriangle, DelaunayTriangle t, TriangulationPoint p) { }

	[Address(RVA = "0x17EE7E0", Offset = "0x17EE7E0", Length = "0xC0")]
	[Token(Token = "0x600004C")]
	private static double HoleAngle(AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED470", Offset = "0x17ED470", Length = "0xAC")]
	[Token(Token = "0x6000042")]
	private static bool IsEdgeSideOfTriangle(DelaunayTriangle triangle, TriangulationPoint ep, TriangulationPoint eq) { }

	[Address(RVA = "0x17EEC3C", Offset = "0x17EEC3C", Length = "0x64")]
	[Token(Token = "0x600004B")]
	private static bool IsShallow(DTSweepContext tcx, AdvancingFrontNode node) { }

	[Address(RVA = "0x17ED1DC", Offset = "0x17ED1DC", Length = "0x248")]
	[Token(Token = "0x600004F")]
	private static bool Legalize(DTSweepContext tcx, DelaunayTriangle t) { }

	[Address(RVA = "0x17ECF78", Offset = "0x17ECF78", Length = "0x158")]
	[Token(Token = "0x6000037")]
	private static AdvancingFrontNode NewFrontTriangle(DTSweepContext tcx, TriangulationPoint point, AdvancingFrontNode node) { }

	[Address(RVA = "0x17EE4DC", Offset = "0x17EE4DC", Length = "0x158")]
	[Token(Token = "0x6000045")]
	private static TriangulationPoint NextFlipPoint(TriangulationPoint ep, TriangulationPoint eq, DelaunayTriangle ot, TriangulationPoint op) { }

	[Address(RVA = "0x17EE438", Offset = "0x17EE438", Length = "0xA4")]
	[Token(Token = "0x6000046")]
	private static DelaunayTriangle NextFlipTriangle(DTSweepContext tcx, Orientation o, DelaunayTriangle t, DelaunayTriangle ot, TriangulationPoint p, TriangulationPoint op) { }

	[Address(RVA = "0x17EC148", Offset = "0x17EC148", Length = "0x10C")]
	[Token(Token = "0x6000036")]
	private static AdvancingFrontNode PointEvent(DTSweepContext tcx, TriangulationPoint point) { }

	[Address(RVA = "0x17EC620", Offset = "0x17EC620", Length = "0x490")]
	[Token(Token = "0x6000050")]
	private static void RotateTrianglePair(DelaunayTriangle t, TriangulationPoint p, DelaunayTriangle ot, TriangulationPoint op) { }

	[Address(RVA = "0x17EBB84", Offset = "0x17EBB84", Length = "0x290")]
	[Token(Token = "0x6000032")]
	private static void Sweep(DTSweepContext tcx) { }

	[Address(RVA = "0x17EB960", Offset = "0x17EB960", Length = "0x4C")]
	[Token(Token = "0x6000031")]
	public static void Triangulate(DTSweepContext tcx) { }

	[Address(RVA = "0x17EC4B4", Offset = "0x17EC4B4", Length = "0x16C")]
	[Token(Token = "0x6000034")]
	private static void TurnAdvancingFrontConvex(DTSweepContext tcx, AdvancingFrontNode b, AdvancingFrontNode c) { }

}

