namespace System.Data.SqlTypes;

[Token(Token = "0x20000B6")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlString : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x40003FD")]
	public static readonly SqlString Null; //Field offset: 0x0
	[Token(Token = "0x40003FE")]
	internal static readonly UnicodeEncoding s_unicodeEncoding; //Field offset: 0x20
	[Token(Token = "0x40003FF")]
	public static readonly int IgnoreCase; //Field offset: 0x28
	[Token(Token = "0x4000400")]
	public static readonly int IgnoreWidth; //Field offset: 0x2C
	[Token(Token = "0x4000401")]
	public static readonly int IgnoreNonSpace; //Field offset: 0x30
	[Token(Token = "0x4000402")]
	public static readonly int IgnoreKanaType; //Field offset: 0x34
	[Token(Token = "0x4000403")]
	public static readonly int BinarySort; //Field offset: 0x38
	[Token(Token = "0x4000404")]
	public static readonly int BinarySort2; //Field offset: 0x3C
	[Token(Token = "0x4000405")]
	private static readonly SqlCompareOptions s_iDefaultFlag; //Field offset: 0x40
	[Token(Token = "0x4000406")]
	private static readonly CompareOptions s_iValidCompareOptionMask; //Field offset: 0x44
	[Token(Token = "0x4000407")]
	internal static readonly SqlCompareOptions s_iValidSqlCompareOptionMask; //Field offset: 0x48
	[Token(Token = "0x4000408")]
	internal static readonly int s_lcidUSEnglish; //Field offset: 0x4C
	[Token(Token = "0x4000409")]
	private static readonly int s_lcidBinary; //Field offset: 0x50
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F8")]
	private string m_value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40003F9")]
	private CompareInfo m_cmpInfo; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003FA")]
	private int m_lcid; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003FB")]
	private SqlCompareOptions m_flag; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003FC")]
	private bool m_fNotNull; //Field offset: 0x18

	[Token(Token = "0x1700016D")]
	public override bool IsNull
	{
		[Address(RVA = "0x14E9D34", Offset = "0x14E9D34", Length = "0x10")]
		[Token(Token = "0x6000A24")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700016E")]
	public string Value
	{
		[Address(RVA = "0x14E9D44", Offset = "0x14E9D44", Length = "0x8C")]
		[Token(Token = "0x6000A25")]
		 get { } //Length: 140
	}

	[Address(RVA = "0x14EB144", Offset = "0x14EB144", Length = "0xAC")]
	[Token(Token = "0x6000A3A")]
	private static SqlString() { }

	[Address(RVA = "0x14E9CA0", Offset = "0x14E9CA0", Length = "0x94")]
	[Token(Token = "0x6000A23")]
	private SqlString(int lcid, SqlCompareOptions compareOptions, string data, CompareInfo cmpInfo) { }

	[Address(RVA = "0x14E9A9C", Offset = "0x14E9A9C", Length = "0x10")]
	[Token(Token = "0x6000A20")]
	private SqlString(bool fNull) { }

	[Address(RVA = "0x14E9AAC", Offset = "0x14E9AAC", Length = "0x8C")]
	[Token(Token = "0x6000A21")]
	public SqlString(string data, int lcid, SqlCompareOptions compareOptions) { }

	[Address(RVA = "0x14E9BE4", Offset = "0x14E9BE4", Length = "0xBC")]
	[Token(Token = "0x6000A22")]
	public SqlString(string data) { }

	[Address(RVA = "0x14EA638", Offset = "0x14EA638", Length = "0x160")]
	[Token(Token = "0x6000A2B")]
	private static SqlBoolean Compare(SqlString x, SqlString y, EComparison ecExpectedResult) { }

	[Address(RVA = "0x14EA254", Offset = "0x14EA254", Length = "0x1C8")]
	[Token(Token = "0x6000A30")]
	private static int CompareBinary(SqlString x, SqlString y) { }

	[Address(RVA = "0x14EA41C", Offset = "0x14EA41C", Length = "0x178")]
	[Token(Token = "0x6000A31")]
	private static int CompareBinary2(SqlString x, SqlString y) { }

	[Address(RVA = "0x14EA594", Offset = "0x14EA594", Length = "0xA4")]
	[Token(Token = "0x6000A2E")]
	public static CompareOptions CompareOptionsFromSqlCompareOptions(SqlCompareOptions compareOptions) { }

	[Address(RVA = "0x14EAA2C", Offset = "0x14EAA2C", Length = "0xE0")]
	[Token(Token = "0x6000A33")]
	public int CompareTo(SqlString value) { }

	[Address(RVA = "0x14EA918", Offset = "0x14EA918", Length = "0x114")]
	[Token(Token = "0x6000A32")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14EAB0C", Offset = "0x14EAB0C", Length = "0x194")]
	[Token(Token = "0x6000A34")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14EA8AC", Offset = "0x14EA8AC", Length = "0x6C")]
	[Token(Token = "0x6000A2F")]
	private bool FBinarySort() { }

	[Address(RVA = "0x14E9D34", Offset = "0x14E9D34", Length = "0x10")]
	[Token(Token = "0x6000A24")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14E9D44", Offset = "0x14E9D44", Length = "0x8C")]
	[Token(Token = "0x6000A25")]
	public string get_Value() { }

	[Address(RVA = "0x14EACA0", Offset = "0x14EACA0", Length = "0x220")]
	[Token(Token = "0x6000A35")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14EB0B8", Offset = "0x14EB0B8", Length = "0x8C")]
	[Token(Token = "0x6000A39")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14E9ED0", Offset = "0x14E9ED0", Length = "0x148")]
	[Token(Token = "0x6000A29")]
	public static SqlString op_Addition(SqlString x, SqlString y) { }

	[Address(RVA = "0x14EA798", Offset = "0x14EA798", Length = "0x84")]
	[Token(Token = "0x6000A2C")]
	public static SqlBoolean op_Equality(SqlString x, SqlString y) { }

	[Address(RVA = "0x14E9E50", Offset = "0x14E9E50", Length = "0x14")]
	[Token(Token = "0x6000A27")]
	public static SqlString op_Implicit(string x) { }

	[Address(RVA = "0x14E9DD0", Offset = "0x14E9DD0", Length = "0x80")]
	[Token(Token = "0x6000A26")]
	private void SetCompareInfo() { }

	[Address(RVA = "0x14EA040", Offset = "0x14EA040", Length = "0x214")]
	[Token(Token = "0x6000A2A")]
	private static int StringCompare(SqlString x, SqlString y) { }

	[Address(RVA = "0x14EAEC0", Offset = "0x14EAEC0", Length = "0x8")]
	[Token(Token = "0x6000A36")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14EAEC8", Offset = "0x14EAEC8", Length = "0xF4")]
	[Token(Token = "0x6000A37")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14EAFBC", Offset = "0x14EAFBC", Length = "0xFC")]
	[Token(Token = "0x6000A38")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14E9E64", Offset = "0x14E9E64", Length = "0x6C")]
	[Token(Token = "0x6000A28")]
	public virtual string ToString() { }

	[Address(RVA = "0x14E9B38", Offset = "0x14E9B38", Length = "0xAC")]
	[Token(Token = "0x6000A2D")]
	private static void ValidateSqlCompareOptions(SqlCompareOptions compareOptions) { }

}

