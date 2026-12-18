namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000277")]
internal class Function : AstNode
{
	[Token(Token = "0x2000278")]
	internal enum FunctionType
	{
		FuncLast = 0,
		FuncPosition = 1,
		FuncCount = 2,
		FuncID = 3,
		FuncLocalName = 4,
		FuncNameSpaceUri = 5,
		FuncName = 6,
		FuncString = 7,
		FuncBoolean = 8,
		FuncNumber = 9,
		FuncTrue = 10,
		FuncFalse = 11,
		FuncNot = 12,
		FuncConcat = 13,
		FuncStartsWith = 14,
		FuncContains = 15,
		FuncSubstringBefore = 16,
		FuncSubstringAfter = 17,
		FuncSubstring = 18,
		FuncStringLength = 19,
		FuncNormalize = 20,
		FuncTranslate = 21,
		FuncLang = 22,
		FuncSum = 23,
		FuncFloor = 24,
		FuncCeiling = 25,
		FuncRound = 26,
		FuncUserDefined = 27,
	}

	[Token(Token = "0x4000DE7")]
	internal static XPathResultType[] ReturnTypes; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DE3")]
	private FunctionType _functionType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DE4")]
	private List<AstNode> _argumentList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DE5")]
	private string _name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DE6")]
	private string _prefix; //Field offset: 0x28

	[Token(Token = "0x170006A1")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600994", Offset = "0x1600994", Length = "0x80")]
		[Token(Token = "0x6001986")]
		 get { } //Length: 128
	}

	[Token(Token = "0x170006A0")]
	public virtual AstType Type
	{
		[Address(RVA = "0x160098C", Offset = "0x160098C", Length = "0x8")]
		[Token(Token = "0x6001985")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600A14", Offset = "0x1600A14", Length = "0x94")]
	[Token(Token = "0x6001987")]
	private static Function() { }

	[Address(RVA = "0x1600794", Offset = "0x1600794", Length = "0x98")]
	[Token(Token = "0x6001982")]
	public Function(FunctionType ftype, List<AstNode> argumentList) { }

	[Address(RVA = "0x160082C", Offset = "0x160082C", Length = "0xA4")]
	[Token(Token = "0x6001983")]
	public Function(string prefix, string name, List<AstNode> argumentList) { }

	[Address(RVA = "0x16008D0", Offset = "0x16008D0", Length = "0xBC")]
	[Token(Token = "0x6001984")]
	public Function(FunctionType ftype, AstNode arg) { }

	[Address(RVA = "0x1600994", Offset = "0x1600994", Length = "0x80")]
	[Token(Token = "0x6001986")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x160098C", Offset = "0x160098C", Length = "0x8")]
	[Token(Token = "0x6001985")]
	public virtual AstType get_Type() { }

}

