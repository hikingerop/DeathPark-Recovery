namespace System.Data.Common;

[Token(Token = "0x20000CB")]
internal sealed class DoubleStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000475")]
	private Double[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F8A18", Offset = "0x14F8A18", Length = "0xC0")]
	[Token(Token = "0x6000B2F")]
	internal DoubleStorage(DataColumn column) { }

	[Address(RVA = "0x14FDE98", Offset = "0x14FDE98", Length = "0x76C")]
	[Token(Token = "0x6000B30")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14FE604", Offset = "0x14FE604", Length = "0x80")]
	[Token(Token = "0x6000B31")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FE684", Offset = "0x14FE684", Length = "0xC8")]
	[Token(Token = "0x6000B32")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14FEBF8", Offset = "0x14FEBF8", Length = "0x90")]
	[Token(Token = "0x6000B39")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14FE74C", Offset = "0x14FE74C", Length = "0x140")]
	[Token(Token = "0x6000B33")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14FEB7C", Offset = "0x14FEB7C", Length = "0x7C")]
	[Token(Token = "0x6000B38")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14FE88C", Offset = "0x14FE88C", Length = "0x54")]
	[Token(Token = "0x6000B34")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FECD0", Offset = "0x14FECD0", Length = "0x100")]
	[Token(Token = "0x6000B3B")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14FE8E0", Offset = "0x14FE8E0", Length = "0x58")]
	[Token(Token = "0x6000B35")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14FEC88", Offset = "0x14FEC88", Length = "0x48")]
	[Token(Token = "0x6000B3A")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14FE938", Offset = "0x14FE938", Length = "0x184")]
	[Token(Token = "0x6000B36")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14FEABC", Offset = "0x14FEABC", Length = "0xC0")]
	[Token(Token = "0x6000B37")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14FEDD0", Offset = "0x14FEDD0", Length = "0x94")]
	[Token(Token = "0x6000B3C")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

