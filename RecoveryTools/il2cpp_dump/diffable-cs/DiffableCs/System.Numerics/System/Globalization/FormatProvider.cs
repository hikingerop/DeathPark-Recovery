namespace System.Globalization;

[Token(Token = "0x200000A")]
internal class FormatProvider
{
	[Token(Token = "0x200000B")]
	private class Number
	{
		[Token(Token = "0x200000C")]
		public struct NumberBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400001C")]
			public int precision; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400001D")]
			public int scale; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400001E")]
			public bool sign; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400001F")]
			public Char* overrideDigits; //Field offset: 0x10

			[Token(Token = "0x17000004")]
			public Char* digits
			{
				[Address(RVA = "0x1532AA4", Offset = "0x1532AA4", Length = "0x8")]
				[Token(Token = "0x6000088")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1532AA4", Offset = "0x1532AA4", Length = "0x8")]
			[Token(Token = "0x6000088")]
			public Char* get_digits() { }

		}

		[Token(Token = "0x4000016")]
		private static String[] s_posCurrencyFormats; //Field offset: 0x0
		[Token(Token = "0x4000017")]
		private static String[] s_negCurrencyFormats; //Field offset: 0x8
		[Token(Token = "0x4000018")]
		private static String[] s_posPercentFormats; //Field offset: 0x10
		[Token(Token = "0x4000019")]
		private static String[] s_negPercentFormats; //Field offset: 0x18
		[Token(Token = "0x400001A")]
		private static String[] s_negNumberFormats; //Field offset: 0x20
		[Token(Token = "0x400001B")]
		private static string s_posNumberFormat; //Field offset: 0x28

		[Address(RVA = "0x15323D8", Offset = "0x15323D8", Length = "0x6CC")]
		[Token(Token = "0x6000087")]
		private static Number() { }

		[Address(RVA = "0x1532294", Offset = "0x1532294", Length = "0x144")]
		[Token(Token = "0x6000085")]
		private static int FindSection(ReadOnlySpan<Char> format, int section) { }

		[Address(RVA = "0x153098C", Offset = "0x153098C", Length = "0x280")]
		[Token(Token = "0x600007C")]
		private static void FormatCurrency(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

		[Address(RVA = "0x1531F84", Offset = "0x1531F84", Length = "0x310")]
		[Token(Token = "0x6000081")]
		private static void FormatExponent(ref ValueStringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign) { }

		[Address(RVA = "0x1530C0C", Offset = "0x1530C0C", Length = "0x580")]
		[Token(Token = "0x600007E")]
		private static void FormatFixed(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, Int32[] groupDigits, string sDecimal, string sGroup) { }

		[Address(RVA = "0x1531634", Offset = "0x1531634", Length = "0x364")]
		[Token(Token = "0x6000082")]
		private static void FormatGeneral(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific) { }

		[Address(RVA = "0x153118C", Offset = "0x153118C", Length = "0x268")]
		[Token(Token = "0x600007F")]
		private static void FormatNumber(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

		[Address(RVA = "0x1531998", Offset = "0x1531998", Length = "0x280")]
		[Token(Token = "0x6000083")]
		private static void FormatPercent(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

		[Address(RVA = "0x15313F4", Offset = "0x15313F4", Length = "0x240")]
		[Token(Token = "0x6000080")]
		private static void FormatScientific(ref ValueStringBuilder sb, ref NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar) { }

		[Address(RVA = "0x1530848", Offset = "0x1530848", Length = "0x5C")]
		[Token(Token = "0x6000079")]
		internal static void Int32ToDecChars(Char* buffer, ref int index, uint value, int digits) { }

		[Address(RVA = "0x152FF74", Offset = "0x152FF74", Length = "0x18")]
		[Token(Token = "0x6000073")]
		private static bool IsWhite(char ch) { }

		[Address(RVA = "0x1530050", Offset = "0x1530050", Length = "0x5C")]
		[Token(Token = "0x6000075")]
		private static Char* MatchChars(Char* p, Char* pEnd, Char* str) { }

		[Address(RVA = "0x152FF8C", Offset = "0x152FF8C", Length = "0xC4")]
		[Token(Token = "0x6000074")]
		private static Char* MatchChars(Char* p, Char* pEnd, string str) { }

		[Address(RVA = "0x152E6B0", Offset = "0x152E6B0", Length = "0x594")]
		[Token(Token = "0x600007B")]
		internal static void NumberToString(ref ValueStringBuilder sb, ref NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal) { }

		[Address(RVA = "0x152EC44", Offset = "0x152EC44", Length = "0x11F4")]
		[Token(Token = "0x6000086")]
		internal static void NumberToStringFormat(ref ValueStringBuilder sb, ref NumberBuffer number, ReadOnlySpan<Char> format, NumberFormatInfo info) { }

		[Address(RVA = "0x152E56C", Offset = "0x152E56C", Length = "0x144")]
		[Token(Token = "0x600007A")]
		internal static char ParseFormatSpecifier(ReadOnlySpan<Char> format, out int digits) { }

		[Address(RVA = "0x15300AC", Offset = "0x15300AC", Length = "0x704")]
		[Token(Token = "0x6000076")]
		private static bool ParseNumber(ref Char* str, Char* strEnd, NumberStyles options, ref NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }

		[Address(RVA = "0x15308A4", Offset = "0x15308A4", Length = "0xE8")]
		[Token(Token = "0x6000084")]
		private static void RoundNumber(ref NumberBuffer number, int pos) { }

		[Address(RVA = "0x15307B0", Offset = "0x15307B0", Length = "0x98")]
		[Token(Token = "0x6000077")]
		private static bool TrailingZeros(ReadOnlySpan<Char> s, int index) { }

		[Address(RVA = "0x152FE38", Offset = "0x152FE38", Length = "0x13C")]
		[Token(Token = "0x6000078")]
		internal static bool TryStringToNumber(ReadOnlySpan<Char> str, NumberStyles options, ref NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }

		[Address(RVA = "0x1531C18", Offset = "0x1531C18", Length = "0x2C")]
		[Token(Token = "0x600007D")]
		private static int wcslen(Char* s) { }

	}


	[Address(RVA = "0x152E400", Offset = "0x152E400", Length = "0x140")]
	[Token(Token = "0x6000071")]
	internal static void FormatBigInteger(ref ValueStringBuilder sb, int precision, int scale, bool sign, ReadOnlySpan<Char> format, NumberFormatInfo numberFormatInfo, Char[] digits, int startIndex) { }

	[Address(RVA = "0x152C60C", Offset = "0x152C60C", Length = "0xE4")]
	[Token(Token = "0x6000072")]
	internal static bool TryStringToBigInteger(ReadOnlySpan<Char> s, NumberStyles styles, NumberFormatInfo numberFormatInfo, StringBuilder receiver, out int precision, out int scale, out bool sign) { }

}

