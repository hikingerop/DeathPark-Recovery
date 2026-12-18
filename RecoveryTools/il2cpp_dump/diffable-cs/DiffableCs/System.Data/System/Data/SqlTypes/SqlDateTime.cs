namespace System.Data.SqlTypes;

[Token(Token = "0x20000AC")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlDateTime : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x4000368")]
	private static readonly double s_SQLTicksPerMillisecond; //Field offset: 0x0
	[Token(Token = "0x4000369")]
	public static readonly int SQLTicksPerSecond; //Field offset: 0x8
	[Token(Token = "0x400036A")]
	public static readonly int SQLTicksPerMinute; //Field offset: 0xC
	[Token(Token = "0x400036B")]
	public static readonly int SQLTicksPerHour; //Field offset: 0x10
	[Token(Token = "0x400036C")]
	private static readonly int s_SQLTicksPerDay; //Field offset: 0x14
	[Token(Token = "0x400036D")]
	private static readonly long s_ticksPerSecond; //Field offset: 0x18
	[Token(Token = "0x400036E")]
	private static readonly DateTime s_SQLBaseDate; //Field offset: 0x20
	[Token(Token = "0x400036F")]
	private static readonly long s_SQLBaseDateTicks; //Field offset: 0x28
	[Token(Token = "0x4000370")]
	private static readonly int s_minYear; //Field offset: 0x30
	[Token(Token = "0x4000371")]
	private static readonly int s_maxYear; //Field offset: 0x34
	[Token(Token = "0x4000372")]
	private static readonly int s_minDay; //Field offset: 0x38
	[Token(Token = "0x4000373")]
	private static readonly int s_maxDay; //Field offset: 0x3C
	[Token(Token = "0x4000374")]
	private static readonly int s_minTime; //Field offset: 0x40
	[Token(Token = "0x4000375")]
	private static readonly int s_maxTime; //Field offset: 0x44
	[Token(Token = "0x4000376")]
	private static readonly int s_dayBase; //Field offset: 0x48
	[Token(Token = "0x4000377")]
	private static readonly Int32[] s_daysToMonth365; //Field offset: 0x50
	[Token(Token = "0x4000378")]
	private static readonly Int32[] s_daysToMonth366; //Field offset: 0x58
	[Token(Token = "0x4000379")]
	private static readonly DateTime s_minDateTime; //Field offset: 0x60
	[Token(Token = "0x400037A")]
	private static readonly DateTime s_maxDateTime; //Field offset: 0x68
	[Token(Token = "0x400037B")]
	private static readonly TimeSpan s_minTimeSpan; //Field offset: 0x70
	[Token(Token = "0x400037C")]
	private static readonly TimeSpan s_maxTimeSpan; //Field offset: 0x78
	[Token(Token = "0x400037D")]
	private static readonly string s_ISO8601_DateTimeFormat; //Field offset: 0x80
	[Token(Token = "0x400037E")]
	private static readonly String[] s_dateTimeFormats; //Field offset: 0x88
	[Token(Token = "0x400037F")]
	public static readonly SqlDateTime MinValue; //Field offset: 0x90
	[Token(Token = "0x4000380")]
	public static readonly SqlDateTime MaxValue; //Field offset: 0x9C
	[Token(Token = "0x4000381")]
	public static readonly SqlDateTime Null; //Field offset: 0xA8
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000365")]
	private bool m_fNotNull; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000366")]
	private int m_day; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000367")]
	private int m_time; //Field offset: 0x8

	[Token(Token = "0x17000158")]
	public int DayTicks
	{
		[Address(RVA = "0x14D8B0C", Offset = "0x14D8B0C", Length = "0x48")]
		[Token(Token = "0x60008EA")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000156")]
	public override bool IsNull
	{
		[Address(RVA = "0x14D8708", Offset = "0x14D8708", Length = "0x10")]
		[Token(Token = "0x60008E4")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000159")]
	public int TimeTicks
	{
		[Address(RVA = "0x14D8B54", Offset = "0x14D8B54", Length = "0x48")]
		[Token(Token = "0x60008EB")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000157")]
	public DateTime Value
	{
		[Address(RVA = "0x14D8A70", Offset = "0x14D8A70", Length = "0x9C")]
		[Token(Token = "0x60008E9")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x14D98D4", Offset = "0x14D98D4", Length = "0x404")]
	[Token(Token = "0x60008FB")]
	private static SqlDateTime() { }

	[Address(RVA = "0x14D85E4", Offset = "0x14D85E4", Length = "0x124")]
	[Token(Token = "0x60008E3")]
	public SqlDateTime(int dayTicks, int timeTicks) { }

	[Address(RVA = "0x14D8478", Offset = "0x14D8478", Length = "0xC")]
	[Token(Token = "0x60008E1")]
	private SqlDateTime(bool fNull) { }

	[Address(RVA = "0x14D8484", Offset = "0x14D8484", Length = "0x6C")]
	[Token(Token = "0x60008E2")]
	public SqlDateTime(DateTime value) { }

	[Address(RVA = "0x14D9178", Offset = "0x14D9178", Length = "0x164")]
	[Token(Token = "0x60008F4")]
	public int CompareTo(SqlDateTime value) { }

	[Address(RVA = "0x14D9068", Offset = "0x14D9068", Length = "0x110")]
	[Token(Token = "0x60008F3")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14D92DC", Offset = "0x14D92DC", Length = "0x14C")]
	[Token(Token = "0x60008F5")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14D84F0", Offset = "0x14D84F0", Length = "0xF4")]
	[Token(Token = "0x60008E8")]
	private static SqlDateTime FromDateTime(DateTime value) { }

	[Address(RVA = "0x14D8868", Offset = "0x14D8868", Length = "0x208")]
	[Token(Token = "0x60008E7")]
	private static SqlDateTime FromTimeSpan(TimeSpan value) { }

	[Address(RVA = "0x14D8B0C", Offset = "0x14D8B0C", Length = "0x48")]
	[Token(Token = "0x60008EA")]
	public int get_DayTicks() { }

	[Address(RVA = "0x14D8708", Offset = "0x14D8708", Length = "0x10")]
	[Token(Token = "0x60008E4")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14D8B54", Offset = "0x14D8B54", Length = "0x48")]
	[Token(Token = "0x60008EB")]
	public int get_TimeTicks() { }

	[Address(RVA = "0x14D8A70", Offset = "0x14D8A70", Length = "0x9C")]
	[Token(Token = "0x60008E9")]
	public DateTime get_Value() { }

	[Address(RVA = "0x14D9428", Offset = "0x14D9428", Length = "0xBC")]
	[Token(Token = "0x60008F6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14D9848", Offset = "0x14D9848", Length = "0x8C")]
	[Token(Token = "0x60008FA")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14D8FEC", Offset = "0x14D8FEC", Length = "0x7C")]
	[Token(Token = "0x60008F2")]
	public static SqlBoolean GreaterThan(SqlDateTime x, SqlDateTime y) { }

	[Address(RVA = "0x14D8F70", Offset = "0x14D8F70", Length = "0x7C")]
	[Token(Token = "0x60008F1")]
	public static SqlBoolean LessThan(SqlDateTime x, SqlDateTime y) { }

	[Address(RVA = "0x14D8CC0", Offset = "0x14D8CC0", Length = "0xD8")]
	[Token(Token = "0x60008EE")]
	public static SqlBoolean op_Equality(SqlDateTime x, SqlDateTime y) { }

	[Address(RVA = "0x14D8E84", Offset = "0x14D8E84", Length = "0xEC")]
	[Token(Token = "0x60008F0")]
	public static SqlBoolean op_GreaterThan(SqlDateTime x, SqlDateTime y) { }

	[Address(RVA = "0x14D8B9C", Offset = "0x14D8B9C", Length = "0x30")]
	[Token(Token = "0x60008EC")]
	public static SqlDateTime op_Implicit(DateTime value) { }

	[Address(RVA = "0x14D8D98", Offset = "0x14D8D98", Length = "0xEC")]
	[Token(Token = "0x60008EF")]
	public static SqlBoolean op_LessThan(SqlDateTime x, SqlDateTime y) { }

	[Address(RVA = "0x14D94E4", Offset = "0x14D94E4", Length = "0x8")]
	[Token(Token = "0x60008F7")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14D94EC", Offset = "0x14D94EC", Length = "0x200")]
	[Token(Token = "0x60008F8")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14D96EC", Offset = "0x14D96EC", Length = "0x15C")]
	[Token(Token = "0x60008F9")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14D87C0", Offset = "0x14D87C0", Length = "0xA8")]
	[Token(Token = "0x60008E6")]
	private static DateTime ToDateTime(SqlDateTime value) { }

	[Address(RVA = "0x14D8BCC", Offset = "0x14D8BCC", Length = "0xF4")]
	[Token(Token = "0x60008ED")]
	public virtual string ToString() { }

	[Address(RVA = "0x14D8718", Offset = "0x14D8718", Length = "0xA8")]
	[Token(Token = "0x60008E5")]
	private static TimeSpan ToTimeSpan(SqlDateTime value) { }

}

