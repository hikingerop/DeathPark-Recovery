namespace System.Text.RegularExpressions;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000BB")]
internal struct RegexWriter
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400036D")]
	private ValueListBuilder<Int32> _emitted; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400036E")]
	private ValueListBuilder<Int32> _intStack; //Field offset: 0x20
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400036F")]
	private readonly Dictionary<String, Int32> _stringHash; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000370")]
	private readonly List<String> _stringTable; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000371")]
	private Hashtable _caps; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000372")]
	private int _trackCount; //Field offset: 0x58

	[Address(RVA = "0x16FD36C", Offset = "0x16FD36C", Length = "0x144")]
	[Token(Token = "0x600046A")]
	private RegexWriter(Span<Int32> emittedSpan, Span<Int32> intStackSpan) { }

	[Address(RVA = "0x16FDB58", Offset = "0x16FDB58", Length = "0x54")]
	[Token(Token = "0x600046C")]
	public void Dispose() { }

	[Address(RVA = "0x16FE4D4", Offset = "0x16FE4D4", Length = "0x7C")]
	[Token(Token = "0x600046F")]
	private void Emit(int op) { }

	[Address(RVA = "0x16FDBAC", Offset = "0x16FDBAC", Length = "0x94")]
	[Token(Token = "0x6000470")]
	private void Emit(int op, int opd1) { }

	[Address(RVA = "0x16FE550", Offset = "0x16FE550", Length = "0xB4")]
	[Token(Token = "0x6000471")]
	private void Emit(int op, int opd1, int opd2) { }

	[Address(RVA = "0x16FDC40", Offset = "0x16FDC40", Length = "0x830")]
	[Token(Token = "0x6000474")]
	private void EmitFragment(int nodetype, RegexNode node, int curIndex) { }

	[Address(RVA = "0x16FE704", Offset = "0x16FE704", Length = "0x84")]
	[Token(Token = "0x6000473")]
	private int MapCapnum(int capnum) { }

	[Address(RVA = "0x16FE470", Offset = "0x16FE470", Length = "0x64")]
	[Token(Token = "0x600046E")]
	private void PatchJump(int offset, int jumpDest) { }

	[Address(RVA = "0x16FD684", Offset = "0x16FD684", Length = "0x4D4")]
	[Token(Token = "0x600046D")]
	public RegexCode RegexCodeFromRegexTree(RegexTree tree) { }

	[Address(RVA = "0x16FE604", Offset = "0x16FE604", Length = "0x100")]
	[Token(Token = "0x6000472")]
	private int StringCode(string str) { }

	[Address(RVA = "0x16FD4B0", Offset = "0x16FD4B0", Length = "0x1D4")]
	[Token(Token = "0x600046B")]
	public static RegexCode Write(RegexTree tree) { }

}

