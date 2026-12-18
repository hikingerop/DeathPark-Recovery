namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000CA")]
public static class VertexEditing
{

	[Address(RVA = "0x187BB74", Offset = "0x187BB74", Length = "0x2C")]
	[Token(Token = "0x60005F9")]
	private static Edge AlignEdgeWithDirection(EdgeLookup edge, int commonIndex) { }

	[Address(RVA = "0x187AD24", Offset = "0x187AD24", Length = "0xE50")]
	[Token(Token = "0x60005F8")]
	internal static FaceRebuildData ExplodeVertex(IList<Vertex> vertices, IList<SimpleTuple`2<WingedEdge, Int32>> edgeAndCommonIndex, float distance, out Dictionary<Int32, List`1<Int32>>& appendedVertices) { }

	[Address(RVA = "0x18795BC", Offset = "0x18795BC", Length = "0x324")]
	[Extension]
	[Token(Token = "0x60005F4")]
	public static int MergeVertices(ProBuilderMesh mesh, Int32[] indexes, bool collapseToFirst = false) { }

	[Address(RVA = "0x18798E0", Offset = "0x18798E0", Length = "0x88")]
	[Extension]
	[Token(Token = "0x60005F5")]
	public static void SplitVertices(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x1879968", Offset = "0x1879968", Length = "0x3CC")]
	[Extension]
	[Token(Token = "0x60005F6")]
	public static void SplitVertices(ProBuilderMesh mesh, IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x1879D34", Offset = "0x1879D34", Length = "0xFF0")]
	[Extension]
	[Token(Token = "0x60005F7")]
	public static Int32[] WeldVertices(ProBuilderMesh mesh, IEnumerable<Int32> indexes, float neighborRadius) { }

}

