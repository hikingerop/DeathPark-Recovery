namespace UnityEngine.Timeline;

[Token(Token = "0x200003C")]
internal class IntervalTree
{
	[Token(Token = "0x200003D")]
	public struct Entry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011B")]
		public long intervalStart; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011C")]
		public long intervalEnd; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011D")]
		public T item; //Field offset: 0x0

	}

	[Token(Token = "0x4000115")]
	private const int kMinNodeSize = 10; //Field offset: 0x0
	[Token(Token = "0x4000116")]
	private const int kInvalidNode = -1; //Field offset: 0x0
	[Token(Token = "0x4000117")]
	private const long kCenterUnknown = 9223372036854775807; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000118")]
	private readonly List<Entry<T>> m_Entries; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000119")]
	private readonly List<IntervalTreeNode> m_Nodes; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400011A")]
	private bool <dirty>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170000A2")]
	public internal bool dirty
	{
		[Address(RVA = "0xFFF2C4", Offset = "0xFFF2C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000245")]
		 get { } //Length: 8
		[Address(RVA = "0xFFF2CC", Offset = "0xFFF2CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000246")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1000C84", Offset = "0x1000C84", Length = "0xB8")]
	[Token(Token = "0x6000250")]
	public IntervalTree`1() { }

	[Address(RVA = "0xFFF2D4", Offset = "0xFFF2D4", Length = "0x350")]
	[Token(Token = "0x6000247")]
	public void Add(T item) { }

	[Address(RVA = "0x1000B88", Offset = "0x1000B88", Length = "0xFC")]
	[Token(Token = "0x600024F")]
	public void Clear() { }

	[Address(RVA = "0xFFF2C4", Offset = "0xFFF2C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000245")]
	public bool get_dirty() { }

	[Address(RVA = "0xFFF624", Offset = "0xFFF624", Length = "0xF0")]
	[Token(Token = "0x6000248")]
	public void IntersectsWith(long value, List<T> results) { }

	[Address(RVA = "0xFFF714", Offset = "0xFFF714", Length = "0x108")]
	[Token(Token = "0x6000249")]
	public void IntersectsWithRange(long start, long end, List<T> results) { }

	[Address(RVA = "0xFFFCE4", Offset = "0xFFFCE4", Length = "0x314")]
	[Token(Token = "0x600024B")]
	private void Query(IntervalTreeNode intervalTreeNode, long value, List<T> results) { }

	[Address(RVA = "0xFFFFF8", Offset = "0xFFFFF8", Length = "0x31C")]
	[Token(Token = "0x600024C")]
	private void QueryRange(IntervalTreeNode intervalTreeNode, long start, long end, List<T> results) { }

	[Address(RVA = "0x1000314", Offset = "0x1000314", Length = "0x104")]
	[Token(Token = "0x600024D")]
	private void Rebuild() { }

	[Address(RVA = "0x1000418", Offset = "0x1000418", Length = "0x770")]
	[Token(Token = "0x600024E")]
	private int Rebuild(int start, int end) { }

	[Address(RVA = "0xFFF2CC", Offset = "0xFFF2CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000246")]
	internal void set_dirty(bool value) { }

	[Address(RVA = "0xFFF81C", Offset = "0xFFF81C", Length = "0x4C8")]
	[Token(Token = "0x600024A")]
	public void UpdateIntervals() { }

}

