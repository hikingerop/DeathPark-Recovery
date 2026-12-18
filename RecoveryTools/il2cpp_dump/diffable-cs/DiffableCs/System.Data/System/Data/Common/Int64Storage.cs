namespace System.Data.Common;

[Token(Token = "0x20000CE")]
internal sealed class Int64Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000478")]
	private Int64[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F8958", Offset = "0x14F8958", Length = "0xC0")]
	[Token(Token = "0x6000B59")]
	internal Int64Storage(DataColumn column) { }

	[Address(RVA = "0x1500F64", Offset = "0x1500F64", Length = "0x83C")]
	[Token(Token = "0x6000B5A")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x15017A0", Offset = "0x15017A0", Length = "0x6C")]
	[Token(Token = "0x6000B5B")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150180C", Offset = "0x150180C", Length = "0xB0")]
	[Token(Token = "0x6000B5C")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1501D70", Offset = "0x1501D70", Length = "0x8C")]
	[Token(Token = "0x6000B63")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x15018BC", Offset = "0x15018BC", Length = "0x144")]
	[Token(Token = "0x6000B5D")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1501CF0", Offset = "0x1501CF0", Length = "0x80")]
	[Token(Token = "0x6000B62")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1501A00", Offset = "0x1501A00", Length = "0x54")]
	[Token(Token = "0x6000B5E")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1501E44", Offset = "0x1501E44", Length = "0xFC")]
	[Token(Token = "0x6000B65")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x1501A54", Offset = "0x1501A54", Length = "0x54")]
	[Token(Token = "0x6000B5F")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1501DFC", Offset = "0x1501DFC", Length = "0x48")]
	[Token(Token = "0x6000B64")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1501AA8", Offset = "0x1501AA8", Length = "0x188")]
	[Token(Token = "0x6000B60")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1501C30", Offset = "0x1501C30", Length = "0xC0")]
	[Token(Token = "0x6000B61")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1501F40", Offset = "0x1501F40", Length = "0x94")]
	[Token(Token = "0x6000B66")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

