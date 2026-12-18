namespace System;

[Token(Token = "0x2000071")]
internal static class IPv4AddressHelper
{

	[Address(RVA = "0x1437E4C", Offset = "0x1437E4C", Length = "0x30")]
	[Token(Token = "0x6000191")]
	internal static bool IsValid(Char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme) { }

	[Address(RVA = "0x1437E7C", Offset = "0x1437E7C", Length = "0x168")]
	[Token(Token = "0x6000193")]
	internal static bool IsValidCanonical(Char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile) { }

	[Address(RVA = "0x14385F0", Offset = "0x14385F0", Length = "0x6C")]
	[Token(Token = "0x6000196")]
	private static bool Parse(string name, Byte* numbers, int start, int end) { }

	[Address(RVA = "0x1437DBC", Offset = "0x1437DBC", Length = "0x90")]
	[Token(Token = "0x6000192")]
	private static bool ParseCanonical(ReadOnlySpan<Char> name, Byte* numbers, int start, int end) { }

	[Address(RVA = "0x14382A8", Offset = "0x14382A8", Length = "0x348")]
	[Token(Token = "0x6000195")]
	internal static string ParseCanonicalName(string str, int start, int end, ref bool isLoopback) { }

	[Address(RVA = "0x1437D8C", Offset = "0x1437D8C", Length = "0x30")]
	[Token(Token = "0x6000190")]
	internal static int ParseHostNumber(ReadOnlySpan<Char> str, int start, int end) { }

	[Address(RVA = "0x1437FE4", Offset = "0x1437FE4", Length = "0x2C4")]
	[Token(Token = "0x6000194")]
	internal static long ParseNonCanonical(Char* name, int start, ref int end, bool notImplicitFile) { }

}

