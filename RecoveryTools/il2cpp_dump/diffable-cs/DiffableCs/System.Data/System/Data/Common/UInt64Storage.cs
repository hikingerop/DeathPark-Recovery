namespace System.Data.Common;

[Token(Token = "0x20000E7")]
internal sealed class UInt64Storage : DataStorage
{
	[Token(Token = "0x4000496")]
	private static readonly ulong s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000497")]
	private UInt64[] _values; //Field offset: 0x50

	[Address(RVA = "0x1522254", Offset = "0x1522254", Length = "0xE4")]
	[Token(Token = "0x6000CC8")]
	public UInt64Storage(DataColumn column) { }

	[Address(RVA = "0x1522338", Offset = "0x1522338", Length = "0x87C")]
	[Token(Token = "0x6000CC9")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1522BB4", Offset = "0x1522BB4", Length = "0x108")]
	[Token(Token = "0x6000CCA")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1522CBC", Offset = "0x1522CBC", Length = "0x110")]
	[Token(Token = "0x6000CCB")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1523300", Offset = "0x1523300", Length = "0x8C")]
	[Token(Token = "0x6000CD2")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1522DCC", Offset = "0x1522DCC", Length = "0x13C")]
	[Token(Token = "0x6000CCC")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1523280", Offset = "0x1523280", Length = "0x80")]
	[Token(Token = "0x6000CD1")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1522F08", Offset = "0x1522F08", Length = "0x58")]
	[Token(Token = "0x6000CCD")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15233D4", Offset = "0x15233D4", Length = "0x100")]
	[Token(Token = "0x6000CD4")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1522F60", Offset = "0x1522F60", Length = "0xC4")]
	[Token(Token = "0x6000CCE")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x152338C", Offset = "0x152338C", Length = "0x48")]
	[Token(Token = "0x6000CD3")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1523024", Offset = "0x1523024", Length = "0x198")]
	[Token(Token = "0x6000CCF")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x15231BC", Offset = "0x15231BC", Length = "0xC4")]
	[Token(Token = "0x6000CD0")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x15234D4", Offset = "0x15234D4", Length = "0x94")]
	[Token(Token = "0x6000CD5")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

