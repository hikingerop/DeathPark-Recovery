namespace MS.Internal.Xml.XPath;

[Token(Token = "0x200027B")]
internal class Operator : AstNode
{
	[Token(Token = "0x200027C")]
	internal enum Op
	{
		INVALID = 0,
		OR = 1,
		AND = 2,
		EQ = 3,
		NE = 4,
		LT = 5,
		LE = 6,
		GT = 7,
		GE = 8,
		PLUS = 9,
		MINUS = 10,
		MUL = 11,
		DIV = 12,
		MOD = 13,
		UNION = 14,
	}

	[Token(Token = "0x4000E08")]
	private static Op[] s_invertOp; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E09")]
	private Op _opType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E0A")]
	private AstNode _opnd1; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E0B")]
	private AstNode _opnd2; //Field offset: 0x20

	[Token(Token = "0x170006A7")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600BA8", Offset = "0x1600BA8", Length = "0x20")]
		[Token(Token = "0x6001991")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170006A6")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600BA0", Offset = "0x1600BA0", Length = "0x8")]
		[Token(Token = "0x6001990")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600BC8", Offset = "0x1600BC8", Length = "0x94")]
	[Token(Token = "0x6001992")]
	private static Operator() { }

	[Address(RVA = "0x1600B64", Offset = "0x1600B64", Length = "0x3C")]
	[Token(Token = "0x600198F")]
	public Operator(Op op, AstNode opnd1, AstNode opnd2) { }

	[Address(RVA = "0x1600BA8", Offset = "0x1600BA8", Length = "0x20")]
	[Token(Token = "0x6001991")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600BA0", Offset = "0x1600BA0", Length = "0x8")]
	[Token(Token = "0x6001990")]
	public virtual AstType get_Type() { }

}

