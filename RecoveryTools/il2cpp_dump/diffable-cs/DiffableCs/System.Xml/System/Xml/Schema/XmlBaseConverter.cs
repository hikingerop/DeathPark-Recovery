namespace System.Xml.Schema;

[Token(Token = "0x2000255")]
internal abstract class XmlBaseConverter : XmlValueConverter
{
	[Token(Token = "0x4000C84")]
	protected static readonly Type ICollectionType; //Field offset: 0x0
	[Token(Token = "0x4000C85")]
	protected static readonly Type IEnumerableType; //Field offset: 0x8
	[Token(Token = "0x4000C86")]
	protected static readonly Type IListType; //Field offset: 0x10
	[Token(Token = "0x4000C87")]
	protected static readonly Type ObjectArrayType; //Field offset: 0x18
	[Token(Token = "0x4000C88")]
	protected static readonly Type StringArrayType; //Field offset: 0x20
	[Token(Token = "0x4000C89")]
	protected static readonly Type XmlAtomicValueArrayType; //Field offset: 0x28
	[Token(Token = "0x4000C8A")]
	protected static readonly Type DecimalType; //Field offset: 0x30
	[Token(Token = "0x4000C8B")]
	protected static readonly Type Int32Type; //Field offset: 0x38
	[Token(Token = "0x4000C8C")]
	protected static readonly Type Int64Type; //Field offset: 0x40
	[Token(Token = "0x4000C8D")]
	protected static readonly Type StringType; //Field offset: 0x48
	[Token(Token = "0x4000C8E")]
	protected static readonly Type XmlAtomicValueType; //Field offset: 0x50
	[Token(Token = "0x4000C8F")]
	protected static readonly Type ObjectType; //Field offset: 0x58
	[Token(Token = "0x4000C90")]
	protected static readonly Type ByteType; //Field offset: 0x60
	[Token(Token = "0x4000C91")]
	protected static readonly Type Int16Type; //Field offset: 0x68
	[Token(Token = "0x4000C92")]
	protected static readonly Type SByteType; //Field offset: 0x70
	[Token(Token = "0x4000C93")]
	protected static readonly Type UInt16Type; //Field offset: 0x78
	[Token(Token = "0x4000C94")]
	protected static readonly Type UInt32Type; //Field offset: 0x80
	[Token(Token = "0x4000C95")]
	protected static readonly Type UInt64Type; //Field offset: 0x88
	[Token(Token = "0x4000C96")]
	protected static readonly Type XPathItemType; //Field offset: 0x90
	[Token(Token = "0x4000C97")]
	protected static readonly Type DoubleType; //Field offset: 0x98
	[Token(Token = "0x4000C98")]
	protected static readonly Type SingleType; //Field offset: 0xA0
	[Token(Token = "0x4000C99")]
	protected static readonly Type DateTimeType; //Field offset: 0xA8
	[Token(Token = "0x4000C9A")]
	protected static readonly Type DateTimeOffsetType; //Field offset: 0xB0
	[Token(Token = "0x4000C9B")]
	protected static readonly Type BooleanType; //Field offset: 0xB8
	[Token(Token = "0x4000C9C")]
	protected static readonly Type ByteArrayType; //Field offset: 0xC0
	[Token(Token = "0x4000C9D")]
	protected static readonly Type XmlQualifiedNameType; //Field offset: 0xC8
	[Token(Token = "0x4000C9E")]
	protected static readonly Type UriType; //Field offset: 0xD0
	[Token(Token = "0x4000C9F")]
	protected static readonly Type TimeSpanType; //Field offset: 0xD8
	[Token(Token = "0x4000CA0")]
	protected static readonly Type XPathNavigatorType; //Field offset: 0xE0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C81")]
	private XmlSchemaType schemaType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C82")]
	private XmlTypeCode typeCode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C83")]
	private Type clrTypeDefault; //Field offset: 0x20

	[Token(Token = "0x17000678")]
	protected Type DefaultClrType
	{
		[Address(RVA = "0x15D33F8", Offset = "0x15D33F8", Length = "0x8")]
		[Token(Token = "0x60017A9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000675")]
	protected XmlSchemaType SchemaType
	{
		[Address(RVA = "0x15D31D8", Offset = "0x15D31D8", Length = "0x8")]
		[Token(Token = "0x60017A6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000676")]
	protected XmlTypeCode TypeCode
	{
		[Address(RVA = "0x15D31E0", Offset = "0x15D31E0", Length = "0x8")]
		[Token(Token = "0x60017A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000677")]
	protected string XmlTypeName
	{
		[Address(RVA = "0x15D31E8", Offset = "0x15D31E8", Length = "0xF4")]
		[Token(Token = "0x60017A8")]
		 get { } //Length: 244
	}

	[Address(RVA = "0x15D5D64", Offset = "0x15D5D64", Length = "0x4DC")]
	[Token(Token = "0x60017E6")]
	private static XmlBaseConverter() { }

	[Address(RVA = "0x15D0790", Offset = "0x15D0790", Length = "0x44")]
	[Token(Token = "0x600176C")]
	protected XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault) { }

	[Address(RVA = "0x15D0574", Offset = "0x15D0574", Length = "0xE0")]
	[Token(Token = "0x6001769")]
	protected XmlBaseConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15D0654", Offset = "0x15D0654", Length = "0xE0")]
	[Token(Token = "0x600176A")]
	protected XmlBaseConverter(XmlTypeCode typeCode) { }

	[Address(RVA = "0x15D0734", Offset = "0x15D0734", Length = "0x5C")]
	[Token(Token = "0x600176B")]
	protected XmlBaseConverter(XmlBaseConverter converterAtomic) { }

	[Address(RVA = "0x15D44A8", Offset = "0x15D44A8", Length = "0x14")]
	[Token(Token = "0x60017C4")]
	protected static string AnyUriToString(Uri value) { }

	[Address(RVA = "0x15D44BC", Offset = "0x15D44BC", Length = "0x58")]
	[Token(Token = "0x60017C5")]
	protected static string Base64BinaryToString(Byte[] value) { }

	[Address(RVA = "0x15D36EC", Offset = "0x15D36EC", Length = "0x54")]
	[Token(Token = "0x60017AD")]
	protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D3004", Offset = "0x15D3004", Length = "0xB4")]
	[Token(Token = "0x60017A0")]
	public virtual object ChangeType(decimal value, Type destinationType) { }

	[Address(RVA = "0x15D30B8", Offset = "0x15D30B8", Length = "0x54")]
	[Token(Token = "0x60017A1")]
	public virtual object ChangeType(double value, Type destinationType) { }

	[Address(RVA = "0x15D310C", Offset = "0x15D310C", Length = "0x54")]
	[Token(Token = "0x60017A2")]
	public virtual object ChangeType(int value, Type destinationType) { }

	[Address(RVA = "0x15D3160", Offset = "0x15D3160", Length = "0x54")]
	[Token(Token = "0x60017A3")]
	public virtual object ChangeType(long value, Type destinationType) { }

	[Address(RVA = "0x15D31B4", Offset = "0x15D31B4", Length = "0x10")]
	[Token(Token = "0x60017A4")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D31C4", Offset = "0x15D31C4", Length = "0x14")]
	[Token(Token = "0x60017A5")]
	public virtual object ChangeType(object value, Type destinationType) { }

	[Address(RVA = "0x15D2F7C", Offset = "0x15D2F7C", Length = "0x88")]
	[Token(Token = "0x600179F")]
	public virtual object ChangeType(DateTime value, Type destinationType) { }

	[Address(RVA = "0x15D2F28", Offset = "0x15D2F28", Length = "0x54")]
	[Token(Token = "0x600179E")]
	public virtual object ChangeType(bool value, Type destinationType) { }

	[Address(RVA = "0x15D349C", Offset = "0x15D349C", Length = "0x250")]
	[Token(Token = "0x60017AB")]
	protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType) { }

	[Address(RVA = "0x15D498C", Offset = "0x15D498C", Length = "0x98")]
	[Token(Token = "0x60017CF")]
	protected static string DateOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D5140", Offset = "0x15D5140", Length = "0x64")]
	[Token(Token = "0x60017DA")]
	internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value) { }

	[Address(RVA = "0x15D4A24", Offset = "0x15D4A24", Length = "0x98")]
	[Token(Token = "0x60017D0")]
	protected static string DateTimeOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D459C", Offset = "0x15D459C", Length = "0x88")]
	[Token(Token = "0x60017C7")]
	protected static string DateTimeToString(DateTime value) { }

	[Address(RVA = "0x15D4514", Offset = "0x15D4514", Length = "0x88")]
	[Token(Token = "0x60017C6")]
	protected static string DateToString(DateTime value) { }

	[Address(RVA = "0x15D4624", Offset = "0x15D4624", Length = "0x60")]
	[Token(Token = "0x60017C8")]
	protected static string DayTimeDurationToString(TimeSpan value) { }

	[Address(RVA = "0x15D51A4", Offset = "0x15D51A4", Length = "0x1E4")]
	[Token(Token = "0x60017DB")]
	internal static int DecimalToInt32(decimal value) { }

	[Address(RVA = "0x15D5388", Offset = "0x15D5388", Length = "0x1E4")]
	[Token(Token = "0x60017DC")]
	protected static long DecimalToInt64(decimal value) { }

	[Address(RVA = "0x15D556C", Offset = "0x15D556C", Length = "0x1D8")]
	[Token(Token = "0x60017DD")]
	protected static ulong DecimalToUInt64(decimal value) { }

	[Address(RVA = "0x15D4684", Offset = "0x15D4684", Length = "0x60")]
	[Token(Token = "0x60017C9")]
	protected static string DurationToString(TimeSpan value) { }

	[Address(RVA = "0x15D4ABC", Offset = "0x15D4ABC", Length = "0x98")]
	[Token(Token = "0x60017D1")]
	protected static string GDayOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D46E4", Offset = "0x15D46E4", Length = "0x88")]
	[Token(Token = "0x60017CA")]
	protected static string GDayToString(DateTime value) { }

	[Address(RVA = "0x15D33F8", Offset = "0x15D33F8", Length = "0x8")]
	[Token(Token = "0x60017A9")]
	protected Type get_DefaultClrType() { }

	[Address(RVA = "0x15D31D8", Offset = "0x15D31D8", Length = "0x8")]
	[Token(Token = "0x60017A6")]
	protected XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x15D31E0", Offset = "0x15D31E0", Length = "0x8")]
	[Token(Token = "0x60017A7")]
	protected XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x15D31E8", Offset = "0x15D31E8", Length = "0xF4")]
	[Token(Token = "0x60017A8")]
	protected string get_XmlTypeName() { }

	[Address(RVA = "0x15D4BEC", Offset = "0x15D4BEC", Length = "0x98")]
	[Token(Token = "0x60017D3")]
	protected static string GMonthDayOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D47F4", Offset = "0x15D47F4", Length = "0x88")]
	[Token(Token = "0x60017CC")]
	protected static string GMonthDayToString(DateTime value) { }

	[Address(RVA = "0x15D4B54", Offset = "0x15D4B54", Length = "0x98")]
	[Token(Token = "0x60017D2")]
	protected static string GMonthOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D476C", Offset = "0x15D476C", Length = "0x88")]
	[Token(Token = "0x60017CB")]
	protected static string GMonthToString(DateTime value) { }

	[Address(RVA = "0x15D4D1C", Offset = "0x15D4D1C", Length = "0x98")]
	[Token(Token = "0x60017D5")]
	protected static string GYearMonthOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D4904", Offset = "0x15D4904", Length = "0x88")]
	[Token(Token = "0x60017CE")]
	protected static string GYearMonthToString(DateTime value) { }

	[Address(RVA = "0x15D4C84", Offset = "0x15D4C84", Length = "0x98")]
	[Token(Token = "0x60017D4")]
	protected static string GYearOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D487C", Offset = "0x15D487C", Length = "0x88")]
	[Token(Token = "0x60017CD")]
	protected static string GYearToString(DateTime value) { }

	[Address(RVA = "0x15D5744", Offset = "0x15D5744", Length = "0xDC")]
	[Token(Token = "0x60017DE")]
	protected static byte Int32ToByte(int value) { }

	[Address(RVA = "0x15D5820", Offset = "0x15D5820", Length = "0xDC")]
	[Token(Token = "0x60017DF")]
	protected static short Int32ToInt16(int value) { }

	[Address(RVA = "0x15D58FC", Offset = "0x15D58FC", Length = "0xDC")]
	[Token(Token = "0x60017E0")]
	protected static sbyte Int32ToSByte(int value) { }

	[Address(RVA = "0x15D59D8", Offset = "0x15D59D8", Length = "0xDC")]
	[Token(Token = "0x60017E1")]
	protected static ushort Int32ToUInt16(int value) { }

	[Address(RVA = "0x15D5AB4", Offset = "0x15D5AB4", Length = "0xDC")]
	[Token(Token = "0x60017E2")]
	protected static int Int64ToInt32(long value) { }

	[Address(RVA = "0x15D5B90", Offset = "0x15D5B90", Length = "0xDC")]
	[Token(Token = "0x60017E3")]
	protected static uint Int64ToUInt32(long value) { }

	[Address(RVA = "0x15D3400", Offset = "0x15D3400", Length = "0x9C")]
	[Token(Token = "0x60017AA")]
	protected static bool IsDerivedFrom(Type derivedType, Type baseType) { }

	[Address(RVA = "0x15D4DB4", Offset = "0x15D4DB4", Length = "0x20C")]
	[Token(Token = "0x60017D6")]
	protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D32DC", Offset = "0x15D32DC", Length = "0x11C")]
	[Token(Token = "0x60017AC")]
	protected static string QNameToString(XmlQualifiedName name) { }

	[Address(RVA = "0x15D3740", Offset = "0x15D3740", Length = "0x90")]
	[Token(Token = "0x60017AE")]
	protected static Byte[] StringToBase64Binary(string value) { }

	[Address(RVA = "0x15D37D0", Offset = "0x15D37D0", Length = "0x7C")]
	[Token(Token = "0x60017AF")]
	protected static DateTime StringToDate(string value) { }

	[Address(RVA = "0x15D3BF4", Offset = "0x15D3BF4", Length = "0x7C")]
	[Token(Token = "0x60017B8")]
	protected static DateTimeOffset StringToDateOffset(string value) { }

	[Address(RVA = "0x15D384C", Offset = "0x15D384C", Length = "0x7C")]
	[Token(Token = "0x60017B0")]
	protected static DateTime StringToDateTime(string value) { }

	[Address(RVA = "0x15D3C70", Offset = "0x15D3C70", Length = "0x7C")]
	[Token(Token = "0x60017B9")]
	protected static DateTimeOffset StringToDateTimeOffset(string value) { }

	[Address(RVA = "0x15D38C8", Offset = "0x15D38C8", Length = "0x60")]
	[Token(Token = "0x60017B1")]
	protected static TimeSpan StringToDayTimeDuration(string value) { }

	[Address(RVA = "0x15D3928", Offset = "0x15D3928", Length = "0x60")]
	[Token(Token = "0x60017B2")]
	protected static TimeSpan StringToDuration(string value) { }

	[Address(RVA = "0x15D3988", Offset = "0x15D3988", Length = "0x7C")]
	[Token(Token = "0x60017B3")]
	protected static DateTime StringToGDay(string value) { }

	[Address(RVA = "0x15D3CEC", Offset = "0x15D3CEC", Length = "0x7C")]
	[Token(Token = "0x60017BA")]
	protected static DateTimeOffset StringToGDayOffset(string value) { }

	[Address(RVA = "0x15D3A04", Offset = "0x15D3A04", Length = "0x7C")]
	[Token(Token = "0x60017B4")]
	protected static DateTime StringToGMonth(string value) { }

	[Address(RVA = "0x15D3A80", Offset = "0x15D3A80", Length = "0x7C")]
	[Token(Token = "0x60017B5")]
	protected static DateTime StringToGMonthDay(string value) { }

	[Address(RVA = "0x15D3DE4", Offset = "0x15D3DE4", Length = "0x7C")]
	[Token(Token = "0x60017BC")]
	protected static DateTimeOffset StringToGMonthDayOffset(string value) { }

	[Address(RVA = "0x15D3D68", Offset = "0x15D3D68", Length = "0x7C")]
	[Token(Token = "0x60017BB")]
	protected static DateTimeOffset StringToGMonthOffset(string value) { }

	[Address(RVA = "0x15D3AFC", Offset = "0x15D3AFC", Length = "0x7C")]
	[Token(Token = "0x60017B6")]
	protected static DateTime StringToGYear(string value) { }

	[Address(RVA = "0x15D3B78", Offset = "0x15D3B78", Length = "0x7C")]
	[Token(Token = "0x60017B7")]
	protected static DateTime StringToGYearMonth(string value) { }

	[Address(RVA = "0x15D3EDC", Offset = "0x15D3EDC", Length = "0x7C")]
	[Token(Token = "0x60017BE")]
	protected static DateTimeOffset StringToGYearMonthOffset(string value) { }

	[Address(RVA = "0x15D3E60", Offset = "0x15D3E60", Length = "0x7C")]
	[Token(Token = "0x60017BD")]
	protected static DateTimeOffset StringToGYearOffset(string value) { }

	[Address(RVA = "0x15D3F58", Offset = "0x15D3F58", Length = "0x134")]
	[Token(Token = "0x60017BF")]
	protected static Byte[] StringToHexBinary(string value) { }

	[Address(RVA = "0x15D408C", Offset = "0x15D408C", Length = "0x2C4")]
	[Token(Token = "0x60017C0")]
	protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D4350", Offset = "0x15D4350", Length = "0x7C")]
	[Token(Token = "0x60017C1")]
	protected static DateTime StringToTime(string value) { }

	[Address(RVA = "0x15D43CC", Offset = "0x15D43CC", Length = "0x7C")]
	[Token(Token = "0x60017C2")]
	protected static DateTimeOffset StringToTimeOffset(string value) { }

	[Address(RVA = "0x15D4448", Offset = "0x15D4448", Length = "0x60")]
	[Token(Token = "0x60017C3")]
	protected static TimeSpan StringToYearMonthDuration(string value) { }

	[Address(RVA = "0x15D5048", Offset = "0x15D5048", Length = "0x98")]
	[Token(Token = "0x60017D8")]
	protected static string TimeOffsetToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D4FC0", Offset = "0x15D4FC0", Length = "0x88")]
	[Token(Token = "0x60017D7")]
	protected static string TimeToString(DateTime value) { }

	[Address(RVA = "0x15D0BF8", Offset = "0x15D0BF8", Length = "0xB8")]
	[Token(Token = "0x6001772")]
	public virtual bool ToBoolean(object value) { }

	[Address(RVA = "0x15D0A70", Offset = "0x15D0A70", Length = "0xD0")]
	[Token(Token = "0x6001770")]
	public virtual bool ToBoolean(long value) { }

	[Address(RVA = "0x15D09A0", Offset = "0x15D09A0", Length = "0xD0")]
	[Token(Token = "0x600176F")]
	public virtual bool ToBoolean(int value) { }

	[Address(RVA = "0x15D08C0", Offset = "0x15D08C0", Length = "0xE0")]
	[Token(Token = "0x600176E")]
	public virtual bool ToBoolean(double value) { }

	[Address(RVA = "0x15D07D4", Offset = "0x15D07D4", Length = "0xEC")]
	[Token(Token = "0x600176D")]
	public virtual bool ToBoolean(DateTime value) { }

	[Address(RVA = "0x15D0B40", Offset = "0x15D0B40", Length = "0xB8")]
	[Token(Token = "0x6001771")]
	public virtual bool ToBoolean(string value) { }

	[Address(RVA = "0x15D120C", Offset = "0x15D120C", Length = "0xC4")]
	[Token(Token = "0x6001779")]
	public virtual DateTime ToDateTime(object value) { }

	[Address(RVA = "0x15D0D98", Offset = "0x15D0D98", Length = "0x104")]
	[Token(Token = "0x6001774")]
	public virtual DateTime ToDateTime(DateTimeOffset value) { }

	[Address(RVA = "0x15D0F80", Offset = "0x15D0F80", Length = "0xE4")]
	[Token(Token = "0x6001776")]
	public virtual DateTime ToDateTime(int value) { }

	[Address(RVA = "0x15D0E9C", Offset = "0x15D0E9C", Length = "0xE4")]
	[Token(Token = "0x6001775")]
	public virtual DateTime ToDateTime(double value) { }

	[Address(RVA = "0x15D0CB0", Offset = "0x15D0CB0", Length = "0xE8")]
	[Token(Token = "0x6001773")]
	public virtual DateTime ToDateTime(bool value) { }

	[Address(RVA = "0x15D1148", Offset = "0x15D1148", Length = "0xC4")]
	[Token(Token = "0x6001778")]
	public virtual DateTime ToDateTime(string value) { }

	[Address(RVA = "0x15D1064", Offset = "0x15D1064", Length = "0xE4")]
	[Token(Token = "0x6001777")]
	public virtual DateTime ToDateTime(long value) { }

	[Address(RVA = "0x15D12D0", Offset = "0x15D12D0", Length = "0xFC")]
	[Token(Token = "0x600177A")]
	public virtual DateTimeOffset ToDateTimeOffset(DateTime value) { }

	[Address(RVA = "0x15D13CC", Offset = "0x15D13CC", Length = "0xC8")]
	[Token(Token = "0x600177B")]
	public virtual DateTimeOffset ToDateTimeOffset(string value) { }

	[Address(RVA = "0x15D1494", Offset = "0x15D1494", Length = "0xC8")]
	[Token(Token = "0x600177C")]
	public virtual DateTimeOffset ToDateTimeOffset(object value) { }

	[Address(RVA = "0x15D155C", Offset = "0x15D155C", Length = "0xC8")]
	[Token(Token = "0x600177D")]
	public virtual decimal ToDecimal(string value) { }

	[Address(RVA = "0x15D1624", Offset = "0x15D1624", Length = "0xC8")]
	[Token(Token = "0x600177E")]
	public virtual decimal ToDecimal(object value) { }

	[Address(RVA = "0x15D197C", Offset = "0x15D197C", Length = "0xD0")]
	[Token(Token = "0x6001782")]
	public virtual double ToDouble(long value) { }

	[Address(RVA = "0x15D1B04", Offset = "0x15D1B04", Length = "0xB8")]
	[Token(Token = "0x6001784")]
	public virtual double ToDouble(object value) { }

	[Address(RVA = "0x15D18AC", Offset = "0x15D18AC", Length = "0xD0")]
	[Token(Token = "0x6001781")]
	public virtual double ToDouble(int value) { }

	[Address(RVA = "0x15D17C0", Offset = "0x15D17C0", Length = "0xEC")]
	[Token(Token = "0x6001780")]
	public virtual double ToDouble(DateTime value) { }

	[Address(RVA = "0x15D16EC", Offset = "0x15D16EC", Length = "0xD4")]
	[Token(Token = "0x600177F")]
	public virtual double ToDouble(bool value) { }

	[Address(RVA = "0x15D1A4C", Offset = "0x15D1A4C", Length = "0xB8")]
	[Token(Token = "0x6001783")]
	public virtual double ToDouble(string value) { }

	[Address(RVA = "0x15D1BBC", Offset = "0x15D1BBC", Length = "0xD4")]
	[Token(Token = "0x6001785")]
	public virtual int ToInt32(bool value) { }

	[Address(RVA = "0x15D1D7C", Offset = "0x15D1D7C", Length = "0xE0")]
	[Token(Token = "0x6001787")]
	public virtual int ToInt32(double value) { }

	[Address(RVA = "0x15D1C90", Offset = "0x15D1C90", Length = "0xEC")]
	[Token(Token = "0x6001786")]
	public virtual int ToInt32(DateTime value) { }

	[Address(RVA = "0x15D1FE4", Offset = "0x15D1FE4", Length = "0xB8")]
	[Token(Token = "0x600178A")]
	public virtual int ToInt32(object value) { }

	[Address(RVA = "0x15D1F2C", Offset = "0x15D1F2C", Length = "0xB8")]
	[Token(Token = "0x6001789")]
	public virtual int ToInt32(string value) { }

	[Address(RVA = "0x15D1E5C", Offset = "0x15D1E5C", Length = "0xD0")]
	[Token(Token = "0x6001788")]
	public virtual int ToInt32(long value) { }

	[Address(RVA = "0x15D2170", Offset = "0x15D2170", Length = "0xEC")]
	[Token(Token = "0x600178C")]
	public virtual long ToInt64(DateTime value) { }

	[Address(RVA = "0x15D209C", Offset = "0x15D209C", Length = "0xD4")]
	[Token(Token = "0x600178B")]
	public virtual long ToInt64(bool value) { }

	[Address(RVA = "0x15D225C", Offset = "0x15D225C", Length = "0xE0")]
	[Token(Token = "0x600178D")]
	public virtual long ToInt64(double value) { }

	[Address(RVA = "0x15D233C", Offset = "0x15D233C", Length = "0xD0")]
	[Token(Token = "0x600178E")]
	public virtual long ToInt64(int value) { }

	[Address(RVA = "0x15D240C", Offset = "0x15D240C", Length = "0xB8")]
	[Token(Token = "0x600178F")]
	public virtual long ToInt64(string value) { }

	[Address(RVA = "0x15D24C4", Offset = "0x15D24C4", Length = "0xB8")]
	[Token(Token = "0x6001790")]
	public virtual long ToInt64(object value) { }

	[Address(RVA = "0x15D257C", Offset = "0x15D257C", Length = "0xE0")]
	[Token(Token = "0x6001791")]
	public virtual float ToSingle(double value) { }

	[Address(RVA = "0x15D265C", Offset = "0x15D265C", Length = "0xB8")]
	[Token(Token = "0x6001792")]
	public virtual float ToSingle(string value) { }

	[Address(RVA = "0x15D2714", Offset = "0x15D2714", Length = "0xB8")]
	[Token(Token = "0x6001793")]
	public virtual float ToSingle(object value) { }

	[Address(RVA = "0x15D2C28", Offset = "0x15D2C28", Length = "0xBC")]
	[Token(Token = "0x6001799")]
	public virtual string ToString(int value) { }

	[Address(RVA = "0x15D2CE4", Offset = "0x15D2CE4", Length = "0xBC")]
	[Token(Token = "0x600179A")]
	public virtual string ToString(long value) { }

	[Address(RVA = "0x15D2DA0", Offset = "0x15D2DA0", Length = "0xCC")]
	[Token(Token = "0x600179B")]
	public virtual string ToString(float value) { }

	[Address(RVA = "0x15D2E6C", Offset = "0x15D2E6C", Length = "0xA8")]
	[Token(Token = "0x600179C")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D2964", Offset = "0x15D2964", Length = "0xE4")]
	[Token(Token = "0x6001796")]
	public virtual string ToString(DateTimeOffset value) { }

	[Address(RVA = "0x15D288C", Offset = "0x15D288C", Length = "0xD8")]
	[Token(Token = "0x6001795")]
	public virtual string ToString(DateTime value) { }

	[Address(RVA = "0x15D27CC", Offset = "0x15D27CC", Length = "0xC0")]
	[Token(Token = "0x6001794")]
	public virtual string ToString(bool value) { }

	[Address(RVA = "0x15D2F14", Offset = "0x15D2F14", Length = "0x14")]
	[Token(Token = "0x600179D")]
	public virtual string ToString(object value) { }

	[Address(RVA = "0x15D2A48", Offset = "0x15D2A48", Length = "0x114")]
	[Token(Token = "0x6001797")]
	public virtual string ToString(decimal value) { }

	[Address(RVA = "0x15D2B5C", Offset = "0x15D2B5C", Length = "0xCC")]
	[Token(Token = "0x6001798")]
	public virtual string ToString(double value) { }

	[Address(RVA = "0x15D5C6C", Offset = "0x15D5C6C", Length = "0x7C")]
	[Token(Token = "0x60017E4")]
	protected static DateTime UntypedAtomicToDateTime(string value) { }

	[Address(RVA = "0x15D5CE8", Offset = "0x15D5CE8", Length = "0x7C")]
	[Token(Token = "0x60017E5")]
	protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value) { }

	[Address(RVA = "0x15D50E0", Offset = "0x15D50E0", Length = "0x60")]
	[Token(Token = "0x60017D9")]
	protected static string YearMonthDurationToString(TimeSpan value) { }

}

