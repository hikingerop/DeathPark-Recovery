namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004D")]
internal static class DateTimeUtils
{
	[Token(Token = "0x40001C4")]
	internal static readonly long InitialJavaScriptDateTicks; //Field offset: 0x0
	[Token(Token = "0x40001C5")]
	private static readonly Int32[] DaysToMonth365; //Field offset: 0x8
	[Token(Token = "0x40001C6")]
	private static readonly Int32[] DaysToMonth366; //Field offset: 0x10

	[Address(RVA = "0x133A514", Offset = "0x133A514", Length = "0xEC")]
	[Token(Token = "0x6000230")]
	private static DateTimeUtils() { }

	[Address(RVA = "0x133AE3C", Offset = "0x133AE3C", Length = "0xBC")]
	[Token(Token = "0x600023A")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, bool convertToUtc) { }

	[Address(RVA = "0x133ADE4", Offset = "0x133ADE4", Length = "0x58")]
	[Token(Token = "0x6000239")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime) { }

	[Address(RVA = "0x133AD00", Offset = "0x133AD00", Length = "0x68")]
	[Token(Token = "0x6000238")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset) { }

	[Address(RVA = "0x133AEF8", Offset = "0x133AEF8", Length = "0x88")]
	[Token(Token = "0x600023C")]
	internal static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks) { }

	[Address(RVA = "0x133D8B0", Offset = "0x133D8B0", Length = "0x68")]
	[Token(Token = "0x600024D")]
	private static void CopyIntToCharArray(Char[] chars, int start, int value, int digits) { }

	[Address(RVA = "0x133B3B0", Offset = "0x133B3B0", Length = "0xFC")]
	[Token(Token = "0x600023F")]
	private static DateTime CreateDateTime(DateTimeParser dateTimeParser) { }

	[Address(RVA = "0x133A7E0", Offset = "0x133A7E0", Length = "0x150")]
	[Token(Token = "0x6000233")]
	internal static DateTime EnsureDateTime(DateTime value, DateTimeZoneHandling timeZone) { }

	[Address(RVA = "0x133D674", Offset = "0x133D674", Length = "0x23C")]
	[Token(Token = "0x6000250")]
	private static void GetDateValues(DateTime td, out int year, out int month, out int day) { }

	[Address(RVA = "0x133A600", Offset = "0x133A600", Length = "0x68")]
	[Extension]
	[Token(Token = "0x6000231")]
	public static TimeSpan GetUtcOffset(DateTime d) { }

	[Address(RVA = "0x133A930", Offset = "0x133A930", Length = "0xDC")]
	[Token(Token = "0x6000234")]
	private static DateTime SwitchToLocalTime(DateTime value) { }

	[Address(RVA = "0x133AA0C", Offset = "0x133AA0C", Length = "0xDC")]
	[Token(Token = "0x6000235")]
	private static DateTime SwitchToUtcTime(DateTime value) { }

	[Address(RVA = "0x133A668", Offset = "0x133A668", Length = "0x80")]
	[Token(Token = "0x6000232")]
	public static XmlDateTimeSerializationMode ToSerializationMode(DateTimeKind kind) { }

	[Address(RVA = "0x133AAE8", Offset = "0x133AAE8", Length = "0xC0")]
	[Token(Token = "0x6000236")]
	private static long ToUniversalTicks(DateTime dateTime) { }

	[Address(RVA = "0x133ABA8", Offset = "0x133ABA8", Length = "0x158")]
	[Token(Token = "0x6000237")]
	private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset) { }

	[Address(RVA = "0x133BD74", Offset = "0x133BD74", Length = "0x2BC")]
	[Token(Token = "0x6000241")]
	internal static bool TryParseDateTime(string s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	[Address(RVA = "0x133B728", Offset = "0x133B728", Length = "0x224")]
	[Token(Token = "0x6000240")]
	internal static bool TryParseDateTime(StringReference s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	[Address(RVA = "0x133BC8C", Offset = "0x133BC8C", Length = "0xE8")]
	[Token(Token = "0x6000246")]
	private static bool TryParseDateTimeExact(string text, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	[Address(RVA = "0x133AF80", Offset = "0x133AF80", Length = "0x430")]
	[Token(Token = "0x600023D")]
	internal static bool TryParseDateTimeIso(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt) { }

	[Address(RVA = "0x133BB00", Offset = "0x133BB00", Length = "0x16C")]
	[Token(Token = "0x6000245")]
	private static bool TryParseDateTimeMicrosoft(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt) { }

	[Address(RVA = "0x133C03C", Offset = "0x133C03C", Length = "0x20C")]
	[Token(Token = "0x6000242")]
	internal static bool TryParseDateTimeOffset(StringReference s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	[Address(RVA = "0x133C458", Offset = "0x133C458", Length = "0x2C0")]
	[Token(Token = "0x6000243")]
	internal static bool TryParseDateTimeOffset(string s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	[Address(RVA = "0x133C3AC", Offset = "0x133C3AC", Length = "0xAC")]
	[Token(Token = "0x6000248")]
	private static bool TryParseDateTimeOffsetExact(string text, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	[Address(RVA = "0x133B4AC", Offset = "0x133B4AC", Length = "0x27C")]
	[Token(Token = "0x600023E")]
	internal static bool TryParseDateTimeOffsetIso(StringReference text, out DateTimeOffset dt) { }

	[Address(RVA = "0x133C248", Offset = "0x133C248", Length = "0x164")]
	[Token(Token = "0x6000247")]
	private static bool TryParseDateTimeOffsetMicrosoft(StringReference text, out DateTimeOffset dt) { }

	[Address(RVA = "0x133C718", Offset = "0x133C718", Length = "0x174")]
	[Token(Token = "0x6000244")]
	private static bool TryParseMicrosoftDate(StringReference text, out long ticks, out TimeSpan offset, out DateTimeKind kind) { }

	[Address(RVA = "0x133C91C", Offset = "0x133C91C", Length = "0x190")]
	[Token(Token = "0x6000249")]
	private static bool TryReadOffset(StringReference offsetText, int startIndex, out TimeSpan offset) { }

	[Address(RVA = "0x133AD68", Offset = "0x133AD68", Length = "0x7C")]
	[Token(Token = "0x600023B")]
	private static long UniversalTicksToJavaScriptTicks(long universalTicks) { }

	[Address(RVA = "0x133D094", Offset = "0x133D094", Length = "0x1B4")]
	[Token(Token = "0x600024E")]
	internal static int WriteDateTimeOffset(Char[] chars, int start, TimeSpan offset, DateFormatHandling format) { }

	[Address(RVA = "0x133D918", Offset = "0x133D918", Length = "0x1D4")]
	[Token(Token = "0x600024F")]
	internal static void WriteDateTimeOffsetString(TextWriter writer, DateTimeOffset value, DateFormatHandling format, string formatString, CultureInfo culture) { }

	[Address(RVA = "0x133CAAC", Offset = "0x133CAAC", Length = "0x170")]
	[Token(Token = "0x600024A")]
	internal static void WriteDateTimeString(TextWriter writer, DateTime value, DateFormatHandling format, string formatString, CultureInfo culture) { }

	[Address(RVA = "0x133CC1C", Offset = "0x133CC1C", Length = "0x478")]
	[Token(Token = "0x600024B")]
	internal static int WriteDateTimeString(Char[] chars, int start, DateTime value, Nullable<TimeSpan> offset, DateTimeKind kind, DateFormatHandling format) { }

	[Address(RVA = "0x133D248", Offset = "0x133D248", Length = "0x42C")]
	[Token(Token = "0x600024C")]
	internal static int WriteDefaultIsoDate(Char[] chars, int start, DateTime dt) { }

}

