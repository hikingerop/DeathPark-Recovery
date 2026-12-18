namespace System.Data;

[Token(Token = "0x2000086")]
internal sealed class Index
{
	[CompilerGenerated]
	[Token(Token = "0x2000088")]
	private sealed class <>c
	{
		[Token(Token = "0x40002B1")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002B2")]
		public static Func<DataViewListener, DataViewListener, Boolean> <>9__22_0; //Field offset: 0x8
		[Token(Token = "0x40002B3")]
		public static Action<DataViewListener, DataViewListener, ListChangedEventArgs, Boolean, Boolean> <>9__85_0; //Field offset: 0x10

		[Address(RVA = "0x14A13A8", Offset = "0x14A13A8", Length = "0x5C")]
		[Token(Token = "0x6000700")]
		private static <>c() { }

		[Address(RVA = "0x14A1404", Offset = "0x14A1404", Length = "0x8")]
		[Token(Token = "0x6000701")]
		public <>c() { }

		[Address(RVA = "0x14A140C", Offset = "0x14A140C", Length = "0xC")]
		[Token(Token = "0x6000702")]
		internal bool <.ctor>b__22_0(DataViewListener listener) { }

		[Address(RVA = "0x14A1418", Offset = "0x14A1418", Length = "0x1C")]
		[Token(Token = "0x6000703")]
		internal void <OnListChanged>b__85_0(DataViewListener listener, ListChangedEventArgs args, bool arg2, bool arg3) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000089")]
	private sealed class <>c__DisplayClass86_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002B4")]
		public ListChangedType changedType; //Field offset: 0x10

		[Address(RVA = "0x14A0C04", Offset = "0x14A0C04", Length = "0x8")]
		[Token(Token = "0x6000704")]
		public <>c__DisplayClass86_0() { }

		[Address(RVA = "0x14A1434", Offset = "0x14A1434", Length = "0x28")]
		[Token(Token = "0x6000705")]
		internal void <MaintainDataView>b__0(DataViewListener listener, ListChangedType type, DataRow row, bool track) { }

	}

	[Token(Token = "0x2000087")]
	private sealed class IndexTree : RBTree<Int32>
	{
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002B0")]
		private readonly Index _index; //Field offset: 0x40

		[Address(RVA = "0x14A0A8C", Offset = "0x14A0A8C", Length = "0x60")]
		[Token(Token = "0x60006FD")]
		internal IndexTree(Index index) { }

		[Address(RVA = "0x14A1380", Offset = "0x14A1380", Length = "0x14")]
		[Token(Token = "0x60006FE")]
		protected virtual int CompareNode(int record1, int record2) { }

		[Address(RVA = "0x14A1394", Offset = "0x14A1394", Length = "0x14")]
		[Token(Token = "0x60006FF")]
		protected virtual int CompareSateliteTreeNode(int record1, int record2) { }

	}

	[Token(Token = "0x40002AE")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A2")]
	private readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A3")]
	internal readonly IndexField[] _indexFields; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002A4")]
	private readonly Comparison<DataRow> _comparison; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A5")]
	private readonly DataViewRowState _recordStates; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002A6")]
	private WeakReference _rowFilter; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A7")]
	private IndexTree _records; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002A8")]
	private int _recordCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40002A9")]
	private int _refCount; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002AA")]
	private Listeners<DataViewListener> _listeners; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002AB")]
	private bool _suspendEvents; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x40002AC")]
	private readonly bool _isSharable; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[Token(Token = "0x40002AD")]
	private readonly bool _hasRemoteAggregate; //Field offset: 0x52
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40002AF")]
	private readonly int _objectID; //Field offset: 0x54

	[Token(Token = "0x17000107")]
	private bool DoListChanged
	{
		[Address(RVA = "0x14A080C", Offset = "0x14A080C", Length = "0x80")]
		[Token(Token = "0x60006F0")]
		private get { } //Length: 128
	}

	[Token(Token = "0x17000104")]
	public bool HasDuplicates
	{
		[Address(RVA = "0x149EC4C", Offset = "0x149EC4C", Length = "0x50")]
		[Token(Token = "0x60006C8")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000100")]
	internal bool HasRemoteAggregate
	{
		[Address(RVA = "0x149EB50", Offset = "0x149EB50", Length = "0x8")]
		[Token(Token = "0x60006C3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000101")]
	internal int ObjectID
	{
		[Address(RVA = "0x149EB58", Offset = "0x149EB58", Length = "0x8")]
		[Token(Token = "0x60006C4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000105")]
	public int RecordCount
	{
		[Address(RVA = "0x149EC9C", Offset = "0x149EC9C", Length = "0x8")]
		[Token(Token = "0x60006C9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000102")]
	public DataViewRowState RecordStates
	{
		[Address(RVA = "0x149EB60", Offset = "0x149EB60", Length = "0x8")]
		[Token(Token = "0x60006C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000106")]
	public int RefCount
	{
		[Address(RVA = "0x149EF20", Offset = "0x149EF20", Length = "0x8")]
		[Token(Token = "0x60006CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000103")]
	public IFilter RowFilter
	{
		[Address(RVA = "0x149EB68", Offset = "0x149EB68", Length = "0x78")]
		[Token(Token = "0x60006C6")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000108")]
	internal DataTable Table
	{
		[Address(RVA = "0x14A1378", Offset = "0x14A1378", Length = "0x8")]
		[Token(Token = "0x60006FA")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x149E2F8", Offset = "0x149E2F8", Length = "0x10")]
	[Token(Token = "0x60006BE")]
	public Index(DataTable table, IndexField[] indexFields, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x149E5F0", Offset = "0x149E5F0", Length = "0x58")]
	[Token(Token = "0x60006BF")]
	public Index(DataTable table, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x149E308", Offset = "0x149E308", Length = "0x2E8")]
	[Token(Token = "0x60006C1")]
	private Index(DataTable table, IndexField[] indexFields, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x149ECD0", Offset = "0x149ECD0", Length = "0x1A0")]
	[Token(Token = "0x60006CB")]
	private bool AcceptRecord(int record, IFilter filter) { }

	[Address(RVA = "0x149ECA4", Offset = "0x149ECA4", Length = "0x2C")]
	[Token(Token = "0x60006CA")]
	private bool AcceptRecord(int record) { }

	[Address(RVA = "0x149EF28", Offset = "0x149EF28", Length = "0x1A8")]
	[Token(Token = "0x60006CF")]
	public void AddRef() { }

	[Address(RVA = "0x149F288", Offset = "0x149F288", Length = "0xA4")]
	[Token(Token = "0x60006D1")]
	private void ApplyChangeAction(int record, int action, int changeRecord) { }

	[Address(RVA = "0x149F72C", Offset = "0x149F72C", Length = "0x18")]
	[Token(Token = "0x60006D2")]
	public bool CheckUnique() { }

	[Address(RVA = "0x149F8A4", Offset = "0x149F8A4", Length = "0x6C")]
	[Token(Token = "0x60006D4")]
	private int CompareDataRows(int record1, int record2) { }

	[Address(RVA = "0x149F910", Offset = "0x149F910", Length = "0x158")]
	[Token(Token = "0x60006D5")]
	private int CompareDuplicateRecords(int record1, int record2) { }

	[Address(RVA = "0x149F744", Offset = "0x149F744", Length = "0x160")]
	[Token(Token = "0x60006D3")]
	private int CompareRecords(int record1, int record2) { }

	[Address(RVA = "0x149FA68", Offset = "0x149FA68", Length = "0xCC")]
	[Token(Token = "0x60006D6")]
	private int CompareRecordToKey(int record1, Object[] vals) { }

	[Address(RVA = "0x149F6BC", Offset = "0x149F6BC", Length = "0x8")]
	[Token(Token = "0x60006D8")]
	private void DeleteRecord(int recordIndex) { }

	[Address(RVA = "0x149FB3C", Offset = "0x149FB3C", Length = "0x138")]
	[Token(Token = "0x60006D9")]
	private void DeleteRecord(int recordIndex, bool fireEvent) { }

	[Address(RVA = "0x149FB34", Offset = "0x149FB34", Length = "0x8")]
	[Token(Token = "0x60006D7")]
	public void DeleteRecordFromIndex(int recordIndex) { }

	[Address(RVA = "0x149EAB8", Offset = "0x149EAB8", Length = "0x98")]
	[Token(Token = "0x60006C2")]
	public bool Equal(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x14A0070", Offset = "0x14A0070", Length = "0x228")]
	[Token(Token = "0x60006DE")]
	private int FindNodeByKey(object originalKey) { }

	[Address(RVA = "0x14A04D4", Offset = "0x14A04D4", Length = "0xFC")]
	[Token(Token = "0x60006E0")]
	private int FindNodeByKeyRecord(int record) { }

	[Address(RVA = "0x14A0298", Offset = "0x14A0298", Length = "0x23C")]
	[Token(Token = "0x60006DF")]
	private int FindNodeByKeys(Object[] originalKey) { }

	[Address(RVA = "0x1496940", Offset = "0x1496940", Length = "0x24")]
	[Token(Token = "0x60006E3")]
	public Range FindRecords(Object[] key) { }

	[Address(RVA = "0x14A06F8", Offset = "0x14A06F8", Length = "0x24")]
	[Token(Token = "0x60006E2")]
	public Range FindRecords(object key) { }

	[Address(RVA = "0x14A071C", Offset = "0x14A071C", Length = "0xF0")]
	[Token(Token = "0x60006E4")]
	internal void FireResetEvent() { }

	[Address(RVA = "0x14A080C", Offset = "0x14A080C", Length = "0x80")]
	[Token(Token = "0x60006F0")]
	private bool get_DoListChanged() { }

	[Address(RVA = "0x149EC4C", Offset = "0x149EC4C", Length = "0x50")]
	[Token(Token = "0x60006C8")]
	public bool get_HasDuplicates() { }

	[Address(RVA = "0x149EB50", Offset = "0x149EB50", Length = "0x8")]
	[Token(Token = "0x60006C3")]
	internal bool get_HasRemoteAggregate() { }

	[Address(RVA = "0x149EB58", Offset = "0x149EB58", Length = "0x8")]
	[Token(Token = "0x60006C4")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x149EC9C", Offset = "0x149EC9C", Length = "0x8")]
	[Token(Token = "0x60006C9")]
	public int get_RecordCount() { }

	[Address(RVA = "0x149EB60", Offset = "0x149EB60", Length = "0x8")]
	[Token(Token = "0x60006C5")]
	public DataViewRowState get_RecordStates() { }

	[Address(RVA = "0x149EF20", Offset = "0x149EF20", Length = "0x8")]
	[Token(Token = "0x60006CE")]
	public int get_RefCount() { }

	[Address(RVA = "0x149EB68", Offset = "0x149EB68", Length = "0x78")]
	[Token(Token = "0x60006C6")]
	public IFilter get_RowFilter() { }

	[Address(RVA = "0x14A1378", Offset = "0x14A1378", Length = "0x8")]
	[Token(Token = "0x60006FA")]
	internal DataTable get_Table() { }

	[Address(RVA = "0x149E648", Offset = "0x149E648", Length = "0xC8")]
	[Token(Token = "0x60006C0")]
	private static IndexField[] GetAllFields(DataColumnCollection columns) { }

	[Address(RVA = "0x14A0A20", Offset = "0x14A0A20", Length = "0x1C")]
	[Token(Token = "0x60006E5")]
	private int GetChangeAction(DataViewRowState oldState, DataViewRowState newState) { }

	[Address(RVA = "0x149FE30", Offset = "0x149FE30", Length = "0x68")]
	[Token(Token = "0x60006DA")]
	public RBTreeEnumerator<Int32> GetEnumerator(int startIndex) { }

	[Address(RVA = "0x149F538", Offset = "0x149F538", Length = "0x184")]
	[Token(Token = "0x60006DC")]
	private int GetIndex(int record, int changeRecord) { }

	[Address(RVA = "0x149F6C4", Offset = "0x149F6C4", Length = "0x68")]
	[Token(Token = "0x60006DB")]
	public int GetIndex(int record) { }

	[Address(RVA = "0x14A05D0", Offset = "0x14A05D0", Length = "0x128")]
	[Token(Token = "0x60006E1")]
	private Range GetRangeFromNode(int nodeId) { }

	[Address(RVA = "0x149EBE0", Offset = "0x149EBE0", Length = "0x6C")]
	[Token(Token = "0x60006C7")]
	public int GetRecord(int recordIndex) { }

	[Address(RVA = "0x14A0A3C", Offset = "0x14A0A3C", Length = "0x20")]
	[Token(Token = "0x60006E6")]
	private static int GetReplaceAction(DataViewRowState oldState) { }

	[Address(RVA = "0x14972BC", Offset = "0x14972BC", Length = "0x2C")]
	[Token(Token = "0x60006E7")]
	public DataRow GetRow(int i) { }

	[Address(RVA = "0x14A0A5C", Offset = "0x14A0A5C", Length = "0x30")]
	[Token(Token = "0x60006E8")]
	public DataRow[] GetRows(Object[] values) { }

	[Address(RVA = "0x1496964", Offset = "0x1496964", Length = "0x1D8")]
	[Token(Token = "0x60006E9")]
	public DataRow[] GetRows(Range range) { }

	[Address(RVA = "0x14967FC", Offset = "0x14967FC", Length = "0x12C")]
	[Token(Token = "0x60006DD")]
	public Object[] GetUniqueKeyValues() { }

	[Address(RVA = "0x149FE98", Offset = "0x149FE98", Length = "0x1D8")]
	[Token(Token = "0x60006FB")]
	private void GetUniqueKeyValues(List<Object[]> list, int curNodeId) { }

	[Address(RVA = "0xF2AAE8", Offset = "0xF2AAE8", Length = "0x90")]
	[Token(Token = "0x60006FC")]
	internal static int IndexOfReference(List<T> list, T item) { }

	[Address(RVA = "0x149E710", Offset = "0x149E710", Length = "0x3A8")]
	[Token(Token = "0x60006EA")]
	private void InitRecords(IFilter filter) { }

	[Address(RVA = "0x149F32C", Offset = "0x149F32C", Length = "0x20C")]
	[Token(Token = "0x60006EC")]
	private int InsertRecord(int record, bool fireEvent) { }

	[Address(RVA = "0x14A0AEC", Offset = "0x14A0AEC", Length = "0x50")]
	[Token(Token = "0x60006EB")]
	public int InsertRecordToIndex(int record) { }

	[Address(RVA = "0x14A0B3C", Offset = "0x14A0B3C", Length = "0x18")]
	[Token(Token = "0x60006ED")]
	public bool IsKeyInIndex(object key) { }

	[Address(RVA = "0x1496928", Offset = "0x1496928", Length = "0x18")]
	[Token(Token = "0x60006EE")]
	public bool IsKeyInIndex(Object[] key) { }

	[Address(RVA = "0x14A0B54", Offset = "0x14A0B54", Length = "0x18")]
	[Token(Token = "0x60006EF")]
	public bool IsKeyRecordInIndex(int record) { }

	[Address(RVA = "0x149EE70", Offset = "0x149EE70", Length = "0x58")]
	[Token(Token = "0x60006CC")]
	internal void ListChangedAdd(DataViewListener listener) { }

	[Address(RVA = "0x149EEC8", Offset = "0x149EEC8", Length = "0x58")]
	[Token(Token = "0x60006CD")]
	internal void ListChangedRemove(DataViewListener listener) { }

	[Address(RVA = "0x149FC74", Offset = "0x149FC74", Length = "0x12C")]
	[Token(Token = "0x60006F4")]
	private void MaintainDataView(ListChangedType changedType, int record, bool trackAddRemove) { }

	[Address(RVA = "0x149FDA0", Offset = "0x149FDA0", Length = "0x90")]
	[Token(Token = "0x60006F2")]
	private void OnListChanged(ListChangedType changedType, int index) { }

	[Address(RVA = "0x14A0B6C", Offset = "0x14A0B6C", Length = "0x98")]
	[Token(Token = "0x60006F1")]
	private void OnListChanged(ListChangedType changedType, int newIndex, int oldIndex) { }

	[Address(RVA = "0x14A088C", Offset = "0x14A088C", Length = "0x194")]
	[Token(Token = "0x60006F3")]
	private void OnListChanged(ListChangedEventArgs e) { }

	[Address(RVA = "0x14A0CE8", Offset = "0x14A0CE8", Length = "0xE0")]
	[Token(Token = "0x60006F6")]
	public void RecordChanged(int record) { }

	[Address(RVA = "0x14A0DC8", Offset = "0x14A0DC8", Length = "0x12C")]
	[Token(Token = "0x60006F7")]
	public void RecordChanged(int oldIndex, int newIndex) { }

	[Address(RVA = "0x14A0EF4", Offset = "0x14A0EF4", Length = "0x118")]
	[Token(Token = "0x60006F8")]
	public void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState) { }

	[Address(RVA = "0x14A100C", Offset = "0x14A100C", Length = "0x36C")]
	[Token(Token = "0x60006F9")]
	public void RecordStateChanged(int oldRecord, DataViewRowState oldOldState, DataViewRowState oldNewState, int newRecord, DataViewRowState newOldState, DataViewRowState newNewState) { }

	[Address(RVA = "0x149F0D0", Offset = "0x149F0D0", Length = "0x1B8")]
	[Token(Token = "0x60006D0")]
	public int RemoveRef() { }

	[Address(RVA = "0x14A0C0C", Offset = "0x14A0C0C", Length = "0xDC")]
	[Token(Token = "0x60006F5")]
	public void Reset() { }

}

