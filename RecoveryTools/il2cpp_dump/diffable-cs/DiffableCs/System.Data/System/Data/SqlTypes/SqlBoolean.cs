namespace System.Data.SqlTypes;

[Token(Token = "0x20000A7")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlBoolean : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x400034B")]
	public static readonly SqlBoolean True; //Field offset: 0x0
	[Token(Token = "0x400034C")]
	public static readonly SqlBoolean False; //Field offset: 0x1
	[Token(Token = "0x400034D")]
	public static readonly SqlBoolean Null; //Field offset: 0x2
	[Token(Token = "0x400034E")]
	public static readonly SqlBoolean Zero; //Field offset: 0x3
	[Token(Token = "0x400034F")]
	public static readonly SqlBoolean One; //Field offset: 0x4
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400034A")]
	private byte m_value; //Field offset: 0x0

	[Token(Token = "0x17000149")]
	public byte ByteValue
	{
		[Address(RVA = "0x14D5460", Offset = "0x14D5460", Length = "0x94")]
		[Token(Token = "0x6000896")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000148")]
	public bool IsFalse
	{
		[Address(RVA = "0x14D52C0", Offset = "0x14D52C0", Length = "0x10")]
		[Token(Token = "0x6000891")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000145")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D52A0", Offset = "0x14D52A0", Length = "0x10")]
		[Token(Token = "0x600088E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000147")]
	public bool IsTrue
	{
		[Address(RVA = "0x14D52B0", Offset = "0x14D52B0", Length = "0x10")]
		[Token(Token = "0x6000890")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000146")]
	public bool Value
	{
		[Address(RVA = "0x14D4CEC", Offset = "0x14D4CEC", Length = "0x54")]
		[Token(Token = "0x600088F")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x14D5DE0", Offset = "0x14D5DE0", Length = "0xA8")]
	[Token(Token = "0x60008A3")]
	private static SqlBoolean() { }

	[Address(RVA = "0x14D5284", Offset = "0x14D5284", Length = "0x1C")]
	[Token(Token = "0x600088D")]
	private SqlBoolean(int value, bool fNull) { }

	[Address(RVA = "0x14D470C", Offset = "0x14D470C", Length = "0x14")]
	[Token(Token = "0x600088B")]
	public SqlBoolean(bool value) { }

	[Address(RVA = "0x14D5218", Offset = "0x14D5218", Length = "0x6C")]
	[Token(Token = "0x600088C")]
	public SqlBoolean(int value) { }

	[Address(RVA = "0x14D5680", Offset = "0x14D5680", Length = "0x64")]
	[Token(Token = "0x6000899")]
	public static SqlBoolean And(SqlBoolean x, SqlBoolean y) { }

	[Address(RVA = "0x14D5850", Offset = "0x14D5850", Length = "0x100")]
	[Token(Token = "0x600089C")]
	public int CompareTo(SqlBoolean value) { }

	[Address(RVA = "0x14D5748", Offset = "0x14D5748", Length = "0x108")]
	[Token(Token = "0x600089B")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14D5950", Offset = "0x14D5950", Length = "0x10C")]
	[Token(Token = "0x600089D")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14D5460", Offset = "0x14D5460", Length = "0x94")]
	[Token(Token = "0x6000896")]
	public byte get_ByteValue() { }

	[Address(RVA = "0x14D52C0", Offset = "0x14D52C0", Length = "0x10")]
	[Token(Token = "0x6000891")]
	public bool get_IsFalse() { }

	[Address(RVA = "0x14D52A0", Offset = "0x14D52A0", Length = "0x10")]
	[Token(Token = "0x600088E")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D52B0", Offset = "0x14D52B0", Length = "0x10")]
	[Token(Token = "0x6000890")]
	public bool get_IsTrue() { }

	[Address(RVA = "0x14D4CEC", Offset = "0x14D4CEC", Length = "0x54")]
	[Token(Token = "0x600088F")]
	public bool get_Value() { }

	[Address(RVA = "0x14D5A5C", Offset = "0x14D5A5C", Length = "0xB4")]
	[Token(Token = "0x600089E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14D5D54", Offset = "0x14D5D54", Length = "0x8C")]
	[Token(Token = "0x60008A2")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D52E0", Offset = "0x14D52E0", Length = "0xC0")]
	[Token(Token = "0x6000894")]
	public static SqlBoolean op_BitwiseAnd(SqlBoolean x, SqlBoolean y) { }

	[Address(RVA = "0x14D53A0", Offset = "0x14D53A0", Length = "0xC0")]
	[Token(Token = "0x6000895")]
	public static SqlBoolean op_BitwiseOr(SqlBoolean x, SqlBoolean y) { }

	[Address(RVA = "0x14D55D0", Offset = "0x14D55D0", Length = "0xB0")]
	[Token(Token = "0x6000898")]
	public static SqlBoolean op_Equality(SqlBoolean x, SqlBoolean y) { }

	[Address(RVA = "0x14D52D0", Offset = "0x14D52D0", Length = "0x10")]
	[Token(Token = "0x6000892")]
	public static SqlBoolean op_Implicit(bool x) { }

	[Address(RVA = "0x14D4B5C", Offset = "0x14D4B5C", Length = "0x5C")]
	[Token(Token = "0x6000893")]
	public static bool op_True(SqlBoolean x) { }

	[Address(RVA = "0x14D56E4", Offset = "0x14D56E4", Length = "0x64")]
	[Token(Token = "0x600089A")]
	public static SqlBoolean Or(SqlBoolean x, SqlBoolean y) { }

	[Address(RVA = "0x14D5B10", Offset = "0x14D5B10", Length = "0x8")]
	[Token(Token = "0x600089F")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D5B18", Offset = "0x14D5B18", Length = "0x124")]
	[Token(Token = "0x60008A0")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14D5C3C", Offset = "0x14D5C3C", Length = "0x118")]
	[Token(Token = "0x60008A1")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14D54F4", Offset = "0x14D54F4", Length = "0xDC")]
	[Token(Token = "0x6000897")]
	public virtual string ToString() { }

}

