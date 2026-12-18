namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000084")]
public sealed class WingedEdge : IEquatable<WingedEdge>
{
	[CompilerGenerated]
	[Token(Token = "0x2000085")]
	private sealed class <>c
	{
		[Token(Token = "0x400027E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400027F")]
		public static Func<WingedEdge, Edge> <>9__32_1; //Field offset: 0x8
		[Token(Token = "0x4000280")]
		public static Converter<Edge, Int32> <>9__32_2; //Field offset: 0x10

		[Address(RVA = "0x183CB30", Offset = "0x183CB30", Length = "0x5C")]
		[Token(Token = "0x6000463")]
		private static <>c() { }

		[Address(RVA = "0x183CB8C", Offset = "0x183CB8C", Length = "0x8")]
		[Token(Token = "0x6000464")]
		public <>c() { }

		[Address(RVA = "0x183CB94", Offset = "0x183CB94", Length = "0x14")]
		[Token(Token = "0x6000465")]
		internal Edge <SortCommonIndexesByAdjacency>b__32_1(WingedEdge y) { }

		[Address(RVA = "0x183CBA8", Offset = "0x183CBA8", Length = "0x8")]
		[Token(Token = "0x6000466")]
		internal int <SortCommonIndexesByAdjacency>b__32_2(Edge x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000086")]
	private sealed class <>c__DisplayClass32_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000281")]
		public HashSet<Int32> common; //Field offset: 0x10

		[Address(RVA = "0x183C300", Offset = "0x183C300", Length = "0x8")]
		[Token(Token = "0x6000467")]
		public <>c__DisplayClass32_0() { }

		[Address(RVA = "0x183CBB0", Offset = "0x183CBB0", Length = "0x9C")]
		[Token(Token = "0x6000468")]
		internal bool <SortCommonIndexesByAdjacency>b__0(WingedEdge x) { }

	}

	[Token(Token = "0x4000278")]
	private static readonly Dictionary<Edge, WingedEdge> k_OppositeEdgeDictionary; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000279")]
	private EdgeLookup <edge>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400027A")]
	private Face <face>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400027B")]
	private WingedEdge <next>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400027C")]
	private WingedEdge <previous>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400027D")]
	private WingedEdge <opposite>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x170000B9")]
	public private EdgeLookup edge
	{
		[Address(RVA = "0x183B0CC", Offset = "0x183B0CC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600044A")]
		 get { } //Length: 12
		[Address(RVA = "0x183B0D8", Offset = "0x183B0D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BA")]
	public private Face face
	{
		[Address(RVA = "0x183B0E0", Offset = "0x183B0E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044C")]
		 get { } //Length: 8
		[Address(RVA = "0x183B0E8", Offset = "0x183B0E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BB")]
	public private WingedEdge next
	{
		[Address(RVA = "0x183B0F0", Offset = "0x183B0F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044E")]
		 get { } //Length: 8
		[Address(RVA = "0x183B0F8", Offset = "0x183B0F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BD")]
	public private WingedEdge opposite
	{
		[Address(RVA = "0x183B110", Offset = "0x183B110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000452")]
		 get { } //Length: 8
		[Address(RVA = "0x183B118", Offset = "0x183B118", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000453")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BC")]
	public private WingedEdge previous
	{
		[Address(RVA = "0x183B100", Offset = "0x183B100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000450")]
		 get { } //Length: 8
		[Address(RVA = "0x183B108", Offset = "0x183B108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000451")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x183CAA4", Offset = "0x183CAA4", Length = "0x8C")]
	[Token(Token = "0x6000462")]
	private static WingedEdge() { }

	[Address(RVA = "0x183B120", Offset = "0x183B120", Length = "0x8")]
	[Token(Token = "0x6000454")]
	private WingedEdge() { }

	[Address(RVA = "0x183B318", Offset = "0x183B318", Length = "0x34")]
	[Token(Token = "0x6000458")]
	public int Count() { }

	[Address(RVA = "0x183B128", Offset = "0x183B128", Length = "0x8C")]
	[Token(Token = "0x6000455")]
	public override bool Equals(WingedEdge other) { }

	[Address(RVA = "0x183B1B4", Offset = "0x183B1B4", Length = "0xF8")]
	[Token(Token = "0x6000456")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x183B0CC", Offset = "0x183B0CC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600044A")]
	public EdgeLookup get_edge() { }

	[Address(RVA = "0x183B0E0", Offset = "0x183B0E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044C")]
	public Face get_face() { }

	[Address(RVA = "0x183B0F0", Offset = "0x183B0F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044E")]
	public WingedEdge get_next() { }

	[Address(RVA = "0x183B110", Offset = "0x183B110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000452")]
	public WingedEdge get_opposite() { }

	[Address(RVA = "0x183B100", Offset = "0x183B100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000450")]
	public WingedEdge get_previous() { }

	[Address(RVA = "0x183B91C", Offset = "0x183B91C", Length = "0xD0")]
	[Token(Token = "0x600045B")]
	public WingedEdge GetAdjacentEdgeWithCommonIndex(int common) { }

	[Address(RVA = "0x183B2AC", Offset = "0x183B2AC", Length = "0x6C")]
	[Token(Token = "0x6000457")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x183BCC0", Offset = "0x183BCC0", Length = "0x358")]
	[Token(Token = "0x600045E")]
	public static Dictionary<Int32, List`1<WingedEdge>> GetSpokes(List<WingedEdge> wings) { }

	[Address(RVA = "0x183C308", Offset = "0x183C308", Length = "0xF4")]
	[Token(Token = "0x6000460")]
	public static List<WingedEdge> GetWingedEdges(ProBuilderMesh mesh, bool oneWingPerFace = false) { }

	[Address(RVA = "0x183C3FC", Offset = "0x183C3FC", Length = "0x6A8")]
	[Token(Token = "0x6000461")]
	public static List<WingedEdge> GetWingedEdges(ProBuilderMesh mesh, IEnumerable<Face> faces, bool oneWingPerFace = false) { }

	[Address(RVA = "0x183B544", Offset = "0x183B544", Length = "0x3D8")]
	[Token(Token = "0x600045A")]
	internal static Int32[] MakeQuad(WingedEdge left, WingedEdge right) { }

	[Address(RVA = "0x183B0D8", Offset = "0x183B0D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044B")]
	private void set_edge(EdgeLookup value) { }

	[Address(RVA = "0x183B0E8", Offset = "0x183B0E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044D")]
	private void set_face(Face value) { }

	[Address(RVA = "0x183B0F8", Offset = "0x183B0F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044F")]
	private void set_next(WingedEdge value) { }

	[Address(RVA = "0x183B118", Offset = "0x183B118", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000453")]
	private void set_opposite(WingedEdge value) { }

	[Address(RVA = "0x183B108", Offset = "0x183B108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000451")]
	private void set_previous(WingedEdge value) { }

	[Address(RVA = "0x183C018", Offset = "0x183C018", Length = "0x2E8")]
	[Token(Token = "0x600045F")]
	internal static List<Int32> SortCommonIndexesByAdjacency(List<WingedEdge> wings, HashSet<Int32> common) { }

	[Address(RVA = "0x183B9EC", Offset = "0x183B9EC", Length = "0x114")]
	[Token(Token = "0x600045C")]
	public static List<Edge> SortEdgesByAdjacency(Face face) { }

	[Address(RVA = "0x183BB00", Offset = "0x183BB00", Length = "0x1C0")]
	[Token(Token = "0x600045D")]
	public static void SortEdgesByAdjacency(List<Edge> edges) { }

	[Address(RVA = "0x183B34C", Offset = "0x183B34C", Length = "0x1F8")]
	[Token(Token = "0x6000459")]
	public virtual string ToString() { }

}

