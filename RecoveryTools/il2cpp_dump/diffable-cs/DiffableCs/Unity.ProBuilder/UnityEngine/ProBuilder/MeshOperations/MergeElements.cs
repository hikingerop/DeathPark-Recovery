namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000B3")]
public static class MergeElements
{
	[CompilerGenerated]
	[Token(Token = "0x20000B4")]
	private sealed class <>c
	{
		[Token(Token = "0x4000307")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000308")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0x186D038", Offset = "0x186D038", Length = "0x5C")]
		[Token(Token = "0x6000584")]
		private static <>c() { }

		[Address(RVA = "0x186D094", Offset = "0x186D094", Length = "0x8")]
		[Token(Token = "0x6000585")]
		public <>c() { }

		[Address(RVA = "0x186D09C", Offset = "0x186D09C", Length = "0x14")]
		[Token(Token = "0x6000586")]
		internal IEnumerable<Int32> <Merge>b__1_0(Face x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000B5")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000309")]
		public HashSet<Face> remove; //Field offset: 0x10

		[Address(RVA = "0x186C4D8", Offset = "0x186C4D8", Length = "0x8")]
		[Token(Token = "0x6000587")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x186D0B0", Offset = "0x186D0B0", Length = "0x64")]
		[Token(Token = "0x6000588")]
		internal bool <MergePairs>b__0(Face x) { }

	}


	[Address(RVA = "0x186C4E0", Offset = "0x186C4E0", Length = "0x4AC")]
	[Token(Token = "0x6000583")]
	internal static void CollapseCoincidentVertices(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x186C98C", Offset = "0x186C98C", Length = "0x370")]
	[Token(Token = "0x6000582")]
	public static Face Merge(ProBuilderMesh target, IEnumerable<Face> faces) { }

	[Address(RVA = "0x186BDE0", Offset = "0x186BDE0", Length = "0x6F8")]
	[Token(Token = "0x6000581")]
	public static List<Face> MergePairs(ProBuilderMesh target, IEnumerable<SimpleTuple`2<Face, Face>> pairs, bool collapseCoincidentVertices = true) { }

}

