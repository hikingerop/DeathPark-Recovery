namespace System.Data.SqlTypes;

[Token(Token = "0x20000B1")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlInt32 : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003D1")]
	private static readonly long s_iIntMin; //Field offset: 0x0
	[Token(Token = "0x40003D2")]
	private static readonly long s_lBitNotIntMax; //Field offset: 0x8
	[Token(Token = "0x40003D3")]
	public static readonly SqlInt32 Null; //Field offset: 0x10
	[Token(Token = "0x40003D4")]
	public static readonly SqlInt32 Zero; //Field offset: 0x18
	[Token(Token = "0x40003D5")]
	public static readonly SqlInt32 MinValue; //Field offset: 0x20
	[Token(Token = "0x40003D6")]
	public static readonly SqlInt32 MaxValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003CF")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40003D0")]
	private int m_value; //Field offset: 0x4

	[Token(Token = "0x17000165")]
	public override bool IsNull
	{
		[Address(RVA = "0x14DE574", Offset = "0x14DE574", Length = "0x10")]
		[Token(Token = "0x6000997")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000166")]
	public int Value
	{
		[Address(RVA = "0x14DE584", Offset = "0x14DE584", Length = "0x90")]
		[Token(Token = "0x6000998")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x14E50F4", Offset = "0x14E50F4", Length = "0x7C")]
	[Token(Token = "0x60009B3")]
	private static SqlInt32() { }

	[Address(RVA = "0x14E3C54", Offset = "0x14E3C54", Length = "0xC")]
	[Token(Token = "0x6000995")]
	private SqlInt32(bool fNull) { }

	[Address(RVA = "0x14E3C60", Offset = "0x14E3C60", Length = "0x10")]
	[Token(Token = "0x6000996")]
	public SqlInt32(int value) { }

	[Address(RVA = "0x14E4B08", Offset = "0x14E4B08", Length = "0x140")]
	[Token(Token = "0x60009AC")]
	public int CompareTo(SqlInt32 value) { }

	[Address(RVA = "0x14E4A00", Offset = "0x14E4A00", Length = "0x108")]
	[Token(Token = "0x60009AB")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E4C48", Offset = "0x14E4C48", Length = "0x134")]
	[Token(Token = "0x60009AD")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14DE574", Offset = "0x14DE574", Length = "0x10")]
	[Token(Token = "0x6000997")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14DE584", Offset = "0x14DE584", Length = "0x90")]
	[Token(Token = "0x6000998")]
	public int get_Value() { }

	[Address(RVA = "0x14E4D7C", Offset = "0x14E4D7C", Length = "0x94")]
	[Token(Token = "0x60009AE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E5068", Offset = "0x14E5068", Length = "0x8C")]
	[Token(Token = "0x60009B2")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E4834", Offset = "0x14E4834", Length = "0x64")]
	[Token(Token = "0x60009A8")]
	public static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E47D0", Offset = "0x14E47D0", Length = "0x64")]
	[Token(Token = "0x60009A7")]
	public static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E3DB4", Offset = "0x14E3DB4", Length = "0x130")]
	[Token(Token = "0x600099C")]
	public static SqlInt32 op_Addition(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E4168", Offset = "0x14E4168", Length = "0x160")]
	[Token(Token = "0x600099F")]
	public static SqlInt32 op_Division(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E4584", Offset = "0x14E4584", Length = "0xC4")]
	[Token(Token = "0x60009A4")]
	public static SqlBoolean op_Equality(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E446C", Offset = "0x14E446C", Length = "0x118")]
	[Token(Token = "0x60009A2")]
	public static SqlInt32 op_Explicit(SqlInt64 x) { }

	[Address(RVA = "0x14E470C", Offset = "0x14E470C", Length = "0xC4")]
	[Token(Token = "0x60009A6")]
	public static SqlBoolean op_GreaterThan(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E4398", Offset = "0x14E4398", Length = "0xD4")]
	[Token(Token = "0x60009A1")]
	public static SqlInt32 op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14E42C8", Offset = "0x14E42C8", Length = "0xD0")]
	[Token(Token = "0x60009A0")]
	public static SqlInt32 op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E3C70", Offset = "0x14E3C70", Length = "0xC")]
	[Token(Token = "0x6000999")]
	public static SqlInt32 op_Implicit(int x) { }

	[Address(RVA = "0x14E4648", Offset = "0x14E4648", Length = "0xC4")]
	[Token(Token = "0x60009A5")]
	public static SqlBoolean op_LessThan(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E4020", Offset = "0x14E4020", Length = "0x148")]
	[Token(Token = "0x600099E")]
	public static SqlInt32 op_Multiply(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E3EF0", Offset = "0x14E3EF0", Length = "0x130")]
	[Token(Token = "0x600099D")]
	public static SqlInt32 op_Subtraction(SqlInt32 x, SqlInt32 y) { }

	[Address(RVA = "0x14E3D18", Offset = "0x14E3D18", Length = "0x9C")]
	[Token(Token = "0x600099B")]
	public static SqlInt32 op_UnaryNegation(SqlInt32 x) { }

	[Address(RVA = "0x14E3EE4", Offset = "0x14E3EE4", Length = "0xC")]
	[Token(Token = "0x60009A3")]
	private static bool SameSignInt(int x, int y) { }

	[Address(RVA = "0x14E4E10", Offset = "0x14E4E10", Length = "0x8")]
	[Token(Token = "0x60009AF")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E4E18", Offset = "0x14E4E18", Length = "0x120")]
	[Token(Token = "0x60009B0")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E4F38", Offset = "0x14E4F38", Length = "0x130")]
	[Token(Token = "0x60009B1")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E4898", Offset = "0x14E4898", Length = "0x58")]
	[Token(Token = "0x60009A9")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14E48F0", Offset = "0x14E48F0", Length = "0x58")]
	[Token(Token = "0x60009AA")]
	public SqlInt64 ToSqlInt64() { }

	[Address(RVA = "0x14E3C7C", Offset = "0x14E3C7C", Length = "0x9C")]
	[Token(Token = "0x600099A")]
	public virtual string ToString() { }

}

