namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000541")]
public class ThaiBuddhistCalendar : Calendar
{
	[Token(Token = "0x4001616")]
	internal static EraInfo[] thaiBuddhistEraInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001617")]
	internal GregorianCalendarHelper helper; //Field offset: 0x20

	[Token(Token = "0x170005BB")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x121624C", Offset = "0x121624C", Length = "0x14")]
		[Token(Token = "0x600272A")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170005BA")]
	internal virtual int ID
	{
		[Address(RVA = "0x1216160", Offset = "0x1216160", Length = "0x8")]
		[Token(Token = "0x600271F")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x170005B9")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x1216064", Offset = "0x1216064", Length = "0x58")]
		[Token(Token = "0x600271D")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x170005B8")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x121600C", Offset = "0x121600C", Length = "0x58")]
		[Token(Token = "0x600271C")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170005BC")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x1216260", Offset = "0x1216260", Length = "0x44")]
		[Token(Token = "0x600272B")]
		 get { } //Length: 68
		[Address(RVA = "0x12162A4", Offset = "0x12162A4", Length = "0x130")]
		[Token(Token = "0x600272C")]
		 set { } //Length: 304
	}

	[Address(RVA = "0x121647C", Offset = "0x121647C", Length = "0xF4")]
	[Token(Token = "0x600272E")]
	private static ThaiBuddhistCalendar() { }

	[Address(RVA = "0x12160BC", Offset = "0x12160BC", Length = "0xA4")]
	[Token(Token = "0x600271E")]
	public ThaiBuddhistCalendar() { }

	[Address(RVA = "0x121624C", Offset = "0x121624C", Length = "0x14")]
	[Token(Token = "0x600272A")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x1216160", Offset = "0x1216160", Length = "0x8")]
	[Token(Token = "0x600271F")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x1216064", Offset = "0x1216064", Length = "0x58")]
	[Token(Token = "0x600271D")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x121600C", Offset = "0x121600C", Length = "0x58")]
	[Token(Token = "0x600271C")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x1216260", Offset = "0x1216260", Length = "0x44")]
	[Token(Token = "0x600272B")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x1216190", Offset = "0x1216190", Length = "0x14")]
	[Token(Token = "0x6002722")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x12161A4", Offset = "0x12161A4", Length = "0x14")]
	[Token(Token = "0x6002723")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x1216168", Offset = "0x1216168", Length = "0x14")]
	[Token(Token = "0x6002720")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x121617C", Offset = "0x121617C", Length = "0x14")]
	[Token(Token = "0x6002721")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x12161DC", Offset = "0x12161DC", Length = "0x14")]
	[Token(Token = "0x6002725")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x12161F0", Offset = "0x12161F0", Length = "0x14")]
	[Token(Token = "0x6002726")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x12161B8", Offset = "0x12161B8", Length = "0x24")]
	[Token(Token = "0x6002724")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1216204", Offset = "0x1216204", Length = "0x14")]
	[Token(Token = "0x6002727")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x1216218", Offset = "0x1216218", Length = "0x14")]
	[Token(Token = "0x6002728")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x12162A4", Offset = "0x12162A4", Length = "0x130")]
	[Token(Token = "0x600272C")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x121622C", Offset = "0x121622C", Length = "0x20")]
	[Token(Token = "0x6002729")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x12163D4", Offset = "0x12163D4", Length = "0xA8")]
	[Token(Token = "0x600272D")]
	public virtual int ToFourDigitYear(int year) { }

}

