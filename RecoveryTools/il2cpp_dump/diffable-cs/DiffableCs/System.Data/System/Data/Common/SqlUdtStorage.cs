namespace System.Data.Common;

[Token(Token = "0x20000E1")]
internal sealed class SqlUdtStorage : DataStorage
{
	[CompilerGenerated]
	[Token(Token = "0x20000E2")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400048E")]
		public Type type; //Field offset: 0x10

		[Address(RVA = "0x151C674", Offset = "0x151C674", Length = "0x8")]
		[Token(Token = "0x6000C8A")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x151D98C", Offset = "0x151D98C", Length = "0x128")]
		[Token(Token = "0x6000C8B")]
		internal object <GetStaticNullForUdtType>b__0(Type t) { }

	}

	[Token(Token = "0x400048D")]
	private static readonly ConcurrentDictionary<Type, Object> s_typeToNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400048A")]
	private Object[] _values; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400048B")]
	private readonly bool _implementsIXmlSerializable; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x400048C")]
	private readonly bool _implementsIComparable; //Field offset: 0x59

	[Address(RVA = "0x151D900", Offset = "0x151D900", Length = "0x8C")]
	[Token(Token = "0x6000C89")]
	private static SqlUdtStorage() { }

	[Address(RVA = "0x151C360", Offset = "0x151C360", Length = "0x78")]
	[Token(Token = "0x6000C77")]
	public SqlUdtStorage(DataColumn column, Type type) { }

	[Address(RVA = "0x151C4F4", Offset = "0x151C4F4", Length = "0x180")]
	[Token(Token = "0x6000C78")]
	private SqlUdtStorage(DataColumn column, Type type, object nullValue) { }

	[Address(RVA = "0x151C780", Offset = "0x151C780", Length = "0x30")]
	[Token(Token = "0x6000C7B")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x151C7B0", Offset = "0x151C7B0", Length = "0x38")]
	[Token(Token = "0x6000C7C")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151C7E8", Offset = "0x151C7E8", Length = "0x28C")]
	[Token(Token = "0x6000C7D")]
	public virtual int CompareValueTo(int recordNo1, object value) { }

	[Address(RVA = "0x151D2D4", Offset = "0x151D2D4", Length = "0x2C8")]
	[Token(Token = "0x6000C84")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x151D59C", Offset = "0x151D59C", Length = "0x158")]
	[Token(Token = "0x6000C85")]
	public virtual void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x151CD3C", Offset = "0x151CD3C", Length = "0x308")]
	[Token(Token = "0x6000C82")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x151D044", Offset = "0x151D044", Length = "0x290")]
	[Token(Token = "0x6000C83")]
	public virtual object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x151CA74", Offset = "0x151CA74", Length = "0x84")]
	[Token(Token = "0x6000C7E")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x151D73C", Offset = "0x151D73C", Length = "0x138")]
	[Token(Token = "0x6000C87")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x151CAF8", Offset = "0x151CAF8", Length = "0x30")]
	[Token(Token = "0x6000C7F")]
	public virtual object Get(int recordNo) { }

	[Address(RVA = "0x151D6F4", Offset = "0x151D6F4", Length = "0x48")]
	[Token(Token = "0x6000C86")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x151C3D8", Offset = "0x151C3D8", Length = "0x11C")]
	[Token(Token = "0x6000C79")]
	internal static object GetStaticNullForUdtType(Type type) { }

	[Address(RVA = "0x151C67C", Offset = "0x151C67C", Length = "0x104")]
	[Token(Token = "0x6000C7A")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x151CB28", Offset = "0x151CB28", Length = "0x150")]
	[Token(Token = "0x6000C80")]
	public virtual void Set(int recordNo, object value) { }

	[Address(RVA = "0x151CC78", Offset = "0x151CC78", Length = "0xC4")]
	[Token(Token = "0x6000C81")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x151D874", Offset = "0x151D874", Length = "0x8C")]
	[Token(Token = "0x6000C88")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

}

