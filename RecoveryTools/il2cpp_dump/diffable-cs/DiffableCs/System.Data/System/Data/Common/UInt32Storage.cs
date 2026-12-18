namespace System.Data.Common;

[Token(Token = "0x20000E6")]
internal sealed class UInt32Storage : DataStorage
{
	[Token(Token = "0x4000494")]
	private static readonly uint s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000495")]
	private UInt32[] _values; //Field offset: 0x50

	[Address(RVA = "0x1520F88", Offset = "0x1520F88", Length = "0xE4")]
	[Token(Token = "0x6000CBA")]
	public UInt32Storage(DataColumn column) { }

	[Address(RVA = "0x152106C", Offset = "0x152106C", Length = "0x870")]
	[Token(Token = "0x6000CBB")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x15218DC", Offset = "0x15218DC", Length = "0xCC")]
	[Token(Token = "0x6000CBC")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15219A8", Offset = "0x15219A8", Length = "0x110")]
	[Token(Token = "0x6000CBD")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1521FEC", Offset = "0x1521FEC", Length = "0x8C")]
	[Token(Token = "0x6000CC4")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1521AB8", Offset = "0x1521AB8", Length = "0x13C")]
	[Token(Token = "0x6000CBE")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1521F6C", Offset = "0x1521F6C", Length = "0x80")]
	[Token(Token = "0x6000CC3")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1521BF4", Offset = "0x1521BF4", Length = "0x58")]
	[Token(Token = "0x6000CBF")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15220C0", Offset = "0x15220C0", Length = "0x100")]
	[Token(Token = "0x6000CC6")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1521C4C", Offset = "0x1521C4C", Length = "0xC4")]
	[Token(Token = "0x6000CC0")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1522078", Offset = "0x1522078", Length = "0x48")]
	[Token(Token = "0x6000CC5")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1521D10", Offset = "0x1521D10", Length = "0x198")]
	[Token(Token = "0x6000CC1")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1521EA8", Offset = "0x1521EA8", Length = "0xC4")]
	[Token(Token = "0x6000CC2")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x15221C0", Offset = "0x15221C0", Length = "0x94")]
	[Token(Token = "0x6000CC7")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

