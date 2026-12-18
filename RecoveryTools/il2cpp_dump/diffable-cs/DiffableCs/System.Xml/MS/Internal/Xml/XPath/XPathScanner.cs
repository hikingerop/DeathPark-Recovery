namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000281")]
internal sealed class XPathScanner
{
	[Token(Token = "0x2000282")]
	internal enum LexKind
	{
		Comma = 44,
		Slash = 47,
		At = 64,
		Dot = 46,
		LParens = 40,
		RParens = 41,
		LBracket = 91,
		RBracket = 93,
		Star = 42,
		Plus = 43,
		Minus = 45,
		Eq = 61,
		Lt = 60,
		Gt = 62,
		Bang = 33,
		Dollar = 36,
		Apos = 39,
		Quote = 34,
		Union = 124,
		Ne = 78,
		Le = 76,
		Ge = 71,
		And = 65,
		Or = 79,
		DotDot = 68,
		SlashSlash = 83,
		Name = 110,
		String = 115,
		Number = 100,
		Axe = 97,
		Eof = 69,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E2F")]
	private string _xpathExpr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E30")]
	private int _xpathExprIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000E31")]
	private LexKind _kind; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E32")]
	private char _currentChar; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E33")]
	private string _name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E34")]
	private string _prefix; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E35")]
	private string _stringValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E36")]
	private double _numberValue; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E37")]
	private bool _canBeFunction; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E38")]
	private XmlCharType _xmlCharType; //Field offset: 0x50

	[Token(Token = "0x170006B7")]
	public bool CanBeFunction
	{
		[Address(RVA = "0x1604098", Offset = "0x1604098", Length = "0x8")]
		[Token(Token = "0x60019C7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B1")]
	private char CurrentChar
	{
		[Address(RVA = "0x1604068", Offset = "0x1604068", Length = "0x8")]
		[Token(Token = "0x60019C0")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006B2")]
	public LexKind Kind
	{
		[Address(RVA = "0x1604070", Offset = "0x1604070", Length = "0x8")]
		[Token(Token = "0x60019C2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B3")]
	public string Name
	{
		[Address(RVA = "0x1604078", Offset = "0x1604078", Length = "0x8")]
		[Token(Token = "0x60019C3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B6")]
	public double NumberValue
	{
		[Address(RVA = "0x1604090", Offset = "0x1604090", Length = "0x8")]
		[Token(Token = "0x60019C6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B4")]
	public string Prefix
	{
		[Address(RVA = "0x1604080", Offset = "0x1604080", Length = "0x8")]
		[Token(Token = "0x60019C4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B0")]
	public string SourceText
	{
		[Address(RVA = "0x1604060", Offset = "0x1604060", Length = "0x8")]
		[Token(Token = "0x60019BF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B5")]
	public string StringValue
	{
		[Address(RVA = "0x1604088", Offset = "0x1604088", Length = "0x8")]
		[Token(Token = "0x60019C5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600DC0", Offset = "0x1600DC0", Length = "0x98")]
	[Token(Token = "0x60019BE")]
	public XPathScanner(string xpathExpr) { }

	[Address(RVA = "0x1604098", Offset = "0x1604098", Length = "0x8")]
	[Token(Token = "0x60019C7")]
	public bool get_CanBeFunction() { }

	[Address(RVA = "0x1604068", Offset = "0x1604068", Length = "0x8")]
	[Token(Token = "0x60019C0")]
	private char get_CurrentChar() { }

	[Address(RVA = "0x1604070", Offset = "0x1604070", Length = "0x8")]
	[Token(Token = "0x60019C2")]
	public LexKind get_Kind() { }

	[Address(RVA = "0x1604078", Offset = "0x1604078", Length = "0x8")]
	[Token(Token = "0x60019C3")]
	public string get_Name() { }

	[Address(RVA = "0x1604090", Offset = "0x1604090", Length = "0x8")]
	[Token(Token = "0x60019C6")]
	public double get_NumberValue() { }

	[Address(RVA = "0x1604080", Offset = "0x1604080", Length = "0x8")]
	[Token(Token = "0x60019C4")]
	public string get_Prefix() { }

	[Address(RVA = "0x1604060", Offset = "0x1604060", Length = "0x8")]
	[Token(Token = "0x60019BF")]
	public string get_SourceText() { }

	[Address(RVA = "0x1604088", Offset = "0x1604088", Length = "0x8")]
	[Token(Token = "0x60019C5")]
	public string get_StringValue() { }

	[Address(RVA = "0x1604000", Offset = "0x1604000", Length = "0x60")]
	[Token(Token = "0x60019C1")]
	private bool NextChar() { }

	[Address(RVA = "0x1602B74", Offset = "0x1602B74", Length = "0x400")]
	[Token(Token = "0x60019C9")]
	public bool NextLex() { }

	[Address(RVA = "0x16040D0", Offset = "0x16040D0", Length = "0xB0")]
	[Token(Token = "0x60019CB")]
	private double ScanFraction() { }

	[Address(RVA = "0x1604308", Offset = "0x1604308", Length = "0x6C")]
	[Token(Token = "0x60019CD")]
	private string ScanName() { }

	[Address(RVA = "0x1604230", Offset = "0x1604230", Length = "0xD8")]
	[Token(Token = "0x60019CA")]
	private double ScanNumber() { }

	[Address(RVA = "0x1604180", Offset = "0x1604180", Length = "0xB0")]
	[Token(Token = "0x60019CC")]
	private string ScanString() { }

	[Address(RVA = "0x16040A0", Offset = "0x16040A0", Length = "0x30")]
	[Token(Token = "0x60019C8")]
	private void SkipSpace() { }

}

