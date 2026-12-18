namespace System.Data.Common;

[Token(Token = "0x20000D1")]
internal sealed class SqlBinaryStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047A")]
	private SqlBinary[] _values; //Field offset: 0x50

	[Address(RVA = "0x1507280", Offset = "0x1507280", Length = "0x134")]
	[Token(Token = "0x6000B88")]
	public SqlBinaryStorage(DataColumn column) { }

	[Address(RVA = "0x15073B4", Offset = "0x15073B4", Length = "0x260")]
	[Token(Token = "0x6000B89")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1507614", Offset = "0x1507614", Length = "0xA0")]
	[Token(Token = "0x6000B8A")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15076B4", Offset = "0x15076B4", Length = "0xBC")]
	[Token(Token = "0x6000B8B")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1507CC0", Offset = "0x1507CC0", Length = "0x250")]
	[Token(Token = "0x6000B93")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1507770", Offset = "0x1507770", Length = "0x78")]
	[Token(Token = "0x6000B8C")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1507A20", Offset = "0x1507A20", Length = "0x2A0")]
	[Token(Token = "0x6000B92")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x15077E8", Offset = "0x15077E8", Length = "0x3C")]
	[Token(Token = "0x6000B8D")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1507F58", Offset = "0x1507F58", Length = "0x100")]
	[Token(Token = "0x6000B95")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1507824", Offset = "0x1507824", Length = "0x80")]
	[Token(Token = "0x6000B8E")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1507F10", Offset = "0x1507F10", Length = "0x48")]
	[Token(Token = "0x6000B94")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x15078A4", Offset = "0x15078A4", Length = "0x7C")]
	[Token(Token = "0x6000B8F")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1507920", Offset = "0x1507920", Length = "0x48")]
	[Token(Token = "0x6000B90")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1507968", Offset = "0x1507968", Length = "0xB8")]
	[Token(Token = "0x6000B91")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1508058", Offset = "0x1508058", Length = "0x8C")]
	[Token(Token = "0x6000B96")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

