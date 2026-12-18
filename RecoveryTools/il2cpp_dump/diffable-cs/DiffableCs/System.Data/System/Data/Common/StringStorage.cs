namespace System.Data.Common;

[Token(Token = "0x20000E3")]
internal sealed class StringStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400048F")]
	private String[] _values; //Field offset: 0x50

	[Address(RVA = "0x151DAB4", Offset = "0x151DAB4", Length = "0xB0")]
	[Token(Token = "0x6000C8C")]
	public StringStorage(DataColumn column) { }

	[Address(RVA = "0x151DB64", Offset = "0x151DB64", Length = "0x2CC")]
	[Token(Token = "0x6000C8D")]
	public virtual object Aggregate(Int32[] recordNos, AggregateType kind) { }

	[Address(RVA = "0x151DE30", Offset = "0x151DE30", Length = "0x78")]
	[Token(Token = "0x6000C8E")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151DEA8", Offset = "0x151DEA8", Length = "0x8C")]
	[Token(Token = "0x6000C8F")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x151E180", Offset = "0x151E180", Length = "0x2C")]
	[Token(Token = "0x6000C98")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x151DF34", Offset = "0x151DF34", Length = "0x28")]
	[Token(Token = "0x6000C90")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x151E178", Offset = "0x151E178", Length = "0x8")]
	[Token(Token = "0x6000C97")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151DF5C", Offset = "0x151DF5C", Length = "0x3C")]
	[Token(Token = "0x6000C91")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151E1F4", Offset = "0x151E1F4", Length = "0x100")]
	[Token(Token = "0x6000C9A")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x151DF98", Offset = "0x151DF98", Length = "0x3C")]
	[Token(Token = "0x6000C92")]
	public virtual object Get(int recordNo) { }

	[Address(RVA = "0x151E1AC", Offset = "0x151E1AC", Length = "0x48")]
	[Token(Token = "0x6000C99")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x151DFD4", Offset = "0x151DFD4", Length = "0x40")]
	[Token(Token = "0x6000C93")]
	public virtual int GetStringLength(int record) { }

	[Address(RVA = "0x151E014", Offset = "0x151E014", Length = "0x38")]
	[Token(Token = "0x6000C94")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x151E04C", Offset = "0x151E04C", Length = "0x74")]
	[Token(Token = "0x6000C95")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x151E0C0", Offset = "0x151E0C0", Length = "0xB8")]
	[Token(Token = "0x6000C96")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151E2F4", Offset = "0x151E2F4", Length = "0x8C")]
	[Token(Token = "0x6000C9B")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

