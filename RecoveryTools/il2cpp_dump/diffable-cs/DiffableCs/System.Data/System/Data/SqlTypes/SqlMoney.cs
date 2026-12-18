namespace System.Data.SqlTypes;

[Token(Token = "0x20000B3")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlMoney : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003E1")]
	internal static readonly int s_iMoneyScale; //Field offset: 0x0
	[Token(Token = "0x40003E2")]
	private static readonly long s_lTickBase; //Field offset: 0x8
	[Token(Token = "0x40003E3")]
	private static readonly double s_dTickBase; //Field offset: 0x10
	[Token(Token = "0x40003E4")]
	private static readonly long s_minLong; //Field offset: 0x18
	[Token(Token = "0x40003E5")]
	private static readonly long s_maxLong; //Field offset: 0x20
	[Token(Token = "0x40003E6")]
	public static readonly SqlMoney Null; //Field offset: 0x28
	[Token(Token = "0x40003E7")]
	public static readonly SqlMoney Zero; //Field offset: 0x38
	[Token(Token = "0x40003E8")]
	public static readonly SqlMoney MinValue; //Field offset: 0x48
	[Token(Token = "0x40003E9")]
	public static readonly SqlMoney MaxValue; //Field offset: 0x58
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003DF")]
	private bool _fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40003E0")]
	private long _value; //Field offset: 0x8

	[Token(Token = "0x17000169")]
	public override bool IsNull
	{
		[Address(RVA = "0x14DE7F0", Offset = "0x14DE7F0", Length = "0x10")]
		[Token(Token = "0x60009DD")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700016A")]
	public decimal Value
	{
		[Address(RVA = "0x14E6910", Offset = "0x14E6910", Length = "0x90")]
		[Token(Token = "0x60009DE")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x14E80CC", Offset = "0x14E80CC", Length = "0xC8")]
	[Token(Token = "0x60009FD")]
	private static SqlMoney() { }

	[Address(RVA = "0x14E67B4", Offset = "0x14E67B4", Length = "0x15C")]
	[Token(Token = "0x60009DC")]
	public SqlMoney(decimal value) { }

	[Address(RVA = "0x14E66BC", Offset = "0x14E66BC", Length = "0xF8")]
	[Token(Token = "0x60009DB")]
	public SqlMoney(long value) { }

	[Address(RVA = "0x14E6624", Offset = "0x14E6624", Length = "0xC")]
	[Token(Token = "0x60009D8")]
	private SqlMoney(bool fNull) { }

	[Address(RVA = "0x14E6630", Offset = "0x14E6630", Length = "0x10")]
	[Token(Token = "0x60009D9")]
	internal SqlMoney(long value, int ignored) { }

	[Address(RVA = "0x14E6640", Offset = "0x14E6640", Length = "0x7C")]
	[Token(Token = "0x60009DA")]
	public SqlMoney(int value) { }

	[Address(RVA = "0x14E7A68", Offset = "0x14E7A68", Length = "0x15C")]
	[Token(Token = "0x60009F6")]
	public int CompareTo(SqlMoney value) { }

	[Address(RVA = "0x14E795C", Offset = "0x14E795C", Length = "0x10C")]
	[Token(Token = "0x60009F5")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E7BC4", Offset = "0x14E7BC4", Length = "0x144")]
	[Token(Token = "0x60009F7")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14DE7F0", Offset = "0x14DE7F0", Length = "0x10")]
	[Token(Token = "0x60009DD")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14E6910", Offset = "0x14E6910", Length = "0x90")]
	[Token(Token = "0x60009DE")]
	public decimal get_Value() { }

	[Address(RVA = "0x14E7D08", Offset = "0x14E7D08", Length = "0x70")]
	[Token(Token = "0x60009F8")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E8040", Offset = "0x14E8040", Length = "0x8C")]
	[Token(Token = "0x60009FC")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E77FC", Offset = "0x14E77FC", Length = "0x7C")]
	[Token(Token = "0x60009F2")]
	public static SqlBoolean GreaterThan(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E7780", Offset = "0x14E7780", Length = "0x7C")]
	[Token(Token = "0x60009F1")]
	public static SqlBoolean LessThan(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E6C38", Offset = "0x14E6C38", Length = "0x1A8")]
	[Token(Token = "0x60009E5")]
	public static SqlMoney op_Addition(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E70C0", Offset = "0x14E70C0", Length = "0x138")]
	[Token(Token = "0x60009E8")]
	public static SqlMoney op_Division(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E751C", Offset = "0x14E751C", Length = "0xCC")]
	[Token(Token = "0x60009EE")]
	public static SqlBoolean op_Equality(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14DF7CC", Offset = "0x14DF7CC", Length = "0xD4")]
	[Token(Token = "0x60009ED")]
	public static SqlMoney op_Explicit(SqlDecimal x) { }

	[Address(RVA = "0x14E76B4", Offset = "0x14E76B4", Length = "0xCC")]
	[Token(Token = "0x60009F0")]
	public static SqlBoolean op_GreaterThan(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E7454", Offset = "0x14E7454", Length = "0xC8")]
	[Token(Token = "0x60009EC")]
	public static SqlMoney op_Implicit(SqlInt64 x) { }

	[Address(RVA = "0x14E71F8", Offset = "0x14E71F8", Length = "0xCC")]
	[Token(Token = "0x60009E9")]
	public static SqlMoney op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E69A0", Offset = "0x14E69A0", Length = "0x2C")]
	[Token(Token = "0x60009E1")]
	public static SqlMoney op_Implicit(decimal x) { }

	[Address(RVA = "0x14E738C", Offset = "0x14E738C", Length = "0xC8")]
	[Token(Token = "0x60009EB")]
	public static SqlMoney op_Implicit(SqlInt32 x) { }

	[Address(RVA = "0x14E69CC", Offset = "0x14E69CC", Length = "0x5C")]
	[Token(Token = "0x60009E2")]
	public static SqlMoney op_Implicit(long x) { }

	[Address(RVA = "0x14E72C4", Offset = "0x14E72C4", Length = "0xC8")]
	[Token(Token = "0x60009EA")]
	public static SqlMoney op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14E75E8", Offset = "0x14E75E8", Length = "0xCC")]
	[Token(Token = "0x60009EF")]
	public static SqlBoolean op_LessThan(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E6F88", Offset = "0x14E6F88", Length = "0x138")]
	[Token(Token = "0x60009E7")]
	public static SqlMoney op_Multiply(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E6DE0", Offset = "0x14E6DE0", Length = "0x1A8")]
	[Token(Token = "0x60009E6")]
	public static SqlMoney op_Subtraction(SqlMoney x, SqlMoney y) { }

	[Address(RVA = "0x14E6B50", Offset = "0x14E6B50", Length = "0xE8")]
	[Token(Token = "0x60009E4")]
	public static SqlMoney op_UnaryNegation(SqlMoney x) { }

	[Address(RVA = "0x14E7D78", Offset = "0x14E7D78", Length = "0x8")]
	[Token(Token = "0x60009F9")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E7D80", Offset = "0x14E7D80", Length = "0x170")]
	[Token(Token = "0x60009FA")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E7EF0", Offset = "0x14E7EF0", Length = "0x150")]
	[Token(Token = "0x60009FB")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14DE800", Offset = "0x14DE800", Length = "0x114")]
	[Token(Token = "0x60009DF")]
	public decimal ToDecimal() { }

	[Address(RVA = "0x14E0F48", Offset = "0x14E0F48", Length = "0x90")]
	[Token(Token = "0x60009E0")]
	public double ToDouble() { }

	[Address(RVA = "0x14E78D4", Offset = "0x14E78D4", Length = "0x88")]
	[Token(Token = "0x60009F4")]
	public SqlDecimal ToSqlDecimal() { }

	[Address(RVA = "0x14E7878", Offset = "0x14E7878", Length = "0x5C")]
	[Token(Token = "0x60009F3")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14E6A28", Offset = "0x14E6A28", Length = "0x128")]
	[Token(Token = "0x60009E3")]
	public virtual string ToString() { }

}

