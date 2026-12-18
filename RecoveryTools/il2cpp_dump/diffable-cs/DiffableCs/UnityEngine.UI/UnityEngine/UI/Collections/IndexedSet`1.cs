namespace UnityEngine.UI.Collections;

[DefaultMember("Item")]
[Token(Token = "0x2000089")]
internal class IndexedSet : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000274")]
	private readonly List<T> m_List; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000275")]
	private Dictionary<T, Int32> m_Dictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000276")]
	private int m_EnabledObjectCount; //Field offset: 0x0

	[Token(Token = "0x17000159")]
	public int Capacity
	{
		[Address(RVA = "0xFFDB50", Offset = "0xFFDB50", Length = "0x18")]
		[Token(Token = "0x6000554")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000158")]
	public override int Count
	{
		[Address(RVA = "0xFFDB48", Offset = "0xFFDB48", Length = "0x8")]
		[Token(Token = "0x6000553")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015A")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xFFDB68", Offset = "0xFFDB68", Length = "0x8")]
		[Token(Token = "0x6000555")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015B")]
	public override T Item
	{
		[Address(RVA = "0xFFE120", Offset = "0xFFE120", Length = "0xF0")]
		[Token(Token = "0x600055A")]
		 get { } //Length: 240
		[Address(RVA = "0xFFE210", Offset = "0xFFE210", Length = "0x1CC")]
		[Token(Token = "0x600055B")]
		 set { } //Length: 460
	}

	[Address(RVA = "0xFFE6CC", Offset = "0xFFE6CC", Length = "0xA0")]
	[Token(Token = "0x600055E")]
	public IndexedSet`1() { }

	[Address(RVA = "0xFFD1B0", Offset = "0xFFD1B0", Length = "0xE0")]
	[Token(Token = "0x6000548")]
	public override void Add(T item) { }

	[Address(RVA = "0xFFD290", Offset = "0xFFD290", Length = "0x1C4")]
	[Token(Token = "0x6000549")]
	public void Add(T item, bool isActive) { }

	[Address(RVA = "0xFFD454", Offset = "0xFFD454", Length = "0x1E8")]
	[Token(Token = "0x600054A")]
	public bool AddUnique(T item, bool isActive = true) { }

	[Address(RVA = "0xFFD9C8", Offset = "0xFFD9C8", Length = "0x98")]
	[Token(Token = "0x6000550")]
	public override void Clear() { }

	[Address(RVA = "0xFFDA60", Offset = "0xFFDA60", Length = "0xC8")]
	[Token(Token = "0x6000551")]
	public override bool Contains(T item) { }

	[Address(RVA = "0xFFDB28", Offset = "0xFFDB28", Length = "0x20")]
	[Token(Token = "0x6000552")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0xFFD758", Offset = "0xFFD758", Length = "0x124")]
	[Token(Token = "0x600054C")]
	public bool DisableItem(T item) { }

	[Address(RVA = "0xFFD63C", Offset = "0xFFD63C", Length = "0x11C")]
	[Token(Token = "0x600054B")]
	public bool EnableItem(T item) { }

	[Address(RVA = "0xFFDB50", Offset = "0xFFDB50", Length = "0x18")]
	[Token(Token = "0x6000554")]
	public int get_Capacity() { }

	[Address(RVA = "0xFFDB48", Offset = "0xFFDB48", Length = "0x8")]
	[Token(Token = "0x6000553")]
	public override int get_Count() { }

	[Address(RVA = "0xFFDB68", Offset = "0xFFDB68", Length = "0x8")]
	[Token(Token = "0x6000555")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xFFE120", Offset = "0xFFE120", Length = "0xF0")]
	[Token(Token = "0x600055A")]
	public override T get_Item(int index) { }

	[Address(RVA = "0xFFD980", Offset = "0xFFD980", Length = "0x34")]
	[Token(Token = "0x600054E")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFFDB70", Offset = "0xFFDB70", Length = "0xDC")]
	[Token(Token = "0x6000556")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0xFFDC4C", Offset = "0xFFDC4C", Length = "0x48")]
	[Token(Token = "0x6000557")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0xFFD87C", Offset = "0xFFD87C", Length = "0x104")]
	[Token(Token = "0x600054D")]
	public override bool Remove(T item) { }

	[Address(RVA = "0xFFE3DC", Offset = "0xFFE3DC", Length = "0x1B8")]
	[Token(Token = "0x600055C")]
	public void RemoveAll(Predicate<T> match) { }

	[Address(RVA = "0xFFDC94", Offset = "0xFFDC94", Length = "0x1C4")]
	[Token(Token = "0x6000558")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0xFFE210", Offset = "0xFFE210", Length = "0x1CC")]
	[Token(Token = "0x600055B")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0xFFE594", Offset = "0xFFE594", Length = "0x138")]
	[Token(Token = "0x600055D")]
	public void Sort(Comparison<T> sortLayoutFunction) { }

	[Address(RVA = "0xFFDE58", Offset = "0xFFDE58", Length = "0x2C8")]
	[Token(Token = "0x6000559")]
	private void Swap(int index1, int index2) { }

	[Address(RVA = "0xFFD9B4", Offset = "0xFFD9B4", Length = "0x14")]
	[Token(Token = "0x600054F")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

