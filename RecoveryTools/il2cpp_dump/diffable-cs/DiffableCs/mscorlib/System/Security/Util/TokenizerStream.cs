namespace System.Security.Util;

[Token(Token = "0x20002B5")]
internal sealed class TokenizerStream
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BAC")]
	private int m_countTokens; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BAD")]
	private TokenizerShortBlock m_headTokens; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BAE")]
	private TokenizerShortBlock m_lastTokens; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BAF")]
	private TokenizerShortBlock m_currentTokens; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BB0")]
	private int m_indexTokens; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BB1")]
	private TokenizerStringBlock m_headStrings; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BB2")]
	private TokenizerStringBlock m_currentStrings; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BB3")]
	private int m_indexStrings; //Field offset: 0x48

	[Address(RVA = "0x1168A04", Offset = "0x1168A04", Length = "0xA4")]
	[Token(Token = "0x6001750")]
	internal TokenizerStream() { }

	[Address(RVA = "0x1168E80", Offset = "0x1168E80", Length = "0xC8")]
	[Token(Token = "0x6001752")]
	internal void AddString(string str) { }

	[Address(RVA = "0x1168D88", Offset = "0x1168D88", Length = "0xE4")]
	[Token(Token = "0x6001751")]
	internal void AddToken(short token) { }

	[Address(RVA = "0x1168AC4", Offset = "0x1168AC4", Length = "0x70")]
	[Token(Token = "0x6001754")]
	internal short GetNextFullToken() { }

	[Address(RVA = "0x1167A94", Offset = "0x1167A94", Length = "0x6C")]
	[Token(Token = "0x6001756")]
	internal string GetNextString() { }

	[Address(RVA = "0x1167A08", Offset = "0x1167A08", Length = "0x14")]
	[Token(Token = "0x6001755")]
	internal short GetNextToken() { }

	[Address(RVA = "0x116923C", Offset = "0x116923C", Length = "0x8")]
	[Token(Token = "0x6001759")]
	internal int GetTokenCount() { }

	[Address(RVA = "0x1168490", Offset = "0x1168490", Length = "0x60")]
	[Token(Token = "0x600175A")]
	internal void GoToPosition(int position) { }

	[Address(RVA = "0x1168AA8", Offset = "0x1168AA8", Length = "0x1C")]
	[Token(Token = "0x6001753")]
	internal void Reset() { }

	[Address(RVA = "0x1167A20", Offset = "0x1167A20", Length = "0x74")]
	[Token(Token = "0x6001758")]
	internal void TagLastToken(short tag) { }

	[Address(RVA = "0x1167A1C", Offset = "0x1167A1C", Length = "0x4")]
	[Token(Token = "0x6001757")]
	internal void ThrowAwayNextString() { }

}

