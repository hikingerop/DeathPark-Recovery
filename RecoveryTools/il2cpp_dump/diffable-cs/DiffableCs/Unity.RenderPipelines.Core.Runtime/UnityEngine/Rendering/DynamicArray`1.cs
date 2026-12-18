namespace UnityEngine.Rendering;

[DebuggerDisplay("Size = {size} Capacity = {capacity}")]
[DefaultMember("Item")]
[Token(Token = "0x200003C")]
public class DynamicArray
{
	[Token(Token = "0x200003D")]
	internal struct Iterator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C7")]
		private readonly DynamicArray<T> owner; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C8")]
		private int index; //Field offset: 0x0

		[Token(Token = "0x1700002F")]
		public T Current
		{
			[Address(RVA = "0x1001FF8", Offset = "0x1001FF8", Length = "0x4C")]
			[Token(Token = "0x600043F")]
			 get { } //Length: 76
		}

		[Address(RVA = "0x1001FE8", Offset = "0x1001FE8", Length = "0x10")]
		[Token(Token = "0x600043E")]
		public Iterator(DynamicArray<T> setOwner) { }

		[Address(RVA = "0x1001FF8", Offset = "0x1001FF8", Length = "0x4C")]
		[Token(Token = "0x600043F")]
		public T get_Current() { }

		[Address(RVA = "0x1002044", Offset = "0x1002044", Length = "0x4C")]
		[Token(Token = "0x6000440")]
		public bool MoveNext() { }

		[Address(RVA = "0x1002090", Offset = "0x1002090", Length = "0xC")]
		[Token(Token = "0x6000441")]
		public void Reset() { }

	}

	[Token(Token = "0x200003E")]
	internal struct RangeEnumerable
	{
		[Token(Token = "0x200003F")]
		internal struct RangeIterator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000CA")]
			private readonly DynamicArray<T> owner; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000CB")]
			private int index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000CC")]
			private int first; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000CD")]
			private int last; //Field offset: 0x0

			[Token(Token = "0x17000030")]
			public T Current
			{
				[Address(RVA = "0x103D5CC", Offset = "0x103D5CC", Length = "0x4C")]
				[Token(Token = "0x6000444")]
				 get { } //Length: 76
			}

			[Address(RVA = "0x103D5B4", Offset = "0x103D5B4", Length = "0x18")]
			[Token(Token = "0x6000443")]
			public RangeIterator(DynamicArray<T> setOwner, int first, int numItems) { }

			[Address(RVA = "0x103D5CC", Offset = "0x103D5CC", Length = "0x4C")]
			[Token(Token = "0x6000444")]
			public T get_Current() { }

			[Address(RVA = "0x103D618", Offset = "0x103D618", Length = "0x20")]
			[Token(Token = "0x6000445")]
			public bool MoveNext() { }

			[Address(RVA = "0x103D638", Offset = "0x103D638", Length = "0x10")]
			[Token(Token = "0x6000446")]
			public void Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C9")]
		public RangeIterator<T> iterator; //Field offset: 0x0

		[Address(RVA = "0x103D5A0", Offset = "0x103D5A0", Length = "0x14")]
		[Token(Token = "0x6000442")]
		public RangeIterator<T> GetEnumerator() { }

	}

	[Token(Token = "0x2000040")]
	internal sealed class SortComparer : MulticastDelegate
	{

		[Address(RVA = "0x104F7D0", Offset = "0x104F7D0", Length = "0x108")]
		[Token(Token = "0x6000447")]
		public SortComparer(object object, IntPtr method) { }

		[Address(RVA = "0x104F8EC", Offset = "0x104F8EC", Length = "0xC4")]
		[Token(Token = "0x6000449")]
		public override IAsyncResult BeginInvoke(T x, T y, AsyncCallback callback, object object) { }

		[Address(RVA = "0x104F9B0", Offset = "0x104F9B0", Length = "0x28")]
		[Token(Token = "0x600044A")]
		public override int EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x104F8D8", Offset = "0x104F8D8", Length = "0x14")]
		[Token(Token = "0x6000448")]
		public override int Invoke(T x, T y) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C5")]
	protected T[] m_Array; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C6")]
	private int <size>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700002D")]
	public int capacity
	{
		[Address(RVA = "0xFC9FB0", Offset = "0xFC9FB0", Length = "0x18")]
		[Token(Token = "0x6000423")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700002E")]
	public T Item
	{
		[Address(RVA = "0xFCAF08", Offset = "0xFCAF08", Length = "0x40")]
		[Token(Token = "0x6000437")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700002C")]
	public int size
	{
		[Address(RVA = "0xFC9FA0", Offset = "0xFC9FA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000421")]
		 get { } //Length: 8
		[Address(RVA = "0xFC9FA8", Offset = "0xFC9FA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000422")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xFC9FC8", Offset = "0xFC9FC8", Length = "0x50")]
	[Token(Token = "0x6000424")]
	public DynamicArray`1() { }

	[Address(RVA = "0xFCA018", Offset = "0xFCA018", Length = "0x54")]
	[Token(Token = "0x6000425")]
	public DynamicArray`1(int size) { }

	[Address(RVA = "0xFCA06C", Offset = "0xFCA06C", Length = "0x68")]
	[Token(Token = "0x6000426")]
	public DynamicArray`1(int capacity, bool resize) { }

	[Address(RVA = "0xFCA0D4", Offset = "0xFCA0D4", Length = "0x70")]
	[Token(Token = "0x6000427")]
	public DynamicArray`1(DynamicArray<T> deepCopy) { }

	[Address(RVA = "0xFCA230", Offset = "0xFCA230", Length = "0x1F8")]
	[Token(Token = "0x600042A")]
	public int Add(in T value) { }

	[Address(RVA = "0xFCA428", Offset = "0xFCA428", Length = "0xF8")]
	[Token(Token = "0x600042B")]
	public void AddRange(DynamicArray<T> array) { }

	[Address(RVA = "0xFCB11C", Offset = "0xFCB11C", Length = "0x4")]
	[Token(Token = "0x600043D")]
	protected private void BumpVersion() { }

	[Address(RVA = "0xFCA144", Offset = "0xFCA144", Length = "0x8")]
	[Token(Token = "0x6000428")]
	public void Clear() { }

	[Address(RVA = "0xFCA14C", Offset = "0xFCA14C", Length = "0xE4")]
	[Token(Token = "0x6000429")]
	public bool Contains(T item) { }

	[Address(RVA = "0xFCA7EC", Offset = "0xFCA7EC", Length = "0x140")]
	[Token(Token = "0x6000430")]
	public int FindIndex(int startIndex, int count, Predicate<T> match) { }

	[Address(RVA = "0xFC9FB0", Offset = "0xFC9FB0", Length = "0x18")]
	[Token(Token = "0x6000423")]
	public int get_capacity() { }

	[Address(RVA = "0xFCAF08", Offset = "0xFCAF08", Length = "0x40")]
	[Token(Token = "0x6000437")]
	public T get_Item(int index) { }

	[Address(RVA = "0xFC9FA0", Offset = "0xFC9FA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000421")]
	public int get_size() { }

	[Address(RVA = "0xFCB094", Offset = "0xFCB094", Length = "0x34")]
	[Token(Token = "0x600043B")]
	public Iterator<T> GetEnumerator() { }

	[Address(RVA = "0xFCA92C", Offset = "0xFCA92C", Length = "0x1F4")]
	[Token(Token = "0x6000431")]
	public int IndexOf(T item, int index, int count) { }

	[Address(RVA = "0xFCAB20", Offset = "0xFCAB20", Length = "0x1D8")]
	[Token(Token = "0x6000432")]
	public int IndexOf(T item, int index) { }

	[Address(RVA = "0xFCACF8", Offset = "0xFCACF8", Length = "0xE0")]
	[Token(Token = "0x6000433")]
	public int IndexOf(T item) { }

	[Address(RVA = "0xFCA520", Offset = "0xFCA520", Length = "0x138")]
	[Token(Token = "0x600042C")]
	public void Insert(int index, T item) { }

	[Address(RVA = "0xFCAF48", Offset = "0xFCAF48", Length = "0x14")]
	[Obsolete("This is deprecated because it returns an incorrect value. It may returns an array with elements beyond the size. Please use Span/ReadOnly if you want safe raw access to the DynamicArray memory.", False)]
	[Token(Token = "0x6000438")]
	public static T[] op_Implicit(DynamicArray<T> array) { }

	[Address(RVA = "0xFCAF5C", Offset = "0xFCAF5C", Length = "0xB8")]
	[Token(Token = "0x6000439")]
	public static ReadOnlySpan<T> op_Implicit(DynamicArray<T> array) { }

	[Address(RVA = "0xFCB014", Offset = "0xFCB014", Length = "0x80")]
	[Token(Token = "0x600043A")]
	public static Span<T> op_Implicit(DynamicArray<T> array) { }

	[Address(RVA = "0xFCA658", Offset = "0xFCA658", Length = "0xFC")]
	[Token(Token = "0x600042D")]
	public bool Remove(T item) { }

	[Address(RVA = "0xFCA754", Offset = "0xFCA754", Length = "0x4C")]
	[Token(Token = "0x600042E")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0xFCA7A0", Offset = "0xFCA7A0", Length = "0x4C")]
	[Token(Token = "0x600042F")]
	public void RemoveRange(int index, int count) { }

	[Address(RVA = "0xFCAE70", Offset = "0xFCAE70", Length = "0x98")]
	[Token(Token = "0x6000436")]
	public void Reserve(int newCapacity, bool keepContent = false) { }

	[Address(RVA = "0xFCADD8", Offset = "0xFCADD8", Length = "0x30")]
	[Token(Token = "0x6000434")]
	public void Resize(int newSize, bool keepContent = false) { }

	[Address(RVA = "0xFCAE08", Offset = "0xFCAE08", Length = "0x68")]
	[Token(Token = "0x6000435")]
	public void ResizeAndClear(int newSize) { }

	[Address(RVA = "0xFC9FA8", Offset = "0xFC9FA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000422")]
	protected void set_size(int value) { }

	[Address(RVA = "0xFCB0C8", Offset = "0xFCB0C8", Length = "0x54")]
	[Token(Token = "0x600043C")]
	public RangeEnumerable<T> SubRange(int first, int numItems) { }

}

