namespace System.Data;

[Token(Token = "0x2000054")]
[TypeConverter(typeof(ExpandableObjectConverter))]
public class DataViewSetting
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A1")]
	private DataViewManager _dataViewManager; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A2")]
	private DataTable _table; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A3")]
	private string _sort; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A4")]
	private string _rowFilter; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001A5")]
	private DataViewRowState _rowStateFilter; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001A6")]
	private bool _applyDefaultSort; //Field offset: 0x34

	[Token(Token = "0x170000DA")]
	public bool ApplyDefaultSort
	{
		[Address(RVA = "0x14869B4", Offset = "0x14869B4", Length = "0x8")]
		[Token(Token = "0x6000516")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DB")]
	public string RowFilter
	{
		[Address(RVA = "0x14869E4", Offset = "0x14869E4", Length = "0x8")]
		[Token(Token = "0x6000519")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DC")]
	public DataViewRowState RowStateFilter
	{
		[Address(RVA = "0x14869EC", Offset = "0x14869EC", Length = "0x8")]
		[Token(Token = "0x600051A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DD")]
	public string Sort
	{
		[Address(RVA = "0x14869F4", Offset = "0x14869F4", Length = "0x8")]
		[Token(Token = "0x600051B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x148698C", Offset = "0x148698C", Length = "0x28")]
	[Token(Token = "0x6000515")]
	internal DataViewSetting() { }

	[Address(RVA = "0x14869B4", Offset = "0x14869B4", Length = "0x8")]
	[Token(Token = "0x6000516")]
	public bool get_ApplyDefaultSort() { }

	[Address(RVA = "0x14869E4", Offset = "0x14869E4", Length = "0x8")]
	[Token(Token = "0x6000519")]
	public string get_RowFilter() { }

	[Address(RVA = "0x14869EC", Offset = "0x14869EC", Length = "0x8")]
	[Token(Token = "0x600051A")]
	public DataViewRowState get_RowStateFilter() { }

	[Address(RVA = "0x14869F4", Offset = "0x14869F4", Length = "0x8")]
	[Token(Token = "0x600051B")]
	public string get_Sort() { }

	[Address(RVA = "0x14869D0", Offset = "0x14869D0", Length = "0x14")]
	[Token(Token = "0x6000518")]
	internal void SetDataTable(DataTable table) { }

	[Address(RVA = "0x14869BC", Offset = "0x14869BC", Length = "0x14")]
	[Token(Token = "0x6000517")]
	internal void SetDataViewManager(DataViewManager dataViewManager) { }

}

