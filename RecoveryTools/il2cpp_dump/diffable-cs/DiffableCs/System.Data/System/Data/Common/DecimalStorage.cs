namespace System.Data.Common;

[Token(Token = "0x20000CA")]
internal sealed class DecimalStorage : DataStorage
{
	[Token(Token = "0x4000473")]
	private static readonly decimal s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000474")]
	private Decimal[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F8AD8", Offset = "0x14F8AD8", Length = "0x130")]
	[Token(Token = "0x6000B21")]
	internal DecimalStorage(DataColumn column) { }

	[Address(RVA = "0x14FC6F0", Offset = "0x14FC6F0", Length = "0xC5C")]
	[Token(Token = "0x6000B22")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14FD34C", Offset = "0x14FD34C", Length = "0x174")]
	[Token(Token = "0x6000B23")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FD4C0", Offset = "0x14FD4C0", Length = "0x168")]
	[Token(Token = "0x6000B24")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14FDC1C", Offset = "0x14FDC1C", Length = "0x9C")]
	[Token(Token = "0x6000B2B")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14FD628", Offset = "0x14FD628", Length = "0x1A8")]
	[Token(Token = "0x6000B25")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14FDB68", Offset = "0x14FDB68", Length = "0xB4")]
	[Token(Token = "0x6000B2A")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14FD7D0", Offset = "0x14FD7D0", Length = "0x54")]
	[Token(Token = "0x6000B26")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FDD00", Offset = "0x14FDD00", Length = "0x104")]
	[Token(Token = "0x6000B2D")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14FD824", Offset = "0x14FD824", Length = "0xE0")]
	[Token(Token = "0x6000B27")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14FDCB8", Offset = "0x14FDCB8", Length = "0x48")]
	[Token(Token = "0x6000B2C")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14FD904", Offset = "0x14FD904", Length = "0x1A4")]
	[Token(Token = "0x6000B28")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14FDAA8", Offset = "0x14FDAA8", Length = "0xC0")]
	[Token(Token = "0x6000B29")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14FDE04", Offset = "0x14FDE04", Length = "0x94")]
	[Token(Token = "0x6000B2E")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

