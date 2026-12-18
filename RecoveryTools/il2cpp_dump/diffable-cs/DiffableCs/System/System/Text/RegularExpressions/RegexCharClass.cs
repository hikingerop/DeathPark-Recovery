namespace System.Text.RegularExpressions;

[Token(Token = "0x20000AA")]
internal sealed class RegexCharClass
{
	[IsReadOnly]
	[Token(Token = "0x20000AB")]
	private struct LowerCaseMapping
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002D0")]
		public readonly char ChMin; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40002D1")]
		public readonly char ChMax; //Field offset: 0x2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40002D2")]
		public readonly int LcOp; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002D3")]
		public readonly int Data; //Field offset: 0x8

		[Address(RVA = "0x16F1898", Offset = "0x16F1898", Length = "0x10")]
		[Token(Token = "0x6000397")]
		internal LowerCaseMapping(char chMin, char chMax, int lcOp, int data) { }

	}

	[IsReadOnly]
	[Token(Token = "0x20000AD")]
	private struct SingleRange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002D5")]
		public readonly char First; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40002D6")]
		public readonly char Last; //Field offset: 0x2

		[Address(RVA = "0x16EB9B8", Offset = "0x16EB9B8", Length = "0xC")]
		[Token(Token = "0x600039B")]
		internal SingleRange(char first, char last) { }

	}

	[Token(Token = "0x20000AC")]
	private sealed class SingleRangeComparer : IComparer<SingleRange>
	{
		[Token(Token = "0x40002D4")]
		public static readonly SingleRangeComparer Instance; //Field offset: 0x0

		[Address(RVA = "0x16F18F4", Offset = "0x16F18F4", Length = "0x5C")]
		[Token(Token = "0x600039A")]
		private static SingleRangeComparer() { }

		[Address(RVA = "0x16F18A8", Offset = "0x16F18A8", Length = "0x8")]
		[Token(Token = "0x6000398")]
		private SingleRangeComparer() { }

		[Address(RVA = "0x16F18B0", Offset = "0x16F18B0", Length = "0x44")]
		[Token(Token = "0x6000399")]
		public override int Compare(SingleRange x, SingleRange y) { }

	}

	[Token(Token = "0x40002BD")]
	private static readonly string s_internalRegexIgnoreCase; //Field offset: 0x0
	[Token(Token = "0x40002BE")]
	private static readonly string s_space; //Field offset: 0x8
	[Token(Token = "0x40002BF")]
	private static readonly string s_notSpace; //Field offset: 0x10
	[Token(Token = "0x40002C0")]
	private static readonly string s_word; //Field offset: 0x18
	[Token(Token = "0x40002C1")]
	private static readonly string s_notWord; //Field offset: 0x20
	[Token(Token = "0x40002C2")]
	public static readonly string SpaceClass; //Field offset: 0x28
	[Token(Token = "0x40002C3")]
	public static readonly string NotSpaceClass; //Field offset: 0x30
	[Token(Token = "0x40002C4")]
	public static readonly string WordClass; //Field offset: 0x38
	[Token(Token = "0x40002C5")]
	public static readonly string NotWordClass; //Field offset: 0x40
	[Token(Token = "0x40002C6")]
	public static readonly string DigitClass; //Field offset: 0x48
	[Token(Token = "0x40002C7")]
	public static readonly string NotDigitClass; //Field offset: 0x50
	[Token(Token = "0x40002C8")]
	private static readonly Dictionary<String, String> s_definedCategories; //Field offset: 0x58
	[Token(Token = "0x40002C9")]
	private static readonly String[][] s_propTable; //Field offset: 0x60
	[Token(Token = "0x40002CA")]
	private static readonly LowerCaseMapping[] s_lcTable; //Field offset: 0x68
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002CB")]
	private List<SingleRange> _rangelist; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002CC")]
	private StringBuilder _categories; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002CD")]
	private bool _canonical; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x40002CE")]
	private bool _negate; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002CF")]
	private RegexCharClass _subtractor; //Field offset: 0x28

	[Token(Token = "0x170000AF")]
	public bool CanMerge
	{
		[Address(RVA = "0x16EB548", Offset = "0x16EB548", Length = "0x20")]
		[Token(Token = "0x6000372")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000B0")]
	public bool Negate
	{
		[Address(RVA = "0x16EB568", Offset = "0x16EB568", Length = "0x8")]
		[Token(Token = "0x6000373")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16ED538", Offset = "0x16ED538", Length = "0x4360")]
	[Token(Token = "0x6000396")]
	private static RegexCharClass() { }

	[Address(RVA = "0x16EB444", Offset = "0x16EB444", Length = "0xB8")]
	[Token(Token = "0x6000370")]
	public RegexCharClass() { }

	[Address(RVA = "0x16EB4FC", Offset = "0x16EB4FC", Length = "0x4C")]
	[Token(Token = "0x6000371")]
	private RegexCharClass(bool negate, List<SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction) { }

	[Address(RVA = "0x16EBEC8", Offset = "0x16EBEC8", Length = "0x18")]
	[Token(Token = "0x600037A")]
	private void AddCategory(string category) { }

	[Address(RVA = "0x16EB9CC", Offset = "0x16EB9CC", Length = "0x218")]
	[Token(Token = "0x6000379")]
	public void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern) { }

	[Address(RVA = "0x16EB570", Offset = "0x16EB570", Length = "0x8")]
	[Token(Token = "0x6000374")]
	public void AddChar(char c) { }

	[Address(RVA = "0x16EB648", Offset = "0x16EB648", Length = "0x13C")]
	[Token(Token = "0x6000375")]
	public void AddCharClass(RegexCharClass cc) { }

	[Address(RVA = "0x16EC438", Offset = "0x16EC438", Length = "0xB4")]
	[Token(Token = "0x600037F")]
	public void AddDigit(bool ecma, bool negate, string pattern) { }

	[Address(RVA = "0x16EBEE0", Offset = "0x16EBEE0", Length = "0x130")]
	[Token(Token = "0x600037B")]
	public void AddLowercase(CultureInfo culture) { }

	[Address(RVA = "0x16EC010", Offset = "0x16EC010", Length = "0x230")]
	[Token(Token = "0x600037C")]
	private void AddLowercaseRange(char chMin, char chMax, CultureInfo culture) { }

	[Address(RVA = "0x16EB578", Offset = "0x16EB578", Length = "0xD0")]
	[Token(Token = "0x6000378")]
	public void AddRange(char first, char last) { }

	[Address(RVA = "0x16EB838", Offset = "0x16EB838", Length = "0x180")]
	[Token(Token = "0x6000376")]
	private void AddSet(string set) { }

	[Address(RVA = "0x16EC33C", Offset = "0x16EC33C", Length = "0xFC")]
	[Token(Token = "0x600037E")]
	public void AddSpace(bool ecma, bool negate) { }

	[Address(RVA = "0x16EB9C4", Offset = "0x16EB9C4", Length = "0x8")]
	[Token(Token = "0x6000377")]
	public void AddSubtraction(RegexCharClass sub) { }

	[Address(RVA = "0x16EC240", Offset = "0x16EC240", Length = "0xFC")]
	[Token(Token = "0x600037D")]
	public void AddWord(bool ecma, bool negate) { }

	[Address(RVA = "0x16ED2F0", Offset = "0x16ED2F0", Length = "0x248")]
	[Token(Token = "0x6000394")]
	private void Canonicalize() { }

	[Address(RVA = "0x16ECC7C", Offset = "0x16ECC7C", Length = "0x184")]
	[Token(Token = "0x600038C")]
	private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	[Address(RVA = "0x16ECE00", Offset = "0x16ECE00", Length = "0xD0")]
	[Token(Token = "0x600038D")]
	private static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i) { }

	[Address(RVA = "0x16EC968", Offset = "0x16EC968", Length = "0x68")]
	[Token(Token = "0x6000389")]
	public static bool CharInClass(char ch, string set) { }

	[Address(RVA = "0x16ECB6C", Offset = "0x16ECB6C", Length = "0x110")]
	[Token(Token = "0x600038B")]
	private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	[Address(RVA = "0x16ECA4C", Offset = "0x16ECA4C", Length = "0x120")]
	[Token(Token = "0x600038A")]
	private static bool CharInClassRecursive(char ch, string set, int start) { }

	[Address(RVA = "0x16EB548", Offset = "0x16EB548", Length = "0x20")]
	[Token(Token = "0x6000372")]
	public bool get_CanMerge() { }

	[Address(RVA = "0x16EB7CC", Offset = "0x16EB7CC", Length = "0x6C")]
	[Token(Token = "0x6000393")]
	private SingleRange GetRangeAt(int i) { }

	[Address(RVA = "0x16EC8FC", Offset = "0x16EC8FC", Length = "0x6C")]
	[Token(Token = "0x6000387")]
	public static bool IsECMAWordChar(char ch) { }

	[Address(RVA = "0x16EC620", Offset = "0x16EC620", Length = "0xC0")]
	[Token(Token = "0x6000382")]
	public static bool IsEmpty(string charClass) { }

	[Address(RVA = "0x16EC504", Offset = "0x16EC504", Length = "0x9C")]
	[Token(Token = "0x6000381")]
	public static bool IsMergeable(string charClass) { }

	[Address(RVA = "0x16EC5A0", Offset = "0x16EC5A0", Length = "0x28")]
	[Token(Token = "0x6000386")]
	private static bool IsNegated(string set) { }

	[Address(RVA = "0x16EC6E0", Offset = "0x16EC6E0", Length = "0x10C")]
	[Token(Token = "0x6000383")]
	public static bool IsSingleton(string set) { }

	[Address(RVA = "0x16EC7EC", Offset = "0x16EC7EC", Length = "0x110")]
	[Token(Token = "0x6000384")]
	public static bool IsSingletonInverse(string set) { }

	[Address(RVA = "0x16EC5C8", Offset = "0x16EC5C8", Length = "0x58")]
	[Token(Token = "0x6000385")]
	private static bool IsSubtraction(string charClass) { }

	[Address(RVA = "0x16EC9D0", Offset = "0x16EC9D0", Length = "0x7C")]
	[Token(Token = "0x6000388")]
	public static bool IsWordChar(char ch) { }

	[Address(RVA = "0x16EBBE4", Offset = "0x16EBBE4", Length = "0x88")]
	[Token(Token = "0x600038E")]
	private static string NegateCategory(string category) { }

	[Address(RVA = "0x16ECED0", Offset = "0x16ECED0", Length = "0x58")]
	[Token(Token = "0x600038F")]
	public static RegexCharClass Parse(string charClass) { }

	[Address(RVA = "0x16ECF28", Offset = "0x16ECF28", Length = "0x224")]
	[Token(Token = "0x6000390")]
	private static RegexCharClass ParseRecursive(string charClass, int start) { }

	[Address(RVA = "0x16EB784", Offset = "0x16EB784", Length = "0x48")]
	[Token(Token = "0x6000391")]
	private int RangeCount() { }

	[Address(RVA = "0x16EB568", Offset = "0x16EB568", Length = "0x8")]
	[Token(Token = "0x6000373")]
	public void set_Negate(bool value) { }

	[Address(RVA = "0x16EBC6C", Offset = "0x16EBC6C", Length = "0x25C")]
	[Token(Token = "0x6000395")]
	private static string SetFromProperty(string capname, bool invert, string pattern) { }

	[Address(RVA = "0x16EC4EC", Offset = "0x16EC4EC", Length = "0x18")]
	[Token(Token = "0x6000380")]
	public static char SingletonChar(string set) { }

	[Address(RVA = "0x16ED14C", Offset = "0x16ED14C", Length = "0x1A4")]
	[Token(Token = "0x6000392")]
	public string ToStringClass() { }

}

