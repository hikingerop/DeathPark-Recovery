namespace System.Data.Common;

[Token(Token = "0x20000C4")]
internal sealed class ByteStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000435")]
	private Byte[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F5FC8", Offset = "0x14F5FC8", Length = "0xC0")]
	[Token(Token = "0x6000AB7")]
	internal ByteStorage(DataColumn column) { }

	[Address(RVA = "0x14F6088", Offset = "0x14F6088", Length = "0x7E4")]
	[Token(Token = "0x6000AB8")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14F686C", Offset = "0x14F686C", Length = "0x70")]
	[Token(Token = "0x6000AB9")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F68DC", Offset = "0x14F68DC", Length = "0xC4")]
	[Token(Token = "0x6000ABA")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14F6E50", Offset = "0x14F6E50", Length = "0x8C")]
	[Token(Token = "0x6000AC1")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14F69A0", Offset = "0x14F69A0", Length = "0x144")]
	[Token(Token = "0x6000ABB")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14F6DD0", Offset = "0x14F6DD0", Length = "0x80")]
	[Token(Token = "0x6000AC0")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14F6AE4", Offset = "0x14F6AE4", Length = "0x54")]
	[Token(Token = "0x6000ABC")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F6F24", Offset = "0x14F6F24", Length = "0x100")]
	[Token(Token = "0x6000AC3")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F6B38", Offset = "0x14F6B38", Length = "0x54")]
	[Token(Token = "0x6000ABD")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14F6EDC", Offset = "0x14F6EDC", Length = "0x48")]
	[Token(Token = "0x6000AC2")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14F6B8C", Offset = "0x14F6B8C", Length = "0x184")]
	[Token(Token = "0x6000ABE")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14F6D10", Offset = "0x14F6D10", Length = "0xC0")]
	[Token(Token = "0x6000ABF")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F7024", Offset = "0x14F7024", Length = "0x94")]
	[Token(Token = "0x6000AC4")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

