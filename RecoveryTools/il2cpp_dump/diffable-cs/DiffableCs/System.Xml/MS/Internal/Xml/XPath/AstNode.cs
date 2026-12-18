namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000272")]
internal abstract class AstNode
{
	[Token(Token = "0x2000273")]
	internal enum AstType
	{
		Axis = 0,
		Operator = 1,
		Filter = 2,
		ConstantOperand = 3,
		Function = 4,
		Group = 5,
		Root = 6,
		Variable = 7,
		Error = 8,
	}


	[Token(Token = "0x17000694")]
	public abstract XPathResultType ReturnType
	{
		[Token(Token = "0x6001970")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000693")]
	public abstract AstType Type
	{
		[Token(Token = "0x600196F")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1600628", Offset = "0x1600628", Length = "0x8")]
	[Token(Token = "0x6001971")]
	protected AstNode() { }

	[Token(Token = "0x6001970")]
	public abstract XPathResultType get_ReturnType() { }

	[Token(Token = "0x600196F")]
	public abstract AstType get_Type() { }

}

