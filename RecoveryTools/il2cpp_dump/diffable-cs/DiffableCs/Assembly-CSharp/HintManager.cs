//Type is in global namespace

[Token(Token = "0x20001BB")]
public class HintManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001BC")]
	private sealed class <>c
	{
		[Token(Token = "0x4000714")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000715")]
		public static Func<KeyValuePair`2<String, Hint>, Boolean> <>9__6_0; //Field offset: 0x8
		[Token(Token = "0x4000716")]
		public static Func<KeyValuePair`2<String, Hint>, Boolean> <>9__10_0; //Field offset: 0x10

		[Address(RVA = "0xE61328", Offset = "0xE61328", Length = "0x5C")]
		[Token(Token = "0x60008A3")]
		private static <>c() { }

		[Address(RVA = "0xE61384", Offset = "0xE61384", Length = "0x8")]
		[Token(Token = "0x60008A4")]
		public <>c() { }

		[Address(RVA = "0xE61460", Offset = "0xE61460", Length = "0xCC")]
		[Token(Token = "0x60008A6")]
		internal bool <GetPercentProgress>b__10_0(KeyValuePair<String, Hint> x) { }

		[Address(RVA = "0xE6138C", Offset = "0xE6138C", Length = "0xD4")]
		[Token(Token = "0x60008A5")]
		internal bool <NextHint>b__6_0(KeyValuePair<String, Hint> x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001BD")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000717")]
		public string hintId; //Field offset: 0x10

		[Address(RVA = "0xE60664", Offset = "0xE60664", Length = "0x8")]
		[Token(Token = "0x60008A7")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0xE6152C", Offset = "0xE6152C", Length = "0x20")]
		[Token(Token = "0x60008A8")]
		internal bool <Init>b__0(HintInfo x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000711")]
	private Dictionary<String, Hint> _hints; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000712")]
	private readonly List<String> _hintIds; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000713")]
	public HintInfo[] hintsInfo; //Field offset: 0x30

	[Token(Token = "0x1700016D")]
	public Dictionary<String, Hint> Hints
	{
		[Address(RVA = "0xE60310", Offset = "0xE60310", Length = "0x8")]
		[Token(Token = "0x600089B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE60B44", Offset = "0xE60B44", Length = "0x7E4")]
	[Token(Token = "0x60008A2")]
	public HintManager() { }

	[Address(RVA = "0xE4FDA0", Offset = "0xE4FDA0", Length = "0x78")]
	[Token(Token = "0x600089E")]
	public void Done(string hintId) { }

	[Address(RVA = "0xE60310", Offset = "0xE60310", Length = "0x8")]
	[Token(Token = "0x600089B")]
	public Dictionary<String, Hint> get_Hints() { }

	[Address(RVA = "0xE60A08", Offset = "0xE60A08", Length = "0x13C")]
	[Token(Token = "0x60008A1")]
	public int GetPercentProgress() { }

	[Address(RVA = "0xE60318", Offset = "0xE60318", Length = "0x34C")]
	[Token(Token = "0x600089C")]
	public void Init() { }

	[Address(RVA = "0xE60810", Offset = "0xE60810", Length = "0x1F8")]
	[Token(Token = "0x60008A0")]
	public void LoadProgress(List<String> usedHints) { }

	[Address(RVA = "0xE6066C", Offset = "0xE6066C", Length = "0x1A4")]
	[Token(Token = "0x600089D")]
	public Hint NextHint() { }

	[Address(RVA = "0xE5D290", Offset = "0xE5D290", Length = "0x1D4")]
	[Token(Token = "0x600089F")]
	public void Test(string endHintId) { }

}

