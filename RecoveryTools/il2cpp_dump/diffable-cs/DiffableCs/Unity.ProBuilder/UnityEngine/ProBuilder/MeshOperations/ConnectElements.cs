namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000A3")]
public static class ConnectElements
{
	[CompilerGenerated]
	[Token(Token = "0x20000A4")]
	private sealed class <>c
	{
		[Token(Token = "0x40002D0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002D1")]
		public static Func<Face, IEnumerable`1<Edge>> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x40002D2")]
		public static Func<Face, Int32> <>9__2_1; //Field offset: 0x10
		[Token(Token = "0x40002D3")]
		public static Func<ConnectFaceRebuildData, FaceRebuildData> <>9__2_2; //Field offset: 0x18
		[Token(Token = "0x40002D4")]
		public static Func<Face, Int32> <>9__3_0; //Field offset: 0x20
		[Token(Token = "0x40002D5")]
		public static Func<ConnectFaceRebuildData, FaceRebuildData> <>9__3_1; //Field offset: 0x28
		[Token(Token = "0x40002D6")]
		public static Func<ConnectFaceRebuildData, IEnumerable`1<Edge>> <>9__3_2; //Field offset: 0x30
		[Token(Token = "0x40002D7")]
		public static Func<EdgeLookup, Edge> <>9__3_4; //Field offset: 0x38
		[Token(Token = "0x40002D8")]
		public static Func<Int32, List`1<Vertex>> <>9__5_0; //Field offset: 0x40
		[Token(Token = "0x40002D9")]
		public static Func<Int32, List`1<Int32>> <>9__5_1; //Field offset: 0x48
		[Token(Token = "0x40002DA")]
		public static Func<WingedEdge, Edge> <>9__5_2; //Field offset: 0x50
		[Token(Token = "0x40002DB")]
		public static Func<WingedEdge, Edge> <>9__6_0; //Field offset: 0x58
		[Token(Token = "0x40002DC")]
		public static Func<Int32, List`1<Vertex>> <>9__8_0; //Field offset: 0x60
		[Token(Token = "0x40002DD")]
		public static Func<Int32, List`1<Int32>> <>9__8_1; //Field offset: 0x68
		[Token(Token = "0x40002DE")]
		public static Func<Int32, List`1<Int32>> <>9__8_2; //Field offset: 0x70

		[Address(RVA = "0x185D30C", Offset = "0x185D30C", Length = "0x5C")]
		[Token(Token = "0x6000512")]
		private static <>c() { }

		[Address(RVA = "0x185D368", Offset = "0x185D368", Length = "0x8")]
		[Token(Token = "0x6000513")]
		public <>c() { }

		[Address(RVA = "0x185D370", Offset = "0x185D370", Length = "0x18")]
		[Token(Token = "0x6000514")]
		internal IEnumerable<Edge> <Connect>b__0_0(Face x) { }

		[Address(RVA = "0x185D388", Offset = "0x185D388", Length = "0x14")]
		[Token(Token = "0x6000515")]
		internal int <Connect>b__2_1(Face x) { }

		[Address(RVA = "0x185D39C", Offset = "0x185D39C", Length = "0x14")]
		[Token(Token = "0x6000516")]
		internal FaceRebuildData <Connect>b__2_2(ConnectFaceRebuildData x) { }

		[Address(RVA = "0x185D3B0", Offset = "0x185D3B0", Length = "0x14")]
		[Token(Token = "0x6000517")]
		internal int <Connect>b__3_0(Face x) { }

		[Address(RVA = "0x185D3C4", Offset = "0x185D3C4", Length = "0x14")]
		[Token(Token = "0x6000518")]
		internal FaceRebuildData <Connect>b__3_1(ConnectFaceRebuildData x) { }

		[Address(RVA = "0x185D3D8", Offset = "0x185D3D8", Length = "0x28")]
		[Token(Token = "0x6000519")]
		internal IEnumerable<Edge> <Connect>b__3_2(ConnectFaceRebuildData x) { }

		[Address(RVA = "0x185D400", Offset = "0x185D400", Length = "0x8")]
		[Token(Token = "0x600051A")]
		internal Edge <Connect>b__3_4(EdgeLookup x) { }

		[Address(RVA = "0x185D408", Offset = "0x185D408", Length = "0x68")]
		[Token(Token = "0x600051B")]
		internal List<Vertex> <ConnectEdgesInFace>b__5_0(int x) { }

		[Address(RVA = "0x185D470", Offset = "0x185D470", Length = "0x68")]
		[Token(Token = "0x600051C")]
		internal List<Int32> <ConnectEdgesInFace>b__5_1(int x) { }

		[Address(RVA = "0x185D4D8", Offset = "0x185D4D8", Length = "0x14")]
		[Token(Token = "0x600051D")]
		internal Edge <ConnectEdgesInFace>b__5_2(WingedEdge x) { }

		[Address(RVA = "0x185D500", Offset = "0x185D500", Length = "0x68")]
		[Token(Token = "0x600051F")]
		internal List<Vertex> <ConnectIndexesPerFace>b__8_0(int x) { }

		[Address(RVA = "0x185D568", Offset = "0x185D568", Length = "0x68")]
		[Token(Token = "0x6000520")]
		internal List<Int32> <ConnectIndexesPerFace>b__8_1(int x) { }

		[Address(RVA = "0x185D5D0", Offset = "0x185D5D0", Length = "0x68")]
		[Token(Token = "0x6000521")]
		internal List<Int32> <ConnectIndexesPerFace>b__8_2(int x) { }

		[Address(RVA = "0x185D4EC", Offset = "0x185D4EC", Length = "0x14")]
		[Token(Token = "0x600051E")]
		internal Edge <InsertVertices>b__6_0(WingedEdge x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000A5")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002DF")]
		public Dictionary<Int32, Int32> lookup; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002E0")]
		public ProBuilderMesh mesh; //Field offset: 0x18

		[Address(RVA = "0x185B050", Offset = "0x185B050", Length = "0x8")]
		[Token(Token = "0x6000522")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x185D638", Offset = "0x185D638", Length = "0x70")]
		[Token(Token = "0x6000523")]
		internal int <Connect>b__0(int x) { }

		[Address(RVA = "0x185D6A8", Offset = "0x185D6A8", Length = "0x44")]
		[Token(Token = "0x6000524")]
		internal int <Connect>b__3(int x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000A6")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E1")]
		public HashSet<Int32> appended; //Field offset: 0x10

		[Address(RVA = "0x185D304", Offset = "0x185D304", Length = "0x8")]
		[Token(Token = "0x6000525")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x185D6EC", Offset = "0x185D6EC", Length = "0x94")]
		[Token(Token = "0x6000526")]
		internal bool <Connect>b__3(Edge x) { }

	}


	[Address(RVA = "0x1858134", Offset = "0x1858134", Length = "0x344")]
	[Extension]
	[Token(Token = "0x6000509")]
	public static Face[] Connect(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x1859DA8", Offset = "0x1859DA8", Length = "0x98")]
	[Extension]
	[Token(Token = "0x600050A")]
	public static SimpleTuple<Face[], Edge[]> Connect(ProBuilderMesh mesh, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x1859E40", Offset = "0x1859E40", Length = "0x1210")]
	[Extension]
	[Token(Token = "0x600050B")]
	public static Int32[] Connect(ProBuilderMesh mesh, IList<Int32> indexes) { }

	[Address(RVA = "0x1858478", Offset = "0x1858478", Length = "0x1930")]
	[Extension]
	[Token(Token = "0x600050C")]
	internal static ActionResult Connect(ProBuilderMesh mesh, IEnumerable<Edge> edges, out Face[] addedFaces, out Edge[] connections, bool returnFaces = false, bool returnEdges = false, HashSet<Face> faceMask = null) { }

	[Address(RVA = "0x185CCB8", Offset = "0x185CCB8", Length = "0x64C")]
	[Token(Token = "0x600050D")]
	private static List<ConnectFaceRebuildData> ConnectEdgesInFace(Face face, WingedEdge a, WingedEdge b, List<Vertex> vertices) { }

	[Address(RVA = "0x185C480", Offset = "0x185C480", Length = "0x838")]
	[Token(Token = "0x600050E")]
	private static List<ConnectFaceRebuildData> ConnectEdgesInFace(Face face, List<WingedEdge> edges, List<Vertex> vertices) { }

	[Address(RVA = "0x185B8A0", Offset = "0x185B8A0", Length = "0x754")]
	[Token(Token = "0x6000510")]
	private static List<ConnectFaceRebuildData> ConnectIndexesPerFace(Face face, int a, int b, List<Vertex> vertices, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x185B058", Offset = "0x185B058", Length = "0x848")]
	[Token(Token = "0x6000511")]
	private static List<ConnectFaceRebuildData> ConnectIndexesPerFace(Face face, List<Int32> indexes, List<Vertex> vertices, Dictionary<Int32, Int32> lookup, int sharedIndexOffset) { }

	[Address(RVA = "0x185BFF4", Offset = "0x185BFF4", Length = "0x48C")]
	[Token(Token = "0x600050F")]
	private static bool InsertVertices(Face face, List<WingedEdge> edges, List<Vertex> vertices, out ConnectFaceRebuildData data) { }

}

