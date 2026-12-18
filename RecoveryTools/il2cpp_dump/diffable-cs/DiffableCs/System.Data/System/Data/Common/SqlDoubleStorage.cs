namespace System.Data.Common;

[Token(Token = "0x20000D7")]
internal sealed class SqlDoubleStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000480")]
	private SqlDouble[] _values; //Field offset: 0x50

	[Address(RVA = "0x150E2A0", Offset = "0x150E2A0", Length = "0x134")]
	[Token(Token = "0x6000BE0")]
	public SqlDoubleStorage(DataColumn column) { }

	[Address(RVA = "0x150E3D4", Offset = "0x150E3D4", Length = "0xD64")]
	[Token(Token = "0x6000BE1")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x150F138", Offset = "0x150F138", Length = "0xA4")]
	[Token(Token = "0x6000BE2")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150F1DC", Offset = "0x150F1DC", Length = "0xBC")]
	[Token(Token = "0x6000BE3")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x150F7E8", Offset = "0x150F7E8", Length = "0x250")]
	[Token(Token = "0x6000BEB")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150F298", Offset = "0x150F298", Length = "0x78")]
	[Token(Token = "0x6000BE4")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x150F548", Offset = "0x150F548", Length = "0x2A0")]
	[Token(Token = "0x6000BEA")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x150F310", Offset = "0x150F310", Length = "0x3C")]
	[Token(Token = "0x6000BE5")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150FA80", Offset = "0x150FA80", Length = "0x108")]
	[Token(Token = "0x6000BED")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x150F34C", Offset = "0x150F34C", Length = "0x80")]
	[Token(Token = "0x6000BE6")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x150FA38", Offset = "0x150FA38", Length = "0x48")]
	[Token(Token = "0x6000BEC")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x150F3CC", Offset = "0x150F3CC", Length = "0x7C")]
	[Token(Token = "0x6000BE7")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x150F448", Offset = "0x150F448", Length = "0x48")]
	[Token(Token = "0x6000BE8")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x150F490", Offset = "0x150F490", Length = "0xB8")]
	[Token(Token = "0x6000BE9")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x150FB88", Offset = "0x150FB88", Length = "0x8C")]
	[Token(Token = "0x6000BEE")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

