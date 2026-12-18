namespace System.Data.Common;

[Token(Token = "0x20000DE")]
internal sealed class SqlStringStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000487")]
	private SqlString[] _values; //Field offset: 0x50

	[Address(RVA = "0x1518FA8", Offset = "0x1518FA8", Length = "0x140")]
	[Token(Token = "0x6000C49")]
	public SqlStringStorage(DataColumn column) { }

	[Address(RVA = "0x15190E8", Offset = "0x15190E8", Length = "0x424")]
	[Token(Token = "0x6000C4A")]
	public virtual object Aggregate(Int32[] recordNos, AggregateType kind) { }

	[Address(RVA = "0x151950C", Offset = "0x151950C", Length = "0x6C")]
	[Token(Token = "0x6000C4B")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1519578", Offset = "0x1519578", Length = "0x13C")]
	[Token(Token = "0x6000C4C")]
	public int Compare(SqlString valueNo1, SqlString valueNo2) { }

	[Address(RVA = "0x15196B4", Offset = "0x15196B4", Length = "0xC4")]
	[Token(Token = "0x6000C4D")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1519DD0", Offset = "0x1519DD0", Length = "0x250")]
	[Token(Token = "0x6000C56")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1519778", Offset = "0x1519778", Length = "0x7C")]
	[Token(Token = "0x6000C4E")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1519B28", Offset = "0x1519B28", Length = "0x2A8")]
	[Token(Token = "0x6000C55")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x15197F4", Offset = "0x15197F4", Length = "0x4C")]
	[Token(Token = "0x6000C4F")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151A068", Offset = "0x151A068", Length = "0x110")]
	[Token(Token = "0x6000C58")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1519840", Offset = "0x1519840", Length = "0x88")]
	[Token(Token = "0x6000C50")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x151A020", Offset = "0x151A020", Length = "0x48")]
	[Token(Token = "0x6000C57")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x15198C8", Offset = "0x15198C8", Length = "0xCC")]
	[Token(Token = "0x6000C51")]
	public virtual int GetStringLength(int record) { }

	[Address(RVA = "0x1519994", Offset = "0x1519994", Length = "0x80")]
	[Token(Token = "0x6000C52")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1519A14", Offset = "0x1519A14", Length = "0x5C")]
	[Token(Token = "0x6000C53")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1519A70", Offset = "0x1519A70", Length = "0xB8")]
	[Token(Token = "0x6000C54")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151A178", Offset = "0x151A178", Length = "0x8C")]
	[Token(Token = "0x6000C59")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

