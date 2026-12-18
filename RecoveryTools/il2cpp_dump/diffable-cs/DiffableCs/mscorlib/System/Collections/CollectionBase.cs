namespace System.Collections;

[Token(Token = "0x2000587")]
public abstract class CollectionBase : IList, ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400171D")]
	private ArrayList _list; //Field offset: 0x10

	[Token(Token = "0x1700062B")]
	public override int Count
	{
		[Address(RVA = "0x1246D70", Offset = "0x1246D70", Length = "0x20")]
		[Token(Token = "0x60028B8")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000629")]
	protected ArrayList InnerList
	{
		[Address(RVA = "0x1246D64", Offset = "0x1246D64", Length = "0x8")]
		[Token(Token = "0x60028B6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700062A")]
	protected IList List
	{
		[Address(RVA = "0x1246D6C", Offset = "0x1246D6C", Length = "0x4")]
		[Token(Token = "0x60028B7")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700062E")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1246FF0", Offset = "0x1246FF0", Length = "0x20")]
		[Token(Token = "0x60028BD")]
		private get { } //Length: 32
	}

	[Token(Token = "0x1700062F")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1247010", Offset = "0x1247010", Length = "0x20")]
		[Token(Token = "0x60028BE")]
		private get { } //Length: 32
	}

	[Token(Token = "0x1700062D")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x1246FD0", Offset = "0x1246FD0", Length = "0x20")]
		[Token(Token = "0x60028BC")]
		private get { } //Length: 32
	}

	[Token(Token = "0x1700062C")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x1246FB0", Offset = "0x1246FB0", Length = "0x20")]
		[Token(Token = "0x60028BB")]
		private get { } //Length: 32
	}

	[Token(Token = "0x17000630")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x1247050", Offset = "0x1247050", Length = "0xB8")]
		[Token(Token = "0x60028C0")]
		private get { } //Length: 184
		[Address(RVA = "0x1247108", Offset = "0x1247108", Length = "0x1E4")]
		[Token(Token = "0x60028C1")]
		private set { } //Length: 484
	}

	[Address(RVA = "0x1246C5C", Offset = "0x1246C5C", Length = "0x60")]
	[Token(Token = "0x60028B5")]
	protected CollectionBase() { }

	[Address(RVA = "0x1246D90", Offset = "0x1246D90", Length = "0x4C")]
	[Token(Token = "0x60028B9")]
	public override void Clear() { }

	[Address(RVA = "0x1246D70", Offset = "0x1246D70", Length = "0x20")]
	[Token(Token = "0x60028B8")]
	public override int get_Count() { }

	[Address(RVA = "0x1246D64", Offset = "0x1246D64", Length = "0x8")]
	[Token(Token = "0x60028B6")]
	protected ArrayList get_InnerList() { }

	[Address(RVA = "0x1246D6C", Offset = "0x1246D6C", Length = "0x4")]
	[Token(Token = "0x60028B7")]
	protected IList get_List() { }

	[Address(RVA = "0x12477B4", Offset = "0x12477B4", Length = "0x20")]
	[Token(Token = "0x60028C7")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x12477DC", Offset = "0x12477DC", Length = "0x4")]
	[Token(Token = "0x60028CA")]
	protected override void OnClear() { }

	[Address(RVA = "0x1247840", Offset = "0x1247840", Length = "0x4")]
	[Token(Token = "0x60028CF")]
	protected override void OnClearComplete() { }

	[Address(RVA = "0x12477D8", Offset = "0x12477D8", Length = "0x4")]
	[Token(Token = "0x60028C9")]
	protected override void OnInsert(int index, object value) { }

	[Address(RVA = "0x124783C", Offset = "0x124783C", Length = "0x4")]
	[Token(Token = "0x60028CE")]
	protected override void OnInsertComplete(int index, object value) { }

	[Address(RVA = "0x12477E0", Offset = "0x12477E0", Length = "0x4")]
	[Token(Token = "0x60028CB")]
	protected override void OnRemove(int index, object value) { }

	[Address(RVA = "0x1247844", Offset = "0x1247844", Length = "0x4")]
	[Token(Token = "0x60028D0")]
	protected override void OnRemoveComplete(int index, object value) { }

	[Address(RVA = "0x12477D4", Offset = "0x12477D4", Length = "0x4")]
	[Token(Token = "0x60028C8")]
	protected override void OnSet(int index, object oldValue, object newValue) { }

	[Address(RVA = "0x1247838", Offset = "0x1247838", Length = "0x4")]
	[Token(Token = "0x60028CD")]
	protected override void OnSetComplete(int index, object oldValue, object newValue) { }

	[Address(RVA = "0x12477E4", Offset = "0x12477E4", Length = "0x54")]
	[Token(Token = "0x60028CC")]
	protected override void OnValidate(object value) { }

	[Address(RVA = "0x1246DDC", Offset = "0x1246DDC", Length = "0x1D4")]
	[Token(Token = "0x60028BA")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1247030", Offset = "0x1247030", Length = "0x20")]
	[Token(Token = "0x60028BF")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1246FF0", Offset = "0x1246FF0", Length = "0x20")]
	[Token(Token = "0x60028BD")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1247010", Offset = "0x1247010", Length = "0x20")]
	[Token(Token = "0x60028BE")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x124730C", Offset = "0x124730C", Length = "0x140")]
	[Token(Token = "0x60028C3")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x12472EC", Offset = "0x12472EC", Length = "0x20")]
	[Token(Token = "0x60028C2")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x1246FD0", Offset = "0x1246FD0", Length = "0x20")]
	[Token(Token = "0x60028BC")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x1246FB0", Offset = "0x1246FB0", Length = "0x20")]
	[Token(Token = "0x60028BB")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x1247050", Offset = "0x1247050", Length = "0xB8")]
	[Token(Token = "0x60028C0")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x12475E4", Offset = "0x12475E4", Length = "0x20")]
	[Token(Token = "0x60028C5")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x1247604", Offset = "0x1247604", Length = "0x1B0")]
	[Token(Token = "0x60028C6")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x124744C", Offset = "0x124744C", Length = "0x198")]
	[Token(Token = "0x60028C4")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x1247108", Offset = "0x1247108", Length = "0x1E4")]
	[Token(Token = "0x60028C1")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}

