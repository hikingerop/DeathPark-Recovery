namespace System.Data.Common;

[Token(Token = "0x20000C5")]
internal sealed class CharStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000436")]
	private Char[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F70B8", Offset = "0x14F70B8", Length = "0xC0")]
	[Token(Token = "0x6000AC5")]
	internal CharStorage(DataColumn column) { }

	[Address(RVA = "0x14F7178", Offset = "0x14F7178", Length = "0x38C")]
	[Token(Token = "0x6000AC6")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14F7504", Offset = "0x14F7504", Length = "0x88")]
	[Token(Token = "0x6000AC7")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F758C", Offset = "0x14F758C", Length = "0xD8")]
	[Token(Token = "0x6000AC8")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14F7B70", Offset = "0x14F7B70", Length = "0x8C")]
	[Token(Token = "0x6000ACF")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14F7664", Offset = "0x14F7664", Length = "0x144")]
	[Token(Token = "0x6000AC9")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14F7AF0", Offset = "0x14F7AF0", Length = "0x80")]
	[Token(Token = "0x6000ACE")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14F77A8", Offset = "0x14F77A8", Length = "0x54")]
	[Token(Token = "0x6000ACA")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F7C44", Offset = "0x14F7C44", Length = "0x100")]
	[Token(Token = "0x6000AD1")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F77FC", Offset = "0x14F77FC", Length = "0x54")]
	[Token(Token = "0x6000ACB")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14F7BFC", Offset = "0x14F7BFC", Length = "0x48")]
	[Token(Token = "0x6000AD0")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14F7850", Offset = "0x14F7850", Length = "0x1E0")]
	[Token(Token = "0x6000ACC")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14F7A30", Offset = "0x14F7A30", Length = "0xC0")]
	[Token(Token = "0x6000ACD")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F7D44", Offset = "0x14F7D44", Length = "0x94")]
	[Token(Token = "0x6000AD2")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

