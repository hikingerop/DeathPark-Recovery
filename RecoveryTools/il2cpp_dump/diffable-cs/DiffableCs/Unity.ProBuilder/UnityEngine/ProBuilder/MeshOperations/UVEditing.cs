namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000C6")]
internal static class UVEditing
{
	[CompilerGenerated]
	[Token(Token = "0x20000C7")]
	private sealed class <>c
	{
		[Token(Token = "0x4000325")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000326")]
		public static Func<Vector4, Vector2> <>9__2_0; //Field offset: 0x8
		[Token(Token = "0x4000327")]
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__4_1; //Field offset: 0x10
		[Token(Token = "0x4000328")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__8_0; //Field offset: 0x18
		[Token(Token = "0x4000329")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__8_1; //Field offset: 0x20
		[Token(Token = "0x400032A")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__9_0; //Field offset: 0x28
		[Token(Token = "0x400032B")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__11_0; //Field offset: 0x30

		[Address(RVA = "0x1879328", Offset = "0x1879328", Length = "0x5C")]
		[Token(Token = "0x60005E8")]
		private static <>c() { }

		[Address(RVA = "0x1879384", Offset = "0x1879384", Length = "0x8")]
		[Token(Token = "0x60005E9")]
		public <>c() { }

		[Address(RVA = "0x187938C", Offset = "0x187938C", Length = "0x4")]
		[Token(Token = "0x60005EA")]
		internal Vector2 <GetUVs>b__2_0(Vector4 x) { }

		[Address(RVA = "0x187944C", Offset = "0x187944C", Length = "0x18")]
		[Token(Token = "0x60005EC")]
		internal IEnumerable<Int32> <ProjectFacesAuto>b__8_0(Face x) { }

		[Address(RVA = "0x1879464", Offset = "0x1879464", Length = "0x18")]
		[Token(Token = "0x60005ED")]
		internal IEnumerable<Int32> <ProjectFacesAuto>b__8_1(Face x) { }

		[Address(RVA = "0x1879494", Offset = "0x1879494", Length = "0x18")]
		[Token(Token = "0x60005EF")]
		internal IEnumerable<Int32> <ProjectFacesBox>b__11_0(Face x) { }

		[Address(RVA = "0x187947C", Offset = "0x187947C", Length = "0x18")]
		[Token(Token = "0x60005EE")]
		internal IEnumerable<Int32> <ProjectFacesBox>b__9_0(Face x) { }

		[Address(RVA = "0x1879390", Offset = "0x1879390", Length = "0xBC")]
		[Token(Token = "0x60005EB")]
		internal int <SewUVs>b__4_1(KeyValuePair<Int32, Int32> y) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000C8")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032C")]
		public Face f1; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400032D")]
		public Face f2; //Field offset: 0x18

		[Address(RVA = "0x187623C", Offset = "0x187623C", Length = "0x8")]
		[Token(Token = "0x60005F0")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x18794AC", Offset = "0x18794AC", Length = "0x40")]
		[Token(Token = "0x60005F1")]
		internal bool <AutoStitch>b__0(WingedEdge x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000C9")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032E")]
		public int b; //Field offset: 0x10

		[Address(RVA = "0x1877A70", Offset = "0x1877A70", Length = "0x8")]
		[Token(Token = "0x60005F2")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18794EC", Offset = "0x18794EC", Length = "0xD0")]
		[Token(Token = "0x60005F3")]
		internal bool <SewUVs>b__0(KeyValuePair<Int32, Int32> x) { }

	}


	[Address(RVA = "0x1876244", Offset = "0x1876244", Length = "0x9EC")]
	[Token(Token = "0x60005DB")]
	private static bool AlignEdges(ProBuilderMesh mesh, Face faceToMove, Edge edgeToAlignTo, Edge edgeToBeAligned, int channel) { }

	[Address(RVA = "0x18771D0", Offset = "0x18771D0", Length = "0x308")]
	[Token(Token = "0x60005DD")]
	internal static void ApplyUVs(ProBuilderMesh mesh, Vector2[] uvs, int channel, bool applyToMesh = true) { }

	[Address(RVA = "0x1875FC8", Offset = "0x1875FC8", Length = "0x274")]
	[Token(Token = "0x60005DA")]
	public static bool AutoStitch(ProBuilderMesh mesh, Face f1, Face f2, int channel) { }

	[Address(RVA = "0x1877A78", Offset = "0x1877A78", Length = "0xC8")]
	[Extension]
	[Token(Token = "0x60005DF")]
	public static void CollapseUVs(ProBuilderMesh mesh, Int32[] indexes) { }

	[Address(RVA = "0x1878954", Offset = "0x1878954", Length = "0xC4")]
	[Token(Token = "0x60005E4")]
	internal static Vector2 FindMinimalUV(Vector2[] uvs, Int32[] indices = null, float xMin = 0, float yMin = 0) { }

	[Address(RVA = "0x1879258", Offset = "0x1879258", Length = "0xD0")]
	[Token(Token = "0x60005E7")]
	public static Vector2[] FitUVs(Vector2[] uvs) { }

	[Address(RVA = "0x1876C30", Offset = "0x1876C30", Length = "0x248")]
	[Token(Token = "0x60005DC")]
	internal static Vector2[] GetUVs(ProBuilderMesh mesh, int channel) { }

	[Address(RVA = "0x1877F18", Offset = "0x1877F18", Length = "0x398")]
	[Token(Token = "0x60005E2")]
	internal static void ProjectFacesAuto(ProBuilderMesh mesh, Face[] faces, int channel) { }

	[Address(RVA = "0x18782B0", Offset = "0x18782B0", Length = "0x6A4")]
	[Token(Token = "0x60005E3")]
	public static void ProjectFacesBox(ProBuilderMesh mesh, Face[] faces, int channel = 0) { }

	[Address(RVA = "0x1878A18", Offset = "0x1878A18", Length = "0x6CC")]
	[Token(Token = "0x60005E5")]
	public static void ProjectFacesBox(ProBuilderMesh mesh, Face[] faces, Vector2 lowerLeftAnchor, int channel = 0) { }

	[Address(RVA = "0x18790E4", Offset = "0x18790E4", Length = "0x174")]
	[Token(Token = "0x60005E6")]
	public static void ProjectFacesSphere(ProBuilderMesh pb, Int32[] indexes, int channel = 0) { }

	[Address(RVA = "0x18774D8", Offset = "0x18774D8", Length = "0x598")]
	[Extension]
	[Token(Token = "0x60005DE")]
	public static void SewUVs(ProBuilderMesh mesh, Int32[] indexes, float delta) { }

	[Address(RVA = "0x1876E78", Offset = "0x1876E78", Length = "0x358")]
	[Extension]
	[Token(Token = "0x60005E0")]
	public static void SplitUVs(ProBuilderMesh mesh, IEnumerable<Int32> indexes) { }

	[Address(RVA = "0x1877B40", Offset = "0x1877B40", Length = "0x3D8")]
	[Token(Token = "0x60005E1")]
	internal static void SplitUVs(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

}

