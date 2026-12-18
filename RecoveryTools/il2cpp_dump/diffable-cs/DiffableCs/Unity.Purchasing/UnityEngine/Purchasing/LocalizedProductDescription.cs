namespace UnityEngine.Purchasing;

[Token(Token = "0x20000BF")]
public class LocalizedProductDescription
{
	[CompilerGenerated]
	[Token(Token = "0x20000C0")]
	private sealed class <>c
	{
		[Token(Token = "0x400018E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400018F")]
		public static MatchEvaluator <>9__11_0; //Field offset: 0x8

		[Address(RVA = "0x1894E10", Offset = "0x1894E10", Length = "0x5C")]
		[Token(Token = "0x600026C")]
		private static <>c() { }

		[Address(RVA = "0x1894E6C", Offset = "0x1894E6C", Length = "0x8")]
		[Token(Token = "0x600026D")]
		public <>c() { }

		[Address(RVA = "0x1894E74", Offset = "0x1894E74", Length = "0xB0")]
		[Token(Token = "0x600026E")]
		internal string <DecodeNonLatinCharacters>b__11_0(Match m) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018B")]
	public TranslationLocale googleLocale; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400018C")]
	private string title; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400018D")]
	private string description; //Field offset: 0x20

	[Token(Token = "0x1700004D")]
	public string Description
	{
		[Address(RVA = "0x1894DF8", Offset = "0x1894DF8", Length = "0x8")]
		[Token(Token = "0x6000269")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public string Title
	{
		[Address(RVA = "0x1894CB0", Offset = "0x1894CB0", Length = "0x8")]
		[Token(Token = "0x6000268")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1894E00", Offset = "0x1894E00", Length = "0x10")]
	[Token(Token = "0x600026B")]
	public LocalizedProductDescription() { }

	[Address(RVA = "0x1894CB8", Offset = "0x1894CB8", Length = "0x140")]
	[Token(Token = "0x600026A")]
	private static string DecodeNonLatinCharacters(string s) { }

	[Address(RVA = "0x1894DF8", Offset = "0x1894DF8", Length = "0x8")]
	[Token(Token = "0x6000269")]
	public string get_Description() { }

	[Address(RVA = "0x1894CB0", Offset = "0x1894CB0", Length = "0x8")]
	[Token(Token = "0x6000268")]
	public string get_Title() { }

}

