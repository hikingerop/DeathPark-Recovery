namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000AB")]
public static class ElementSelection
{
	[CompilerGenerated]
	[Token(Token = "0x20000AC")]
	private sealed class <>c
	{
		[Token(Token = "0x40002E9")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002EA")]
		public static Func<Face, IEnumerable`1<Edge>> <>9__5_0; //Field offset: 0x8
		[Token(Token = "0x40002EB")]
		public static Func<KeyValuePair`2<Edge, List`1<Edge>>, Boolean> <>9__5_1; //Field offset: 0x10
		[Token(Token = "0x40002EC")]
		public static Func<KeyValuePair`2<Edge, List`1<Edge>>, Edge> <>9__5_2; //Field offset: 0x18
		[Token(Token = "0x40002ED")]
		public static Func<KeyValuePair`2<Edge, List`1<Face>>, Boolean> <>9__7_0; //Field offset: 0x20
		[Token(Token = "0x40002EE")]
		public static Func<KeyValuePair`2<Edge, List`1<Face>>, Face> <>9__7_1; //Field offset: 0x28
		[Token(Token = "0x40002EF")]
		public static Func<EdgeLookup, Edge> <>9__10_0; //Field offset: 0x30
		[Token(Token = "0x40002F0")]
		public static Func<EdgeLookup, Edge> <>9__11_0; //Field offset: 0x38
		[Token(Token = "0x40002F1")]
		public static Func<EdgeLookup, Edge> <>9__12_0; //Field offset: 0x40
		[Token(Token = "0x40002F2")]
		public static Func<EdgeLookup, Edge> <>9__13_0; //Field offset: 0x48
		[Token(Token = "0x40002F3")]
		public static Func<WingedEdge, Edge> <>9__14_0; //Field offset: 0x50
		[Token(Token = "0x40002F4")]
		public static Func<WingedEdge, Edge> <>9__15_0; //Field offset: 0x58
		[Token(Token = "0x40002F5")]
		public static Func<WingedEdge, Edge> <>9__15_1; //Field offset: 0x60
		[Token(Token = "0x40002F6")]
		public static Func<WingedEdge, Edge> <>9__26_0; //Field offset: 0x68
		[Token(Token = "0x40002F7")]
		public static Comparison<SimpleTuple`2<Int32, Int32>> <>9__27_0; //Field offset: 0x70

		[Address(RVA = "0x1863E08", Offset = "0x1863E08", Length = "0x5C")]
		[Token(Token = "0x6000553")]
		private static <>c() { }

		[Address(RVA = "0x1863E64", Offset = "0x1863E64", Length = "0x8")]
		[Token(Token = "0x6000554")]
		public <>c() { }

		[Address(RVA = "0x1864278", Offset = "0x1864278", Length = "0x14")]
		[Token(Token = "0x6000561")]
		internal Edge <FindHoles>b__26_0(WingedEdge x) { }

		[Address(RVA = "0x186428C", Offset = "0x186428C", Length = "0x144")]
		[Token(Token = "0x6000562")]
		internal int <FindHoles>b__27_0(SimpleTuple<Int32, Int32> x, SimpleTuple<Int32, Int32> y) { }

		[Address(RVA = "0x186422C", Offset = "0x186422C", Length = "0x8")]
		[Token(Token = "0x600055C")]
		internal Edge <GetEdgeLoop>b__12_0(EdgeLookup x) { }

		[Address(RVA = "0x186423C", Offset = "0x186423C", Length = "0x14")]
		[Token(Token = "0x600055E")]
		internal Edge <GetEdgeLoopInternal>b__14_0(WingedEdge x) { }

		[Address(RVA = "0x1864250", Offset = "0x1864250", Length = "0x14")]
		[Token(Token = "0x600055F")]
		internal Edge <GetEdgeLoopInternalIterative>b__15_0(WingedEdge x) { }

		[Address(RVA = "0x1864264", Offset = "0x1864264", Length = "0x14")]
		[Token(Token = "0x6000560")]
		internal Edge <GetEdgeLoopInternalIterative>b__15_1(WingedEdge x) { }

		[Address(RVA = "0x1864234", Offset = "0x1864234", Length = "0x8")]
		[Token(Token = "0x600055D")]
		internal Edge <GetEdgeLoopIterative>b__13_0(EdgeLookup x) { }

		[Address(RVA = "0x186421C", Offset = "0x186421C", Length = "0x8")]
		[Token(Token = "0x600055A")]
		internal Edge <GetEdgeRing>b__10_0(EdgeLookup x) { }

		[Address(RVA = "0x1864224", Offset = "0x1864224", Length = "0x8")]
		[Token(Token = "0x600055B")]
		internal Edge <GetEdgeRingIterative>b__11_0(EdgeLookup x) { }

		[Address(RVA = "0x1863E6C", Offset = "0x1863E6C", Length = "0x18")]
		[Token(Token = "0x6000555")]
		internal IEnumerable<Edge> <GetPerimeterEdges>b__5_0(Face x) { }

		[Address(RVA = "0x1863E84", Offset = "0x1863E84", Length = "0xE0")]
		[Token(Token = "0x6000556")]
		internal bool <GetPerimeterEdges>b__5_1(KeyValuePair<Edge, List`1<Edge>> x) { }

		[Address(RVA = "0x1863F64", Offset = "0x1863F64", Length = "0xEC")]
		[Token(Token = "0x6000557")]
		internal Edge <GetPerimeterEdges>b__5_2(KeyValuePair<Edge, List`1<Edge>> x) { }

		[Address(RVA = "0x1864050", Offset = "0x1864050", Length = "0xE0")]
		[Token(Token = "0x6000558")]
		internal bool <GetPerimeterFaces>b__7_0(KeyValuePair<Edge, List`1<Face>> x) { }

		[Address(RVA = "0x1864130", Offset = "0x1864130", Length = "0xEC")]
		[Token(Token = "0x6000559")]
		internal Face <GetPerimeterFaces>b__7_1(KeyValuePair<Edge, List`1<Face>> x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000AD")]
	private sealed class <>c__DisplayClass25_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F8")]
		public Face face; //Field offset: 0x10

		[Address(RVA = "0x18643D0", Offset = "0x18643D0", Length = "0x8")]
		[Token(Token = "0x6000563")]
		public <>c__DisplayClass25_0() { }

		[Address(RVA = "0x18643D8", Offset = "0x18643D8", Length = "0x20")]
		[Token(Token = "0x6000564")]
		internal bool <GetFaceLoop>b__0(WingedEdge x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000AE")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F9")]
		public HashSet<Int32> common; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002FA")]
		public Func<WingedEdge, Boolean> <>9__1; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002FB")]
		public Func<WingedEdge, Boolean> <>9__2; //Field offset: 0x20

		[Address(RVA = "0x18643F8", Offset = "0x18643F8", Length = "0x8")]
		[Token(Token = "0x6000565")]
		public <>c__DisplayClass27_0() { }

		[Address(RVA = "0x1864400", Offset = "0x1864400", Length = "0x74")]
		[Token(Token = "0x6000566")]
		internal bool <FindHoles>b__1(WingedEdge w) { }

		[Address(RVA = "0x1864474", Offset = "0x1864474", Length = "0x74")]
		[Token(Token = "0x6000567")]
		internal bool <FindHoles>b__2(WingedEdge w) { }

	}

	[Token(Token = "0x40002E7")]
	private const int k_MaxHoleIterations = 2048; //Field offset: 0x0
	[Token(Token = "0x40002E8")]
	private static readonly Vector3 Vector3_Zero; //Field offset: 0x0

	[Address(RVA = "0x1863DBC", Offset = "0x1863DBC", Length = "0x4C")]
	[Token(Token = "0x6000552")]
	private static ElementSelection() { }

	[Address(RVA = "0x18603E4", Offset = "0x18603E4", Length = "0x80")]
	[Token(Token = "0x600053F")]
	private static WingedEdge EdgeRingNext(WingedEdge edge) { }

	[Address(RVA = "0x1863374", Offset = "0x1863374", Length = "0x9C8")]
	[Token(Token = "0x6000550")]
	internal static List<List`1<WingedEdge>> FindHoles(List<WingedEdge> wings, HashSet<Int32> common) { }

	[Address(RVA = "0x1862FC4", Offset = "0x1862FC4", Length = "0x3B0")]
	[Token(Token = "0x600054F")]
	internal static List<List`1<Edge>> FindHoles(ProBuilderMesh mesh, IEnumerable<Int32> indexes) { }

	[Address(RVA = "0x1863D3C", Offset = "0x1863D3C", Length = "0x80")]
	[Token(Token = "0x6000551")]
	private static WingedEdge FindNextEdgeInHole(WingedEdge wing, int common) { }

	[Address(RVA = "0x1862470", Offset = "0x1862470", Length = "0x288")]
	[Token(Token = "0x600054A")]
	internal static void Flood(ProBuilderMesh pb, WingedEdge wing, Vector3 wingNrm, float maxAngle, HashSet<Face> selection) { }

	[Address(RVA = "0x18623F4", Offset = "0x18623F4", Length = "0x7C")]
	[Token(Token = "0x6000549")]
	internal static void Flood(WingedEdge wing, HashSet<Face> selection) { }

	[Address(RVA = "0x18626F8", Offset = "0x18626F8", Length = "0x2D0")]
	[Token(Token = "0x600054B")]
	public static HashSet<Face> FloodSelection(ProBuilderMesh mesh, IList<Face> faces, float maxAngleDiff) { }

	[Address(RVA = "0x185EAF8", Offset = "0x185EAF8", Length = "0x648")]
	[Token(Token = "0x600053A")]
	internal static Edge[] GetConnectedEdges(ProBuilderMesh mesh, Int32[] indexes) { }

	[Address(RVA = "0x1860E34", Offset = "0x1860E34", Length = "0x3A8")]
	[Token(Token = "0x6000542")]
	internal static bool GetEdgeLoop(ProBuilderMesh mesh, IEnumerable<Edge> edges, out Edge[] loop) { }

	[Address(RVA = "0x18611DC", Offset = "0x18611DC", Length = "0x274")]
	[Token(Token = "0x6000544")]
	private static bool GetEdgeLoopInternal(WingedEdge start, int startIndex, HashSet<EdgeLookup> used) { }

	[Address(RVA = "0x1861760", Offset = "0x1861760", Length = "0x3A8")]
	[Token(Token = "0x6000545")]
	private static void GetEdgeLoopInternalIterative(WingedEdge start, Edge edge, HashSet<EdgeLookup> used) { }

	[Address(RVA = "0x1861450", Offset = "0x1861450", Length = "0x310")]
	[Token(Token = "0x6000543")]
	internal static bool GetEdgeLoopIterative(ProBuilderMesh mesh, IEnumerable<Edge> edges, out Edge[] loop) { }

	[Address(RVA = "0x1860464", Offset = "0x1860464", Length = "0x4D0")]
	[Token(Token = "0x6000540")]
	internal static IEnumerable<Edge> GetEdgeRing(ProBuilderMesh pb, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x1860934", Offset = "0x1860934", Length = "0x500")]
	[Token(Token = "0x6000541")]
	internal static IEnumerable<Edge> GetEdgeRingIterative(ProBuilderMesh pb, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x1862BC8", Offset = "0x1862BC8", Length = "0x1E0")]
	[Token(Token = "0x600054E")]
	private static HashSet<Face> GetFaceLoop(List<WingedEdge> wings, Face face, bool ring) { }

	[Address(RVA = "0x18629C8", Offset = "0x18629C8", Length = "0x200")]
	[Token(Token = "0x600054C")]
	public static HashSet<Face> GetFaceLoop(ProBuilderMesh mesh, Face[] faces, bool ring = false) { }

	[Address(RVA = "0x1862DA8", Offset = "0x1862DA8", Length = "0x21C")]
	[Token(Token = "0x600054D")]
	public static HashSet<Face> GetFaceRingAndLoop(ProBuilderMesh mesh, Face[] faces) { }

	[Address(RVA = "0x184C0B4", Offset = "0x184C0B4", Length = "0x310")]
	[Token(Token = "0x6000538")]
	internal static List<SimpleTuple`2<Face, Edge>> GetNeighborFaces(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x185E858", Offset = "0x185E858", Length = "0x2A0")]
	[Token(Token = "0x6000539")]
	internal static List<Face> GetNeighborFaces(ProBuilderMesh mesh, Int32[] indexes) { }

	[Address(RVA = "0x185E5D0", Offset = "0x185E5D0", Length = "0x288")]
	[Token(Token = "0x6000537")]
	public static void GetNeighborFaces(ProBuilderMesh mesh, Edge edge, List<Face> neighborFaces) { }

	[Address(RVA = "0x185F140", Offset = "0x185F140", Length = "0x5B8")]
	[Extension]
	[Token(Token = "0x600053B")]
	public static IEnumerable<Edge> GetPerimeterEdges(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x185F6F8", Offset = "0x185F6F8", Length = "0x328")]
	[Token(Token = "0x600053C")]
	internal static Int32[] GetPerimeterEdges(ProBuilderMesh mesh, IList<Edge> edges) { }

	[Address(RVA = "0x185FA20", Offset = "0x185FA20", Length = "0x6D4")]
	[Token(Token = "0x600053D")]
	internal static IEnumerable<Face> GetPerimeterFaces(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x18600F4", Offset = "0x18600F4", Length = "0x2F0")]
	[Token(Token = "0x600053E")]
	internal static Int32[] GetPerimeterVertices(ProBuilderMesh mesh, Int32[] indexes, Edge[] universal_edges_all) { }

	[Address(RVA = "0x1861B08", Offset = "0x1861B08", Length = "0x284")]
	[Token(Token = "0x6000547")]
	internal static List<WingedEdge> GetSpokes(WingedEdge wing, int sharedIndex, bool allowHoles = false) { }

	[Address(RVA = "0x1861E74", Offset = "0x1861E74", Length = "0x580")]
	[Token(Token = "0x6000548")]
	public static HashSet<Face> GrowSelection(ProBuilderMesh mesh, IEnumerable<Face> faces, float maxAngleDiff = -1) { }

	[Address(RVA = "0x1861D8C", Offset = "0x1861D8C", Length = "0xE8")]
	[Token(Token = "0x6000546")]
	private static WingedEdge NextSpoke(WingedEdge wing, int pivot, bool opp) { }

}

