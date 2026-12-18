namespace System.Data.Common;

[Token(Token = "0x20000DA")]
internal sealed class SqlInt32Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000483")]
	private SqlInt32[] _values; //Field offset: 0x50

	[Address(RVA = "0x15124FC", Offset = "0x15124FC", Length = "0x134")]
	[Token(Token = "0x6000C0D")]
	public SqlInt32Storage(DataColumn column) { }

	[Address(RVA = "0x1512630", Offset = "0x1512630", Length = "0xE58")]
	[Token(Token = "0x6000C0E")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1513488", Offset = "0x1513488", Length = "0xA0")]
	[Token(Token = "0x6000C0F")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1513528", Offset = "0x1513528", Length = "0xBC")]
	[Token(Token = "0x6000C10")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1513B34", Offset = "0x1513B34", Length = "0x250")]
	[Token(Token = "0x6000C18")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x15135E4", Offset = "0x15135E4", Length = "0x78")]
	[Token(Token = "0x6000C11")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1513894", Offset = "0x1513894", Length = "0x2A0")]
	[Token(Token = "0x6000C17")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151365C", Offset = "0x151365C", Length = "0x3C")]
	[Token(Token = "0x6000C12")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1513DCC", Offset = "0x1513DCC", Length = "0x100")]
	[Token(Token = "0x6000C1A")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1513698", Offset = "0x1513698", Length = "0x80")]
	[Token(Token = "0x6000C13")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1513D84", Offset = "0x1513D84", Length = "0x48")]
	[Token(Token = "0x6000C19")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1513718", Offset = "0x1513718", Length = "0x7C")]
	[Token(Token = "0x6000C14")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x1513794", Offset = "0x1513794", Length = "0x48")]
	[Token(Token = "0x6000C15")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x15137DC", Offset = "0x15137DC", Length = "0xB8")]
	[Token(Token = "0x6000C16")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1513ECC", Offset = "0x1513ECC", Length = "0x8C")]
	[Token(Token = "0x6000C1B")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

