namespace System.Data.Common;

[Token(Token = "0x20000E4")]
internal sealed class TimeSpanStorage : DataStorage
{
	[Token(Token = "0x4000490")]
	private static readonly TimeSpan s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000491")]
	private TimeSpan[] _values; //Field offset: 0x50

	[Address(RVA = "0x151FC5C", Offset = "0x151FC5C", Length = "0x78")]
	[Token(Token = "0x6000CAB")]
	private static TimeSpanStorage() { }

	[Address(RVA = "0x151E380", Offset = "0x151E380", Length = "0x120")]
	[Token(Token = "0x6000C9C")]
	public TimeSpanStorage(DataColumn column) { }

	[Address(RVA = "0x151E4A0", Offset = "0x151E4A0", Length = "0xC80")]
	[Token(Token = "0x6000C9D")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x151F120", Offset = "0x151F120", Length = "0x17C")]
	[Token(Token = "0x6000C9E")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151F29C", Offset = "0x151F29C", Length = "0x174")]
	[Token(Token = "0x6000C9F")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x151F9E8", Offset = "0x151F9E8", Length = "0x98")]
	[Token(Token = "0x6000CA7")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x151F410", Offset = "0x151F410", Length = "0x1A4")]
	[Token(Token = "0x6000CA0")]
	private static TimeSpan ConvertToTimeSpan(object value) { }

	[Address(RVA = "0x151F5B4", Offset = "0x151F5B4", Length = "0xAC")]
	[Token(Token = "0x6000CA1")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x151F95C", Offset = "0x151F95C", Length = "0x8C")]
	[Token(Token = "0x6000CA6")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151F660", Offset = "0x151F660", Length = "0x58")]
	[Token(Token = "0x6000CA2")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151FAC8", Offset = "0x151FAC8", Length = "0x100")]
	[Token(Token = "0x6000CA9")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x151F6B8", Offset = "0x151F6B8", Length = "0x100")]
	[Token(Token = "0x6000CA3")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x151FA80", Offset = "0x151FA80", Length = "0x48")]
	[Token(Token = "0x6000CA8")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x151F7B8", Offset = "0x151F7B8", Length = "0xE0")]
	[Token(Token = "0x6000CA4")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x151F898", Offset = "0x151F898", Length = "0xC4")]
	[Token(Token = "0x6000CA5")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151FBC8", Offset = "0x151FBC8", Length = "0x94")]
	[Token(Token = "0x6000CAA")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

