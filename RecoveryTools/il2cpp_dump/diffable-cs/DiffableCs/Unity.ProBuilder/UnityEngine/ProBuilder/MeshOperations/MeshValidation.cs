namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000BA")]
public static class MeshValidation
{
	[CompilerGenerated]
	[Token(Token = "0x20000BC")]
	private sealed class <>c
	{
		[Token(Token = "0x4000317")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000318")]
		public static Func<Triangle, IEnumerable`1<Int32>> <>9__4_0; //Field offset: 0x8
		[Token(Token = "0x4000319")]
		public static Func<Triangle, IEnumerable`1<Int32>> <>9__4_1; //Field offset: 0x10
		[Token(Token = "0x400031A")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__7_0; //Field offset: 0x18

		[Address(RVA = "0x18716BC", Offset = "0x18716BC", Length = "0x5C")]
		[Token(Token = "0x60005B0")]
		private static <>c() { }

		[Address(RVA = "0x1871718", Offset = "0x1871718", Length = "0x8")]
		[Token(Token = "0x60005B1")]
		public <>c() { }

		[Address(RVA = "0x1871720", Offset = "0x1871720", Length = "0x28")]
		[Token(Token = "0x60005B2")]
		internal IEnumerable<Int32> <EnsureFacesAreComposedOfContiguousTriangles>b__4_0(Triangle x) { }

		[Address(RVA = "0x1871748", Offset = "0x1871748", Length = "0x28")]
		[Token(Token = "0x60005B3")]
		internal IEnumerable<Int32> <EnsureFacesAreComposedOfContiguousTriangles>b__4_1(Triangle x) { }

		[Address(RVA = "0x1871770", Offset = "0x1871770", Length = "0x18")]
		[Token(Token = "0x60005B4")]
		internal IEnumerable<Int32> <RemoveUnusedVertices>b__7_0(Face x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000BD")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031B")]
		public ProBuilderMesh mesh; //Field offset: 0x10

		[Address(RVA = "0x1870E30", Offset = "0x1870E30", Length = "0x8")]
		[Token(Token = "0x60005B5")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x1871788", Offset = "0x1871788", Length = "0x5C")]
		[Token(Token = "0x60005B6")]
		internal bool <RebuildSelectionIndexes>b__0(Face x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000BE")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031C")]
		public Triangle triangle; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400031D")]
		public Func<Triangle, Boolean> <>9__0; //Field offset: 0x20

		[Address(RVA = "0x186FB94", Offset = "0x186FB94", Length = "0x8")]
		[Token(Token = "0x60005B7")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x18717E4", Offset = "0x18717E4", Length = "0x38")]
		[Token(Token = "0x60005B8")]
		internal bool <CollectFaceGroups>b__0(Triangle x) { }

	}

	[Token(Token = "0x20000BB")]
	private enum AttributeValidationStrategy
	{
		Resize = 0,
		Nullify = 1,
	}


	[Address(RVA = "0x186F894", Offset = "0x186F894", Length = "0x300")]
	[Extension]
	[Token(Token = "0x60005A3")]
	internal static List<List`1<Triangle>> CollectFaceGroups(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x186EBA4", Offset = "0x186EBA4", Length = "0x14")]
	[Extension]
	[Token(Token = "0x600059E")]
	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh) { }

	[Address(RVA = "0x186EBB8", Offset = "0x186EBB8", Length = "0x3FC")]
	[Extension]
	[Token(Token = "0x600059F")]
	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh, IList<Face> faces) { }

	[Address(RVA = "0x186EFB4", Offset = "0x186EFB4", Length = "0x158")]
	[Extension]
	[Token(Token = "0x60005A0")]
	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x186F10C", Offset = "0x186F10C", Length = "0x138")]
	[Extension]
	[Token(Token = "0x60005A1")]
	public static bool ContainsNonContiguousTriangles(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0xF3FB04", Offset = "0xF3FB04", Length = "0x124")]
	[Token(Token = "0x60005AD")]
	private static void EnsureArraySize(ref T[] attribute, int expectedVertexCount, AttributeValidationStrategy strategy = 1, T fill = null) { }

	[Address(RVA = "0x186F244", Offset = "0x186F244", Length = "0x650")]
	[Extension]
	[Token(Token = "0x60005A2")]
	public static List<Face> EnsureFacesAreComposedOfContiguousTriangles(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0xF3FC28", Offset = "0xF3FC28", Length = "0x1E0")]
	[Token(Token = "0x60005AE")]
	private static void EnsureListSize(ref List<T>& attribute, int expectedVertexCount, AttributeValidationStrategy strategy = 1, T fill = null) { }

	[Address(RVA = "0x1870E38", Offset = "0x1870E38", Length = "0x134")]
	[Token(Token = "0x60005A9")]
	internal static bool EnsureMeshIsValid(ProBuilderMesh mesh, out int removedVertices) { }

	[Address(RVA = "0x18714EC", Offset = "0x18714EC", Length = "0x1D0")]
	[Token(Token = "0x60005AC")]
	private static void EnsureRealNumbers(IList<Vector4> attribute) { }

	[Address(RVA = "0x1871320", Offset = "0x1871320", Length = "0x1CC")]
	[Token(Token = "0x60005AB")]
	private static void EnsureRealNumbers(IList<Vector3> attribute) { }

	[Address(RVA = "0x1871160", Offset = "0x1871160", Length = "0x1C0")]
	[Token(Token = "0x60005AA")]
	private static void EnsureRealNumbers(IList<Vector2> attribute) { }

	[Address(RVA = "0x1870F6C", Offset = "0x1870F6C", Length = "0x1F4")]
	[Token(Token = "0x60005AF")]
	private static void EnsureValidAttributes(ProBuilderMesh mesh) { }

	[Address(RVA = "0x1870838", Offset = "0x1870838", Length = "0x424")]
	[Token(Token = "0x60005A7")]
	internal static List<Edge> RebuildEdges(IEnumerable<Edge> edges, List<Int32> removed) { }

	[Address(RVA = "0x1870484", Offset = "0x1870484", Length = "0x3B4")]
	[Token(Token = "0x60005A6")]
	internal static List<Int32> RebuildIndexes(IEnumerable<Int32> indices, List<Int32> removed) { }

	[Address(RVA = "0x1870C5C", Offset = "0x1870C5C", Length = "0x1D4")]
	[Token(Token = "0x60005A8")]
	internal static void RebuildSelectionIndexes(ProBuilderMesh mesh, ref Face[] faces, ref Edge[] edges, ref Int32[] indices, IEnumerable<Int32> removed) { }

	[Address(RVA = "0x186FB9C", Offset = "0x186FB9C", Length = "0x8E8")]
	[Token(Token = "0x60005A4")]
	public static bool RemoveDegenerateTriangles(ProBuilderMesh mesh, List<Int32> removed = null) { }

	[Address(RVA = "0x186CCFC", Offset = "0x186CCFC", Length = "0x33C")]
	[Token(Token = "0x60005A5")]
	public static bool RemoveUnusedVertices(ProBuilderMesh mesh, List<Int32> removed = null) { }

}

