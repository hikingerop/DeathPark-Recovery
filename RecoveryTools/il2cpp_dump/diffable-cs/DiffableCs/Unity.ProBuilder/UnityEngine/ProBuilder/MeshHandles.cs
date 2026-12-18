namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000035")]
internal static class MeshHandles
{
	[CompilerGenerated]
	[Token(Token = "0x2000036")]
	private sealed class <>c
	{
		[Token(Token = "0x40000B8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000B9")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__9_0; //Field offset: 0x8
		[Token(Token = "0x40000BA")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__10_0; //Field offset: 0x10

		[Address(RVA = "0x1807E40", Offset = "0x1807E40", Length = "0x5C")]
		[Token(Token = "0x60001CC")]
		private static <>c() { }

		[Address(RVA = "0x1807E9C", Offset = "0x1807E9C", Length = "0x8")]
		[Token(Token = "0x60001CD")]
		public <>c() { }

		[Address(RVA = "0x1807EA4", Offset = "0x1807EA4", Length = "0x18")]
		[Token(Token = "0x60001CE")]
		internal IEnumerable<Int32> <CreateFaceMesh>b__9_0(Face x) { }

		[Address(RVA = "0x1807EBC", Offset = "0x1807EBC", Length = "0x18")]
		[Token(Token = "0x60001CF")]
		internal IEnumerable<Int32> <CreateFaceMeshFromFaces>b__10_0(Face x) { }

	}

	[Token(Token = "0x40000AF")]
	private static List<Vector3> s_Vector2List; //Field offset: 0x0
	[Token(Token = "0x40000B0")]
	private static List<Vector3> s_Vector3List; //Field offset: 0x8
	[Token(Token = "0x40000B1")]
	private static List<Vector4> s_Vector4List; //Field offset: 0x10
	[Token(Token = "0x40000B2")]
	private static List<Int32> s_IndexList; //Field offset: 0x18
	[Token(Token = "0x40000B3")]
	private static List<Int32> s_SharedVertexIndexList; //Field offset: 0x20
	[Token(Token = "0x40000B4")]
	private static readonly Vector2 k_Billboard0; //Field offset: 0x28
	[Token(Token = "0x40000B5")]
	private static readonly Vector2 k_Billboard1; //Field offset: 0x30
	[Token(Token = "0x40000B6")]
	private static readonly Vector2 k_Billboard2; //Field offset: 0x38
	[Token(Token = "0x40000B7")]
	private static readonly Vector2 k_Billboard3; //Field offset: 0x40

	[Address(RVA = "0x1807B18", Offset = "0x1807B18", Length = "0x328")]
	[Token(Token = "0x60001CB")]
	private static MeshHandles() { }

	[Address(RVA = "0x1806BC4", Offset = "0x1806BC4", Length = "0x63C")]
	[Token(Token = "0x60001C9")]
	internal static void CreateEdgeBillboardMesh(ProBuilderMesh mesh, Mesh target) { }

	[Address(RVA = "0x1807200", Offset = "0x1807200", Length = "0x918")]
	[Token(Token = "0x60001CA")]
	internal static void CreateEdgeBillboardMesh(ProBuilderMesh mesh, Mesh target, ICollection<Edge> edges) { }

	[Address(RVA = "0x1805278", Offset = "0x1805278", Length = "0x3B8")]
	[Token(Token = "0x60001C2")]
	internal static void CreateEdgeMesh(ProBuilderMesh mesh, Mesh target) { }

	[Address(RVA = "0x1805630", Offset = "0x1805630", Length = "0x2A4")]
	[Token(Token = "0x60001C3")]
	internal static void CreateEdgeMesh(ProBuilderMesh mesh, Mesh target, Edge[] edges) { }

	[Address(RVA = "0x1804FBC", Offset = "0x1804FBC", Length = "0x168")]
	[Token(Token = "0x60001C0")]
	internal static void CreateFaceMesh(ProBuilderMesh mesh, Mesh target) { }

	[Address(RVA = "0x1805124", Offset = "0x1805124", Length = "0x154")]
	[Token(Token = "0x60001C1")]
	internal static void CreateFaceMeshFromFaces(ProBuilderMesh mesh, IList<Face> faces, Mesh target) { }

	[Address(RVA = "0x18064CC", Offset = "0x18064CC", Length = "0x6F8")]
	[Token(Token = "0x60001C7")]
	internal static void CreatePointBillboardMesh(IList<Vector3> positions, Mesh target) { }

	[Address(RVA = "0x1805D44", Offset = "0x1805D44", Length = "0x788")]
	[Token(Token = "0x60001C8")]
	private static void CreatePointBillboardMesh(IList<Vector3> positions, IList<Int32> indexes, Mesh target) { }

	[Address(RVA = "0x1805B90", Offset = "0x1805B90", Length = "0x1B4")]
	[Token(Token = "0x60001C6")]
	private static void CreatePointMesh(Vector3[] positions, IList<Int32> indexes, Mesh target) { }

	[Address(RVA = "0x18058D4", Offset = "0x18058D4", Length = "0x1DC")]
	[Token(Token = "0x60001C4")]
	internal static void CreateVertexMesh(ProBuilderMesh mesh, Mesh target) { }

	[Address(RVA = "0x1805AB0", Offset = "0x1805AB0", Length = "0xE0")]
	[Token(Token = "0x60001C5")]
	internal static void CreateVertexMesh(ProBuilderMesh mesh, Mesh target, IList<Int32> indexes) { }

}

