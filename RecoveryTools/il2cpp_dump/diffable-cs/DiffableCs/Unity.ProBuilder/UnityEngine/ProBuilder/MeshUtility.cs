namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000037")]
public static class MeshUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000038")]
	private sealed class <>c
	{
		[Token(Token = "0x40000BB")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000BC")]
		public static Func<Dictionary`2<Vertex, Int32>, IEnumerable`1<Vertex>> <>9__11_0; //Field offset: 0x8

		[Address(RVA = "0x180BBF0", Offset = "0x180BBF0", Length = "0x5C")]
		[Token(Token = "0x60001E3")]
		private static <>c() { }

		[Address(RVA = "0x180BC4C", Offset = "0x180BC4C", Length = "0x8")]
		[Token(Token = "0x60001E4")]
		public <>c() { }

		[Address(RVA = "0x180BC54", Offset = "0x180BC54", Length = "0x50")]
		[Token(Token = "0x60001E5")]
		internal IEnumerable<Vertex> <CollapseSharedVertices>b__11_0(Dictionary<Vertex, Int32> x) { }

	}


	[Address(RVA = "0x180A79C", Offset = "0x180A79C", Length = "0x4AC")]
	[Token(Token = "0x60001DB")]
	public static void CollapseSharedVertices(Mesh mesh, Vertex[] vertices = null) { }

	[Address(RVA = "0x1809EB0", Offset = "0x1809EB0", Length = "0x324")]
	[Token(Token = "0x60001D9")]
	public static void Compile(ProBuilderMesh probuilderMesh, Mesh targetMesh, MeshTopology preferredTopology = 0) { }

	[Address(RVA = "0x1808CCC", Offset = "0x1808CCC", Length = "0x45C")]
	[Token(Token = "0x60001D3")]
	public static void CopyTo(Mesh source, Mesh destination) { }

	[Address(RVA = "0x1808C68", Offset = "0x1808C68", Length = "0x64")]
	[Token(Token = "0x60001D2")]
	public static Mesh DeepCopy(Mesh source) { }

	[Address(RVA = "0x180AC48", Offset = "0x180AC48", Length = "0x320")]
	[Token(Token = "0x60001DC")]
	public static void FitToSize(ProBuilderMesh mesh, Bounds currentSize, Vector3 sizeToFit) { }

	[Address(RVA = "0x1807ED4", Offset = "0x1807ED4", Length = "0x300")]
	[Token(Token = "0x60001D0")]
	internal static Vertex[] GeneratePerTriangleMesh(Mesh mesh) { }

	[Address(RVA = "0x180873C", Offset = "0x180873C", Length = "0x52C")]
	[Token(Token = "0x60001D1")]
	public static void GenerateTangent(Mesh mesh) { }

	[Address(RVA = "0x180BA6C", Offset = "0x180BA6C", Length = "0xC8")]
	[Extension]
	[Token(Token = "0x60001E2")]
	internal static Bounds GetBounds(ProBuilderMesh mesh) { }

	[Address(RVA = "0x1809CDC", Offset = "0x1809CDC", Length = "0xC0")]
	[Token(Token = "0x60001D7")]
	public static uint GetIndexCount(Mesh mesh) { }

	[Address(RVA = "0xF3F12C", Offset = "0xF3F12C", Length = "0x52C")]
	[Token(Token = "0x60001D4")]
	internal static T GetMeshChannel(GameObject gameObject, Func<Mesh, T> attributeGetter) { }

	[Address(RVA = "0x1809D9C", Offset = "0x1809D9C", Length = "0x114")]
	[Token(Token = "0x60001D8")]
	public static uint GetPrimitiveCount(Mesh mesh) { }

	[Address(RVA = "0x18081D4", Offset = "0x18081D4", Length = "0x568")]
	[Extension]
	[Token(Token = "0x60001DA")]
	public static Vertex[] GetVertices(Mesh mesh) { }

	[Address(RVA = "0x180B870", Offset = "0x180B870", Length = "0xF4")]
	[Token(Token = "0x60001E0")]
	internal static bool IsUsedInParticleSystem(ProBuilderMesh pbmesh) { }

	[Address(RVA = "0x1809128", Offset = "0x1809128", Length = "0xBA4")]
	[Token(Token = "0x60001D6")]
	public static string Print(Mesh mesh) { }

	[Address(RVA = "0xF3F658", Offset = "0xF3F658", Length = "0x4AC")]
	[Token(Token = "0x60001D5")]
	private static void PrintAttribute(StringBuilder sb, string title, IEnumerable<T> attrib, string fmt) { }

	[Address(RVA = "0x180B9D4", Offset = "0x180B9D4", Length = "0x98")]
	[Token(Token = "0x60001E1")]
	internal static void RestoreParticleSystem(ProBuilderMesh pbmesh) { }

	[Address(RVA = "0x180AFA0", Offset = "0x180AFA0", Length = "0x1C")]
	[Token(Token = "0x60001DD")]
	internal static string SanityCheck(ProBuilderMesh mesh) { }

	[Address(RVA = "0x1809CCC", Offset = "0x1809CCC", Length = "0x10")]
	[Token(Token = "0x60001DE")]
	internal static string SanityCheck(Mesh mesh) { }

	[Address(RVA = "0x180B5EC", Offset = "0x180B5EC", Length = "0x284")]
	[Token(Token = "0x60001DF")]
	internal static string SanityCheck(IList<Vertex> vertices) { }

}

