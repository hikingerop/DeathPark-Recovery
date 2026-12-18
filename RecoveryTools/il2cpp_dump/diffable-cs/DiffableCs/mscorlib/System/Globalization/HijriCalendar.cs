namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200053B")]
public class HijriCalendar : Calendar
{
	[Token(Token = "0x40015DA")]
	public static readonly int HijriEra; //Field offset: 0x0
	[Token(Token = "0x40015DB")]
	internal static readonly Int32[] HijriMonthDays; //Field offset: 0x8
	[Token(Token = "0x40015DD")]
	internal static readonly DateTime calendarMinValue; //Field offset: 0x10
	[Token(Token = "0x40015DE")]
	internal static readonly DateTime calendarMaxValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40015DC")]
	private int m_HijriAdvance; //Field offset: 0x1C

	[Token(Token = "0x1700058A")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x1211D8C", Offset = "0x1211D8C", Length = "0x9C")]
		[Token(Token = "0x6002694")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000589")]
	public int HijriAdjustment
	{
		[Address(RVA = "0x1211220", Offset = "0x1211220", Length = "0x68")]
		[Token(Token = "0x6002688")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000588")]
	internal virtual int ID
	{
		[Address(RVA = "0x1211098", Offset = "0x1211098", Length = "0x8")]
		[Token(Token = "0x6002685")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x17000587")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x1211024", Offset = "0x1211024", Length = "0x58")]
		[Token(Token = "0x6002683")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x17000586")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x1210FCC", Offset = "0x1210FCC", Length = "0x58")]
		[Token(Token = "0x6002682")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700058B")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x1212208", Offset = "0x1212208", Length = "0x44")]
		[Token(Token = "0x600269A")]
		 get { } //Length: 68
		[Address(RVA = "0x121224C", Offset = "0x121224C", Length = "0x10C")]
		[Token(Token = "0x600269B")]
		 set { } //Length: 268
	}

	[Address(RVA = "0x1212488", Offset = "0x1212488", Length = "0x114")]
	[Token(Token = "0x600269D")]
	private static HijriCalendar() { }

	[Address(RVA = "0x121107C", Offset = "0x121107C", Length = "0x1C")]
	[Token(Token = "0x6002684")]
	public HijriCalendar() { }

	[Address(RVA = "0x1211470", Offset = "0x1211470", Length = "0xCC")]
	[Token(Token = "0x600268B")]
	internal static void CheckEraRange(int era) { }

	[Address(RVA = "0x1211290", Offset = "0x1211290", Length = "0x1E0")]
	[Token(Token = "0x600268A")]
	internal static void CheckTicksRange(long ticks) { }

	[Address(RVA = "0x1211688", Offset = "0x1211688", Length = "0x17C")]
	[Token(Token = "0x600268D")]
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	[Address(RVA = "0x121153C", Offset = "0x121153C", Length = "0x14C")]
	[Token(Token = "0x600268C")]
	internal static void CheckYearRange(int year, int era) { }

	[Address(RVA = "0x1211168", Offset = "0x1211168", Length = "0xB8")]
	[Token(Token = "0x6002687")]
	private long DaysUpToHijriYear(int HijriYear) { }

	[Address(RVA = "0x1211D8C", Offset = "0x1211D8C", Length = "0x9C")]
	[Token(Token = "0x6002694")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x1211220", Offset = "0x1211220", Length = "0x68")]
	[Token(Token = "0x6002688")]
	public int get_HijriAdjustment() { }

	[Address(RVA = "0x1211098", Offset = "0x1211098", Length = "0x8")]
	[Token(Token = "0x6002685")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x1211024", Offset = "0x1211024", Length = "0x58")]
	[Token(Token = "0x6002683")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x1210FCC", Offset = "0x1210FCC", Length = "0x58")]
	[Token(Token = "0x6002682")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x1212208", Offset = "0x1212208", Length = "0x44")]
	[Token(Token = "0x600269A")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x12110A0", Offset = "0x12110A0", Length = "0xC8")]
	[Token(Token = "0x6002686")]
	private long GetAbsoluteDateHijri(int y, int m, int d) { }

	[Address(RVA = "0x1211288", Offset = "0x1211288", Length = "0x8")]
	[Token(Token = "0x6002689")]
	private static int GetAdvanceHijriDate() { }

	[Address(RVA = "0x1211804", Offset = "0x1211804", Length = "0x270")]
	[Token(Token = "0x600268E")]
	internal override int GetDatePart(long ticks, int part) { }

	[Address(RVA = "0x1211A74", Offset = "0x1211A74", Length = "0x84")]
	[Token(Token = "0x600268F")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x1211AF8", Offset = "0x1211AF8", Length = "0xA8")]
	[Token(Token = "0x6002690")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x1211BA0", Offset = "0x1211BA0", Length = "0xBC")]
	[Token(Token = "0x6002691")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x1211C5C", Offset = "0x1211C5C", Length = "0x94")]
	[Token(Token = "0x6002692")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x1211CF0", Offset = "0x1211CF0", Length = "0x9C")]
	[Token(Token = "0x6002693")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x1211E28", Offset = "0x1211E28", Length = "0x84")]
	[Token(Token = "0x6002695")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x1211EAC", Offset = "0x1211EAC", Length = "0x6C")]
	[Token(Token = "0x6002696")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1211F18", Offset = "0x1211F18", Length = "0x84")]
	[Token(Token = "0x6002697")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x1211F9C", Offset = "0x1211F9C", Length = "0xA0")]
	[Token(Token = "0x6002698")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x121224C", Offset = "0x121224C", Length = "0x10C")]
	[Token(Token = "0x600269B")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x121203C", Offset = "0x121203C", Length = "0x1CC")]
	[Token(Token = "0x6002699")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x1212358", Offset = "0x1212358", Length = "0x130")]
	[Token(Token = "0x600269C")]
	public virtual int ToFourDigitYear(int year) { }

}

