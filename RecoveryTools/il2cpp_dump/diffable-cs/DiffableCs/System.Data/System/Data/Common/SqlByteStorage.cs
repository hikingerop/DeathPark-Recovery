namespace System.Data.Common;

[Token(Token = "0x20000D2")]
internal sealed class SqlByteStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047B")]
	private SqlByte[] _values; //Field offset: 0x50

	[Address(RVA = "0x15080E4", Offset = "0x15080E4", Length = "0x12C")]
	[Token(Token = "0x6000B97")]
	public SqlByteStorage(DataColumn column) { }

	[Address(RVA = "0x1508210", Offset = "0x1508210", Length = "0xE88")]
	[Token(Token = "0x6000B98")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1509098", Offset = "0x1509098", Length = "0xA0")]
	[Token(Token = "0x6000B99")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1509138", Offset = "0x1509138", Length = "0xBC")]
	[Token(Token = "0x6000B9A")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1509744", Offset = "0x1509744", Length = "0x250")]
	[Token(Token = "0x6000BA2")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x15091F4", Offset = "0x15091F4", Length = "0x78")]
	[Token(Token = "0x6000B9B")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x15094A4", Offset = "0x15094A4", Length = "0x2A0")]
	[Token(Token = "0x6000BA1")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x150926C", Offset = "0x150926C", Length = "0x3C")]
	[Token(Token = "0x6000B9C")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15099DC", Offset = "0x15099DC", Length = "0x100")]
	[Token(Token = "0x6000BA4")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x15092A8", Offset = "0x15092A8", Length = "0x80")]
	[Token(Token = "0x6000B9D")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1509994", Offset = "0x1509994", Length = "0x48")]
	[Token(Token = "0x6000BA3")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1509328", Offset = "0x1509328", Length = "0x7C")]
	[Token(Token = "0x6000B9E")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x15093A4", Offset = "0x15093A4", Length = "0x48")]
	[Token(Token = "0x6000B9F")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x15093EC", Offset = "0x15093EC", Length = "0xB8")]
	[Token(Token = "0x6000BA0")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1509ADC", Offset = "0x1509ADC", Length = "0x8C")]
	[Token(Token = "0x6000BA5")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

