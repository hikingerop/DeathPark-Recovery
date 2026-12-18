namespace System.Data;

[DefaultEvent("PositionChanged")]
[DefaultMember("Item")]
[DefaultProperty("Table")]
[Token(Token = "0x200004F")]
public class DataView : MarshalByValueComponent, IBindingList, IList, ICollection, IEnumerable
{
	[Token(Token = "0x2000050")]
	private sealed class DataRowReferenceComparer : IEqualityComparer<DataRow>
	{
		[Token(Token = "0x4000190")]
		internal static readonly DataRowReferenceComparer s_default; //Field offset: 0x0

		[Address(RVA = "0x148606C", Offset = "0x148606C", Length = "0x5C")]
		[Token(Token = "0x6000505")]
		private static DataRowReferenceComparer() { }

		[Address(RVA = "0x1486044", Offset = "0x1486044", Length = "0x8")]
		[Token(Token = "0x6000502")]
		private DataRowReferenceComparer() { }

		[Address(RVA = "0x148604C", Offset = "0x148604C", Length = "0xC")]
		[Token(Token = "0x6000503")]
		public override bool Equals(DataRow x, DataRow y) { }

		[Address(RVA = "0x1486058", Offset = "0x1486058", Length = "0x14")]
		[Token(Token = "0x6000504")]
		public override int GetHashCode(DataRow obj) { }

	}

	[Token(Token = "0x4000188")]
	internal static ListChangedEventArgs s_resetEventArgs; //Field offset: 0x0
	[Token(Token = "0x400018E")]
	private static int s_objectTypeCount; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000176")]
	private DataViewManager _dataViewManager; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000177")]
	private DataTable _table; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000178")]
	private bool _locked; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000179")]
	private Index _index; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400017A")]
	private Dictionary<String, Index> _findIndexes; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400017B")]
	private string _sort; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400017C")]
	private Comparison<DataRow> _comparison; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400017D")]
	private IFilter _rowFilter; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400017E")]
	private DataViewRowState _recordStates; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400017F")]
	private bool _shouldOpen; //Field offset: 0x64
	[FieldOffset(Offset = "0x65")]
	[Token(Token = "0x4000180")]
	private bool _open; //Field offset: 0x65
	[FieldOffset(Offset = "0x66")]
	[Token(Token = "0x4000181")]
	private bool _allowNew; //Field offset: 0x66
	[FieldOffset(Offset = "0x67")]
	[Token(Token = "0x4000182")]
	private bool _allowEdit; //Field offset: 0x67
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000183")]
	private bool _allowDelete; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x4000184")]
	private bool _applyDefaultSort; //Field offset: 0x69
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000185")]
	internal DataRow _addNewRow; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000186")]
	private ListChangedEventArgs _addNewMoved; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000187")]
	private ListChangedEventHandler _onListChanged; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000189")]
	private DataViewRowState _delayedRecordStates; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400018A")]
	private bool _fEndInitInProgress; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400018B")]
	private Dictionary<DataRow, DataRowView> _rowViewCache; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400018C")]
	private readonly Dictionary<DataRow, DataRowView> _rowViewBuffer; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400018D")]
	private DataViewListener _dvListener; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400018F")]
	private readonly int _objectID; //Field offset: 0xA8

	[DefaultValue(True)]
	[Token(Token = "0x170000C8")]
	public bool AllowDelete
	{
		[Address(RVA = "0x148325C", Offset = "0x148325C", Length = "0x8")]
		[Token(Token = "0x60004C7")]
		 get { } //Length: 8
	}

	[DefaultValue(True)]
	[Token(Token = "0x170000C9")]
	public bool AllowNew
	{
		[Address(RVA = "0x1483264", Offset = "0x1483264", Length = "0x8")]
		[Token(Token = "0x60004C8")]
		 get { } //Length: 8
	}

	[Browsable(False)]
	[Token(Token = "0x170000CA")]
	public override int Count
	{
		[Address(RVA = "0x148326C", Offset = "0x148326C", Length = "0x50")]
		[Token(Token = "0x60004C9")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000CB")]
	private int CountFromIndex
	{
		[Address(RVA = "0x14832BC", Offset = "0x14832BC", Length = "0x1C")]
		[Token(Token = "0x60004CA")]
		private get { } //Length: 28
	}

	[Browsable(False)]
	[Token(Token = "0x170000CC")]
	public DataViewManager DataViewManager
	{
		[Address(RVA = "0x14832D8", Offset = "0x14832D8", Length = "0x8")]
		[Token(Token = "0x60004CB")]
		 get { } //Length: 8
	}

	[Browsable(False)]
	[Token(Token = "0x170000CD")]
	protected bool IsOpen
	{
		[Address(RVA = "0x14832E0", Offset = "0x14832E0", Length = "0x8")]
		[Token(Token = "0x60004CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000D5")]
	public DataRowView Item
	{
		[Address(RVA = "0x148337C", Offset = "0x148337C", Length = "0x1C")]
		[Token(Token = "0x60004D5")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000D8")]
	internal int ObjectID
	{
		[Address(RVA = "0x1485FC4", Offset = "0x1485FC4", Length = "0x8")]
		[Token(Token = "0x6000500")]
		internal get { } //Length: 8
	}

	[DefaultValue(DataViewRowState::CurrentRows (22))]
	[Token(Token = "0x170000CF")]
	public DataViewRowState RowStateFilter
	{
		[Address(RVA = "0x14832F0", Offset = "0x14832F0", Length = "0x8")]
		[Token(Token = "0x60004CE")]
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x170000D0")]
	public string Sort
	{
		[Address(RVA = "0x14832F8", Offset = "0x14832F8", Length = "0x54")]
		[Token(Token = "0x60004CF")]
		 get { } //Length: 84
	}

	[Token(Token = "0x170000D1")]
	internal Comparison<DataRow> SortComparison
	{
		[Address(RVA = "0x148334C", Offset = "0x148334C", Length = "0x8")]
		[Token(Token = "0x60004D0")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000CE")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x14832E8", Offset = "0x14832E8", Length = "0x8")]
		[Token(Token = "0x60004CD")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000D2")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1483354", Offset = "0x1483354", Length = "0x4")]
		[Token(Token = "0x60004D1")]
		private get { } //Length: 4
	}

	[Token(Token = "0x170000D7")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x148412C", Offset = "0x148412C", Length = "0x8")]
		[Token(Token = "0x60004E1")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000D6")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x1484124", Offset = "0x1484124", Length = "0x8")]
		[Token(Token = "0x60004E0")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000D4")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x1483360", Offset = "0x1483360", Length = "0x1C")]
		[Token(Token = "0x60004D3")]
		private get { } //Length: 28
		[Address(RVA = "0x1483398", Offset = "0x1483398", Length = "0x28")]
		[Token(Token = "0x60004D4")]
		private set { } //Length: 40
	}

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x170000D3")]
	[TypeConverter(typeof(DataTableTypeConverter))]
	public DataTable Table
	{
		[Address(RVA = "0x1483358", Offset = "0x1483358", Length = "0x8")]
		[Token(Token = "0x60004D2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1485FCC", Offset = "0x1485FCC", Length = "0x78")]
	[Token(Token = "0x6000501")]
	private static DataView() { }

	[Address(RVA = "0x1482D50", Offset = "0x1482D50", Length = "0x2B4")]
	[Token(Token = "0x60004C6")]
	internal DataView(DataTable table, bool locked) { }

	[Address(RVA = "0x14834C8", Offset = "0x14834C8", Length = "0x2BC")]
	[Token(Token = "0x60004D6")]
	public override DataRowView AddNew() { }

	[Address(RVA = "0x1483784", Offset = "0x1483784", Length = "0x34")]
	[Token(Token = "0x60004D7")]
	private void CheckOpen() { }

	[Address(RVA = "0x1485984", Offset = "0x1485984", Length = "0x210")]
	[Token(Token = "0x60004FC")]
	internal void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x1483890", Offset = "0x1483890", Length = "0x38")]
	[Token(Token = "0x60004D8")]
	protected void Close() { }

	[Address(RVA = "0x1485DA4", Offset = "0x1485DA4", Length = "0x210")]
	[Token(Token = "0x60004FE")]
	protected override void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x1485FB4", Offset = "0x1485FB4", Length = "0x10")]
	[Token(Token = "0x60004FF")]
	internal void ColumnCollectionChangedInternal(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x1483AE0", Offset = "0x1483AE0", Length = "0x218")]
	[Token(Token = "0x60004DA")]
	private void CopyTo(DataRowView[] array, int index) { }

	[Address(RVA = "0x14838E4", Offset = "0x14838E4", Length = "0x1C8")]
	[Token(Token = "0x60004D9")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1483D14", Offset = "0x1483D14", Length = "0x1B4")]
	[Token(Token = "0x60004DC")]
	internal void Delete(DataRow row) { }

	[Address(RVA = "0x1483CF8", Offset = "0x1483CF8", Length = "0x1C")]
	[Token(Token = "0x60004DB")]
	public void Delete(int index) { }

	[Address(RVA = "0x1484074", Offset = "0x1484074", Length = "0x34")]
	[Token(Token = "0x60004DD")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1483EC8", Offset = "0x1483EC8", Length = "0x1AC")]
	[Token(Token = "0x60004DE")]
	internal void FinishAddNew(bool success) { }

	[Address(RVA = "0x148325C", Offset = "0x148325C", Length = "0x8")]
	[Token(Token = "0x60004C7")]
	public bool get_AllowDelete() { }

	[Address(RVA = "0x1483264", Offset = "0x1483264", Length = "0x8")]
	[Token(Token = "0x60004C8")]
	public bool get_AllowNew() { }

	[Address(RVA = "0x148326C", Offset = "0x148326C", Length = "0x50")]
	[Token(Token = "0x60004C9")]
	public override int get_Count() { }

	[Address(RVA = "0x14832BC", Offset = "0x14832BC", Length = "0x1C")]
	[Token(Token = "0x60004CA")]
	private int get_CountFromIndex() { }

	[Address(RVA = "0x14832D8", Offset = "0x14832D8", Length = "0x8")]
	[Token(Token = "0x60004CB")]
	public DataViewManager get_DataViewManager() { }

	[Address(RVA = "0x14832E0", Offset = "0x14832E0", Length = "0x8")]
	[Token(Token = "0x60004CC")]
	protected bool get_IsOpen() { }

	[Address(RVA = "0x148337C", Offset = "0x148337C", Length = "0x1C")]
	[Token(Token = "0x60004D5")]
	public DataRowView get_Item(int recordIndex) { }

	[Address(RVA = "0x1485FC4", Offset = "0x1485FC4", Length = "0x8")]
	[Token(Token = "0x6000500")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x14832F0", Offset = "0x14832F0", Length = "0x8")]
	[Token(Token = "0x60004CE")]
	public DataViewRowState get_RowStateFilter() { }

	[Address(RVA = "0x14832F8", Offset = "0x14832F8", Length = "0x54")]
	[Token(Token = "0x60004CF")]
	public string get_Sort() { }

	[Address(RVA = "0x148334C", Offset = "0x148334C", Length = "0x8")]
	[Token(Token = "0x60004D0")]
	internal Comparison<DataRow> get_SortComparison() { }

	[Address(RVA = "0x1483358", Offset = "0x1483358", Length = "0x8")]
	[Token(Token = "0x60004D2")]
	public DataTable get_Table() { }

	[Address(RVA = "0x14840A8", Offset = "0x14840A8", Length = "0x7C")]
	[Token(Token = "0x60004DF")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1484478", Offset = "0x1484478", Length = "0x8")]
	[Token(Token = "0x60004EB")]
	internal override IFilter GetFilter() { }

	[Address(RVA = "0x1484480", Offset = "0x1484480", Length = "0x88")]
	[Token(Token = "0x60004EC")]
	private int GetRecord(int recordIndex) { }

	[Address(RVA = "0x14833C0", Offset = "0x14833C0", Length = "0x9C")]
	[Token(Token = "0x60004ED")]
	internal DataRow GetRow(int index) { }

	[Address(RVA = "0x148345C", Offset = "0x148345C", Length = "0x6C")]
	[Token(Token = "0x60004EF")]
	private DataRowView GetRowView(DataRow dr) { }

	[Address(RVA = "0x1483AAC", Offset = "0x1483AAC", Length = "0x34")]
	[Token(Token = "0x60004EE")]
	private DataRowView GetRowView(int record) { }

	[Address(RVA = "0x1484508", Offset = "0x1484508", Length = "0x90")]
	[Token(Token = "0x60004F0")]
	protected override void IndexListChanged(object sender, ListChangedEventArgs e) { }

	[Address(RVA = "0x1484598", Offset = "0x1484598", Length = "0xB0")]
	[Token(Token = "0x60004F1")]
	internal void IndexListChangedInternal(ListChangedEventArgs e) { }

	[Address(RVA = "0x14837B8", Offset = "0x14837B8", Length = "0xD8")]
	[Token(Token = "0x60004E6")]
	internal int IndexOf(DataRowView rowview) { }

	[Address(RVA = "0x14842BC", Offset = "0x14842BC", Length = "0x58")]
	[Token(Token = "0x60004E7")]
	private int IndexOfDataRowView(DataRowView rowview) { }

	[Address(RVA = "0x1484648", Offset = "0x1484648", Length = "0x268")]
	[Token(Token = "0x60004F2")]
	internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove) { }

	[Address(RVA = "0x1484B60", Offset = "0x1484B60", Length = "0x36C")]
	[Token(Token = "0x60004F3")]
	protected override void OnListChanged(ListChangedEventArgs e) { }

	[Address(RVA = "0x1485B94", Offset = "0x1485B94", Length = "0x210")]
	[Token(Token = "0x60004FD")]
	internal void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x1484ECC", Offset = "0x1484ECC", Length = "0x24")]
	[Token(Token = "0x60004F4")]
	protected void Reset() { }

	[Address(RVA = "0x14848B0", Offset = "0x14848B0", Length = "0x2B0")]
	[Token(Token = "0x60004F5")]
	internal void ResetRowViewCache() { }

	[Address(RVA = "0x1484EF0", Offset = "0x1484EF0", Length = "0x248")]
	[Token(Token = "0x60004F6")]
	internal void SetDataViewManager(DataViewManager dataViewManager) { }

	[Address(RVA = "0x1485140", Offset = "0x1485140", Length = "0x8")]
	[Token(Token = "0x60004F7")]
	internal override void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }

	[Address(RVA = "0x1485148", Offset = "0x1485148", Length = "0x340")]
	[Token(Token = "0x60004F8")]
	internal void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent) { }

	[Address(RVA = "0x14832E8", Offset = "0x14832E8", Length = "0x8")]
	[Token(Token = "0x60004CD")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1483354", Offset = "0x1483354", Length = "0x4")]
	[Token(Token = "0x60004D1")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1484134", Offset = "0x1484134", Length = "0x54")]
	[Token(Token = "0x60004E2")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x1484188", Offset = "0x1484188", Length = "0x28")]
	[Token(Token = "0x60004E3")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x14841B0", Offset = "0x14841B0", Length = "0x8C")]
	[Token(Token = "0x60004E4")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x148412C", Offset = "0x148412C", Length = "0x8")]
	[Token(Token = "0x60004E1")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x1484124", Offset = "0x1484124", Length = "0x8")]
	[Token(Token = "0x60004E0")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x1483360", Offset = "0x1483360", Length = "0x1C")]
	[Token(Token = "0x60004D3")]
	private override object System.Collections.IList.get_Item(int recordIndex) { }

	[Address(RVA = "0x148423C", Offset = "0x148423C", Length = "0x80")]
	[Token(Token = "0x60004E5")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x1484314", Offset = "0x1484314", Length = "0x28")]
	[Token(Token = "0x60004E8")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x148433C", Offset = "0x148433C", Length = "0x120")]
	[Token(Token = "0x60004E9")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x148445C", Offset = "0x148445C", Length = "0x1C")]
	[Token(Token = "0x60004EA")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x1483398", Offset = "0x1483398", Length = "0x28")]
	[Token(Token = "0x60004D4")]
	private override void System.Collections.IList.set_Item(int recordIndex, object value) { }

	[Address(RVA = "0x14838C8", Offset = "0x14838C8", Length = "0x14")]
	[Token(Token = "0x60004F9")]
	protected void UpdateIndex() { }

	[Address(RVA = "0x1485794", Offset = "0x1485794", Length = "0x8")]
	[Token(Token = "0x60004FA")]
	protected override void UpdateIndex(bool force) { }

	[Address(RVA = "0x1485488", Offset = "0x1485488", Length = "0x30C")]
	[Token(Token = "0x60004FB")]
	internal void UpdateIndex(bool force, bool fireEvent) { }

}

