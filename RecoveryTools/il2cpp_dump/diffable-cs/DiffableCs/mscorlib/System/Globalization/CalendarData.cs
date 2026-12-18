namespace System.Globalization;

[Token(Token = "0x2000536")]
internal class CalendarData
{
	[Token(Token = "0x40015A8")]
	internal const int MAX_CALENDARS = 23; //Field offset: 0x0
	[Token(Token = "0x40015BC")]
	internal static CalendarData Invariant; //Field offset: 0x0
	[Token(Token = "0x40015BD")]
	private static String[] HEBREW_MONTH_NAMES; //Field offset: 0x8
	[Token(Token = "0x40015BE")]
	private static String[] HEBREW_LEAP_MONTH_NAMES; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015A9")]
	internal string sNativeName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015AA")]
	internal String[] saShortDates; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40015AB")]
	internal String[] saYearMonths; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40015AC")]
	internal String[] saLongDates; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40015AD")]
	internal string sMonthDay; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40015AE")]
	internal String[] saEraNames; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40015AF")]
	internal String[] saAbbrevEraNames; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40015B0")]
	internal String[] saAbbrevEnglishEraNames; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40015B1")]
	internal String[] saDayNames; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40015B2")]
	internal String[] saAbbrevDayNames; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40015B3")]
	internal String[] saSuperShortDayNames; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40015B4")]
	internal String[] saMonthNames; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40015B5")]
	internal String[] saAbbrevMonthNames; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40015B6")]
	internal String[] saMonthGenitiveNames; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40015B7")]
	internal String[] saAbbrevMonthGenitiveNames; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40015B8")]
	internal String[] saLeapYearMonthNames; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40015B9")]
	internal int iTwoDigitYearMax; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40015BA")]
	internal int iCurrentEra; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40015BB")]
	internal bool bUseUserOverrides; //Field offset: 0x98

	[Address(RVA = "0x120C490", Offset = "0x120C490", Length = "0xC64")]
	[Token(Token = "0x6002645")]
	private static CalendarData() { }

	[Address(RVA = "0x120C480", Offset = "0x120C480", Length = "0x10")]
	[Token(Token = "0x6002644")]
	private CalendarData() { }

	[Address(RVA = "0x120D0F4", Offset = "0x120D0F4", Length = "0x534")]
	[Token(Token = "0x6002646")]
	internal CalendarData(string localeName, int calendarId, bool bUseUserOverrides) { }

	[Address(RVA = "0x120E0EC", Offset = "0x120E0EC", Length = "0xCC")]
	[Token(Token = "0x600264C")]
	private static string CalendarIdToCultureName(int calendarId) { }

	[Address(RVA = "0x120E1B8", Offset = "0x120E1B8", Length = "0x4")]
	[Token(Token = "0x600264F")]
	private bool fill_calendar_data(string localeName, int datetimeIndex) { }

	[Address(RVA = "0x120BD94", Offset = "0x120BD94", Length = "0xA8")]
	[Token(Token = "0x600264B")]
	internal static CalendarData GetCalendarData(int calendarId) { }

	[Address(RVA = "0x120DD7C", Offset = "0x120DD7C", Length = "0xE4")]
	[Token(Token = "0x6002649")]
	private static String[] GetJapaneseEnglishEraNames() { }

	[Address(RVA = "0x120DE60", Offset = "0x120DE60", Length = "0xE4")]
	[Token(Token = "0x6002648")]
	private static String[] GetJapaneseEraNames() { }

	[Address(RVA = "0x120DAA4", Offset = "0x120DAA4", Length = "0x2D8")]
	[Token(Token = "0x600264A")]
	private void InitializeAbbreviatedEraNames(string localeName, int calendarId) { }

	[Address(RVA = "0x120D6DC", Offset = "0x120D6DC", Length = "0x3C8")]
	[Token(Token = "0x6002647")]
	private void InitializeEraNames(string localeName, int calendarId) { }

	[Address(RVA = "0x120D628", Offset = "0x120D628", Length = "0xB4")]
	[Token(Token = "0x600264E")]
	private static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId) { }

	[Address(RVA = "0x120C478", Offset = "0x120C478", Length = "0x8")]
	[Token(Token = "0x600264D")]
	public static int nativeGetTwoDigitYearMax(int calID) { }

}

