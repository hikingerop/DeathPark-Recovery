namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(BinaryExpressionProxy))]
[Token(Token = "0x2000041")]
public class BinaryExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D0")]
	private readonly Expression <Right>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D1")]
	private readonly Expression <Left>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000040")]
	public virtual bool CanReduce
	{
		[Address(RVA = "0x13B01F0", Offset = "0x13B01F0", Length = "0x24")]
		[Token(Token = "0x600018E")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000044")]
	public LambdaExpression Conversion
	{
		[Address(RVA = "0x13B03BC", Offset = "0x13B03BC", Length = "0xC")]
		[Token(Token = "0x600019A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000045")]
	public bool IsLifted
	{
		[Address(RVA = "0x13B24CC", Offset = "0x13B24CC", Length = "0x190")]
		[Token(Token = "0x600019C")]
		 get { } //Length: 400
	}

	[Token(Token = "0x17000047")]
	internal bool IsLiftedLogical
	{
		[Address(RVA = "0x13B2680", Offset = "0x13B2680", Length = "0x168")]
		[Token(Token = "0x600019F")]
		internal get { } //Length: 360
	}

	[Token(Token = "0x17000046")]
	public bool IsLiftedToNull
	{
		[Address(RVA = "0x13B07AC", Offset = "0x13B07AC", Length = "0x8C")]
		[Token(Token = "0x600019D")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000048")]
	internal bool IsReferenceComparison
	{
		[Address(RVA = "0x13B03C8", Offset = "0x13B03C8", Length = "0xD4")]
		[Token(Token = "0x60001A0")]
		internal get { } //Length: 212
	}

	[Token(Token = "0x17000042")]
	public Expression Left
	{
		[Address(RVA = "0x13B022C", Offset = "0x13B022C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000191")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000043")]
	public MethodInfo Method
	{
		[Address(RVA = "0x13B0234", Offset = "0x13B0234", Length = "0xC")]
		[Token(Token = "0x6000192")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000041")]
	public Expression Right
	{
		[Address(RVA = "0x13B0224", Offset = "0x13B0224", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000190")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13B0178", Offset = "0x13B0178", Length = "0x70")]
	[Token(Token = "0x600018D")]
	internal BinaryExpression(Expression left, Expression right) { }

	[Address(RVA = "0x13B265C", Offset = "0x13B265C", Length = "0x24")]
	[Token(Token = "0x600019E")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13B01F0", Offset = "0x13B01F0", Length = "0x24")]
	[Token(Token = "0x600018E")]
	public virtual bool get_CanReduce() { }

	[Address(RVA = "0x13B03BC", Offset = "0x13B03BC", Length = "0xC")]
	[Token(Token = "0x600019A")]
	public LambdaExpression get_Conversion() { }

	[Address(RVA = "0x13B24CC", Offset = "0x13B24CC", Length = "0x190")]
	[Token(Token = "0x600019C")]
	public bool get_IsLifted() { }

	[Address(RVA = "0x13B2680", Offset = "0x13B2680", Length = "0x168")]
	[Token(Token = "0x600019F")]
	internal bool get_IsLiftedLogical() { }

	[Address(RVA = "0x13B07AC", Offset = "0x13B07AC", Length = "0x8C")]
	[Token(Token = "0x600019D")]
	public bool get_IsLiftedToNull() { }

	[Address(RVA = "0x13B03C8", Offset = "0x13B03C8", Length = "0xD4")]
	[Token(Token = "0x60001A0")]
	internal bool get_IsReferenceComparison() { }

	[Address(RVA = "0x13B022C", Offset = "0x13B022C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000191")]
	public Expression get_Left() { }

	[Address(RVA = "0x13B0234", Offset = "0x13B0234", Length = "0xC")]
	[Token(Token = "0x6000192")]
	public MethodInfo get_Method() { }

	[Address(RVA = "0x13B0224", Offset = "0x13B0224", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000190")]
	public Expression get_Right() { }

	[Address(RVA = "0x13B1C5C", Offset = "0x13B1C5C", Length = "0x44")]
	[Token(Token = "0x6000196")]
	private static ExpressionType GetBinaryOpFromAssignmentOp(ExpressionType op) { }

	[Address(RVA = "0x13B24C4", Offset = "0x13B24C4", Length = "0x8")]
	[Token(Token = "0x600019B")]
	internal override LambdaExpression GetConversion() { }

	[Address(RVA = "0x13B0240", Offset = "0x13B0240", Length = "0x8")]
	[Token(Token = "0x6000193")]
	internal override MethodInfo GetMethod() { }

	[Address(RVA = "0x13B0214", Offset = "0x13B0214", Length = "0x10")]
	[Token(Token = "0x600018F")]
	private static bool IsOpAssignment(ExpressionType op) { }

	[Address(RVA = "0x13B1268", Offset = "0x13B1268", Length = "0x78")]
	[Token(Token = "0x6000195")]
	public virtual Expression Reduce() { }

	[Address(RVA = "0x13B16F4", Offset = "0x13B16F4", Length = "0x464")]
	[Token(Token = "0x6000199")]
	private Expression ReduceIndex() { }

	[Address(RVA = "0x13B12E0", Offset = "0x13B12E0", Length = "0x414")]
	[Token(Token = "0x6000198")]
	private Expression ReduceMember() { }

	[Address(RVA = "0x13B27E8", Offset = "0x13B27E8", Length = "0x680")]
	[Token(Token = "0x60001A1")]
	internal Expression ReduceUserdefinedLifted() { }

	[Address(RVA = "0x13B1B58", Offset = "0x13B1B58", Length = "0x104")]
	[Token(Token = "0x6000197")]
	private Expression ReduceVariable() { }

	[Address(RVA = "0x13B0248", Offset = "0x13B0248", Length = "0x174")]
	[Token(Token = "0x6000194")]
	public BinaryExpression Update(Expression left, LambdaExpression conversion, Expression right) { }

}

