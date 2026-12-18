namespace System.Dynamic.Utils;

[Extension]
[Token(Token = "0x200027F")]
internal static class ExpressionUtils
{

	[Address(RVA = "0x141D9AC", Offset = "0x141D9AC", Length = "0x94")]
	[Token(Token = "0x6000C78")]
	internal static ParameterInfo[] GetParametersForValidation(MethodBase method, ExpressionType nodeKind) { }

	[Address(RVA = "0x141E184", Offset = "0x141E184", Length = "0x8")]
	[Token(Token = "0x6000C75")]
	public static void RequiresCanRead(Expression expression, string paramName) { }

	[Address(RVA = "0x141DCFC", Offset = "0x141DCFC", Length = "0x1B8")]
	[Token(Token = "0x6000C76")]
	public static void RequiresCanRead(Expression expression, string paramName, int idx) { }

	[Address(RVA = "0xF242CC", Offset = "0xF242CC", Length = "0x114")]
	[Token(Token = "0x6000C71")]
	public static T ReturnObject(object collectionOrT) { }

	[Address(RVA = "0xF243E0", Offset = "0xF243E0", Length = "0xF0")]
	[Token(Token = "0x6000C70")]
	public static ReadOnlyCollection<T> ReturnReadOnly(ref IReadOnlyList<T>& collection) { }

	[Address(RVA = "0xF244D0", Offset = "0xF244D0", Length = "0x130")]
	[Token(Token = "0x6000C79")]
	internal static bool SameElements(ref IEnumerable<T>& replacement, IReadOnlyList<T> current) { }

	[Address(RVA = "0xF24600", Offset = "0xF24600", Length = "0x460")]
	[Token(Token = "0x6000C7A")]
	private static bool SameElementsInCollection(ICollection<T> replacement, IReadOnlyList<T> current) { }

	[Address(RVA = "0x141E068", Offset = "0x141E068", Length = "0x11C")]
	[Token(Token = "0x6000C77")]
	public static bool TryQuote(Type parameterType, ref Expression argument) { }

	[Address(RVA = "0x141DA40", Offset = "0x141DA40", Length = "0xAC")]
	[Token(Token = "0x6000C73")]
	public static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, ParameterInfo[] pis) { }

	[Address(RVA = "0x141E334", Offset = "0x141E334", Length = "0xD4")]
	[Extension]
	[Token(Token = "0x6000C7B")]
	public static void ValidateArgumentCount(LambdaExpression lambda) { }

	[Address(RVA = "0x141D6BC", Offset = "0x141D6BC", Length = "0x2F0")]
	[Token(Token = "0x6000C72")]
	public static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression>& arguments, string methodParamName) { }

	[Address(RVA = "0x141DAEC", Offset = "0x141DAEC", Length = "0x210")]
	[Token(Token = "0x6000C74")]
	public static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arguments, ParameterInfo pi, string methodParamName, string argumentParamName, int index = -1) { }

}

