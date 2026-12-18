namespace System.Globalization;

[Token(Token = "0x2000539")]
internal class GregorianCalendarHelper
{
	[Token(Token = "0x40015CB")]
	internal static readonly Int32[] DaysToMonth365; //Field offset: 0x0
	[Token(Token = "0x40015CC")]
	internal static readonly Int32[] DaysToMonth366; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015CD")]
	internal int m_maxYear; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015CE")]
	internal int m_minYear; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015CF")]
	internal Calendar m_Cal; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015D0")]
	internal EraInfo[] m_EraInfo; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015D1")]
	internal Int32[] m_eras; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015D2")]
	internal DateTime m_minDate; //Field offset: 0x30

	[Token(Token = "0x17000585")]
	public Int32[] Eras
	{
		[Address(RVA = "0x1210964", Offset = "0x1210964", Length = "0xF4")]
		[Token(Token = "0x600267A")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000584")]
	internal int MaxYear
	{
		[Address(RVA = "0x120F974", Offset = "0x120F974", Length = "0x8")]
		[Token(Token = "0x600266B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1210EFC", Offset = "0x1210EFC", Length = "0xD0")]
	[Token(Token = "0x6002681")]
	private static GregorianCalendarHelper() { }

	[Address(RVA = "0x120F97C", Offset = "0x120F97C", Length = "0x78")]
	[Token(Token = "0x600266C")]
	internal GregorianCalendarHelper(Calendar cal, EraInfo[] eraInfo) { }

	[Address(RVA = "0x120FF30", Offset = "0x120FF30", Length = "0x1E4")]
	[Token(Token = "0x6002674")]
	internal void CheckTicksRange(long ticks) { }

	[Address(RVA = "0x12102E4", Offset = "0x12102E4", Length = "0x80")]
	[Token(Token = "0x6002672")]
	internal static long DateToTicks(int year, int month, int day) { }

	[Address(RVA = "0x1210964", Offset = "0x1210964", Length = "0xF4")]
	[Token(Token = "0x600267A")]
	public Int32[] get_Eras() { }

	[Address(RVA = "0x120F974", Offset = "0x120F974", Length = "0x8")]
	[Token(Token = "0x600266B")]
	internal int get_MaxYear() { }

	[Address(RVA = "0x1210114", Offset = "0x1210114", Length = "0x1D0")]
	[Token(Token = "0x6002671")]
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	[Address(RVA = "0x120FD10", Offset = "0x120FD10", Length = "0x220")]
	[Token(Token = "0x6002670")]
	internal override int GetDatePart(long ticks, int part) { }

	[Address(RVA = "0x1210510", Offset = "0x1210510", Length = "0x80")]
	[Token(Token = "0x6002675")]
	public int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x1210590", Offset = "0x1210590", Length = "0xCC")]
	[Token(Token = "0x6002676")]
	public DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x121065C", Offset = "0x121065C", Length = "0x19C")]
	[Token(Token = "0x6002677")]
	public int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x12107F8", Offset = "0x12107F8", Length = "0x60")]
	[Token(Token = "0x6002678")]
	public int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x1210858", Offset = "0x1210858", Length = "0x10C")]
	[Token(Token = "0x6002679")]
	public int GetEra(DateTime time) { }

	[Address(RVA = "0x120FCD8", Offset = "0x120FCD8", Length = "0x1C")]
	[Token(Token = "0x600266E")]
	internal int GetGregorianYear(int year, int era) { }

	[Address(RVA = "0x1210A58", Offset = "0x1210A58", Length = "0x80")]
	[Token(Token = "0x600267B")]
	public int GetMonth(DateTime time) { }

	[Address(RVA = "0x1210AD8", Offset = "0x1210AD8", Length = "0x18")]
	[Token(Token = "0x600267C")]
	public int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1210AF0", Offset = "0x1210AF0", Length = "0x12C")]
	[Token(Token = "0x600267D")]
	public int GetYear(DateTime time) { }

	[Address(RVA = "0x120F9F4", Offset = "0x120F9F4", Length = "0x2E4")]
	[Token(Token = "0x600266D")]
	private int GetYearOffset(int year, int era, bool throwOnError) { }

	[Address(RVA = "0x1210C1C", Offset = "0x1210C1C", Length = "0x70")]
	[Token(Token = "0x600267E")]
	public bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x120FCF4", Offset = "0x120FCF4", Length = "0x1C")]
	[Token(Token = "0x600266F")]
	internal bool IsValidYear(int year, int era) { }

	[Address(RVA = "0x1210364", Offset = "0x1210364", Length = "0x1AC")]
	[Token(Token = "0x6002673")]
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	[Address(RVA = "0x1210C8C", Offset = "0x1210C8C", Length = "0x104")]
	[Token(Token = "0x600267F")]
	public DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x1210D90", Offset = "0x1210D90", Length = "0x16C")]
	[Token(Token = "0x6002680")]
	public int ToFourDigitYear(int year, int twoDigitYearMax) { }

}

