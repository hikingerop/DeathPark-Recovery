namespace System.Net;

[Token(Token = "0x20001D1")]
internal class IPAddressParser
{

	[Address(RVA = "0x174FFC8", Offset = "0x174FFC8", Length = "0xA0")]
	[Token(Token = "0x6000C14")]
	private static void AppendHex(ushort value, StringBuilder buffer) { }

	[Address(RVA = "0x174FDB4", Offset = "0x174FDB4", Length = "0x1E0")]
	[Token(Token = "0x6000C13")]
	private static void AppendSections(UInt16[] address, int fromInclusive, int toExclusive, StringBuilder buffer) { }

	[Address(RVA = "0x174FF94", Offset = "0x174FF94", Length = "0x34")]
	[Token(Token = "0x6000C15")]
	private static uint ExtractIPv4Address(UInt16[] address) { }

	[Address(RVA = "0x174FBDC", Offset = "0x174FBDC", Length = "0xB8")]
	[Token(Token = "0x6000C10")]
	private static void FormatIPv4AddressNumber(int number, Char* addressString, ref int offset) { }

	[Address(RVA = "0x174F014", Offset = "0x174F014", Length = "0x60")]
	[Token(Token = "0x6000C0B")]
	internal static string IPv4AddressToString(uint address) { }

	[Address(RVA = "0x174FB5C", Offset = "0x174FB5C", Length = "0x80")]
	[Token(Token = "0x6000C0C")]
	internal static void IPv4AddressToString(uint address, StringBuilder destination) { }

	[Address(RVA = "0x174FAC0", Offset = "0x174FAC0", Length = "0x9C")]
	[Token(Token = "0x6000C0D")]
	private static int IPv4AddressToStringHelper(uint address, Char* addressString) { }

	[Address(RVA = "0x174FA10", Offset = "0x174FA10", Length = "0xB0")]
	[Token(Token = "0x6000C11")]
	public static bool Ipv4StringToAddress(ReadOnlySpan<Char> ipSpan, out long address) { }

	[Address(RVA = "0x174F000", Offset = "0x174F000", Length = "0x14")]
	[Token(Token = "0x6000C0E")]
	internal static string IPv6AddressToString(UInt16[] address, uint scopeId) { }

	[Address(RVA = "0x174FC94", Offset = "0x174FC94", Length = "0x120")]
	[Token(Token = "0x6000C0F")]
	internal static StringBuilder IPv6AddressToStringHelper(UInt16[] address, uint scopeId) { }

	[Address(RVA = "0x174F89C", Offset = "0x174F89C", Length = "0x174")]
	[Token(Token = "0x6000C12")]
	public static bool Ipv6StringToAddress(ReadOnlySpan<Char> ipSpan, UInt16* numbers, int numbersLength, out uint scope) { }

	[Address(RVA = "0x174E8D0", Offset = "0x174E8D0", Length = "0x26C")]
	[Token(Token = "0x6000C0A")]
	internal static IPAddress Parse(ReadOnlySpan<Char> ipSpan, bool tryParse) { }

	[Address(RVA = "0x1750068", Offset = "0x1750068", Length = "0xC")]
	[Token(Token = "0x6000C16")]
	private static ushort Reverse(ushort number) { }

}

