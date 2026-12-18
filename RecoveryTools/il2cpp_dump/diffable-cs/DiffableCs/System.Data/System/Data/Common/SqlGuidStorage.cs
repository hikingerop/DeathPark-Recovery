namespace System.Data.Common;

[Token(Token = "0x20000D8")]
internal sealed class SqlGuidStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000481")]
	private SqlGuid[] _values; //Field offset: 0x50

	[Address(RVA = "0x150FC14", Offset = "0x150FC14", Length = "0x134")]
	[Token(Token = "0x6000BEF")]
	public SqlGuidStorage(DataColumn column) { }

	[Address(RVA = "0x150FD48", Offset = "0x150FD48", Length = "0x260")]
	[Token(Token = "0x6000BF0")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x150FFA8", Offset = "0x150FFA8", Length = "0xA0")]
	[Token(Token = "0x6000BF1")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1510048", Offset = "0x1510048", Length = "0xBC")]
	[Token(Token = "0x6000BF2")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1510654", Offset = "0x1510654", Length = "0x250")]
	[Token(Token = "0x6000BFA")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1510104", Offset = "0x1510104", Length = "0x78")]
	[Token(Token = "0x6000BF3")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x15103B4", Offset = "0x15103B4", Length = "0x2A0")]
	[Token(Token = "0x6000BF9")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151017C", Offset = "0x151017C", Length = "0x3C")]
	[Token(Token = "0x6000BF4")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15108EC", Offset = "0x15108EC", Length = "0x100")]
	[Token(Token = "0x6000BFC")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x15101B8", Offset = "0x15101B8", Length = "0x80")]
	[Token(Token = "0x6000BF5")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x15108A4", Offset = "0x15108A4", Length = "0x48")]
	[Token(Token = "0x6000BFB")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1510238", Offset = "0x1510238", Length = "0x7C")]
	[Token(Token = "0x6000BF6")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x15102B4", Offset = "0x15102B4", Length = "0x48")]
	[Token(Token = "0x6000BF7")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x15102FC", Offset = "0x15102FC", Length = "0xB8")]
	[Token(Token = "0x6000BF8")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x15109EC", Offset = "0x15109EC", Length = "0x8C")]
	[Token(Token = "0x6000BFD")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

