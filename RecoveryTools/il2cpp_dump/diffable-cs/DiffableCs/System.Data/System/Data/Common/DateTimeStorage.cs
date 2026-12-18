namespace System.Data.Common;

[Token(Token = "0x20000C9")]
internal sealed class DateTimeStorage : DataStorage
{
	[Token(Token = "0x4000471")]
	private static readonly DateTime s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000472")]
	private DateTime[] _values; //Field offset: 0x50

	[Address(RVA = "0x14FC678", Offset = "0x14FC678", Length = "0x78")]
	[Token(Token = "0x6000B20")]
	private static DateTimeStorage() { }

	[Address(RVA = "0x14F8C08", Offset = "0x14F8C08", Length = "0x11C")]
	[Token(Token = "0x6000B12")]
	internal DateTimeStorage(DataColumn column) { }

	[Address(RVA = "0x14FB27C", Offset = "0x14FB27C", Length = "0x4F0")]
	[Token(Token = "0x6000B13")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14FB76C", Offset = "0x14FB76C", Length = "0x178")]
	[Token(Token = "0x6000B14")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FB8E4", Offset = "0x14FB8E4", Length = "0x168")]
	[Token(Token = "0x6000B15")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14FC1F4", Offset = "0x14FC1F4", Length = "0xF0")]
	[Token(Token = "0x6000B1C")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14FBA4C", Offset = "0x14FBA4C", Length = "0x150")]
	[Token(Token = "0x6000B16")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14FC134", Offset = "0x14FC134", Length = "0xC0")]
	[Token(Token = "0x6000B1B")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14FBB9C", Offset = "0x14FBB9C", Length = "0x54")]
	[Token(Token = "0x6000B17")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FC32C", Offset = "0x14FC32C", Length = "0x160")]
	[Token(Token = "0x6000B1E")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14FBBF0", Offset = "0x14FBBF0", Length = "0xF8")]
	[Token(Token = "0x6000B18")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14FC2E4", Offset = "0x14FC2E4", Length = "0x48")]
	[Token(Token = "0x6000B1D")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14FBCE8", Offset = "0x14FBCE8", Length = "0x38C")]
	[Token(Token = "0x6000B19")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14FC074", Offset = "0x14FC074", Length = "0xC0")]
	[Token(Token = "0x6000B1A")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14FC48C", Offset = "0x14FC48C", Length = "0x1EC")]
	[Token(Token = "0x6000B1F")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

