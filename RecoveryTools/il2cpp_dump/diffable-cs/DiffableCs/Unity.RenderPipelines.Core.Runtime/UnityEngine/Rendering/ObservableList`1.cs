namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[Token(Token = "0x200005E")]
public class ObservableList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400013A")]
	private IList<T> m_List; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400013B")]
	private ListChangedEventHandler<T> ItemAdded; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400013C")]
	private ListChangedEventHandler<T> ItemRemoved; //Field offset: 0x0

	[Token(Token = "0x14000003")]
	public event ListChangedEventHandler<T> ItemAdded
	{
		[Address(RVA = "0x1028DD4", Offset = "0x1028DD4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60004C0")]
		 add { } //Length: 176
		[Address(RVA = "0x1028E84", Offset = "0x1028E84", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60004C1")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000004")]
	public event ListChangedEventHandler<T> ItemRemoved
	{
		[Address(RVA = "0x1028F34", Offset = "0x1028F34", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60004C2")]
		 add { } //Length: 176
		[Address(RVA = "0x1028FE4", Offset = "0x1028FE4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60004C3")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000041")]
	public override int Count
	{
		[Address(RVA = "0x10294D8", Offset = "0x10294D8", Length = "0x8C")]
		[Token(Token = "0x60004C6")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000042")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1029564", Offset = "0x1029564", Length = "0x8")]
		[Token(Token = "0x60004C7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000040")]
	public override T Item
	{
		[Address(RVA = "0x1029094", Offset = "0x1029094", Length = "0x134")]
		[Token(Token = "0x60004C4")]
		 get { } //Length: 308
		[Address(RVA = "0x10291C8", Offset = "0x10291C8", Length = "0x310")]
		[Token(Token = "0x60004C5")]
		 set { } //Length: 784
	}

	[Address(RVA = "0x102956C", Offset = "0x102956C", Length = "0x14")]
	[Token(Token = "0x60004C8")]
	public ObservableList`1() { }

	[Address(RVA = "0x1029580", Offset = "0x1029580", Length = "0x64")]
	[Token(Token = "0x60004C9")]
	public ObservableList`1(int capacity) { }

	[Address(RVA = "0x10295E4", Offset = "0x10295E4", Length = "0x64")]
	[Token(Token = "0x60004CA")]
	public ObservableList`1(IEnumerable<T> collection) { }

	[Address(RVA = "0x1029A28", Offset = "0x1029A28", Length = "0x2D0")]
	[Token(Token = "0x60004CE")]
	public override void Add(T item) { }

	[Address(RVA = "0x1029CF8", Offset = "0x1029CF8", Length = "0x168")]
	[Token(Token = "0x60004CF")]
	public void Add(T[] items) { }

	[Address(RVA = "0x1028DD4", Offset = "0x1028DD4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60004C0")]
	public void add_ItemAdded(ListChangedEventHandler<T> value) { }

	[Address(RVA = "0x1028F34", Offset = "0x1028F34", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60004C2")]
	public void add_ItemRemoved(ListChangedEventHandler<T> value) { }

	[Address(RVA = "0x102A73C", Offset = "0x102A73C", Length = "0x7C")]
	[Token(Token = "0x60004D4")]
	public override void Clear() { }

	[Address(RVA = "0x1029780", Offset = "0x1029780", Length = "0x158")]
	[Token(Token = "0x60004CC")]
	public override bool Contains(T item) { }

	[Address(RVA = "0x102A7B8", Offset = "0x102A7B8", Length = "0xA8")]
	[Token(Token = "0x60004D5")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0x10294D8", Offset = "0x10294D8", Length = "0x8C")]
	[Token(Token = "0x60004C6")]
	public override int get_Count() { }

	[Address(RVA = "0x1029564", Offset = "0x1029564", Length = "0x8")]
	[Token(Token = "0x60004C7")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1029094", Offset = "0x1029094", Length = "0x134")]
	[Token(Token = "0x60004C4")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x102A860", Offset = "0x102A860", Length = "0x8C")]
	[Token(Token = "0x60004D6")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0x10298D8", Offset = "0x10298D8", Length = "0x150")]
	[Token(Token = "0x60004CD")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0x1029E60", Offset = "0x1029E60", Length = "0x208")]
	[Token(Token = "0x60004D0")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0x1029648", Offset = "0x1029648", Length = "0x138")]
	[Token(Token = "0x60004CB")]
	private void OnEvent(ListChangedEventHandler<T> e, int index, T item) { }

	[Address(RVA = "0x102A068", Offset = "0x102A068", Length = "0x2D4")]
	[Token(Token = "0x60004D1")]
	public override bool Remove(T item) { }

	[Address(RVA = "0x102A33C", Offset = "0x102A33C", Length = "0x198")]
	[Token(Token = "0x60004D2")]
	public int Remove(T[] items) { }

	[Address(RVA = "0x1028E84", Offset = "0x1028E84", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60004C1")]
	public void remove_ItemAdded(ListChangedEventHandler<T> value) { }

	[Address(RVA = "0x1028FE4", Offset = "0x1028FE4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60004C3")]
	public void remove_ItemRemoved(ListChangedEventHandler<T> value) { }

	[Address(RVA = "0x102A4D4", Offset = "0x102A4D4", Length = "0x268")]
	[Token(Token = "0x60004D3")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x10291C8", Offset = "0x10291C8", Length = "0x310")]
	[Token(Token = "0x60004C5")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0x102A8EC", Offset = "0x102A8EC", Length = "0xAB8")]
	[Token(Token = "0x60004D7")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

