namespace System.Data.Common;

[Token(Token = "0x20000C3")]
internal sealed class BooleanStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000434")]
	private Boolean[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F52DC", Offset = "0x14F52DC", Length = "0xC0")]
	[Token(Token = "0x6000AA9")]
	internal BooleanStorage(DataColumn column) { }

	[Address(RVA = "0x14F539C", Offset = "0x14F539C", Length = "0x394")]
	[Token(Token = "0x6000AAA")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14F5744", Offset = "0x14F5744", Length = "0x8C")]
	[Token(Token = "0x6000AAB")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F57D0", Offset = "0x14F57D0", Length = "0xD8")]
	[Token(Token = "0x6000AAC")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14F5D60", Offset = "0x14F5D60", Length = "0x8C")]
	[Token(Token = "0x6000AB3")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14F58A8", Offset = "0x14F58A8", Length = "0x144")]
	[Token(Token = "0x6000AAD")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14F5CE0", Offset = "0x14F5CE0", Length = "0x80")]
	[Token(Token = "0x6000AB2")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14F59EC", Offset = "0x14F59EC", Length = "0x54")]
	[Token(Token = "0x6000AAE")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F5E34", Offset = "0x14F5E34", Length = "0x100")]
	[Token(Token = "0x6000AB5")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F5A40", Offset = "0x14F5A40", Length = "0x54")]
	[Token(Token = "0x6000AAF")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14F5DEC", Offset = "0x14F5DEC", Length = "0x48")]
	[Token(Token = "0x6000AB4")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14F5A94", Offset = "0x14F5A94", Length = "0x18C")]
	[Token(Token = "0x6000AB0")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14F5C20", Offset = "0x14F5C20", Length = "0xC0")]
	[Token(Token = "0x6000AB1")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F5F34", Offset = "0x14F5F34", Length = "0x94")]
	[Token(Token = "0x6000AB6")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

