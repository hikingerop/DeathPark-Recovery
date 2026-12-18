namespace System;

[Token(Token = "0x20000F1")]
internal static class Number
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	[Token(Token = "0x20000F2")]
	public struct NumberBuffer
	{
		[Token(Token = "0x20000F3")]
		private struct DigitsAndNullTerminator
		{

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400037D")]
		public int precision; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400037E")]
		public int scale; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400037F")]
		private int _sign; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000380")]
		private DigitsAndNullTerminator _digits; //Field offset: 0xC
		[FieldOffset(Offset = "0x72")]
		[Token(Token = "0x4000381")]
		private Char* _allDigits; //Field offset: 0x72

		[Token(Token = "0x17000091")]
		public Char* digits
		{
			[Address(RVA = "0x12A6A04", Offset = "0x12A6A04", Length = "0x8")]
			[Token(Token = "0x60008D9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000090")]
		public bool sign
		{
			[Address(RVA = "0x12A69E8", Offset = "0x12A69E8", Length = "0x10")]
			[Token(Token = "0x60008D7")]
			 get { } //Length: 16
			[Address(RVA = "0x12A69F8", Offset = "0x12A69F8", Length = "0xC")]
			[Token(Token = "0x60008D8")]
			 set { } //Length: 12
		}

		[Address(RVA = "0x12A6A04", Offset = "0x12A6A04", Length = "0x8")]
		[Token(Token = "0x60008D9")]
		public Char* get_digits() { }

		[Address(RVA = "0x12A69E8", Offset = "0x12A69E8", Length = "0x10")]
		[Token(Token = "0x60008D7")]
		public bool get_sign() { }

		[Address(RVA = "0x12A69F8", Offset = "0x12A69F8", Length = "0xC")]
		[Token(Token = "0x60008D8")]
		public void set_sign(bool value) { }

	}

	[Token(Token = "0x4000373")]
	private static readonly String[] s_posCurrencyFormats; //Field offset: 0x0
	[Token(Token = "0x4000374")]
	private static readonly String[] s_negCurrencyFormats; //Field offset: 0x8
	[Token(Token = "0x4000375")]
	private static readonly String[] s_posPercentFormats; //Field offset: 0x10
	[Token(Token = "0x4000376")]
	private static readonly String[] s_negPercentFormats; //Field offset: 0x18
	[Token(Token = "0x4000377")]
	private static readonly String[] s_negNumberFormats; //Field offset: 0x20
	[Token(Token = "0x4000378")]
	private static readonly Int32[] s_charToHexLookup; //Field offset: 0x28
	[Token(Token = "0x4000379")]
	private static readonly UInt64[] s_rgval64Power10; //Field offset: 0x30
	[Token(Token = "0x400037A")]
	private static readonly SByte[] s_rgexp64Power10; //Field offset: 0x38
	[Token(Token = "0x400037B")]
	private static readonly UInt64[] s_rgval64Power10By16; //Field offset: 0x40
	[Token(Token = "0x400037C")]
	private static readonly Int16[] s_rgexp64Power10By16; //Field offset: 0x48

	[Address(RVA = "0x12A5A48", Offset = "0x12A5A48", Length = "0xFA0")]
	[Token(Token = "0x60008D6")]
	private static Number() { }

	[Address(RVA = "0x12A5A3C", Offset = "0x12A5A3C", Length = "0xC")]
	[Token(Token = "0x60008D3")]
	private static int abs(int value) { }

	[Address(RVA = "0x129A41C", Offset = "0x129A41C", Length = "0x238")]
	[Token(Token = "0x600087D")]
	private static void DecimalToNumber(decimal value, ref NumberBuffer number) { }

	[Address(RVA = "0x12A5968", Offset = "0x12A5968", Length = "0x34")]
	[Token(Token = "0x60008D0")]
	private static uint DigitsToInt(Char* p, int count) { }

	[Address(RVA = "0x129C864", Offset = "0x129C864", Length = "0x4AC")]
	[Token(Token = "0x60008D5")]
	private static void DoubleToNumber(double value, int precision, ref NumberBuffer number) { }

	[Address(RVA = "0x12A1270", Offset = "0x12A1270", Length = "0x144")]
	[Token(Token = "0x60008AA")]
	private static int FindSection(ReadOnlySpan<Char> format, int section) { }

	[Address(RVA = "0x12A0080", Offset = "0x12A0080", Length = "0x284")]
	[Token(Token = "0x60008A2")]
	private static void FormatCurrency(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	[Address(RVA = "0x129A0AC", Offset = "0x129A0AC", Length = "0x22C")]
	[Token(Token = "0x600087B")]
	public static string FormatDecimal(decimal value, ReadOnlySpan<Char> format, NumberFormatInfo info) { }

	[Address(RVA = "0x129C104", Offset = "0x129C104", Length = "0x1BC")]
	[Token(Token = "0x600087E")]
	public static string FormatDouble(double value, string format, NumberFormatInfo info) { }

	[Address(RVA = "0x129C2C0", Offset = "0x129C2C0", Length = "0x2F8")]
	[Token(Token = "0x6000880")]
	private static string FormatDouble(ref ValueStringBuilder sb, double value, ReadOnlySpan<Char> format, NumberFormatInfo info) { }

	[Address(RVA = "0x12A13B4", Offset = "0x12A13B4", Length = "0x2CC")]
	[Token(Token = "0x60008A6")]
	private static void FormatExponent(ref ValueStringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign) { }

	[Address(RVA = "0x12A0304", Offset = "0x12A0304", Length = "0x4B0")]
	[Token(Token = "0x60008A3")]
	private static void FormatFixed(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, Int32[] groupDigits, string sDecimal, string sGroup) { }

	[Address(RVA = "0x12A0C64", Offset = "0x12A0C64", Length = "0x388")]
	[Token(Token = "0x60008A7")]
	private static void FormatGeneral(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific) { }

	[Address(RVA = "0x1292E68", Offset = "0x1292E68", Length = "0x3AC")]
	[Token(Token = "0x6000885")]
	public static string FormatInt32(int value, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x1296010", Offset = "0x1296010", Length = "0x3A8")]
	[Token(Token = "0x6000889")]
	public static string FormatInt64(long value, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x12A07B4", Offset = "0x12A07B4", Length = "0x254")]
	[Token(Token = "0x60008A4")]
	private static void FormatNumber(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	[Address(RVA = "0x12A0FEC", Offset = "0x12A0FEC", Length = "0x284")]
	[Token(Token = "0x60008A8")]
	private static void FormatPercent(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	[Address(RVA = "0x12A0A08", Offset = "0x12A0A08", Length = "0x25C")]
	[Token(Token = "0x60008A5")]
	private static void FormatScientific(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar) { }

	[Address(RVA = "0x129D200", Offset = "0x129D200", Length = "0x1BC")]
	[Token(Token = "0x6000881")]
	public static string FormatSingle(float value, string format, NumberFormatInfo info) { }

	[Address(RVA = "0x129D3BC", Offset = "0x129D3BC", Length = "0x300")]
	[Token(Token = "0x6000883")]
	private static string FormatSingle(ref ValueStringBuilder sb, float value, ReadOnlySpan<Char> format, NumberFormatInfo info) { }

	[Address(RVA = "0x1293420", Offset = "0x1293420", Length = "0x338")]
	[Token(Token = "0x6000887")]
	public static string FormatUInt32(uint value, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x129F434", Offset = "0x129F434", Length = "0x334")]
	[Token(Token = "0x600088B")]
	public static string FormatUInt64(ulong value, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x129FF64", Offset = "0x129FF64", Length = "0x8")]
	[Token(Token = "0x60008AC")]
	private static uint High32(ulong value) { }

	[Address(RVA = "0x129FDC0", Offset = "0x129FDC0", Length = "0x54")]
	[Token(Token = "0x6000892")]
	private static Char* Int32ToHexChars(Char* buffer, uint value, int hexBase, int digits) { }

	[Address(RVA = "0x129DBE0", Offset = "0x129DBE0", Length = "0x14C")]
	[Token(Token = "0x6000890")]
	private static string Int32ToHexStr(int value, char hexBase, int digits) { }

	[Address(RVA = "0x129FC98", Offset = "0x129FC98", Length = "0x128")]
	[Token(Token = "0x600088D")]
	private static void Int32ToNumber(int value, ref NumberBuffer number) { }

	[Address(RVA = "0x129FF2C", Offset = "0x129FF2C", Length = "0x38")]
	[Token(Token = "0x60008AD")]
	private static uint Int64DivMod1E9(ref ulong value) { }

	[Address(RVA = "0x129E800", Offset = "0x129E800", Length = "0x224")]
	[Token(Token = "0x600089A")]
	private static string Int64ToHexStr(long value, char hexBase, int digits) { }

	[Address(RVA = "0x129EA24", Offset = "0x129EA24", Length = "0x1CC")]
	[Token(Token = "0x6000897")]
	private static void Int64ToNumber(long input, ref NumberBuffer number) { }

	[Address(RVA = "0x12A4534", Offset = "0x12A4534", Length = "0x10")]
	[Token(Token = "0x60008CD")]
	private static bool IsDigit(int ch) { }

	[Address(RVA = "0x12A4494", Offset = "0x12A4494", Length = "0x14")]
	[Token(Token = "0x60008CC")]
	private static bool IsWhite(int ch) { }

	[Address(RVA = "0x129FF6C", Offset = "0x129FF6C", Length = "0x4")]
	[Token(Token = "0x60008AB")]
	private static uint Low32(ulong value) { }

	[Address(RVA = "0x12A44A8", Offset = "0x12A44A8", Length = "0x8C")]
	[Token(Token = "0x60008CB")]
	private static Char* MatchChars(Char* p, Char* pEnd, string value) { }

	[Address(RVA = "0x12A599C", Offset = "0x12A599C", Length = "0x8")]
	[Token(Token = "0x60008D1")]
	private static ulong Mul32x32To64(uint a, uint b) { }

	[Address(RVA = "0x12A59A4", Offset = "0x12A59A4", Length = "0x98")]
	[Token(Token = "0x60008D2")]
	private static ulong Mul64Lossy(ulong a, ulong b, ref int pexp) { }

	[Address(RVA = "0x129DA30", Offset = "0x129DA30", Length = "0x1B0")]
	[Token(Token = "0x600088E")]
	private static string NegativeInt32ToDecStr(int value, int digits, string sNegative) { }

	[Address(RVA = "0x129E510", Offset = "0x129E510", Length = "0x2F0")]
	[Token(Token = "0x6000898")]
	private static string NegativeInt64ToDecStr(long input, int digits, string sNegative) { }

	[Address(RVA = "0x12A4B48", Offset = "0x12A4B48", Length = "0x310")]
	[Token(Token = "0x60008C2")]
	private static bool NumberBufferToDecimal(ref NumberBuffer number, ref decimal value) { }

	[Address(RVA = "0x12A51F0", Offset = "0x12A51F0", Length = "0x88")]
	[Token(Token = "0x60008CF")]
	private static bool NumberBufferToDouble(ref NumberBuffer number, ref double value) { }

	[Address(RVA = "0x129CD10", Offset = "0x129CD10", Length = "0x4F0")]
	[Token(Token = "0x60008D4")]
	private static double NumberToDouble(ref NumberBuffer number) { }

	[Address(RVA = "0x12A1680", Offset = "0x12A1680", Length = "0xBC")]
	[Token(Token = "0x60008AE")]
	private static bool NumberToInt32(ref NumberBuffer number, ref int value) { }

	[Address(RVA = "0x12A173C", Offset = "0x12A173C", Length = "0xB8")]
	[Token(Token = "0x60008AF")]
	private static bool NumberToInt64(ref NumberBuffer number, ref long value) { }

	[Address(RVA = "0x129A654", Offset = "0x129A654", Length = "0x5CC")]
	[Token(Token = "0x60008A0")]
	internal static void NumberToString(ref ValueStringBuilder sb, ref NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal) { }

	[Address(RVA = "0x129AC20", Offset = "0x129AC20", Length = "0x1248")]
	[Token(Token = "0x60008A1")]
	internal static void NumberToStringFormat(ref ValueStringBuilder sb, ref NumberBuffer number, ReadOnlySpan<Char> format, NumberFormatInfo info) { }

	[Address(RVA = "0x12A17F4", Offset = "0x12A17F4", Length = "0xB0")]
	[Token(Token = "0x60008B0")]
	private static bool NumberToUInt32(ref NumberBuffer number, ref uint value) { }

	[Address(RVA = "0x12A18A4", Offset = "0x12A18A4", Length = "0xB0")]
	[Token(Token = "0x60008B1")]
	private static bool NumberToUInt64(ref NumberBuffer number, ref ulong value) { }

	[Address(RVA = "0x12A4A20", Offset = "0x12A4A20", Length = "0x128")]
	[Token(Token = "0x60008C1")]
	internal static decimal ParseDecimal(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x12A4E58", Offset = "0x12A4E58", Length = "0x398")]
	[Token(Token = "0x60008C3")]
	internal static double ParseDouble(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x129A2D8", Offset = "0x129A2D8", Length = "0x144")]
	[Token(Token = "0x600089F")]
	internal static char ParseFormatSpecifier(ReadOnlySpan<Char> format, out int digits) { }

	[Address(RVA = "0x12942B4", Offset = "0x12942B4", Length = "0x20C")]
	[Token(Token = "0x60008B2")]
	internal static int ParseInt32(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x1296B20", Offset = "0x1296B20", Length = "0x218")]
	[Token(Token = "0x60008B3")]
	internal static long ParseInt64(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x12A3DAC", Offset = "0x12A3DAC", Length = "0x6E8")]
	[Token(Token = "0x60008B6")]
	private static bool ParseNumber(ref Char* str, Char* strEnd, NumberStyles styles, ref NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	[Address(RVA = "0x12A5278", Offset = "0x12A5278", Length = "0x3AC")]
	[Token(Token = "0x60008C4")]
	internal static float ParseSingle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x12A2D84", Offset = "0x12A2D84", Length = "0x1F4")]
	[Token(Token = "0x60008B4")]
	internal static uint ParseUInt32(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x12A3598", Offset = "0x12A3598", Length = "0x1F4")]
	[Token(Token = "0x60008B5")]
	internal static ulong ParseUInt64(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info) { }

	[Address(RVA = "0x129FF70", Offset = "0x129FF70", Length = "0x110")]
	[Token(Token = "0x60008A9")]
	private static void RoundNumber(ref NumberBuffer number, int pos) { }

	[Address(RVA = "0x12A231C", Offset = "0x12A231C", Length = "0x144")]
	[Token(Token = "0x60008C8")]
	private static void StringToNumber(ReadOnlySpan<Char> value, NumberStyles styles, ref NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	[Address(RVA = "0x12A1F5C", Offset = "0x12A1F5C", Length = "0x88")]
	[Token(Token = "0x60008CE")]
	private static void ThrowOverflowOrFormatException(bool overflow, string overflowResourceKey) { }

	[Address(RVA = "0x12A4678", Offset = "0x12A4678", Length = "0x98")]
	[Token(Token = "0x60008CA")]
	private static bool TrailingZeros(ReadOnlySpan<Char> value, int index) { }

	[Address(RVA = "0x129C78C", Offset = "0x129C78C", Length = "0xD8")]
	[Token(Token = "0x6000884")]
	private static bool TryCopyTo(string source, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129BE68", Offset = "0x129BE68", Length = "0x248")]
	[Token(Token = "0x600087C")]
	public static bool TryFormatDecimal(decimal value, ReadOnlySpan<Char> format, NumberFormatInfo info, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129C5B8", Offset = "0x129C5B8", Length = "0x1D4")]
	[Token(Token = "0x600087F")]
	public static bool TryFormatDouble(double value, ReadOnlySpan<Char> format, NumberFormatInfo info, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x1293BE8", Offset = "0x1293BE8", Length = "0x400")]
	[Token(Token = "0x6000886")]
	public static bool TryFormatInt32(int value, ReadOnlySpan<Char> format, IFormatProvider provider, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x1296654", Offset = "0x1296654", Length = "0x3FC")]
	[Token(Token = "0x600088A")]
	public static bool TryFormatInt64(long value, ReadOnlySpan<Char> format, IFormatProvider provider, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129D6BC", Offset = "0x129D6BC", Length = "0x1D4")]
	[Token(Token = "0x6000882")]
	public static bool TryFormatSingle(float value, ReadOnlySpan<Char> format, NumberFormatInfo info, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129386C", Offset = "0x129386C", Length = "0x37C")]
	[Token(Token = "0x6000888")]
	public static bool TryFormatUInt32(uint value, ReadOnlySpan<Char> format, IFormatProvider provider, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129F920", Offset = "0x129F920", Length = "0x378")]
	[Token(Token = "0x600088C")]
	public static bool TryFormatUInt64(ulong value, ReadOnlySpan<Char> format, IFormatProvider provider, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129E0E8", Offset = "0x129E0E8", Length = "0x188")]
	[Token(Token = "0x6000891")]
	private static bool TryInt32ToHexStr(int value, char hexBase, int digits, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129F1E4", Offset = "0x129F1E4", Length = "0x250")]
	[Token(Token = "0x600089B")]
	private static bool TryInt64ToHexStr(long value, char hexBase, int digits, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129DF04", Offset = "0x129DF04", Length = "0x1E4")]
	[Token(Token = "0x600088F")]
	private static bool TryNegativeInt32ToDecStr(int value, int digits, string sNegative, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129EEC0", Offset = "0x129EEC0", Length = "0x324")]
	[Token(Token = "0x6000899")]
	private static bool TryNegativeInt64ToDecStr(long input, int digits, string sNegative, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x12A5624", Offset = "0x12A5624", Length = "0x104")]
	[Token(Token = "0x60008C5")]
	internal static bool TryParseDecimal(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out decimal result) { }

	[Address(RVA = "0x12A5728", Offset = "0x12A5728", Length = "0x104")]
	[Token(Token = "0x60008C6")]
	internal static bool TryParseDouble(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out double result) { }

	[Address(RVA = "0x12946AC", Offset = "0x12946AC", Length = "0x188")]
	[Token(Token = "0x60008B7")]
	internal static bool TryParseInt32(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out int result) { }

	[Address(RVA = "0x12A1954", Offset = "0x12A1954", Length = "0x608")]
	[Token(Token = "0x60008B8")]
	private static bool TryParseInt32IntegerStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out int result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x1296EE8", Offset = "0x1296EE8", Length = "0x188")]
	[Token(Token = "0x60008BA")]
	internal static bool TryParseInt64(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out long result) { }

	[Address(RVA = "0x12A2460", Offset = "0x12A2460", Length = "0x5EC")]
	[Token(Token = "0x60008B9")]
	private static bool TryParseInt64IntegerStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out long result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x12A582C", Offset = "0x12A582C", Length = "0x13C")]
	[Token(Token = "0x60008C7")]
	internal static bool TryParseSingle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out float result) { }

	[Address(RVA = "0x12A4710", Offset = "0x12A4710", Length = "0x188")]
	[Token(Token = "0x60008BB")]
	internal static bool TryParseUInt32(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out uint result) { }

	[Address(RVA = "0x12A1FE4", Offset = "0x12A1FE4", Length = "0x338")]
	[Token(Token = "0x60008BD")]
	private static bool TryParseUInt32HexNumberStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out uint result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x12A2F78", Offset = "0x12A2F78", Length = "0x620")]
	[Token(Token = "0x60008BC")]
	private static bool TryParseUInt32IntegerStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out uint result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x12A4898", Offset = "0x12A4898", Length = "0x188")]
	[Token(Token = "0x60008BE")]
	internal static bool TryParseUInt64(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out ulong result) { }

	[Address(RVA = "0x12A2A4C", Offset = "0x12A2A4C", Length = "0x338")]
	[Token(Token = "0x60008C0")]
	private static bool TryParseUInt64HexNumberStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out ulong result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x12A378C", Offset = "0x12A378C", Length = "0x620")]
	[Token(Token = "0x60008BF")]
	private static bool TryParseUInt64IntegerStyle(ReadOnlySpan<Char> value, NumberStyles styles, NumberFormatInfo info, out ulong result, ref bool failureIsOverflow) { }

	[Address(RVA = "0x12A4544", Offset = "0x12A4544", Length = "0x134")]
	[Token(Token = "0x60008C9")]
	internal static bool TryStringToNumber(ReadOnlySpan<Char> value, NumberStyles styles, ref NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	[Address(RVA = "0x129DD2C", Offset = "0x129DD2C", Length = "0x1D8")]
	[Token(Token = "0x6000896")]
	private static bool TryUInt32ToDecStr(uint value, int digits, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129EBF0", Offset = "0x129EBF0", Length = "0x2D0")]
	[Token(Token = "0x600089E")]
	private static bool TryUInt64ToDecStr(ulong value, int digits, Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x129C0B0", Offset = "0x129C0B0", Length = "0x54")]
	[Token(Token = "0x6000894")]
	internal static Char* UInt32ToDecChars(Char* bufferEnd, uint value, int digits) { }

	[Address(RVA = "0x129D890", Offset = "0x129D890", Length = "0x1A0")]
	[Token(Token = "0x6000895")]
	private static string UInt32ToDecStr(uint value, int digits) { }

	[Address(RVA = "0x129FE14", Offset = "0x129FE14", Length = "0x118")]
	[Token(Token = "0x6000893")]
	private static void UInt32ToNumber(uint value, ref NumberBuffer number) { }

	[Address(RVA = "0x129E270", Offset = "0x129E270", Length = "0x2A0")]
	[Token(Token = "0x600089D")]
	private static string UInt64ToDecStr(ulong value, int digits) { }

	[Address(RVA = "0x129F768", Offset = "0x129F768", Length = "0x1B8")]
	[Token(Token = "0x600089C")]
	private static void UInt64ToNumber(ulong value, ref NumberBuffer number) { }

}

