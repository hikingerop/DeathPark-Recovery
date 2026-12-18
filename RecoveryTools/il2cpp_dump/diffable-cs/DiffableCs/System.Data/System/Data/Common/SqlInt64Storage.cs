namespace System.Data.Common;

[Token(Token = "0x20000DB")]
internal sealed class SqlInt64Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000484")]
	private SqlInt64[] _values; //Field offset: 0x50

	[Address(RVA = "0x1513F58", Offset = "0x1513F58", Length = "0x134")]
	[Token(Token = "0x6000C1C")]
	public SqlInt64Storage(DataColumn column) { }

	[Address(RVA = "0x151408C", Offset = "0x151408C", Length = "0xED8")]
	[Token(Token = "0x6000C1D")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1514F64", Offset = "0x1514F64", Length = "0xA4")]
	[Token(Token = "0x6000C1E")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1515008", Offset = "0x1515008", Length = "0xBC")]
	[Token(Token = "0x6000C1F")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1515614", Offset = "0x1515614", Length = "0x250")]
	[Token(Token = "0x6000C27")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x15150C4", Offset = "0x15150C4", Length = "0x78")]
	[Token(Token = "0x6000C20")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1515374", Offset = "0x1515374", Length = "0x2A0")]
	[Token(Token = "0x6000C26")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151513C", Offset = "0x151513C", Length = "0x3C")]
	[Token(Token = "0x6000C21")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15158AC", Offset = "0x15158AC", Length = "0x108")]
	[Token(Token = "0x6000C29")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1515178", Offset = "0x1515178", Length = "0x80")]
	[Token(Token = "0x6000C22")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1515864", Offset = "0x1515864", Length = "0x48")]
	[Token(Token = "0x6000C28")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x15151F8", Offset = "0x15151F8", Length = "0x7C")]
	[Token(Token = "0x6000C23")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1515274", Offset = "0x1515274", Length = "0x48")]
	[Token(Token = "0x6000C24")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x15152BC", Offset = "0x15152BC", Length = "0xB8")]
	[Token(Token = "0x6000C25")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x15159B4", Offset = "0x15159B4", Length = "0x8C")]
	[Token(Token = "0x6000C2A")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

