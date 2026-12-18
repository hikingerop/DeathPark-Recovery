namespace System.Globalization;

[Token(Token = "0x2000546")]
internal class CultureData
{
	[Token(Token = "0x2000547")]
	public struct NumberFormatEntryManaged
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001636")]
		internal int currency_decimal_digits; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001637")]
		internal int currency_decimal_separator; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001638")]
		internal int currency_group_separator; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001639")]
		internal int currency_group_sizes0; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400163A")]
		internal int currency_group_sizes1; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400163B")]
		internal int currency_negative_pattern; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400163C")]
		internal int currency_positive_pattern; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400163D")]
		internal int currency_symbol; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400163E")]
		internal int nan_symbol; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400163F")]
		internal int negative_infinity_symbol; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001640")]
		internal int negative_sign; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001641")]
		internal int number_decimal_digits; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001642")]
		internal int number_decimal_separator; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001643")]
		internal int number_group_separator; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001644")]
		internal int number_group_sizes0; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001645")]
		internal int number_group_sizes1; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001646")]
		internal int number_negative_pattern; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001647")]
		internal int per_mille_symbol; //Field offset: 0x44
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001648")]
		internal int percent_negative_pattern; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001649")]
		internal int percent_positive_pattern; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400164A")]
		internal int percent_symbol; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400164B")]
		internal int positive_infinity_symbol; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400164C")]
		internal int positive_sign; //Field offset: 0x58

	}

	[Token(Token = "0x4001635")]
	private static CultureData s_Invariant; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001621")]
	private string sAM1159; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001622")]
	private string sPM2359; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001623")]
	private string sTimeSeparator; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001624")]
	private String[] saLongTimes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001625")]
	private String[] saShortTimes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001626")]
	private int iFirstDayOfWeek; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4001627")]
	private int iFirstWeekOfYear; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001628")]
	private Int32[] waCalendars; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001629")]
	private CalendarData[] calendars; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400162A")]
	private string sISO639Language; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400162B")]
	private readonly string sRealName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400162C")]
	private bool bUseOverrides; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400162D")]
	private int calendarId; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400162E")]
	private int numberIndex; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400162F")]
	private int iDefaultAnsiCodePage; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001630")]
	private int iDefaultOemCodePage; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4001631")]
	private int iDefaultMacCodePage; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001632")]
	private int iDefaultEbcdicCodePage; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4001633")]
	private bool isRightToLeft; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001634")]
	private string sListSeparator; //Field offset: 0x80

	[Token(Token = "0x170005CE")]
	internal Int32[] CalendarIds
	{
		[Address(RVA = "0x123481C", Offset = "0x123481C", Length = "0x1BC")]
		[Token(Token = "0x600276C")]
		internal get { } //Length: 444
	}

	[Token(Token = "0x170005D0")]
	internal string CultureName
	{
		[Address(RVA = "0x1234AB4", Offset = "0x1234AB4", Length = "0x8")]
		[Token(Token = "0x600276F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005C9")]
	internal int IFIRSTDAYOFWEEK
	{
		[Address(RVA = "0x12347F4", Offset = "0x12347F4", Length = "0x8")]
		[Token(Token = "0x6002767")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005CA")]
	internal int IFIRSTWEEKOFYEAR
	{
		[Address(RVA = "0x12347FC", Offset = "0x12347FC", Length = "0x8")]
		[Token(Token = "0x6002768")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005C5")]
	public static CultureData Invariant
	{
		[Address(RVA = "0x1234194", Offset = "0x1234194", Length = "0x30C")]
		[Token(Token = "0x600275F")]
		 get { } //Length: 780
	}

	[Token(Token = "0x170005CF")]
	internal bool IsInvariantCulture
	{
		[Address(RVA = "0x1234AA8", Offset = "0x1234AA8", Length = "0xC")]
		[Token(Token = "0x600276E")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170005C6")]
	internal String[] LongTimes
	{
		[Address(RVA = "0x12347BC", Offset = "0x12347BC", Length = "0x18")]
		[Token(Token = "0x6002764")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170005CB")]
	internal string SAM1159
	{
		[Address(RVA = "0x1234804", Offset = "0x1234804", Length = "0x8")]
		[Token(Token = "0x6002769")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005D1")]
	internal string SCOMPAREINFO
	{
		[Address(RVA = "0x1234ABC", Offset = "0x1234ABC", Length = "0x40")]
		[Token(Token = "0x6002770")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x170005C7")]
	internal String[] ShortTimes
	{
		[Address(RVA = "0x12347D4", Offset = "0x12347D4", Length = "0x18")]
		[Token(Token = "0x6002765")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170005C8")]
	internal string SISO639LANGNAME
	{
		[Address(RVA = "0x12347EC", Offset = "0x12347EC", Length = "0x8")]
		[Token(Token = "0x6002766")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005CC")]
	internal string SPM2359
	{
		[Address(RVA = "0x123480C", Offset = "0x123480C", Length = "0x8")]
		[Token(Token = "0x600276A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005D2")]
	internal string STEXTINFO
	{
		[Address(RVA = "0x1234AFC", Offset = "0x1234AFC", Length = "0x8")]
		[Token(Token = "0x6002771")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005CD")]
	internal string TimeSeparator
	{
		[Address(RVA = "0x1234814", Offset = "0x1234814", Length = "0x8")]
		[Token(Token = "0x600276B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005D3")]
	internal bool UseUserOverride
	{
		[Address(RVA = "0x1234B04", Offset = "0x1234B04", Length = "0x8")]
		[Token(Token = "0x6002772")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x123416C", Offset = "0x123416C", Length = "0x28")]
	[Token(Token = "0x600275E")]
	private CultureData(string name) { }

	[Address(RVA = "0x1234B28", Offset = "0x1234B28", Length = "0x1C")]
	[Token(Token = "0x6002774")]
	internal String[] AbbrevEraNames(int calendarId) { }

	[Address(RVA = "0x1234BD0", Offset = "0x1234BD0", Length = "0x1C")]
	[Token(Token = "0x600277A")]
	internal String[] AbbreviatedDayNames(int calendarId) { }

	[Address(RVA = "0x1234B44", Offset = "0x1234B44", Length = "0x1C")]
	[Token(Token = "0x6002775")]
	internal String[] AbbreviatedEnglishEraNames(int calendarId) { }

	[Address(RVA = "0x1234C40", Offset = "0x1234C40", Length = "0x1C")]
	[Token(Token = "0x600277E")]
	internal String[] AbbreviatedGenitiveMonthNames(int calendarId) { }

	[Address(RVA = "0x1234C24", Offset = "0x1234C24", Length = "0x1C")]
	[Token(Token = "0x600277D")]
	internal String[] AbbreviatedMonthNames(int calendarId) { }

	[Address(RVA = "0x123515C", Offset = "0x123515C", Length = "0xB4")]
	[Token(Token = "0x600278A")]
	private Int32[] create_group_sizes_array(int gs0, int gs1) { }

	[Address(RVA = "0x1234C94", Offset = "0x1234C94", Length = "0xAC")]
	[Token(Token = "0x6002781")]
	internal string DateSeparator(int calendarId) { }

	[Address(RVA = "0x1234BB4", Offset = "0x1234BB4", Length = "0x1C")]
	[Token(Token = "0x6002779")]
	internal String[] DayNames(int calendarId) { }

	[Address(RVA = "0x1234B0C", Offset = "0x1234B0C", Length = "0x1C")]
	[Token(Token = "0x6002773")]
	internal String[] EraNames(int calendarId) { }

	[Address(RVA = "0x12346A0", Offset = "0x12346A0", Length = "0x4")]
	[Token(Token = "0x6002762")]
	private void fill_culture_data(int datetimeIndex) { }

	[Address(RVA = "0x12353AC", Offset = "0x12353AC", Length = "0x4")]
	[Token(Token = "0x600278C")]
	private static Byte* fill_number_data(int index, ref NumberFormatEntryManaged nfe) { }

	[Address(RVA = "0x1234C08", Offset = "0x1234C08", Length = "0x1C")]
	[Token(Token = "0x600277C")]
	internal String[] GenitiveMonthNames(int calendarId) { }

	[Address(RVA = "0x123481C", Offset = "0x123481C", Length = "0x1BC")]
	[Token(Token = "0x600276C")]
	internal Int32[] get_CalendarIds() { }

	[Address(RVA = "0x1234AB4", Offset = "0x1234AB4", Length = "0x8")]
	[Token(Token = "0x600276F")]
	internal string get_CultureName() { }

	[Address(RVA = "0x12347F4", Offset = "0x12347F4", Length = "0x8")]
	[Token(Token = "0x6002767")]
	internal int get_IFIRSTDAYOFWEEK() { }

	[Address(RVA = "0x12347FC", Offset = "0x12347FC", Length = "0x8")]
	[Token(Token = "0x6002768")]
	internal int get_IFIRSTWEEKOFYEAR() { }

	[Address(RVA = "0x1234194", Offset = "0x1234194", Length = "0x30C")]
	[Token(Token = "0x600275F")]
	public static CultureData get_Invariant() { }

	[Address(RVA = "0x1234AA8", Offset = "0x1234AA8", Length = "0xC")]
	[Token(Token = "0x600276E")]
	internal bool get_IsInvariantCulture() { }

	[Address(RVA = "0x12347BC", Offset = "0x12347BC", Length = "0x18")]
	[Token(Token = "0x6002764")]
	internal String[] get_LongTimes() { }

	[Address(RVA = "0x1234804", Offset = "0x1234804", Length = "0x8")]
	[Token(Token = "0x6002769")]
	internal string get_SAM1159() { }

	[Address(RVA = "0x1234ABC", Offset = "0x1234ABC", Length = "0x40")]
	[Token(Token = "0x6002770")]
	internal string get_SCOMPAREINFO() { }

	[Address(RVA = "0x12347D4", Offset = "0x12347D4", Length = "0x18")]
	[Token(Token = "0x6002765")]
	internal String[] get_ShortTimes() { }

	[Address(RVA = "0x12347EC", Offset = "0x12347EC", Length = "0x8")]
	[Token(Token = "0x6002766")]
	internal string get_SISO639LANGNAME() { }

	[Address(RVA = "0x123480C", Offset = "0x123480C", Length = "0x8")]
	[Token(Token = "0x600276A")]
	internal string get_SPM2359() { }

	[Address(RVA = "0x1234AFC", Offset = "0x1234AFC", Length = "0x8")]
	[Token(Token = "0x6002771")]
	internal string get_STEXTINFO() { }

	[Address(RVA = "0x1234814", Offset = "0x1234814", Length = "0x8")]
	[Token(Token = "0x600276B")]
	internal string get_TimeSeparator() { }

	[Address(RVA = "0x1234B04", Offset = "0x1234B04", Length = "0x8")]
	[Token(Token = "0x6002772")]
	internal bool get_UseUserOverride() { }

	[Address(RVA = "0x12346A4", Offset = "0x12346A4", Length = "0x118")]
	[Token(Token = "0x6002763")]
	public CalendarData GetCalendar(int calendarId) { }

	[Address(RVA = "0x12349D8", Offset = "0x12349D8", Length = "0xD0")]
	[Token(Token = "0x600276D")]
	internal CalendarId[] GetCalendarIds() { }

	[Address(RVA = "0x1234590", Offset = "0x1234590", Length = "0x110")]
	[Token(Token = "0x6002761")]
	public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator) { }

	[Address(RVA = "0x12344A0", Offset = "0x12344A0", Length = "0xE8")]
	[Token(Token = "0x6002760")]
	public static CultureData GetCultureData(string cultureName, bool useUserOverride) { }

	[Address(RVA = "0x1234D40", Offset = "0x1234D40", Length = "0x48")]
	[Token(Token = "0x6002782")]
	private static string GetDateSeparator(string format) { }

	[Address(RVA = "0x1235210", Offset = "0x1235210", Length = "0x19C")]
	[Token(Token = "0x600278B")]
	internal void GetNFIValues(NumberFormatInfo nfi) { }

	[Address(RVA = "0x1234D88", Offset = "0x1234D88", Length = "0xE0")]
	[Token(Token = "0x6002783")]
	private static string GetSeparator(string format, string timeParts) { }

	[Address(RVA = "0x1235118", Offset = "0x1235118", Length = "0x44")]
	[Token(Token = "0x6002789")]
	private static string idx2string(Byte* data, int idx) { }

	[Address(RVA = "0x1234E68", Offset = "0x1234E68", Length = "0xEC")]
	[Token(Token = "0x6002784")]
	private static int IndexOfTimePart(string format, int startIndex, string timeParts) { }

	[Address(RVA = "0x1234C5C", Offset = "0x1234C5C", Length = "0x1C")]
	[Token(Token = "0x600277F")]
	internal String[] LeapYearMonthNames(int calendarId) { }

	[Address(RVA = "0x1234B7C", Offset = "0x1234B7C", Length = "0x1C")]
	[Token(Token = "0x6002777")]
	internal String[] LongDates(int calendarId) { }

	[Address(RVA = "0x1234C78", Offset = "0x1234C78", Length = "0x1C")]
	[Token(Token = "0x6002780")]
	internal string MonthDay(int calendarId) { }

	[Address(RVA = "0x1234BEC", Offset = "0x1234BEC", Length = "0x1C")]
	[Token(Token = "0x600277B")]
	internal String[] MonthNames(int calendarId) { }

	[Address(RVA = "0x12350FC", Offset = "0x12350FC", Length = "0x4")]
	[Token(Token = "0x6002787")]
	internal static string ReescapeWin32String(string str) { }

	[Address(RVA = "0x12350F8", Offset = "0x12350F8", Length = "0x4")]
	[Token(Token = "0x6002786")]
	internal static String[] ReescapeWin32Strings(String[] array) { }

	[Address(RVA = "0x1234B60", Offset = "0x1234B60", Length = "0x1C")]
	[Token(Token = "0x6002776")]
	internal String[] ShortDates(int calendarId) { }

	[Address(RVA = "0x1235100", Offset = "0x1235100", Length = "0x18")]
	[Token(Token = "0x6002788")]
	private static int strlen(Byte* s) { }

	[Address(RVA = "0x1234F54", Offset = "0x1234F54", Length = "0x1A4")]
	[Token(Token = "0x6002785")]
	private static string UnescapeNlsString(string str, int start, int end) { }

	[Address(RVA = "0x1234B98", Offset = "0x1234B98", Length = "0x1C")]
	[Token(Token = "0x6002778")]
	internal String[] YearMonths(int calendarId) { }

}

