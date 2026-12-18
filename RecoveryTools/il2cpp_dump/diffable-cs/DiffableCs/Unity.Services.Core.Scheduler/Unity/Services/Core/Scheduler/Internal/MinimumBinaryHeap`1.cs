namespace Unity.Services.Core.Scheduler.Internal;

[Token(Token = "0x2000004")]
internal class MinimumBinaryHeap : MinimumBinaryHeap
{
	[CompilerGenerated]
	[Token(Token = "0x2000005")]
	private struct <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		public int smallest; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000E")]
		public int currentIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000F")]
		public MinimumBinaryHeap<T> <>4__this; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000008")]
	private readonly object m_Lock; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000009")]
	private readonly IComparer<T> m_Comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000A")]
	private readonly int m_MinimumCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000B")]
	private T[] m_HeapArray; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000C")]
	private int <Count>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000001")]
	public private int Count
	{
		[Address(RVA = "0x101BCB8", Offset = "0x101BCB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000007")]
		 get { } //Length: 8
		[Address(RVA = "0x101BCC0", Offset = "0x101BCC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000008")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public T Min
	{
		[Address(RVA = "0x101BCC8", Offset = "0x101BCC8", Length = "0x3C")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x101BD04", Offset = "0x101BD04", Length = "0x20")]
	[Token(Token = "0x600000A")]
	public MinimumBinaryHeap`1(IComparer<T> comparer, int minimumCapacity = 10) { }

	[Address(RVA = "0x101BD24", Offset = "0x101BD24", Length = "0x658")]
	[Token(Token = "0x600000B")]
	internal MinimumBinaryHeap`1(ICollection<T> collection, IComparer<T> comparer, int minimumCapacity = 10) { }

	[Address(RVA = "0x101D4CC", Offset = "0x101D4CC", Length = "0x1EC")]
	[CompilerGenerated]
	[Token(Token = "0x6000018")]
	private void <MinHeapify>g__UpdateSmallestIfCandidateIsSmaller|21_1(int candidate, ref <>c__DisplayClass21_0<T> unnamed_param_1) { }

	[Address(RVA = "0x101D464", Offset = "0x101D464", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x6000017")]
	private void <MinHeapify>g__UpdateSmallestIndex|21_0(ref <>c__DisplayClass21_0<T> unnamed_param_0) { }

	[Address(RVA = "0x101D148", Offset = "0x101D148", Length = "0xF0")]
	[Token(Token = "0x6000011")]
	private void DecreaseHeapCapacityWhenSpare() { }

	[Address(RVA = "0x101CD40", Offset = "0x101CD40", Length = "0x408")]
	[Token(Token = "0x6000010")]
	public T ExtractMin() { }

	[Address(RVA = "0x101BCB8", Offset = "0x101BCB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000007")]
	public int get_Count() { }

	[Address(RVA = "0x101BCC8", Offset = "0x101BCC8", Length = "0x3C")]
	[Token(Token = "0x6000009")]
	public T get_Min() { }

	[Address(RVA = "0x101D44C", Offset = "0x101D44C", Length = "0xC")]
	[Token(Token = "0x6000015")]
	private static int GetLeftChildIndex(int index) { }

	[Address(RVA = "0x101D438", Offset = "0x101D438", Length = "0x14")]
	[Token(Token = "0x6000014")]
	private static int GetParentIndex(int index) { }

	[Address(RVA = "0x101D458", Offset = "0x101D458", Length = "0xC")]
	[Token(Token = "0x6000016")]
	private static int GetRightChildIndex(int index) { }

	[Address(RVA = "0x101C818", Offset = "0x101C818", Length = "0xE0")]
	[Token(Token = "0x600000D")]
	private void IncreaseHeapCapacityWhenFull() { }

	[Address(RVA = "0x101CB64", Offset = "0x101CB64", Length = "0x1DC")]
	[Token(Token = "0x600000F")]
	private int IndexOf(T item) { }

	[Address(RVA = "0x101C37C", Offset = "0x101C37C", Length = "0x49C")]
	[Token(Token = "0x600000C")]
	public void Insert(T item) { }

	[Address(RVA = "0x101D238", Offset = "0x101D238", Length = "0xBC")]
	[Token(Token = "0x6000012")]
	private void MinHeapify() { }

	[Address(RVA = "0x101C8F8", Offset = "0x101C8F8", Length = "0x26C")]
	[Token(Token = "0x600000E")]
	public void Remove(T item) { }

	[Address(RVA = "0x101BCC0", Offset = "0x101BCC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000008")]
	private void set_Count(int value) { }

	[Address(RVA = "0x101D2F4", Offset = "0x101D2F4", Length = "0x144")]
	[Token(Token = "0x6000013")]
	private static void Swap(ref T lhs, ref T rhs) { }

}

