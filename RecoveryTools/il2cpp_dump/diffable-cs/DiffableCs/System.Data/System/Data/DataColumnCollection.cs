namespace System.Data;

[DefaultEvent("CollectionChanged")]
[DefaultMember("Item")]
[Token(Token = "0x2000031")]
public sealed class DataColumnCollection : InternalDataCollectionBase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000100")]
	private readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000101")]
	private readonly ArrayList _list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000102")]
	private int _defaultNameIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000103")]
	private DataColumn[] _delayedAddRangeColumns; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000104")]
	private readonly Dictionary<String, DataColumn> _columnFromName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000105")]
	private bool _fInClear; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000106")]
	private DataColumn[] _columnsImplementingIChangeTracking; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000107")]
	private int _nColumnsImplementingIChangeTracking; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000108")]
	private int _nColumnsImplementingIRevertibleChangeTracking; //Field offset: 0x4C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000109")]
	private CollectionChangeEventHandler CollectionChanged; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400010A")]
	private CollectionChangeEventHandler CollectionChanging; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400010B")]
	private CollectionChangeEventHandler ColumnPropertyChanged; //Field offset: 0x60

	[Token(Token = "0x14000001")]
	public event CollectionChangeEventHandler CollectionChanged
	{
		[Address(RVA = "0x14732B8", Offset = "0x14732B8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000386")]
		 add { } //Length: 156
		[Address(RVA = "0x1473354", Offset = "0x1473354", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000387")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000002")]
	internal event CollectionChangeEventHandler ColumnPropertyChanged
	{
		[Address(RVA = "0x14733F0", Offset = "0x14733F0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000388")]
		internal add { } //Length: 156
		[Address(RVA = "0x147348C", Offset = "0x147348C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000389")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000082")]
	internal DataColumn[] ColumnsImplementingIChangeTracking
	{
		[Address(RVA = "0x1472734", Offset = "0x1472734", Length = "0x8")]
		[Token(Token = "0x600037E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000083")]
	internal int ColumnsImplementingIChangeTrackingCount
	{
		[Address(RVA = "0x147273C", Offset = "0x147273C", Length = "0x8")]
		[Token(Token = "0x600037F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000084")]
	internal int ColumnsImplementingIRevertibleChangeTrackingCount
	{
		[Address(RVA = "0x1472744", Offset = "0x1472744", Length = "0x8")]
		[Token(Token = "0x6000380")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000085")]
	public DataColumn Item
	{
		[Address(RVA = "0x147274C", Offset = "0x147274C", Length = "0x130")]
		[Token(Token = "0x6000381")]
		 get { } //Length: 304
	}

	[Token(Token = "0x17000086")]
	public DataColumn Item
	{
		[Address(RVA = "0x147287C", Offset = "0x147287C", Length = "0x144")]
		[Token(Token = "0x6000382")]
		 get { } //Length: 324
	}

	[Token(Token = "0x17000087")]
	internal DataColumn Item
	{
		[Address(RVA = "0x1472B10", Offset = "0x1472B10", Length = "0xA4")]
		[Token(Token = "0x6000383")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x17000081")]
	protected virtual ArrayList List
	{
		[Address(RVA = "0x147272C", Offset = "0x147272C", Length = "0x8")]
		[Token(Token = "0x600037D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14725DC", Offset = "0x14725DC", Length = "0x150")]
	[Token(Token = "0x600037C")]
	internal DataColumnCollection(DataTable table) { }

	[Address(RVA = "0x1472BB4", Offset = "0x1472BB4", Length = "0xC")]
	[Token(Token = "0x6000384")]
	public void Add(DataColumn column) { }

	[Address(RVA = "0x14732B8", Offset = "0x14732B8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000386")]
	public void add_CollectionChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x14733F0", Offset = "0x14733F0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000388")]
	internal void add_ColumnPropertyChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x1472BC0", Offset = "0x1472BC0", Length = "0x25C")]
	[Token(Token = "0x6000385")]
	internal void AddAt(int index, DataColumn column) { }

	[Address(RVA = "0x14745A4", Offset = "0x14745A4", Length = "0xC8")]
	[Token(Token = "0x60003A0")]
	private void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn) { }

	[Address(RVA = "0x1473168", Offset = "0x1473168", Length = "0x40")]
	[Token(Token = "0x600038B")]
	private void ArrayAdd(int index, DataColumn column) { }

	[Address(RVA = "0x14731A8", Offset = "0x14731A8", Length = "0x6C")]
	[Token(Token = "0x600038A")]
	private void ArrayAdd(DataColumn column) { }

	[Address(RVA = "0x1473568", Offset = "0x1473568", Length = "0x130")]
	[Token(Token = "0x600038C")]
	private void ArrayRemove(DataColumn column) { }

	[Address(RVA = "0x147379C", Offset = "0x147379C", Length = "0x94")]
	[Token(Token = "0x600038D")]
	internal string AssignName() { }

	[Address(RVA = "0x1472E44", Offset = "0x1472E44", Length = "0x324")]
	[Token(Token = "0x600038E")]
	private void BaseAdd(DataColumn column) { }

	[Address(RVA = "0x1473B6C", Offset = "0x1473B6C", Length = "0x1DC")]
	[Token(Token = "0x600038F")]
	private void BaseGroupSwitch(DataColumn[] oldArray, int oldLength, DataColumn[] newArray, int newLength) { }

	[Address(RVA = "0x1473D48", Offset = "0x1473D48", Length = "0xB8")]
	[Token(Token = "0x6000390")]
	private void BaseRemove(DataColumn column) { }

	[Address(RVA = "0x1474C00", Offset = "0x1474C00", Length = "0x64")]
	[Token(Token = "0x600039D")]
	internal bool CanRegisterName(string name) { }

	[Address(RVA = "0x1473E00", Offset = "0x1473E00", Length = "0x67C")]
	[Token(Token = "0x6000391")]
	internal bool CanRemove(DataColumn column, bool fThrowException) { }

	[Address(RVA = "0x1473528", Offset = "0x1473528", Length = "0x40")]
	[Token(Token = "0x6000392")]
	private void CheckIChangeTracking(DataColumn column) { }

	[Address(RVA = "0x147466C", Offset = "0x147466C", Length = "0x30C")]
	[Token(Token = "0x6000393")]
	public void Clear() { }

	[Address(RVA = "0x1474978", Offset = "0x1474978", Length = "0x94")]
	[Token(Token = "0x6000394")]
	public bool Contains(string name) { }

	[Address(RVA = "0x1474A0C", Offset = "0x1474A0C", Length = "0x9C")]
	[Token(Token = "0x6000395")]
	internal bool Contains(string name, bool caseSensitive) { }

	[Address(RVA = "0x1472734", Offset = "0x1472734", Length = "0x8")]
	[Token(Token = "0x600037E")]
	internal DataColumn[] get_ColumnsImplementingIChangeTracking() { }

	[Address(RVA = "0x147273C", Offset = "0x147273C", Length = "0x8")]
	[Token(Token = "0x600037F")]
	internal int get_ColumnsImplementingIChangeTrackingCount() { }

	[Address(RVA = "0x1472744", Offset = "0x1472744", Length = "0x8")]
	[Token(Token = "0x6000380")]
	internal int get_ColumnsImplementingIRevertibleChangeTrackingCount() { }

	[Address(RVA = "0x147287C", Offset = "0x147287C", Length = "0x144")]
	[Token(Token = "0x6000382")]
	public DataColumn get_Item(string name) { }

	[Address(RVA = "0x147274C", Offset = "0x147274C", Length = "0x130")]
	[Token(Token = "0x6000381")]
	public DataColumn get_Item(int index) { }

	[Address(RVA = "0x1472B10", Offset = "0x1472B10", Length = "0xA4")]
	[Token(Token = "0x6000383")]
	internal DataColumn get_Item(string name, string ns) { }

	[Address(RVA = "0x147272C", Offset = "0x147272C", Length = "0x8")]
	[Token(Token = "0x600037D")]
	protected virtual ArrayList get_List() { }

	[Address(RVA = "0x1474AA8", Offset = "0x1474AA8", Length = "0x100")]
	[Token(Token = "0x6000396")]
	public int IndexOf(string columnName) { }

	[Address(RVA = "0x14729C0", Offset = "0x14729C0", Length = "0x150")]
	[Token(Token = "0x6000397")]
	internal int IndexOfCaseInsensitive(string name) { }

	[Address(RVA = "0x1473830", Offset = "0x1473830", Length = "0xB8")]
	[Token(Token = "0x6000398")]
	private string MakeName(int index) { }

	[Address(RVA = "0x1473214", Offset = "0x1473214", Length = "0xA4")]
	[Token(Token = "0x6000399")]
	private void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x1472E1C", Offset = "0x1472E1C", Length = "0x28")]
	[Token(Token = "0x600039A")]
	private void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x1474BA8", Offset = "0x1474BA8", Length = "0x58")]
	[Token(Token = "0x600039B")]
	internal void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x14738E8", Offset = "0x14738E8", Length = "0x1C8")]
	[Token(Token = "0x600039C")]
	internal void RegisterColumnName(string name, DataColumn column) { }

	[Address(RVA = "0x1474C64", Offset = "0x1474C64", Length = "0x10C")]
	[Token(Token = "0x600039E")]
	public void Remove(DataColumn column) { }

	[Address(RVA = "0x1473354", Offset = "0x1473354", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000387")]
	public void remove_CollectionChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x147348C", Offset = "0x147348C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000389")]
	internal void remove_ColumnPropertyChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x1473698", Offset = "0x1473698", Length = "0x104")]
	[Token(Token = "0x60003A1")]
	private void RemoveColumnsImplementingIChangeTrackingList(DataColumn dataColumn) { }

	[Address(RVA = "0x1473AB0", Offset = "0x1473AB0", Length = "0xBC")]
	[Token(Token = "0x600039F")]
	internal void UnregisterName(string name) { }

}

