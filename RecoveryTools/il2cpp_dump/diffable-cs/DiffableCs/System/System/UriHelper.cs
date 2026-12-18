namespace System;

[Token(Token = "0x2000085")]
internal static class UriHelper
{
	[Token(Token = "0x4000210")]
	private static readonly Char[] HexUpperChars; //Field offset: 0x0

	[Address(RVA = "0x16DBB2C", Offset = "0x16DBB2C", Length = "0x94")]
	[Token(Token = "0x6000248")]
	private static UriHelper() { }

	[Address(RVA = "0x16DACA0", Offset = "0x16DACA0", Length = "0x130")]
	[Token(Token = "0x600023E")]
	private static Char[] EnsureDestinationSize(Char* pStr, Char[] dest, int currentInputPos, short charsToAdd, short minReallocateChars, ref int destPos, int prevInputPos) { }

	[Address(RVA = "0x16DA404", Offset = "0x16DA404", Length = "0x108")]
	[Token(Token = "0x6000242")]
	internal static void EscapeAsciiChar(char ch, Char[] to, ref int pos) { }

	[Address(RVA = "0x16D9E48", Offset = "0x16D9E48", Length = "0x78")]
	[Token(Token = "0x6000243")]
	internal static char EscapedAscii(char digit, char next) { }

	[Address(RVA = "0x16DA6F8", Offset = "0x16DA6F8", Length = "0x5A8")]
	[Token(Token = "0x600023D")]
	internal static Char[] EscapeString(string input, int start, int end, Char[] dest, ref int destPos, bool isUriString, char force1, char force2, char rsvd) { }

	[Address(RVA = "0x16DBA90", Offset = "0x16DBA90", Length = "0x9C")]
	[Token(Token = "0x6000247")]
	internal static bool Is3986Unreserved(char c) { }

	[Address(RVA = "0x16D9EC0", Offset = "0x16D9EC0", Length = "0x88")]
	[Token(Token = "0x6000244")]
	internal static bool IsNotSafeForUnescape(char ch) { }

	[Address(RVA = "0x16DAEB0", Offset = "0x16DAEB0", Length = "0x100")]
	[Token(Token = "0x6000245")]
	private static bool IsReservedUnreservedOrHash(char c) { }

	[Address(RVA = "0x16DADD0", Offset = "0x16DADD0", Length = "0xE0")]
	[Token(Token = "0x6000246")]
	internal static bool IsUnreserved(char c) { }

	[Address(RVA = "0x16D9F48", Offset = "0x16D9F48", Length = "0x4BC")]
	[Token(Token = "0x6000241")]
	internal static void MatchUTF8Sequence(Char* pDest, Char[] dest, ref int destOffset, Char[] unescapedChars, int charCount, Byte[] bytes, int byteCount, bool isQuery, bool iriParsing) { }

	[Address(RVA = "0x16DA534", Offset = "0x16DA534", Length = "0x1C4")]
	[Token(Token = "0x600023C")]
	internal static bool TestForSubPath(Char* pMe, ushort meLength, Char* pShe, ushort sheLength, bool ignoreCase) { }

	[Address(RVA = "0x16DAFB0", Offset = "0x16DAFB0", Length = "0xE0")]
	[Token(Token = "0x600023F")]
	internal static Char[] UnescapeString(string input, int start, int end, Char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

	[Address(RVA = "0x16DB090", Offset = "0x16DB090", Length = "0x9A0")]
	[Token(Token = "0x6000240")]
	internal static Char[] UnescapeString(Char* pStr, int start, int end, Char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

}

