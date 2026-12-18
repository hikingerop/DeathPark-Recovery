namespace System.Data.Common;

[Token(Token = "0x20000C8")]
internal sealed class DateTimeOffsetStorage : DataStorage
{
	[Token(Token = "0x400046F")]
	private static readonly DateTimeOffset s_defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000470")]
	private DateTimeOffset[] _values; //Field offset: 0x50

	[Address(RVA = "0x14FB204", Offset = "0x14FB204", Length = "0x78")]
	[Token(Token = "0x6000B11")]
	private static DateTimeOffsetStorage() { }

	[Address(RVA = "0x14F8D24", Offset = "0x14F8D24", Length = "0x124")]
	[Token(Token = "0x6000B03")]
	internal DateTimeOffsetStorage(DataColumn column) { }

	[Address(RVA = "0x14FA2E4", Offset = "0x14FA2E4", Length = "0x520")]
	[Token(Token = "0x6000B04")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14FA804", Offset = "0x14FA804", Length = "0x19C")]
	[Token(Token = "0x6000B05")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FA9A0", Offset = "0x14FA9A0", Length = "0x17C")]
	[Token(Token = "0x6000B06")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14FAF88", Offset = "0x14FAF88", Length = "0x9C")]
	[Token(Token = "0x6000B0D")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14FAB1C", Offset = "0x14FAB1C", Length = "0xA4")]
	[Token(Token = "0x6000B07")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14FAEFC", Offset = "0x14FAEFC", Length = "0x8C")]
	[Token(Token = "0x6000B0C")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14FABC0", Offset = "0x14FABC0", Length = "0x54")]
	[Token(Token = "0x6000B08")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14FB06C", Offset = "0x14FB06C", Length = "0x104")]
	[Token(Token = "0x6000B0F")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14FAC14", Offset = "0x14FAC14", Length = "0x108")]
	[Token(Token = "0x6000B09")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14FB024", Offset = "0x14FB024", Length = "0x48")]
	[Token(Token = "0x6000B0E")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14FAD1C", Offset = "0x14FAD1C", Length = "0x120")]
	[Token(Token = "0x6000B0A")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14FAE3C", Offset = "0x14FAE3C", Length = "0xC0")]
	[Token(Token = "0x6000B0B")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14FB170", Offset = "0x14FB170", Length = "0x94")]
	[Token(Token = "0x6000B10")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

