namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
[DefaultMember("Item")]
[Token(Token = "0x20005B3")]
public abstract class KeyedCollection : Collection<TItem>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A6")]
	private readonly IEqualityComparer<TKey> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A7")]
	private Dictionary<TKey, TItem> dict; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A8")]
	private int keyCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A9")]
	private readonly int threshold; //Field offset: 0x0

	[Token(Token = "0x170006BF")]
	protected IDictionary<TKey, TItem> Dictionary
	{
		[Address(RVA = "0x100A5B4", Offset = "0x100A5B4", Length = "0x8")]
		[Token(Token = "0x6002ADC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006BE")]
	public TItem Item
	{
		[Address(RVA = "0x10097CC", Offset = "0x10097CC", Length = "0x224")]
		[Token(Token = "0x6002AD9")]
		 get { } //Length: 548
	}

	[Token(Token = "0x170006BD")]
	private List<TItem> Items
	{
		[Address(RVA = "0x1009758", Offset = "0x1009758", Length = "0x74")]
		[Token(Token = "0x6002AD8")]
		private get { } //Length: 116
	}

	[Address(RVA = "0x1009624", Offset = "0x1009624", Length = "0x18")]
	[Token(Token = "0x6002AD5")]
	protected KeyedCollection`2() { }

	[Address(RVA = "0x100963C", Offset = "0x100963C", Length = "0x14")]
	[Token(Token = "0x6002AD6")]
	protected KeyedCollection`2(IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0x1009650", Offset = "0x1009650", Length = "0x108")]
	[Token(Token = "0x6002AD7")]
	protected KeyedCollection`2(IEqualityComparer<TKey> comparer, int dictionaryCreationThreshold) { }

	[Address(RVA = "0x100AFD8", Offset = "0x100AFD8", Length = "0x2DC")]
	[Token(Token = "0x6002AE2")]
	private void AddKey(TKey key, TItem item) { }

	[Address(RVA = "0x100A5BC", Offset = "0x100A5BC", Length = "0x50")]
	[Token(Token = "0x6002ADD")]
	protected virtual void ClearItems() { }

	[Address(RVA = "0x10099F0", Offset = "0x10099F0", Length = "0x57C")]
	[Token(Token = "0x6002ADA")]
	public bool Contains(TKey key) { }

	[Address(RVA = "0x100B2B4", Offset = "0x100B2B4", Length = "0x4C4")]
	[Token(Token = "0x6002AE3")]
	private void CreateDictionary() { }

	[Address(RVA = "0x100A5B4", Offset = "0x100A5B4", Length = "0x8")]
	[Token(Token = "0x6002ADC")]
	protected IDictionary<TKey, TItem> get_Dictionary() { }

	[Address(RVA = "0x10097CC", Offset = "0x10097CC", Length = "0x224")]
	[Token(Token = "0x6002AD9")]
	public TItem get_Item(TKey key) { }

	[Address(RVA = "0x1009758", Offset = "0x1009758", Length = "0x74")]
	[Token(Token = "0x6002AD8")]
	private List<TItem> get_Items() { }

	[Token(Token = "0x6002ADE")]
	protected abstract TKey GetKeyForItem(TItem item) { }

	[Address(RVA = "0x100A60C", Offset = "0x100A60C", Length = "0x27C")]
	[Token(Token = "0x6002ADF")]
	protected virtual void InsertItem(int index, TItem item) { }

	[Address(RVA = "0x100A888", Offset = "0x100A888", Length = "0x1E8")]
	[Token(Token = "0x6002AE0")]
	protected virtual void RemoveItem(int index) { }

	[Address(RVA = "0x100B778", Offset = "0x100B778", Length = "0xC0")]
	[Token(Token = "0x6002AE4")]
	private void RemoveKey(TKey key) { }

	[Address(RVA = "0x100AA70", Offset = "0x100AA70", Length = "0x568")]
	[Token(Token = "0x6002AE1")]
	protected virtual void SetItem(int index, TItem item) { }

	[Address(RVA = "0x1009F6C", Offset = "0x1009F6C", Length = "0x648")]
	[Token(Token = "0x6002ADB")]
	public bool TryGetValue(TKey key, out TItem item) { }

}

