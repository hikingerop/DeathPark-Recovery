namespace System;

[Token(Token = "0x2000072")]
internal static class IPv6AddressHelper
{

	[Address(RVA = "0x16D6894", Offset = "0x16D6894", Length = "0xEC")]
	[Token(Token = "0x6000197")]
	internal static ValueTuple<Int32, Int32> FindCompressionRange(ReadOnlySpan<UInt16> numbers) { }

	[Address(RVA = "0x16D7AF4", Offset = "0x16D7AF4", Length = "0x2D0")]
	[Token(Token = "0x600019D")]
	private static bool InternalIsValid(Char* name, int start, ref int end, bool validateStrictAddress) { }

	[Address(RVA = "0x16D7A14", Offset = "0x16D7A14", Length = "0xE0")]
	[Token(Token = "0x600019C")]
	private static bool IsLoopback(ReadOnlySpan<UInt16> numbers) { }

	[Address(RVA = "0x16D7DC4", Offset = "0x16D7DC4", Length = "0x8")]
	[Token(Token = "0x600019E")]
	internal static bool IsValid(Char* name, int start, ref int end) { }

	[Address(RVA = "0x16D6A50", Offset = "0x16D6A50", Length = "0x33C")]
	[Token(Token = "0x6000199")]
	internal static bool IsValidStrict(Char* name, int start, ref int end) { }

	[Address(RVA = "0x16D6D8C", Offset = "0x16D6D8C", Length = "0x50C")]
	[Token(Token = "0x600019A")]
	internal static void Parse(ReadOnlySpan<Char> address, UInt16* numbers, int start, ref string scopeId) { }

	[Address(RVA = "0x16D7298", Offset = "0x16D7298", Length = "0x77C")]
	[Token(Token = "0x600019B")]
	internal static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId) { }

	[Address(RVA = "0x16D6980", Offset = "0x16D6980", Length = "0xD0")]
	[Token(Token = "0x6000198")]
	internal static bool ShouldHaveIpv4Embedded(ReadOnlySpan<UInt16> numbers) { }

}

