namespace System.Numerics;

[Token(Token = "0x2000006")]
internal static class BigNumber
{
	[Token(Token = "0x2000007")]
	private struct BigNumberBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000010")]
		public StringBuilder digits; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000011")]
		public int precision; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000012")]
		public int scale; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000013")]
		public bool sign; //Field offset: 0x10

		[Address(RVA = "0x152C5B0", Offset = "0x152C5B0", Length = "0x5C")]
		[Token(Token = "0x6000067")]
		public static BigNumberBuffer Create() { }

	}


	[Address(RVA = "0x1528DE4", Offset = "0x1528DE4", Length = "0xAC")]
	[Token(Token = "0x6000065")]
	internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info) { }

	[Address(RVA = "0x152D7F8", Offset = "0x152D7F8", Length = "0xC08")]
	[Token(Token = "0x6000066")]
	private static string FormatBigInteger(bool targetSpan, BigInteger value, string formatString, ReadOnlySpan<Char> formatSpan, NumberFormatInfo info, Span<Char> destination, out int charsWritten, out bool spanSuccess) { }

	[Address(RVA = "0x152CC90", Offset = "0x152CC90", Length = "0x6D8")]
	[Token(Token = "0x6000064")]
	private static string FormatBigIntegerToHex(bool targetSpan, BigInteger value, char format, int digits, NumberFormatInfo info, Span<Char> destination, out int charsWritten, out bool spanSuccess) { }

	[Address(RVA = "0x152C6F0", Offset = "0x152C6F0", Length = "0x1AC")]
	[Token(Token = "0x6000061")]
	private static bool HexNumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value) { }

	[Address(RVA = "0x152C89C", Offset = "0x152C89C", Length = "0x1C8")]
	[Token(Token = "0x6000062")]
	private static bool NumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value) { }

	[Address(RVA = "0x1528150", Offset = "0x1528150", Length = "0xAC")]
	[Token(Token = "0x600005F")]
	internal static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x152CA64", Offset = "0x152CA64", Length = "0x13C")]
	[Token(Token = "0x6000060")]
	internal static BigInteger ParseBigInteger(ReadOnlySpan<Char> value, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x152CBA0", Offset = "0x152CBA0", Length = "0xF0")]
	[Token(Token = "0x6000063")]
	internal static char ParseFormatSpecifier(ReadOnlySpan<Char> format, out int digits) { }

	[Address(RVA = "0x152C468", Offset = "0x152C468", Length = "0x148")]
	[Token(Token = "0x600005E")]
	internal static bool TryParseBigInteger(ReadOnlySpan<Char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result) { }

	[Address(RVA = "0x152C378", Offset = "0x152C378", Length = "0xF0")]
	[Token(Token = "0x600005D")]
	internal static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e) { }

}

