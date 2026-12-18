namespace System.Data.Common;

[Token(Token = "0x20000CD")]
internal sealed class Int32Storage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000477")]
	private Int32[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F8898", Offset = "0x14F8898", Length = "0xC0")]
	[Token(Token = "0x6000B4B")]
	internal Int32Storage(DataColumn column) { }

	[Address(RVA = "0x14FFEDC", Offset = "0x14FFEDC", Length = "0x854")]
	[Token(Token = "0x6000B4C")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x1500730", Offset = "0x1500730", Length = "0x6C")]
	[Token(Token = "0x6000B4D")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x150079C", Offset = "0x150079C", Length = "0xB0")]
	[Token(Token = "0x6000B4E")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x1500D00", Offset = "0x1500D00", Length = "0x8C")]
	[Token(Token = "0x6000B55")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x150084C", Offset = "0x150084C", Length = "0x144")]
	[Token(Token = "0x6000B4F")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x1500C80", Offset = "0x1500C80", Length = "0x80")]
	[Token(Token = "0x6000B54")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1500990", Offset = "0x1500990", Length = "0x54")]
	[Token(Token = "0x6000B50")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x1500DD4", Offset = "0x1500DD4", Length = "0xFC")]
	[Token(Token = "0x6000B57")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x15009E4", Offset = "0x15009E4", Length = "0x54")]
	[Token(Token = "0x6000B51")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x1500D8C", Offset = "0x1500D8C", Length = "0x48")]
	[Token(Token = "0x6000B56")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x1500A38", Offset = "0x1500A38", Length = "0x188")]
	[Token(Token = "0x6000B52")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x1500BC0", Offset = "0x1500BC0", Length = "0xC0")]
	[Token(Token = "0x6000B53")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x1500ED0", Offset = "0x1500ED0", Length = "0x94")]
	[Token(Token = "0x6000B58")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

