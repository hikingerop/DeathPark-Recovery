namespace System.Linq.Expressions;

[Token(Token = "0x200007D")]
internal sealed class ExpressionStringBuilder : ExpressionVisitor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000109")]
	private readonly StringBuilder _out; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010A")]
	private Dictionary<Object, Int32> _ids; //Field offset: 0x18

	[Address(RVA = "0x13D1DD0", Offset = "0x13D1DD0", Length = "0x64")]
	[Token(Token = "0x6000388")]
	private ExpressionStringBuilder() { }

	[Address(RVA = "0x13CAE8C", Offset = "0x13CAE8C", Length = "0x7C")]
	[Token(Token = "0x6000390")]
	internal static string CatchBlockToString(CatchBlock node) { }

	[Address(RVA = "0x13D3894", Offset = "0x13D3894", Length = "0xD0")]
	[Token(Token = "0x60003A8")]
	private void DumpLabel(LabelTarget target) { }

	[Address(RVA = "0x13D1FA8", Offset = "0x13D1FA8", Length = "0x78")]
	[Token(Token = "0x600038F")]
	internal static string ExpressionToString(Expression node) { }

	[Address(RVA = "0x13D1E5C", Offset = "0x13D1E5C", Length = "0x118")]
	[Token(Token = "0x600038C")]
	private int GetId(object o) { }

	[Address(RVA = "0x13D1E58", Offset = "0x13D1E58", Length = "0x4")]
	[Token(Token = "0x600038A")]
	private int GetLabelId(LabelTarget label) { }

	[Address(RVA = "0x13D1F74", Offset = "0x13D1F74", Length = "0x4")]
	[Token(Token = "0x600038B")]
	private int GetParamId(ParameterExpression p) { }

	[Address(RVA = "0x13D2528", Offset = "0x13D2528", Length = "0xFC")]
	[Token(Token = "0x60003A9")]
	private static bool IsBool(Expression node) { }

	[Address(RVA = "0x13D1F78", Offset = "0x13D1F78", Length = "0x18")]
	[Token(Token = "0x600038D")]
	private void Out(string s) { }

	[Address(RVA = "0x13D1F90", Offset = "0x13D1F90", Length = "0x18")]
	[Token(Token = "0x600038E")]
	private void Out(char c) { }

	[Address(RVA = "0x13D299C", Offset = "0x13D299C", Length = "0xB0")]
	[Token(Token = "0x6000398")]
	private void OutMember(Expression instance, MemberInfo member) { }

	[Address(RVA = "0x13D1E3C", Offset = "0x13D1E3C", Length = "0x1C")]
	[Token(Token = "0x6000389")]
	public virtual string ToString() { }

	[Address(RVA = "0x13D2020", Offset = "0x13D2020", Length = "0x508")]
	[Token(Token = "0x6000393")]
	protected private virtual Expression VisitBinary(BinaryExpression node) { }

	[Address(RVA = "0x13D3450", Offset = "0x13D3450", Length = "0x310")]
	[Token(Token = "0x600039F")]
	protected private virtual Expression VisitBlock(BlockExpression node) { }

	[Address(RVA = "0x13D3B1C", Offset = "0x13D3B1C", Length = "0x108")]
	[Token(Token = "0x60003A4")]
	protected virtual CatchBlock VisitCatchBlock(CatchBlock node) { }

	[Address(RVA = "0x13D2734", Offset = "0x13D2734", Length = "0x100")]
	[Token(Token = "0x6000396")]
	protected private virtual Expression VisitConditional(ConditionalExpression node) { }

	[Address(RVA = "0x13D2834", Offset = "0x13D2834", Length = "0x168")]
	[Token(Token = "0x6000397")]
	protected private virtual Expression VisitConstant(ConstantExpression node) { }

	[Address(RVA = "0x13D3760", Offset = "0x13D3760", Length = "0xB0")]
	[Token(Token = "0x60003A0")]
	protected private virtual Expression VisitDefault(DefaultExpression node) { }

	[Address(RVA = "0xF23E04", Offset = "0xF23E04", Length = "0x78")]
	[Token(Token = "0x6000391")]
	private void VisitExpressions(char open, ReadOnlyCollection<T> expressions, char close) { }

	[Address(RVA = "0xF23E7C", Offset = "0xF23E7C", Length = "0x2BC")]
	[Token(Token = "0x6000392")]
	private void VisitExpressions(char open, ReadOnlyCollection<T> expressions, char close, string seperator) { }

	[Address(RVA = "0x13D3F54", Offset = "0x13D3F54", Length = "0x1F0")]
	[Token(Token = "0x60003A7")]
	protected private virtual Expression VisitExtension(Expression node) { }

	[Address(RVA = "0x13D3964", Offset = "0x13D3964", Length = "0x158")]
	[Token(Token = "0x60003A2")]
	protected private virtual Expression VisitGoto(GotoExpression node) { }

	[Address(RVA = "0x13D3C84", Offset = "0x13D3C84", Length = "0x188")]
	[Token(Token = "0x60003A6")]
	protected private virtual Expression VisitIndex(IndexExpression node) { }

	[Address(RVA = "0x13D2AA4", Offset = "0x13D2AA4", Length = "0x118")]
	[Token(Token = "0x600039A")]
	protected private virtual Expression VisitInvocation(InvocationExpression node) { }

	[Address(RVA = "0x13D3810", Offset = "0x13D3810", Length = "0x84")]
	[Token(Token = "0x60003A1")]
	protected private virtual Expression VisitLabel(LabelExpression node) { }

	[Address(RVA = "0xF24138", Offset = "0xF24138", Length = "0x194")]
	[Token(Token = "0x6000395")]
	protected private virtual Expression VisitLambda(Expression<T> node) { }

	[Address(RVA = "0x13D3ABC", Offset = "0x13D3ABC", Length = "0x60")]
	[Token(Token = "0x60003A3")]
	protected private virtual Expression VisitLoop(LoopExpression node) { }

	[Address(RVA = "0x13D2A4C", Offset = "0x13D2A4C", Length = "0x4C")]
	[Token(Token = "0x6000399")]
	protected private virtual Expression VisitMember(MemberExpression node) { }

	[Address(RVA = "0x13D2BBC", Offset = "0x13D2BBC", Length = "0x1F0")]
	[Token(Token = "0x600039B")]
	protected private virtual Expression VisitMethodCall(MethodCallExpression node) { }

	[Address(RVA = "0x13D2DB8", Offset = "0x13D2DB8", Length = "0x12C")]
	[Token(Token = "0x600039C")]
	protected private virtual Expression VisitNewArray(NewArrayExpression node) { }

	[Address(RVA = "0x13D2624", Offset = "0x13D2624", Length = "0x104")]
	[Token(Token = "0x6000394")]
	protected private virtual Expression VisitParameter(ParameterExpression node) { }

	[Address(RVA = "0x13D3C24", Offset = "0x13D3C24", Length = "0x60")]
	[Token(Token = "0x60003A5")]
	protected private virtual Expression VisitTry(TryExpression node) { }

	[Address(RVA = "0x13D2EE4", Offset = "0x13D2EE4", Length = "0x10C")]
	[Token(Token = "0x600039D")]
	protected private virtual Expression VisitTypeBinary(TypeBinaryExpression node) { }

	[Address(RVA = "0x13D2FF0", Offset = "0x13D2FF0", Length = "0x460")]
	[Token(Token = "0x600039E")]
	protected private virtual Expression VisitUnary(UnaryExpression node) { }

}

