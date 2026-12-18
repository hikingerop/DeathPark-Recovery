namespace System.Data.Common;

[Token(Token = "0x20000CF")]
internal sealed class SByteStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000479")]
	private SByte[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F8718", Offset = "0x14F8718", Length = "0xC0")]
	[Token(Token = "0x6000B67")]
	public SByteStorage(DataColumn column) { }

	[Address(RVA = "0x1501FD4", Offset = "0x1501FD4", Length = "0x804")]
	[Token(Token = "0x6000B68")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x15027D8", Offset = "0x15027D8", Length = "0xB8")]
	[Token(Token = "0x6000B69")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1502890", Offset = "0x1502890", Length = "0xC4")]
	[Token(Token = "0x6000B6A")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1502E38", Offset = "0x1502E38", Length = "0x8C")]
	[Token(Token = "0x6000B71")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1502954", Offset = "0x1502954", Length = "0x144")]
	[Token(Token = "0x6000B6B")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1502DB8", Offset = "0x1502DB8", Length = "0x80")]
	[Token(Token = "0x6000B70")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1502A98", Offset = "0x1502A98", Length = "0x54")]
	[Token(Token = "0x6000B6C")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1502F0C", Offset = "0x1502F0C", Length = "0x100")]
	[Token(Token = "0x6000B73")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1502AEC", Offset = "0x1502AEC", Length = "0x88")]
	[Token(Token = "0x6000B6D")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1502EC4", Offset = "0x1502EC4", Length = "0x48")]
	[Token(Token = "0x6000B72")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1502B74", Offset = "0x1502B74", Length = "0x184")]
	[Token(Token = "0x6000B6E")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1502CF8", Offset = "0x1502CF8", Length = "0xC0")]
	[Token(Token = "0x6000B6F")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150300C", Offset = "0x150300C", Length = "0x94")]
	[Token(Token = "0x6000B74")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

