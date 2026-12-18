namespace System;

[Token(Token = "0x20000B3")]
internal static class DateTimeParse
{
	[CompilerGenerated]
	[Token(Token = "0x20000B8")]
	private sealed class <>c
	{
		[Token(Token = "0x40002A5")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002A6")]
		public static Func<MatchNumberDelegate> <>9__98_0; //Field offset: 0x8

		[Address(RVA = "0x128D3CC", Offset = "0x128D3CC", Length = "0x5C")]
		[Token(Token = "0x60006DB")]
		private static <>c() { }

		[Address(RVA = "0x128D428", Offset = "0x128D428", Length = "0x8")]
		[Token(Token = "0x60006DC")]
		public <>c() { }

		[Address(RVA = "0x128D430", Offset = "0x128D430", Length = "0x6C")]
		[Token(Token = "0x60006DD")]
		internal MatchNumberDelegate <DoStrictParse>b__98_0() { }

	}

	[Token(Token = "0x20000B7")]
	public enum DS
	{
		BEGIN = 0,
		N = 1,
		NN = 2,
		D_Nd = 3,
		D_NN = 4,
		D_NNd = 5,
		D_M = 6,
		D_MN = 7,
		D_NM = 8,
		D_MNd = 9,
		D_NDS = 10,
		D_Y = 11,
		D_YN = 12,
		D_YNd = 13,
		D_YM = 14,
		D_YMd = 15,
		D_S = 16,
		T_S = 17,
		T_Nt = 18,
		T_NNt = 19,
		ERROR = 20,
		DX_NN = 21,
		DX_NNN = 22,
		DX_MN = 23,
		DX_NM = 24,
		DX_MNN = 25,
		DX_DS = 26,
		DX_DSN = 27,
		DX_NDS = 28,
		DX_NNDS = 29,
		DX_YNN = 30,
		DX_YMN = 31,
		DX_YN = 32,
		DX_YM = 33,
		TX_N = 34,
		TX_NN = 35,
		TX_NNN = 36,
		TX_TS = 37,
		DX_NNY = 38,
	}

	[Token(Token = "0x20000B5")]
	public enum DTT
	{
		End = 0,
		NumEnd = 1,
		NumAmpm = 2,
		NumSpace = 3,
		NumDatesep = 4,
		NumTimesep = 5,
		MonthEnd = 6,
		MonthSpace = 7,
		MonthDatesep = 8,
		NumDatesuff = 9,
		NumTimesuff = 10,
		DayOfWeek = 11,
		YearSpace = 12,
		YearDateSep = 13,
		YearEnd = 14,
		TimeZone = 15,
		Era = 16,
		NumUTCTimeMark = 17,
		Unk = 18,
		NumLocalTimeMark = 19,
		Max = 20,
	}

	[Token(Token = "0x20000B4")]
	public sealed class MatchNumberDelegate : MulticastDelegate
	{

		[Address(RVA = "0x128D318", Offset = "0x128D318", Length = "0xA0")]
		[Token(Token = "0x60006D9")]
		public MatchNumberDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x128D3B8", Offset = "0x128D3B8", Length = "0x14")]
		[Token(Token = "0x60006DA")]
		public override bool Invoke(ref __DTString str, int digitLen, out int result) { }

	}

	[Token(Token = "0x20000B6")]
	public enum TM
	{
		NotSet = -1,
		AM = 0,
		PM = 1,
	}

	[Token(Token = "0x4000261")]
	internal static MatchNumberDelegate m_hebrewNumberParser; //Field offset: 0x0
	[Token(Token = "0x4000262")]
	private static DS[][] dateParsingStates; //Field offset: 0x8

	[Address(RVA = "0x128CB40", Offset = "0x128CB40", Length = "0x7D8")]
	[Token(Token = "0x60006D8")]
	private static DateTimeParse() { }

	[Address(RVA = "0x1287E60", Offset = "0x1287E60", Length = "0x4C")]
	[Token(Token = "0x60006AE")]
	private static bool AdjustHour(ref int hour, TM timeMark) { }

	[Address(RVA = "0x1287DA0", Offset = "0x1287DA0", Length = "0xC0")]
	[Token(Token = "0x60006AD")]
	private static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1289D6C", Offset = "0x1289D6C", Length = "0x29C")]
	[Token(Token = "0x60006C0")]
	private static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly) { }

	[Address(RVA = "0x1289C58", Offset = "0x1289C58", Length = "0x114")]
	[Token(Token = "0x60006BF")]
	private static bool AdjustTimeZoneToUniversal(ref DateTimeResult result) { }

	[Address(RVA = "0x1289564", Offset = "0x1289564", Length = "0x27C")]
	[Token(Token = "0x60006D1")]
	private static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles) { }

	[Address(RVA = "0x128B3C4", Offset = "0x128B3C4", Length = "0xB0")]
	[Token(Token = "0x60006CF")]
	private static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result) { }

	[Address(RVA = "0x1289A2C", Offset = "0x1289A2C", Length = "0x22C")]
	[Token(Token = "0x60006BE")]
	private static bool DateTimeOffsetTimeZonePostProcessing(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles) { }

	[Address(RVA = "0x12897E0", Offset = "0x12897E0", Length = "0x24C")]
	[Token(Token = "0x60006BD")]
	private static bool DetermineTimeZoneAdjustments(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly) { }

	[Address(RVA = "0x12839A4", Offset = "0x12839A4", Length = "0x804")]
	[Token(Token = "0x60006D6")]
	private static bool DoStrictParse(ReadOnlySpan<Char> s, ReadOnlySpan<Char> formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	[Address(RVA = "0x128B474", Offset = "0x128B474", Length = "0x360")]
	[Token(Token = "0x60006D2")]
	private static string ExpandPredefinedFormat(ReadOnlySpan<Char> format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result) { }

	[Address(RVA = "0x1287FFC", Offset = "0x1287FFC", Length = "0x58")]
	[Token(Token = "0x60006B2")]
	private static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1288054", Offset = "0x1288054", Length = "0xB4")]
	[Token(Token = "0x60006B3")]
	private static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1288108", Offset = "0x1288108", Length = "0x22C")]
	[Token(Token = "0x60006B4")]
	private static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1286AFC", Offset = "0x1286AFC", Length = "0x100")]
	[Token(Token = "0x60006D0")]
	private static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles) { }

	[Address(RVA = "0x12837D0", Offset = "0x12837D0", Length = "0x1D4")]
	[Token(Token = "0x60006D7")]
	private static Exception GetDateTimeParseException(ref DateTimeResult result) { }

	[Address(RVA = "0x1287038", Offset = "0x1287038", Length = "0x224")]
	[Token(Token = "0x60006A4")]
	private static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x12875E0", Offset = "0x12875E0", Length = "0x2E4")]
	[Token(Token = "0x60006A7")]
	private static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x12873BC", Offset = "0x12873BC", Length = "0x224")]
	[Token(Token = "0x60006A6")]
	private static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1286BFC", Offset = "0x1286BFC", Length = "0x184")]
	[Token(Token = "0x60006A2")]
	private static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1286D80", Offset = "0x1286D80", Length = "0x2B8")]
	[Token(Token = "0x60006A3")]
	private static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1287A08", Offset = "0x1287A08", Length = "0x184")]
	[Token(Token = "0x60006A9")]
	private static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1287D04", Offset = "0x1287D04", Length = "0x9C")]
	[Token(Token = "0x60006AC")]
	private static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1287B8C", Offset = "0x1287B8C", Length = "0xBC")]
	[Token(Token = "0x60006AA")]
	private static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1287C48", Offset = "0x1287C48", Length = "0xBC")]
	[Token(Token = "0x60006AB")]
	private static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x12878C4", Offset = "0x12878C4", Length = "0x144")]
	[Token(Token = "0x60006A8")]
	private static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1286A60", Offset = "0x1286A60", Length = "0x9C")]
	[Token(Token = "0x60006A1")]
	private static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles) { }

	[Address(RVA = "0x128725C", Offset = "0x128725C", Length = "0x160")]
	[Token(Token = "0x60006A5")]
	private static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1285DD0", Offset = "0x1285DD0", Length = "0xE8")]
	[Token(Token = "0x6000696")]
	private static Calendar GetJapaneseCalendarDefaultInstance() { }

	[Address(RVA = "0x12865C0", Offset = "0x12865C0", Length = "0x1F8")]
	[Token(Token = "0x600069B")]
	private static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	[Address(RVA = "0x1285EB8", Offset = "0x1285EB8", Length = "0xE8")]
	[Token(Token = "0x6000697")]
	internal static Calendar GetTaiwanCalendarDefaultInstance() { }

	[Address(RVA = "0x1287EAC", Offset = "0x1287EAC", Length = "0x5C")]
	[Token(Token = "0x60006AF")]
	private static bool GetTimeOfN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1287F08", Offset = "0x1287F08", Length = "0x70")]
	[Token(Token = "0x60006B0")]
	private static bool GetTimeOfNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x1287F78", Offset = "0x1287F78", Length = "0x84")]
	[Token(Token = "0x60006B1")]
	private static bool GetTimeOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	[Address(RVA = "0x12845FC", Offset = "0x12845FC", Length = "0xB0")]
	[Token(Token = "0x6000690")]
	private static bool GetTimeZoneName(ref __DTString str) { }

	[Address(RVA = "0x1286174", Offset = "0x1286174", Length = "0x290")]
	[Token(Token = "0x6000699")]
	private static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order) { }

	[Address(RVA = "0x1286404", Offset = "0x1286404", Length = "0x1BC")]
	[Token(Token = "0x600069A")]
	private static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	[Address(RVA = "0x1284AC4", Offset = "0x1284AC4", Length = "0x188")]
	[Token(Token = "0x6000694")]
	private static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result) { }

	[Address(RVA = "0x12846AC", Offset = "0x12846AC", Length = "0x14")]
	[Token(Token = "0x6000691")]
	internal static bool IsDigit(char ch) { }

	[Address(RVA = "0x1284C4C", Offset = "0x1284C4C", Length = "0xE08")]
	[Token(Token = "0x6000695")]
	private static bool Lex(DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	[Address(RVA = "0x128AC78", Offset = "0x128AC78", Length = "0x164")]
	[Token(Token = "0x60006CA")]
	private static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	[Address(RVA = "0x128A85C", Offset = "0x128A85C", Length = "0x1E4")]
	[Token(Token = "0x60006C8")]
	private static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	[Address(RVA = "0x128B278", Offset = "0x128B278", Length = "0x14C")]
	[Token(Token = "0x60006CE")]
	private static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref TM result) { }

	[Address(RVA = "0x128ADDC", Offset = "0x128ADDC", Length = "0x164")]
	[Token(Token = "0x60006CB")]
	private static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	[Address(RVA = "0x128AF40", Offset = "0x128AF40", Length = "0x19C")]
	[Token(Token = "0x60006CC")]
	private static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	[Address(RVA = "0x128A098", Offset = "0x128A098", Length = "0x110")]
	[Token(Token = "0x60006C2")]
	internal static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number) { }

	[Address(RVA = "0x128AA40", Offset = "0x128AA40", Length = "0x238")]
	[Token(Token = "0x60006C9")]
	private static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	[Address(RVA = "0x128B0DC", Offset = "0x128B0DC", Length = "0x19C")]
	[Token(Token = "0x60006CD")]
	private static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref TM result) { }

	[Address(RVA = "0x1284414", Offset = "0x1284414", Length = "0x1E8")]
	[Token(Token = "0x600068F")]
	private static bool MatchWord(ref __DTString str, string target) { }

	[Address(RVA = "0x127D014", Offset = "0x127D014", Length = "0x108")]
	[Token(Token = "0x60006B9")]
	internal static DateTime Parse(ReadOnlySpan<Char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out TimeSpan offset) { }

	[Address(RVA = "0x1278F70", Offset = "0x1278F70", Length = "0xF0")]
	[Token(Token = "0x60006B8")]
	internal static DateTime Parse(ReadOnlySpan<Char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	[Address(RVA = "0x128B8DC", Offset = "0x128B8DC", Length = "0x1174")]
	[Token(Token = "0x60006D4")]
	private static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	[Address(RVA = "0x128A1A8", Offset = "0x128A1A8", Length = "0x1A4")]
	[Token(Token = "0x60006C4")]
	internal static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result) { }

	[Address(RVA = "0x128A008", Offset = "0x128A008", Length = "0x90")]
	[Token(Token = "0x60006C3")]
	internal static bool ParseDigits(ref __DTString str, int digitLen, out int result) { }

	[Address(RVA = "0x127D334", Offset = "0x127D334", Length = "0x154")]
	[Token(Token = "0x6000689")]
	internal static DateTime ParseExact(ReadOnlySpan<Char> s, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out TimeSpan offset) { }

	[Address(RVA = "0x127941C", Offset = "0x127941C", Length = "0x108")]
	[Token(Token = "0x6000688")]
	internal static DateTime ParseExact(ReadOnlySpan<Char> s, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	[Address(RVA = "0x1279664", Offset = "0x1279664", Length = "0xF8")]
	[Token(Token = "0x600068D")]
	internal static DateTime ParseExactMultiple(ReadOnlySpan<Char> s, String[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	[Address(RVA = "0x12846C0", Offset = "0x12846C0", Length = "0xEC")]
	[Token(Token = "0x6000692")]
	private static bool ParseFraction(ref __DTString str, out double result) { }

	[Address(RVA = "0x128A34C", Offset = "0x128A34C", Length = "0x264")]
	[Token(Token = "0x60006C5")]
	private static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result) { }

	[Address(RVA = "0x1288F54", Offset = "0x1288F54", Length = "0x610")]
	[Token(Token = "0x60006C1")]
	private static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result) { }

	[Address(RVA = "0x128B7D4", Offset = "0x128B7D4", Length = "0x108")]
	[Token(Token = "0x60006D3")]
	private static bool ParseJapaneseEraStart(ref __DTString str, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x128A5B0", Offset = "0x128A5B0", Length = "0xB8")]
	[Token(Token = "0x60006C6")]
	private static bool ParseSign(ref __DTString str, ref bool result) { }

	[Address(RVA = "0x12847AC", Offset = "0x12847AC", Length = "0x318")]
	[Token(Token = "0x6000693")]
	private static bool ParseTimeZone(ref __DTString str, ref TimeSpan result) { }

	[Address(RVA = "0x128A668", Offset = "0x128A668", Length = "0x1F4")]
	[Token(Token = "0x60006C7")]
	private static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result) { }

	[Address(RVA = "0x1288334", Offset = "0x1288334", Length = "0xF8")]
	[Token(Token = "0x60006B5")]
	private static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok) { }

	[Address(RVA = "0x128842C", Offset = "0x128842C", Length = "0x3B4")]
	[Token(Token = "0x60006B6")]
	internal static bool ProcessHebrewTerminalState(DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1285A54", Offset = "0x1285A54", Length = "0x37C")]
	[Token(Token = "0x60006B7")]
	internal static bool ProcessTerminalState(DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1286968", Offset = "0x1286968", Length = "0x7C")]
	[Token(Token = "0x600069F")]
	private static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year) { }

	[Address(RVA = "0x12868EC", Offset = "0x12868EC", Length = "0x7C")]
	[Token(Token = "0x600069E")]
	private static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year) { }

	[Address(RVA = "0x12869E4", Offset = "0x12869E4", Length = "0x7C")]
	[Token(Token = "0x60006A0")]
	private static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month) { }

	[Address(RVA = "0x128687C", Offset = "0x128687C", Length = "0x70")]
	[Token(Token = "0x600069D")]
	private static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day) { }

	[Address(RVA = "0x12867B8", Offset = "0x12867B8", Length = "0xC4")]
	[Token(Token = "0x600069C")]
	private static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear) { }

	[Address(RVA = "0x12887E0", Offset = "0x12887E0", Length = "0x774")]
	[Token(Token = "0x60006BC")]
	internal static bool TryParse(ReadOnlySpan<Char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result) { }

	[Address(RVA = "0x127DF98", Offset = "0x127DF98", Length = "0x164")]
	[Token(Token = "0x60006BB")]
	internal static bool TryParse(ReadOnlySpan<Char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result, out TimeSpan offset) { }

	[Address(RVA = "0x1279EF8", Offset = "0x1279EF8", Length = "0x110")]
	[Token(Token = "0x60006BA")]
	internal static bool TryParse(ReadOnlySpan<Char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result) { }

	[Address(RVA = "0x12836CC", Offset = "0x12836CC", Length = "0x104")]
	[Token(Token = "0x600068C")]
	internal static bool TryParseExact(ReadOnlySpan<Char> s, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	[Address(RVA = "0x127E2EC", Offset = "0x127E2EC", Length = "0x17C")]
	[Token(Token = "0x600068B")]
	internal static bool TryParseExact(ReadOnlySpan<Char> s, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset) { }

	[Address(RVA = "0x127A198", Offset = "0x127A198", Length = "0x128")]
	[Token(Token = "0x600068A")]
	internal static bool TryParseExact(ReadOnlySpan<Char> s, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result) { }

	[Address(RVA = "0x12841A8", Offset = "0x12841A8", Length = "0x26C")]
	[Token(Token = "0x600068E")]
	internal static bool TryParseExactMultiple(ReadOnlySpan<Char> s, String[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	[Address(RVA = "0x128CA50", Offset = "0x128CA50", Length = "0xF0")]
	[Token(Token = "0x60006D5")]
	internal static bool TryParseQuoteString(ReadOnlySpan<Char> format, int pos, StringBuilder result, out int returnValue) { }

	[Address(RVA = "0x1285FA0", Offset = "0x1285FA0", Length = "0x1D4")]
	[Token(Token = "0x6000698")]
	private static bool VerifyValidPunctuation(ref __DTString str) { }

}

