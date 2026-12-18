namespace System.Globalization;

[Token(Token = "0x2000516")]
public sealed class DateTimeFormatInfo : IFormatProvider, ICloneable
{
	[Token(Token = "0x2000517")]
	public class TokenHashValue
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014C8")]
		internal string tokenString; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40014C9")]
		internal TokenType tokenType; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40014CA")]
		internal int tokenValue; //Field offset: 0x1C

		[Address(RVA = "0x1202D10", Offset = "0x1202D10", Length = "0x3C")]
		[Token(Token = "0x60025C6")]
		internal TokenHashValue(string tokenString, TokenType tokenType, int tokenValue) { }

	}

	[Token(Token = "0x4001476")]
	private static DateTimeFormatInfo s_invariantInfo; //Field offset: 0x0
	[Token(Token = "0x40014B5")]
	internal const string KoreanYearSuff = "년"; //Field offset: 0x0
	[Token(Token = "0x40014B4")]
	internal const string CJKDaySuff = "日"; //Field offset: 0x0
	[Token(Token = "0x40014B3")]
	internal const string CJKMonthSuff = "月"; //Field offset: 0x0
	[Token(Token = "0x40014B2")]
	internal const string CJKYearSuff = "年"; //Field offset: 0x0
	[Token(Token = "0x40014B1")]
	internal const string IgnorableComma = ","; //Field offset: 0x0
	[Token(Token = "0x40014B0")]
	internal const string IgnorablePeriod = "."; //Field offset: 0x0
	[Token(Token = "0x40014B6")]
	internal const string KoreanMonthSuff = "월"; //Field offset: 0x0
	[Token(Token = "0x40014AF")]
	private const string invariantTimeSeparator = ":"; //Field offset: 0x0
	[Token(Token = "0x40014AD")]
	private const string dateSeparatorOrTimeZoneOffset = "-"; //Field offset: 0x0
	[Token(Token = "0x40014AC")]
	private const int SECOND_PRIME = 197; //Field offset: 0x0
	[Token(Token = "0x40014AB")]
	private const int TOKEN_HASH_SIZE = 199; //Field offset: 0x0
	[Token(Token = "0x40014A9")]
	internal const DateTimeStyles InvalidDateTimeStyles = -256; //Field offset: 0x0
	[Token(Token = "0x40014A6")]
	internal const string RoundtripDateTimeUnfixed = "yyyy'-'MM'-'ddTHH':'mm':'ss zzz"; //Field offset: 0x0
	[Token(Token = "0x40014A5")]
	internal const string RoundtripFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.fffffffK"; //Field offset: 0x0
	[Token(Token = "0x40014AE")]
	private const string invariantDateSeparator = "/"; //Field offset: 0x0
	[Token(Token = "0x40014A1")]
	private const int DEFAULT_ALL_DATETIMES_SIZE = 132; //Field offset: 0x0
	[Token(Token = "0x40014B7")]
	internal const string KoreanDaySuff = "일"; //Field offset: 0x0
	[Token(Token = "0x4001486")]
	private const string universalSortableDateTimePattern = "yyyy'-'MM'-'dd HH':'mm':'ss'Z'"; //Field offset: 0x0
	[Token(Token = "0x40014C5")]
	internal const string EnglishLangName = "en"; //Field offset: 0x0
	[Token(Token = "0x40014C4")]
	internal const string JapaneseLangName = "ja"; //Field offset: 0x0
	[Token(Token = "0x40014C3")]
	internal const string KoreanLangName = "ko"; //Field offset: 0x0
	[Token(Token = "0x40014C2")]
	internal const string ZuluName = "Z"; //Field offset: 0x0
	[Token(Token = "0x40014C1")]
	internal const string GMTName = "GMT"; //Field offset: 0x0
	[Token(Token = "0x40014C0")]
	internal const string LocalTimeMark = "T"; //Field offset: 0x0
	[Token(Token = "0x40014B8")]
	internal const string KoreanHourSuff = "시"; //Field offset: 0x0
	[Token(Token = "0x40014BF")]
	internal const string JapaneseEraStart = "元"; //Field offset: 0x0
	[Token(Token = "0x40014BD")]
	internal const string CJKMinuteSuff = "分"; //Field offset: 0x0
	[Token(Token = "0x40014BC")]
	internal const string ChineseHourSuff = "时"; //Field offset: 0x0
	[Token(Token = "0x40014BB")]
	internal const string CJKHourSuff = "時"; //Field offset: 0x0
	[Token(Token = "0x40014BA")]
	internal const string KoreanSecondSuff = "초"; //Field offset: 0x0
	[Token(Token = "0x40014B9")]
	internal const string KoreanMinuteSuff = "분"; //Field offset: 0x0
	[Token(Token = "0x4001484")]
	private const string rfc1123Pattern = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'"; //Field offset: 0x0
	[Token(Token = "0x4001485")]
	private const string sortableDateTimePattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss"; //Field offset: 0x0
	[Token(Token = "0x40014BE")]
	internal const string CJKSecondSuff = "秒"; //Field offset: 0x0
	[Token(Token = "0x40014A4")]
	private static readonly Char[] s_monthSpaces; //Field offset: 0x8
	[Token(Token = "0x40014C6")]
	private static DateTimeFormatInfo s_jajpDTFI; //Field offset: 0x10
	[Token(Token = "0x40014C7")]
	private static DateTimeFormatInfo s_zhtwDTFI; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001477")]
	private CultureData _cultureData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001478")]
	private string _name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001479")]
	private string _langName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400147A")]
	private CompareInfo _compareInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400147B")]
	private CultureInfo _cultureInfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400147C")]
	private string amDesignator; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400147D")]
	private string pmDesignator; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400147E")]
	private string dateSeparator; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400147F")]
	private string generalShortTimePattern; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001480")]
	private string generalLongTimePattern; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001481")]
	private string timeSeparator; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001482")]
	private string monthDayPattern; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001483")]
	private string dateTimeOffsetPattern; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001487")]
	private Calendar calendar; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001488")]
	private int firstDayOfWeek; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4001489")]
	private int calendarWeekRule; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400148A")]
	private string fullDateTimePattern; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400148B")]
	private String[] abbreviatedDayNames; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400148C")]
	private String[] m_superShortDayNames; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400148D")]
	private String[] dayNames; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400148E")]
	private String[] abbreviatedMonthNames; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400148F")]
	private String[] monthNames; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4001490")]
	private String[] genitiveMonthNames; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4001491")]
	private String[] m_genitiveAbbreviatedMonthNames; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4001492")]
	private String[] leapYearMonthNames; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4001493")]
	private string longDatePattern; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4001494")]
	private string shortDatePattern; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4001495")]
	private string yearMonthPattern; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4001496")]
	private string longTimePattern; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4001497")]
	private string shortTimePattern; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4001498")]
	private String[] allYearMonthPatterns; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4001499")]
	private String[] allShortDatePatterns; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400149A")]
	private String[] allLongDatePatterns; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400149B")]
	private String[] allShortTimePatterns; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x400149C")]
	private String[] allLongTimePatterns; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x400149D")]
	private String[] m_eraNames; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400149E")]
	private String[] m_abbrevEraNames; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400149F")]
	private String[] m_abbrevEnglishEraNames; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x40014A0")]
	private CalendarId[] optionalCalendars; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x40014A2")]
	internal bool _isReadOnly; //Field offset: 0x140
	[FieldOffset(Offset = "0x144")]
	[Token(Token = "0x40014A3")]
	private DateTimeFormatFlags formatFlags; //Field offset: 0x144
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x40014A7")]
	private string _fullTimeSpanPositivePattern; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x40014A8")]
	private string _fullTimeSpanNegativePattern; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x40014AA")]
	private TokenHashValue[] _dtfiTokenHash; //Field offset: 0x158

	[Token(Token = "0x17000552")]
	public String[] AbbreviatedDayNames
	{
		[Address(RVA = "0x11FEDD4", Offset = "0x11FEDD4", Length = "0x84")]
		[Token(Token = "0x6002592")]
		 get { } //Length: 132
	}

	[Token(Token = "0x17000541")]
	internal String[] AbbreviatedEnglishEraNames
	{
		[Address(RVA = "0x11FE650", Offset = "0x11FE650", Length = "0x54")]
		[Token(Token = "0x6002581")]
		internal get { } //Length: 84
	}

	[Token(Token = "0x17000540")]
	internal String[] AbbreviatedEraNames
	{
		[Address(RVA = "0x11FE514", Offset = "0x11FE514", Length = "0x54")]
		[Token(Token = "0x600257F")]
		internal get { } //Length: 84
	}

	[Token(Token = "0x17000554")]
	public String[] AbbreviatedMonthNames
	{
		[Address(RVA = "0x11FEEDC", Offset = "0x11FEEDC", Length = "0x84")]
		[Token(Token = "0x6002594")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700055B")]
	private String[] AllLongDatePatterns
	{
		[Address(RVA = "0x11FF914", Offset = "0x11FF914", Length = "0x74")]
		[Token(Token = "0x60025A5")]
		private get { } //Length: 116
	}

	[Token(Token = "0x1700055C")]
	private String[] AllLongTimePatterns
	{
		[Address(RVA = "0x11FF9FC", Offset = "0x11FF9FC", Length = "0x74")]
		[Token(Token = "0x60025A6")]
		private get { } //Length: 116
	}

	[Token(Token = "0x17000559")]
	private String[] AllShortDatePatterns
	{
		[Address(RVA = "0x11FF8A0", Offset = "0x11FF8A0", Length = "0x74")]
		[Token(Token = "0x60025A3")]
		private get { } //Length: 116
	}

	[Token(Token = "0x1700055A")]
	private String[] AllShortTimePatterns
	{
		[Address(RVA = "0x11FF988", Offset = "0x11FF988", Length = "0x74")]
		[Token(Token = "0x60025A4")]
		private get { } //Length: 116
	}

	[Token(Token = "0x17000558")]
	private String[] AllYearMonthPatterns
	{
		[Address(RVA = "0x11FFA70", Offset = "0x11FFA70", Length = "0x74")]
		[Token(Token = "0x60025A2")]
		private get { } //Length: 116
	}

	[Token(Token = "0x1700053C")]
	public string AMDesignator
	{
		[Address(RVA = "0x11FE2D4", Offset = "0x11FE2D4", Length = "0x28")]
		[Token(Token = "0x6002579")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700053D")]
	public Calendar Calendar
	{
		[Address(RVA = "0x11FE2FC", Offset = "0x11FE2FC", Length = "0x8")]
		[Token(Token = "0x600257A")]
		 get { } //Length: 8
		[Address(RVA = "0x11FDB3C", Offset = "0x11FDB3C", Length = "0x29C")]
		[Token(Token = "0x600257B")]
		 set { } //Length: 668
	}

	[Token(Token = "0x17000566")]
	internal CompareInfo CompareInfo
	{
		[Address(RVA = "0x1200130", Offset = "0x1200130", Length = "0x80")]
		[Token(Token = "0x60025B0")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x17000538")]
	private CultureInfo Culture
	{
		[Address(RVA = "0x11FD6D8", Offset = "0x11FD6D8", Length = "0x84")]
		[Token(Token = "0x6002567")]
		private get { } //Length: 132
	}

	[Token(Token = "0x17000537")]
	private string CultureName
	{
		[Address(RVA = "0x11FD6B0", Offset = "0x11FD6B0", Length = "0x28")]
		[Token(Token = "0x6002566")]
		private get { } //Length: 40
	}

	[Token(Token = "0x1700053B")]
	public static DateTimeFormatInfo CurrentInfo
	{
		[Address(RVA = "0x11FDEA8", Offset = "0x11FDEA8", Length = "0x100")]
		[Token(Token = "0x6002575")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000542")]
	public string DateSeparator
	{
		[Address(RVA = "0x11FE6A4", Offset = "0x11FE6A4", Length = "0x54")]
		[Token(Token = "0x6002582")]
		 get { } //Length: 84
	}

	[Token(Token = "0x1700054E")]
	internal string DateTimeOffsetPattern
	{
		[Address(RVA = "0x11FEB48", Offset = "0x11FEB48", Length = "0x194")]
		[Token(Token = "0x600258E")]
		internal get { } //Length: 404
	}

	[Token(Token = "0x17000553")]
	public String[] DayNames
	{
		[Address(RVA = "0x11FEE58", Offset = "0x11FEE58", Length = "0x84")]
		[Token(Token = "0x6002593")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700053F")]
	internal String[] EraNames
	{
		[Address(RVA = "0x11FE3E8", Offset = "0x11FE3E8", Length = "0x54")]
		[Token(Token = "0x600257D")]
		internal get { } //Length: 84
	}

	[Token(Token = "0x17000567")]
	internal DateTimeFormatFlags FormatFlags
	{
		[Address(RVA = "0x11FF00C", Offset = "0x11FF00C", Length = "0x18")]
		[Token(Token = "0x60025B2")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000543")]
	public string FullDateTimePattern
	{
		[Address(RVA = "0x11FE6F8", Offset = "0x11FE6F8", Length = "0x74")]
		[Token(Token = "0x6002583")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000565")]
	internal string FullTimeSpanNegativePattern
	{
		[Address(RVA = "0x12000C8", Offset = "0x12000C8", Length = "0x68")]
		[Token(Token = "0x60025AF")]
		internal get { } //Length: 104
	}

	[Token(Token = "0x17000564")]
	internal string FullTimeSpanPositivePattern
	{
		[Address(RVA = "0x11FFFFC", Offset = "0x11FFFFC", Length = "0xCC")]
		[Token(Token = "0x60025AE")]
		internal get { } //Length: 204
	}

	[Token(Token = "0x1700054D")]
	internal string GeneralLongTimePattern
	{
		[Address(RVA = "0x11FEAD4", Offset = "0x11FEAD4", Length = "0x74")]
		[Token(Token = "0x600258D")]
		internal get { } //Length: 116
	}

	[Token(Token = "0x1700054C")]
	internal string GeneralShortTimePattern
	{
		[Address(RVA = "0x11FEA60", Offset = "0x11FEA60", Length = "0x74")]
		[Token(Token = "0x600258C")]
		internal get { } //Length: 116
	}

	[Token(Token = "0x17000568")]
	internal bool HasForceTwoDigitYears
	{
		[Address(RVA = "0x12004E4", Offset = "0x12004E4", Length = "0x34")]
		[Token(Token = "0x60025B4")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x17000557")]
	internal bool HasSpacesInDayNames
	{
		[Address(RVA = "0x11FF024", Offset = "0x11FF024", Length = "0x28")]
		[Token(Token = "0x6002597")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000556")]
	internal bool HasSpacesInMonthNames
	{
		[Address(RVA = "0x11FEFE4", Offset = "0x11FEFE4", Length = "0x28")]
		[Token(Token = "0x6002596")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000569")]
	internal bool HasYearMonthAdjustment
	{
		[Address(RVA = "0x1200518", Offset = "0x1200518", Length = "0x28")]
		[Token(Token = "0x60025B5")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700053A")]
	public static DateTimeFormatInfo InvariantInfo
	{
		[Address(RVA = "0x11FDDD8", Offset = "0x11FDDD8", Length = "0xD0")]
		[Token(Token = "0x6002574")]
		 get { } //Length: 208
	}

	[Token(Token = "0x17000562")]
	public bool IsReadOnly
	{
		[Address(RVA = "0x11FE304", Offset = "0x11FE304", Length = "0xA4")]
		[Token(Token = "0x60025AC")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000539")]
	private string LanguageName
	{
		[Address(RVA = "0x11FD75C", Offset = "0x11FD75C", Length = "0x28")]
		[Token(Token = "0x6002568")]
		private get { } //Length: 40
	}

	[Token(Token = "0x17000544")]
	public string LongDatePattern
	{
		[Address(RVA = "0x11FE76C", Offset = "0x11FE76C", Length = "0x3C")]
		[Token(Token = "0x6002584")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000545")]
	public string LongTimePattern
	{
		[Address(RVA = "0x11FE7A8", Offset = "0x11FE7A8", Length = "0x3C")]
		[Token(Token = "0x6002585")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000546")]
	public string MonthDayPattern
	{
		[Address(RVA = "0x11FE868", Offset = "0x11FE868", Length = "0x54")]
		[Token(Token = "0x6002586")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000563")]
	public String[] MonthGenitiveNames
	{
		[Address(RVA = "0x11FFF7C", Offset = "0x11FFF7C", Length = "0x80")]
		[Token(Token = "0x60025AD")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000555")]
	public String[] MonthNames
	{
		[Address(RVA = "0x11FEF60", Offset = "0x11FEF60", Length = "0x84")]
		[Token(Token = "0x6002595")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700053E")]
	private CalendarId[] OptionalCalendars
	{
		[Address(RVA = "0x11FE3A8", Offset = "0x11FE3A8", Length = "0x30")]
		[Token(Token = "0x600257C")]
		private get { } //Length: 48
	}

	[Token(Token = "0x17000547")]
	public string PMDesignator
	{
		[Address(RVA = "0x11FE8BC", Offset = "0x11FE8BC", Length = "0x28")]
		[Token(Token = "0x6002587")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000548")]
	public string RFC1123Pattern
	{
		[Address(RVA = "0x11FE8E4", Offset = "0x11FE8E4", Length = "0x40")]
		[Token(Token = "0x6002588")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000549")]
	public string ShortDatePattern
	{
		[Address(RVA = "0x11FE924", Offset = "0x11FE924", Length = "0x3C")]
		[Token(Token = "0x6002589")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700054A")]
	public string ShortTimePattern
	{
		[Address(RVA = "0x11FE9B4", Offset = "0x11FE9B4", Length = "0x3C")]
		[Token(Token = "0x600258A")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700054B")]
	public string SortableDateTimePattern
	{
		[Address(RVA = "0x11FEA20", Offset = "0x11FEA20", Length = "0x40")]
		[Token(Token = "0x600258B")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700054F")]
	public string TimeSeparator
	{
		[Address(RVA = "0x11FECDC", Offset = "0x11FECDC", Length = "0x28")]
		[Token(Token = "0x600258F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700055F")]
	private String[] UnclonedLongDatePatterns
	{
		[Address(RVA = "0x11FE7E4", Offset = "0x11FE7E4", Length = "0x54")]
		[Token(Token = "0x60025A9")]
		private get { } //Length: 84
	}

	[Token(Token = "0x17000561")]
	private String[] UnclonedLongTimePatterns
	{
		[Address(RVA = "0x11FE838", Offset = "0x11FE838", Length = "0x30")]
		[Token(Token = "0x60025AB")]
		private get { } //Length: 48
	}

	[Token(Token = "0x1700055E")]
	private String[] UnclonedShortDatePatterns
	{
		[Address(RVA = "0x11FE960", Offset = "0x11FE960", Length = "0x54")]
		[Token(Token = "0x60025A8")]
		private get { } //Length: 84
	}

	[Token(Token = "0x17000560")]
	private String[] UnclonedShortTimePatterns
	{
		[Address(RVA = "0x11FE9F0", Offset = "0x11FE9F0", Length = "0x30")]
		[Token(Token = "0x60025AA")]
		private get { } //Length: 48
	}

	[Token(Token = "0x1700055D")]
	private String[] UnclonedYearMonthPatterns
	{
		[Address(RVA = "0x11FED80", Offset = "0x11FED80", Length = "0x54")]
		[Token(Token = "0x60025A7")]
		private get { } //Length: 84
	}

	[Token(Token = "0x17000550")]
	public string UniversalSortableDateTimePattern
	{
		[Address(RVA = "0x11FED04", Offset = "0x11FED04", Length = "0x40")]
		[Token(Token = "0x6002590")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000551")]
	public string YearMonthPattern
	{
		[Address(RVA = "0x11FED44", Offset = "0x11FED44", Length = "0x3C")]
		[Token(Token = "0x6002591")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1202E40", Offset = "0x1202E40", Length = "0x94")]
	[Token(Token = "0x60025C5")]
	private static DateTimeFormatInfo() { }

	[Address(RVA = "0x11FD904", Offset = "0x11FD904", Length = "0xD8")]
	[Token(Token = "0x6002571")]
	public DateTimeFormatInfo() { }

	[Address(RVA = "0x11FDAF8", Offset = "0x11FDAF8", Length = "0x44")]
	[Token(Token = "0x6002572")]
	internal DateTimeFormatInfo(CultureData cultureData, Calendar cal) { }

	[Address(RVA = "0x1201E40", Offset = "0x1201E40", Length = "0xAC")]
	[Token(Token = "0x60025BD")]
	private void AddMonthNames(TokenHashValue[] temp, string monthPostfix) { }

	[Address(RVA = "0x11FE3D8", Offset = "0x11FE3D8", Length = "0x10")]
	[Token(Token = "0x60025B9")]
	private void ClearTokenHashTable() { }

	[Address(RVA = "0x11FE1D0", Offset = "0x11FE1D0", Length = "0x104")]
	[Token(Token = "0x6002578")]
	public override object Clone() { }

	[Address(RVA = "0x1202D4C", Offset = "0x1202D4C", Length = "0xF4")]
	[Token(Token = "0x60025C4")]
	private bool CompareStringIgnoreCaseOptimized(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	[Address(RVA = "0x120099C", Offset = "0x120099C", Length = "0x8E0")]
	[Token(Token = "0x60025BA")]
	internal TokenHashValue[] CreateTokenHashTable() { }

	[Address(RVA = "0x11FEDD4", Offset = "0x11FEDD4", Length = "0x84")]
	[Token(Token = "0x6002592")]
	public String[] get_AbbreviatedDayNames() { }

	[Address(RVA = "0x11FE650", Offset = "0x11FE650", Length = "0x54")]
	[Token(Token = "0x6002581")]
	internal String[] get_AbbreviatedEnglishEraNames() { }

	[Address(RVA = "0x11FE514", Offset = "0x11FE514", Length = "0x54")]
	[Token(Token = "0x600257F")]
	internal String[] get_AbbreviatedEraNames() { }

	[Address(RVA = "0x11FEEDC", Offset = "0x11FEEDC", Length = "0x84")]
	[Token(Token = "0x6002594")]
	public String[] get_AbbreviatedMonthNames() { }

	[Address(RVA = "0x11FF914", Offset = "0x11FF914", Length = "0x74")]
	[Token(Token = "0x60025A5")]
	private String[] get_AllLongDatePatterns() { }

	[Address(RVA = "0x11FF9FC", Offset = "0x11FF9FC", Length = "0x74")]
	[Token(Token = "0x60025A6")]
	private String[] get_AllLongTimePatterns() { }

	[Address(RVA = "0x11FF8A0", Offset = "0x11FF8A0", Length = "0x74")]
	[Token(Token = "0x60025A3")]
	private String[] get_AllShortDatePatterns() { }

	[Address(RVA = "0x11FF988", Offset = "0x11FF988", Length = "0x74")]
	[Token(Token = "0x60025A4")]
	private String[] get_AllShortTimePatterns() { }

	[Address(RVA = "0x11FFA70", Offset = "0x11FFA70", Length = "0x74")]
	[Token(Token = "0x60025A2")]
	private String[] get_AllYearMonthPatterns() { }

	[Address(RVA = "0x11FE2D4", Offset = "0x11FE2D4", Length = "0x28")]
	[Token(Token = "0x6002579")]
	public string get_AMDesignator() { }

	[Address(RVA = "0x11FE2FC", Offset = "0x11FE2FC", Length = "0x8")]
	[Token(Token = "0x600257A")]
	public Calendar get_Calendar() { }

	[Address(RVA = "0x1200130", Offset = "0x1200130", Length = "0x80")]
	[Token(Token = "0x60025B0")]
	internal CompareInfo get_CompareInfo() { }

	[Address(RVA = "0x11FD6D8", Offset = "0x11FD6D8", Length = "0x84")]
	[Token(Token = "0x6002567")]
	private CultureInfo get_Culture() { }

	[Address(RVA = "0x11FD6B0", Offset = "0x11FD6B0", Length = "0x28")]
	[Token(Token = "0x6002566")]
	private string get_CultureName() { }

	[Address(RVA = "0x11FDEA8", Offset = "0x11FDEA8", Length = "0x100")]
	[Token(Token = "0x6002575")]
	public static DateTimeFormatInfo get_CurrentInfo() { }

	[Address(RVA = "0x11FE6A4", Offset = "0x11FE6A4", Length = "0x54")]
	[Token(Token = "0x6002582")]
	public string get_DateSeparator() { }

	[Address(RVA = "0x11FEB48", Offset = "0x11FEB48", Length = "0x194")]
	[Token(Token = "0x600258E")]
	internal string get_DateTimeOffsetPattern() { }

	[Address(RVA = "0x11FEE58", Offset = "0x11FEE58", Length = "0x84")]
	[Token(Token = "0x6002593")]
	public String[] get_DayNames() { }

	[Address(RVA = "0x11FE3E8", Offset = "0x11FE3E8", Length = "0x54")]
	[Token(Token = "0x600257D")]
	internal String[] get_EraNames() { }

	[Address(RVA = "0x11FF00C", Offset = "0x11FF00C", Length = "0x18")]
	[Token(Token = "0x60025B2")]
	internal DateTimeFormatFlags get_FormatFlags() { }

	[Address(RVA = "0x11FE6F8", Offset = "0x11FE6F8", Length = "0x74")]
	[Token(Token = "0x6002583")]
	public string get_FullDateTimePattern() { }

	[Address(RVA = "0x12000C8", Offset = "0x12000C8", Length = "0x68")]
	[Token(Token = "0x60025AF")]
	internal string get_FullTimeSpanNegativePattern() { }

	[Address(RVA = "0x11FFFFC", Offset = "0x11FFFFC", Length = "0xCC")]
	[Token(Token = "0x60025AE")]
	internal string get_FullTimeSpanPositivePattern() { }

	[Address(RVA = "0x11FEAD4", Offset = "0x11FEAD4", Length = "0x74")]
	[Token(Token = "0x600258D")]
	internal string get_GeneralLongTimePattern() { }

	[Address(RVA = "0x11FEA60", Offset = "0x11FEA60", Length = "0x74")]
	[Token(Token = "0x600258C")]
	internal string get_GeneralShortTimePattern() { }

	[Address(RVA = "0x12004E4", Offset = "0x12004E4", Length = "0x34")]
	[Token(Token = "0x60025B4")]
	internal bool get_HasForceTwoDigitYears() { }

	[Address(RVA = "0x11FF024", Offset = "0x11FF024", Length = "0x28")]
	[Token(Token = "0x6002597")]
	internal bool get_HasSpacesInDayNames() { }

	[Address(RVA = "0x11FEFE4", Offset = "0x11FEFE4", Length = "0x28")]
	[Token(Token = "0x6002596")]
	internal bool get_HasSpacesInMonthNames() { }

	[Address(RVA = "0x1200518", Offset = "0x1200518", Length = "0x28")]
	[Token(Token = "0x60025B5")]
	internal bool get_HasYearMonthAdjustment() { }

	[Address(RVA = "0x11FDDD8", Offset = "0x11FDDD8", Length = "0xD0")]
	[Token(Token = "0x6002574")]
	public static DateTimeFormatInfo get_InvariantInfo() { }

	[Address(RVA = "0x11FE304", Offset = "0x11FE304", Length = "0xA4")]
	[Token(Token = "0x60025AC")]
	public bool get_IsReadOnly() { }

	[Address(RVA = "0x11FD75C", Offset = "0x11FD75C", Length = "0x28")]
	[Token(Token = "0x6002568")]
	private string get_LanguageName() { }

	[Address(RVA = "0x11FE76C", Offset = "0x11FE76C", Length = "0x3C")]
	[Token(Token = "0x6002584")]
	public string get_LongDatePattern() { }

	[Address(RVA = "0x11FE7A8", Offset = "0x11FE7A8", Length = "0x3C")]
	[Token(Token = "0x6002585")]
	public string get_LongTimePattern() { }

	[Address(RVA = "0x11FE868", Offset = "0x11FE868", Length = "0x54")]
	[Token(Token = "0x6002586")]
	public string get_MonthDayPattern() { }

	[Address(RVA = "0x11FFF7C", Offset = "0x11FFF7C", Length = "0x80")]
	[Token(Token = "0x60025AD")]
	public String[] get_MonthGenitiveNames() { }

	[Address(RVA = "0x11FEF60", Offset = "0x11FEF60", Length = "0x84")]
	[Token(Token = "0x6002595")]
	public String[] get_MonthNames() { }

	[Address(RVA = "0x11FE3A8", Offset = "0x11FE3A8", Length = "0x30")]
	[Token(Token = "0x600257C")]
	private CalendarId[] get_OptionalCalendars() { }

	[Address(RVA = "0x11FE8BC", Offset = "0x11FE8BC", Length = "0x28")]
	[Token(Token = "0x6002587")]
	public string get_PMDesignator() { }

	[Address(RVA = "0x11FE8E4", Offset = "0x11FE8E4", Length = "0x40")]
	[Token(Token = "0x6002588")]
	public string get_RFC1123Pattern() { }

	[Address(RVA = "0x11FE924", Offset = "0x11FE924", Length = "0x3C")]
	[Token(Token = "0x6002589")]
	public string get_ShortDatePattern() { }

	[Address(RVA = "0x11FE9B4", Offset = "0x11FE9B4", Length = "0x3C")]
	[Token(Token = "0x600258A")]
	public string get_ShortTimePattern() { }

	[Address(RVA = "0x11FEA20", Offset = "0x11FEA20", Length = "0x40")]
	[Token(Token = "0x600258B")]
	public string get_SortableDateTimePattern() { }

	[Address(RVA = "0x11FECDC", Offset = "0x11FECDC", Length = "0x28")]
	[Token(Token = "0x600258F")]
	public string get_TimeSeparator() { }

	[Address(RVA = "0x11FE7E4", Offset = "0x11FE7E4", Length = "0x54")]
	[Token(Token = "0x60025A9")]
	private String[] get_UnclonedLongDatePatterns() { }

	[Address(RVA = "0x11FE838", Offset = "0x11FE838", Length = "0x30")]
	[Token(Token = "0x60025AB")]
	private String[] get_UnclonedLongTimePatterns() { }

	[Address(RVA = "0x11FE960", Offset = "0x11FE960", Length = "0x54")]
	[Token(Token = "0x60025A8")]
	private String[] get_UnclonedShortDatePatterns() { }

	[Address(RVA = "0x11FE9F0", Offset = "0x11FE9F0", Length = "0x30")]
	[Token(Token = "0x60025AA")]
	private String[] get_UnclonedShortTimePatterns() { }

	[Address(RVA = "0x11FED80", Offset = "0x11FED80", Length = "0x54")]
	[Token(Token = "0x60025A7")]
	private String[] get_UnclonedYearMonthPatterns() { }

	[Address(RVA = "0x11FED04", Offset = "0x11FED04", Length = "0x40")]
	[Token(Token = "0x6002590")]
	public string get_UniversalSortableDateTimePattern() { }

	[Address(RVA = "0x11FED44", Offset = "0x11FED44", Length = "0x3C")]
	[Token(Token = "0x6002591")]
	public string get_YearMonthPattern() { }

	[Address(RVA = "0x11FF290", Offset = "0x11FF290", Length = "0xFC")]
	[Token(Token = "0x600259B")]
	public string GetAbbreviatedDayName(DayOfWeek dayofweek) { }

	[Address(RVA = "0x11FE568", Offset = "0x11FE568", Length = "0xE8")]
	[Token(Token = "0x6002580")]
	public string GetAbbreviatedEraName(int era) { }

	[Address(RVA = "0x11FFBE0", Offset = "0x11FFBE0", Length = "0xF8")]
	[Token(Token = "0x600259F")]
	public string GetAbbreviatedMonthName(int month) { }

	[Address(RVA = "0x11FF4AC", Offset = "0x11FF4AC", Length = "0x3F4")]
	[Token(Token = "0x600259D")]
	public String[] GetAllDateTimePatterns(char format) { }

	[Address(RVA = "0x11FF38C", Offset = "0x11FF38C", Length = "0x120")]
	[Token(Token = "0x600259C")]
	private static String[] GetCombinedPatterns(String[] patterns1, String[] patterns2, string connectString) { }

	[Address(RVA = "0x11FFAE4", Offset = "0x11FFAE4", Length = "0xFC")]
	[Token(Token = "0x600259E")]
	public string GetDayName(DayOfWeek dayofweek) { }

	[Address(RVA = "0x11FE43C", Offset = "0x11FE43C", Length = "0xD8")]
	[Token(Token = "0x600257E")]
	public string GetEraName(int era) { }

	[Address(RVA = "0x11FE144", Offset = "0x11FE144", Length = "0x8C")]
	[Token(Token = "0x6002577")]
	public override object GetFormat(Type formatType) { }

	[Address(RVA = "0x11FDFA8", Offset = "0x11FDFA8", Length = "0x19C")]
	[Token(Token = "0x6002576")]
	public static DateTimeFormatInfo GetInstance(IFormatProvider provider) { }

	[Address(RVA = "0x1200674", Offset = "0x1200674", Length = "0x194")]
	[Token(Token = "0x60025B7")]
	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI() { }

	[Address(RVA = "0x11FFDD0", Offset = "0x11FFDD0", Length = "0x1AC")]
	[Token(Token = "0x60025A1")]
	private static String[] GetMergedPatterns(String[] patterns, string defaultPattern) { }

	[Address(RVA = "0x11FFCD8", Offset = "0x11FFCD8", Length = "0xF8")]
	[Token(Token = "0x60025A0")]
	public string GetMonthName(int month) { }

	[Address(RVA = "0x1200808", Offset = "0x1200808", Length = "0x194")]
	[Token(Token = "0x60025B8")]
	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI() { }

	[Address(RVA = "0x1200280", Offset = "0x1200280", Length = "0x13C")]
	[Token(Token = "0x60025B3")]
	private DateTimeFormatFlags InitializeFormatFlags() { }

	[Address(RVA = "0x11FD9DC", Offset = "0x11FD9DC", Length = "0x11C")]
	[Token(Token = "0x6002573")]
	private void InitializeOverridableProperties(CultureData cultureData, int calendarId) { }

	[Address(RVA = "0x1202B64", Offset = "0x1202B64", Length = "0x1AC")]
	[Token(Token = "0x60025C2")]
	private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe) { }

	[Address(RVA = "0x120127C", Offset = "0x120127C", Length = "0x2E0")]
	[Token(Token = "0x60025C3")]
	private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue) { }

	[Address(RVA = "0x11FD784", Offset = "0x11FD784", Length = "0x14")]
	[Token(Token = "0x6002569")]
	private String[] internalGetAbbreviatedDayOfWeekNames() { }

	[Address(RVA = "0x11FD798", Offset = "0x11FD798", Length = "0x4C")]
	[Token(Token = "0x600256A")]
	private String[] internalGetAbbreviatedDayOfWeekNamesCore() { }

	[Address(RVA = "0x11FD844", Offset = "0x11FD844", Length = "0x14")]
	[Token(Token = "0x600256D")]
	private String[] internalGetAbbreviatedMonthNames() { }

	[Address(RVA = "0x11FD858", Offset = "0x11FD858", Length = "0x4C")]
	[Token(Token = "0x600256E")]
	private String[] internalGetAbbreviatedMonthNamesCore() { }

	[Address(RVA = "0x11FD7E4", Offset = "0x11FD7E4", Length = "0x14")]
	[Token(Token = "0x600256B")]
	private String[] internalGetDayOfWeekNames() { }

	[Address(RVA = "0x11FD7F8", Offset = "0x11FD7F8", Length = "0x4C")]
	[Token(Token = "0x600256C")]
	private String[] internalGetDayOfWeekNamesCore() { }

	[Address(RVA = "0x11FF1A8", Offset = "0x11FF1A8", Length = "0x94")]
	[Token(Token = "0x6002599")]
	private String[] internalGetGenitiveMonthNames(bool abbreviated) { }

	[Address(RVA = "0x11FF23C", Offset = "0x11FF23C", Length = "0x54")]
	[Token(Token = "0x600259A")]
	internal String[] internalGetLeapYearMonthNames() { }

	[Address(RVA = "0x11FF04C", Offset = "0x11FF04C", Length = "0x15C")]
	[Token(Token = "0x6002598")]
	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated) { }

	[Address(RVA = "0x11FD8A4", Offset = "0x11FD8A4", Length = "0x14")]
	[Token(Token = "0x600256F")]
	private String[] internalGetMonthNames() { }

	[Address(RVA = "0x11FD8B8", Offset = "0x11FD8B8", Length = "0x4C")]
	[Token(Token = "0x6002570")]
	private String[] internalGetMonthNamesCore() { }

	[Address(RVA = "0x12024A8", Offset = "0x12024A8", Length = "0x108")]
	[Token(Token = "0x60025C0")]
	private bool IsAllowedJapaneseTokenFollowedByNonSpaceLetter(string tokenString, char nextCh) { }

	[Address(RVA = "0x1202494", Offset = "0x1202494", Length = "0x14")]
	[Token(Token = "0x60025BF")]
	private static bool IsHebrewChar(char ch) { }

	[Address(RVA = "0x1202208", Offset = "0x1202208", Length = "0x128")]
	[Token(Token = "0x60025BC")]
	private static bool IsJapaneseCalendar(Calendar calendar) { }

	[Address(RVA = "0x120155C", Offset = "0x120155C", Length = "0x8E4")]
	[Token(Token = "0x60025BB")]
	private void PopulateSpecialTokenHashTable(TokenHashValue[] temp, ref bool useDateSepAsIgnorableSymbol) { }

	[Address(RVA = "0x11FDB3C", Offset = "0x11FDB3C", Length = "0x29C")]
	[Token(Token = "0x600257B")]
	public void set_Calendar(Calendar value) { }

	[Address(RVA = "0x12025B0", Offset = "0x12025B0", Length = "0x5B4")]
	[Token(Token = "0x60025C1")]
	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str) { }

	[Address(RVA = "0x1202330", Offset = "0x1202330", Length = "0x164")]
	[Token(Token = "0x60025BE")]
	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number) { }

	[Address(RVA = "0x12001B0", Offset = "0x12001B0", Length = "0xD0")]
	[Token(Token = "0x60025B1")]
	internal static void ValidateStyles(DateTimeStyles style, string parameterName) { }

	[Address(RVA = "0x1200540", Offset = "0x1200540", Length = "0x134")]
	[Token(Token = "0x60025B6")]
	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName) { }

}

