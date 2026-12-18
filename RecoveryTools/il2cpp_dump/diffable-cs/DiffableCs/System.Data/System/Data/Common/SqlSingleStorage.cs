namespace System.Data.Common;

[Token(Token = "0x20000DD")]
internal sealed class SqlSingleStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000486")]
	private SqlSingle[] _values; //Field offset: 0x50

	[Address(RVA = "0x1517578", Offset = "0x1517578", Length = "0x134")]
	[Token(Token = "0x6000C3A")]
	public SqlSingleStorage(DataColumn column) { }

	[Address(RVA = "0x15176AC", Offset = "0x15176AC", Length = "0xE2C")]
	[Token(Token = "0x6000C3B")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x15184D8", Offset = "0x15184D8", Length = "0xA0")]
	[Token(Token = "0x6000C3C")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1518578", Offset = "0x1518578", Length = "0xBC")]
	[Token(Token = "0x6000C3D")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1518B84", Offset = "0x1518B84", Length = "0x250")]
	[Token(Token = "0x6000C45")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1518634", Offset = "0x1518634", Length = "0x78")]
	[Token(Token = "0x6000C3E")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x15188E4", Offset = "0x15188E4", Length = "0x2A0")]
	[Token(Token = "0x6000C44")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x15186AC", Offset = "0x15186AC", Length = "0x3C")]
	[Token(Token = "0x6000C3F")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1518E1C", Offset = "0x1518E1C", Length = "0x100")]
	[Token(Token = "0x6000C47")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x15186E8", Offset = "0x15186E8", Length = "0x80")]
	[Token(Token = "0x6000C40")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1518DD4", Offset = "0x1518DD4", Length = "0x48")]
	[Token(Token = "0x6000C46")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1518768", Offset = "0x1518768", Length = "0x7C")]
	[Token(Token = "0x6000C41")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x15187E4", Offset = "0x15187E4", Length = "0x48")]
	[Token(Token = "0x6000C42")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x151882C", Offset = "0x151882C", Length = "0xB8")]
	[Token(Token = "0x6000C43")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1518F1C", Offset = "0x1518F1C", Length = "0x8C")]
	[Token(Token = "0x6000C48")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

