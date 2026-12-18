namespace System.Data.SqlTypes;

[Token(Token = "0x20000A8")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlByte : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x4000352")]
	private static readonly int s_iBitNotByteMax; //Field offset: 0x0
	[Token(Token = "0x4000353")]
	public static readonly SqlByte Null; //Field offset: 0x4
	[Token(Token = "0x4000354")]
	public static readonly SqlByte Zero; //Field offset: 0x6
	[Token(Token = "0x4000355")]
	public static readonly SqlByte MinValue; //Field offset: 0x8
	[Token(Token = "0x4000356")]
	public static readonly SqlByte MaxValue; //Field offset: 0xA
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000350")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x4000351")]
	private byte m_value; //Field offset: 0x1

	[Token(Token = "0x1700014A")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D5EA0", Offset = "0x14D5EA0", Length = "0x10")]
		[Token(Token = "0x60008A6")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700014B")]
	public byte Value
	{
		[Address(RVA = "0x14D5EB0", Offset = "0x14D5EB0", Length = "0x48")]
		[Token(Token = "0x60008A7")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x14D71C8", Offset = "0x14D71C8", Length = "0x78")]
	[Token(Token = "0x60008BE")]
	private static SqlByte() { }

	[Address(RVA = "0x14D5E88", Offset = "0x14D5E88", Length = "0x8")]
	[Token(Token = "0x60008A4")]
	private SqlByte(bool fNull) { }

	[Address(RVA = "0x14D5E90", Offset = "0x14D5E90", Length = "0x10")]
	[Token(Token = "0x60008A5")]
	public SqlByte(byte value) { }

	[Address(RVA = "0x14D6BD8", Offset = "0x14D6BD8", Length = "0x140")]
	[Token(Token = "0x60008B7")]
	public int CompareTo(SqlByte value) { }

	[Address(RVA = "0x14D6AD0", Offset = "0x14D6AD0", Length = "0x108")]
	[Token(Token = "0x60008B6")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14D6D18", Offset = "0x14D6D18", Length = "0x138")]
	[Token(Token = "0x60008B8")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14D5EA0", Offset = "0x14D5EA0", Length = "0x10")]
	[Token(Token = "0x60008A6")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D5EB0", Offset = "0x14D5EB0", Length = "0x48")]
	[Token(Token = "0x60008A7")]
	public byte get_Value() { }

	[Address(RVA = "0x14D6E50", Offset = "0x14D6E50", Length = "0x94")]
	[Token(Token = "0x60008B9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14D713C", Offset = "0x14D713C", Length = "0x8C")]
	[Token(Token = "0x60008BD")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D6834", Offset = "0x14D6834", Length = "0x64")]
	[Token(Token = "0x60008B3")]
	public static SqlBoolean GreaterThan(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D67D0", Offset = "0x14D67D0", Length = "0x64")]
	[Token(Token = "0x60008B2")]
	public static SqlBoolean LessThan(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D5FA0", Offset = "0x14D5FA0", Length = "0x118")]
	[Token(Token = "0x60008AA")]
	public static SqlByte op_Addition(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D62E4", Offset = "0x14D62E4", Length = "0xFC")]
	[Token(Token = "0x60008AD")]
	public static SqlByte op_Division(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D6584", Offset = "0x14D6584", Length = "0xC4")]
	[Token(Token = "0x60008AF")]
	public static SqlBoolean op_Equality(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D63E0", Offset = "0x14D63E0", Length = "0x14C")]
	[Token(Token = "0x60008AE")]
	public static SqlByte op_Explicit(SqlInt64 x) { }

	[Address(RVA = "0x14D670C", Offset = "0x14D670C", Length = "0xC4")]
	[Token(Token = "0x60008B1")]
	public static SqlBoolean op_GreaterThan(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D5EF8", Offset = "0x14D5EF8", Length = "0xC")]
	[Token(Token = "0x60008A8")]
	public static SqlByte op_Implicit(byte x) { }

	[Address(RVA = "0x14D6648", Offset = "0x14D6648", Length = "0xC4")]
	[Token(Token = "0x60008B0")]
	public static SqlBoolean op_LessThan(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D61CC", Offset = "0x14D61CC", Length = "0x118")]
	[Token(Token = "0x60008AC")]
	public static SqlByte op_Multiply(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D60B8", Offset = "0x14D60B8", Length = "0x114")]
	[Token(Token = "0x60008AB")]
	public static SqlByte op_Subtraction(SqlByte x, SqlByte y) { }

	[Address(RVA = "0x14D6EE4", Offset = "0x14D6EE4", Length = "0x8")]
	[Token(Token = "0x60008BA")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D6EEC", Offset = "0x14D6EEC", Length = "0x120")]
	[Token(Token = "0x60008BB")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14D700C", Offset = "0x14D700C", Length = "0x130")]
	[Token(Token = "0x60008BC")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14D6898", Offset = "0x14D6898", Length = "0x58")]
	[Token(Token = "0x60008B4")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14D69BC", Offset = "0x14D69BC", Length = "0x58")]
	[Token(Token = "0x60008B5")]
	public SqlInt64 ToSqlInt64() { }

	[Address(RVA = "0x14D5F04", Offset = "0x14D5F04", Length = "0x9C")]
	[Token(Token = "0x60008A9")]
	public virtual string ToString() { }

}

