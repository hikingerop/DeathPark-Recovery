namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x2000098")]
public static class AppendElements
{
	[CompilerGenerated]
	[Token(Token = "0x2000099")]
	private sealed class <>c
	{
		[Token(Token = "0x40002B8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002B9")]
		public static Func<Vector3[], Int32> <>9__8_0; //Field offset: 0x8
		[Token(Token = "0x40002BA")]
		public static Func<Vertex, Vector3> <>9__10_0; //Field offset: 0x10
		[Token(Token = "0x40002BB")]
		public static Func<Vertex, Vector3> <>9__10_1; //Field offset: 0x18
		[Token(Token = "0x40002BC")]
		public static Func<FaceRebuildData, Face> <>9__18_0; //Field offset: 0x20

		[Address(RVA = "0x185136C", Offset = "0x185136C", Length = "0x5C")]
		[Token(Token = "0x60004E4")]
		private static <>c() { }

		[Address(RVA = "0x18513C8", Offset = "0x18513C8", Length = "0x8")]
		[Token(Token = "0x60004E5")]
		public <>c() { }

		[Address(RVA = "0x18513D0", Offset = "0x18513D0", Length = "0x14")]
		[Token(Token = "0x60004E6")]
		internal int <CreateShapeFromPolygon>b__8_0(Vector3[] arr) { }

		[Address(RVA = "0x18513E4", Offset = "0x18513E4", Length = "0x18")]
		[Token(Token = "0x60004E7")]
		internal Vector3 <FaceWithVerticesAndHole>b__10_0(Vertex v) { }

		[Address(RVA = "0x18513FC", Offset = "0x18513FC", Length = "0x18")]
		[Token(Token = "0x60004E8")]
		internal Vector3 <FaceWithVerticesAndHole>b__10_1(Vertex v) { }

		[Address(RVA = "0x1851414", Offset = "0x1851414", Length = "0x14")]
		[Token(Token = "0x60004E9")]
		internal Face <InsertVertexInFace>b__18_0(FaceRebuildData f) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200009A")]
	private sealed class <>c__DisplayClass17_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002BD")]
		public int delCount; //Field offset: 0x10

		[Address(RVA = "0x184EC74", Offset = "0x184EC74", Length = "0x8")]
		[Token(Token = "0x60004EA")]
		public <>c__DisplayClass17_0() { }

		[Address(RVA = "0x1851428", Offset = "0x1851428", Length = "0x6C")]
		[Token(Token = "0x60004EB")]
		internal Edge <AppendVerticesToEdge>b__0(EdgeLookup x) { }

	}


	[Address(RVA = "0x1847624", Offset = "0x1847624", Length = "0x838")]
	[Extension]
	[Token(Token = "0x60004CF")]
	internal static Face AppendFace(ProBuilderMesh mesh, Vector3[] positions, Color[] colors, Vector2[] uv0s, Vector4[] uv2s, Vector4[] uv3s, Face face, Int32[] common) { }

	[Address(RVA = "0x1847E5C", Offset = "0x1847E5C", Length = "0x58C")]
	[Extension]
	[Token(Token = "0x60004D0")]
	public static Face[] AppendFaces(ProBuilderMesh mesh, Vector3[][] positions, Color[][] colors, Vector2[][] uvs, Face[] faces, Int32[][] shared) { }

	[Address(RVA = "0x184CFA8", Offset = "0x184CFA8", Length = "0x1CCC")]
	[Extension]
	[Token(Token = "0x60004E0")]
	public static List<Edge> AppendVerticesToEdge(ProBuilderMesh mesh, IList<Edge> edges, int count) { }

	[Address(RVA = "0x184CF28", Offset = "0x184CF28", Length = "0x80")]
	[Extension]
	[Token(Token = "0x60004DF")]
	public static List<Edge> AppendVerticesToEdge(ProBuilderMesh mesh, Edge edge, int count) { }

	[Address(RVA = "0x184C3C4", Offset = "0x184C3C4", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60004DD")]
	public static Face AppendVerticesToFace(ProBuilderMesh mesh, Face face, Vector3[] points) { }

	[Address(RVA = "0x184C3CC", Offset = "0x184C3CC", Length = "0xAE4")]
	[Extension]
	[Token(Token = "0x60004DE")]
	public static Face AppendVerticesToFace(ProBuilderMesh mesh, Face face, Vector3[] points, bool insertOnEdge) { }

	[Address(RVA = "0x184AC2C", Offset = "0x184AC2C", Length = "0x1488")]
	[Extension]
	[Token(Token = "0x60004DC")]
	public static Face Bridge(ProBuilderMesh mesh, Edge a, Edge b, bool allowNonManifoldGeometry = false) { }

	[Address(RVA = "0x184980C", Offset = "0x184980C", Length = "0x3C")]
	[Extension]
	[Token(Token = "0x60004D4")]
	internal static void ClearAndRefreshMesh(ProBuilderMesh mesh) { }

	[Address(RVA = "0x18483E8", Offset = "0x18483E8", Length = "0x554")]
	[Extension]
	[Token(Token = "0x60004D1")]
	public static Face CreatePolygon(ProBuilderMesh mesh, IList<Int32> indexes, bool unordered) { }

	[Address(RVA = "0x1848A04", Offset = "0x1848A04", Length = "0x914")]
	[Extension]
	[Token(Token = "0x60004D2")]
	public static Face CreatePolygonWithHole(ProBuilderMesh mesh, IList<Int32> indexes, IList<IList`1<Int32>> holes) { }

	[Address(RVA = "0x18497D4", Offset = "0x18497D4", Length = "0x30")]
	[Extension]
	[Token(Token = "0x60004D3")]
	public static ActionResult CreateShapeFromPolygon(PolyShape poly) { }

	[Address(RVA = "0x1849804", Offset = "0x1849804", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60004D5")]
	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals) { }

	[Address(RVA = "0x184A3C4", Offset = "0x184A3C4", Length = "0x8")]
	[Extension]
	[Obsolete("Face.CreateShapeFromPolygon is deprecated as it no longer relies on camera look at.")]
	[Token(Token = "0x60004D6")]
	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals, Vector3 cameraLookAt, IList<IList`1<Vector3>> holePoints = null) { }

	[Address(RVA = "0x1849848", Offset = "0x1849848", Length = "0xB7C")]
	[Extension]
	[Token(Token = "0x60004D7")]
	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals, IList<IList`1<Vector3>> holePoints) { }

	[Address(RVA = "0x184A3CC", Offset = "0x184A3CC", Length = "0x5DC")]
	[Extension]
	[Token(Token = "0x60004DB")]
	public static void DuplicateAndFlip(ProBuilderMesh mesh, Face[] faces) { }

	[Address(RVA = "0x184893C", Offset = "0x184893C", Length = "0xC8")]
	[Token(Token = "0x60004D8")]
	internal static FaceRebuildData FaceWithVertices(List<Vertex> vertices, bool unordered = true) { }

	[Address(RVA = "0x1849318", Offset = "0x1849318", Length = "0x4BC")]
	[Token(Token = "0x60004D9")]
	internal static FaceRebuildData FaceWithVerticesAndHole(List<Vertex> borderVertices, List<List`1<Vertex>> holes) { }

	[Address(RVA = "0x184F144", Offset = "0x184F144", Length = "0xBE8")]
	[Extension]
	[Token(Token = "0x60004E1")]
	public static Face[] InsertVertexInFace(ProBuilderMesh mesh, Face face, Vector3 point) { }

	[Address(RVA = "0x185100C", Offset = "0x185100C", Length = "0x360")]
	[Extension]
	[Token(Token = "0x60004E3")]
	public static Vertex InsertVertexInMesh(ProBuilderMesh mesh, Vector3 point, Vector3 normal) { }

	[Address(RVA = "0x184FD2C", Offset = "0x184FD2C", Length = "0x12E0")]
	[Extension]
	[Token(Token = "0x60004E2")]
	public static Vertex InsertVertexOnEdge(ProBuilderMesh mesh, Edge originalEdge, Vector3 point) { }

	[Address(RVA = "0x184A9A8", Offset = "0x184A9A8", Length = "0x284")]
	[Token(Token = "0x60004DA")]
	internal static List<FaceRebuildData> TentCapWithVertices(List<Vertex> path) { }

}

