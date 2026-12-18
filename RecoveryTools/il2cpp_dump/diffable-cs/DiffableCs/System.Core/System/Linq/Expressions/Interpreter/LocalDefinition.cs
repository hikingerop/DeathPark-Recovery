namespace System.Linq.Expressions.Interpreter;

[IsReadOnly]
[Token(Token = "0x20001B5")]
internal struct LocalDefinition
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400037B")]
	private readonly int <Index>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400037C")]
	private readonly ParameterExpression <Parameter>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x170001F4")]
	public int Index
	{
		[Address(RVA = "0x140644C", Offset = "0x140644C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F5")]
	public ParameterExpression Parameter
	{
		[Address(RVA = "0x1406454", Offset = "0x1406454", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1406440", Offset = "0x1406440", Length = "0xC")]
	[Token(Token = "0x600097C")]
	internal LocalDefinition(int localIndex, ParameterExpression parameter) { }

	[Address(RVA = "0x140645C", Offset = "0x140645C", Length = "0x88")]
	[Token(Token = "0x600097F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x140644C", Offset = "0x140644C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097D")]
	public int get_Index() { }

	[Address(RVA = "0x1406454", Offset = "0x1406454", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097E")]
	public ParameterExpression get_Parameter() { }

	[Address(RVA = "0x14064E4", Offset = "0x14064E4", Length = "0x4C")]
	[Token(Token = "0x6000980")]
	public virtual int GetHashCode() { }

}

