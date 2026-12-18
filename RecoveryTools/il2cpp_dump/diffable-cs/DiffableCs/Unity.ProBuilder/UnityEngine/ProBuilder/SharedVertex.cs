namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
[Token(Token = "0x200006F")]
public sealed class SharedVertex : ICollection<Int32>, IEnumerable<Int32>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <>c
	{
		[Token(Token = "0x400023D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400023E")]
		public static Func<KeyValuePair`2<Int32, Int32>, Boolean> <>9__26_0; //Field offset: 0x8

		[Address(RVA = "0x182F424", Offset = "0x182F424", Length = "0x5C")]
		[Token(Token = "0x600037A")]
		private static <>c() { }

		[Address(RVA = "0x182F480", Offset = "0x182F480", Length = "0x8")]
		[Token(Token = "0x600037B")]
		public <>c() { }

		[Address(RVA = "0x182F488", Offset = "0x182F488", Length = "0xC8")]
		[Token(Token = "0x600037C")]
		internal bool <SortedRemoveAndShift>b__26_0(KeyValuePair<Int32, Int32> x) { }

	}

	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("array")]
	[FormerlySerializedAs("m_Vertexes")]
	[SerializeField]
	[Token(Token = "0x400023C")]
	private Int32[] m_Vertices; //Field offset: 0x10

	[Token(Token = "0x1700008D")]
	internal Int32[] arrayInternal
	{
		[Address(RVA = "0x182DB04", Offset = "0x182DB04", Length = "0x8")]
		[Token(Token = "0x6000363")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	public override int Count
	{
		[Address(RVA = "0x182DBD8", Offset = "0x182DBD8", Length = "0x18")]
		[Token(Token = "0x6000370")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000090")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x182DEF8", Offset = "0x182DEF8", Length = "0x18")]
		[Token(Token = "0x6000371")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700008E")]
	public int Item
	{
		[Address(RVA = "0x1822204", Offset = "0x1822204", Length = "0x30")]
		[Token(Token = "0x6000366")]
		 get { } //Length: 48
		[Address(RVA = "0x182DBF0", Offset = "0x182DBF0", Length = "0x30")]
		[Token(Token = "0x6000367")]
		 set { } //Length: 48
	}

	[Address(RVA = "0x182CDB4", Offset = "0x182CDB4", Length = "0xAC")]
	[Token(Token = "0x6000364")]
	public SharedVertex(IEnumerable<Int32> indexes) { }

	[Address(RVA = "0x182DB0C", Offset = "0x182DB0C", Length = "0xCC")]
	[Token(Token = "0x6000365")]
	public SharedVertex(SharedVertex sharedVertex) { }

	[Address(RVA = "0x182DD2C", Offset = "0x182DD2C", Length = "0x64")]
	[Token(Token = "0x600036B")]
	public override void Add(int item) { }

	[Address(RVA = "0x182DD90", Offset = "0x182DD90", Length = "0x50")]
	[Token(Token = "0x600036C")]
	public override void Clear() { }

	[Address(RVA = "0x182DDE0", Offset = "0x182DDE0", Length = "0x68")]
	[Token(Token = "0x600036D")]
	public override bool Contains(int item) { }

	[Address(RVA = "0x182DE48", Offset = "0x182DE48", Length = "0x18")]
	[Token(Token = "0x600036E")]
	public override void CopyTo(Int32[] array, int arrayIndex) { }

	[Address(RVA = "0x182DB04", Offset = "0x182DB04", Length = "0x8")]
	[Token(Token = "0x6000363")]
	internal Int32[] get_arrayInternal() { }

	[Address(RVA = "0x182DBD8", Offset = "0x182DBD8", Length = "0x18")]
	[Token(Token = "0x6000370")]
	public override int get_Count() { }

	[Address(RVA = "0x182DEF8", Offset = "0x182DEF8", Length = "0x18")]
	[Token(Token = "0x6000371")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1822204", Offset = "0x1822204", Length = "0x30")]
	[Token(Token = "0x6000366")]
	public int get_Item(int i) { }

	[Address(RVA = "0x182DC20", Offset = "0x182DC20", Length = "0xA0")]
	[Token(Token = "0x6000368")]
	public override IEnumerator<Int32> GetEnumerator() { }

	[Address(RVA = "0x182DF10", Offset = "0x182DF10", Length = "0x3E8")]
	[Token(Token = "0x6000372")]
	public static void GetSharedVertexLookup(IList<SharedVertex> sharedVertices, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x182CE60", Offset = "0x182CE60", Length = "0x624")]
	[Token(Token = "0x6000376")]
	public static SharedVertex[] GetSharedVerticesWithPositions(IList<Vector3> positions) { }

	[Address(RVA = "0x182DE60", Offset = "0x182DE60", Length = "0x98")]
	[Token(Token = "0x600036F")]
	public override bool Remove(int item) { }

	[Address(RVA = "0x182ECCC", Offset = "0x182ECCC", Length = "0xA8")]
	[Token(Token = "0x6000377")]
	internal static SharedVertex[] RemoveAndShift(Dictionary<Int32, Int32> lookup, IEnumerable<Int32> remove) { }

	[Address(RVA = "0x182DBF0", Offset = "0x182DBF0", Length = "0x30")]
	[Token(Token = "0x6000367")]
	public void set_Item(int i, int value) { }

	[Address(RVA = "0x182F120", Offset = "0x182F120", Length = "0x304")]
	[Token(Token = "0x6000379")]
	internal static void SetCoincident(ref Dictionary<Int32, Int32>& lookup, IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x182E2F8", Offset = "0x182E2F8", Length = "0x40")]
	[Token(Token = "0x6000373")]
	internal void ShiftIndexes(int offset) { }

	[Address(RVA = "0x182ED74", Offset = "0x182ED74", Length = "0x3AC")]
	[Token(Token = "0x6000378")]
	internal static SharedVertex[] SortedRemoveAndShift(Dictionary<Int32, Int32> lookup, List<Int32> remove) { }

	[Address(RVA = "0x182DD28", Offset = "0x182DD28", Length = "0x4")]
	[Token(Token = "0x600036A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x182E338", Offset = "0x182E338", Length = "0x840")]
	[Token(Token = "0x6000374")]
	internal static SharedVertex[] ToSharedVertices(IEnumerable<KeyValuePair`2<Int32, Int32>> lookup) { }

	[Address(RVA = "0x182EB78", Offset = "0x182EB78", Length = "0x154")]
	[Token(Token = "0x6000375")]
	private static SharedVertex[] ToSharedVertices(List<List`1<Int32>> list) { }

	[Address(RVA = "0x182DCC0", Offset = "0x182DCC0", Length = "0x68")]
	[Token(Token = "0x6000369")]
	public virtual string ToString() { }

}

