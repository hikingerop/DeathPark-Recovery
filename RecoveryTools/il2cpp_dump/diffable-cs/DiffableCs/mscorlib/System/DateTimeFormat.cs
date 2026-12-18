namespace System;

[Token(Token = "0x20000B2")]
internal static class DateTimeFormat
{
	[Token(Token = "0x400025B")]
	internal static readonly TimeSpan NullOffset; //Field offset: 0x0
	[Token(Token = "0x400025C")]
	internal static Char[] allStandardFormats; //Field offset: 0x8
	[Token(Token = "0x400025D")]
	internal static readonly DateTimeFormatInfo InvariantFormatInfo; //Field offset: 0x10
	[Token(Token = "0x400025E")]
	internal static readonly String[] InvariantAbbreviatedMonthNames; //Field offset: 0x18
	[Token(Token = "0x400025F")]
	internal static readonly String[] InvariantAbbreviatedDayNames; //Field offset: 0x20
	[Token(Token = "0x4000260")]
	internal static String[] fixedNumberFormats; //Field offset: 0x28

	[Address(RVA = "0x1283440", Offset = "0x1283440", Length = "0x28C")]
	[Token(Token = "0x6000687")]
	private static DateTimeFormat() { }

	[Address(RVA = "0x1281FB8", Offset = "0x1281FB8", Length = "0x5C")]
	[Token(Token = "0x6000679")]
	private static void Append2DigitNumber(StringBuilder result, int val) { }

	[Address(RVA = "0x128233C", Offset = "0x128233C", Length = "0x398")]
	[Token(Token = "0x600067B")]
	private static string ExpandPredefinedFormat(ReadOnlySpan<Char> format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset) { }

	[Address(RVA = "0x127D544", Offset = "0x127D544", Length = "0x390")]
	[Token(Token = "0x600067D")]
	internal static string Format(DateTime dateTime, string format, IFormatProvider provider, TimeSpan offset) { }

	[Address(RVA = "0x1279A3C", Offset = "0x1279A3C", Length = "0x78")]
	[Token(Token = "0x600067C")]
	internal static string Format(DateTime dateTime, string format, IFormatProvider provider) { }

	[Address(RVA = "0x12808E0", Offset = "0x12808E0", Length = "0x10B4")]
	[Token(Token = "0x6000676")]
	private static StringBuilder FormatCustomized(DateTime dateTime, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, TimeSpan offset, StringBuilder result) { }

	[Address(RVA = "0x1281D64", Offset = "0x1281D64", Length = "0x254")]
	[Token(Token = "0x6000678")]
	private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result) { }

	[Address(RVA = "0x1281994", Offset = "0x1281994", Length = "0x3D0")]
	[Token(Token = "0x6000677")]
	private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, ReadOnlySpan<Char> format, int tokenLen, bool timeOnly, StringBuilder result) { }

	[Address(RVA = "0x128042C", Offset = "0x128042C", Length = "0x3C")]
	[Token(Token = "0x6000670")]
	private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x12801A8", Offset = "0x12801A8", Length = "0x70")]
	[Token(Token = "0x600066C")]
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len) { }

	[Address(RVA = "0x1280218", Offset = "0x1280218", Length = "0x10C")]
	[Token(Token = "0x600066D")]
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit) { }

	[Address(RVA = "0x12804A4", Offset = "0x12804A4", Length = "0xC0")]
	[Token(Token = "0x6000672")]
	private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1280468", Offset = "0x1280468", Length = "0x3C")]
	[Token(Token = "0x6000671")]
	private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1282F80", Offset = "0x1282F80", Length = "0x330")]
	[Token(Token = "0x6000680")]
	private static StringBuilder FormatStringBuilder(DateTime dateTime, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, TimeSpan offset) { }

	[Address(RVA = "0x1282014", Offset = "0x1282014", Length = "0x328")]
	[Token(Token = "0x600067A")]
	internal static string GetRealFormat(ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x1280324", Offset = "0x1280324", Length = "0x7C")]
	[Token(Token = "0x600066E")]
	private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits) { }

	[Address(RVA = "0x12826D4", Offset = "0x12826D4", Length = "0x4")]
	[Token(Token = "0x6000686")]
	internal static void InvalidFormatForLocal(ReadOnlySpan<Char> format, DateTime dateTime) { }

	[Address(RVA = "0x128077C", Offset = "0x128077C", Length = "0x164")]
	[Token(Token = "0x6000675")]
	private static bool IsUseGenitiveForm(ReadOnlySpan<Char> format, int index, int tokenLen, char patternToMatch) { }

	[Address(RVA = "0x128070C", Offset = "0x128070C", Length = "0x70")]
	[Token(Token = "0x6000674")]
	internal static int ParseNextChar(ReadOnlySpan<Char> format, int pos) { }

	[Address(RVA = "0x1280564", Offset = "0x1280564", Length = "0x1A8")]
	[Token(Token = "0x6000673")]
	internal static int ParseQuoteString(ReadOnlySpan<Char> format, int pos, StringBuilder result) { }

	[Address(RVA = "0x12803A0", Offset = "0x12803A0", Length = "0x8C")]
	[Token(Token = "0x600066F")]
	internal static int ParseRepeatPattern(ReadOnlySpan<Char> format, int pos, char patternChar) { }

	[Address(RVA = "0x1279C9C", Offset = "0x1279C9C", Length = "0xB8")]
	[Token(Token = "0x600067E")]
	internal static bool TryFormat(DateTime dateTime, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x127DB60", Offset = "0x127DB60", Length = "0x214")]
	[Token(Token = "0x600067F")]
	internal static bool TryFormat(DateTime dateTime, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider provider, TimeSpan offset) { }

	[Address(RVA = "0x12826D8", Offset = "0x12826D8", Length = "0x52C")]
	[Token(Token = "0x6000681")]
	private static bool TryFormatO(DateTime dateTime, TimeSpan offset, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x1282C04", Offset = "0x1282C04", Length = "0x37C")]
	[Token(Token = "0x6000682")]
	private static bool TryFormatR(DateTime dateTime, TimeSpan offset, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x128339C", Offset = "0x128339C", Length = "0xA4")]
	[Token(Token = "0x6000685")]
	private static void WriteDigits(ulong value, Span<Char> buffer) { }

	[Address(RVA = "0x12832FC", Offset = "0x12832FC", Length = "0xA0")]
	[Token(Token = "0x6000684")]
	private static void WriteFourDecimalDigits(uint value, Span<Char> buffer, int startingIndex = 0) { }

	[Address(RVA = "0x12832B0", Offset = "0x12832B0", Length = "0x4C")]
	[Token(Token = "0x6000683")]
	private static void WriteTwoDecimalDigits(uint value, Span<Char> destination, int offset) { }

}

