namespace System.Data.Common;

[Token(Token = "0x20000D4")]
internal sealed class SqlCharsStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047D")]
	private SqlChars[] _values; //Field offset: 0x50

	[Address(RVA = "0x150A788", Offset = "0x150A788", Length = "0xD4")]
	[Token(Token = "0x6000BB4")]
	public SqlCharsStorage(DataColumn column) { }

	[Address(RVA = "0x150A85C", Offset = "0x150A85C", Length = "0x220")]
	[Token(Token = "0x6000BB5")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x150AA7C", Offset = "0x150AA7C", Length = "0x8")]
	[Token(Token = "0x6000BB6")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150AA84", Offset = "0x150AA84", Length = "0x8")]
	[Token(Token = "0x6000BB7")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x150AF90", Offset = "0x150AF90", Length = "0x250")]
	[Token(Token = "0x6000BBE")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150ACC0", Offset = "0x150ACC0", Length = "0x2D0")]
	[Token(Token = "0x6000BBD")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x150AA8C", Offset = "0x150AA8C", Length = "0x3C")]
	[Token(Token = "0x6000BB8")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150B228", Offset = "0x150B228", Length = "0x100")]
	[Token(Token = "0x6000BC0")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x150AAC8", Offset = "0x150AAC8", Length = "0x30")]
	[Token(Token = "0x6000BB9")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x150B1E0", Offset = "0x150B1E0", Length = "0x48")]
	[Token(Token = "0x6000BBF")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x150AAF8", Offset = "0x150AAF8", Length = "0x38")]
	[Token(Token = "0x6000BBA")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x150AB30", Offset = "0x150AB30", Length = "0xD8")]
	[Token(Token = "0x6000BBB")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x150AC08", Offset = "0x150AC08", Length = "0xB8")]
	[Token(Token = "0x6000BBC")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150B328", Offset = "0x150B328", Length = "0x8C")]
	[Token(Token = "0x6000BC1")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

