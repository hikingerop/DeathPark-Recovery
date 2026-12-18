namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000036")]
internal class MSCompatUnicodeTable
{
	[CompilerGenerated]
	[Token(Token = "0x2000037")]
	private sealed class <>c
	{
		[Token(Token = "0x40000F7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000F8")]
		public static Comparison<Level2Map> <>9__17_0; //Field offset: 0x8

		[Address(RVA = "0x112C5E4", Offset = "0x112C5E4", Length = "0x5C")]
		[Token(Token = "0x60000B8")]
		private static <>c() { }

		[Address(RVA = "0x112C640", Offset = "0x112C640", Length = "0x8")]
		[Token(Token = "0x60000B9")]
		public <>c() { }

		[Address(RVA = "0x112C648", Offset = "0x112C648", Length = "0x24")]
		[Token(Token = "0x60000BA")]
		internal int <BuildTailoringTables>b__17_0(Level2Map a, Level2Map b) { }

	}

	[Token(Token = "0x40000E4")]
	public static int MaxExpansionLength; //Field offset: 0x0
	[Token(Token = "0x40000E5")]
	private static readonly Byte* ignorableFlags; //Field offset: 0x8
	[Token(Token = "0x40000E6")]
	private static readonly Byte* categories; //Field offset: 0x10
	[Token(Token = "0x40000E7")]
	private static readonly Byte* level1; //Field offset: 0x18
	[Token(Token = "0x40000E8")]
	private static readonly Byte* level2; //Field offset: 0x20
	[Token(Token = "0x40000E9")]
	private static readonly Byte* level3; //Field offset: 0x28
	[Token(Token = "0x40000EA")]
	private static Byte* cjkCHScategory; //Field offset: 0x30
	[Token(Token = "0x40000EB")]
	private static Byte* cjkCHTcategory; //Field offset: 0x38
	[Token(Token = "0x40000EC")]
	private static Byte* cjkJAcategory; //Field offset: 0x40
	[Token(Token = "0x40000ED")]
	private static Byte* cjkKOcategory; //Field offset: 0x48
	[Token(Token = "0x40000EE")]
	private static Byte* cjkCHSlv1; //Field offset: 0x50
	[Token(Token = "0x40000EF")]
	private static Byte* cjkCHTlv1; //Field offset: 0x58
	[Token(Token = "0x40000F0")]
	private static Byte* cjkJAlv1; //Field offset: 0x60
	[Token(Token = "0x40000F1")]
	private static Byte* cjkKOlv1; //Field offset: 0x68
	[Token(Token = "0x40000F2")]
	private static Byte* cjkKOlv2; //Field offset: 0x70
	[Token(Token = "0x40000F3")]
	private static readonly Char[] tailoringArr; //Field offset: 0x78
	[Token(Token = "0x40000F4")]
	private static readonly TailoringInfo[] tailoringInfos; //Field offset: 0x80
	[Token(Token = "0x40000F5")]
	private static object forLock; //Field offset: 0x88
	[Token(Token = "0x40000F6")]
	public static readonly bool isReady; //Field offset: 0x90

	[Token(Token = "0x17000016")]
	public static bool IsReady
	{
		[Address(RVA = "0x112BB40", Offset = "0x112BB40", Length = "0x58")]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x112BC7C", Offset = "0x112BC7C", Length = "0x394")]
	[Token(Token = "0x60000B5")]
	private static MSCompatUnicodeTable() { }

	[Address(RVA = "0x112AB4C", Offset = "0x112AB4C", Length = "0x680")]
	[Token(Token = "0x60000A4")]
	public static void BuildTailoringTables(CultureInfo culture, TailoringInfo t, ref Contraction[] contractions, ref Level2Map[] diacriticals) { }

	[Address(RVA = "0x112B404", Offset = "0x112B404", Length = "0xA4")]
	[Token(Token = "0x60000A6")]
	public static byte Category(int cp) { }

	[Address(RVA = "0x112C010", Offset = "0x112C010", Length = "0x170")]
	[Token(Token = "0x60000B6")]
	public static void FillCJK(string culture, ref CodePointIndexer cjkIndexer, ref Byte* catTable, ref Byte* lv1Table, ref CodePointIndexer lv2Indexer, ref Byte* lv2Table) { }

	[Address(RVA = "0x112C180", Offset = "0x112C180", Length = "0x464")]
	[Token(Token = "0x60000B7")]
	private static void FillCJKCore(string culture, ref CodePointIndexer cjkIndexer, ref Byte* catTable, ref Byte* lv1Table, ref CodePointIndexer cjkLv2Indexer, ref Byte* lv2Table) { }

	[Address(RVA = "0x112BB40", Offset = "0x112BB40", Length = "0x58")]
	[Token(Token = "0x60000B2")]
	public static bool get_IsReady() { }

	[Address(RVA = "0x112BB98", Offset = "0x112BB98", Length = "0xB8")]
	[Token(Token = "0x60000B3")]
	private static IntPtr GetResource(string name) { }

	[Address(RVA = "0x112AA48", Offset = "0x112AA48", Length = "0x104")]
	[Token(Token = "0x60000A3")]
	public static TailoringInfo GetTailoringInfo(int lcid) { }

	[Address(RVA = "0x112B994", Offset = "0x112B994", Length = "0x84")]
	[Token(Token = "0x60000AE")]
	public static bool HasSpecialWeight(char c) { }

	[Address(RVA = "0x112BA18", Offset = "0x112BA18", Length = "0x14")]
	[Token(Token = "0x60000AF")]
	public static bool IsHalfWidthKana(char c) { }

	[Address(RVA = "0x112BA2C", Offset = "0x112BA2C", Length = "0x14")]
	[Token(Token = "0x60000B0")]
	public static bool IsHiragana(char c) { }

	[Address(RVA = "0x112B694", Offset = "0x112B694", Length = "0x110")]
	[Token(Token = "0x60000AA")]
	public static bool IsIgnorable(int cp, byte flag) { }

	[Address(RVA = "0x112B7A4", Offset = "0x112B7A4", Length = "0x58")]
	[Token(Token = "0x60000AB")]
	public static bool IsIgnorableNonSpacing(int cp) { }

	[Address(RVA = "0x112BA40", Offset = "0x112BA40", Length = "0x100")]
	[Token(Token = "0x60000B1")]
	public static bool IsJapaneseSmallLetter(char c) { }

	[Address(RVA = "0x112B4A8", Offset = "0x112B4A8", Length = "0xA4")]
	[Token(Token = "0x60000A7")]
	public static byte Level1(int cp) { }

	[Address(RVA = "0x112B54C", Offset = "0x112B54C", Length = "0xA4")]
	[Token(Token = "0x60000A8")]
	public static byte Level2(int cp) { }

	[Address(RVA = "0x112B5F0", Offset = "0x112B5F0", Length = "0xA4")]
	[Token(Token = "0x60000A9")]
	public static byte Level3(int cp) { }

	[Address(RVA = "0x112B1CC", Offset = "0x112B1CC", Length = "0x238")]
	[Token(Token = "0x60000A5")]
	private static void SetCJKReferences(string name, ref CodePointIndexer cjkIndexer, ref Byte* catTable, ref Byte* lv1Table, ref CodePointIndexer lv2Indexer, ref Byte* lv2Table) { }

	[Address(RVA = "0x112B7FC", Offset = "0x112B7FC", Length = "0x18")]
	[Token(Token = "0x60000AC")]
	public static int ToKanaTypeInsensitive(int i) { }

	[Address(RVA = "0x112B814", Offset = "0x112B814", Length = "0x180")]
	[Token(Token = "0x60000AD")]
	public static int ToWidthCompat(int i) { }

	[Address(RVA = "0x112BC50", Offset = "0x112BC50", Length = "0x2C")]
	[Token(Token = "0x60000B4")]
	private static uint UInt32FromBytePtr(Byte* raw, uint idx) { }

}

