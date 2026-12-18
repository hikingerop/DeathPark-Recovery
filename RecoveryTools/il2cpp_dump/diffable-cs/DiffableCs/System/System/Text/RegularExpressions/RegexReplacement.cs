namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B7")]
internal sealed class RegexReplacement
{
	[Token(Token = "0x400034B")]
	private const int Specials = 4; //Field offset: 0x0
	[Token(Token = "0x400034C")]
	public const int LeftPortion = -1; //Field offset: 0x0
	[Token(Token = "0x400034D")]
	public const int RightPortion = -2; //Field offset: 0x0
	[Token(Token = "0x400034E")]
	public const int LastGroup = -3; //Field offset: 0x0
	[Token(Token = "0x400034F")]
	public const int WholeString = -4; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000350")]
	private readonly List<String> _strings; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000351")]
	private readonly List<Int32> _rules; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000352")]
	private readonly string <Pattern>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000B8")]
	public string Pattern
	{
		[Address(RVA = "0x16FBEE0", Offset = "0x16FBEE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16FBA40", Offset = "0x16FBA40", Length = "0x388")]
	[Token(Token = "0x6000448")]
	public RegexReplacement(string rep, RegexNode concat, Hashtable _caps) { }

	[Address(RVA = "0x16FBEE0", Offset = "0x16FBEE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044A")]
	public string get_Pattern() { }

	[Address(RVA = "0x16FBDC8", Offset = "0x16FBDC8", Length = "0x118")]
	[Token(Token = "0x6000449")]
	public static RegexReplacement GetOrCreate(WeakReference<RegexReplacement> replRef, string replacement, Hashtable caps, int capsize, Hashtable capnames, RegexOptions roptions) { }

	[Address(RVA = "0x16FC274", Offset = "0x16FC274", Length = "0x344")]
	[Token(Token = "0x600044D")]
	public string Replace(Regex regex, string input, int count, int startat) { }

	[Address(RVA = "0x16FBEE8", Offset = "0x16FBEE8", Length = "0x1B0")]
	[Token(Token = "0x600044B")]
	private void ReplacementImpl(StringBuilder sb, Match match) { }

	[Address(RVA = "0x16FC098", Offset = "0x16FC098", Length = "0x1DC")]
	[Token(Token = "0x600044C")]
	private void ReplacementImplRTL(List<String> al, Match match) { }

}

