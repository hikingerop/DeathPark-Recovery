namespace System.Text.RegularExpressions;

[Token(Token = "0x20000A0")]
public class Match : Group
{
	[CompilerGenerated]
	[Token(Token = "0x4000281")]
	private static readonly Match <Empty>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000278")]
	internal GroupCollection _groupcoll; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000279")]
	internal Regex _regex; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400027A")]
	internal int _textbeg; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400027B")]
	internal int _textpos; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400027C")]
	internal int _textend; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400027D")]
	internal int _textstart; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400027E")]
	internal Int32[][] _matches; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400027F")]
	internal Int32[] _matchcount; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000280")]
	internal bool _balancing; //Field offset: 0x70

	[Token(Token = "0x170000A0")]
	public static Match Empty
	{
		[Address(RVA = "0x16E6A7C", Offset = "0x16E6A7C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000302")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000A1")]
	public override GroupCollection Groups
	{
		[Address(RVA = "0x16E6B30", Offset = "0x16E6B30", Length = "0x68")]
		[Token(Token = "0x6000304")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x16E75F4", Offset = "0x16E75F4", Length = "0x84")]
	[Token(Token = "0x600030F")]
	private static Match() { }

	[Address(RVA = "0x16E6930", Offset = "0x16E6930", Length = "0x14C")]
	[Token(Token = "0x6000301")]
	internal Match(Regex regex, int capcount, string text, int begpos, int len, int startpos) { }

	[Address(RVA = "0x16E7678", Offset = "0x16E7678", Length = "0x38")]
	[Token(Token = "0x6000310")]
	internal Match() { }

	[Address(RVA = "0x16E7004", Offset = "0x16E7004", Length = "0x1DC")]
	[Token(Token = "0x6000308")]
	internal override void AddMatch(int cap, int start, int len) { }

	[Address(RVA = "0x16E71E0", Offset = "0x16E71E0", Length = "0xD8")]
	[Token(Token = "0x6000309")]
	internal override void BalanceMatch(int cap) { }

	[Address(RVA = "0x16E6A7C", Offset = "0x16E6A7C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000302")]
	public static Match get_Empty() { }

	[Address(RVA = "0x16E6B30", Offset = "0x16E6B30", Length = "0x68")]
	[Token(Token = "0x6000304")]
	public override GroupCollection get_Groups() { }

	[Address(RVA = "0x16E6E70", Offset = "0x16E6E70", Length = "0x170")]
	[Token(Token = "0x6000306")]
	internal override ReadOnlySpan<Char> GroupToStringImpl(int groupnum) { }

	[Address(RVA = "0x16E72F0", Offset = "0x16E72F0", Length = "0x90")]
	[Token(Token = "0x600030B")]
	internal override bool IsMatched(int cap) { }

	[Address(RVA = "0x16E6FE0", Offset = "0x16E6FE0", Length = "0x24")]
	[Token(Token = "0x6000307")]
	internal ReadOnlySpan<Char> LastGroupToStringImpl() { }

	[Address(RVA = "0x16E7380", Offset = "0x16E7380", Length = "0x8C")]
	[Token(Token = "0x600030C")]
	internal override int MatchIndex(int cap) { }

	[Address(RVA = "0x16E740C", Offset = "0x16E740C", Length = "0x8C")]
	[Token(Token = "0x600030D")]
	internal override int MatchLength(int cap) { }

	[Address(RVA = "0x16E6B98", Offset = "0x16E6B98", Length = "0x30")]
	[Token(Token = "0x6000305")]
	public Match NextMatch() { }

	[Address(RVA = "0x16E72B8", Offset = "0x16E72B8", Length = "0x38")]
	[Token(Token = "0x600030A")]
	internal override void RemoveMatch(int cap) { }

	[Address(RVA = "0x16E6AD4", Offset = "0x16E6AD4", Length = "0x5C")]
	[Token(Token = "0x6000303")]
	internal override void Reset(Regex regex, string text, int textbeg, int textend, int textstart) { }

	[Address(RVA = "0x16E7498", Offset = "0x16E7498", Length = "0x15C")]
	[Token(Token = "0x600030E")]
	internal override void Tidy(int textpos) { }

}

