namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000A0")]
public static class CombineMeshes
{
	[CompilerGenerated]
	[Token(Token = "0x20000A1")]
	private sealed class <>c
	{
		[Token(Token = "0x40002CC")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002CD")]
		public static Func<Face, Int32> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x1858090", Offset = "0x1858090", Length = "0x5C")]
		[Token(Token = "0x6000505")]
		private static <>c() { }

		[Address(RVA = "0x18580EC", Offset = "0x18580EC", Length = "0x8")]
		[Token(Token = "0x6000506")]
		public <>c() { }

		[Address(RVA = "0x18580F4", Offset = "0x18580F4", Length = "0x14")]
		[Token(Token = "0x6000507")]
		internal int <SplitByMaxVertexCount>b__5_0(Face x) { }

	}


	[Address(RVA = "0x18561F8", Offset = "0x18561F8", Length = "0xACC")]
	[Token(Token = "0x6000502")]
	private static void AccumulateMeshesInfo(IEnumerable<ProBuilderMesh> meshes, int offset, ref List<Vertex>& vertices, ref List<Face>& faces, ref List<Face>& autoUvFaces, ref List<SharedVertex>& sharedVertices, ref List<SharedVertex>& sharedTextures, ref List<Material>& materialMap, Transform targetTransform = null) { }

	[Address(RVA = "0x1855290", Offset = "0x1855290", Length = "0x4")]
	[Obsolete("Combine(IEnumerable<ProBuilderMesh> meshes) is deprecated. Plase use Combine(IEnumerable<ProBuilderMesh> meshes, ProBuilderMesh meshTarget).")]
	[Token(Token = "0x60004FF")]
	public static List<ProBuilderMesh> Combine(IEnumerable<ProBuilderMesh> meshes) { }

	[Address(RVA = "0x18557A4", Offset = "0x18557A4", Length = "0xA54")]
	[Token(Token = "0x6000500")]
	public static List<ProBuilderMesh> Combine(IEnumerable<ProBuilderMesh> meshes, ProBuilderMesh meshTarget) { }

	[Address(RVA = "0x1855294", Offset = "0x1855294", Length = "0x510")]
	[Token(Token = "0x6000501")]
	private static List<ProBuilderMesh> CombineToNewMeshes(IEnumerable<ProBuilderMesh> meshes) { }

	[Address(RVA = "0x185787C", Offset = "0x185787C", Length = "0x814")]
	[Token(Token = "0x6000503")]
	private static ProBuilderMesh CreateMeshFromSplit(List<Vertex> vertices, List<Face> faces, Dictionary<Int32, Int32> sharedVertexLookup, Dictionary<Int32, Int32> sharedTextureLookup, Dictionary<Int32, Int32> remap, Material[] materials) { }

	[Address(RVA = "0x1856CC4", Offset = "0x1856CC4", Length = "0xBB8")]
	[Token(Token = "0x6000504")]
	internal static List<ProBuilderMesh> SplitByMaxVertexCount(IList<Vertex> vertices, IList<Face> faces, IList<SharedVertex> sharedVertices, IList<SharedVertex> sharedTextures, uint maxVertexCount = 65535) { }

}

