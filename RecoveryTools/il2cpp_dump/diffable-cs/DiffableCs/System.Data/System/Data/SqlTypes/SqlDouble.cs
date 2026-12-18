namespace System.Data.SqlTypes;

[Token(Token = "0x20000AE")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlDouble : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003C0")]
	public static readonly SqlDouble Null; //Field offset: 0x0
	[Token(Token = "0x40003C1")]
	public static readonly SqlDouble Zero; //Field offset: 0x10
	[Token(Token = "0x40003C2")]
	public static readonly SqlDouble MinValue; //Field offset: 0x20
	[Token(Token = "0x40003C3")]
	public static readonly SqlDouble MaxValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BE")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40003BF")]
	private double m_value; //Field offset: 0x8

	[Token(Token = "0x1700015F")]
	public override bool IsNull
	{
		[Address(RVA = "0x14E04C4", Offset = "0x14E04C4", Length = "0x10")]
		[Token(Token = "0x6000946")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000160")]
	public double Value
	{
		[Address(RVA = "0x14E04D4", Offset = "0x14E04D4", Length = "0x48")]
		[Token(Token = "0x6000947")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x14E1ADC", Offset = "0x14E1ADC", Length = "0x90")]
	[Token(Token = "0x6000964")]
	private static SqlDouble() { }

	[Address(RVA = "0x14E0450", Offset = "0x14E0450", Length = "0xC")]
	[Token(Token = "0x6000944")]
	private SqlDouble(bool fNull) { }

	[Address(RVA = "0x14E045C", Offset = "0x14E045C", Length = "0x68")]
	[Token(Token = "0x6000945")]
	public SqlDouble(double value) { }

	[Address(RVA = "0x14E14B8", Offset = "0x14E14B8", Length = "0x15C")]
	[Token(Token = "0x600095D")]
	public int CompareTo(SqlDouble value) { }

	[Address(RVA = "0x14E13AC", Offset = "0x14E13AC", Length = "0x10C")]
	[Token(Token = "0x600095C")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E1614", Offset = "0x14E1614", Length = "0x144")]
	[Token(Token = "0x600095E")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14E04C4", Offset = "0x14E04C4", Length = "0x10")]
	[Token(Token = "0x6000946")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14E04D4", Offset = "0x14E04D4", Length = "0x48")]
	[Token(Token = "0x6000947")]
	public double get_Value() { }

	[Address(RVA = "0x14E1758", Offset = "0x14E1758", Length = "0x94")]
	[Token(Token = "0x600095F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E1A50", Offset = "0x14E1A50", Length = "0x8C")]
	[Token(Token = "0x6000963")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E12D0", Offset = "0x14E12D0", Length = "0x7C")]
	[Token(Token = "0x600095A")]
	public static SqlBoolean GreaterThan(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E1254", Offset = "0x14E1254", Length = "0x7C")]
	[Token(Token = "0x6000959")]
	public static SqlBoolean LessThan(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E0684", Offset = "0x14E0684", Length = "0x128")]
	[Token(Token = "0x600094B")]
	public static SqlDouble op_Addition(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E09FC", Offset = "0x14E09FC", Length = "0x15C")]
	[Token(Token = "0x600094E")]
	public static SqlDouble op_Division(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E0FD8", Offset = "0x14E0FD8", Length = "0xD4")]
	[Token(Token = "0x6000956")]
	public static SqlBoolean op_Equality(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E1180", Offset = "0x14E1180", Length = "0xD4")]
	[Token(Token = "0x6000958")]
	public static SqlBoolean op_GreaterThan(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14DF468", Offset = "0x14DF468", Length = "0xC4")]
	[Token(Token = "0x6000955")]
	public static SqlDouble op_Implicit(SqlDecimal x) { }

	[Address(RVA = "0x14E0CEC", Offset = "0x14E0CEC", Length = "0xC8")]
	[Token(Token = "0x6000952")]
	public static SqlDouble op_Implicit(SqlInt64 x) { }

	[Address(RVA = "0x14E0C24", Offset = "0x14E0C24", Length = "0xC8")]
	[Token(Token = "0x6000951")]
	public static SqlDouble op_Implicit(SqlInt32 x) { }

	[Address(RVA = "0x14E0B58", Offset = "0x14E0B58", Length = "0xCC")]
	[Token(Token = "0x6000950")]
	public static SqlDouble op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14D68F0", Offset = "0x14D68F0", Length = "0xCC")]
	[Token(Token = "0x600094F")]
	public static SqlDouble op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E051C", Offset = "0x14E051C", Length = "0x24")]
	[Token(Token = "0x6000948")]
	public static SqlDouble op_Implicit(double x) { }

	[Address(RVA = "0x14E0DB4", Offset = "0x14E0DB4", Length = "0xD0")]
	[Token(Token = "0x6000953")]
	public static SqlDouble op_Implicit(SqlSingle x) { }

	[Address(RVA = "0x14E0E84", Offset = "0x14E0E84", Length = "0xC4")]
	[Token(Token = "0x6000954")]
	public static SqlDouble op_Implicit(SqlMoney x) { }

	[Address(RVA = "0x14E10AC", Offset = "0x14E10AC", Length = "0xD4")]
	[Token(Token = "0x6000957")]
	public static SqlBoolean op_LessThan(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E08D4", Offset = "0x14E08D4", Length = "0x128")]
	[Token(Token = "0x600094D")]
	public static SqlDouble op_Multiply(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E07AC", Offset = "0x14E07AC", Length = "0x128")]
	[Token(Token = "0x600094C")]
	public static SqlDouble op_Subtraction(SqlDouble x, SqlDouble y) { }

	[Address(RVA = "0x14E05DC", Offset = "0x14E05DC", Length = "0xA8")]
	[Token(Token = "0x600094A")]
	public static SqlDouble op_UnaryNegation(SqlDouble x) { }

	[Address(RVA = "0x14E17EC", Offset = "0x14E17EC", Length = "0x8")]
	[Token(Token = "0x6000960")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E17F4", Offset = "0x14E17F4", Length = "0x120")]
	[Token(Token = "0x6000961")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E1914", Offset = "0x14E1914", Length = "0x13C")]
	[Token(Token = "0x6000962")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E134C", Offset = "0x14E134C", Length = "0x60")]
	[Token(Token = "0x600095B")]
	public SqlSingle ToSqlSingle() { }

	[Address(RVA = "0x14E0540", Offset = "0x14E0540", Length = "0x9C")]
	[Token(Token = "0x6000949")]
	public virtual string ToString() { }

}

