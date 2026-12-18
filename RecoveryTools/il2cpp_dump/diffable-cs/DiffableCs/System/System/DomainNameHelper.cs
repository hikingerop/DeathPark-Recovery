namespace System;

[Token(Token = "0x200008A")]
internal class DomainNameHelper
{

	[Address(RVA = "0x16DD1C0", Offset = "0x16DD1C0", Length = "0x290")]
	[Token(Token = "0x6000266")]
	internal static string IdnEquivalent(Char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

	[Address(RVA = "0x16DD450", Offset = "0x16DD450", Length = "0x1F4")]
	[Token(Token = "0x6000267")]
	internal static string IdnEquivalent(Char* hostname, int start, int end, ref bool allAscii, ref string bidiStrippedHost) { }

	[Address(RVA = "0x16DCF4C", Offset = "0x16DCF4C", Length = "0x3C")]
	[Token(Token = "0x600026C")]
	private static bool IsASCIILetterOrDigit(char character, ref bool notCanonical) { }

	[Address(RVA = "0x16DD690", Offset = "0x16DD690", Length = "0x98")]
	[Token(Token = "0x6000268")]
	private static bool IsIdnAce(string input, int index) { }

	[Address(RVA = "0x16DD644", Offset = "0x16DD644", Length = "0x4C")]
	[Token(Token = "0x6000269")]
	private static bool IsIdnAce(Char* input, int index) { }

	[Address(RVA = "0x16DCDD8", Offset = "0x16DCDD8", Length = "0x174")]
	[Token(Token = "0x6000264")]
	internal static bool IsValid(Char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	[Address(RVA = "0x16DCFD4", Offset = "0x16DCFD4", Length = "0x1EC")]
	[Token(Token = "0x6000265")]
	internal static bool IsValidByIri(Char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	[Address(RVA = "0x16DCF88", Offset = "0x16DCF88", Length = "0x4C")]
	[Token(Token = "0x600026D")]
	private static bool IsValidDomainLabelCharacter(char character, ref bool notCanonical) { }

	[Address(RVA = "0x16DCC38", Offset = "0x16DCC38", Length = "0x1A0")]
	[Token(Token = "0x6000263")]
	internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback) { }

	[Address(RVA = "0x16DD728", Offset = "0x16DD728", Length = "0x120")]
	[Token(Token = "0x600026A")]
	internal static string UnicodeEquivalent(string idnHost, Char* hostname, int start, int end) { }

	[Address(RVA = "0x16DD848", Offset = "0x16DD848", Length = "0x49C")]
	[Token(Token = "0x600026B")]
	internal static string UnicodeEquivalent(Char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

}

