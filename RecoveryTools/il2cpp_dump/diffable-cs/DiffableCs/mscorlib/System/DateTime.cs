namespace System;

[IsReadOnly]
[Token(Token = "0x20000A1")]
public struct DateTime : IComparable, IFormattable, IConvertible, IComparable<DateTime>, IEquatable<DateTime>, ISerializable, ISpanFormattable
{
	[Token(Token = "0x4000217")]
	private const long TicksPerMillisecond = 10000; //Field offset: 0x0
	[Token(Token = "0x4000244")]
	private const string DateDataField = "dateData"; //Field offset: 0x0
	[Token(Token = "0x400022F")]
	private const double OADateMinAsDouble = -657435; //Field offset: 0x0
	[Token(Token = "0x4000230")]
	private const double OADateMaxAsDouble = 2958466; //Field offset: 0x0
	[Token(Token = "0x4000231")]
	private const int DatePartYear = 0; //Field offset: 0x0
	[Token(Token = "0x4000232")]
	private const int DatePartDayOfYear = 1; //Field offset: 0x0
	[Token(Token = "0x4000233")]
	private const int DatePartMonth = 2; //Field offset: 0x0
	[Token(Token = "0x4000234")]
	private const int DatePartDay = 3; //Field offset: 0x0
	[Token(Token = "0x4000235")]
	private static readonly Int32[] s_daysToMonth365; //Field offset: 0x0
	[Token(Token = "0x400022D")]
	private const long DoubleDateOffset = 599264352000000000; //Field offset: 0x0
	[Token(Token = "0x400023A")]
	private const ulong TicksMask = 4611686018427387903; //Field offset: 0x0
	[Token(Token = "0x400023C")]
	private const ulong LocalMask = 9223372036854775808; //Field offset: 0x0
	[Token(Token = "0x400023D")]
	private const long TicksCeiling = 4611686018427387904; //Field offset: 0x0
	[Token(Token = "0x400023E")]
	private const ulong KindUnspecified = 0; //Field offset: 0x0
	[Token(Token = "0x400023F")]
	private const ulong KindUtc = 4611686018427387904; //Field offset: 0x0
	[Token(Token = "0x4000240")]
	private const ulong KindLocal = 9223372036854775808; //Field offset: 0x0
	[Token(Token = "0x4000241")]
	private const ulong KindLocalAmbiguousDst = 13835058055282163712; //Field offset: 0x0
	[Token(Token = "0x4000242")]
	private const int KindShift = 62; //Field offset: 0x0
	[Token(Token = "0x4000243")]
	private const string TicksField = "ticks"; //Field offset: 0x0
	[Token(Token = "0x400023B")]
	private const ulong FlagsMask = 13835058055282163712; //Field offset: 0x0
	[Token(Token = "0x400022C")]
	private const long FileTimeOffset = 504911232000000000; //Field offset: 0x0
	[Token(Token = "0x400022E")]
	private const long OADateMinAsTicks = 31241376000000000; //Field offset: 0x0
	[Token(Token = "0x400022A")]
	private const long MaxMillis = 315537897600000; //Field offset: 0x0
	[Token(Token = "0x400021A")]
	private const long TicksPerHour = 36000000000; //Field offset: 0x0
	[Token(Token = "0x400021B")]
	private const long TicksPerDay = 864000000000; //Field offset: 0x0
	[Token(Token = "0x400021C")]
	private const int MillisPerSecond = 1000; //Field offset: 0x0
	[Token(Token = "0x400021D")]
	private const int MillisPerMinute = 60000; //Field offset: 0x0
	[Token(Token = "0x400021E")]
	private const int MillisPerHour = 3600000; //Field offset: 0x0
	[Token(Token = "0x400021F")]
	private const int MillisPerDay = 86400000; //Field offset: 0x0
	[Token(Token = "0x4000220")]
	private const int DaysPerYear = 365; //Field offset: 0x0
	[Token(Token = "0x4000221")]
	private const int DaysPer4Years = 1461; //Field offset: 0x0
	[Token(Token = "0x400022B")]
	internal const long UnixEpochTicks = 621355968000000000; //Field offset: 0x0
	[Token(Token = "0x4000219")]
	private const long TicksPerMinute = 600000000; //Field offset: 0x0
	[Token(Token = "0x4000218")]
	private const long TicksPerSecond = 10000000; //Field offset: 0x0
	[Token(Token = "0x4000222")]
	private const int DaysPer100Years = 36524; //Field offset: 0x0
	[Token(Token = "0x4000223")]
	private const int DaysPer400Years = 146097; //Field offset: 0x0
	[Token(Token = "0x4000224")]
	private const int DaysTo1601 = 584388; //Field offset: 0x0
	[Token(Token = "0x4000225")]
	private const int DaysTo1899 = 693593; //Field offset: 0x0
	[Token(Token = "0x4000226")]
	internal const int DaysTo1970 = 719162; //Field offset: 0x0
	[Token(Token = "0x4000227")]
	private const int DaysTo10000 = 3652059; //Field offset: 0x0
	[Token(Token = "0x4000228")]
	internal const long MinTicks = 0; //Field offset: 0x0
	[Token(Token = "0x4000229")]
	internal const long MaxTicks = 3155378975999999999; //Field offset: 0x0
	[Token(Token = "0x4000236")]
	private static readonly Int32[] s_daysToMonth366; //Field offset: 0x8
	[Token(Token = "0x4000237")]
	public static readonly DateTime MinValue; //Field offset: 0x10
	[Token(Token = "0x4000238")]
	public static readonly DateTime MaxValue; //Field offset: 0x18
	[Token(Token = "0x4000239")]
	public static readonly DateTime UnixEpoch; //Field offset: 0x20
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000245")]
	private readonly ulong _dateData; //Field offset: 0x0

	[Token(Token = "0x17000061")]
	public DateTime Date
	{
		[Address(RVA = "0x1278510", Offset = "0x1278510", Length = "0x88")]
		[Token(Token = "0x60005AE")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000062")]
	public int Day
	{
		[Address(RVA = "0x127879C", Offset = "0x127879C", Length = "0x58")]
		[Token(Token = "0x60005B1")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000063")]
	public DayOfWeek DayOfWeek
	{
		[Address(RVA = "0x12787F4", Offset = "0x12787F4", Length = "0x8C")]
		[Token(Token = "0x60005B2")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000064")]
	public int Hour
	{
		[Address(RVA = "0x12788DC", Offset = "0x12788DC", Length = "0x88")]
		[Token(Token = "0x60005B4")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000060")]
	private ulong InternalKind
	{
		[Address(RVA = "0x1277268", Offset = "0x1277268", Length = "0xC")]
		[Token(Token = "0x6000598")]
		private get { } //Length: 12
	}

	[Token(Token = "0x1700005F")]
	internal long InternalTicks
	{
		[Address(RVA = "0x127725C", Offset = "0x127725C", Length = "0xC")]
		[Token(Token = "0x6000597")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000065")]
	public DateTimeKind Kind
	{
		[Address(RVA = "0x12789C4", Offset = "0x12789C4", Length = "0x70")]
		[Token(Token = "0x60005B6")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000066")]
	public int Millisecond
	{
		[Address(RVA = "0x1278A34", Offset = "0x1278A34", Length = "0x8C")]
		[Token(Token = "0x60005B7")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000067")]
	public int Minute
	{
		[Address(RVA = "0x1278AC0", Offset = "0x1278AC0", Length = "0x88")]
		[Token(Token = "0x60005B8")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000068")]
	public int Month
	{
		[Address(RVA = "0x1278B48", Offset = "0x1278B48", Length = "0x58")]
		[Token(Token = "0x60005B9")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000069")]
	public static DateTime Now
	{
		[Address(RVA = "0x1278BA0", Offset = "0x1278BA0", Length = "0x128")]
		[Token(Token = "0x60005BA")]
		 get { } //Length: 296
	}

	[Token(Token = "0x1700006A")]
	public int Second
	{
		[Address(RVA = "0x1278D2C", Offset = "0x1278D2C", Length = "0x88")]
		[Token(Token = "0x60005BB")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700006B")]
	public long Ticks
	{
		[Address(RVA = "0x1276F40", Offset = "0x1276F40", Length = "0x58")]
		[Token(Token = "0x60005BC")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700006C")]
	public TimeSpan TimeOfDay
	{
		[Address(RVA = "0x1278DB4", Offset = "0x1278DB4", Length = "0x80")]
		[Token(Token = "0x60005BD")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700006E")]
	public static DateTime UtcNow
	{
		[Address(RVA = "0x1278CC8", Offset = "0x1278CC8", Length = "0x64")]
		[Token(Token = "0x60005EA")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700006D")]
	public int Year
	{
		[Address(RVA = "0x1278E34", Offset = "0x1278E34", Length = "0x58")]
		[Token(Token = "0x60005BE")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x127B10C", Offset = "0x127B10C", Length = "0xF0")]
	[Token(Token = "0x60005ED")]
	private static DateTime() { }

	[Address(RVA = "0x1276F98", Offset = "0x1276F98", Length = "0x2C4")]
	[Token(Token = "0x6000596")]
	private DateTime(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1276D10", Offset = "0x1276D10", Length = "0x230")]
	[Token(Token = "0x6000595")]
	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar) { }

	[Address(RVA = "0x1276AEC", Offset = "0x1276AEC", Length = "0x224")]
	[Token(Token = "0x6000594")]
	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind) { }

	[Address(RVA = "0x1276920", Offset = "0x1276920", Length = "0x1CC")]
	[Token(Token = "0x6000593")]
	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	[Address(RVA = "0x1276808", Offset = "0x1276808", Length = "0x118")]
	[Token(Token = "0x6000592")]
	public DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind) { }

	[Address(RVA = "0x1276260", Offset = "0x1276260", Length = "0x84")]
	[Token(Token = "0x600058C")]
	public DateTime(long ticks) { }

	[Address(RVA = "0x1276464", Offset = "0x1276464", Length = "0x80")]
	[Token(Token = "0x6000590")]
	public DateTime(int year, int month, int day) { }

	[Address(RVA = "0x12763CC", Offset = "0x12763CC", Length = "0x98")]
	[Token(Token = "0x600058F")]
	internal DateTime(long ticks, DateTimeKind kind, bool isAmbiguousDst) { }

	[Address(RVA = "0x12762EC", Offset = "0x12762EC", Length = "0xE0")]
	[Token(Token = "0x600058E")]
	public DateTime(long ticks, DateTimeKind kind) { }

	[Address(RVA = "0x12762E4", Offset = "0x12762E4", Length = "0x8")]
	[Token(Token = "0x600058D")]
	private DateTime(ulong dateData) { }

	[Address(RVA = "0x1276688", Offset = "0x1276688", Length = "0xAC")]
	[Token(Token = "0x6000591")]
	public DateTime(int year, int month, int day, int hour, int minute, int second) { }

	[Address(RVA = "0x1277274", Offset = "0x1277274", Length = "0x64")]
	[Token(Token = "0x6000599")]
	public DateTime Add(TimeSpan value) { }

	[Address(RVA = "0x12773E0", Offset = "0x12773E0", Length = "0x128")]
	[Token(Token = "0x600059A")]
	private DateTime Add(double value, int scale) { }

	[Address(RVA = "0x1277508", Offset = "0x1277508", Length = "0x6C")]
	[Token(Token = "0x600059B")]
	public DateTime AddDays(double value) { }

	[Address(RVA = "0x1277574", Offset = "0x1277574", Length = "0x6C")]
	[Token(Token = "0x600059C")]
	public DateTime AddHours(double value) { }

	[Address(RVA = "0x12775E0", Offset = "0x12775E0", Length = "0x68")]
	[Token(Token = "0x600059D")]
	public DateTime AddMilliseconds(double value) { }

	[Address(RVA = "0x1277648", Offset = "0x1277648", Length = "0x244")]
	[Token(Token = "0x600059E")]
	public DateTime AddMonths(int months) { }

	[Address(RVA = "0x1277BC8", Offset = "0x1277BC8", Length = "0x68")]
	[Token(Token = "0x600059F")]
	public DateTime AddSeconds(double value) { }

	[Address(RVA = "0x12772D8", Offset = "0x12772D8", Length = "0x108")]
	[Token(Token = "0x60005A0")]
	public DateTime AddTicks(long value) { }

	[Address(RVA = "0x1277C30", Offset = "0x1277C30", Length = "0xD0")]
	[Token(Token = "0x60005A1")]
	public DateTime AddYears(int value) { }

	[Address(RVA = "0x1277D00", Offset = "0x1277D00", Length = "0x70")]
	[Token(Token = "0x60005A2")]
	public static int Compare(DateTime t1, DateTime t2) { }

	[Address(RVA = "0x1277D70", Offset = "0x1277D70", Length = "0xF8")]
	[Token(Token = "0x60005A3")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1277E68", Offset = "0x1277E68", Length = "0x68")]
	[Token(Token = "0x60005A4")]
	public override int CompareTo(DateTime value) { }

	[Address(RVA = "0x12764E4", Offset = "0x12764E4", Length = "0x1A4")]
	[Token(Token = "0x60005A5")]
	private static long DateToTicks(int year, int month, int day) { }

	[Address(RVA = "0x1277A90", Offset = "0x1277A90", Length = "0x138")]
	[Token(Token = "0x60005A7")]
	public static int DaysInMonth(int year, int month) { }

	[Address(RVA = "0x1277F98", Offset = "0x1277F98", Length = "0xB0")]
	[Token(Token = "0x60005A8")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1278048", Offset = "0x1278048", Length = "0x6C")]
	[Token(Token = "0x60005A9")]
	public override bool Equals(DateTime value) { }

	[Address(RVA = "0x12780B4", Offset = "0x12780B4", Length = "0x26C")]
	[Token(Token = "0x60005AA")]
	public static DateTime FromBinary(long dateData) { }

	[Address(RVA = "0x1278320", Offset = "0x1278320", Length = "0x84")]
	[Token(Token = "0x60005AB")]
	internal static DateTime FromBinaryRaw(long dateData) { }

	[Address(RVA = "0x1278510", Offset = "0x1278510", Length = "0x88")]
	[Token(Token = "0x60005AE")]
	public DateTime get_Date() { }

	[Address(RVA = "0x127879C", Offset = "0x127879C", Length = "0x58")]
	[Token(Token = "0x60005B1")]
	public int get_Day() { }

	[Address(RVA = "0x12787F4", Offset = "0x12787F4", Length = "0x8C")]
	[Token(Token = "0x60005B2")]
	public DayOfWeek get_DayOfWeek() { }

	[Address(RVA = "0x12788DC", Offset = "0x12788DC", Length = "0x88")]
	[Token(Token = "0x60005B4")]
	public int get_Hour() { }

	[Address(RVA = "0x1277268", Offset = "0x1277268", Length = "0xC")]
	[Token(Token = "0x6000598")]
	private ulong get_InternalKind() { }

	[Address(RVA = "0x127725C", Offset = "0x127725C", Length = "0xC")]
	[Token(Token = "0x6000597")]
	internal long get_InternalTicks() { }

	[Address(RVA = "0x12789C4", Offset = "0x12789C4", Length = "0x70")]
	[Token(Token = "0x60005B6")]
	public DateTimeKind get_Kind() { }

	[Address(RVA = "0x1278A34", Offset = "0x1278A34", Length = "0x8C")]
	[Token(Token = "0x60005B7")]
	public int get_Millisecond() { }

	[Address(RVA = "0x1278AC0", Offset = "0x1278AC0", Length = "0x88")]
	[Token(Token = "0x60005B8")]
	public int get_Minute() { }

	[Address(RVA = "0x1278B48", Offset = "0x1278B48", Length = "0x58")]
	[Token(Token = "0x60005B9")]
	public int get_Month() { }

	[Address(RVA = "0x1278BA0", Offset = "0x1278BA0", Length = "0x128")]
	[Token(Token = "0x60005BA")]
	public static DateTime get_Now() { }

	[Address(RVA = "0x1278D2C", Offset = "0x1278D2C", Length = "0x88")]
	[Token(Token = "0x60005BB")]
	public int get_Second() { }

	[Address(RVA = "0x1276F40", Offset = "0x1276F40", Length = "0x58")]
	[Token(Token = "0x60005BC")]
	public long get_Ticks() { }

	[Address(RVA = "0x1278DB4", Offset = "0x1278DB4", Length = "0x80")]
	[Token(Token = "0x60005BD")]
	public TimeSpan get_TimeOfDay() { }

	[Address(RVA = "0x1278CC8", Offset = "0x1278CC8", Length = "0x64")]
	[Token(Token = "0x60005EA")]
	public static DateTime get_UtcNow() { }

	[Address(RVA = "0x1278E34", Offset = "0x1278E34", Length = "0x58")]
	[Token(Token = "0x60005BE")]
	public int get_Year() { }

	[Address(RVA = "0x127788C", Offset = "0x127788C", Length = "0x204")]
	[Token(Token = "0x60005B0")]
	internal void GetDatePart(out int year, out int month, out int day) { }

	[Address(RVA = "0x1278598", Offset = "0x1278598", Length = "0x204")]
	[Token(Token = "0x60005AF")]
	private int GetDatePart(int part) { }

	[Address(RVA = "0x1278880", Offset = "0x1278880", Length = "0x5C")]
	[Token(Token = "0x60005B3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x127B100", Offset = "0x127B100", Length = "0x4")]
	[Token(Token = "0x60005EB")]
	internal static long GetSystemTimeAsFileTime() { }

	[Address(RVA = "0x127A7A0", Offset = "0x127A7A0", Length = "0x8")]
	[Token(Token = "0x60005D9")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1278964", Offset = "0x1278964", Length = "0x60")]
	[Token(Token = "0x60005B5")]
	internal bool IsAmbiguousDaylightSavingTime() { }

	[Address(RVA = "0x1277ED0", Offset = "0x1277ED0", Length = "0xC8")]
	[Token(Token = "0x60005BF")]
	public static bool IsLeapYear(int year) { }

	[Address(RVA = "0x127A2C0", Offset = "0x127A2C0", Length = "0x100")]
	[Token(Token = "0x60005D0")]
	public static DateTime op_Addition(DateTime d, TimeSpan t) { }

	[Address(RVA = "0x127A520", Offset = "0x127A520", Length = "0x68")]
	[Token(Token = "0x60005D3")]
	public static bool op_Equality(DateTime d1, DateTime d2) { }

	[Address(RVA = "0x127A6C8", Offset = "0x127A6C8", Length = "0x6C")]
	[Token(Token = "0x60005D7")]
	public static bool op_GreaterThan(DateTime t1, DateTime t2) { }

	[Address(RVA = "0x127A734", Offset = "0x127A734", Length = "0x6C")]
	[Token(Token = "0x60005D8")]
	public static bool op_GreaterThanOrEqual(DateTime t1, DateTime t2) { }

	[Address(RVA = "0x127A588", Offset = "0x127A588", Length = "0x68")]
	[Token(Token = "0x60005D4")]
	public static bool op_Inequality(DateTime d1, DateTime d2) { }

	[Address(RVA = "0x127A5F0", Offset = "0x127A5F0", Length = "0x6C")]
	[Token(Token = "0x60005D5")]
	public static bool op_LessThan(DateTime t1, DateTime t2) { }

	[Address(RVA = "0x127A65C", Offset = "0x127A65C", Length = "0x6C")]
	[Token(Token = "0x60005D6")]
	public static bool op_LessThanOrEqual(DateTime t1, DateTime t2) { }

	[Address(RVA = "0x127A3C0", Offset = "0x127A3C0", Length = "0xF8")]
	[Token(Token = "0x60005D1")]
	public static DateTime op_Subtraction(DateTime d, TimeSpan t) { }

	[Address(RVA = "0x127A4B8", Offset = "0x127A4B8", Length = "0x68")]
	[Token(Token = "0x60005D2")]
	public static TimeSpan op_Subtraction(DateTime d1, DateTime d2) { }

	[Address(RVA = "0x1278E8C", Offset = "0x1278E8C", Length = "0xE4")]
	[Token(Token = "0x60005C0")]
	public static DateTime Parse(string s) { }

	[Address(RVA = "0x1279060", Offset = "0x1279060", Length = "0xF4")]
	[Token(Token = "0x60005C1")]
	public static DateTime Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x1279154", Offset = "0x1279154", Length = "0x130")]
	[Token(Token = "0x60005C2")]
	public static DateTime Parse(string s, IFormatProvider provider, DateTimeStyles styles) { }

	[Address(RVA = "0x1279284", Offset = "0x1279284", Length = "0x198")]
	[Token(Token = "0x60005C3")]
	public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style) { }

	[Address(RVA = "0x1279524", Offset = "0x1279524", Length = "0x140")]
	[Token(Token = "0x60005C4")]
	public static DateTime ParseExact(string s, String[] formats, IFormatProvider provider, DateTimeStyles style) { }

	[Address(RVA = "0x127849C", Offset = "0x127849C", Length = "0x74")]
	[Token(Token = "0x60005AD")]
	public static DateTime SpecifyKind(DateTime value, DateTimeKind kind) { }

	[Address(RVA = "0x127975C", Offset = "0x127975C", Length = "0x6C")]
	[Token(Token = "0x60005C5")]
	public TimeSpan Subtract(DateTime value) { }

	[Address(RVA = "0x127A7A8", Offset = "0x127A7A8", Length = "0x84")]
	[Token(Token = "0x60005DA")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x127A934", Offset = "0x127A934", Length = "0x84")]
	[Token(Token = "0x60005DD")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x127A82C", Offset = "0x127A82C", Length = "0x84")]
	[Token(Token = "0x60005DB")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x127AE5C", Offset = "0x127AE5C", Length = "0x8")]
	[Token(Token = "0x60005E7")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x127ADD8", Offset = "0x127ADD8", Length = "0x84")]
	[Token(Token = "0x60005E6")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x127AD54", Offset = "0x127AD54", Length = "0x84")]
	[Token(Token = "0x60005E5")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x127A9B8", Offset = "0x127A9B8", Length = "0x84")]
	[Token(Token = "0x60005DE")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x127AAC0", Offset = "0x127AAC0", Length = "0x84")]
	[Token(Token = "0x60005E0")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x127ABC8", Offset = "0x127ABC8", Length = "0x84")]
	[Token(Token = "0x60005E2")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x127A8B0", Offset = "0x127A8B0", Length = "0x84")]
	[Token(Token = "0x60005DC")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x127ACD0", Offset = "0x127ACD0", Length = "0x84")]
	[Token(Token = "0x60005E4")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x127AE64", Offset = "0x127AE64", Length = "0xAC")]
	[Token(Token = "0x60005E8")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x127AA3C", Offset = "0x127AA3C", Length = "0x84")]
	[Token(Token = "0x60005DF")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x127AB44", Offset = "0x127AB44", Length = "0x84")]
	[Token(Token = "0x60005E1")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x127AC4C", Offset = "0x127AC4C", Length = "0x84")]
	[Token(Token = "0x60005E3")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12783A4", Offset = "0x12783A4", Length = "0xF8")]
	[Token(Token = "0x60005AC")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1276734", Offset = "0x1276734", Length = "0xD4")]
	[Token(Token = "0x60005A6")]
	private static long TimeToTicks(int hour, int minute, int second) { }

	[Address(RVA = "0x127B104", Offset = "0x127B104", Length = "0x8")]
	[Token(Token = "0x60005EC")]
	internal long ToBinaryRaw() { }

	[Address(RVA = "0x1279820", Offset = "0x1279820", Length = "0x1BC")]
	[Token(Token = "0x60005C7")]
	internal DateTime ToLocalTime(bool throwOnOverflow) { }

	[Address(RVA = "0x12797C8", Offset = "0x12797C8", Length = "0x58")]
	[Token(Token = "0x60005C6")]
	public DateTime ToLocalTime() { }

	[Address(RVA = "0x1279AB4", Offset = "0x1279AB4", Length = "0x6C")]
	[Token(Token = "0x60005C9")]
	public string ToString(string format) { }

	[Address(RVA = "0x12799DC", Offset = "0x12799DC", Length = "0x60")]
	[Token(Token = "0x60005C8")]
	public virtual string ToString() { }

	[Address(RVA = "0x1279B8C", Offset = "0x1279B8C", Length = "0x70")]
	[Token(Token = "0x60005CB")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1279B20", Offset = "0x1279B20", Length = "0x6C")]
	[Token(Token = "0x60005CA")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1279D54", Offset = "0x1279D54", Length = "0x60")]
	[Token(Token = "0x60005CD")]
	public DateTime ToUniversalTime() { }

	[Address(RVA = "0x127AF10", Offset = "0x127AF10", Length = "0x1F0")]
	[Token(Token = "0x60005E9")]
	internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result) { }

	[Address(RVA = "0x1279BFC", Offset = "0x1279BFC", Length = "0xA0")]
	[Token(Token = "0x60005CC")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x1279DB4", Offset = "0x1279DB4", Length = "0x144")]
	[Token(Token = "0x60005CE")]
	public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result) { }

	[Address(RVA = "0x127A008", Offset = "0x127A008", Length = "0x190")]
	[Token(Token = "0x60005CF")]
	public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result) { }

}

