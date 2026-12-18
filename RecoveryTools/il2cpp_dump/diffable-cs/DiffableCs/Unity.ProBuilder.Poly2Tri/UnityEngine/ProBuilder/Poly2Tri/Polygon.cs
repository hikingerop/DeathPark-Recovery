namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000002")]
internal class Polygon : Triangulatable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	protected List<TriangulationPoint> _points; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	protected List<TriangulationPoint> _steinerPoints; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	protected List<Polygon> _holes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000004")]
	protected List<DelaunayTriangle> _triangles; //Field offset: 0x28

	[Token(Token = "0x17000002")]
	public override IList<DelaunayTriangle> Triangles
	{
		[Address(RVA = "0x17EA2E8", Offset = "0x17EA2E8", Length = "0x8")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	public override TriangulationMode TriangulationMode
	{
		[Address(RVA = "0x17EA240", Offset = "0x17EA240", Length = "0x8")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17E9E08", Offset = "0x17E9E08", Length = "0x3B0")]
	[Token(Token = "0x6000001")]
	public Polygon(IList<PolygonPoint> points) { }

	[Address(RVA = "0x17EA1B8", Offset = "0x17EA1B8", Length = "0x88")]
	[Token(Token = "0x6000002")]
	public Polygon(IEnumerable<PolygonPoint> points) { }

	[Address(RVA = "0x17EA248", Offset = "0x17EA248", Length = "0xA0")]
	[Token(Token = "0x6000004")]
	public void AddHole(Polygon poly) { }

	[Address(RVA = "0x17EA2F0", Offset = "0x17EA2F0", Length = "0x58")]
	[Token(Token = "0x6000006")]
	public override void AddTriangle(DelaunayTriangle t) { }

	[Address(RVA = "0x17EA348", Offset = "0x17EA348", Length = "0x58")]
	[Token(Token = "0x6000007")]
	public override void AddTriangles(IEnumerable<DelaunayTriangle> list) { }

	[Address(RVA = "0x17EA2E8", Offset = "0x17EA2E8", Length = "0x8")]
	[Token(Token = "0x6000005")]
	public override IList<DelaunayTriangle> get_Triangles() { }

	[Address(RVA = "0x17EA240", Offset = "0x17EA240", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public override TriangulationMode get_TriangulationMode() { }

	[Address(RVA = "0x17EA3A0", Offset = "0x17EA3A0", Length = "0x494")]
	[Token(Token = "0x6000008")]
	public override void Prepare(TriangulationContext tcx) { }

}

