namespace System.Data.SqlTypes;

[Token(Token = "0x20000B2")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlInt64 : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003D9")]
	private static readonly long s_lLowIntMask; //Field offset: 0x0
	[Token(Token = "0x40003DA")]
	private static readonly long s_lHighIntMask; //Field offset: 0x8
	[Token(Token = "0x40003DB")]
	public static readonly SqlInt64 Null; //Field offset: 0x10
	[Token(Token = "0x40003DC")]
	public static readonly SqlInt64 Zero; //Field offset: 0x20
	[Token(Token = "0x40003DD")]
	public static readonly SqlInt64 MinValue; //Field offset: 0x30
	[Token(Token = "0x40003DE")]
	public static readonly SqlInt64 MaxValue; //Field offset: 0x40
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003D7")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40003D8")]
	private long m_value; //Field offset: 0x8

	[Token(Token = "0x17000167")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D652C", Offset = "0x14D652C", Length = "0x10")]
		[Token(Token = "0x60009B6")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000168")]
	public long Value
	{
		[Address(RVA = "0x14D653C", Offset = "0x14D653C", Length = "0x48")]
		[Token(Token = "0x60009B7")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x14E658C", Offset = "0x14E658C", Length = "0x98")]
	[Token(Token = "0x60009D7")]
	private static SqlInt64() { }

	[Address(RVA = "0x14E5170", Offset = "0x14E5170", Length = "0xC")]
	[Token(Token = "0x60009B4")]
	private SqlInt64(bool fNull) { }

	[Address(RVA = "0x14E517C", Offset = "0x14E517C", Length = "0x10")]
	[Token(Token = "0x60009B5")]
	public SqlInt64(long value) { }

	[Address(RVA = "0x14E5F74", Offset = "0x14E5F74", Length = "0x15C")]
	[Token(Token = "0x60009D0")]
	public int CompareTo(SqlInt64 value) { }

	[Address(RVA = "0x14E5E68", Offset = "0x14E5E68", Length = "0x10C")]
	[Token(Token = "0x60009CF")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E60D0", Offset = "0x14E60D0", Length = "0x144")]
	[Token(Token = "0x60009D1")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14D652C", Offset = "0x14D652C", Length = "0x10")]
	[Token(Token = "0x60009B6")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D653C", Offset = "0x14D653C", Length = "0x48")]
	[Token(Token = "0x60009B7")]
	public long get_Value() { }

	[Address(RVA = "0x14E6214", Offset = "0x14E6214", Length = "0x94")]
	[Token(Token = "0x60009D2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E6500", Offset = "0x14E6500", Length = "0x8C")]
	[Token(Token = "0x60009D6")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E5BF4", Offset = "0x14E5BF4", Length = "0x7C")]
	[Token(Token = "0x60009C9")]
	public static SqlBoolean GreaterThan(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E5B78", Offset = "0x14E5B78", Length = "0x7C")]
	[Token(Token = "0x60009C8")]
	public static SqlBoolean LessThan(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E52C0", Offset = "0x14E52C0", Length = "0x134")]
	[Token(Token = "0x60009BB")]
	public static SqlInt64 op_Addition(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E56A0", Offset = "0x14E56A0", Length = "0x138")]
	[Token(Token = "0x60009BE")]
	public static SqlInt64 op_Division(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E5914", Offset = "0x14E5914", Length = "0xCC")]
	[Token(Token = "0x60009C5")]
	public static SqlBoolean op_Equality(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14DF59C", Offset = "0x14DF59C", Length = "0x1C0")]
	[Token(Token = "0x60009C3")]
	public static SqlInt64 op_Explicit(SqlDecimal x) { }

	[Address(RVA = "0x14E5AAC", Offset = "0x14E5AAC", Length = "0xCC")]
	[Token(Token = "0x60009C7")]
	public static SqlBoolean op_GreaterThan(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E518C", Offset = "0x14E518C", Length = "0xC")]
	[Token(Token = "0x60009B8")]
	public static SqlInt64 op_Implicit(long x) { }

	[Address(RVA = "0x14E342C", Offset = "0x14E342C", Length = "0xB8")]
	[Token(Token = "0x60009C1")]
	public static SqlInt64 op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14D6A14", Offset = "0x14D6A14", Length = "0xBC")]
	[Token(Token = "0x60009C0")]
	public static SqlInt64 op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E4948", Offset = "0x14E4948", Length = "0xB8")]
	[Token(Token = "0x60009C2")]
	public static SqlInt64 op_Implicit(SqlInt32 x) { }

	[Address(RVA = "0x14E59E0", Offset = "0x14E59E0", Length = "0xCC")]
	[Token(Token = "0x60009C6")]
	public static SqlBoolean op_LessThan(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E57D8", Offset = "0x14E57D8", Length = "0x13C")]
	[Token(Token = "0x60009BF")]
	public static SqlInt64 op_Modulus(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E5538", Offset = "0x14E5538", Length = "0x168")]
	[Token(Token = "0x60009BD")]
	public static SqlInt64 op_Multiply(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E5404", Offset = "0x14E5404", Length = "0x134")]
	[Token(Token = "0x60009BC")]
	public static SqlInt64 op_Subtraction(SqlInt64 x, SqlInt64 y) { }

	[Address(RVA = "0x14E5234", Offset = "0x14E5234", Length = "0x8C")]
	[Token(Token = "0x60009BA")]
	public static SqlInt64 op_UnaryNegation(SqlInt64 x) { }

	[Address(RVA = "0x14E53F4", Offset = "0x14E53F4", Length = "0x10")]
	[Token(Token = "0x60009C4")]
	private static bool SameSignLong(long x, long y) { }

	[Address(RVA = "0x14E62A8", Offset = "0x14E62A8", Length = "0x8")]
	[Token(Token = "0x60009D3")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E62B0", Offset = "0x14E62B0", Length = "0x120")]
	[Token(Token = "0x60009D4")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E63D0", Offset = "0x14E63D0", Length = "0x130")]
	[Token(Token = "0x60009D5")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E5C70", Offset = "0x14E5C70", Length = "0x5C")]
	[Token(Token = "0x60009CA")]
	public SqlByte ToSqlByte() { }

	[Address(RVA = "0x14E5DE0", Offset = "0x14E5DE0", Length = "0x88")]
	[Token(Token = "0x60009CE")]
	public SqlDecimal ToSqlDecimal() { }

	[Address(RVA = "0x14E5CCC", Offset = "0x14E5CCC", Length = "0x5C")]
	[Token(Token = "0x60009CB")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14E5D28", Offset = "0x14E5D28", Length = "0x5C")]
	[Token(Token = "0x60009CC")]
	public SqlInt16 ToSqlInt16() { }

	[Address(RVA = "0x14E5D84", Offset = "0x14E5D84", Length = "0x5C")]
	[Token(Token = "0x60009CD")]
	public SqlInt32 ToSqlInt32() { }

	[Address(RVA = "0x14E5198", Offset = "0x14E5198", Length = "0x9C")]
	[Token(Token = "0x60009B9")]
	public virtual string ToString() { }

}

