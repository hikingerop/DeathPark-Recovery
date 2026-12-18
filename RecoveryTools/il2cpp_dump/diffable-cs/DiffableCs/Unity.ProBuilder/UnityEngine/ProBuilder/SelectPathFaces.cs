namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000069")]
internal static class SelectPathFaces
{
	[Token(Token = "0x4000219")]
	private static Int32[] s_cachedPredecessors; //Field offset: 0x0
	[Token(Token = "0x400021A")]
	private static int s_cachedStart; //Field offset: 0x8
	[Token(Token = "0x400021B")]
	private static ProBuilderMesh s_cachedMesh; //Field offset: 0x10
	[Token(Token = "0x400021C")]
	private static int s_cachedFacesCount; //Field offset: 0x18
	[Token(Token = "0x400021D")]
	private static List<WingedEdge> s_cachedWings; //Field offset: 0x20
	[Token(Token = "0x400021E")]
	private static Dictionary<Face, Int32> s_cachedFacesIndex; //Field offset: 0x28

	[Address(RVA = "0x1824478", Offset = "0x1824478", Length = "0x8C")]
	[Token(Token = "0x6000332")]
	private static SelectPathFaces() { }

	[Address(RVA = "0x1823928", Offset = "0x1823928", Length = "0x740")]
	[Token(Token = "0x600032F")]
	private static Int32[] Dijkstra(ProBuilderMesh mesh, int start) { }

	[Address(RVA = "0x1823808", Offset = "0x1823808", Length = "0x120")]
	[Token(Token = "0x6000331")]
	private static List<Int32> GetMinimalPath(Int32[] predecessors, int start, int end) { }

	[Address(RVA = "0x1823564", Offset = "0x1823564", Length = "0x2A4")]
	[Token(Token = "0x600032E")]
	public static List<Int32> GetPath(ProBuilderMesh mesh, int start, int end) { }

	[Address(RVA = "0x1824068", Offset = "0x1824068", Length = "0x410")]
	[Token(Token = "0x6000330")]
	private static float GetWeight(int face1, int face2, ProBuilderMesh mesh) { }

}

