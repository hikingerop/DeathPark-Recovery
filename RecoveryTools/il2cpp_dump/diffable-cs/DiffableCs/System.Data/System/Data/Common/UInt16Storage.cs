namespace System.Data.Common;

[Token(Token = "0x20000E5")]
internal sealed class UInt16Storage : DataStorage
{
	[Token(Token = "0x4000492")]
	private static readonly ushort s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000493")]
	private UInt16[] _values; //Field offset: 0x50

	[Address(RVA = "0x151FCD4", Offset = "0x151FCD4", Length = "0xE4")]
	[Token(Token = "0x6000CAC")]
	public UInt16Storage(DataColumn column) { }

	[Address(RVA = "0x151FDB8", Offset = "0x151FDB8", Length = "0x86C")]
	[Token(Token = "0x6000CAD")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1520624", Offset = "0x1520624", Length = "0xB8")]
	[Token(Token = "0x6000CAE")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x15206DC", Offset = "0x15206DC", Length = "0x110")]
	[Token(Token = "0x6000CAF")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1520D20", Offset = "0x1520D20", Length = "0x8C")]
	[Token(Token = "0x6000CB6")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x15207EC", Offset = "0x15207EC", Length = "0x13C")]
	[Token(Token = "0x6000CB0")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1520CA0", Offset = "0x1520CA0", Length = "0x80")]
	[Token(Token = "0x6000CB5")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1520928", Offset = "0x1520928", Length = "0x58")]
	[Token(Token = "0x6000CB1")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1520DF4", Offset = "0x1520DF4", Length = "0x100")]
	[Token(Token = "0x6000CB8")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1520980", Offset = "0x1520980", Length = "0xC4")]
	[Token(Token = "0x6000CB2")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1520DAC", Offset = "0x1520DAC", Length = "0x48")]
	[Token(Token = "0x6000CB7")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1520A44", Offset = "0x1520A44", Length = "0x198")]
	[Token(Token = "0x6000CB3")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1520BDC", Offset = "0x1520BDC", Length = "0xC4")]
	[Token(Token = "0x6000CB4")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1520EF4", Offset = "0x1520EF4", Length = "0x94")]
	[Token(Token = "0x6000CB9")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

