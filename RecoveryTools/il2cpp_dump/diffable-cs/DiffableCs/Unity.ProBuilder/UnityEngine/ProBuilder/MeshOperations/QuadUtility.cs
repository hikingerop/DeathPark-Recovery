namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000BF")]
public static class QuadUtility
{

	[Address(RVA = "0x1871E74", Offset = "0x1871E74", Length = "0x25C")]
	[Token(Token = "0x60005BA")]
	private static Face GetBestQuadConnection(WingedEdge wing, Dictionary<EdgeLookup, Single> connections) { }

	[Address(RVA = "0x187181C", Offset = "0x187181C", Length = "0x658")]
	[Extension]
	[Token(Token = "0x60005BB")]
	private static float GetQuadScore(ProBuilderMesh mesh, WingedEdge left, WingedEdge right, float normalThreshold = 0.9) { }

	[Address(RVA = "0x186DEA4", Offset = "0x186DEA4", Length = "0x85C")]
	[Extension]
	[Token(Token = "0x60005B9")]
	public static List<Face> ToQuads(ProBuilderMesh mesh, IList<Face> faces, bool smoothing = true) { }

}

