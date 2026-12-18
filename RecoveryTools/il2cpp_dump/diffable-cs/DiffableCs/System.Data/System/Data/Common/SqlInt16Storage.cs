namespace System.Data.Common;

[Token(Token = "0x20000D9")]
internal sealed class SqlInt16Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000482")]
	private SqlInt16[] _values; //Field offset: 0x50

	[Address(RVA = "0x1510A78", Offset = "0x1510A78", Length = "0x12C")]
	[Token(Token = "0x6000BFE")]
	public SqlInt16Storage(DataColumn column) { }

	[Address(RVA = "0x1510BA4", Offset = "0x1510BA4", Length = "0xE88")]
	[Token(Token = "0x6000BFF")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1511A2C", Offset = "0x1511A2C", Length = "0xA0")]
	[Token(Token = "0x6000C00")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1511ACC", Offset = "0x1511ACC", Length = "0xBC")]
	[Token(Token = "0x6000C01")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x15120D8", Offset = "0x15120D8", Length = "0x250")]
	[Token(Token = "0x6000C09")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1511B88", Offset = "0x1511B88", Length = "0x78")]
	[Token(Token = "0x6000C02")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1511E38", Offset = "0x1511E38", Length = "0x2A0")]
	[Token(Token = "0x6000C08")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1511C00", Offset = "0x1511C00", Length = "0x3C")]
	[Token(Token = "0x6000C03")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1512370", Offset = "0x1512370", Length = "0x100")]
	[Token(Token = "0x6000C0B")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1511C3C", Offset = "0x1511C3C", Length = "0x80")]
	[Token(Token = "0x6000C04")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1512328", Offset = "0x1512328", Length = "0x48")]
	[Token(Token = "0x6000C0A")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1511CBC", Offset = "0x1511CBC", Length = "0x7C")]
	[Token(Token = "0x6000C05")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1511D38", Offset = "0x1511D38", Length = "0x48")]
	[Token(Token = "0x6000C06")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1511D80", Offset = "0x1511D80", Length = "0xB8")]
	[Token(Token = "0x6000C07")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1512470", Offset = "0x1512470", Length = "0x8C")]
	[Token(Token = "0x6000C0C")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

