namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[Token(Token = "0x20000A6")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlBinary : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x4000349")]
	public static readonly SqlBinary Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000348")]
	private Byte[] _value; //Field offset: 0x0

	[Token(Token = "0x17000143")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D42EC", Offset = "0x14D42EC", Length = "0x10")]
		[Token(Token = "0x6000879")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000144")]
	public Byte[] Value
	{
		[Address(RVA = "0x14D42FC", Offset = "0x14D42FC", Length = "0xD4")]
		[Token(Token = "0x600087A")]
		 get { } //Length: 212
	}

	[Address(RVA = "0x14D51D0", Offset = "0x14D51D0", Length = "0x48")]
	[Token(Token = "0x600088A")]
	private static SqlBinary() { }

	[Address(RVA = "0x14D426C", Offset = "0x14D426C", Length = "0x8")]
	[Token(Token = "0x6000877")]
	private SqlBinary(bool fNull) { }

	[Address(RVA = "0x14D4274", Offset = "0x14D4274", Length = "0x78")]
	[Token(Token = "0x6000878")]
	public SqlBinary(Byte[] value) { }

	[Address(RVA = "0x14D4918", Offset = "0x14D4918", Length = "0x108")]
	[Token(Token = "0x6000881")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14D4A20", Offset = "0x14D4A20", Length = "0x13C")]
	[Token(Token = "0x6000882")]
	public int CompareTo(SqlBinary value) { }

	[Address(RVA = "0x14D4BB8", Offset = "0x14D4BB8", Length = "0x134")]
	[Token(Token = "0x6000883")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14D42EC", Offset = "0x14D42EC", Length = "0x10")]
	[Token(Token = "0x6000879")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D42FC", Offset = "0x14D42FC", Length = "0xD4")]
	[Token(Token = "0x600087A")]
	public Byte[] get_Value() { }

	[Address(RVA = "0x14D4DA0", Offset = "0x14D4DA0", Length = "0xC8")]
	[Token(Token = "0x6000885")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14D5144", Offset = "0x14D5144", Length = "0x8C")]
	[Token(Token = "0x6000889")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D4D40", Offset = "0x14D4D40", Length = "0x60")]
	[Token(Token = "0x6000884")]
	internal static int HashByteArray(Byte[] rgbValue, int length) { }

	[Address(RVA = "0x14D4610", Offset = "0x14D4610", Length = "0xFC")]
	[Token(Token = "0x600087E")]
	public static SqlBoolean op_Equality(SqlBinary x, SqlBinary y) { }

	[Address(RVA = "0x14D481C", Offset = "0x14D481C", Length = "0xFC")]
	[Token(Token = "0x6000880")]
	public static SqlBoolean op_GreaterThan(SqlBinary x, SqlBinary y) { }

	[Address(RVA = "0x14D43D0", Offset = "0x14D43D0", Length = "0x1C")]
	[Token(Token = "0x600087B")]
	public static SqlBinary op_Implicit(Byte[] x) { }

	[Address(RVA = "0x14D4720", Offset = "0x14D4720", Length = "0xFC")]
	[Token(Token = "0x600087F")]
	public static SqlBoolean op_LessThan(SqlBinary x, SqlBinary y) { }

	[Address(RVA = "0x14D4504", Offset = "0x14D4504", Length = "0x10C")]
	[Token(Token = "0x600087D")]
	private static EComparison PerformCompareByte(Byte[] x, Byte[] y) { }

	[Address(RVA = "0x14D4E68", Offset = "0x14D4E68", Length = "0x8")]
	[Token(Token = "0x6000886")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D4E70", Offset = "0x14D4E70", Length = "0x1A8")]
	[Token(Token = "0x6000887")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14D5018", Offset = "0x14D5018", Length = "0x12C")]
	[Token(Token = "0x6000888")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14D43EC", Offset = "0x14D43EC", Length = "0x118")]
	[Token(Token = "0x600087C")]
	public virtual string ToString() { }

}

