namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000020")]
internal static class EdgeUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000021")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000076")]
		public ProBuilderMesh mesh; //Field offset: 0x10

		[Address(RVA = "0x17F8824", Offset = "0x17F8824", Length = "0x8")]
		[Token(Token = "0x60000D5")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x17F9118", Offset = "0x17F9118", Length = "0x8")]
		[Token(Token = "0x60000D6")]
		internal Edge <GetSharedVertexHandleEdges>b__0(Edge x) { }

	}


	[Address(RVA = "0x17F8ED0", Offset = "0x17F8ED0", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x60000D3")]
	internal static Int32[] AllTriangles(Edge[] edges) { }

	[Address(RVA = "0x17F8BCC", Offset = "0x17F8BCC", Length = "0xE4")]
	[Extension]
	[Token(Token = "0x60000D0")]
	internal static bool Contains(Edge[] edges, Edge edge) { }

	[Address(RVA = "0x17F8CB0", Offset = "0x17F8CB0", Length = "0x7C")]
	[Extension]
	[Token(Token = "0x60000D1")]
	internal static bool Contains(Edge[] edges, int x, int y) { }

	[Address(RVA = "0x17F88D8", Offset = "0x17F88D8", Length = "0x90")]
	[Extension]
	[Token(Token = "0x60000CE")]
	internal static Edge GetEdgeWithSharedVertexHandles(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x17F8F90", Offset = "0x17F8F90", Length = "0x174")]
	[Extension]
	[Token(Token = "0x60000D4")]
	internal static Face GetFace(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x17F882C", Offset = "0x17F882C", Length = "0xAC")]
	[Extension]
	[Token(Token = "0x60000CD")]
	public static Edge GetSharedVertexHandleEdge(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x17F8754", Offset = "0x17F8754", Length = "0xD0")]
	[Extension]
	[Token(Token = "0x60000CC")]
	public static IEnumerable<Edge> GetSharedVertexHandleEdges(ProBuilderMesh mesh, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x17F8D2C", Offset = "0x17F8D2C", Length = "0x1A4")]
	[Extension]
	[Token(Token = "0x60000D2")]
	internal static int IndexOf(ProBuilderMesh mesh, IList<Edge> edges, Edge edge) { }

	[Address(RVA = "0x17F8968", Offset = "0x17F8968", Length = "0x250")]
	[Token(Token = "0x60000CF")]
	public static bool ValidateEdge(ProBuilderMesh mesh, Edge edge, out SimpleTuple<Face, Edge>& validEdge) { }

}

