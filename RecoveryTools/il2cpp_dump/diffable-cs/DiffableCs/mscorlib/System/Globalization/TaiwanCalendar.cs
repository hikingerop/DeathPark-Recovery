namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200053F")]
public class TaiwanCalendar : Calendar
{
	[Token(Token = "0x4001609")]
	internal static EraInfo[] taiwanEraInfo; //Field offset: 0x0
	[Token(Token = "0x400160A")]
	internal static Calendar s_defaultInstance; //Field offset: 0x8
	[Token(Token = "0x400160C")]
	internal static readonly DateTime calendarMinValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400160B")]
	internal GregorianCalendarHelper helper; //Field offset: 0x20

	[Token(Token = "0x170005B3")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x1214898", Offset = "0x1214898", Length = "0x14")]
		[Token(Token = "0x60026FB")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170005B2")]
	internal virtual int ID
	{
		[Address(RVA = "0x12147AC", Offset = "0x12147AC", Length = "0x8")]
		[Token(Token = "0x60026F0")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x170005B1")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x1214754", Offset = "0x1214754", Length = "0x58")]
		[Token(Token = "0x60026EE")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x170005B0")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x12146FC", Offset = "0x12146FC", Length = "0x58")]
		[Token(Token = "0x60026ED")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170005B4")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x12148AC", Offset = "0x12148AC", Length = "0x44")]
		[Token(Token = "0x60026FC")]
		 get { } //Length: 68
		[Address(RVA = "0x12148F0", Offset = "0x12148F0", Length = "0x130")]
		[Token(Token = "0x60026FD")]
		 set { } //Length: 304
	}

	[Address(RVA = "0x1214B64", Offset = "0x1214B64", Length = "0x120")]
	[Token(Token = "0x60026FF")]
	private static TaiwanCalendar() { }

	[Address(RVA = "0x1214544", Offset = "0x1214544", Length = "0x1B8")]
	[Token(Token = "0x60026EF")]
	public TaiwanCalendar() { }

	[Address(RVA = "0x1214898", Offset = "0x1214898", Length = "0x14")]
	[Token(Token = "0x60026FB")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x12147AC", Offset = "0x12147AC", Length = "0x8")]
	[Token(Token = "0x60026F0")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x1214754", Offset = "0x1214754", Length = "0x58")]
	[Token(Token = "0x60026EE")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x12146FC", Offset = "0x12146FC", Length = "0x58")]
	[Token(Token = "0x60026ED")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x12148AC", Offset = "0x12148AC", Length = "0x44")]
	[Token(Token = "0x60026FC")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x12147DC", Offset = "0x12147DC", Length = "0x14")]
	[Token(Token = "0x60026F3")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x12147F0", Offset = "0x12147F0", Length = "0x14")]
	[Token(Token = "0x60026F4")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x12147B4", Offset = "0x12147B4", Length = "0x14")]
	[Token(Token = "0x60026F1")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x12147C8", Offset = "0x12147C8", Length = "0x14")]
	[Token(Token = "0x60026F2")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x1214494", Offset = "0x1214494", Length = "0xB0")]
	[Token(Token = "0x60026EC")]
	internal static Calendar GetDefaultInstance() { }

	[Address(RVA = "0x1214828", Offset = "0x1214828", Length = "0x14")]
	[Token(Token = "0x60026F6")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x121483C", Offset = "0x121483C", Length = "0x14")]
	[Token(Token = "0x60026F7")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x1214804", Offset = "0x1214804", Length = "0x24")]
	[Token(Token = "0x60026F5")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1214850", Offset = "0x1214850", Length = "0x14")]
	[Token(Token = "0x60026F8")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x1214864", Offset = "0x1214864", Length = "0x14")]
	[Token(Token = "0x60026F9")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x12148F0", Offset = "0x12148F0", Length = "0x130")]
	[Token(Token = "0x60026FD")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x1214878", Offset = "0x1214878", Length = "0x20")]
	[Token(Token = "0x60026FA")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x1214A20", Offset = "0x1214A20", Length = "0x144")]
	[Token(Token = "0x60026FE")]
	public virtual int ToFourDigitYear(int year) { }

}

