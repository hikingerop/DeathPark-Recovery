namespace System.Data.Common;

[Token(Token = "0x20000C2")]
internal sealed class BigIntegerStorage : DataStorage
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000433")]
	private BigInteger[] _values; //Field offset: 0x50

	[Address(RVA = "0x14F39EC", Offset = "0x14F39EC", Length = "0x134")]
	[Token(Token = "0x6000A99")]
	internal BigIntegerStorage(DataColumn column) { }

	[Address(RVA = "0x14F3BB4", Offset = "0x14F3BB4", Length = "0x30")]
	[Token(Token = "0x6000A9A")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14F3BE4", Offset = "0x14F3BE4", Length = "0x118")]
	[Token(Token = "0x6000A9B")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F3D60", Offset = "0x14F3D60", Length = "0x128")]
	[Token(Token = "0x6000A9C")]
	public virtual int CompareValueTo(int recordNo, object value) { }

	[Address(RVA = "0x14F44A8", Offset = "0x14F44A8", Length = "0x604")]
	[Token(Token = "0x6000A9E")]
	internal static object ConvertFromBigInteger(BigInteger value, Type type, IFormatProvider formatProvider) { }

	[Address(RVA = "0x14F5008", Offset = "0x14F5008", Length = "0xF4")]
	[Token(Token = "0x6000AA5")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14F3EB0", Offset = "0x14F3EB0", Length = "0x5F8")]
	[Token(Token = "0x6000A9D")]
	internal static BigInteger ConvertToBigInteger(object value, IFormatProvider formatProvider) { }

	[Address(RVA = "0x14F4AAC", Offset = "0x14F4AAC", Length = "0xA0")]
	[Token(Token = "0x6000A9F")]
	public virtual object ConvertValue(object value) { }

	[Address(RVA = "0x14F4F58", Offset = "0x14F4F58", Length = "0xB0")]
	[Token(Token = "0x6000AA4")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14F4B4C", Offset = "0x14F4B4C", Length = "0x54")]
	[Token(Token = "0x6000AA0")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F5144", Offset = "0x14F5144", Length = "0x104")]
	[Token(Token = "0x6000AA7")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F4BE4", Offset = "0x14F4BE4", Length = "0xBC")]
	[Token(Token = "0x6000AA1")]
	public virtual object Get(int record) { }

	[Address(RVA = "0x14F50FC", Offset = "0x14F50FC", Length = "0x48")]
	[Token(Token = "0x6000AA6")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14F4CD8", Offset = "0x14F4CD8", Length = "0x128")]
	[Token(Token = "0x6000AA2")]
	public virtual void Set(int record, object value) { }

	[Address(RVA = "0x14F4E1C", Offset = "0x14F4E1C", Length = "0xC0")]
	[Token(Token = "0x6000AA3")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F5248", Offset = "0x14F5248", Length = "0x94")]
	[Token(Token = "0x6000AA8")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

