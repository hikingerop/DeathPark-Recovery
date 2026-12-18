namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000073")]
public static class Smoothing
{
	[CompilerGenerated]
	[Token(Token = "0x2000074")]
	private sealed class <>c
	{
		[Token(Token = "0x4000247")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000248")]
		public static Func<Face, Int32> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4000249")]
		public static Func<Face, Int32> <>9__7_0; //Field offset: 0x10

		[Address(RVA = "0x183069C", Offset = "0x183069C", Length = "0x5C")]
		[Token(Token = "0x6000392")]
		private static <>c() { }

		[Address(RVA = "0x18306F8", Offset = "0x18306F8", Length = "0x8")]
		[Token(Token = "0x6000393")]
		public <>c() { }

		[Address(RVA = "0x1830714", Offset = "0x1830714", Length = "0x14")]
		[Token(Token = "0x6000395")]
		internal int <ApplySmoothingGroups>b__7_0(Face x) { }

		[Address(RVA = "0x1830700", Offset = "0x1830700", Length = "0x14")]
		[Token(Token = "0x6000394")]
		internal int <GetUnusedSmoothingGroup>b__3_0(Face x) { }

	}

	[Token(Token = "0x4000244")]
	internal const int smoothingGroupNone = 0; //Field offset: 0x0
	[Token(Token = "0x4000245")]
	internal const int smoothRangeMin = 1; //Field offset: 0x0
	[Token(Token = "0x4000246")]
	internal const int smoothRangeMax = 30; //Field offset: 0x0

	[Address(RVA = "0x182F7BC", Offset = "0x182F7BC", Length = "0x8")]
	[Token(Token = "0x600038E")]
	public static void ApplySmoothingGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, float angleThreshold) { }

	[Address(RVA = "0x182F7C4", Offset = "0x182F7C4", Length = "0x8AC")]
	[Token(Token = "0x600038F")]
	internal static void ApplySmoothingGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, float angleThreshold, Vector3[] normals) { }

	[Address(RVA = "0x1830070", Offset = "0x1830070", Length = "0x2A0")]
	[Token(Token = "0x6000390")]
	private static bool FindSoftEdgesRecursive(Vector3[] normals, WingedEdge wing, float angleThreshold, HashSet<Face> processed) { }

	[Address(RVA = "0x182F728", Offset = "0x182F728", Length = "0x88")]
	[Token(Token = "0x600038C")]
	private static int GetNextUnusedSmoothingGroup(int start, HashSet<Int32> used) { }

	[Address(RVA = "0x182F550", Offset = "0x182F550", Length = "0x1D8")]
	[Token(Token = "0x600038B")]
	public static int GetUnusedSmoothingGroup(ProBuilderMesh mesh) { }

	[Address(RVA = "0x182F7B0", Offset = "0x182F7B0", Length = "0xC")]
	[Token(Token = "0x600038D")]
	public static bool IsSmooth(int index) { }

	[Address(RVA = "0x1830310", Offset = "0x1830310", Length = "0x38C")]
	[Token(Token = "0x6000391")]
	private static bool IsSoftEdge(Vector3[] normals, EdgeLookup left, EdgeLookup right, float threshold) { }

}

