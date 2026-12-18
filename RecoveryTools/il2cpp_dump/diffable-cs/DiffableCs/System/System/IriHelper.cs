namespace System;

[Token(Token = "0x2000077")]
internal static class IriHelper
{

	[Address(RVA = "0x16D8E58", Offset = "0x16D8E58", Length = "0x58")]
	[Token(Token = "0x60001B5")]
	internal static bool CheckIriUnicodeRange(char unicode, bool isQuery) { }

	[Address(RVA = "0x16D8EB0", Offset = "0x16D8EB0", Length = "0x61C")]
	[Token(Token = "0x60001B6")]
	internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, ref bool surrogatePair, bool isQuery) { }

	[Address(RVA = "0x16D94CC", Offset = "0x16D94CC", Length = "0x144")]
	[Token(Token = "0x60001B7")]
	internal static bool CheckIsReserved(char ch, UriComponents component) { }

	[Address(RVA = "0x16D9610", Offset = "0x16D9610", Length = "0x838")]
	[Token(Token = "0x60001B8")]
	internal static string EscapeUnescapeIri(Char* pInput, int start, int end, UriComponents component) { }

}

