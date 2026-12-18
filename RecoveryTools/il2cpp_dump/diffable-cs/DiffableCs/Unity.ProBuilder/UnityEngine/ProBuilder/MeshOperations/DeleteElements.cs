namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000A7")]
public static class DeleteElements
{
	[CompilerGenerated]
	[Token(Token = "0x20000A8")]
	private sealed class <>c
	{
		[Token(Token = "0x40002E2")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002E3")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x185DEC8", Offset = "0x185DEC8", Length = "0x5C")]
		[Token(Token = "0x600052D")]
		private static <>c() { }

		[Address(RVA = "0x185DF24", Offset = "0x185DF24", Length = "0x8")]
		[Token(Token = "0x600052E")]
		public <>c() { }

		[Address(RVA = "0x185DF2C", Offset = "0x185DF2C", Length = "0x18")]
		[Token(Token = "0x600052F")]
		internal IEnumerable<Int32> <DeleteFaces>b__3_0(Face x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000A9")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E4")]
		public List<Int32> sorted; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002E5")]
		public Int32[] offset; //Field offset: 0x18

		[Address(RVA = "0x185D780", Offset = "0x185D780", Length = "0x8")]
		[Token(Token = "0x6000530")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x185DF44", Offset = "0x185DF44", Length = "0xF8")]
		[Token(Token = "0x6000531")]
		internal bool <DeleteVertices>b__0(KeyValuePair<Int32, Int32> x) { }

		[Address(RVA = "0x185E03C", Offset = "0x185E03C", Length = "0x220")]
		[Token(Token = "0x6000532")]
		internal KeyValuePair<Int32, Int32> <DeleteVertices>b__1(KeyValuePair<Int32, Int32> y) { }

		[Address(RVA = "0x185E25C", Offset = "0x185E25C", Length = "0xF8")]
		[Token(Token = "0x6000533")]
		internal bool <DeleteVertices>b__2(KeyValuePair<Int32, Int32> x) { }

		[Address(RVA = "0x185E354", Offset = "0x185E354", Length = "0x220")]
		[Token(Token = "0x6000534")]
		internal KeyValuePair<Int32, Int32> <DeleteVertices>b__3(KeyValuePair<Int32, Int32> y) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000AA")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E6")]
		public ProBuilderMesh mesh; //Field offset: 0x10

		[Address(RVA = "0x185D788", Offset = "0x185D788", Length = "0x8")]
		[Token(Token = "0x6000535")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x185E574", Offset = "0x185E574", Length = "0x5C")]
		[Token(Token = "0x6000536")]
		internal int <DeleteFaces>b__0(Face x) { }

	}


	[Address(RVA = "0x184CEB0", Offset = "0x184CEB0", Length = "0x78")]
	[Extension]
	[Token(Token = "0x6000528")]
	public static Int32[] DeleteFace(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1854C9C", Offset = "0x1854C9C", Length = "0x100")]
	[Extension]
	[Token(Token = "0x6000529")]
	public static Int32[] DeleteFaces(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x185D790", Offset = "0x185D790", Length = "0x5F0")]
	[Extension]
	[Token(Token = "0x600052A")]
	public static Int32[] DeleteFaces(ProBuilderMesh mesh, IList<Int32> faceIndexes) { }

	[Address(RVA = "0x184EC7C", Offset = "0x184EC7C", Length = "0x4C8")]
	[Extension]
	[Token(Token = "0x6000527")]
	public static void DeleteVertices(ProBuilderMesh mesh, IEnumerable<Int32> distinctIndexes) { }

	[Address(RVA = "0x185DD80", Offset = "0x185DD80", Length = "0xA4")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("Use MeshValidation.RemoveDegenerateTriangles")]
	[Token(Token = "0x600052B")]
	public static Int32[] RemoveDegenerateTriangles(ProBuilderMesh mesh) { }

	[Address(RVA = "0x185DE24", Offset = "0x185DE24", Length = "0xA4")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("Use MeshValidation.RemoveUnusedVertices")]
	[Token(Token = "0x600052C")]
	public static Int32[] RemoveUnusedVertices(ProBuilderMesh mesh) { }

}

