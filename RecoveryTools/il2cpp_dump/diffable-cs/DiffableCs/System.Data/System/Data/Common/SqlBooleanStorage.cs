namespace System.Data.Common;

[Token(Token = "0x20000DF")]
internal sealed class SqlBooleanStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000488")]
	private SqlBoolean[] _values; //Field offset: 0x50

	[Address(RVA = "0x151A204", Offset = "0x151A204", Length = "0x12C")]
	[Token(Token = "0x6000C5A")]
	public SqlBooleanStorage(DataColumn column) { }

	[Address(RVA = "0x151A330", Offset = "0x151A330", Length = "0x4BC")]
	[Token(Token = "0x6000C5B")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x151A7EC", Offset = "0x151A7EC", Length = "0xA0")]
	[Token(Token = "0x6000C5C")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151A88C", Offset = "0x151A88C", Length = "0xBC")]
	[Token(Token = "0x6000C5D")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x151AE98", Offset = "0x151AE98", Length = "0x250")]
	[Token(Token = "0x6000C65")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x151A948", Offset = "0x151A948", Length = "0x78")]
	[Token(Token = "0x6000C5E")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x151ABF8", Offset = "0x151ABF8", Length = "0x2A0")]
	[Token(Token = "0x6000C64")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151A9C0", Offset = "0x151A9C0", Length = "0x3C")]
	[Token(Token = "0x6000C5F")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151B130", Offset = "0x151B130", Length = "0x100")]
	[Token(Token = "0x6000C67")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x151A9FC", Offset = "0x151A9FC", Length = "0x80")]
	[Token(Token = "0x6000C60")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x151B0E8", Offset = "0x151B0E8", Length = "0x48")]
	[Token(Token = "0x6000C66")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x151AA7C", Offset = "0x151AA7C", Length = "0x7C")]
	[Token(Token = "0x6000C61")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x151AAF8", Offset = "0x151AAF8", Length = "0x48")]
	[Token(Token = "0x6000C62")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x151AB40", Offset = "0x151AB40", Length = "0xB8")]
	[Token(Token = "0x6000C63")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151B230", Offset = "0x151B230", Length = "0x8C")]
	[Token(Token = "0x6000C68")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

