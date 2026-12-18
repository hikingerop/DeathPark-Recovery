namespace System.Data.Common;

[Token(Token = "0x20000CC")]
internal sealed class Int16Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000476")]
	private Int16[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F87D8", Offset = "0x14F87D8", Length = "0xC0")]
	[Token(Token = "0x6000B3D")]
	internal Int16Storage(DataColumn column) { }

	[Address(RVA = "0x14FEE64", Offset = "0x14FEE64", Length = "0x850")]
	[Token(Token = "0x6000B3E")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14FF6B4", Offset = "0x14FF6B4", Length = "0x60")]
	[Token(Token = "0x6000B3F")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FF714", Offset = "0x14FF714", Length = "0xB0")]
	[Token(Token = "0x6000B40")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14FFC78", Offset = "0x14FFC78", Length = "0x8C")]
	[Token(Token = "0x6000B47")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14FF7C4", Offset = "0x14FF7C4", Length = "0x144")]
	[Token(Token = "0x6000B41")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14FFBF8", Offset = "0x14FFBF8", Length = "0x80")]
	[Token(Token = "0x6000B46")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14FF908", Offset = "0x14FF908", Length = "0x54")]
	[Token(Token = "0x6000B42")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FFD4C", Offset = "0x14FFD4C", Length = "0xFC")]
	[Token(Token = "0x6000B49")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14FF95C", Offset = "0x14FF95C", Length = "0x54")]
	[Token(Token = "0x6000B43")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14FFD04", Offset = "0x14FFD04", Length = "0x48")]
	[Token(Token = "0x6000B48")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14FF9B0", Offset = "0x14FF9B0", Length = "0x188")]
	[Token(Token = "0x6000B44")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14FFB38", Offset = "0x14FFB38", Length = "0xC0")]
	[Token(Token = "0x6000B45")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14FFE48", Offset = "0x14FFE48", Length = "0x94")]
	[Token(Token = "0x6000B4A")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

