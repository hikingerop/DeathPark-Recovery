namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[DefaultMember("Item")]
[Token(Token = "0x20005B1")]
public class Collection : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A3")]
	private IList<T> items; //Field offset: 0x0

	[Token(Token = "0x170006AA")]
	public override int Count
	{
		[Address(RVA = "0xFA6BF0", Offset = "0xFA6BF0", Length = "0x8C")]
		[Token(Token = "0x6002A95")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170006AC")]
	public override T Item
	{
		[Address(RVA = "0xFA6C84", Offset = "0xFA6C84", Length = "0x134")]
		[Token(Token = "0x6002A97")]
		 get { } //Length: 308
		[Address(RVA = "0xFA6DB8", Offset = "0xFA6DB8", Length = "0x218")]
		[Token(Token = "0x6002A98")]
		 set { } //Length: 536
	}

	[Token(Token = "0x170006AB")]
	protected IList<T> Items
	{
		[Address(RVA = "0xFA6C7C", Offset = "0xFA6C7C", Length = "0x8")]
		[Token(Token = "0x6002A96")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006AD")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0xFA8018", Offset = "0xFA8018", Length = "0x90")]
		[Token(Token = "0x6002AA6")]
		private get { } //Length: 144
	}

	[Token(Token = "0x170006AE")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFA8148", Offset = "0xFA8148", Length = "0x8")]
		[Token(Token = "0x6002AA8")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006AF")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFA8150", Offset = "0xFA8150", Length = "0xBC")]
		[Token(Token = "0x6002AA9")]
		private get { } //Length: 188
	}

	[Token(Token = "0x170006B2")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0xFA8B9C", Offset = "0xFA8B9C", Length = "0x12C")]
		[Token(Token = "0x6002AAE")]
		private get { } //Length: 300
	}

	[Token(Token = "0x170006B1")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0xFA8B0C", Offset = "0xFA8B0C", Length = "0x90")]
		[Token(Token = "0x6002AAD")]
		private get { } //Length: 144
	}

	[Token(Token = "0x170006B0")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0xFA87CC", Offset = "0xFA87CC", Length = "0x138")]
		[Token(Token = "0x6002AAB")]
		private get { } //Length: 312
		[Address(RVA = "0xFA8904", Offset = "0xFA8904", Length = "0x208")]
		[Token(Token = "0x6002AAC")]
		private set { } //Length: 520
	}

	[Address(RVA = "0xFA6B5C", Offset = "0xFA6B5C", Length = "0x5C")]
	[Token(Token = "0x6002A93")]
	public Collection`1() { }

	[Address(RVA = "0xFA6BB8", Offset = "0xFA6BB8", Length = "0x38")]
	[Token(Token = "0x6002A94")]
	public Collection`1(IList<T> list) { }

	[Address(RVA = "0xFA6FD0", Offset = "0xFA6FD0", Length = "0x208")]
	[Token(Token = "0x6002A99")]
	public override void Add(T item) { }

	[Address(RVA = "0xFA71D8", Offset = "0xFA71D8", Length = "0xC0")]
	[Token(Token = "0x6002A9A")]
	public override void Clear() { }

	[Address(RVA = "0xFA7C18", Offset = "0xFA7C18", Length = "0x90")]
	[Token(Token = "0x6002AA2")]
	protected override void ClearItems() { }

	[Address(RVA = "0xFA7340", Offset = "0xFA7340", Length = "0x158")]
	[Token(Token = "0x6002A9C")]
	public override bool Contains(T item) { }

	[Address(RVA = "0xFA7298", Offset = "0xFA7298", Length = "0xA8")]
	[Token(Token = "0x6002A9B")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0xFA6BF0", Offset = "0xFA6BF0", Length = "0x8C")]
	[Token(Token = "0x6002A95")]
	public override int get_Count() { }

	[Address(RVA = "0xFA6C84", Offset = "0xFA6C84", Length = "0x134")]
	[Token(Token = "0x6002A97")]
	public override T get_Item(int index) { }

	[Address(RVA = "0xFA6C7C", Offset = "0xFA6C7C", Length = "0x8")]
	[Token(Token = "0x6002A96")]
	protected IList<T> get_Items() { }

	[Address(RVA = "0xFA7498", Offset = "0xFA7498", Length = "0x8C")]
	[Token(Token = "0x6002A9D")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFA7524", Offset = "0xFA7524", Length = "0x150")]
	[Token(Token = "0x6002A9E")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0xFA7674", Offset = "0xFA7674", Length = "0x218")]
	[Token(Token = "0x6002A9F")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0xFA7CA8", Offset = "0xFA7CA8", Length = "0x168")]
	[Token(Token = "0x6002AA3")]
	protected override void InsertItem(int index, T item) { }

	[Address(RVA = "0xFA962C", Offset = "0xFA962C", Length = "0x130")]
	[Token(Token = "0x6002AB4")]
	private static bool IsCompatibleObject(object value) { }

	[Address(RVA = "0xFA788C", Offset = "0xFA788C", Length = "0x228")]
	[Token(Token = "0x6002AA0")]
	public override bool Remove(T item) { }

	[Address(RVA = "0xFA7AB4", Offset = "0xFA7AB4", Length = "0x164")]
	[Token(Token = "0x6002AA1")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0xFA7E10", Offset = "0xFA7E10", Length = "0xA0")]
	[Token(Token = "0x6002AA4")]
	protected override void RemoveItem(int index) { }

	[Address(RVA = "0xFA6DB8", Offset = "0xFA6DB8", Length = "0x218")]
	[Token(Token = "0x6002A98")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0xFA7EB0", Offset = "0xFA7EB0", Length = "0x168")]
	[Token(Token = "0x6002AA5")]
	protected override void SetItem(int index, T item) { }

	[Address(RVA = "0xFA8018", Offset = "0xFA8018", Length = "0x90")]
	[Token(Token = "0x6002AA6")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0xFA820C", Offset = "0xFA820C", Length = "0x5C0")]
	[Token(Token = "0x6002AAA")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFA8148", Offset = "0xFA8148", Length = "0x8")]
	[Token(Token = "0x6002AA8")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFA8150", Offset = "0xFA8150", Length = "0xBC")]
	[Token(Token = "0x6002AA9")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFA80A8", Offset = "0xFA80A8", Length = "0xA0")]
	[Token(Token = "0x6002AA7")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFA8CC8", Offset = "0xFA8CC8", Length = "0x2C0")]
	[Token(Token = "0x6002AAF")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0xFA8F88", Offset = "0xFA8F88", Length = "0x11C")]
	[Token(Token = "0x6002AB0")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0xFA8B9C", Offset = "0xFA8B9C", Length = "0x12C")]
	[Token(Token = "0x6002AAE")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0xFA8B0C", Offset = "0xFA8B0C", Length = "0x90")]
	[Token(Token = "0x6002AAD")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0xFA87CC", Offset = "0xFA87CC", Length = "0x138")]
	[Token(Token = "0x6002AAB")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0xFA90A4", Offset = "0xFA90A4", Length = "0x118")]
	[Token(Token = "0x6002AB1")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0xFA91BC", Offset = "0xFA91BC", Length = "0x2B8")]
	[Token(Token = "0x6002AB2")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0xFA9474", Offset = "0xFA9474", Length = "0x1B8")]
	[Token(Token = "0x6002AB3")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0xFA8904", Offset = "0xFA8904", Length = "0x208")]
	[Token(Token = "0x6002AAC")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}

