namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x200003B")]
public class DataRow
{
	[Token(Token = "0x4000142")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000134")]
	private readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000135")]
	private readonly DataColumnCollection _columns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000136")]
	internal int _oldRecord; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000137")]
	internal int _newRecord; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000138")]
	internal int _tempRecord; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000139")]
	internal long _rowID; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400013A")]
	internal DataRowAction _action; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400013B")]
	internal bool _inChangingEvent; //Field offset: 0x3C
	[FieldOffset(Offset = "0x3D")]
	[Token(Token = "0x400013C")]
	internal bool _inDeletingEvent; //Field offset: 0x3D
	[FieldOffset(Offset = "0x3E")]
	[Token(Token = "0x400013D")]
	internal bool _inCascade; //Field offset: 0x3E
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400013E")]
	private DataColumn _lastChangedColumn; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400013F")]
	private int _countColumnChange; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000140")]
	private DataError _error; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000141")]
	private int _rbTreeNodeId; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000143")]
	internal readonly int _objectID; //Field offset: 0x5C

	[Token(Token = "0x170000BC")]
	public bool HasErrors
	{
		[Address(RVA = "0x147DB98", Offset = "0x147DB98", Length = "0x40")]
		[Token(Token = "0x600044E")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170000B2")]
	internal bool HasPropertyChanged
	{
		[Address(RVA = "0x147C324", Offset = "0x147C324", Length = "0x10")]
		[Token(Token = "0x6000430")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170000B8")]
	public string Item
	{
		[Address(RVA = "0x147C8E8", Offset = "0x147C8E8", Length = "0x2C")]
		[Token(Token = "0x600043C")]
		 set { } //Length: 44
	}

	[Token(Token = "0x170000B9")]
	public object Item
	{
		[Address(RVA = "0x147C7DC", Offset = "0x147C7DC", Length = "0x3C")]
		[Token(Token = "0x600043D")]
		 get { } //Length: 60
		[Address(RVA = "0x147C97C", Offset = "0x147C97C", Length = "0x358")]
		[Token(Token = "0x600043E")]
		 set { } //Length: 856
	}

	[Token(Token = "0x170000BA")]
	public object Item
	{
		[Address(RVA = "0x147CFF4", Offset = "0x147CFF4", Length = "0x44")]
		[Token(Token = "0x600043F")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000BB")]
	public Object[] ItemArray
	{
		[Address(RVA = "0x147D098", Offset = "0x147D098", Length = "0x3EC")]
		[Token(Token = "0x6000440")]
		 set { } //Length: 1004
	}

	[Token(Token = "0x170000B1")]
	internal DataColumn LastChangedColumn
	{
		[Address(RVA = "0x147C2F4", Offset = "0x147C2F4", Length = "0x1C")]
		[Token(Token = "0x600042E")]
		internal get { } //Length: 28
		[Address(RVA = "0x147C310", Offset = "0x147C310", Length = "0x14")]
		[Token(Token = "0x600042F")]
		internal set { } //Length: 20
	}

	[Token(Token = "0x170000B3")]
	internal int RBTreeNodeId
	{
		[Address(RVA = "0x147C334", Offset = "0x147C334", Length = "0x8")]
		[Token(Token = "0x6000431")]
		internal get { } //Length: 8
		[Address(RVA = "0x147C33C", Offset = "0x147C33C", Length = "0xB8")]
		[Token(Token = "0x6000432")]
		internal set { } //Length: 184
	}

	[Token(Token = "0x170000B4")]
	public string RowError
	{
		[Address(RVA = "0x147C3F4", Offset = "0x147C3F4", Length = "0x28")]
		[Token(Token = "0x6000433")]
		 get { } //Length: 40
		[Address(RVA = "0x147C41C", Offset = "0x147C41C", Length = "0x168")]
		[Token(Token = "0x6000434")]
		 set { } //Length: 360
	}

	[Token(Token = "0x170000B5")]
	internal long rowID
	{
		[Address(RVA = "0x147C5D4", Offset = "0x147C5D4", Length = "0x8")]
		[Token(Token = "0x6000436")]
		internal get { } //Length: 8
		[Address(RVA = "0x147C5DC", Offset = "0x147C5DC", Length = "0x10")]
		[Token(Token = "0x6000437")]
		internal set { } //Length: 16
	}

	[Token(Token = "0x170000B6")]
	public DataRowState RowState
	{
		[Address(RVA = "0x147C5F8", Offset = "0x147C5F8", Length = "0x1E4")]
		[Token(Token = "0x6000438")]
		 get { } //Length: 484
	}

	[Token(Token = "0x170000B7")]
	public DataTable Table
	{
		[Address(RVA = "0x147C818", Offset = "0x147C818", Length = "0x8")]
		[Token(Token = "0x6000439")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x147C254", Offset = "0x147C254", Length = "0xA0")]
	[Token(Token = "0x600042D")]
	protected private DataRow(DataRowBuilder builder) { }

	[Address(RVA = "0x147D484", Offset = "0x147D484", Length = "0x35C")]
	[Token(Token = "0x6000441")]
	public void AcceptChanges() { }

	[Address(RVA = "0x147D7E0", Offset = "0x147D7E0", Length = "0x4")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x6000442")]
	public void BeginEdit() { }

	[Address(RVA = "0x147CDC0", Offset = "0x147CDC0", Length = "0xC4")]
	[Token(Token = "0x6000443")]
	private bool BeginEditInternal() { }

	[Address(RVA = "0x147CEBC", Offset = "0x147CEBC", Length = "0x5C")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x6000444")]
	public void CancelEdit() { }

	[Address(RVA = "0x147CCD4", Offset = "0x147CCD4", Length = "0x8C")]
	[Token(Token = "0x6000445")]
	private void CheckColumn(DataColumn column) { }

	[Address(RVA = "0x1478C84", Offset = "0x1478C84", Length = "0xD4")]
	[Token(Token = "0x600043A")]
	internal void CheckForLoops(DataRelation rel) { }

	[Address(RVA = "0x147D7E4", Offset = "0x147D7E4", Length = "0x38")]
	[Token(Token = "0x6000446")]
	internal void CheckInTable() { }

	[Address(RVA = "0x14744E8", Offset = "0x14744E8", Length = "0x28")]
	[Token(Token = "0x600044D")]
	internal void ClearError(DataColumn column) { }

	[Address(RVA = "0x147DB70", Offset = "0x147DB70", Length = "0x28")]
	[Token(Token = "0x600044C")]
	public void ClearErrors() { }

	[Address(RVA = "0x147F214", Offset = "0x147F214", Length = "0x2EC")]
	[Token(Token = "0x600046E")]
	internal int CopyValuesIntoStore(ArrayList storeList, ArrayList nullbitList, int storeIndex) { }

	[Address(RVA = "0x147D81C", Offset = "0x147D81C", Length = "0x60")]
	[Token(Token = "0x6000447")]
	public void Delete() { }

	[Address(RVA = "0x147CF18", Offset = "0x147CF18", Length = "0xDC")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x6000448")]
	public void EndEdit() { }

	[Address(RVA = "0x147DB98", Offset = "0x147DB98", Length = "0x40")]
	[Token(Token = "0x600044E")]
	public bool get_HasErrors() { }

	[Address(RVA = "0x147C324", Offset = "0x147C324", Length = "0x10")]
	[Token(Token = "0x6000430")]
	internal bool get_HasPropertyChanged() { }

	[Address(RVA = "0x147C7DC", Offset = "0x147C7DC", Length = "0x3C")]
	[Token(Token = "0x600043D")]
	public object get_Item(DataColumn column) { }

	[Address(RVA = "0x147CFF4", Offset = "0x147CFF4", Length = "0x44")]
	[Token(Token = "0x600043F")]
	public object get_Item(DataColumn column, DataRowVersion version) { }

	[Address(RVA = "0x147C2F4", Offset = "0x147C2F4", Length = "0x1C")]
	[Token(Token = "0x600042E")]
	internal DataColumn get_LastChangedColumn() { }

	[Address(RVA = "0x147C334", Offset = "0x147C334", Length = "0x8")]
	[Token(Token = "0x6000431")]
	internal int get_RBTreeNodeId() { }

	[Address(RVA = "0x147C3F4", Offset = "0x147C3F4", Length = "0x28")]
	[Token(Token = "0x6000433")]
	public string get_RowError() { }

	[Address(RVA = "0x147C5D4", Offset = "0x147C5D4", Length = "0x8")]
	[Token(Token = "0x6000436")]
	internal long get_rowID() { }

	[Address(RVA = "0x147C5F8", Offset = "0x147C5F8", Length = "0x1E4")]
	[Token(Token = "0x6000438")]
	public DataRowState get_RowState() { }

	[Address(RVA = "0x147C818", Offset = "0x147C818", Length = "0x8")]
	[Token(Token = "0x6000439")]
	public DataTable get_Table() { }

	[Address(RVA = "0x147DC8C", Offset = "0x147DC8C", Length = "0x128")]
	[Token(Token = "0x6000451")]
	public DataRow[] GetChildRows(DataRelation relation, DataRowVersion version) { }

	[Address(RVA = "0x147DC84", Offset = "0x147DC84", Length = "0x8")]
	[Token(Token = "0x6000450")]
	public DataRow[] GetChildRows(DataRelation relation) { }

	[Address(RVA = "0x147DAE0", Offset = "0x147DAE0", Length = "0x90")]
	[Token(Token = "0x600044B")]
	public string GetColumnError(DataColumn column) { }

	[Address(RVA = "0x147DBD8", Offset = "0x147DBD8", Length = "0xAC")]
	[Token(Token = "0x600044F")]
	public DataColumn[] GetColumnsInError() { }

	[Address(RVA = "0x147E0BC", Offset = "0x147E0BC", Length = "0x8")]
	[Token(Token = "0x6000458")]
	internal Object[] GetColumnValues(DataColumn[] columns) { }

	[Address(RVA = "0x147E0C4", Offset = "0x147E0C4", Length = "0x44")]
	[Token(Token = "0x6000459")]
	internal Object[] GetColumnValues(DataColumn[] columns, DataRowVersion version) { }

	[Address(RVA = "0x147E124", Offset = "0x147E124", Length = "0x38")]
	[Token(Token = "0x600045C")]
	internal int GetCurrentRecordNo() { }

	[Address(RVA = "0x147C914", Offset = "0x147C914", Length = "0x68")]
	[Token(Token = "0x6000452")]
	internal DataColumn GetDataColumn(string columnName) { }

	[Address(RVA = "0x147CD60", Offset = "0x147CD60", Length = "0x60")]
	[Token(Token = "0x600045D")]
	internal int GetDefaultRecord() { }

	[Address(RVA = "0x147E194", Offset = "0x147E194", Length = "0x30")]
	[Token(Token = "0x6000461")]
	internal DataRowVersion GetDefaultRowVersion(DataViewRowState viewState) { }

	[Address(RVA = "0x147E108", Offset = "0x147E108", Length = "0x1C")]
	[Token(Token = "0x600045A")]
	internal Object[] GetKeyValues(DataKey key) { }

	[Address(RVA = "0x1476DB0", Offset = "0x1476DB0", Length = "0x20")]
	[Token(Token = "0x600045B")]
	internal Object[] GetKeyValues(DataKey key, DataRowVersion version) { }

	[Address(RVA = "0x147C820", Offset = "0x147C820", Length = "0xC8")]
	[Token(Token = "0x600043B")]
	internal int GetNestedParentCount() { }

	[Address(RVA = "0x147DED0", Offset = "0x147DED0", Length = "0xBC")]
	[Token(Token = "0x6000455")]
	internal DataRow GetNestedParentRow(DataRowVersion version) { }

	[Address(RVA = "0x147E15C", Offset = "0x147E15C", Length = "0x38")]
	[Token(Token = "0x600045E")]
	internal int GetOriginalRecordNo() { }

	[Address(RVA = "0x1478D58", Offset = "0x1478D58", Length = "0x8")]
	[Token(Token = "0x6000453")]
	public DataRow GetParentRow(DataRelation relation) { }

	[Address(RVA = "0x147DDB4", Offset = "0x147DDB4", Length = "0x11C")]
	[Token(Token = "0x6000454")]
	public DataRow GetParentRow(DataRelation relation, DataRowVersion version) { }

	[Address(RVA = "0x147DF8C", Offset = "0x147DF8C", Length = "0x8")]
	[Token(Token = "0x6000456")]
	public DataRow[] GetParentRows(DataRelation relation) { }

	[Address(RVA = "0x147DF94", Offset = "0x147DF94", Length = "0x128")]
	[Token(Token = "0x6000457")]
	public DataRow[] GetParentRows(DataRelation relation, DataRowVersion version) { }

	[Address(RVA = "0x147CE84", Offset = "0x147CE84", Length = "0x38")]
	[Token(Token = "0x600045F")]
	private int GetProposedRecordNo() { }

	[Address(RVA = "0x147D038", Offset = "0x147D038", Length = "0x60")]
	[Token(Token = "0x6000460")]
	internal int GetRecordFromVersion(DataRowVersion version) { }

	[Address(RVA = "0x147E1C4", Offset = "0x147E1C4", Length = "0x58")]
	[Token(Token = "0x6000462")]
	internal DataViewRowState GetRecordState(int record) { }

	[Address(RVA = "0x147E21C", Offset = "0x147E21C", Length = "0xC")]
	[Token(Token = "0x6000463")]
	internal bool HasKeyChanged(DataKey key) { }

	[Address(RVA = "0x147E228", Offset = "0x147E228", Length = "0x84")]
	[Token(Token = "0x6000464")]
	internal bool HasKeyChanged(DataKey key, DataRowVersion version1, DataRowVersion version2) { }

	[Address(RVA = "0x1476FBC", Offset = "0x1476FBC", Length = "0x84")]
	[Token(Token = "0x6000465")]
	public bool HasVersion(DataRowVersion version) { }

	[Address(RVA = "0x147E2AC", Offset = "0x147E2AC", Length = "0xC")]
	[Token(Token = "0x6000466")]
	internal bool HaveValuesChanged(DataColumn[] columns) { }

	[Address(RVA = "0x147E2B8", Offset = "0x147E2B8", Length = "0xA0")]
	[Token(Token = "0x6000467")]
	internal bool HaveValuesChanged(DataColumn[] columns, DataRowVersion version1, DataRowVersion version2) { }

	[Address(RVA = "0x147E358", Offset = "0x147E358", Length = "0x5CC")]
	[Token(Token = "0x6000468")]
	public void RejectChanges() { }

	[Address(RVA = "0x147C5EC", Offset = "0x147C5EC", Length = "0xC")]
	[Token(Token = "0x6000469")]
	internal void ResetLastChangedColumn() { }

	[Address(RVA = "0x147C584", Offset = "0x147C584", Length = "0x50")]
	[Token(Token = "0x6000435")]
	private void RowErrorChanged() { }

	[Address(RVA = "0x147C8E8", Offset = "0x147C8E8", Length = "0x2C")]
	[Token(Token = "0x600043C")]
	public void set_Item(string columnName, object value) { }

	[Address(RVA = "0x147C97C", Offset = "0x147C97C", Length = "0x358")]
	[Token(Token = "0x600043E")]
	public void set_Item(DataColumn column, object value) { }

	[Address(RVA = "0x147D098", Offset = "0x147D098", Length = "0x3EC")]
	[Token(Token = "0x6000440")]
	public void set_ItemArray(Object[] value) { }

	[Address(RVA = "0x147C310", Offset = "0x147C310", Length = "0x14")]
	[Token(Token = "0x600042F")]
	internal void set_LastChangedColumn(DataColumn value) { }

	[Address(RVA = "0x147C33C", Offset = "0x147C33C", Length = "0xB8")]
	[Token(Token = "0x6000432")]
	internal void set_RBTreeNodeId(int value) { }

	[Address(RVA = "0x147C41C", Offset = "0x147C41C", Length = "0x168")]
	[Token(Token = "0x6000434")]
	public void set_RowError(string value) { }

	[Address(RVA = "0x147C5DC", Offset = "0x147C5DC", Length = "0x10")]
	[Token(Token = "0x6000437")]
	internal void set_rowID(long value) { }

	[Address(RVA = "0x147D8E0", Offset = "0x147D8E0", Length = "0x200")]
	[Token(Token = "0x600044A")]
	public void SetColumnError(DataColumn column, string error) { }

	[Address(RVA = "0x147D87C", Offset = "0x147D87C", Length = "0x64")]
	[Token(Token = "0x6000449")]
	public void SetColumnError(int columnIndex, string error) { }

	[Address(RVA = "0x147E924", Offset = "0x147E924", Length = "0x118")]
	[Token(Token = "0x600046A")]
	internal void SetKeyValues(DataKey key, Object[] keyValues) { }

	[Address(RVA = "0x147EA3C", Offset = "0x147EA3C", Length = "0x3C0")]
	[Token(Token = "0x600046B")]
	internal void SetNestedParentRow(DataRow parentRow, bool setNonNested) { }

	[Address(RVA = "0x147F0A8", Offset = "0x147F0A8", Length = "0x16C")]
	[Token(Token = "0x600046D")]
	internal void SetParentRowToDBNull(DataRelation relation) { }

	[Address(RVA = "0x147EDFC", Offset = "0x147EDFC", Length = "0x2AC")]
	[Token(Token = "0x600046C")]
	internal void SetParentRowToDBNull() { }

}

