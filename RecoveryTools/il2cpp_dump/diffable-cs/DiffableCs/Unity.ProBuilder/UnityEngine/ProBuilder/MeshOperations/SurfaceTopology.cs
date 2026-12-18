namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000C1")]
public static class SurfaceTopology
{
	[CompilerGenerated]
	[Token(Token = "0x20000C2")]
	private sealed class <>c
	{
		[Token(Token = "0x400031E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400031F")]
		public static Func<FaceRebuildData, Face> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x4000320")]
		public static Func<Vertex, Vector3> <>9__3_0; //Field offset: 0x10

		[Address(RVA = "0x1873F48", Offset = "0x1873F48", Length = "0x5C")]
		[Token(Token = "0x60005C9")]
		private static <>c() { }

		[Address(RVA = "0x1873FA4", Offset = "0x1873FA4", Length = "0x8")]
		[Token(Token = "0x60005CA")]
		public <>c() { }

		[Address(RVA = "0x1873FC0", Offset = "0x1873FC0", Length = "0x18")]
		[Token(Token = "0x60005CC")]
		internal Vector3 <GetWindingOrder>b__3_0(Vertex x) { }

		[Address(RVA = "0x1873FAC", Offset = "0x1873FAC", Length = "0x14")]
		[Token(Token = "0x60005CB")]
		internal Face <ToTriangles>b__0_0(FaceRebuildData x) { }

	}


	[Address(RVA = "0x18726F0", Offset = "0x18726F0", Length = "0x460")]
	[Token(Token = "0x60005BF")]
	private static List<FaceRebuildData> BreakFaceIntoTris(Face face, List<Vertex> vertices, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x18732E8", Offset = "0x18732E8", Length = "0x744")]
	[Extension]
	[Token(Token = "0x60005C4")]
	public static ActionResult ConformNormals(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x1873C84", Offset = "0x1873C84", Length = "0x110")]
	[Token(Token = "0x60005C6")]
	internal static ActionResult ConformOppositeNormal(WingedEdge source) { }

	[Address(RVA = "0x1872FA0", Offset = "0x1872FA0", Length = "0x348")]
	[Extension]
	[Token(Token = "0x60005C3")]
	public static bool FlipEdge(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1873B28", Offset = "0x1873B28", Length = "0x15C")]
	[Token(Token = "0x60005C7")]
	private static Edge GetCommonEdgeInWindingOrder(WingedEdge wing) { }

	[Address(RVA = "0x1873A2C", Offset = "0x1873A2C", Length = "0xFC")]
	[Token(Token = "0x60005C5")]
	private static void GetWindingFlags(WingedEdge edge, bool flag, Dictionary<Face, Boolean> flags) { }

	[Address(RVA = "0x1872B50", Offset = "0x1872B50", Length = "0x38")]
	[Extension]
	[Token(Token = "0x60005C0")]
	public static WindingOrder GetWindingOrder(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1872E08", Offset = "0x1872E08", Length = "0x198")]
	[Token(Token = "0x60005C1")]
	private static WindingOrder GetWindingOrder(IList<Vertex> vertices, IList<Int32> indexes) { }

	[Address(RVA = "0x1872B88", Offset = "0x1872B88", Length = "0x280")]
	[Token(Token = "0x60005C2")]
	public static WindingOrder GetWindingOrder(IList<Vector2> points) { }

	[Address(RVA = "0x1873D94", Offset = "0x1873D94", Length = "0x1B4")]
	[Token(Token = "0x60005C8")]
	internal static void MatchNormal(Face source, Face target, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x1872190", Offset = "0x1872190", Length = "0x560")]
	[Extension]
	[Token(Token = "0x60005BE")]
	public static Face[] ToTriangles(ProBuilderMesh mesh, IList<Face> faces) { }

}

