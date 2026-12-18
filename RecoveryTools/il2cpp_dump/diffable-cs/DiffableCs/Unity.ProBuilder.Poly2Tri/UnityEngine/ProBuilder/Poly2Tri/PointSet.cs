namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000011")]
internal class PointSet : Triangulatable
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002C")]
	private IList<TriangulationPoint> <Points>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002D")]
	private IList<DelaunayTriangle> <Triangles>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000010")]
	public private override IList<TriangulationPoint> Points
	{
		[Address(RVA = "0x17EF830", Offset = "0x17EF830", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		 get { } //Length: 8
		[Address(RVA = "0x17EF838", Offset = "0x17EF838", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000075")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public private override IList<DelaunayTriangle> Triangles
	{
		[Address(RVA = "0x17EF840", Offset = "0x17EF840", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
		[Address(RVA = "0x17EF848", Offset = "0x17EF848", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000077")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public override TriangulationMode TriangulationMode
	{
		[Address(RVA = "0x17EF8D8", Offset = "0x17EF8D8", Length = "0x8")]
		[Token(Token = "0x6000079")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17EF850", Offset = "0x17EF850", Length = "0x88")]
	[Token(Token = "0x6000078")]
	public PointSet(List<TriangulationPoint> points) { }

	[Address(RVA = "0x17EF8E0", Offset = "0x17EF8E0", Length = "0xAC")]
	[Token(Token = "0x600007A")]
	public override void AddTriangle(DelaunayTriangle t) { }

	[Address(RVA = "0x17EF98C", Offset = "0x17EF98C", Length = "0x324")]
	[Token(Token = "0x600007B")]
	public override void AddTriangles(IEnumerable<DelaunayTriangle> list) { }

	[Address(RVA = "0x17EF830", Offset = "0x17EF830", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	public override IList<TriangulationPoint> get_Points() { }

	[Address(RVA = "0x17EF840", Offset = "0x17EF840", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000076")]
	public override IList<DelaunayTriangle> get_Triangles() { }

	[Address(RVA = "0x17EF8D8", Offset = "0x17EF8D8", Length = "0x8")]
	[Token(Token = "0x6000079")]
	public override TriangulationMode get_TriangulationMode() { }

	[Address(RVA = "0x17EFCB0", Offset = "0x17EFCB0", Length = "0x1A4")]
	[Token(Token = "0x600007C")]
	public override void Prepare(TriangulationContext tcx) { }

	[Address(RVA = "0x17EF838", Offset = "0x17EF838", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000075")]
	private void set_Points(IList<TriangulationPoint> value) { }

	[Address(RVA = "0x17EF848", Offset = "0x17EF848", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000077")]
	private void set_Triangles(IList<DelaunayTriangle> value) { }

}

