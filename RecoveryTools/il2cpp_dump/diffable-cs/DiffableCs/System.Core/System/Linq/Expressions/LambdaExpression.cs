namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LambdaExpressionProxy))]
[Token(Token = "0x200008F")]
public abstract class LambdaExpression : Expression, IParameterProvider
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000183")]
	private readonly Expression _body; //Field offset: 0x10

	[Token(Token = "0x170000A2")]
	public Expression Body
	{
		[Address(RVA = "0x13D6710", Offset = "0x13D6710", Length = "0x8")]
		[Token(Token = "0x6000415")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A0")]
	public string Name
	{
		[Address(RVA = "0x13D66F8", Offset = "0x13D66F8", Length = "0x10")]
		[Token(Token = "0x6000413")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000A1")]
	internal override string NameCore
	{
		[Address(RVA = "0x13D6708", Offset = "0x13D6708", Length = "0x8")]
		[Token(Token = "0x6000414")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700009F")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D66F0", Offset = "0x13D66F0", Length = "0x8")]
		[Token(Token = "0x6000412")]
		 get { } //Length: 8
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x170000A7")]
	internal override int ParameterCount
	{
		[Address(RVA = "0x13D6800", Offset = "0x13D6800", Length = "0x28")]
		[Token(Token = "0x600041C")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700009E")]
	internal abstract Type PublicType
	{
		[Token(Token = "0x6000411")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170000A3")]
	public Type ReturnType
	{
		[Address(RVA = "0x13D6718", Offset = "0x13D6718", Length = "0x88")]
		[Token(Token = "0x6000416")]
		 get { } //Length: 136
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x170000A6")]
	private override int System.Linq.Expressions.IParameterProvider.ParameterCount
	{
		[Address(RVA = "0x13D67F0", Offset = "0x13D67F0", Length = "0x10")]
		[Token(Token = "0x600041B")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170000A4")]
	public bool TailCall
	{
		[Address(RVA = "0x13D67A0", Offset = "0x13D67A0", Length = "0x10")]
		[Token(Token = "0x6000417")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000A5")]
	internal override bool TailCallCore
	{
		[Address(RVA = "0x13D67B0", Offset = "0x13D67B0", Length = "0x8")]
		[Token(Token = "0x6000418")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700009C")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D66E4", Offset = "0x13D66E4", Length = "0xC")]
		[Token(Token = "0x600040F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700009D")]
	internal abstract Type TypeCore
	{
		[Token(Token = "0x6000410")]
		internal get { } //Length: 0
	}

	[Address(RVA = "0x13D6678", Offset = "0x13D6678", Length = "0x6C")]
	[Token(Token = "0x600040E")]
	internal LambdaExpression(Expression body) { }

	[Address(RVA = "0x13D6710", Offset = "0x13D6710", Length = "0x8")]
	[Token(Token = "0x6000415")]
	public Expression get_Body() { }

	[Address(RVA = "0x13D66F8", Offset = "0x13D66F8", Length = "0x10")]
	[Token(Token = "0x6000413")]
	public string get_Name() { }

	[Address(RVA = "0x13D6708", Offset = "0x13D6708", Length = "0x8")]
	[Token(Token = "0x6000414")]
	internal override string get_NameCore() { }

	[Address(RVA = "0x13D66F0", Offset = "0x13D66F0", Length = "0x8")]
	[Token(Token = "0x6000412")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D6800", Offset = "0x13D6800", Length = "0x28")]
	[Token(Token = "0x600041C")]
	internal override int get_ParameterCount() { }

	[Token(Token = "0x6000411")]
	internal abstract Type get_PublicType() { }

	[Address(RVA = "0x13D6718", Offset = "0x13D6718", Length = "0x88")]
	[Token(Token = "0x6000416")]
	public Type get_ReturnType() { }

	[Address(RVA = "0x13D67A0", Offset = "0x13D67A0", Length = "0x10")]
	[Token(Token = "0x6000417")]
	public bool get_TailCall() { }

	[Address(RVA = "0x13D67B0", Offset = "0x13D67B0", Length = "0x8")]
	[Token(Token = "0x6000418")]
	internal override bool get_TailCallCore() { }

	[Address(RVA = "0x13D66E4", Offset = "0x13D66E4", Length = "0xC")]
	[Token(Token = "0x600040F")]
	public virtual Type get_Type() { }

	[Token(Token = "0x6000410")]
	internal abstract Type get_TypeCore() { }

	[Address(RVA = "0x13D67C8", Offset = "0x13D67C8", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x600041A")]
	internal override ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0x13D67F0", Offset = "0x13D67F0", Length = "0x10")]
	[Token(Token = "0x600041B")]
	private override int System.Linq.Expressions.IParameterProvider.get_ParameterCount() { }

	[Address(RVA = "0x13D67B8", Offset = "0x13D67B8", Length = "0x10")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000419")]
	private override ParameterExpression System.Linq.Expressions.IParameterProvider.GetParameter(int index) { }

}

