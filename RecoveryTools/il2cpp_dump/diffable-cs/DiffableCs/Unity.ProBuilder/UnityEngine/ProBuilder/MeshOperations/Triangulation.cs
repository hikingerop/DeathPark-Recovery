namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000C3")]
internal static class Triangulation
{
	[CompilerGenerated]
	[Token(Token = "0x20000C4")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000322")]
		public int index; //Field offset: 0x10

		[Address(RVA = "0x1875DB8", Offset = "0x1875DB8", Length = "0x8")]
		[Token(Token = "0x60005D4")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x1875DC8", Offset = "0x1875DC8", Length = "0x80")]
		[Token(Token = "0x60005D5")]
		internal TriangulationPoint <Triangulate>b__0(Vector2 x) { }

		[Address(RVA = "0x1875E48", Offset = "0x1875E48", Length = "0x80")]
		[Token(Token = "0x60005D6")]
		internal PolygonPoint <Triangulate>b__1(Vector2 x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000C5")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000323")]
		public int index; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000324")]
		public Func<Vector2, PolygonPoint> <>9__1; //Field offset: 0x18

		[Address(RVA = "0x1875DC0", Offset = "0x1875DC0", Length = "0x8")]
		[Token(Token = "0x60005D7")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x1875EC8", Offset = "0x1875EC8", Length = "0x80")]
		[Token(Token = "0x60005D8")]
		internal PolygonPoint <Triangulate>b__0(Vector2 x) { }

		[Address(RVA = "0x1875F48", Offset = "0x1875F48", Length = "0x80")]
		[Token(Token = "0x60005D9")]
		internal PolygonPoint <Triangulate>b__1(Vector2 x) { }

	}

	[Token(Token = "0x4000321")]
	private static TriangulationContext s_TriangulationContext; //Field offset: 0x0

	[Token(Token = "0x170000D0")]
	private static TriangulationContext triangulationContext
	{
		[Address(RVA = "0x1873FD8", Offset = "0x1873FD8", Length = "0x8C")]
		[Token(Token = "0x60005CD")]
		private get { } //Length: 140
	}

	[Address(RVA = "0x1873FD8", Offset = "0x1873FD8", Length = "0x8C")]
	[Token(Token = "0x60005CD")]
	private static TriangulationContext get_triangulationContext() { }

	[Address(RVA = "0x1874064", Offset = "0x1874064", Length = "0x320")]
	[Token(Token = "0x60005CE")]
	public static bool SortAndTriangulate(IList<Vector2> points, out List<Int32>& indexes, bool convex = false) { }

	[Address(RVA = "0x1874384", Offset = "0x1874384", Length = "0xA84")]
	[Token(Token = "0x60005D2")]
	public static bool Triangulate(IList<Vector2> points, out List<Int32>& indexes, bool convex = false) { }

	[Address(RVA = "0x18752CC", Offset = "0x18752CC", Length = "0xAEC")]
	[Token(Token = "0x60005D3")]
	public static bool Triangulate(IList<Vector2> points, IList<IList`1<Vector2>> holes, out List<Int32>& indexes) { }

	[Address(RVA = "0x1874E08", Offset = "0x1874E08", Length = "0x208")]
	[Token(Token = "0x60005CF")]
	public static bool TriangulateVertices(IList<Vertex> vertices, out List<Int32>& triangles, bool unordered = true, bool convex = false) { }

	[Address(RVA = "0x1875160", Offset = "0x1875160", Length = "0x16C")]
	[Token(Token = "0x60005D0")]
	public static bool TriangulateVertices(Vector3[] vertices, out List<Int32>& triangles, Vector3[][] holes = null) { }

	[Address(RVA = "0x1875010", Offset = "0x1875010", Length = "0x150")]
	[Token(Token = "0x60005D1")]
	public static bool TriangulateVertices(Vector3[] vertices, out List<Int32>& triangles, bool unordered = true, bool convex = false) { }

}

