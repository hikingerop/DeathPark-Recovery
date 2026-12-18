namespace MS.Internal.Xml.XPath;

[Token(Token = "0x200027F")]
internal class XPathParser
{
	[Token(Token = "0x2000280")]
	private class ParamInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E2B")]
		private FunctionType _ftype; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E2C")]
		private int _minargs; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E2D")]
		private int _maxargs; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E2E")]
		private XPathResultType[] _argTypes; //Field offset: 0x20

		[Token(Token = "0x170006AF")]
		public XPathResultType[] ArgTypes
		{
			[Address(RVA = "0x1603FF8", Offset = "0x1603FF8", Length = "0x8")]
			[Token(Token = "0x60019BC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170006AC")]
		public FunctionType FType
		{
			[Address(RVA = "0x1603FE0", Offset = "0x1603FE0", Length = "0x8")]
			[Token(Token = "0x60019B9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170006AE")]
		public int Maxargs
		{
			[Address(RVA = "0x1603FF0", Offset = "0x1603FF0", Length = "0x8")]
			[Token(Token = "0x60019BB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170006AD")]
		public int Minargs
		{
			[Address(RVA = "0x1603FE8", Offset = "0x1603FE8", Length = "0x8")]
			[Token(Token = "0x60019BA")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1603A10", Offset = "0x1603A10", Length = "0x44")]
		[Token(Token = "0x60019BD")]
		internal ParamInfo(FunctionType ftype, int minargs, int maxargs, XPathResultType[] argTypes) { }

		[Address(RVA = "0x1603FF8", Offset = "0x1603FF8", Length = "0x8")]
		[Token(Token = "0x60019BC")]
		public XPathResultType[] get_ArgTypes() { }

		[Address(RVA = "0x1603FE0", Offset = "0x1603FE0", Length = "0x8")]
		[Token(Token = "0x60019B9")]
		public FunctionType get_FType() { }

		[Address(RVA = "0x1603FF0", Offset = "0x1603FF0", Length = "0x8")]
		[Token(Token = "0x60019BB")]
		public int get_Maxargs() { }

		[Address(RVA = "0x1603FE8", Offset = "0x1603FE8", Length = "0x8")]
		[Token(Token = "0x60019BA")]
		public int get_Minargs() { }

	}

	[Token(Token = "0x4000E20")]
	private static readonly XPathResultType[] s_temparray1; //Field offset: 0x0
	[Token(Token = "0x4000E21")]
	private static readonly XPathResultType[] s_temparray2; //Field offset: 0x8
	[Token(Token = "0x4000E22")]
	private static readonly XPathResultType[] s_temparray3; //Field offset: 0x10
	[Token(Token = "0x4000E23")]
	private static readonly XPathResultType[] s_temparray4; //Field offset: 0x18
	[Token(Token = "0x4000E24")]
	private static readonly XPathResultType[] s_temparray5; //Field offset: 0x20
	[Token(Token = "0x4000E25")]
	private static readonly XPathResultType[] s_temparray6; //Field offset: 0x28
	[Token(Token = "0x4000E26")]
	private static readonly XPathResultType[] s_temparray7; //Field offset: 0x30
	[Token(Token = "0x4000E27")]
	private static readonly XPathResultType[] s_temparray8; //Field offset: 0x38
	[Token(Token = "0x4000E28")]
	private static readonly XPathResultType[] s_temparray9; //Field offset: 0x40
	[Token(Token = "0x4000E29")]
	private static Dictionary<String, ParamInfo> s_functionTable; //Field offset: 0x48
	[Token(Token = "0x4000E2A")]
	private static Dictionary<String, AxisType> s_AxesTable; //Field offset: 0x50
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E1E")]
	private XPathScanner _scanner; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E1F")]
	private int _parseDepth; //Field offset: 0x18

	[Address(RVA = "0x1603D70", Offset = "0x1603D70", Length = "0x270")]
	[Token(Token = "0x60019B8")]
	private static XPathParser() { }

	[Address(RVA = "0x1600CB0", Offset = "0x1600CB0", Length = "0x28")]
	[Token(Token = "0x6001999")]
	private XPathParser(XPathScanner scanner) { }

	[Address(RVA = "0x1601834", Offset = "0x1601834", Length = "0x5C")]
	[Token(Token = "0x60019B4")]
	private void CheckNodeSet(XPathResultType t) { }

	[Address(RVA = "0x16025F8", Offset = "0x16025F8", Length = "0x64")]
	[Token(Token = "0x60019B0")]
	private void CheckToken(LexKind t) { }

	[Address(RVA = "0x1603A54", Offset = "0x1603A54", Length = "0x31C")]
	[Token(Token = "0x60019B6")]
	private static Dictionary<String, AxisType> CreateAxesTable() { }

	[Address(RVA = "0x1602F74", Offset = "0x1602F74", Length = "0xA9C")]
	[Token(Token = "0x60019B5")]
	private static Dictionary<String, ParamInfo> CreateFunctionTable() { }

	[Address(RVA = "0x1602214", Offset = "0x1602214", Length = "0xE8")]
	[Token(Token = "0x60019B7")]
	private AxisType GetAxis() { }

	[Address(RVA = "0x1601890", Offset = "0x1601890", Length = "0xF4")]
	[Token(Token = "0x60019A4")]
	private static bool IsNodeType(XPathScanner scaner) { }

	[Address(RVA = "0x1601984", Offset = "0x1601984", Length = "0xB0")]
	[Token(Token = "0x60019AD")]
	private static bool IsPrimaryExpr(XPathScanner scanner) { }

	[Address(RVA = "0x1602040", Offset = "0x1602040", Length = "0x40")]
	[Token(Token = "0x60019AA")]
	private static bool IsStep(LexKind lexKind) { }

	[Address(RVA = "0x16010F0", Offset = "0x16010F0", Length = "0x14")]
	[Token(Token = "0x60019B2")]
	private void NextLex() { }

	[Address(RVA = "0x16012DC", Offset = "0x16012DC", Length = "0xD8")]
	[Token(Token = "0x60019A0")]
	private AstNode ParseAdditiveExpr(AstNode qyInput) { }

	[Address(RVA = "0x1600FB0", Offset = "0x1600FB0", Length = "0xF4")]
	[Token(Token = "0x600199D")]
	private AstNode ParseAndExpr(AstNode qyInput) { }

	[Address(RVA = "0x1601104", Offset = "0x1601104", Length = "0xD8")]
	[Token(Token = "0x600199E")]
	private AstNode ParseEqualityExpr(AstNode qyInput) { }

	[Address(RVA = "0x1600E58", Offset = "0x1600E58", Length = "0x64")]
	[Token(Token = "0x600199B")]
	private AstNode ParseExpression(AstNode qyInput) { }

	[Address(RVA = "0x1601A34", Offset = "0x1601A34", Length = "0xB0")]
	[Token(Token = "0x60019A6")]
	private AstNode ParseFilterExpr(AstNode qyInput) { }

	[Address(RVA = "0x1601BF0", Offset = "0x1601BF0", Length = "0x180")]
	[Token(Token = "0x60019A8")]
	private AstNode ParseLocationPath(AstNode qyInput) { }

	[Address(RVA = "0x160265C", Offset = "0x160265C", Length = "0x518")]
	[Token(Token = "0x60019AF")]
	private AstNode ParseMethod(AstNode qyInput) { }

	[Address(RVA = "0x16013B4", Offset = "0x16013B4", Length = "0x12C")]
	[Token(Token = "0x60019A1")]
	private AstNode ParseMultiplicativeExpr(AstNode qyInput) { }

	[Address(RVA = "0x16022FC", Offset = "0x16022FC", Length = "0x2FC")]
	[Token(Token = "0x60019AC")]
	private AstNode ParseNodeTest(AstNode qyInput, AxisType axisType, XPathNodeType nodeType) { }

	[Address(RVA = "0x1600EBC", Offset = "0x1600EBC", Length = "0xF4")]
	[Token(Token = "0x600199C")]
	private AstNode ParseOrExpr(AstNode qyInput) { }

	[Address(RVA = "0x16016E8", Offset = "0x16016E8", Length = "0x14C")]
	[Token(Token = "0x60019A5")]
	private AstNode ParsePathExpr(AstNode qyInput) { }

	[Address(RVA = "0x1601FB4", Offset = "0x1601FB4", Length = "0x6C")]
	[Token(Token = "0x60019A7")]
	private AstNode ParsePredicate(AstNode qyInput) { }

	[Address(RVA = "0x1601D70", Offset = "0x1601D70", Length = "0x244")]
	[Token(Token = "0x60019AE")]
	private AstNode ParsePrimaryExpr(AstNode qyInput) { }

	[Address(RVA = "0x16011DC", Offset = "0x16011DC", Length = "0x100")]
	[Token(Token = "0x600199F")]
	private AstNode ParseRelationalExpr(AstNode qyInput) { }

	[Address(RVA = "0x1601AE4", Offset = "0x1601AE4", Length = "0x10C")]
	[Token(Token = "0x60019A9")]
	private AstNode ParseRelativeLocationPath(AstNode qyInput) { }

	[Address(RVA = "0x1602080", Offset = "0x1602080", Length = "0x194")]
	[Token(Token = "0x60019AB")]
	private AstNode ParseStep(AstNode qyInput) { }

	[Address(RVA = "0x16014E0", Offset = "0x16014E0", Length = "0x104")]
	[Token(Token = "0x60019A2")]
	private AstNode ParseUnaryExpr(AstNode qyInput) { }

	[Address(RVA = "0x16015E4", Offset = "0x16015E4", Length = "0x104")]
	[Token(Token = "0x60019A3")]
	private AstNode ParseUnionExpr(AstNode qyInput) { }

	[Address(RVA = "0x1600CD8", Offset = "0x1600CD8", Length = "0xE8")]
	[Token(Token = "0x600199A")]
	public static AstNode ParseXPathExpression(string xpathExpression) { }

	[Address(RVA = "0x1602020", Offset = "0x1602020", Length = "0x20")]
	[Token(Token = "0x60019B1")]
	private void PassToken(LexKind t) { }

	[Address(RVA = "0x16010A4", Offset = "0x16010A4", Length = "0x4C")]
	[Token(Token = "0x60019B3")]
	private bool TestOp(string op) { }

}

