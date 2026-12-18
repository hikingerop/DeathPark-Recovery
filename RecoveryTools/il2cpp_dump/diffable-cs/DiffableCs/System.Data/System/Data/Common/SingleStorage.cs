namespace System.Data.Common;

[Token(Token = "0x20000E0")]
internal sealed class SingleStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000489")]
	private Single[] _values; //Field offset: 0x50

	[Address(RVA = "0x151B2BC", Offset = "0x151B2BC", Length = "0xC4")]
	[Token(Token = "0x6000C69")]
	public SingleStorage(DataColumn column) { }

	[Address(RVA = "0x151B380", Offset = "0x151B380", Length = "0x780")]
	[Token(Token = "0x6000C6A")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x151BB00", Offset = "0x151BB00", Length = "0x84")]
	[Token(Token = "0x6000C6B")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151BB84", Offset = "0x151BB84", Length = "0xC8")]
	[Token(Token = "0x6000C6C")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x151C0F4", Offset = "0x151C0F4", Length = "0x90")]
	[Token(Token = "0x6000C73")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x151BC4C", Offset = "0x151BC4C", Length = "0x138")]
	[Token(Token = "0x6000C6D")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x151C078", Offset = "0x151C078", Length = "0x7C")]
	[Token(Token = "0x6000C72")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151BD84", Offset = "0x151BD84", Length = "0x58")]
	[Token(Token = "0x6000C6E")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151C1CC", Offset = "0x151C1CC", Length = "0x100")]
	[Token(Token = "0x6000C75")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x151BDDC", Offset = "0x151BDDC", Length = "0x5C")]
	[Token(Token = "0x6000C6F")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x151C184", Offset = "0x151C184", Length = "0x48")]
	[Token(Token = "0x6000C74")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x151BE38", Offset = "0x151BE38", Length = "0x17C")]
	[Token(Token = "0x6000C70")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x151BFB4", Offset = "0x151BFB4", Length = "0xC4")]
	[Token(Token = "0x6000C71")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151C2CC", Offset = "0x151C2CC", Length = "0x94")]
	[Token(Token = "0x6000C76")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

