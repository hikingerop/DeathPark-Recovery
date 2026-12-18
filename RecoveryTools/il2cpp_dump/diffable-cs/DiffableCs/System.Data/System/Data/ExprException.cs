namespace System.Data;

[Token(Token = "0x2000068")]
internal sealed class ExprException
{

	[Address(RVA = "0x1494190", Offset = "0x1494190", Length = "0x68")]
	[Token(Token = "0x60005A5")]
	private static EvaluateException _Eval(string error) { }

	[Address(RVA = "0x14941F8", Offset = "0x14941F8", Length = "0x68")]
	[Token(Token = "0x60005A6")]
	private static EvaluateException _Eval(string error, Exception innerException) { }

	[Address(RVA = "0x14940C0", Offset = "0x14940C0", Length = "0x68")]
	[Token(Token = "0x60005A3")]
	private static InvalidExpressionException _Expr(string error) { }

	[Address(RVA = "0x1494058", Offset = "0x1494058", Length = "0x68")]
	[Token(Token = "0x60005A2")]
	private static OverflowException _Overflow(string error) { }

	[Address(RVA = "0x1494128", Offset = "0x1494128", Length = "0x68")]
	[Token(Token = "0x60005A4")]
	private static SyntaxErrorException _Syntax(string error) { }

	[Address(RVA = "0x1493414", Offset = "0x1493414", Length = "0x40")]
	[Token(Token = "0x60005CA")]
	public static Exception AggregateArgument() { }

	[Address(RVA = "0x1487258", Offset = "0x1487258", Length = "0x50")]
	[Token(Token = "0x60005CB")]
	public static Exception AggregateUnbound(string expr) { }

	[Address(RVA = "0x148F790", Offset = "0x148F790", Length = "0xCC")]
	[Token(Token = "0x60005C3")]
	public static Exception AmbiguousBinop(int op, Type type1, Type type2) { }

	[Address(RVA = "0x1494514", Offset = "0x1494514", Length = "0xC8")]
	[Token(Token = "0x60005C0")]
	public static Exception ArgumentType(string function, int arg, Type type) { }

	[Address(RVA = "0x14945DC", Offset = "0x14945DC", Length = "0xA4")]
	[Token(Token = "0x60005C1")]
	public static Exception ArgumentTypeInteger(string function, int arg) { }

	[Address(RVA = "0x1494680", Offset = "0x1494680", Length = "0x50")]
	[Token(Token = "0x60005C9")]
	internal static EvaluateException BindFailure(string relationName) { }

	[Address(RVA = "0x148783C", Offset = "0x148783C", Length = "0x50")]
	[Token(Token = "0x60005CE")]
	public static Exception ComputeNotAggregate(string expr) { }

	[Address(RVA = "0x14943B8", Offset = "0x14943B8", Length = "0x8C")]
	[Token(Token = "0x60005B6")]
	public static Exception DatatypeConvertion(Type type1, Type type2) { }

	[Address(RVA = "0x1491EF0", Offset = "0x1491EF0", Length = "0x8C")]
	[Token(Token = "0x60005B7")]
	public static Exception DatavalueConvertion(object value, Type type, Exception innerException) { }

	[Address(RVA = "0x1487788", Offset = "0x1487788", Length = "0x40")]
	[Token(Token = "0x60005CC")]
	public static Exception EvalNoContext() { }

	[Address(RVA = "0x1493454", Offset = "0x1493454", Length = "0x40")]
	[Token(Token = "0x60005AD")]
	public static Exception ExpressionTooComplex() { }

	[Address(RVA = "0x14946D0", Offset = "0x14946D0", Length = "0x50")]
	[Token(Token = "0x60005CD")]
	public static Exception ExpressionUnbound(string expr) { }

	[Address(RVA = "0x149209C", Offset = "0x149209C", Length = "0x50")]
	[Token(Token = "0x60005CF")]
	public static Exception FilterConvertion(string expr) { }

	[Address(RVA = "0x1494368", Offset = "0x1494368", Length = "0x50")]
	[Token(Token = "0x60005B2")]
	public static Exception FunctionArgumentCount(string name) { }

	[Address(RVA = "0x1494300", Offset = "0x1494300", Length = "0x68")]
	[Token(Token = "0x60005AC")]
	public static Exception FunctionArgumentOutOfRange(string arg, string func) { }

	[Address(RVA = "0x1493CB0", Offset = "0x1493CB0", Length = "0x50")]
	[Token(Token = "0x60005B9")]
	public static Exception InvalidDate(string date) { }

	[Address(RVA = "0x1494770", Offset = "0x1494770", Length = "0x40")]
	[Token(Token = "0x60005D2")]
	public static Exception InvalidHoursArgument() { }

	[Address(RVA = "0x148D588", Offset = "0x148D588", Length = "0x40")]
	[Token(Token = "0x60005BE")]
	public static Exception InvalidIsSyntax() { }

	[Address(RVA = "0x14947B0", Offset = "0x14947B0", Length = "0x40")]
	[Token(Token = "0x60005D3")]
	public static Exception InvalidMinutesArgument() { }

	[Address(RVA = "0x1494444", Offset = "0x1494444", Length = "0x50")]
	[Token(Token = "0x60005B8")]
	public static Exception InvalidName(string name) { }

	[Address(RVA = "0x1493C60", Offset = "0x1493C60", Length = "0x50")]
	[Token(Token = "0x60005C5")]
	public static Exception InvalidNameBracketing(string name) { }

	[Address(RVA = "0x14900B0", Offset = "0x14900B0", Length = "0x50")]
	[Token(Token = "0x60005BB")]
	public static Exception InvalidPattern(string pat) { }

	[Address(RVA = "0x1493D24", Offset = "0x1493D24", Length = "0x50")]
	[Token(Token = "0x60005AF")]
	public static Exception InvalidString(string str) { }

	[Address(RVA = "0x14947F0", Offset = "0x14947F0", Length = "0x40")]
	[Token(Token = "0x60005D4")]
	public static Exception InvalidTimeZoneRange() { }

	[Address(RVA = "0x1494720", Offset = "0x1494720", Length = "0x50")]
	[Token(Token = "0x60005D1")]
	public static Exception InvalidType(string typeName) { }

	[Address(RVA = "0x1492058", Offset = "0x1492058", Length = "0x44")]
	[Token(Token = "0x60005A7")]
	public static Exception InvokeArgument() { }

	[Address(RVA = "0x14944D4", Offset = "0x14944D4", Length = "0x40")]
	[Token(Token = "0x60005BD")]
	public static Exception InWithoutList() { }

	[Address(RVA = "0x148F434", Offset = "0x148F434", Length = "0x40")]
	[Token(Token = "0x60005BC")]
	public static Exception InWithoutParentheses() { }

	[Address(RVA = "0x1492C08", Offset = "0x1492C08", Length = "0x40")]
	[Token(Token = "0x60005D0")]
	public static Exception LookupArgument() { }

	[Address(RVA = "0x1494830", Offset = "0x1494830", Length = "0x40")]
	[Token(Token = "0x60005D5")]
	public static Exception MismatchKindandTimeSpan() { }

	[Address(RVA = "0x1492670", Offset = "0x1492670", Length = "0x8C")]
	[Token(Token = "0x60005A9")]
	public static Exception MissingOperand(OperatorInfo before) { }

	[Address(RVA = "0x1493188", Offset = "0x1493188", Length = "0x50")]
	[Token(Token = "0x60005C6")]
	public static Exception MissingOperandBefore(string op) { }

	[Address(RVA = "0x1492968", Offset = "0x1492968", Length = "0x50")]
	[Token(Token = "0x60005AA")]
	public static Exception MissingOperator(string token) { }

	[Address(RVA = "0x1492928", Offset = "0x1492928", Length = "0x40")]
	[Token(Token = "0x60005B3")]
	public static Exception MissingRightParen() { }

	[Address(RVA = "0x1494494", Offset = "0x1494494", Length = "0x40")]
	[Token(Token = "0x60005BA")]
	public static Exception NonConstantArgument() { }

	[Address(RVA = "0x1494260", Offset = "0x1494260", Length = "0x50")]
	[Token(Token = "0x60005A8")]
	public static Exception NYI(string moreinfo) { }

	[Address(RVA = "0x148F4F4", Offset = "0x148F4F4", Length = "0x6C")]
	[Token(Token = "0x60005BF")]
	public static Exception Overflow(Type type) { }

	[Address(RVA = "0x1492DAC", Offset = "0x1492DAC", Length = "0x40")]
	[Token(Token = "0x60005B1")]
	public static Exception SyntaxError() { }

	[Address(RVA = "0x1493108", Offset = "0x1493108", Length = "0x40")]
	[Token(Token = "0x60005C7")]
	public static Exception TooManyRightParentheses() { }

	[Address(RVA = "0x14942B0", Offset = "0x14942B0", Length = "0x50")]
	[Token(Token = "0x60005AB")]
	public static Exception TypeMismatch(string expr) { }

	[Address(RVA = "0x148D8E4", Offset = "0x148D8E4", Length = "0xCC")]
	[Token(Token = "0x60005C2")]
	public static Exception TypeMismatchInBinop(int op, Type type1, Type type2) { }

	[Address(RVA = "0x1487308", Offset = "0x1487308", Length = "0x50")]
	[Token(Token = "0x60005AE")]
	public static Exception UnboundName(string name) { }

	[Address(RVA = "0x1486FD4", Offset = "0x1486FD4", Length = "0x50")]
	[Token(Token = "0x60005B0")]
	public static Exception UndefinedFunction(string name) { }

	[Address(RVA = "0x1493494", Offset = "0x1493494", Length = "0x114")]
	[Token(Token = "0x60005B5")]
	public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position) { }

	[Address(RVA = "0x1493370", Offset = "0x1493370", Length = "0xA4")]
	[Token(Token = "0x60005B4")]
	public static Exception UnknownToken(string token, int position) { }

	[Address(RVA = "0x14872A8", Offset = "0x14872A8", Length = "0x60")]
	[Token(Token = "0x60005C8")]
	public static Exception UnresolvedRelation(string name, string expr) { }

	[Address(RVA = "0x1490DC0", Offset = "0x1490DC0", Length = "0x74")]
	[Token(Token = "0x60005D6")]
	public static Exception UnsupportedDataType(Type type) { }

	[Address(RVA = "0x148F474", Offset = "0x148F474", Length = "0x80")]
	[Token(Token = "0x60005C4")]
	public static Exception UnsupportedOperator(int op) { }

}

