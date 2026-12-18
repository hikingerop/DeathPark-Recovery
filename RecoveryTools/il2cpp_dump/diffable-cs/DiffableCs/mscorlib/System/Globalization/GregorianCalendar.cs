namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000537")]
public class GregorianCalendar : Calendar
{
	[Token(Token = "0x40015C0")]
	internal static readonly Int32[] DaysToMonth365; //Field offset: 0x0
	[Token(Token = "0x40015C1")]
	internal static readonly Int32[] DaysToMonth366; //Field offset: 0x8
	[Token(Token = "0x40015C2")]
	private static Calendar s_defaultInstance; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40015BF")]
	internal GregorianCalendarTypes m_type; //Field offset: 0x1C

	[Token(Token = "0x17000582")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x120EE98", Offset = "0x120EE98", Length = "0x64")]
		[Token(Token = "0x600265E")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000581")]
	internal virtual int ID
	{
		[Address(RVA = "0x120E574", Offset = "0x120E574", Length = "0x8")]
		[Token(Token = "0x6002656")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x17000580")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x120E2E0", Offset = "0x120E2E0", Length = "0x58")]
		[Token(Token = "0x6002652")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x1700057F")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x120E288", Offset = "0x120E288", Length = "0x58")]
		[Token(Token = "0x6002651")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000583")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x120F468", Offset = "0x120F468", Length = "0x44")]
		[Token(Token = "0x6002665")]
		 get { } //Length: 68
		[Address(RVA = "0x120F4AC", Offset = "0x120F4AC", Length = "0x10C")]
		[Token(Token = "0x6002666")]
		 set { } //Length: 268
	}

	[Address(RVA = "0x120F6CC", Offset = "0x120F6CC", Length = "0xD0")]
	[Token(Token = "0x6002668")]
	private static GregorianCalendar() { }

	[Address(RVA = "0x120E400", Offset = "0x120E400", Length = "0x2C")]
	[Token(Token = "0x6002654")]
	public GregorianCalendar() { }

	[Address(RVA = "0x120E42C", Offset = "0x120E42C", Length = "0x148")]
	[Token(Token = "0x6002655")]
	public GregorianCalendar(GregorianCalendarTypes type) { }

	[Address(RVA = "0x120EE98", Offset = "0x120EE98", Length = "0x64")]
	[Token(Token = "0x600265E")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x120E574", Offset = "0x120E574", Length = "0x8")]
	[Token(Token = "0x6002656")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x120E2E0", Offset = "0x120E2E0", Length = "0x58")]
	[Token(Token = "0x6002652")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x120E288", Offset = "0x120E288", Length = "0x58")]
	[Token(Token = "0x6002651")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x120F468", Offset = "0x120F468", Length = "0x44")]
	[Token(Token = "0x6002665")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x120E784", Offset = "0x120E784", Length = "0x1D0")]
	[Token(Token = "0x6002658")]
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	[Address(RVA = "0x120E57C", Offset = "0x120E57C", Length = "0x208")]
	[Token(Token = "0x6002657")]
	internal override int GetDatePart(long ticks, int part) { }

	[Address(RVA = "0x120E954", Offset = "0x120E954", Length = "0x84")]
	[Token(Token = "0x6002659")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x120E9D8", Offset = "0x120E9D8", Length = "0xA8")]
	[Token(Token = "0x600265A")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x120EA80", Offset = "0x120EA80", Length = "0x290")]
	[Token(Token = "0x600265B")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x120ED10", Offset = "0x120ED10", Length = "0x180")]
	[Token(Token = "0x600265C")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x120E338", Offset = "0x120E338", Length = "0xC8")]
	[Token(Token = "0x6002653")]
	internal static Calendar GetDefaultInstance() { }

	[Address(RVA = "0x120EE90", Offset = "0x120EE90", Length = "0x8")]
	[Token(Token = "0x600265D")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x120EEFC", Offset = "0x120EEFC", Length = "0x84")]
	[Token(Token = "0x600265F")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x120EF80", Offset = "0x120EF80", Length = "0x144")]
	[Token(Token = "0x6002660")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x120F0C4", Offset = "0x120F0C4", Length = "0x84")]
	[Token(Token = "0x6002661")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x120F148", Offset = "0x120F148", Length = "0x190")]
	[Token(Token = "0x6002662")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x120E1BC", Offset = "0x120E1BC", Length = "0xCC")]
	[OnDeserialized]
	[Token(Token = "0x6002650")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x120F4AC", Offset = "0x120F4AC", Length = "0x10C")]
	[Token(Token = "0x6002666")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x120F2D8", Offset = "0x120F2D8", Length = "0x9C")]
	[Token(Token = "0x6002663")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x120F5B8", Offset = "0x120F5B8", Length = "0x114")]
	[Token(Token = "0x6002667")]
	public virtual int ToFourDigitYear(int year) { }

	[Address(RVA = "0x120F374", Offset = "0x120F374", Length = "0xF4")]
	[Token(Token = "0x6002664")]
	internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

}

