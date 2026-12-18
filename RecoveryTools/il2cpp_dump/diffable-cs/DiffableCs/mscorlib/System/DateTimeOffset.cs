namespace System;

[IsReadOnly]
[Token(Token = "0x20000A3")]
public struct DateTimeOffset : IComparable, IFormattable, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>, ISerializable, IDeserializationCallback, ISpanFormattable
{
	[Token(Token = "0x400024A")]
	public static readonly DateTimeOffset MinValue; //Field offset: 0x0
	[Token(Token = "0x400024B")]
	public static readonly DateTimeOffset MaxValue; //Field offset: 0x10
	[Token(Token = "0x400024C")]
	public static readonly DateTimeOffset UnixEpoch; //Field offset: 0x20
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400024D")]
	private readonly DateTime _dateTime; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400024E")]
	private readonly short _offsetMinutes; //Field offset: 0x8

	[Token(Token = "0x17000073")]
	private DateTime ClockDateTime
	{
		[Address(RVA = "0x127BB84", Offset = "0x127BB84", Length = "0xD4")]
		[Token(Token = "0x60005F8")]
		private get { } //Length: 212
	}

	[Token(Token = "0x17000070")]
	public DateTime DateTime
	{
		[Address(RVA = "0x127BB30", Offset = "0x127BB30", Length = "0x54")]
		[Token(Token = "0x60005F5")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000074")]
	public int Day
	{
		[Address(RVA = "0x127BD74", Offset = "0x127BD74", Length = "0x98")]
		[Token(Token = "0x60005F9")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000075")]
	public int Hour
	{
		[Address(RVA = "0x127BE0C", Offset = "0x127BE0C", Length = "0x98")]
		[Token(Token = "0x60005FA")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000072")]
	public DateTime LocalDateTime
	{
		[Address(RVA = "0x127BCB4", Offset = "0x127BCB4", Length = "0x98")]
		[Token(Token = "0x60005F7")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000076")]
	public int Millisecond
	{
		[Address(RVA = "0x127BEA4", Offset = "0x127BEA4", Length = "0x98")]
		[Token(Token = "0x60005FB")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000077")]
	public int Minute
	{
		[Address(RVA = "0x127BF3C", Offset = "0x127BF3C", Length = "0x98")]
		[Token(Token = "0x60005FC")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000078")]
	public int Month
	{
		[Address(RVA = "0x127BFD4", Offset = "0x127BFD4", Length = "0x98")]
		[Token(Token = "0x60005FD")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700006F")]
	public static DateTimeOffset Now
	{
		[Address(RVA = "0x127BAC4", Offset = "0x127BAC4", Length = "0x6C")]
		[Token(Token = "0x60005F4")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000079")]
	public TimeSpan Offset
	{
		[Address(RVA = "0x127BD4C", Offset = "0x127BD4C", Length = "0x28")]
		[Token(Token = "0x60005FE")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700007A")]
	public int Second
	{
		[Address(RVA = "0x127C06C", Offset = "0x127C06C", Length = "0x98")]
		[Token(Token = "0x60005FF")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700007B")]
	public long Ticks
	{
		[Address(RVA = "0x127C104", Offset = "0x127C104", Length = "0x98")]
		[Token(Token = "0x6000600")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700007C")]
	public TimeSpan TimeOfDay
	{
		[Address(RVA = "0x127C19C", Offset = "0x127C19C", Length = "0x98")]
		[Token(Token = "0x6000601")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000071")]
	public DateTime UtcDateTime
	{
		[Address(RVA = "0x127BC58", Offset = "0x127BC58", Length = "0x5C")]
		[Token(Token = "0x60005F6")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700007D")]
	public int Year
	{
		[Address(RVA = "0x127C234", Offset = "0x127C234", Length = "0x98")]
		[Token(Token = "0x6000602")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x127E67C", Offset = "0x127E67C", Length = "0x104")]
	[Token(Token = "0x600061E")]
	private static DateTimeOffset() { }

	[Address(RVA = "0x127CB08", Offset = "0x127CB08", Length = "0x18C")]
	[Token(Token = "0x600060B")]
	private DateTimeOffset(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x127B9E0", Offset = "0x127B9E0", Length = "0xE4")]
	[Token(Token = "0x60005F3")]
	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar, TimeSpan offset) { }

	[Address(RVA = "0x127B904", Offset = "0x127B904", Length = "0xDC")]
	[Token(Token = "0x60005F2")]
	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, int millisecond, TimeSpan offset) { }

	[Address(RVA = "0x127B1FC", Offset = "0x127B1FC", Length = "0xBC")]
	[Token(Token = "0x60005EE")]
	public DateTimeOffset(long ticks, TimeSpan offset) { }

	[Address(RVA = "0x127B640", Offset = "0x127B640", Length = "0x1F8")]
	[Token(Token = "0x60005F0")]
	public DateTimeOffset(DateTime dateTime, TimeSpan offset) { }

	[Address(RVA = "0x127B52C", Offset = "0x127B52C", Length = "0x114")]
	[Token(Token = "0x60005EF")]
	public DateTimeOffset(DateTime dateTime) { }

	[Address(RVA = "0x127B838", Offset = "0x127B838", Length = "0xCC")]
	[Token(Token = "0x60005F1")]
	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, TimeSpan offset) { }

	[Address(RVA = "0x127C2CC", Offset = "0x127C2CC", Length = "0xA4")]
	[Token(Token = "0x6000603")]
	public static int Compare(DateTimeOffset first, DateTimeOffset second) { }

	[Address(RVA = "0x127C4C0", Offset = "0x127C4C0", Length = "0xD4")]
	[Token(Token = "0x6000605")]
	public override int CompareTo(DateTimeOffset other) { }

	[Address(RVA = "0x127C68C", Offset = "0x127C68C", Length = "0xB0")]
	[Token(Token = "0x6000607")]
	public override bool Equals(DateTimeOffset other) { }

	[Address(RVA = "0x127C594", Offset = "0x127C594", Length = "0xF8")]
	[Token(Token = "0x6000606")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x127C73C", Offset = "0x127C73C", Length = "0x168")]
	[Token(Token = "0x6000608")]
	public static DateTimeOffset FromUnixTimeSeconds(long seconds) { }

	[Address(RVA = "0x127BB84", Offset = "0x127BB84", Length = "0xD4")]
	[Token(Token = "0x60005F8")]
	private DateTime get_ClockDateTime() { }

	[Address(RVA = "0x127BB30", Offset = "0x127BB30", Length = "0x54")]
	[Token(Token = "0x60005F5")]
	public DateTime get_DateTime() { }

	[Address(RVA = "0x127BD74", Offset = "0x127BD74", Length = "0x98")]
	[Token(Token = "0x60005F9")]
	public int get_Day() { }

	[Address(RVA = "0x127BE0C", Offset = "0x127BE0C", Length = "0x98")]
	[Token(Token = "0x60005FA")]
	public int get_Hour() { }

	[Address(RVA = "0x127BCB4", Offset = "0x127BCB4", Length = "0x98")]
	[Token(Token = "0x60005F7")]
	public DateTime get_LocalDateTime() { }

	[Address(RVA = "0x127BEA4", Offset = "0x127BEA4", Length = "0x98")]
	[Token(Token = "0x60005FB")]
	public int get_Millisecond() { }

	[Address(RVA = "0x127BF3C", Offset = "0x127BF3C", Length = "0x98")]
	[Token(Token = "0x60005FC")]
	public int get_Minute() { }

	[Address(RVA = "0x127BFD4", Offset = "0x127BFD4", Length = "0x98")]
	[Token(Token = "0x60005FD")]
	public int get_Month() { }

	[Address(RVA = "0x127BAC4", Offset = "0x127BAC4", Length = "0x6C")]
	[Token(Token = "0x60005F4")]
	public static DateTimeOffset get_Now() { }

	[Address(RVA = "0x127BD4C", Offset = "0x127BD4C", Length = "0x28")]
	[Token(Token = "0x60005FE")]
	public TimeSpan get_Offset() { }

	[Address(RVA = "0x127C06C", Offset = "0x127C06C", Length = "0x98")]
	[Token(Token = "0x60005FF")]
	public int get_Second() { }

	[Address(RVA = "0x127C104", Offset = "0x127C104", Length = "0x98")]
	[Token(Token = "0x6000600")]
	public long get_Ticks() { }

	[Address(RVA = "0x127C19C", Offset = "0x127C19C", Length = "0x98")]
	[Token(Token = "0x6000601")]
	public TimeSpan get_TimeOfDay() { }

	[Address(RVA = "0x127BC58", Offset = "0x127BC58", Length = "0x5C")]
	[Token(Token = "0x60005F6")]
	public DateTime get_UtcDateTime() { }

	[Address(RVA = "0x127C234", Offset = "0x127C234", Length = "0x98")]
	[Token(Token = "0x6000602")]
	public int get_Year() { }

	[Address(RVA = "0x127CC94", Offset = "0x127CC94", Length = "0x98")]
	[Token(Token = "0x600060C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x127E534", Offset = "0x127E534", Length = "0xA4")]
	[Token(Token = "0x600061C")]
	public static bool op_Equality(DateTimeOffset left, DateTimeOffset right) { }

	[Address(RVA = "0x127E468", Offset = "0x127E468", Length = "0x28")]
	[Token(Token = "0x600061A")]
	public static DateTimeOffset op_Implicit(DateTime dateTime) { }

	[Address(RVA = "0x127E5D8", Offset = "0x127E5D8", Length = "0xA4")]
	[Token(Token = "0x600061D")]
	public static bool op_Inequality(DateTimeOffset left, DateTimeOffset right) { }

	[Address(RVA = "0x127E490", Offset = "0x127E490", Length = "0xA4")]
	[Token(Token = "0x600061B")]
	public static TimeSpan op_Subtraction(DateTimeOffset left, DateTimeOffset right) { }

	[Address(RVA = "0x127CD9C", Offset = "0x127CD9C", Length = "0x1AC")]
	[Token(Token = "0x600060E")]
	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider, DateTimeStyles styles) { }

	[Address(RVA = "0x127CD2C", Offset = "0x127CD2C", Length = "0x70")]
	[Token(Token = "0x600060D")]
	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider) { }

	[Address(RVA = "0x127D11C", Offset = "0x127D11C", Length = "0x218")]
	[Token(Token = "0x600060F")]
	public static DateTimeOffset ParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles) { }

	[Address(RVA = "0x127C370", Offset = "0x127C370", Length = "0x150")]
	[Token(Token = "0x6000604")]
	private override int System.IComparable.CompareTo(object obj) { }

	[Address(RVA = "0x127C8A4", Offset = "0x127C8A4", Length = "0x19C")]
	[Token(Token = "0x6000609")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x127CA40", Offset = "0x127CA40", Length = "0xC8")]
	[Token(Token = "0x600060A")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x127D994", Offset = "0x127D994", Length = "0xCC")]
	[Token(Token = "0x6000612")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x127D8D4", Offset = "0x127D8D4", Length = "0xC0")]
	[Token(Token = "0x6000611")]
	public string ToString(IFormatProvider formatProvider) { }

	[Address(RVA = "0x127D488", Offset = "0x127D488", Length = "0xBC")]
	[Token(Token = "0x6000610")]
	public virtual string ToString() { }

	[Address(RVA = "0x127DD74", Offset = "0x127DD74", Length = "0x74")]
	[Token(Token = "0x6000614")]
	public DateTimeOffset ToUniversalTime() { }

	[Address(RVA = "0x127DA60", Offset = "0x127DA60", Length = "0x100")]
	[Token(Token = "0x6000613")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider formatProvider = null) { }

	[Address(RVA = "0x127DDE8", Offset = "0x127DDE8", Length = "0x1B0")]
	[Token(Token = "0x6000615")]
	public static bool TryParse(string input, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	[Address(RVA = "0x127E0FC", Offset = "0x127E0FC", Length = "0x1F0")]
	[Token(Token = "0x6000616")]
	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	[Address(RVA = "0x127B410", Offset = "0x127B410", Length = "0x11C")]
	[Token(Token = "0x6000618")]
	private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset) { }

	[Address(RVA = "0x127B2B8", Offset = "0x127B2B8", Length = "0x158")]
	[Token(Token = "0x6000617")]
	private static short ValidateOffset(TimeSpan offset) { }

	[Address(RVA = "0x127CF48", Offset = "0x127CF48", Length = "0xCC")]
	[Token(Token = "0x6000619")]
	private static DateTimeStyles ValidateStyles(DateTimeStyles style, string parameterName) { }

}

