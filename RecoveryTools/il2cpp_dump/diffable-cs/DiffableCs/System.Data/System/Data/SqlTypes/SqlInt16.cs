namespace System.Data.SqlTypes;

[Token(Token = "0x20000B0")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlInt16 : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003CA")]
	private static readonly int s_MASKI2; //Field offset: 0x0
	[Token(Token = "0x40003CB")]
	public static readonly SqlInt16 Null; //Field offset: 0x4
	[Token(Token = "0x40003CC")]
	public static readonly SqlInt16 Zero; //Field offset: 0x8
	[Token(Token = "0x40003CD")]
	public static readonly SqlInt16 MinValue; //Field offset: 0xC
	[Token(Token = "0x40003CE")]
	public static readonly SqlInt16 MaxValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003C8")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40003C9")]
	private short m_value; //Field offset: 0x2

	[Token(Token = "0x17000163")]
	public override bool IsNull
	{
		[Address(RVA = "0x14DE440", Offset = "0x14DE440", Length = "0x10")]
		[Token(Token = "0x600097A")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000164")]
	public short Value
	{
		[Address(RVA = "0x14DE450", Offset = "0x14DE450", Length = "0x48")]
		[Token(Token = "0x600097B")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x14E3BD8", Offset = "0x14E3BD8", Length = "0x7C")]
	[Token(Token = "0x6000994")]
	private static SqlInt16() { }

	[Address(RVA = "0x14E2864", Offset = "0x14E2864", Length = "0xC")]
	[Token(Token = "0x6000978")]
	private SqlInt16(bool fNull) { }

	[Address(RVA = "0x14E2870", Offset = "0x14E2870", Length = "0x10")]
	[Token(Token = "0x6000979")]
	public SqlInt16(short value) { }

	[Address(RVA = "0x14E35EC", Offset = "0x14E35EC", Length = "0x140")]
	[Token(Token = "0x600098D")]
	public int CompareTo(SqlInt16 value) { }

	[Address(RVA = "0x14E34E4", Offset = "0x14E34E4", Length = "0x108")]
	[Token(Token = "0x600098C")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E372C", Offset = "0x14E372C", Length = "0x134")]
	[Token(Token = "0x600098E")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14DE440", Offset = "0x14DE440", Length = "0x10")]
	[Token(Token = "0x600097A")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14DE450", Offset = "0x14DE450", Length = "0x48")]
	[Token(Token = "0x600097B")]
	public short get_Value() { }

	[Address(RVA = "0x14E3860", Offset = "0x14E3860", Length = "0x94")]
	[Token(Token = "0x600098F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E3B4C", Offset = "0x14E3B4C", Length = "0x8C")]
	[Token(Token = "0x6000993")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E3318", Offset = "0x14E3318", Length = "0x64")]
	[Token(Token = "0x6000989")]
	public static SqlBoolean GreaterThan(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E32B4", Offset = "0x14E32B4", Length = "0x64")]
	[Token(Token = "0x6000988")]
	public static SqlBoolean LessThan(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E29C8", Offset = "0x14E29C8", Length = "0x110")]
	[Token(Token = "0x600097F")]
	public static SqlInt16 op_Addition(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2D30", Offset = "0x14E2D30", Length = "0x15C")]
	[Token(Token = "0x6000982")]
	public static SqlInt16 op_Division(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E3074", Offset = "0x14E3074", Length = "0xC0")]
	[Token(Token = "0x6000985")]
	public static SqlBoolean op_Equality(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2F5C", Offset = "0x14E2F5C", Length = "0x118")]
	[Token(Token = "0x6000984")]
	public static SqlInt16 op_Explicit(SqlInt64 x) { }

	[Address(RVA = "0x14E31F4", Offset = "0x14E31F4", Length = "0xC0")]
	[Token(Token = "0x6000987")]
	public static SqlBoolean op_GreaterThan(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2880", Offset = "0x14E2880", Length = "0xC")]
	[Token(Token = "0x600097C")]
	public static SqlInt16 op_Implicit(short x) { }

	[Address(RVA = "0x14E2E8C", Offset = "0x14E2E8C", Length = "0xD0")]
	[Token(Token = "0x6000983")]
	public static SqlInt16 op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E3134", Offset = "0x14E3134", Length = "0xC0")]
	[Token(Token = "0x6000986")]
	public static SqlBoolean op_LessThan(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2BE8", Offset = "0x14E2BE8", Length = "0x148")]
	[Token(Token = "0x6000981")]
	public static SqlInt16 op_Multiply(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2AD8", Offset = "0x14E2AD8", Length = "0x110")]
	[Token(Token = "0x6000980")]
	public static SqlInt16 op_Subtraction(SqlInt16 x, SqlInt16 y) { }

	[Address(RVA = "0x14E2928", Offset = "0x14E2928", Length = "0xA0")]
	[Token(Token = "0x600097E")]
	public static SqlInt16 op_UnaryNegation(SqlInt16 x) { }

	[Address(RVA = "0x14E38F4", Offset = "0x14E38F4", Length = "0x8")]
	[Token(Token = "0x6000990")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E38FC", Offset = "0x14E38FC", Length = "0x120")]
	[Token(Token = "0x6000991")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E3A1C", Offset = "0x14E3A1C", Length = "0x130")]
	[Token(Token = "0x6000992")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E337C", Offset = "0x14E337C", Length = "0x58")]
	[Token(Token = "0x600098A")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14E33D4", Offset = "0x14E33D4", Length = "0x58")]
	[Token(Token = "0x600098B")]
	public SqlInt64 ToSqlInt64() { }

	[Address(RVA = "0x14E288C", Offset = "0x14E288C", Length = "0x9C")]
	[Token(Token = "0x600097D")]
	public virtual string ToString() { }

}

