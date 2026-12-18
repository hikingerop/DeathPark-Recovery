namespace System;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000B9")]
internal struct __DTString
{
	[Token(Token = "0x40002AC")]
	private static readonly Char[] WhiteSpaceChecks; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A7")]
	internal ReadOnlySpan<Char> Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A8")]
	internal int Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002A9")]
	internal char m_current; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002AA")]
	private CompareInfo m_info; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002AB")]
	private bool m_checkDigitToken; //Field offset: 0x20

	[Token(Token = "0x17000081")]
	internal CompareInfo CompareInfo
	{
		[Address(RVA = "0x128D628", Offset = "0x128D628", Length = "0x8")]
		[Token(Token = "0x60006E1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000080")]
	internal int Length
	{
		[Address(RVA = "0x128D49C", Offset = "0x128D49C", Length = "0x3C")]
		[Token(Token = "0x60006DE")]
		internal get { } //Length: 60
	}

	[Address(RVA = "0x128F2E8", Offset = "0x128F2E8", Length = "0x94")]
	[Token(Token = "0x60006F7")]
	private static __DTString() { }

	[Address(RVA = "0x128D4D8", Offset = "0x128D4D8", Length = "0x8C")]
	[Token(Token = "0x60006DF")]
	internal __DTString(ReadOnlySpan<Char> str, DateTimeFormatInfo dtfi, bool checkDigitToken) { }

	[Address(RVA = "0x128D564", Offset = "0x128D564", Length = "0xC4")]
	[Token(Token = "0x60006E0")]
	internal __DTString(ReadOnlySpan<Char> str, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x128D75C", Offset = "0x128D75C", Length = "0xB8")]
	[Token(Token = "0x60006E4")]
	internal bool Advance(int count) { }

	[Address(RVA = "0x128D6DC", Offset = "0x128D6DC", Length = "0x80")]
	[Token(Token = "0x60006E3")]
	internal bool AtEnd() { }

	[Address(RVA = "0x128F238", Offset = "0x128F238", Length = "0xB0")]
	[Token(Token = "0x60006F6")]
	internal void ConsumeSubString(DTSubString sub) { }

	[Address(RVA = "0x128D628", Offset = "0x128D628", Length = "0x8")]
	[Token(Token = "0x60006E1")]
	internal CompareInfo get_CompareInfo() { }

	[Address(RVA = "0x128D49C", Offset = "0x128D49C", Length = "0x3C")]
	[Token(Token = "0x60006DE")]
	internal int get_Length() { }

	[Address(RVA = "0x128E8E8", Offset = "0x128E8E8", Length = "0x24")]
	[Token(Token = "0x60006EE")]
	internal char GetChar() { }

	[Address(RVA = "0x128E90C", Offset = "0x128E90C", Length = "0x28")]
	[Token(Token = "0x60006EF")]
	internal int GetDigit() { }

	[Address(RVA = "0x128D630", Offset = "0x128D630", Length = "0xAC")]
	[Token(Token = "0x60006E2")]
	internal bool GetNext() { }

	[Address(RVA = "0x128E80C", Offset = "0x128E80C", Length = "0xDC")]
	[Token(Token = "0x60006ED")]
	internal bool GetNextDigit() { }

	[Address(RVA = "0x128D814", Offset = "0x128D814", Length = "0x330")]
	[Token(Token = "0x60006E5")]
	internal void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x128E730", Offset = "0x128E730", Length = "0xDC")]
	[Token(Token = "0x60006EC")]
	internal int GetRepeatCount() { }

	[Address(RVA = "0x128DB44", Offset = "0x128DB44", Length = "0x104")]
	[Token(Token = "0x60006E6")]
	internal TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator) { }

	[Address(RVA = "0x128F0C0", Offset = "0x128F0C0", Length = "0x178")]
	[Token(Token = "0x60006F5")]
	internal DTSubString GetSubString() { }

	[Address(RVA = "0x128E3DC", Offset = "0x128E3DC", Length = "0x184")]
	[Token(Token = "0x60006E9")]
	internal bool Match(string str) { }

	[Address(RVA = "0x128E560", Offset = "0x128E560", Length = "0xD4")]
	[Token(Token = "0x60006EA")]
	internal bool Match(char ch) { }

	[Address(RVA = "0x128E634", Offset = "0x128E634", Length = "0xFC")]
	[Token(Token = "0x60006EB")]
	internal int MatchLongestWords(String[] words, ref int maxMatchStrLen) { }

	[Address(RVA = "0x128DDA4", Offset = "0x128DDA4", Length = "0x158")]
	[Token(Token = "0x60006E7")]
	internal bool MatchSpecifiedWord(string target) { }

	[Address(RVA = "0x128DEFC", Offset = "0x128DEFC", Length = "0x4E0")]
	[Token(Token = "0x60006E8")]
	internal bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength) { }

	[Address(RVA = "0x128EDE4", Offset = "0x128EDE4", Length = "0x2DC")]
	[Token(Token = "0x60006F4")]
	internal void RemoveLeadingInQuoteSpaces() { }

	[Address(RVA = "0x128EB8C", Offset = "0x128EB8C", Length = "0x258")]
	[Token(Token = "0x60006F3")]
	internal void RemoveTrailingInQuoteSpaces() { }

	[Address(RVA = "0x128DC48", Offset = "0x128DC48", Length = "0x15C")]
	[Token(Token = "0x60006F1")]
	internal bool SkipWhiteSpaceCurrent() { }

	[Address(RVA = "0x128E934", Offset = "0x128E934", Length = "0xEC")]
	[Token(Token = "0x60006F0")]
	internal void SkipWhiteSpaces() { }

	[Address(RVA = "0x128EA20", Offset = "0x128EA20", Length = "0x16C")]
	[Token(Token = "0x60006F2")]
	internal void TrimTail() { }

}

