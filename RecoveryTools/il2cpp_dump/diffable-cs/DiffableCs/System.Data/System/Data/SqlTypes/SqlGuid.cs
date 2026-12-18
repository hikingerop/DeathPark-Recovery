namespace System.Data.SqlTypes;

[Token(Token = "0x20000AF")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlGuid : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003C4")]
	private static readonly int s_sizeOfGuid; //Field offset: 0x0
	[Token(Token = "0x40003C5")]
	private static readonly Int32[] s_rgiGuidOrder; //Field offset: 0x8
	[Token(Token = "0x40003C7")]
	public static readonly SqlGuid Null; //Field offset: 0x10
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003C6")]
	private Byte[] m_value; //Field offset: 0x0

	[Token(Token = "0x17000161")]
	public override bool IsNull
	{
		[Address(RVA = "0x14E1BA0", Offset = "0x14E1BA0", Length = "0x10")]
		[Token(Token = "0x6000967")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000162")]
	public Guid Value
	{
		[Address(RVA = "0x14E1BB0", Offset = "0x14E1BB0", Length = "0xA8")]
		[Token(Token = "0x6000968")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x14E27C0", Offset = "0x14E27C0", Length = "0xA4")]
	[Token(Token = "0x6000977")]
	private static SqlGuid() { }

	[Address(RVA = "0x14E1B6C", Offset = "0x14E1B6C", Length = "0x8")]
	[Token(Token = "0x6000965")]
	private SqlGuid(bool fNull) { }

	[Address(RVA = "0x14E1B74", Offset = "0x14E1B74", Length = "0x2C")]
	[Token(Token = "0x6000966")]
	public SqlGuid(Guid g) { }

	[Address(RVA = "0x14E1D28", Offset = "0x14E1D28", Length = "0xF8")]
	[Token(Token = "0x600096B")]
	private static EComparison Compare(SqlGuid x, SqlGuid y) { }

	[Address(RVA = "0x14E20B4", Offset = "0x14E20B4", Length = "0x108")]
	[Token(Token = "0x600096F")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14E21BC", Offset = "0x14E21BC", Length = "0x13C")]
	[Token(Token = "0x6000970")]
	public int CompareTo(SqlGuid value) { }

	[Address(RVA = "0x14E22F8", Offset = "0x14E22F8", Length = "0x134")]
	[Token(Token = "0x6000971")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14E1BA0", Offset = "0x14E1BA0", Length = "0x10")]
	[Token(Token = "0x6000967")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14E1BB0", Offset = "0x14E1BB0", Length = "0xA8")]
	[Token(Token = "0x6000968")]
	public Guid get_Value() { }

	[Address(RVA = "0x14E242C", Offset = "0x14E242C", Length = "0x94")]
	[Token(Token = "0x6000972")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E2734", Offset = "0x14E2734", Length = "0x8C")]
	[Token(Token = "0x6000976")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E1E20", Offset = "0x14E1E20", Length = "0xDC")]
	[Token(Token = "0x600096C")]
	public static SqlBoolean op_Equality(SqlGuid x, SqlGuid y) { }

	[Address(RVA = "0x14E1FD8", Offset = "0x14E1FD8", Length = "0xDC")]
	[Token(Token = "0x600096E")]
	public static SqlBoolean op_GreaterThan(SqlGuid x, SqlGuid y) { }

	[Address(RVA = "0x14E1C58", Offset = "0x14E1C58", Length = "0x24")]
	[Token(Token = "0x6000969")]
	public static SqlGuid op_Implicit(Guid x) { }

	[Address(RVA = "0x14E1EFC", Offset = "0x14E1EFC", Length = "0xDC")]
	[Token(Token = "0x600096D")]
	public static SqlBoolean op_LessThan(SqlGuid x, SqlGuid y) { }

	[Address(RVA = "0x14E24C0", Offset = "0x14E24C0", Length = "0x8")]
	[Token(Token = "0x6000973")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14E24C8", Offset = "0x14E24C8", Length = "0x120")]
	[Token(Token = "0x6000974")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14E25E8", Offset = "0x14E25E8", Length = "0x14C")]
	[Token(Token = "0x6000975")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E1C7C", Offset = "0x14E1C7C", Length = "0xAC")]
	[Token(Token = "0x600096A")]
	public virtual string ToString() { }

}

