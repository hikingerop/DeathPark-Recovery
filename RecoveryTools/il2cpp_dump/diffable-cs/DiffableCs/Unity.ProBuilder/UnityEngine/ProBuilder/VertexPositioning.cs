namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000083")]
public static class VertexPositioning
{
	[Token(Token = "0x4000277")]
	private static List<Int32> s_CoincidentVertices; //Field offset: 0x0

	[Address(RVA = "0x183B040", Offset = "0x183B040", Length = "0x8C")]
	[Token(Token = "0x6000449")]
	private static VertexPositioning() { }

	[Address(RVA = "0x183AA38", Offset = "0x183AA38", Length = "0x35C")]
	[Extension]
	[Token(Token = "0x6000447")]
	public static void SetSharedVertexPosition(ProBuilderMesh mesh, int sharedVertexHandle, Vector3 position) { }

	[Address(RVA = "0x183AD94", Offset = "0x183AD94", Length = "0x2AC")]
	[Extension]
	[Token(Token = "0x6000448")]
	internal static void SetSharedVertexValues(ProBuilderMesh mesh, int sharedVertexHandle, Vertex vertex) { }

	[Address(RVA = "0x183A544", Offset = "0x183A544", Length = "0x12C")]
	[Extension]
	[Token(Token = "0x6000443")]
	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<Int32> indexes, Vector3 offset) { }

	[Address(RVA = "0x183A7E0", Offset = "0x183A7E0", Length = "0x12C")]
	[Extension]
	[Token(Token = "0x6000444")]
	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<Edge> edges, Vector3 offset) { }

	[Address(RVA = "0x183A90C", Offset = "0x183A90C", Length = "0x12C")]
	[Extension]
	[Token(Token = "0x6000445")]
	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<Face> faces, Vector3 offset) { }

	[Address(RVA = "0x183A670", Offset = "0x183A670", Length = "0x170")]
	[Token(Token = "0x6000446")]
	private static void TranslateVerticesInternal(ProBuilderMesh mesh, IEnumerable<Int32> indices, Vector3 offset) { }

	[Address(RVA = "0x1839F84", Offset = "0x1839F84", Length = "0x114")]
	[Extension]
	[Token(Token = "0x6000441")]
	public static void TranslateVerticesInWorldSpace(ProBuilderMesh mesh, Int32[] indexes, Vector3 offset) { }

	[Address(RVA = "0x183A098", Offset = "0x183A098", Length = "0x4AC")]
	[Extension]
	[Token(Token = "0x6000442")]
	internal static void TranslateVerticesInWorldSpace(ProBuilderMesh mesh, Int32[] indexes, Vector3 offset, float snapValue, bool snapAxisOnly) { }

	[Address(RVA = "0x1839E0C", Offset = "0x1839E0C", Length = "0x178")]
	[Extension]
	[Token(Token = "0x6000440")]
	public static Vector3[] VerticesInWorldSpace(ProBuilderMesh mesh) { }

}

