namespace System.Data;

[DefaultEvent("CollectionChanged")]
[DefaultMember("Item")]
[ListBindable(False)]
[Token(Token = "0x200004B")]
public sealed class DataTableCollection : InternalDataCollectionBase
{
	[Token(Token = "0x4000173")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400016D")]
	private readonly DataSet _dataSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016E")]
	private readonly ArrayList _list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016F")]
	private int _defaultNameIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000170")]
	private DataTable[] _delayedAddRangeTables; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000171")]
	private CollectionChangeEventHandler _onCollectionChangedDelegate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000172")]
	private CollectionChangeEventHandler _onCollectionChangingDelegate; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000174")]
	private readonly int _objectID; //Field offset: 0x40

	[Token(Token = "0x170000C5")]
	public DataTable Item
	{
		[Address(RVA = "0x1480A64", Offset = "0x1480A64", Length = "0x130")]
		[Token(Token = "0x60004A5")]
		 get { } //Length: 304
	}

	[Token(Token = "0x170000C6")]
	public DataTable Item
	{
		[Address(RVA = "0x1480B94", Offset = "0x1480B94", Length = "0xF4")]
		[Token(Token = "0x60004A6")]
		 get { } //Length: 244
	}

	[Token(Token = "0x170000C7")]
	public DataTable Item
	{
		[Address(RVA = "0x1479654", Offset = "0x1479654", Length = "0x108")]
		[Token(Token = "0x60004A7")]
		 get { } //Length: 264
	}

	[Token(Token = "0x170000C3")]
	protected virtual ArrayList List
	{
		[Address(RVA = "0x1480A54", Offset = "0x1480A54", Length = "0x8")]
		[Token(Token = "0x60004A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C4")]
	internal int ObjectID
	{
		[Address(RVA = "0x1480A5C", Offset = "0x1480A5C", Length = "0x8")]
		[Token(Token = "0x60004A4")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x14808F4", Offset = "0x14808F4", Length = "0x160")]
	[Token(Token = "0x60004A2")]
	internal DataTableCollection(DataSet dataSet) { }

	[Address(RVA = "0x1481230", Offset = "0x1481230", Length = "0x27C")]
	[Token(Token = "0x60004AA")]
	public void Add(DataTable table) { }

	[Address(RVA = "0x1481698", Offset = "0x1481698", Length = "0x20")]
	[Token(Token = "0x60004AB")]
	private void ArrayAdd(DataTable table) { }

	[Address(RVA = "0x1481790", Offset = "0x1481790", Length = "0x48")]
	[Token(Token = "0x60004AC")]
	internal string AssignName() { }

	[Address(RVA = "0x1481584", Offset = "0x1481584", Length = "0x114")]
	[Token(Token = "0x60004AD")]
	private void BaseAdd(DataTable table) { }

	[Address(RVA = "0x1481B10", Offset = "0x1481B10", Length = "0x174")]
	[Token(Token = "0x60004AE")]
	private void BaseGroupSwitch(DataTable[] oldArray, int oldLength, DataTable[] newArray, int newLength) { }

	[Address(RVA = "0x1481C84", Offset = "0x1481C84", Length = "0x78")]
	[Token(Token = "0x60004AF")]
	private void BaseRemove(DataTable table) { }

	[Address(RVA = "0x1481CFC", Offset = "0x1481CFC", Length = "0x44C")]
	[Token(Token = "0x60004B0")]
	internal bool CanRemove(DataTable table, bool fThrowException) { }

	[Address(RVA = "0x148225C", Offset = "0x148225C", Length = "0x2A4")]
	[Token(Token = "0x60004B1")]
	public void Clear() { }

	[Address(RVA = "0x1481890", Offset = "0x1481890", Length = "0x18")]
	[Token(Token = "0x60004B2")]
	public bool Contains(string name) { }

	[Address(RVA = "0x1482500", Offset = "0x1482500", Length = "0x174")]
	[Token(Token = "0x60004B3")]
	internal bool Contains(string name, string tableNamespace, bool checkProperty, bool caseSensitive) { }

	[Address(RVA = "0x1482674", Offset = "0x1482674", Length = "0x128")]
	[Token(Token = "0x60004B4")]
	internal bool Contains(string name, bool caseSensitive) { }

	[Address(RVA = "0x1479654", Offset = "0x1479654", Length = "0x108")]
	[Token(Token = "0x60004A7")]
	public DataTable get_Item(string name, string tableNamespace) { }

	[Address(RVA = "0x1480B94", Offset = "0x1480B94", Length = "0xF4")]
	[Token(Token = "0x60004A6")]
	public DataTable get_Item(string name) { }

	[Address(RVA = "0x1480A64", Offset = "0x1480A64", Length = "0x130")]
	[Token(Token = "0x60004A5")]
	public DataTable get_Item(int index) { }

	[Address(RVA = "0x1480A54", Offset = "0x1480A54", Length = "0x8")]
	[Token(Token = "0x60004A3")]
	protected virtual ArrayList get_List() { }

	[Address(RVA = "0x1480A5C", Offset = "0x1480A5C", Length = "0x8")]
	[Token(Token = "0x60004A4")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x1480FDC", Offset = "0x1480FDC", Length = "0x11C")]
	[Token(Token = "0x60004A8")]
	internal DataTable GetTable(string name, string ns) { }

	[Address(RVA = "0x14810F8", Offset = "0x14810F8", Length = "0x138")]
	[Token(Token = "0x60004A9")]
	internal DataTable GetTableSmart(string name, string ns) { }

	[Address(RVA = "0x1482898", Offset = "0x1482898", Length = "0x60")]
	[Token(Token = "0x60004B7")]
	internal int IndexOf(string tableName, string tableNamespace, bool chekforNull) { }

	[Address(RVA = "0x148279C", Offset = "0x148279C", Length = "0xE4")]
	[Token(Token = "0x60004B5")]
	public int IndexOf(DataTable table) { }

	[Address(RVA = "0x1482880", Offset = "0x1482880", Length = "0x18")]
	[Token(Token = "0x60004B6")]
	public int IndexOf(string tableName) { }

	[Address(RVA = "0x1480C88", Offset = "0x1480C88", Length = "0x1C8")]
	[Token(Token = "0x60004B9")]
	internal int InternalIndexOf(string tableName) { }

	[Address(RVA = "0x1480E50", Offset = "0x1480E50", Length = "0x18C")]
	[Token(Token = "0x60004BA")]
	internal int InternalIndexOf(string tableName, string tableNamespace) { }

	[Address(RVA = "0x14817D8", Offset = "0x14817D8", Length = "0xB8")]
	[Token(Token = "0x60004BB")]
	private string MakeName(int index) { }

	[Address(RVA = "0x14816B8", Offset = "0x14816B8", Length = "0xD8")]
	[Token(Token = "0x60004BC")]
	private void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x14814AC", Offset = "0x14814AC", Length = "0xD8")]
	[Token(Token = "0x60004BD")]
	private void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x14818A8", Offset = "0x14818A8", Length = "0x268")]
	[Token(Token = "0x60004BE")]
	internal void RegisterName(string name, string tbNamespace) { }

	[Address(RVA = "0x1482948", Offset = "0x1482948", Length = "0x1DC")]
	[Token(Token = "0x60004BF")]
	public void Remove(DataTable table) { }

	[Address(RVA = "0x14828F8", Offset = "0x14828F8", Length = "0x50")]
	[Token(Token = "0x60004B8")]
	internal void ReplaceFromInference(List<DataTable> tableList) { }

	[Address(RVA = "0x1482148", Offset = "0x1482148", Length = "0x114")]
	[Token(Token = "0x60004C0")]
	internal void UnregisterName(string name) { }

}

