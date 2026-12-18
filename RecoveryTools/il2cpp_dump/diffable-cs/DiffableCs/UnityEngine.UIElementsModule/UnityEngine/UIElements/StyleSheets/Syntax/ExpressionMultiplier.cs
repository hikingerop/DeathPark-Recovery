namespace UnityEngine.UIElements.StyleSheets.Syntax;

[Token(Token = "0x20005DE")]
internal struct ExpressionMultiplier
{
	[Token(Token = "0x40015B0")]
	public const int Infinity = 100; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015B1")]
	private ExpressionMultiplierType m_Type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40015B2")]
	public int min; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40015B3")]
	public int max; //Field offset: 0x8

	[Token(Token = "0x17000A8C")]
	public ExpressionMultiplierType type
	{
		[Address(RVA = "0x1C084DC", Offset = "0x1C084DC", Length = "0x8")]
		[Token(Token = "0x60028D5")]
		 get { } //Length: 8
		[Address(RVA = "0x1C09A50", Offset = "0x1C09A50", Length = "0x4")]
		[Token(Token = "0x60028D6")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x1C09A40", Offset = "0x1C09A40", Length = "0x10")]
	[Token(Token = "0x60028D7")]
	public ExpressionMultiplier(ExpressionMultiplierType type = 0) { }

	[Address(RVA = "0x1C084DC", Offset = "0x1C084DC", Length = "0x8")]
	[Token(Token = "0x60028D5")]
	public ExpressionMultiplierType get_type() { }

	[Address(RVA = "0x1C09A50", Offset = "0x1C09A50", Length = "0x4")]
	[Token(Token = "0x60028D6")]
	public void set_type(ExpressionMultiplierType value) { }

	[Address(RVA = "0x1C09A54", Offset = "0x1C09A54", Length = "0x60")]
	[Token(Token = "0x60028D8")]
	private void SetType(ExpressionMultiplierType value) { }

}

