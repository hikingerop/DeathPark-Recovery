namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200053C")]
public class JapaneseCalendar : Calendar
{
	[Token(Token = "0x40015DF")]
	internal static readonly DateTime calendarMinValue; //Field offset: 0x0
	[Token(Token = "0x40015E0")]
	internal static EraInfo[] japaneseEraInfo; //Field offset: 0x8
	[Token(Token = "0x40015E1")]
	internal static Calendar s_defaultInstance; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40015E2")]
	internal GregorianCalendarHelper helper; //Field offset: 0x20

	[Token(Token = "0x1700058F")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x1212F44", Offset = "0x1212F44", Length = "0x14")]
		[Token(Token = "0x60026B0")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700058E")]
	internal virtual int ID
	{
		[Address(RVA = "0x1212D14", Offset = "0x1212D14", Length = "0x8")]
		[Token(Token = "0x60026A4")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x1700058D")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x12125F4", Offset = "0x12125F4", Length = "0x58")]
		[Token(Token = "0x600269F")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x1700058C")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x121259C", Offset = "0x121259C", Length = "0x58")]
		[Token(Token = "0x600269E")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000590")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x1212F80", Offset = "0x1212F80", Length = "0x44")]
		[Token(Token = "0x60026B4")]
		 get { } //Length: 68
		[Address(RVA = "0x1212FC4", Offset = "0x1212FC4", Length = "0x130")]
		[Token(Token = "0x60026B5")]
		 set { } //Length: 304
	}

	[Address(RVA = "0x12130F4", Offset = "0x12130F4", Length = "0x68")]
	[Token(Token = "0x60026B6")]
	private static JapaneseCalendar() { }

	[Address(RVA = "0x1212B5C", Offset = "0x1212B5C", Length = "0x1B8")]
	[Token(Token = "0x60026A3")]
	public JapaneseCalendar() { }

	[Address(RVA = "0x120E018", Offset = "0x120E018", Length = "0xD4")]
	[Token(Token = "0x60026B2")]
	internal static String[] EnglishEraNames() { }

	[Address(RVA = "0x120DF44", Offset = "0x120DF44", Length = "0xD4")]
	[Token(Token = "0x60026B1")]
	internal static String[] EraNames() { }

	[Address(RVA = "0x1212F44", Offset = "0x1212F44", Length = "0x14")]
	[Token(Token = "0x60026B0")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x1212D14", Offset = "0x1212D14", Length = "0x8")]
	[Token(Token = "0x60026A4")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x12125F4", Offset = "0x12125F4", Length = "0x58")]
	[Token(Token = "0x600269F")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x121259C", Offset = "0x121259C", Length = "0x58")]
	[Token(Token = "0x600269E")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x1212F80", Offset = "0x1212F80", Length = "0x44")]
	[Token(Token = "0x60026B4")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x1212D44", Offset = "0x1212D44", Length = "0x14")]
	[Token(Token = "0x60026A7")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x1212D58", Offset = "0x1212D58", Length = "0x14")]
	[Token(Token = "0x60026A8")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x1212D1C", Offset = "0x1212D1C", Length = "0x14")]
	[Token(Token = "0x60026A5")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x1212D30", Offset = "0x1212D30", Length = "0x14")]
	[Token(Token = "0x60026A6")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x1212AAC", Offset = "0x1212AAC", Length = "0xB0")]
	[Token(Token = "0x60026A2")]
	internal static Calendar GetDefaultInstance() { }

	[Address(RVA = "0x1212D90", Offset = "0x1212D90", Length = "0x14")]
	[Token(Token = "0x60026AA")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x121264C", Offset = "0x121264C", Length = "0x458")]
	[Token(Token = "0x60026A0")]
	internal static EraInfo[] GetEraInfo() { }

	[Address(RVA = "0x1212AA4", Offset = "0x1212AA4", Length = "0x8")]
	[Token(Token = "0x60026A1")]
	private static EraInfo[] GetErasFromRegistry() { }

	[Address(RVA = "0x1212DA4", Offset = "0x1212DA4", Length = "0x14")]
	[Token(Token = "0x60026AB")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x1212D6C", Offset = "0x1212D6C", Length = "0x24")]
	[Token(Token = "0x60026A9")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1212DB8", Offset = "0x1212DB8", Length = "0x14")]
	[Token(Token = "0x60026AC")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x1212DCC", Offset = "0x1212DCC", Length = "0x14")]
	[Token(Token = "0x60026AD")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x1212F58", Offset = "0x1212F58", Length = "0x28")]
	[Token(Token = "0x60026B3")]
	internal virtual bool IsValidYear(int year, int era) { }

	[Address(RVA = "0x1212FC4", Offset = "0x1212FC4", Length = "0x130")]
	[Token(Token = "0x60026B5")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x1212DE0", Offset = "0x1212DE0", Length = "0x20")]
	[Token(Token = "0x60026AE")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x1212E00", Offset = "0x1212E00", Length = "0x144")]
	[Token(Token = "0x60026AF")]
	public virtual int ToFourDigitYear(int year) { }

}

