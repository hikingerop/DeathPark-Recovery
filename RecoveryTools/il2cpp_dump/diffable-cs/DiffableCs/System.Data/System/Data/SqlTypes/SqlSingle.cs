namespace System.Data.SqlTypes;

[Token(Token = "0x20000B4")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlSingle : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003EC")]
	public static readonly SqlSingle Null; //Field offset: 0x0
	[Token(Token = "0x40003ED")]
	public static readonly SqlSingle Zero; //Field offset: 0x8
	[Token(Token = "0x40003EE")]
	public static readonly SqlSingle MinValue; //Field offset: 0x10
	[Token(Token = "0x40003EF")]
	public static readonly SqlSingle MaxValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EA")]
	private bool _fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40003EB")]
	private float _value; //Field offset: 0x4

	[Token(Token = "0x1700016B")]
	public override bool IsNull
	{
		[Address(RVA = "0x14E8270", Offset = "0x14E8270", Length = "0x10")]
		[Token(Token = "0x6000A01")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700016C")]
	public float Value
	{
		[Address(RVA = "0x14E8280", Offset = "0x14E8280", Length = "0x44")]
		[Token(Token = "0x6000A02")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x14E9A0C", Offset = "0x14E9A0C", Length = "0x90")]
	[Token(Token = "0x6000A1F")]
	private static SqlSingle() { }

	[Address(RVA = "0x14E820C", Offset = "0x14E820C", Length = "0x64")]
	[Token(Token = "0x6000A00")]
	public SqlSingle(double value) { }

	[Address(RVA = "0x14E8194", Offset = "0x14E8194", Length = "0xC")]
	[Token(Token = "0x60009FE")]
	private SqlSingle(bool fNull) { }

	[Address(RVA = "0x14E81A0", Offset = "0x14E81A0", Length = "0x6C")]
	[Token(Token = "0x60009FF")]
	public SqlSingle(float value) { }

	[Address(RVA = "0x14E9344", Offset = "0x14E9344", Length = "0x148")]
	[Token(Token = "0x6000A18")]
	public int CompareTo(SqlSingle value) { }

	[Address(RVA = "0x14E9240", Offset = "0x14E9240", Length = "0x104")]
	[Token(Token = "0x6000A17")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E9550", Offset = "0x14E9550", Length = "0x138")]
	[Token(Token = "0x6000A19")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14E8270", Offset = "0x14E8270", Length = "0x10")]
	[Token(Token = "0x6000A01")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14E8280", Offset = "0x14E8280", Length = "0x44")]
	[Token(Token = "0x6000A02")]
	public float get_Value() { }

	[Address(RVA = "0x14E9688", Offset = "0x14E9688", Length = "0x94")]
	[Token(Token = "0x6000A1A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E9980", Offset = "0x14E9980", Length = "0x8C")]
	[Token(Token = "0x6000A1E")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E9180", Offset = "0x14E9180", Length = "0x64")]
	[Token(Token = "0x6000A15")]
	public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E911C", Offset = "0x14E911C", Length = "0x64")]
	[Token(Token = "0x6000A14")]
	public static SqlBoolean LessThan(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8428", Offset = "0x14E8428", Length = "0x11C")]
	[Token(Token = "0x6000A06")]
	public static SqlSingle op_Addition(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E877C", Offset = "0x14E877C", Length = "0x154")]
	[Token(Token = "0x6000A09")]
	public static SqlSingle op_Division(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8E7C", Offset = "0x14E8E7C", Length = "0xE0")]
	[Token(Token = "0x6000A11")]
	public static SqlBoolean op_Equality(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8DB0", Offset = "0x14E8DB0", Length = "0xCC")]
	[Token(Token = "0x6000A10")]
	public static SqlSingle op_Explicit(SqlDouble x) { }

	[Address(RVA = "0x14E903C", Offset = "0x14E903C", Length = "0xE0")]
	[Token(Token = "0x6000A13")]
	public static SqlBoolean op_GreaterThan(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8CE4", Offset = "0x14E8CE4", Length = "0xCC")]
	[Token(Token = "0x6000A0F")]
	public static SqlSingle op_Implicit(SqlDecimal x) { }

	[Address(RVA = "0x14E82FC", Offset = "0x14E82FC", Length = "0x18")]
	[Token(Token = "0x6000A03")]
	public static SqlSingle op_Implicit(float x) { }

	[Address(RVA = "0x14E8B48", Offset = "0x14E8B48", Length = "0xD0")]
	[Token(Token = "0x6000A0D")]
	public static SqlSingle op_Implicit(SqlInt64 x) { }

	[Address(RVA = "0x14E88D0", Offset = "0x14E88D0", Length = "0xD4")]
	[Token(Token = "0x6000A0A")]
	public static SqlSingle op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14E8C18", Offset = "0x14E8C18", Length = "0xCC")]
	[Token(Token = "0x6000A0E")]
	public static SqlSingle op_Implicit(SqlMoney x) { }

	[Address(RVA = "0x14E89A4", Offset = "0x14E89A4", Length = "0xD4")]
	[Token(Token = "0x6000A0B")]
	public static SqlSingle op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14E8A78", Offset = "0x14E8A78", Length = "0xD0")]
	[Token(Token = "0x6000A0C")]
	public static SqlSingle op_Implicit(SqlInt32 x) { }

	[Address(RVA = "0x14E8F5C", Offset = "0x14E8F5C", Length = "0xE0")]
	[Token(Token = "0x6000A12")]
	public static SqlBoolean op_LessThan(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8660", Offset = "0x14E8660", Length = "0x11C")]
	[Token(Token = "0x6000A08")]
	public static SqlSingle op_Multiply(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8544", Offset = "0x14E8544", Length = "0x11C")]
	[Token(Token = "0x6000A07")]
	public static SqlSingle op_Subtraction(SqlSingle x, SqlSingle y) { }

	[Address(RVA = "0x14E8388", Offset = "0x14E8388", Length = "0xA0")]
	[Token(Token = "0x6000A05")]
	public static SqlSingle op_UnaryNegation(SqlSingle x) { }

	[Address(RVA = "0x14E971C", Offset = "0x14E971C", Length = "0x8")]
	[Token(Token = "0x6000A1B")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E9724", Offset = "0x14E9724", Length = "0x120")]
	[Token(Token = "0x6000A1C")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E9844", Offset = "0x14E9844", Length = "0x13C")]
	[Token(Token = "0x6000A1D")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E91E4", Offset = "0x14E91E4", Length = "0x5C")]
	[Token(Token = "0x6000A16")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14E8314", Offset = "0x14E8314", Length = "0x74")]
	[Token(Token = "0x6000A04")]
	public virtual string ToString() { }

}

