namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x200000F")]
internal interface Triangulatable
{

	[Token(Token = "0x1700000E")]
	public IList<DelaunayTriangle> Triangles
	{
		[Token(Token = "0x6000070")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000F")]
	public TriangulationMode TriangulationMode
	{
		[Token(Token = "0x6000073")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000071")]
	public void AddTriangle(DelaunayTriangle t) { }

	[Token(Token = "0x6000072")]
	public void AddTriangles(IEnumerable<DelaunayTriangle> list) { }

	[Token(Token = "0x6000070")]
	public IList<DelaunayTriangle> get_Triangles() { }

	[Token(Token = "0x6000073")]
	public TriangulationMode get_TriangulationMode() { }

	[Token(Token = "0x600006F")]
	public void Prepare(TriangulationContext tcx) { }

}

