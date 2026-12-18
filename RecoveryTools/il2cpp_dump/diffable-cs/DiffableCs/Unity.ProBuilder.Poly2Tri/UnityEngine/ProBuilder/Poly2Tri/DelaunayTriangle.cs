namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000004")]
internal class DelaunayTriangle
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000005")]
	public FixedArray3<TriangulationPoint> Points; //Field offset: 0x10
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000006")]
	public FixedArray3<DelaunayTriangle> Neighbors; //Field offset: 0x28
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000007")]
	public FixedBitArray3 EdgeIsConstrained; //Field offset: 0x40
	[FieldOffset(Offset = "0x43")]
	[Token(Token = "0x4000008")]
	public FixedBitArray3 EdgeIsDelaunay; //Field offset: 0x43
	[CompilerGenerated]
	[FieldOffset(Offset = "0x46")]
	[Token(Token = "0x4000009")]
	private bool <IsInterior>k__BackingField; //Field offset: 0x46

	[Token(Token = "0x17000003")]
	public bool IsInterior
	{
		[Address(RVA = "0x17EA8AC", Offset = "0x17EA8AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000A")]
		 get { } //Length: 8
		[Address(RVA = "0x17EA8B4", Offset = "0x17EA8B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17EA8BC", Offset = "0x17EA8BC", Length = "0xA0")]
	[Token(Token = "0x600000C")]
	public DelaunayTriangle(TriangulationPoint p1, TriangulationPoint p2, TriangulationPoint p3) { }

	[Address(RVA = "0x17EAA3C", Offset = "0x17EAA3C", Length = "0x58")]
	[Token(Token = "0x600000F")]
	public bool Contains(TriangulationPoint p) { }

	[Address(RVA = "0x17EAB58", Offset = "0x17EAB58", Length = "0xCC")]
	[Token(Token = "0x600001D")]
	public int EdgeIndex(TriangulationPoint p1, TriangulationPoint p2) { }

	[Address(RVA = "0x17EA8AC", Offset = "0x17EA8AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000A")]
	public bool get_IsInterior() { }

	[Address(RVA = "0x17EB3FC", Offset = "0x17EB3FC", Length = "0x3C")]
	[Token(Token = "0x600001E")]
	public bool GetConstrainedEdgeCCW(TriangulationPoint p) { }

	[Address(RVA = "0x17EB498", Offset = "0x17EB498", Length = "0x3C")]
	[Token(Token = "0x600001F")]
	public bool GetConstrainedEdgeCW(TriangulationPoint p) { }

	[Address(RVA = "0x17EB56C", Offset = "0x17EB56C", Length = "0x3C")]
	[Token(Token = "0x6000022")]
	public bool GetDelaunayEdgeCCW(TriangulationPoint p) { }

	[Address(RVA = "0x17EB5A8", Offset = "0x17EB5A8", Length = "0x3C")]
	[Token(Token = "0x6000023")]
	public bool GetDelaunayEdgeCW(TriangulationPoint p) { }

	[Address(RVA = "0x17EAA08", Offset = "0x17EAA08", Length = "0x34")]
	[Token(Token = "0x600000E")]
	public int IndexCCWFrom(TriangulationPoint p) { }

	[Address(RVA = "0x17EA95C", Offset = "0x17EA95C", Length = "0xAC")]
	[Token(Token = "0x600000D")]
	public int IndexOf(TriangulationPoint p) { }

	[Address(RVA = "0x17EB17C", Offset = "0x17EB17C", Length = "0x94")]
	[Token(Token = "0x6000019")]
	public void Legalize(TriangulationPoint oPoint, TriangulationPoint nPoint) { }

	[Address(RVA = "0x17EB3CC", Offset = "0x17EB3CC", Length = "0x30")]
	[Token(Token = "0x600001C")]
	public void MarkConstrainedEdge(TriangulationPoint p, TriangulationPoint q) { }

	[Address(RVA = "0x17EB35C", Offset = "0x17EB35C", Length = "0xC")]
	[Token(Token = "0x600001B")]
	public void MarkConstrainedEdge(int index) { }

	[Address(RVA = "0x17EAA94", Offset = "0x17EAA94", Length = "0xC4")]
	[Token(Token = "0x6000010")]
	private void MarkNeighbor(TriangulationPoint p1, TriangulationPoint p2, DelaunayTriangle t) { }

	[Address(RVA = "0x17EAC24", Offset = "0x17EAC24", Length = "0x1A8")]
	[Token(Token = "0x6000011")]
	public void MarkNeighbor(DelaunayTriangle t) { }

	[Address(RVA = "0x17EAFB4", Offset = "0x17EAFB4", Length = "0x7C")]
	[Token(Token = "0x6000015")]
	public DelaunayTriangle NeighborAcrossFrom(TriangulationPoint point) { }

	[Address(RVA = "0x17EAF18", Offset = "0x17EAF18", Length = "0x9C")]
	[Token(Token = "0x6000014")]
	public DelaunayTriangle NeighborCCWFrom(TriangulationPoint point) { }

	[Address(RVA = "0x17EAE7C", Offset = "0x17EAE7C", Length = "0x9C")]
	[Token(Token = "0x6000013")]
	public DelaunayTriangle NeighborCWFrom(TriangulationPoint point) { }

	[Address(RVA = "0x17EADCC", Offset = "0x17EADCC", Length = "0x2C")]
	[Token(Token = "0x6000012")]
	public TriangulationPoint OppositePoint(DelaunayTriangle t, TriangulationPoint p) { }

	[Address(RVA = "0x17EB030", Offset = "0x17EB030", Length = "0x84")]
	[Token(Token = "0x6000016")]
	public TriangulationPoint PointCCWFrom(TriangulationPoint point) { }

	[Address(RVA = "0x17EADF8", Offset = "0x17EADF8", Length = "0x84")]
	[Token(Token = "0x6000017")]
	public TriangulationPoint PointCWFrom(TriangulationPoint point) { }

	[Address(RVA = "0x17EB0B4", Offset = "0x17EB0B4", Length = "0xC8")]
	[Token(Token = "0x6000018")]
	private void RotateCW() { }

	[Address(RVA = "0x17EA8B4", Offset = "0x17EA8B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000B")]
	public void set_IsInterior(bool value) { }

	[Address(RVA = "0x17EB4D4", Offset = "0x17EB4D4", Length = "0x4C")]
	[Token(Token = "0x6000020")]
	public void SetConstrainedEdgeCCW(TriangulationPoint p, bool ce) { }

	[Address(RVA = "0x17EB520", Offset = "0x17EB520", Length = "0x4C")]
	[Token(Token = "0x6000021")]
	public void SetConstrainedEdgeCW(TriangulationPoint p, bool ce) { }

	[Address(RVA = "0x17EB5E4", Offset = "0x17EB5E4", Length = "0x4C")]
	[Token(Token = "0x6000024")]
	public void SetDelaunayEdgeCCW(TriangulationPoint p, bool ce) { }

	[Address(RVA = "0x17EB630", Offset = "0x17EB630", Length = "0x4C")]
	[Token(Token = "0x6000025")]
	public void SetDelaunayEdgeCW(TriangulationPoint p, bool ce) { }

	[Address(RVA = "0x17EB210", Offset = "0x17EB210", Length = "0x14C")]
	[Token(Token = "0x600001A")]
	public virtual string ToString() { }

}

