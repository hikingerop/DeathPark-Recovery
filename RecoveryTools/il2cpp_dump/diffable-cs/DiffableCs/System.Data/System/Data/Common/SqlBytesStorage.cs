namespace System.Data.Common;

[Token(Token = "0x20000D3")]
internal sealed class SqlBytesStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047C")]
	private SqlBytes[] _values; //Field offset: 0x50

	[Address(RVA = "0x1509B68", Offset = "0x1509B68", Length = "0xD4")]
	[Token(Token = "0x6000BA6")]
	public SqlBytesStorage(DataColumn column) { }

	[Address(RVA = "0x1509C3C", Offset = "0x1509C3C", Length = "0x220")]
	[Token(Token = "0x6000BA7")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1509E5C", Offset = "0x1509E5C", Length = "0x8")]
	[Token(Token = "0x6000BA8")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1509E64", Offset = "0x1509E64", Length = "0x8")]
	[Token(Token = "0x6000BA9")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x150A364", Offset = "0x150A364", Length = "0x250")]
	[Token(Token = "0x6000BB0")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150A0A0", Offset = "0x150A0A0", Length = "0x2C4")]
	[Token(Token = "0x6000BAF")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1509E6C", Offset = "0x1509E6C", Length = "0x3C")]
	[Token(Token = "0x6000BAA")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150A5FC", Offset = "0x150A5FC", Length = "0x100")]
	[Token(Token = "0x6000BB2")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1509EA8", Offset = "0x1509EA8", Length = "0x30")]
	[Token(Token = "0x6000BAB")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x150A5B4", Offset = "0x150A5B4", Length = "0x48")]
	[Token(Token = "0x6000BB1")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1509ED8", Offset = "0x1509ED8", Length = "0x38")]
	[Token(Token = "0x6000BAC")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1509F10", Offset = "0x1509F10", Length = "0xD8")]
	[Token(Token = "0x6000BAD")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1509FE8", Offset = "0x1509FE8", Length = "0xB8")]
	[Token(Token = "0x6000BAE")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150A6FC", Offset = "0x150A6FC", Length = "0x8C")]
	[Token(Token = "0x6000BB3")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

