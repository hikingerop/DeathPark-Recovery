namespace System.Data.Common;

[Token(Token = "0x20000BE")]
internal sealed class ObjectStorage : DataStorage
{
	[Token(Token = "0x20000BF")]
	private enum Families
	{
		DATETIME = 0,
		NUMBER = 1,
		STRING = 2,
		BOOLEAN = 3,
		ARRAY = 4,
	}

	[Token(Token = "0x20000C0")]
	private class TempAssemblyComparer : IEqualityComparer<KeyValuePair`2<Type, XmlRootAttribute>>
	{
		[Token(Token = "0x4000428")]
		internal static readonly IEqualityComparer<KeyValuePair`2<Type, XmlRootAttribute>> s_default; //Field offset: 0x0

		[Address(RVA = "0x14F2EE0", Offset = "0x14F2EE0", Length = "0x5C")]
		[Token(Token = "0x6000A87")]
		private static TempAssemblyComparer() { }

		[Address(RVA = "0x14F257C", Offset = "0x14F257C", Length = "0x8")]
		[Token(Token = "0x6000A84")]
		private TempAssemblyComparer() { }

		[Address(RVA = "0x14F2584", Offset = "0x14F2584", Length = "0x7DC")]
		[Token(Token = "0x6000A85")]
		public override bool Equals(KeyValuePair<Type, XmlRootAttribute> x, KeyValuePair<Type, XmlRootAttribute> y) { }

		[Address(RVA = "0x14F2D60", Offset = "0x14F2D60", Length = "0x180")]
		[Token(Token = "0x6000A86")]
		public override int GetHashCode(KeyValuePair<Type, XmlRootAttribute> obj) { }

	}

	[Token(Token = "0x400041C")]
	private static readonly object s_defaultValue; //Field offset: 0x0
	[Token(Token = "0x400041F")]
	private static readonly object s_tempAssemblyCacheLock; //Field offset: 0x8
	[Token(Token = "0x4000420")]
	private static Dictionary<KeyValuePair`2<Type, XmlRootAttribute>, XmlSerializer> s_tempAssemblyCache; //Field offset: 0x10
	[Token(Token = "0x4000421")]
	private static readonly XmlSerializerFactory s_serializerFactory; //Field offset: 0x18
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400041D")]
	private Object[] _values; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400041E")]
	private readonly bool _implementsIXmlSerializable; //Field offset: 0x58

	[Address(RVA = "0x14F24C4", Offset = "0x14F24C4", Length = "0xB8")]
	[Token(Token = "0x6000A83")]
	private static ObjectStorage() { }

	[Address(RVA = "0x14ECF3C", Offset = "0x14ECF3C", Length = "0x198")]
	[Token(Token = "0x6000A6D")]
	internal ObjectStorage(DataColumn column, Type type) { }

	[Address(RVA = "0x14ED2E8", Offset = "0x14ED2E8", Length = "0x30")]
	[Token(Token = "0x6000A6E")]
	public virtual object Aggregate(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14ED318", Offset = "0x14ED318", Length = "0x1B4")]
	[Token(Token = "0x6000A6F")]
	public virtual int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14EDB40", Offset = "0x14EDB40", Length = "0x170")]
	[Token(Token = "0x6000A71")]
	private int CompareTo(object valueNo1, object valueNo2) { }

	[Address(RVA = "0x14ED968", Offset = "0x14ED968", Length = "0x1D8")]
	[Token(Token = "0x6000A70")]
	public virtual int CompareValueTo(int recordNo1, object value) { }

	[Address(RVA = "0x14ED4CC", Offset = "0x14ED4CC", Length = "0x49C")]
	[Token(Token = "0x6000A72")]
	private int CompareWithFamilies(object valueNo1, object valueNo2) { }

	[Address(RVA = "0x14F1DAC", Offset = "0x14F1DAC", Length = "0x164")]
	[Token(Token = "0x6000A7C")]
	public virtual void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x14F187C", Offset = "0x14F187C", Length = "0x4C0")]
	[Token(Token = "0x6000A7B")]
	public virtual string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14EEAD4", Offset = "0x14EEAD4", Length = "0x684")]
	[Token(Token = "0x6000A7A")]
	public virtual object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x14EE584", Offset = "0x14EE584", Length = "0x4DC")]
	[Token(Token = "0x6000A79")]
	public virtual object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x14EDDB0", Offset = "0x14EDDB0", Length = "0x74")]
	[Token(Token = "0x6000A73")]
	public virtual void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F1F58", Offset = "0x14F1F58", Length = "0x200")]
	[Token(Token = "0x6000A7E")]
	protected virtual void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14EDE24", Offset = "0x14EDE24", Length = "0x3C")]
	[Token(Token = "0x6000A74")]
	public virtual object Get(int recordNo) { }

	[Address(RVA = "0x14F1F10", Offset = "0x14F1F10", Length = "0x48")]
	[Token(Token = "0x6000A7D")]
	protected virtual object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14EDCB0", Offset = "0x14EDCB0", Length = "0xE8")]
	[Token(Token = "0x6000A75")]
	private Families GetFamily(Type dataType) { }

	[Address(RVA = "0x14F0F5C", Offset = "0x14F0F5C", Length = "0x920")]
	[Token(Token = "0x6000A82")]
	internal static XmlSerializer GetXmlSerializer(Type type, XmlRootAttribute attribute) { }

	[Address(RVA = "0x14EEA60", Offset = "0x14EEA60", Length = "0x74")]
	[Token(Token = "0x6000A81")]
	internal static XmlSerializer GetXmlSerializer(Type type) { }

	[Address(RVA = "0x14EDE60", Offset = "0x14EDE60", Length = "0x38")]
	[Token(Token = "0x6000A76")]
	public virtual bool IsNull(int record) { }

	[Address(RVA = "0x14EDE98", Offset = "0x14EDE98", Length = "0x634")]
	[Token(Token = "0x6000A77")]
	public virtual void Set(int recordNo, object value) { }

	[Address(RVA = "0x14EE4CC", Offset = "0x14EE4CC", Length = "0xB8")]
	[Token(Token = "0x6000A78")]
	public virtual void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F2158", Offset = "0x14F2158", Length = "0x1C8")]
	[Token(Token = "0x6000A7F")]
	protected virtual void SetStorage(object store, BitArray nullbits) { }

	[Address(RVA = "0x14F2320", Offset = "0x14F2320", Length = "0x114")]
	[Token(Token = "0x6000A80")]
	internal static void VerifyIDynamicMetaObjectProvider(Type type) { }

}

