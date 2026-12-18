namespace System.Data.Common;

[Token(Token = "0x20000DC")]
internal sealed class SqlMoneyStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000485")]
	private SqlMoney[] _values; //Field offset: 0x50

	[Address(RVA = "0x1515A40", Offset = "0x1515A40", Length = "0x134")]
	[Token(Token = "0x6000C2B")]
	public SqlMoneyStorage(DataColumn column) { }

	[Address(RVA = "0x1515B74", Offset = "0x1515B74", Length = "0xF28")]
	[Token(Token = "0x6000C2C")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1516A9C", Offset = "0x1516A9C", Length = "0xA4")]
	[Token(Token = "0x6000C2D")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1516B40", Offset = "0x1516B40", Length = "0xBC")]
	[Token(Token = "0x6000C2E")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x151714C", Offset = "0x151714C", Length = "0x250")]
	[Token(Token = "0x6000C36")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1516BFC", Offset = "0x1516BFC", Length = "0x78")]
	[Token(Token = "0x6000C2F")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1516EAC", Offset = "0x1516EAC", Length = "0x2A0")]
	[Token(Token = "0x6000C35")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1516C74", Offset = "0x1516C74", Length = "0x3C")]
	[Token(Token = "0x6000C30")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15173E4", Offset = "0x15173E4", Length = "0x108")]
	[Token(Token = "0x6000C38")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1516CB0", Offset = "0x1516CB0", Length = "0x80")]
	[Token(Token = "0x6000C31")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x151739C", Offset = "0x151739C", Length = "0x48")]
	[Token(Token = "0x6000C37")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1516D30", Offset = "0x1516D30", Length = "0x7C")]
	[Token(Token = "0x6000C32")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1516DAC", Offset = "0x1516DAC", Length = "0x48")]
	[Token(Token = "0x6000C33")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1516DF4", Offset = "0x1516DF4", Length = "0xB8")]
	[Token(Token = "0x6000C34")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x15174EC", Offset = "0x15174EC", Length = "0x8C")]
	[Token(Token = "0x6000C39")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

