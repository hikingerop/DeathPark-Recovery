namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x2000080")]
internal sealed class RecordManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028E")]
	private readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400028F")]
	private int _lastFreeRecord; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000290")]
	private int _minimumCapacity; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000291")]
	private int _recordCapacity; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000292")]
	private readonly List<Int32> _freeRecordList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000293")]
	private DataRow[] _rows; //Field offset: 0x30

	[Token(Token = "0x170000FF")]
	internal DataRow Item
	{
		[Address(RVA = "0x149CE28", Offset = "0x149CE28", Length = "0x30")]
		[Token(Token = "0x60006AB")]
		internal get { } //Length: 48
		[Address(RVA = "0x149CB80", Offset = "0x149CB80", Length = "0x64")]
		[Token(Token = "0x60006AC")]
		internal set { } //Length: 100
	}

	[Token(Token = "0x170000FC")]
	internal int LastFreeRecord
	{
		[Address(RVA = "0x149C948", Offset = "0x149C948", Length = "0x8")]
		[Token(Token = "0x60006A1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FD")]
	internal int MinimumCapacity
	{
		[Address(RVA = "0x149C950", Offset = "0x149C950", Length = "0x8")]
		[Token(Token = "0x60006A2")]
		internal get { } //Length: 8
		[Address(RVA = "0x149C958", Offset = "0x149C958", Length = "0x40")]
		[Token(Token = "0x60006A3")]
		internal set { } //Length: 64
	}

	[Token(Token = "0x170000FE")]
	internal int RecordCapacity
	{
		[Address(RVA = "0x149C998", Offset = "0x149C998", Length = "0x8")]
		[Token(Token = "0x60006A4")]
		internal get { } //Length: 8
		[Address(RVA = "0x149C8B8", Offset = "0x149C8B8", Length = "0x90")]
		[Token(Token = "0x60006A5")]
		internal set { } //Length: 144
	}

	[Address(RVA = "0x149C6A0", Offset = "0x149C6A0", Length = "0xC4")]
	[Token(Token = "0x600069F")]
	internal RecordManager(DataTable table) { }

	[Address(RVA = "0x149CBE4", Offset = "0x149CBE4", Length = "0x244")]
	[Token(Token = "0x60006AA")]
	internal void Clear(bool clearAll) { }

	[Address(RVA = "0x149CE60", Offset = "0x149CE60", Length = "0x354")]
	[Token(Token = "0x60006AE")]
	internal int CopyRecord(DataTable src, int record, int copy) { }

	[Address(RVA = "0x149CA6C", Offset = "0x149CA6C", Length = "0x114")]
	[Token(Token = "0x60006A9")]
	internal void FreeRecord(ref int record) { }

	[Address(RVA = "0x149CE28", Offset = "0x149CE28", Length = "0x30")]
	[Token(Token = "0x60006AB")]
	internal DataRow get_Item(int record) { }

	[Address(RVA = "0x149C948", Offset = "0x149C948", Length = "0x8")]
	[Token(Token = "0x60006A1")]
	internal int get_LastFreeRecord() { }

	[Address(RVA = "0x149C950", Offset = "0x149C950", Length = "0x8")]
	[Token(Token = "0x60006A2")]
	internal int get_MinimumCapacity() { }

	[Address(RVA = "0x149C998", Offset = "0x149C998", Length = "0x8")]
	[Token(Token = "0x60006A4")]
	internal int get_RecordCapacity() { }

	[Address(RVA = "0x149C764", Offset = "0x149C764", Length = "0x10C")]
	[Token(Token = "0x60006A0")]
	private void GrowRecordCapacity() { }

	[Address(RVA = "0x149CE58", Offset = "0x149CE58", Length = "0x8")]
	[Token(Token = "0x60006AD")]
	internal int ImportRecord(DataTable src, int record) { }

	[Address(RVA = "0x149C870", Offset = "0x149C870", Length = "0x14")]
	[Token(Token = "0x60006A6")]
	internal static int NewCapacity(int capacity) { }

	[Address(RVA = "0x149C9A0", Offset = "0x149C9A0", Length = "0xCC")]
	[Token(Token = "0x60006A8")]
	internal int NewRecordBase() { }

	[Address(RVA = "0x149C884", Offset = "0x149C884", Length = "0x34")]
	[Token(Token = "0x60006A7")]
	private int NormalizedMinimumCapacity(int capacity) { }

	[Address(RVA = "0x149CB80", Offset = "0x149CB80", Length = "0x64")]
	[Token(Token = "0x60006AC")]
	internal void set_Item(int record, DataRow value) { }

	[Address(RVA = "0x149C958", Offset = "0x149C958", Length = "0x40")]
	[Token(Token = "0x60006A3")]
	internal void set_MinimumCapacity(int value) { }

	[Address(RVA = "0x149C8B8", Offset = "0x149C8B8", Length = "0x90")]
	[Token(Token = "0x60006A5")]
	internal void set_RecordCapacity(int value) { }

	[Address(RVA = "0x149D1B4", Offset = "0x149D1B4", Length = "0x20")]
	[Token(Token = "0x60006AF")]
	internal void SetRowCache(DataRow[] newRows) { }

}

