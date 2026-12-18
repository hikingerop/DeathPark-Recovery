namespace System.Text.RegularExpressions;

[Token(Token = "0x20000A9")]
internal sealed class RegexBoyerMoore
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B4")]
	public readonly Int32[] Positive; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002B5")]
	public readonly Int32[] NegativeASCII; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002B6")]
	public readonly Int32[][] NegativeUnicode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002B7")]
	public readonly string Pattern; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002B8")]
	public readonly int LowASCII; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40002B9")]
	public readonly int HighASCII; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002BA")]
	public readonly bool RightToLeft; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40002BB")]
	public readonly bool CaseInsensitive; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002BC")]
	private readonly CultureInfo _culture; //Field offset: 0x40

	[Address(RVA = "0x16EAB1C", Offset = "0x16EAB1C", Length = "0x4A0")]
	[Token(Token = "0x600036C")]
	public RegexBoyerMoore(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture) { }

	[Address(RVA = "0x16EB0DC", Offset = "0x16EB0DC", Length = "0x6C")]
	[Token(Token = "0x600036E")]
	public bool IsMatch(string text, int index, int beglimit, int endlimit) { }

	[Address(RVA = "0x16EAFBC", Offset = "0x16EAFBC", Length = "0x120")]
	[Token(Token = "0x600036D")]
	private bool MatchPattern(string text, int index) { }

	[Address(RVA = "0x16EB148", Offset = "0x16EB148", Length = "0x2FC")]
	[Token(Token = "0x600036F")]
	public int Scan(string text, int index, int beglimit, int endlimit) { }

}

