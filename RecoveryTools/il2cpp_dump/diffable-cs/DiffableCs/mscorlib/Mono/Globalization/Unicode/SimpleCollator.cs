namespace Mono.Globalization.Unicode;

[Token(Token = "0x200003A")]
internal class SimpleCollator : ISimpleCollator
{
	[Token(Token = "0x200003B")]
	public struct Context
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000111")]
		public readonly CompareOptions Option; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000112")]
		public readonly Byte* NeverMatchFlags; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000113")]
		public readonly Byte* AlwaysMatchFlags; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000114")]
		public Byte* Buffer1; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000115")]
		public Byte* Buffer2; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000116")]
		public int PrevCode; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000117")]
		public Byte* PrevSortKey; //Field offset: 0x30

		[Address(RVA = "0x112E7C8", Offset = "0x112E7C8", Length = "0x1C")]
		[Token(Token = "0x60000EF")]
		public Context(CompareOptions opt, Byte* alwaysMatchFlags, Byte* neverMatchFlags, Byte* buffer1, Byte* buffer2, Byte* prev1) { }

	}

	[Token(Token = "0x200003D")]
	private struct Escape
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011A")]
		public string Source; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400011B")]
		public int Index; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400011C")]
		public int Start; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400011D")]
		public int End; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400011E")]
		public int Optional; //Field offset: 0x14

	}

	[Token(Token = "0x200003E")]
	private enum ExtenderType
	{
		None = 0,
		Simple = 1,
		Voiced = 2,
		Conditional = 3,
		Buggy = 4,
	}

	[Token(Token = "0x200003C")]
	private struct PreviousInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000118")]
		public int Code; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000119")]
		public Byte* SortKey; //Field offset: 0x8

		[Address(RVA = "0x1130400", Offset = "0x1130400", Length = "0x10")]
		[Token(Token = "0x60000F0")]
		public PreviousInfo(bool dummy) { }

	}

	[Token(Token = "0x4000105")]
	private static SimpleCollator invariant; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000106")]
	private readonly TextInfo textInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000107")]
	private readonly CodePointIndexer cjkIndexer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000108")]
	private readonly Contraction[] contractions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000109")]
	private readonly Level2Map[] level2Maps; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400010A")]
	private readonly Byte[] unsafeFlags; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400010B")]
	private readonly Byte* cjkCatTable; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400010C")]
	private readonly Byte* cjkLv1Table; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400010D")]
	private readonly Byte* cjkLv2Table; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400010E")]
	private readonly CodePointIndexer cjkLv2Indexer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400010F")]
	private readonly int lcid; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000110")]
	private readonly bool frenchSort; //Field offset: 0x5C

	[Address(RVA = "0x11325D4", Offset = "0x11325D4", Length = "0x90")]
	[Token(Token = "0x60000EE")]
	private static SimpleCollator() { }

	[Address(RVA = "0x112CEB8", Offset = "0x112CEB8", Length = "0x320")]
	[Token(Token = "0x60000BF")]
	public SimpleCollator(CultureInfo culture) { }

	[Address(RVA = "0x112D324", Offset = "0x112D324", Length = "0x94")]
	[Token(Token = "0x60000C2")]
	private byte Category(int cp) { }

	[Address(RVA = "0x112E564", Offset = "0x112E564", Length = "0x264")]
	[Token(Token = "0x60000D7")]
	private void ClearBuffer(Byte* buffer, int size) { }

	[Address(RVA = "0x112EE50", Offset = "0x112EE50", Length = "0xB8")]
	[Token(Token = "0x60000D6")]
	internal int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options) { }

	[Address(RVA = "0x1130410", Offset = "0x1130410", Length = "0x1C")]
	[Token(Token = "0x60000D9")]
	private int CompareFlagPair(bool b1, bool b2) { }

	[Address(RVA = "0x112EF08", Offset = "0x112EF08", Length = "0x14F8")]
	[Token(Token = "0x60000D8")]
	private int CompareInternal(string s1, int idx1, int len1, string s2, int idx2, int len2, out bool targetConsumed, out bool sourceConsumed, bool skipHeadingExtenders, bool immediateBreakup, ref Context ctx) { }

	[Address(RVA = "0x112E7E4", Offset = "0x112E7E4", Length = "0x36C")]
	[Token(Token = "0x60000D3")]
	private void FillSortKeyRaw(int i, ExtenderType ext, SortKeyBuffer buf, CompareOptions opt) { }

	[Address(RVA = "0x112ED04", Offset = "0x112ED04", Length = "0xB4")]
	[Token(Token = "0x60000D4")]
	private void FillSurrogateSortKeyRaw(int i, SortKeyBuffer buf) { }

	[Address(RVA = "0x112DC84", Offset = "0x112DC84", Length = "0x210")]
	[Token(Token = "0x60000CD")]
	private int FilterExtender(int i, ExtenderType ext, CompareOptions opt) { }

	[Address(RVA = "0x112DA7C", Offset = "0x112DA7C", Length = "0xE4")]
	[Token(Token = "0x60000CA")]
	private int FilterOptions(int i, CompareOptions opt) { }

	[Address(RVA = "0x112D5F4", Offset = "0x112D5F4", Length = "0xC0")]
	[Token(Token = "0x60000C6")]
	private Contraction GetContraction(string s, int start, int end) { }

	[Address(RVA = "0x112D6B4", Offset = "0x112D6B4", Length = "0x128")]
	[Token(Token = "0x60000C7")]
	private Contraction GetContraction(string s, int start, int end, Contraction[] clist) { }

	[Address(RVA = "0x112DB60", Offset = "0x112DB60", Length = "0xFC")]
	[Token(Token = "0x60000CB")]
	private ExtenderType GetExtenderType(int i) { }

	[Address(RVA = "0x112D2B4", Offset = "0x112D2B4", Length = "0x70")]
	[Token(Token = "0x60000C1")]
	private static CultureInfo GetNeutralCulture(CultureInfo info) { }

	[Address(RVA = "0x112DF6C", Offset = "0x112DF6C", Length = "0x1C")]
	[Token(Token = "0x60000D0")]
	public override SortKey GetSortKey(string s, CompareOptions options) { }

	[Address(RVA = "0x112DF88", Offset = "0x112DF88", Length = "0xC8")]
	[Token(Token = "0x60000D1")]
	public SortKey GetSortKey(string s, int start, int length, CompareOptions options) { }

	[Address(RVA = "0x112E1D0", Offset = "0x112E1D0", Length = "0x370")]
	[Token(Token = "0x60000D2")]
	private void GetSortKey(string s, int start, int end, SortKeyBuffer buf, CompareOptions opt) { }

	[Address(RVA = "0x112D89C", Offset = "0x112D89C", Length = "0x1E0")]
	[Token(Token = "0x60000C9")]
	private Contraction GetTailContraction(string s, int start, int end, Contraction[] clist) { }

	[Address(RVA = "0x112D7DC", Offset = "0x112D7DC", Length = "0xC0")]
	[Token(Token = "0x60000C8")]
	private Contraction GetTailContraction(string s, int start, int end) { }

	[Address(RVA = "0x1130B18", Offset = "0x1130B18", Length = "0x474")]
	[Token(Token = "0x60000E4")]
	private int IndexOf(string s, string target, int start, int length, Byte* targetSortKey, ref Context ctx) { }

	[Address(RVA = "0x1130918", Offset = "0x1130918", Length = "0x200")]
	[Token(Token = "0x60000E0")]
	public override int IndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	[Address(RVA = "0x1131064", Offset = "0x1131064", Length = "0x70")]
	[Token(Token = "0x60000E2")]
	private int IndexOfOrdinal(string s, char target, int start, int length) { }

	[Address(RVA = "0x1130F8C", Offset = "0x1130F8C", Length = "0xD8")]
	[Token(Token = "0x60000E1")]
	private int IndexOfOrdinal(string s, string target, int start, int length) { }

	[Address(RVA = "0x11310D4", Offset = "0x11310D4", Length = "0x94")]
	[Token(Token = "0x60000E3")]
	private int IndexOfSortKey(string s, int start, int length, Byte* sortkey, char target, int ti, bool noLv4, ref Context ctx) { }

	[Address(RVA = "0x112D584", Offset = "0x112D584", Length = "0x70")]
	[Token(Token = "0x60000C5")]
	private static bool IsHalfKana(int cp, CompareOptions opt) { }

	[Address(RVA = "0x112DE94", Offset = "0x112DE94", Length = "0x7C")]
	[Token(Token = "0x60000CE")]
	private static bool IsIgnorable(int i, CompareOptions opt) { }

	[Address(RVA = "0x113042C", Offset = "0x113042C", Length = "0x1C")]
	[Token(Token = "0x60000DA")]
	public override bool IsPrefix(string src, string target, CompareOptions opt) { }

	[Address(RVA = "0x1130448", Offset = "0x1130448", Length = "0xB0")]
	[Token(Token = "0x60000DB")]
	public bool IsPrefix(string s, string target, int start, int length, CompareOptions opt) { }

	[Address(RVA = "0x11304F8", Offset = "0x11304F8", Length = "0x6C")]
	[Token(Token = "0x60000DC")]
	private bool IsPrefix(string s, string target, int start, int length, bool skipHeadingExtenders, ref Context ctx) { }

	[Address(RVA = "0x112DF10", Offset = "0x112DF10", Length = "0x5C")]
	[Token(Token = "0x60000CF")]
	private bool IsSafe(int i) { }

	[Address(RVA = "0x1130580", Offset = "0x1130580", Length = "0x94")]
	[Token(Token = "0x60000DE")]
	public bool IsSuffix(string s, string target, int start, int length, CompareOptions opt) { }

	[Address(RVA = "0x1130564", Offset = "0x1130564", Length = "0x1C")]
	[Token(Token = "0x60000DD")]
	public override bool IsSuffix(string src, string target, CompareOptions opt) { }

	[Address(RVA = "0x1130614", Offset = "0x1130614", Length = "0x19C")]
	[Token(Token = "0x60000E5")]
	public override int LastIndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	[Address(RVA = "0x113130C", Offset = "0x113130C", Length = "0x508")]
	[Token(Token = "0x60000E8")]
	private int LastIndexOf(string s, string target, int start, int length, Byte* targetSortKey, ref Context ctx) { }

	[Address(RVA = "0x1131814", Offset = "0x1131814", Length = "0x138")]
	[Token(Token = "0x60000E6")]
	private int LastIndexOfOrdinal(string s, string target, int start, int length) { }

	[Address(RVA = "0x113194C", Offset = "0x113194C", Length = "0x9C")]
	[Token(Token = "0x60000E7")]
	private int LastIndexOfSortKey(string s, int start, int orgStart, int length, Byte* sortkey, int ti, bool noLv4, ref Context ctx) { }

	[Address(RVA = "0x112D3B8", Offset = "0x112D3B8", Length = "0x94")]
	[Token(Token = "0x60000C3")]
	private byte Level1(int cp) { }

	[Address(RVA = "0x112D44C", Offset = "0x112D44C", Length = "0x138")]
	[Token(Token = "0x60000C4")]
	private byte Level2(int cp, ExtenderType ext) { }

	[Address(RVA = "0x11319E8", Offset = "0x11319E8", Length = "0x1B0")]
	[Token(Token = "0x60000EC")]
	private bool MatchesBackward(string s, ref int idx, int end, int orgStart, int ti, Byte* sortkey, bool noLv4, ref Context ctx) { }

	[Address(RVA = "0x1132148", Offset = "0x1132148", Length = "0x48C")]
	[Token(Token = "0x60000ED")]
	private bool MatchesBackwardCore(string s, ref int idx, int end, int orgStart, int ti, Byte* sortkey, bool noLv4, ExtenderType ext, ref Contraction ct, ref Context ctx) { }

	[Address(RVA = "0x1131168", Offset = "0x1131168", Length = "0x1A4")]
	[Token(Token = "0x60000E9")]
	private bool MatchesForward(string s, ref int idx, int end, int ti, Byte* sortkey, bool noLv4, ref Context ctx) { }

	[Address(RVA = "0x1131B98", Offset = "0x1131B98", Length = "0x37C")]
	[Token(Token = "0x60000EA")]
	private bool MatchesForwardCore(string s, ref int idx, int end, int ti, Byte* sortkey, bool noLv4, ExtenderType ext, ref Contraction ct, ref Context ctx) { }

	[Address(RVA = "0x1131F14", Offset = "0x1131F14", Length = "0x234")]
	[Token(Token = "0x60000EB")]
	private bool MatchesPrimitive(CompareOptions opt, Byte* source, int si, ExtenderType ext, Byte* target, int ti, bool noLv4) { }

	[Address(RVA = "0x11307B0", Offset = "0x11307B0", Length = "0x168")]
	[Token(Token = "0x60000DF")]
	private int QuickIndexOf(string s, string target, int start, int length, out bool testWasUnable) { }

	[Address(RVA = "0x112D1D8", Offset = "0x112D1D8", Length = "0xDC")]
	[Token(Token = "0x60000C0")]
	private void SetCJKTable(CultureInfo culture, ref CodePointIndexer cjkIndexer, ref Byte* catTable, ref Byte* lv1Table, ref CodePointIndexer lv2Indexer, ref Byte* lv2Table) { }

	[Address(RVA = "0x112EE4C", Offset = "0x112EE4C", Length = "0x4")]
	[Token(Token = "0x60000D5")]
	private override int System.Globalization.ISimpleCollator.Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options) { }

	[Address(RVA = "0x112DC5C", Offset = "0x112DC5C", Length = "0x28")]
	[Token(Token = "0x60000CC")]
	private static byte ToDashTypeValue(ExtenderType ext, CompareOptions opt) { }

}

