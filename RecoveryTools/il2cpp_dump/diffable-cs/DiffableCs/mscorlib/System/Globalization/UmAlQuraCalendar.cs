namespace System.Globalization;

[Token(Token = "0x2000542")]
public class UmAlQuraCalendar : Calendar
{
	[Token(Token = "0x2000543")]
	public struct DateMapping
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400161B")]
		internal int HijriMonthsLengthFlags; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400161C")]
		internal DateTime GregorianDate; //Field offset: 0x8

		[Address(RVA = "0x1233BD0", Offset = "0x1233BD0", Length = "0x40")]
		[Token(Token = "0x600274D")]
		internal DateMapping(int MonthsLengthFlags, int GYear, int GMonth, int GDay) { }

	}

	[Token(Token = "0x4001618")]
	private static readonly DateMapping[] HijriYearInfo; //Field offset: 0x0
	[Token(Token = "0x4001619")]
	internal static DateTime minDate; //Field offset: 0x8
	[Token(Token = "0x400161A")]
	internal static DateTime maxDate; //Field offset: 0x10

	[Token(Token = "0x170005BF")]
	internal virtual int BaseCalendarID
	{
		[Address(RVA = "0x1216794", Offset = "0x1216794", Length = "0x8")]
		[Token(Token = "0x6002733")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005C1")]
	public virtual Int32[] Eras
	{
		[Address(RVA = "0x12175B4", Offset = "0x12175B4", Length = "0x64")]
		[Token(Token = "0x6002743")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170005C0")]
	internal virtual int ID
	{
		[Address(RVA = "0x121679C", Offset = "0x121679C", Length = "0x8")]
		[Token(Token = "0x6002734")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005BE")]
	public virtual DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x1216728", Offset = "0x1216728", Length = "0x58")]
		[Token(Token = "0x6002731")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170005BD")]
	public virtual DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x12166D0", Offset = "0x12166D0", Length = "0x58")]
		[Token(Token = "0x6002730")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170005C2")]
	public virtual int TwoDigitYearMax
	{
		[Address(RVA = "0x1217964", Offset = "0x1217964", Length = "0x44")]
		[Token(Token = "0x6002749")]
		 get { } //Length: 68
		[Address(RVA = "0x12179A8", Offset = "0x12179A8", Length = "0x114")]
		[Token(Token = "0x600274A")]
		 set { } //Length: 276
	}

	[Address(RVA = "0x1217BEC", Offset = "0x1217BEC", Length = "0x20C")]
	[Token(Token = "0x600274C")]
	private static UmAlQuraCalendar() { }

	[Address(RVA = "0x1216780", Offset = "0x1216780", Length = "0x14")]
	[Token(Token = "0x6002732")]
	public UmAlQuraCalendar() { }

	[Address(RVA = "0x1216B9C", Offset = "0x1216B9C", Length = "0x78")]
	[Token(Token = "0x6002738")]
	internal static void CheckEraRange(int era) { }

	[Address(RVA = "0x12169BC", Offset = "0x12169BC", Length = "0x1E0")]
	[Token(Token = "0x6002737")]
	internal static void CheckTicksRange(long ticks) { }

	[Address(RVA = "0x1216D54", Offset = "0x1216D54", Length = "0xDC")]
	[Token(Token = "0x600273A")]
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	[Address(RVA = "0x1216C14", Offset = "0x1216C14", Length = "0x140")]
	[Token(Token = "0x6002739")]
	internal static void CheckYearRange(int year, int era) { }

	[Address(RVA = "0x1216E30", Offset = "0x1216E30", Length = "0x2EC")]
	[Token(Token = "0x600273B")]
	private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay) { }

	[Address(RVA = "0x12167A4", Offset = "0x12167A4", Length = "0x154")]
	[Token(Token = "0x6002735")]
	private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg) { }

	[Address(RVA = "0x1216794", Offset = "0x1216794", Length = "0x8")]
	[Token(Token = "0x6002733")]
	internal virtual int get_BaseCalendarID() { }

	[Address(RVA = "0x12175B4", Offset = "0x12175B4", Length = "0x64")]
	[Token(Token = "0x6002743")]
	public virtual Int32[] get_Eras() { }

	[Address(RVA = "0x121679C", Offset = "0x121679C", Length = "0x8")]
	[Token(Token = "0x6002734")]
	internal virtual int get_ID() { }

	[Address(RVA = "0x1216728", Offset = "0x1216728", Length = "0x58")]
	[Token(Token = "0x6002731")]
	public virtual DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x12166D0", Offset = "0x12166D0", Length = "0x58")]
	[Token(Token = "0x6002730")]
	public virtual DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x1217964", Offset = "0x1217964", Length = "0x44")]
	[Token(Token = "0x6002749")]
	public virtual int get_TwoDigitYearMax() { }

	[Address(RVA = "0x12168F8", Offset = "0x12168F8", Length = "0xC4")]
	[Token(Token = "0x6002736")]
	private static long GetAbsoluteDateUmAlQura(int year, int month, int day) { }

	[Address(RVA = "0x121711C", Offset = "0x121711C", Length = "0x188")]
	[Token(Token = "0x600273C")]
	internal override int GetDatePart(DateTime time, int part) { }

	[Address(RVA = "0x12172A4", Offset = "0x12172A4", Length = "0x14")]
	[Token(Token = "0x600273D")]
	public virtual int GetDayOfMonth(DateTime time) { }

	[Address(RVA = "0x12172B8", Offset = "0x12172B8", Length = "0xA8")]
	[Token(Token = "0x600273E")]
	public virtual DayOfWeek GetDayOfWeek(DateTime time) { }

	[Address(RVA = "0x1217360", Offset = "0x1217360", Length = "0xB4")]
	[Token(Token = "0x600273F")]
	public virtual int GetDaysInMonth(int year, int month, int era) { }

	[Address(RVA = "0x12174B4", Offset = "0x12174B4", Length = "0x6C")]
	[Token(Token = "0x6002741")]
	public virtual int GetDaysInYear(int year, int era) { }

	[Address(RVA = "0x1217520", Offset = "0x1217520", Length = "0x94")]
	[Token(Token = "0x6002742")]
	public virtual int GetEra(DateTime time) { }

	[Address(RVA = "0x1217618", Offset = "0x1217618", Length = "0x14")]
	[Token(Token = "0x6002744")]
	public virtual int GetMonth(DateTime time) { }

	[Address(RVA = "0x121762C", Offset = "0x121762C", Length = "0x6C")]
	[Token(Token = "0x6002745")]
	public virtual int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x1217698", Offset = "0x1217698", Length = "0x14")]
	[Token(Token = "0x6002746")]
	public virtual int GetYear(DateTime time) { }

	[Address(RVA = "0x1216570", Offset = "0x1216570", Length = "0x160")]
	[Token(Token = "0x600272F")]
	private static DateMapping[] InitDateMapping() { }

	[Address(RVA = "0x12176AC", Offset = "0x12176AC", Length = "0x78")]
	[Token(Token = "0x6002747")]
	public virtual bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x1217414", Offset = "0x1217414", Length = "0xA0")]
	[Token(Token = "0x6002740")]
	internal static int RealGetDaysInYear(int year) { }

	[Address(RVA = "0x12179A8", Offset = "0x12179A8", Length = "0x114")]
	[Token(Token = "0x600274A")]
	public virtual void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x1217724", Offset = "0x1217724", Length = "0x240")]
	[Token(Token = "0x6002748")]
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x1217ABC", Offset = "0x1217ABC", Length = "0x130")]
	[Token(Token = "0x600274B")]
	public virtual int ToFourDigitYear(int year) { }

}

