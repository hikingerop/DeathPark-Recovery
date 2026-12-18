namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x200009B")]
public static class Bevel
{
	[CompilerGenerated]
	[Token(Token = "0x200009C")]
	private sealed class <>c
	{
		[Token(Token = "0x40002BF")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002C0")]
		public static Func<FaceRebuildData, Face> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x40002C1")]
		public static Func<SimpleTuple`2<FaceRebuildData, List`1<Int32>>, Int32> <>9__0_6; //Field offset: 0x10
		[Token(Token = "0x40002C2")]
		public static Func<FaceRebuildData, Face> <>9__0_1; //Field offset: 0x18
		[Token(Token = "0x40002C3")]
		public static Func<FaceRebuildData, Face> <>9__0_2; //Field offset: 0x20
		[Token(Token = "0x40002C4")]
		public static Func<FaceRebuildData, Face> <>9__0_3; //Field offset: 0x28

		[Address(RVA = "0x1854F18", Offset = "0x1854F18", Length = "0x5C")]
		[Token(Token = "0x60004F1")]
		private static <>c() { }

		[Address(RVA = "0x1854F74", Offset = "0x1854F74", Length = "0x8")]
		[Token(Token = "0x60004F2")]
		public <>c() { }

		[Address(RVA = "0x1854F7C", Offset = "0x1854F7C", Length = "0x14")]
		[Token(Token = "0x60004F3")]
		internal Face <BevelEdges>b__0_0(FaceRebuildData x) { }

		[Address(RVA = "0x1855068", Offset = "0x1855068", Length = "0x14")]
		[Token(Token = "0x60004F5")]
		internal Face <BevelEdges>b__0_1(FaceRebuildData x) { }

		[Address(RVA = "0x185507C", Offset = "0x185507C", Length = "0x14")]
		[Token(Token = "0x60004F6")]
		internal Face <BevelEdges>b__0_2(FaceRebuildData x) { }

		[Address(RVA = "0x1855090", Offset = "0x1855090", Length = "0x14")]
		[Token(Token = "0x60004F7")]
		internal Face <BevelEdges>b__0_3(FaceRebuildData x) { }

		[Address(RVA = "0x1854F90", Offset = "0x1854F90", Length = "0xD8")]
		[Token(Token = "0x60004F4")]
		internal int <BevelEdges>b__0_6(SimpleTuple<FaceRebuildData, List`1<Int32>> x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200009D")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C5")]
		public Dictionary<Face, List`1<Int32>> ignore; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C6")]
		public SharedVertex[] sharedIndexes; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C7")]
		public Func<Int32, Int32> <>9__7; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002C8")]
		public Func<Int32, Int32> <>9__8; //Field offset: 0x28

		[Address(RVA = "0x185425C", Offset = "0x185425C", Length = "0x8")]
		[Token(Token = "0x60004F8")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x18550A4", Offset = "0x18550A4", Length = "0x3C")]
		[Token(Token = "0x60004F9")]
		internal int <BevelEdges>b__7(int x) { }

		[Address(RVA = "0x18550E0", Offset = "0x18550E0", Length = "0x3C")]
		[Token(Token = "0x60004FA")]
		internal int <BevelEdges>b__8(int x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200009E")]
	private sealed class <>c__DisplayClass0_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C9")]
		public EdgeLookup lup; //Field offset: 0x10

		[Address(RVA = "0x1854264", Offset = "0x1854264", Length = "0x8")]
		[Token(Token = "0x60004FB")]
		public <>c__DisplayClass0_1() { }

		[Address(RVA = "0x185511C", Offset = "0x185511C", Length = "0x3C")]
		[Token(Token = "0x60004FC")]
		internal bool <BevelEdges>b__4(WingedEdge x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200009F")]
	private sealed class <>c__DisplayClass0_2
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002CA")]
		public int c; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002CB")]
		public <>c__DisplayClass0_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x1854C94", Offset = "0x1854C94", Length = "0x8")]
		[Token(Token = "0x60004FD")]
		public <>c__DisplayClass0_2() { }

		[Address(RVA = "0x1855158", Offset = "0x1855158", Length = "0x138")]
		[Token(Token = "0x60004FE")]
		internal bool <BevelEdges>b__5(WingedEdge x) { }

	}

	[Token(Token = "0x40002BE")]
	private static readonly Int32[] k_BridgeIndexesTri; //Field offset: 0x0

	[Address(RVA = "0x1854E84", Offset = "0x1854E84", Length = "0x94")]
	[Token(Token = "0x60004F0")]
	private static Bevel() { }

	[Address(RVA = "0x1851494", Offset = "0x1851494", Length = "0x2DC8")]
	[Token(Token = "0x60004EC")]
	public static List<Face> BevelEdges(ProBuilderMesh mesh, IList<Edge> edges, float amount) { }

	[Address(RVA = "0x1854674", Offset = "0x1854674", Length = "0x620")]
	[Token(Token = "0x60004ED")]
	private static List<FaceRebuildData> GetBridgeFaces(IList<Vertex> vertices, WingedEdge left, WingedEdge right, Dictionary<Int32, List`1<SimpleTuple`2<FaceRebuildData, List`1<Int32>>>> holes) { }

	[Address(RVA = "0x1854D9C", Offset = "0x1854D9C", Length = "0xE8")]
	[Token(Token = "0x60004EF")]
	private static Edge GetLeadingEdge(WingedEdge wing, int common) { }

	[Address(RVA = "0x185426C", Offset = "0x185426C", Length = "0x408")]
	[Token(Token = "0x60004EE")]
	private static void SlideEdge(IList<Vertex> vertices, WingedEdge we, float amount) { }

}

