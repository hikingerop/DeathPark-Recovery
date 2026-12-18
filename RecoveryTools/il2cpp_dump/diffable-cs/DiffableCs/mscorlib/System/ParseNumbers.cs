namespace System;

[Token(Token = "0x20000FA")]
internal static class ParseNumbers
{

	[Address(RVA = "0x12A7710", Offset = "0x12A7710", Length = "0xBC")]
	[Token(Token = "0x60008FF")]
	private static void EatWhiteSpace(ReadOnlySpan<Char> s, ref int i) { }

	[Address(RVA = "0x12A7D54", Offset = "0x12A7D54", Length = "0x1F0")]
	[Token(Token = "0x6000901")]
	private static int GrabInts(int radix, ReadOnlySpan<Char> s, ref int i, bool isUnsigned) { }

	[Address(RVA = "0x12A77CC", Offset = "0x12A77CC", Length = "0x1B8")]
	[Token(Token = "0x6000900")]
	private static long GrabLongs(int radix, ReadOnlySpan<Char> s, ref int i, bool isUnsigned) { }

	[Address(RVA = "0x12A7F44", Offset = "0x12A7F44", Length = "0x3D8")]
	[Token(Token = "0x60008FD")]
	public static string IntToString(int n, int radix, int width, char paddingChar, int flags) { }

	[Address(RVA = "0x12A887C", Offset = "0x12A887C", Length = "0x54")]
	[Token(Token = "0x6000906")]
	private static bool IsDigit(char c, int radix, out int result) { }

	[Address(RVA = "0x12A831C", Offset = "0x12A831C", Length = "0x440")]
	[Token(Token = "0x60008FE")]
	public static string LongToString(long n, int radix, int width, char paddingChar, int flags) { }

	[Address(RVA = "0x12A7984", Offset = "0x12A7984", Length = "0x18")]
	[Token(Token = "0x60008FB")]
	public static int StringToInt(ReadOnlySpan<Char> s, int radix, int flags) { }

	[Address(RVA = "0x12A799C", Offset = "0x12A799C", Length = "0x3B8")]
	[Token(Token = "0x60008FC")]
	public static int StringToInt(ReadOnlySpan<Char> s, int radix, int flags, ref int currPos) { }

	[Address(RVA = "0x12A7398", Offset = "0x12A7398", Length = "0x18")]
	[Token(Token = "0x60008F9")]
	public static long StringToLong(ReadOnlySpan<Char> s, int radix, int flags) { }

	[Address(RVA = "0x12A73B0", Offset = "0x12A73B0", Length = "0x360")]
	[Token(Token = "0x60008FA")]
	public static long StringToLong(ReadOnlySpan<Char> s, int radix, int flags, ref int currPos) { }

	[Address(RVA = "0x12A87EC", Offset = "0x12A87EC", Length = "0x48")]
	[Token(Token = "0x6000902")]
	private static void ThrowOverflowInt32Exception() { }

	[Address(RVA = "0x12A875C", Offset = "0x12A875C", Length = "0x48")]
	[Token(Token = "0x6000903")]
	private static void ThrowOverflowInt64Exception() { }

	[Address(RVA = "0x12A8834", Offset = "0x12A8834", Length = "0x48")]
	[Token(Token = "0x6000904")]
	private static void ThrowOverflowUInt32Exception() { }

	[Address(RVA = "0x12A87A4", Offset = "0x12A87A4", Length = "0x48")]
	[Token(Token = "0x6000905")]
	private static void ThrowOverflowUInt64Exception() { }

}

