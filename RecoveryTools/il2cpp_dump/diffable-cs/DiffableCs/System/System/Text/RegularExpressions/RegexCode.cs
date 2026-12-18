namespace System.Text.RegularExpressions;

[Token(Token = "0x20000AE")]
internal sealed class RegexCode
{
	[Token(Token = "0x40002D7")]
	public const int Onerep = 0; //Field offset: 0x0
	[Token(Token = "0x40002F1")]
	public const int Nullcount = 26; //Field offset: 0x0
	[Token(Token = "0x40002F2")]
	public const int Setcount = 27; //Field offset: 0x0
	[Token(Token = "0x40002F4")]
	public const int Lazybranchcount = 29; //Field offset: 0x0
	[Token(Token = "0x40002F5")]
	public const int Nullmark = 30; //Field offset: 0x0
	[Token(Token = "0x40002F6")]
	public const int Setmark = 31; //Field offset: 0x0
	[Token(Token = "0x40002F7")]
	public const int Capturemark = 32; //Field offset: 0x0
	[Token(Token = "0x40002F8")]
	public const int Getmark = 33; //Field offset: 0x0
	[Token(Token = "0x40002F9")]
	public const int Setjump = 34; //Field offset: 0x0
	[Token(Token = "0x40002FA")]
	public const int Backjump = 35; //Field offset: 0x0
	[Token(Token = "0x40002FB")]
	public const int Forejump = 36; //Field offset: 0x0
	[Token(Token = "0x40002FC")]
	public const int Testref = 37; //Field offset: 0x0
	[Token(Token = "0x40002FD")]
	public const int Goto = 38; //Field offset: 0x0
	[Token(Token = "0x40002FE")]
	public const int Prune = 39; //Field offset: 0x0
	[Token(Token = "0x40002FF")]
	public const int Stop = 40; //Field offset: 0x0
	[Token(Token = "0x4000300")]
	public const int ECMABoundary = 41; //Field offset: 0x0
	[Token(Token = "0x4000301")]
	public const int NonECMABoundary = 42; //Field offset: 0x0
	[Token(Token = "0x4000302")]
	public const int Mask = 63; //Field offset: 0x0
	[Token(Token = "0x4000303")]
	public const int Rtl = 64; //Field offset: 0x0
	[Token(Token = "0x4000304")]
	public const int Back = 128; //Field offset: 0x0
	[Token(Token = "0x4000305")]
	public const int Back2 = 256; //Field offset: 0x0
	[Token(Token = "0x4000306")]
	public const int Ci = 512; //Field offset: 0x0
	[Token(Token = "0x40002F0")]
	public const int Lazybranchmark = 25; //Field offset: 0x0
	[Token(Token = "0x40002EF")]
	public const int Branchmark = 24; //Field offset: 0x0
	[Token(Token = "0x40002F3")]
	public const int Branchcount = 28; //Field offset: 0x0
	[Token(Token = "0x40002ED")]
	public const int Nothing = 22; //Field offset: 0x0
	[Token(Token = "0x40002D8")]
	public const int Notonerep = 1; //Field offset: 0x0
	[Token(Token = "0x40002D9")]
	public const int Setrep = 2; //Field offset: 0x0
	[Token(Token = "0x40002DA")]
	public const int Oneloop = 3; //Field offset: 0x0
	[Token(Token = "0x40002DB")]
	public const int Notoneloop = 4; //Field offset: 0x0
	[Token(Token = "0x40002DC")]
	public const int Setloop = 5; //Field offset: 0x0
	[Token(Token = "0x40002DD")]
	public const int Onelazy = 6; //Field offset: 0x0
	[Token(Token = "0x40002DE")]
	public const int Notonelazy = 7; //Field offset: 0x0
	[Token(Token = "0x40002EE")]
	public const int Lazybranch = 23; //Field offset: 0x0
	[Token(Token = "0x40002E0")]
	public const int One = 9; //Field offset: 0x0
	[Token(Token = "0x40002E1")]
	public const int Notone = 10; //Field offset: 0x0
	[Token(Token = "0x40002E2")]
	public const int Set = 11; //Field offset: 0x0
	[Token(Token = "0x40002DF")]
	public const int Setlazy = 8; //Field offset: 0x0
	[Token(Token = "0x40002E4")]
	public const int Ref = 13; //Field offset: 0x0
	[Token(Token = "0x40002E3")]
	public const int Multi = 12; //Field offset: 0x0
	[Token(Token = "0x40002EB")]
	public const int EndZ = 20; //Field offset: 0x0
	[Token(Token = "0x40002EA")]
	public const int Start = 19; //Field offset: 0x0
	[Token(Token = "0x40002E9")]
	public const int Beginning = 18; //Field offset: 0x0
	[Token(Token = "0x40002EC")]
	public const int End = 21; //Field offset: 0x0
	[Token(Token = "0x40002E7")]
	public const int Boundary = 16; //Field offset: 0x0
	[Token(Token = "0x40002E6")]
	public const int Eol = 15; //Field offset: 0x0
	[Token(Token = "0x40002E5")]
	public const int Bol = 14; //Field offset: 0x0
	[Token(Token = "0x40002E8")]
	public const int Nonboundary = 17; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000307")]
	public readonly Int32[] Codes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000308")]
	public readonly String[] Strings; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000309")]
	public readonly int TrackCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400030A")]
	public readonly Hashtable Caps; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400030B")]
	public readonly int CapSize; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400030C")]
	public readonly Nullable<RegexPrefix> FCPrefix; //Field offset: 0x38
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400030D")]
	public readonly RegexBoyerMoore BMPrefix; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400030E")]
	public readonly int Anchors; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400030F")]
	public readonly bool RightToLeft; //Field offset: 0x5C

	[Address(RVA = "0x16F1950", Offset = "0x16F1950", Length = "0xD0")]
	[Token(Token = "0x600039C")]
	public RegexCode(Int32[] codes, List<String> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, Nullable<RegexPrefix> fcPrefix, int anchors, bool rightToLeft) { }

	[Address(RVA = "0x16F1A20", Offset = "0x16F1A20", Length = "0x18")]
	[Token(Token = "0x600039D")]
	public static bool OpcodeBacktracks(int Op) { }

}

