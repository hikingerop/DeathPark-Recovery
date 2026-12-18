namespace System.Data.Common;

[Token(Token = "0x20000D6")]
internal sealed class SqlDecimalStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047F")]
	private SqlDecimal[] _values; //Field offset: 0x50

	[Address(RVA = "0x150C660", Offset = "0x150C660", Length = "0x144")]
	[Token(Token = "0x6000BD1")]
	public SqlDecimalStorage(DataColumn column) { }

	[Address(RVA = "0x150C7A4", Offset = "0x150C7A4", Length = "0xF4C")]
	[Token(Token = "0x6000BD2")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x150D6F0", Offset = "0x150D6F0", Length = "0xD8")]
	[Token(Token = "0x6000BD3")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150D7C8", Offset = "0x150D7C8", Length = "0xD8")]
	[Token(Token = "0x6000BD4")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x150DE58", Offset = "0x150DE58", Length = "0x250")]
	[Token(Token = "0x6000BDC")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150D8A0", Offset = "0x150D8A0", Length = "0x84")]
	[Token(Token = "0x6000BD5")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x150DBA8", Offset = "0x150DBA8", Length = "0x2B0")]
	[Token(Token = "0x6000BDB")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x150D924", Offset = "0x150D924", Length = "0x50")]
	[Token(Token = "0x6000BD6")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150E0F0", Offset = "0x150E0F0", Length = "0x124")]
	[Token(Token = "0x6000BDE")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x150D974", Offset = "0x150D974", Length = "0x94")]
	[Token(Token = "0x6000BD7")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x150E0A8", Offset = "0x150E0A8", Length = "0x48")]
	[Token(Token = "0x6000BDD")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x150DA08", Offset = "0x150DA08", Length = "0x80")]
	[Token(Token = "0x6000BD8")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x150DA88", Offset = "0x150DA88", Length = "0x68")]
	[Token(Token = "0x6000BD9")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x150DAF0", Offset = "0x150DAF0", Length = "0xB8")]
	[Token(Token = "0x6000BDA")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150E214", Offset = "0x150E214", Length = "0x8C")]
	[Token(Token = "0x6000BDF")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

