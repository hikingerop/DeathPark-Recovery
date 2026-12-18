namespace System.Data.Common;

[Token(Token = "0x20000D5")]
internal sealed class SqlDateTimeStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047E")]
	private SqlDateTime[] _values; //Field offset: 0x50

	[Address(RVA = "0x150B3B4", Offset = "0x150B3B4", Length = "0x144")]
	[Token(Token = "0x6000BC2")]
	public SqlDateTimeStorage(DataColumn column) { }

	[Address(RVA = "0x150B4F8", Offset = "0x150B4F8", Length = "0x628")]
	[Token(Token = "0x6000BC3")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x150BB20", Offset = "0x150BB20", Length = "0xB4")]
	[Token(Token = "0x6000BC4")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150BBD4", Offset = "0x150BBD4", Length = "0xC4")]
	[Token(Token = "0x6000BC5")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x150C228", Offset = "0x150C228", Length = "0x250")]
	[Token(Token = "0x6000BCD")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150BC98", Offset = "0x150BC98", Length = "0x7C")]
	[Token(Token = "0x6000BC6")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x150BF78", Offset = "0x150BF78", Length = "0x2B0")]
	[Token(Token = "0x6000BCC")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x150BD14", Offset = "0x150BD14", Length = "0x50")]
	[Token(Token = "0x6000BC7")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150C4C0", Offset = "0x150C4C0", Length = "0x114")]
	[Token(Token = "0x6000BCF")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x150BD64", Offset = "0x150BD64", Length = "0x8C")]
	[Token(Token = "0x6000BC8")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x150C478", Offset = "0x150C478", Length = "0x48")]
	[Token(Token = "0x6000BCE")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x150BDF0", Offset = "0x150BDF0", Length = "0x80")]
	[Token(Token = "0x6000BC9")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x150BE70", Offset = "0x150BE70", Length = "0x50")]
	[Token(Token = "0x6000BCA")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x150BEC0", Offset = "0x150BEC0", Length = "0xB8")]
	[Token(Token = "0x6000BCB")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150C5D4", Offset = "0x150C5D4", Length = "0x8C")]
	[Token(Token = "0x6000BD0")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

