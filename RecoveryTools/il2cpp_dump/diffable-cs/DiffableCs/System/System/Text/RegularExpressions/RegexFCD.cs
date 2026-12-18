namespace System.Text.RegularExpressions;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000AF")]
internal struct RegexFCD
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000310")]
	private readonly List<RegexFC> _fcStack; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000311")]
	private ValueListBuilder<Int32> _intStack; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000312")]
	private bool _skipAllChildren; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000313")]
	private bool _skipchild; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000314")]
	private bool _failed; //Field offset: 0x2A

	[Address(RVA = "0x16F1A38", Offset = "0x16F1A38", Length = "0xD4")]
	[Token(Token = "0x600039E")]
	private RegexFCD(Span<Int32> intStack) { }

	[Address(RVA = "0x16F23B8", Offset = "0x16F23B8", Length = "0xA0")]
	[Token(Token = "0x60003A2")]
	private static int AnchorFromType(int type) { }

	[Address(RVA = "0x16F2258", Offset = "0x16F2258", Length = "0x160")]
	[Token(Token = "0x60003A1")]
	public static int Anchors(RegexTree tree) { }

	[Address(RVA = "0x16F2788", Offset = "0x16F2788", Length = "0x420")]
	[Token(Token = "0x60003AD")]
	private void CalculateFC(int NodeType, RegexNode node, int CurIndex) { }

	[Address(RVA = "0x16F1EB4", Offset = "0x16F1EB4", Length = "0x48")]
	[Token(Token = "0x60003AA")]
	public void Dispose() { }

	[Address(RVA = "0x16F264C", Offset = "0x16F264C", Length = "0x50")]
	[Token(Token = "0x60003A7")]
	private bool FCIsEmpty() { }

	[Address(RVA = "0x16F1B0C", Offset = "0x16F1B0C", Length = "0x210")]
	[Token(Token = "0x600039F")]
	public static Nullable<RegexPrefix> FirstChars(RegexTree t) { }

	[Address(RVA = "0x16F24B8", Offset = "0x16F24B8", Length = "0x44")]
	[Token(Token = "0x60003A4")]
	private bool IntIsEmpty() { }

	[Address(RVA = "0x16F269C", Offset = "0x16F269C", Length = "0x7C")]
	[Token(Token = "0x60003A8")]
	private RegexFC PopFC() { }

	[Address(RVA = "0x16F24FC", Offset = "0x16F24FC", Length = "0xF8")]
	[Token(Token = "0x60003A5")]
	private int PopInt() { }

	[Address(RVA = "0x16F1F2C", Offset = "0x16F1F2C", Length = "0x274")]
	[Token(Token = "0x60003A0")]
	public static RegexPrefix Prefix(RegexTree tree) { }

	[Address(RVA = "0x16F25F4", Offset = "0x16F25F4", Length = "0x58")]
	[Token(Token = "0x60003A6")]
	private void PushFC(RegexFC fc) { }

	[Address(RVA = "0x16F2458", Offset = "0x16F2458", Length = "0x60")]
	[Token(Token = "0x60003A3")]
	private void PushInt(int i) { }

	[Address(RVA = "0x16F1D1C", Offset = "0x16F1D1C", Length = "0x198")]
	[Token(Token = "0x60003AB")]
	private RegexFC RegexFCFromRegexTree(RegexTree tree) { }

	[Address(RVA = "0x16F2BA8", Offset = "0x16F2BA8", Length = "0xC")]
	[Token(Token = "0x60003AC")]
	private void SkipChild() { }

	[Address(RVA = "0x16F2718", Offset = "0x16F2718", Length = "0x70")]
	[Token(Token = "0x60003A9")]
	private RegexFC TopFC() { }

}

