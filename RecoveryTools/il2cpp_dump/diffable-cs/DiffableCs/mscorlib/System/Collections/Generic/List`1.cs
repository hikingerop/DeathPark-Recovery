namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[DefaultMember("Item")]
[Token(Token = "0x20005D2")]
public class List : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[Token(Token = "0x20005D3")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DC")]
		private List<T> _list; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DD")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DE")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DF")]
		private T _current; //Field offset: 0x0

		[Token(Token = "0x17000713")]
		public override T Current
		{
			[Address(RVA = "0xFD9508", Offset = "0xFD9508", Length = "0x8C")]
			[Token(Token = "0x6002C00")]
			 get { } //Length: 140
		}

		[Token(Token = "0x17000714")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD9594", Offset = "0xFD9594", Length = "0x214")]
			[Token(Token = "0x6002C01")]
			private get { } //Length: 532
		}

		[Address(RVA = "0xFD8F74", Offset = "0xFD8F74", Length = "0x154")]
		[Token(Token = "0x6002BFC")]
		internal Enumerator(List<T> list) { }

		[Address(RVA = "0xFD90C8", Offset = "0xFD90C8", Length = "0x4")]
		[Token(Token = "0x6002BFD")]
		public override void Dispose() { }

		[Address(RVA = "0xFD9508", Offset = "0xFD9508", Length = "0x8C")]
		[Token(Token = "0x6002C00")]
		public override T get_Current() { }

		[Address(RVA = "0xFD90CC", Offset = "0xFD90CC", Length = "0x2B4")]
		[Token(Token = "0x6002BFE")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD9380", Offset = "0xFD9380", Length = "0x188")]
		[Token(Token = "0x6002BFF")]
		private bool MoveNextRare() { }

		[Address(RVA = "0xFD9594", Offset = "0xFD9594", Length = "0x214")]
		[Token(Token = "0x6002C01")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFD97A8", Offset = "0xFD97A8", Length = "0x148")]
		[Token(Token = "0x6002C02")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x40017DB")]
	private static readonly T[] s_emptyArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017D7")]
	private T[] _items; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017D8")]
	private int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017D9")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017DA")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x1700070A")]
	public int Capacity
	{
		[Address(RVA = "0x1012028", Offset = "0x1012028", Length = "0x18")]
		[Token(Token = "0x6002BC0")]
		 get { } //Length: 24
		[Address(RVA = "0x1012040", Offset = "0x1012040", Length = "0xF4")]
		[Token(Token = "0x6002BC1")]
		 set { } //Length: 244
	}

	[Token(Token = "0x1700070B")]
	public override int Count
	{
		[Address(RVA = "0x1012134", Offset = "0x1012134", Length = "0x8")]
		[Token(Token = "0x6002BC2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000711")]
	public override T Item
	{
		[Address(RVA = "0x10121CC", Offset = "0x10121CC", Length = "0x88")]
		[Token(Token = "0x6002BC8")]
		 get { } //Length: 136
		[Address(RVA = "0x1012254", Offset = "0x1012254", Length = "0xE8")]
		[Token(Token = "0x6002BC9")]
		 set { } //Length: 232
	}

	[Token(Token = "0x1700070D")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x1012144", Offset = "0x1012144", Length = "0x8")]
		[Token(Token = "0x6002BC4")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700070F")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1012154", Offset = "0x1012154", Length = "0x8")]
		[Token(Token = "0x6002BC6")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000710")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x101215C", Offset = "0x101215C", Length = "0x70")]
		[Token(Token = "0x6002BC7")]
		private get { } //Length: 112
	}

	[Token(Token = "0x1700070C")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x101213C", Offset = "0x101213C", Length = "0x8")]
		[Token(Token = "0x6002BC3")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700070E")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x101214C", Offset = "0x101214C", Length = "0x8")]
		[Token(Token = "0x6002BC5")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000712")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x101246C", Offset = "0x101246C", Length = "0x8C")]
		[Token(Token = "0x6002BCB")]
		private get { } //Length: 140
		[Address(RVA = "0x10124F8", Offset = "0x10124F8", Length = "0x208")]
		[Token(Token = "0x6002BCC")]
		private set { } //Length: 520
	}

	[Address(RVA = "0x101579C", Offset = "0x101579C", Length = "0xC0")]
	[Token(Token = "0x6002BFB")]
	private static List`1() { }

	[Address(RVA = "0x1011DBC", Offset = "0x1011DBC", Length = "0x26C")]
	[Token(Token = "0x6002BBF")]
	public List`1(IEnumerable<T> collection) { }

	[Address(RVA = "0x1011C90", Offset = "0x1011C90", Length = "0x74")]
	[Token(Token = "0x6002BBD")]
	public List`1() { }

	[Address(RVA = "0x1011D04", Offset = "0x1011D04", Length = "0xB8")]
	[Token(Token = "0x6002BBE")]
	public List`1(int capacity) { }

	[Address(RVA = "0x1012700", Offset = "0x1012700", Length = "0x1AC")]
	[Token(Token = "0x6002BCD")]
	public override void Add(T item) { }

	[Address(RVA = "0x1015304", Offset = "0x1015304", Length = "0x498")]
	[Token(Token = "0x6002BFA")]
	private void AddEnumerable(IEnumerable<T> enumerable) { }

	[Address(RVA = "0x1012B8C", Offset = "0x1012B8C", Length = "0x1C")]
	[Token(Token = "0x6002BD0")]
	public void AddRange(IEnumerable<T> collection) { }

	[Address(RVA = "0x10128AC", Offset = "0x10128AC", Length = "0xD8")]
	[Token(Token = "0x6002BCE")]
	private void AddWithResize(T item) { }

	[Address(RVA = "0x1012BA8", Offset = "0x1012BA8", Length = "0x64")]
	[Token(Token = "0x6002BD1")]
	public ReadOnlyCollection<T> AsReadOnly() { }

	[Address(RVA = "0x1012E58", Offset = "0x1012E58", Length = "0xF8")]
	[Token(Token = "0x6002BD4")]
	public int BinarySearch(T item, IComparer<T> comparer) { }

	[Address(RVA = "0x1012D64", Offset = "0x1012D64", Length = "0xF4")]
	[Token(Token = "0x6002BD3")]
	public int BinarySearch(T item) { }

	[Address(RVA = "0x1012C0C", Offset = "0x1012C0C", Length = "0x158")]
	[Token(Token = "0x6002BD2")]
	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

	[Address(RVA = "0x1012F50", Offset = "0x1012F50", Length = "0x58")]
	[Token(Token = "0x6002BD5")]
	public override void Clear() { }

	[Address(RVA = "0x1012FA8", Offset = "0x1012FA8", Length = "0xF4")]
	[Token(Token = "0x6002BD6")]
	public override bool Contains(T item) { }

	[Address(RVA = "0xEECADC", Offset = "0xEECADC", Length = "0x230")]
	[Token(Token = "0x6002BD8")]
	public List<TOutput> ConvertAll(Converter<T, TOutput> converter) { }

	[Address(RVA = "0x10132DC", Offset = "0x10132DC", Length = "0x20")]
	[Token(Token = "0x6002BDB")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0x10131E0", Offset = "0x10131E0", Length = "0x20")]
	[Token(Token = "0x6002BD9")]
	public void CopyTo(T[] array) { }

	[Address(RVA = "0x10132FC", Offset = "0x10132FC", Length = "0x54")]
	[Token(Token = "0x6002BDC")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x1013350", Offset = "0x1013350", Length = "0x3C")]
	[Token(Token = "0x6002BDD")]
	public bool Exists(Predicate<T> match) { }

	[Address(RVA = "0x101338C", Offset = "0x101338C", Length = "0x1B0")]
	[Token(Token = "0x6002BDE")]
	public T Find(Predicate<T> match) { }

	[Address(RVA = "0x101353C", Offset = "0x101353C", Length = "0x1DC")]
	[Token(Token = "0x6002BDF")]
	public List<T> FindAll(Predicate<T> match) { }

	[Address(RVA = "0x1013754", Offset = "0x1013754", Length = "0x188")]
	[Token(Token = "0x6002BE2")]
	public int FindIndex(int startIndex, int count, Predicate<T> match) { }

	[Address(RVA = "0x1013734", Offset = "0x1013734", Length = "0x20")]
	[Token(Token = "0x6002BE1")]
	public int FindIndex(int startIndex, Predicate<T> match) { }

	[Address(RVA = "0x1013718", Offset = "0x1013718", Length = "0x1C")]
	[Token(Token = "0x6002BE0")]
	public int FindIndex(Predicate<T> match) { }

	[Address(RVA = "0x10138DC", Offset = "0x10138DC", Length = "0x164")]
	[Token(Token = "0x6002BE3")]
	public void ForEach(Action<T> action) { }

	[Address(RVA = "0x1012028", Offset = "0x1012028", Length = "0x18")]
	[Token(Token = "0x6002BC0")]
	public int get_Capacity() { }

	[Address(RVA = "0x1012134", Offset = "0x1012134", Length = "0x8")]
	[Token(Token = "0x6002BC2")]
	public override int get_Count() { }

	[Address(RVA = "0x10121CC", Offset = "0x10121CC", Length = "0x88")]
	[Token(Token = "0x6002BC8")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x1013A40", Offset = "0x1013A40", Length = "0xAC")]
	[Token(Token = "0x6002BE4")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x1013C44", Offset = "0x1013C44", Length = "0xD4")]
	[Token(Token = "0x6002BE7")]
	public List<T> GetRange(int index, int count) { }

	[Address(RVA = "0x1013D18", Offset = "0x1013D18", Length = "0xF4")]
	[Token(Token = "0x6002BE8")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0x1013F4C", Offset = "0x1013F4C", Length = "0x14C")]
	[Token(Token = "0x6002BEA")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0x10142A0", Offset = "0x10142A0", Length = "0x608")]
	[Token(Token = "0x6002BEC")]
	public void InsertRange(int index, IEnumerable<T> collection) { }

	[Address(RVA = "0x101233C", Offset = "0x101233C", Length = "0x130")]
	[Token(Token = "0x6002BCA")]
	private static bool IsCompatibleObject(object value) { }

	[Address(RVA = "0x10148A8", Offset = "0x10148A8", Length = "0x110")]
	[Token(Token = "0x6002BED")]
	public override bool Remove(T item) { }

	[Address(RVA = "0x1014AF0", Offset = "0x1014AF0", Length = "0x2F0")]
	[Token(Token = "0x6002BEF")]
	public int RemoveAll(Predicate<T> match) { }

	[Address(RVA = "0x1014DE0", Offset = "0x1014DE0", Length = "0x100")]
	[Token(Token = "0x6002BF0")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1014EE0", Offset = "0x1014EE0", Length = "0xE4")]
	[Token(Token = "0x6002BF1")]
	public void RemoveRange(int index, int count) { }

	[Address(RVA = "0x1014FC4", Offset = "0x1014FC4", Length = "0x18")]
	[Token(Token = "0x6002BF2")]
	public void Reverse() { }

	[Address(RVA = "0x1014FDC", Offset = "0x1014FDC", Length = "0xA0")]
	[Token(Token = "0x6002BF3")]
	public void Reverse(int index, int count) { }

	[Address(RVA = "0x1012040", Offset = "0x1012040", Length = "0xF4")]
	[Token(Token = "0x6002BC1")]
	public void set_Capacity(int value) { }

	[Address(RVA = "0x1012254", Offset = "0x1012254", Length = "0xE8")]
	[Token(Token = "0x6002BC9")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0x101507C", Offset = "0x101507C", Length = "0x1C")]
	[Token(Token = "0x6002BF4")]
	public void Sort() { }

	[Address(RVA = "0x1015098", Offset = "0x1015098", Length = "0x1C")]
	[Token(Token = "0x6002BF5")]
	public void Sort(IComparer<T> comparer) { }

	[Address(RVA = "0x10150B4", Offset = "0x10150B4", Length = "0xA8")]
	[Token(Token = "0x6002BF6")]
	public void Sort(int index, int count, IComparer<T> comparer) { }

	[Address(RVA = "0x101515C", Offset = "0x101515C", Length = "0x98")]
	[Token(Token = "0x6002BF7")]
	public void Sort(Comparison<T> comparison) { }

	[Address(RVA = "0x1012144", Offset = "0x1012144", Length = "0x8")]
	[Token(Token = "0x6002BC4")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x1013AEC", Offset = "0x1013AEC", Length = "0xAC")]
	[Token(Token = "0x6002BE5")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1013200", Offset = "0x1013200", Length = "0xDC")]
	[Token(Token = "0x6002BDA")]
	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x1012154", Offset = "0x1012154", Length = "0x8")]
	[Token(Token = "0x6002BC6")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x101215C", Offset = "0x101215C", Length = "0x70")]
	[Token(Token = "0x6002BC7")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1013B98", Offset = "0x1013B98", Length = "0xAC")]
	[Token(Token = "0x6002BE6")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1012984", Offset = "0x1012984", Length = "0x208")]
	[Token(Token = "0x6002BCF")]
	private override int System.Collections.IList.Add(object item) { }

	[Address(RVA = "0x101309C", Offset = "0x101309C", Length = "0x144")]
	[Token(Token = "0x6002BD7")]
	private override bool System.Collections.IList.Contains(object item) { }

	[Address(RVA = "0x101213C", Offset = "0x101213C", Length = "0x8")]
	[Token(Token = "0x6002BC3")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x101214C", Offset = "0x101214C", Length = "0x8")]
	[Token(Token = "0x6002BC5")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x101246C", Offset = "0x101246C", Length = "0x8C")]
	[Token(Token = "0x6002BCB")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x1013E0C", Offset = "0x1013E0C", Length = "0x140")]
	[Token(Token = "0x6002BE9")]
	private override int System.Collections.IList.IndexOf(object item) { }

	[Address(RVA = "0x1014098", Offset = "0x1014098", Length = "0x208")]
	[Token(Token = "0x6002BEB")]
	private override void System.Collections.IList.Insert(int index, object item) { }

	[Address(RVA = "0x10149B8", Offset = "0x10149B8", Length = "0x138")]
	[Token(Token = "0x6002BEE")]
	private override void System.Collections.IList.Remove(object item) { }

	[Address(RVA = "0x10124F8", Offset = "0x10124F8", Length = "0x208")]
	[Token(Token = "0x6002BCC")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

	[Address(RVA = "0x10151F4", Offset = "0x10151F4", Length = "0xB8")]
	[Token(Token = "0x6002BF8")]
	public T[] ToArray() { }

	[Address(RVA = "0x10152AC", Offset = "0x10152AC", Length = "0x58")]
	[Token(Token = "0x6002BF9")]
	public void TrimExcess() { }

}

