namespace System.Linq.Expressions;

[Token(Token = "0x200007F")]
public abstract class ExpressionVisitor
{

	[Address(RVA = "0x13D1E34", Offset = "0x13D1E34", Length = "0x8")]
	[Token(Token = "0x60003AA")]
	protected ExpressionVisitor() { }

	[Address(RVA = "0x13D4494", Offset = "0x13D4494", Length = "0x168")]
	[Token(Token = "0x60003C8")]
	private static BinaryExpression ValidateBinary(BinaryExpression before, BinaryExpression after) { }

	[Address(RVA = "0x13D5514", Offset = "0x13D5514", Length = "0xCC")]
	[Token(Token = "0x60003C9")]
	private static void ValidateChildType(Type before, Type after, string methodName) { }

	[Address(RVA = "0x13D5408", Offset = "0x13D5408", Length = "0x10C")]
	[Token(Token = "0x60003C7")]
	private static UnaryExpression ValidateUnary(UnaryExpression before, UnaryExpression after) { }

	[Address(RVA = "0xF24A60", Offset = "0xF24A60", Length = "0x3D8")]
	[Token(Token = "0x60003AF")]
	public static ReadOnlyCollection<T> Visit(ReadOnlyCollection<T> nodes, Func<T, T> elementVisitor) { }

	[Address(RVA = "0x13D4144", Offset = "0x13D4144", Length = "0x24")]
	[Token(Token = "0x60003AB")]
	public override Expression Visit(Expression node) { }

	[Address(RVA = "0x13D4168", Offset = "0x13D4168", Length = "0x244")]
	[Token(Token = "0x60003AC")]
	public ReadOnlyCollection<Expression> Visit(ReadOnlyCollection<Expression> nodes) { }

	[Address(RVA = "0xF24E38", Offset = "0xF24E38", Length = "0xCC")]
	[Token(Token = "0x60003B0")]
	public T VisitAndConvert(T node, string callerName) { }

	[Address(RVA = "0xF24F04", Offset = "0xF24F04", Length = "0x25C")]
	[Token(Token = "0x60003B1")]
	public ReadOnlyCollection<T> VisitAndConvert(ReadOnlyCollection<T> nodes, string callerName) { }

	[Address(RVA = "0x13D43AC", Offset = "0x13D43AC", Length = "0x8")]
	[Token(Token = "0x60003AD")]
	private Expression[] VisitArguments(IArgumentProvider nodes) { }

	[Address(RVA = "0x13D43BC", Offset = "0x13D43BC", Length = "0xD8")]
	[Token(Token = "0x60003B2")]
	protected private override Expression VisitBinary(BinaryExpression node) { }

	[Address(RVA = "0x13D45FC", Offset = "0x13D45FC", Length = "0xF4")]
	[Token(Token = "0x60003B3")]
	protected private override Expression VisitBlock(BlockExpression node) { }

	[Address(RVA = "0x13D4F64", Offset = "0x13D4F64", Length = "0xBC")]
	[Token(Token = "0x60003C3")]
	protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

	[Address(RVA = "0x13D46F0", Offset = "0x13D46F0", Length = "0x8C")]
	[Token(Token = "0x60003B4")]
	protected private override Expression VisitConditional(ConditionalExpression node) { }

	[Address(RVA = "0x13D477C", Offset = "0x13D477C", Length = "0x8")]
	[Token(Token = "0x60003B5")]
	protected private override Expression VisitConstant(ConstantExpression node) { }

	[Address(RVA = "0x13D4784", Offset = "0x13D4784", Length = "0x8")]
	[Token(Token = "0x60003B6")]
	protected private override Expression VisitDefault(DefaultExpression node) { }

	[Address(RVA = "0x13D478C", Offset = "0x13D478C", Length = "0x24")]
	[Token(Token = "0x60003B7")]
	protected private override Expression VisitExtension(Expression node) { }

	[Address(RVA = "0x13D47B0", Offset = "0x13D47B0", Length = "0x5C")]
	[Token(Token = "0x60003B8")]
	protected private override Expression VisitGoto(GotoExpression node) { }

	[Address(RVA = "0x13D4C38", Offset = "0x13D4C38", Length = "0x74")]
	[Token(Token = "0x60003BF")]
	protected private override Expression VisitIndex(IndexExpression node) { }

	[Address(RVA = "0x13D48C8", Offset = "0x13D48C8", Length = "0x80")]
	[Token(Token = "0x60003B9")]
	protected private override Expression VisitInvocation(InvocationExpression node) { }

	[Address(RVA = "0x13D4950", Offset = "0x13D4950", Length = "0x5C")]
	[Token(Token = "0x60003BB")]
	protected private override Expression VisitLabel(LabelExpression node) { }

	[Address(RVA = "0x13D4948", Offset = "0x13D4948", Length = "0x8")]
	[Token(Token = "0x60003BA")]
	protected override LabelTarget VisitLabelTarget(LabelTarget node) { }

	[Address(RVA = "0xF25160", Offset = "0xF25160", Length = "0xB0")]
	[Token(Token = "0x60003BC")]
	protected private override Expression VisitLambda(Expression<T> node) { }

	[Address(RVA = "0x13D4A44", Offset = "0x13D4A44", Length = "0x84")]
	[Token(Token = "0x60003BD")]
	protected private override Expression VisitLoop(LoopExpression node) { }

	[Address(RVA = "0x13D4B74", Offset = "0x13D4B74", Length = "0x30")]
	[Token(Token = "0x60003BE")]
	protected private override Expression VisitMember(MemberExpression node) { }

	[Address(RVA = "0x13D4D28", Offset = "0x13D4D28", Length = "0xA4")]
	[Token(Token = "0x60003C0")]
	protected private override Expression VisitMethodCall(MethodCallExpression node) { }

	[Address(RVA = "0x13D4DCC", Offset = "0x13D4DCC", Length = "0x28")]
	[Token(Token = "0x60003C1")]
	protected private override Expression VisitNewArray(NewArrayExpression node) { }

	[Address(RVA = "0x13D4F5C", Offset = "0x13D4F5C", Length = "0x8")]
	[Token(Token = "0x60003C2")]
	protected private override Expression VisitParameter(ParameterExpression node) { }

	[Address(RVA = "0x13D43B4", Offset = "0x13D43B4", Length = "0x8")]
	[Token(Token = "0x60003AE")]
	private ParameterExpression[] VisitParameters(IParameterProvider nodes, string callerName) { }

	[Address(RVA = "0x13D5020", Offset = "0x13D5020", Length = "0x104")]
	[Token(Token = "0x60003C4")]
	protected private override Expression VisitTry(TryExpression node) { }

	[Address(RVA = "0x13D5220", Offset = "0x13D5220", Length = "0x30")]
	[Token(Token = "0x60003C5")]
	protected private override Expression VisitTypeBinary(TypeBinaryExpression node) { }

	[Address(RVA = "0x13D530C", Offset = "0x13D530C", Length = "0x3C")]
	[Token(Token = "0x60003C6")]
	protected private override Expression VisitUnary(UnaryExpression node) { }

}

