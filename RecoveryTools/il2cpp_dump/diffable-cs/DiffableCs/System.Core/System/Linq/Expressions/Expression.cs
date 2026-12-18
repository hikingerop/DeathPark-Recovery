namespace System.Linq.Expressions;

[Token(Token = "0x2000048")]
public abstract class Expression
{
	[Token(Token = "0x2000049")]
	public class BinaryExpressionProxy
	{

	}

	[Token(Token = "0x200004A")]
	public class BlockExpressionProxy
	{

	}

	[Token(Token = "0x200004B")]
	public class CatchBlockProxy
	{

	}

	[Token(Token = "0x200004C")]
	public class ConditionalExpressionProxy
	{

	}

	[Token(Token = "0x200004D")]
	public class ConstantExpressionProxy
	{

	}

	[Token(Token = "0x200004E")]
	public class DebugInfoExpressionProxy
	{

	}

	[Token(Token = "0x200004F")]
	public class DefaultExpressionProxy
	{

	}

	[Token(Token = "0x2000063")]
	private class ExtensionInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DB")]
		internal readonly ExpressionType NodeType; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000DC")]
		internal readonly Type Type; //Field offset: 0x18

	}

	[Token(Token = "0x2000050")]
	public class GotoExpressionProxy
	{

	}

	[Token(Token = "0x2000051")]
	public class IndexExpressionProxy
	{

	}

	[Token(Token = "0x2000052")]
	public class InvocationExpressionProxy
	{

	}

	[Token(Token = "0x2000053")]
	public class LabelExpressionProxy
	{

	}

	[Token(Token = "0x2000054")]
	public class LambdaExpressionProxy
	{

	}

	[Token(Token = "0x2000055")]
	public class ListInitExpressionProxy
	{

	}

	[Token(Token = "0x2000056")]
	public class LoopExpressionProxy
	{

	}

	[Token(Token = "0x2000057")]
	public class MemberExpressionProxy
	{

	}

	[Token(Token = "0x2000058")]
	public class MemberInitExpressionProxy
	{

	}

	[Token(Token = "0x2000059")]
	public class MethodCallExpressionProxy
	{

	}

	[Token(Token = "0x200005A")]
	public class NewArrayExpressionProxy
	{

	}

	[Token(Token = "0x200005B")]
	public class NewExpressionProxy
	{

	}

	[Token(Token = "0x200005C")]
	public class ParameterExpressionProxy
	{

	}

	[Token(Token = "0x200005D")]
	public class RuntimeVariablesExpressionProxy
	{

	}

	[Token(Token = "0x200005E")]
	public class SwitchCaseProxy
	{

	}

	[Token(Token = "0x200005F")]
	public class SwitchExpressionProxy
	{

	}

	[Token(Token = "0x2000060")]
	public class TryExpressionProxy
	{

	}

	[Token(Token = "0x2000061")]
	public class TypeBinaryExpressionProxy
	{

	}

	[Token(Token = "0x2000062")]
	public class UnaryExpressionProxy
	{

	}

	[Token(Token = "0x40000D8")]
	private static readonly CacheDict<Type, MethodInfo> s_lambdaDelegateCache; //Field offset: 0x0
	[Token(Token = "0x40000D9")]
	private static CacheDict<Type, Func`5<Expression, String, Boolean, ReadOnlyCollection`1<ParameterExpression>, LambdaExpression>> s_lambdaFactories; //Field offset: 0x8
	[Token(Token = "0x40000DA")]
	private static ConditionalWeakTable<Expression, ExtensionInfo> s_legacyCtorSupportTable; //Field offset: 0x10

	[Token(Token = "0x17000053")]
	public override bool CanReduce
	{
		[Address(RVA = "0x13BE748", Offset = "0x13BE748", Length = "0x8")]
		[Token(Token = "0x6000210")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public override ExpressionType NodeType
	{
		[Address(RVA = "0x13BE560", Offset = "0x13BE560", Length = "0xF4")]
		[Token(Token = "0x600020E")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000052")]
	public override Type Type
	{
		[Address(RVA = "0x13BE654", Offset = "0x13BE654", Length = "0xF4")]
		[Token(Token = "0x600020F")]
		 get { } //Length: 244
	}

	[Address(RVA = "0x13C95F0", Offset = "0x13C95F0", Length = "0x90")]
	[Token(Token = "0x6000289")]
	private static Expression() { }

	[Address(RVA = "0x13B01E8", Offset = "0x13B01E8", Length = "0x8")]
	[Token(Token = "0x600020D")]
	protected Expression() { }

	[Address(RVA = "0x13BE910", Offset = "0x13BE910", Length = "0x24")]
	[Token(Token = "0x6000213")]
	protected private override Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13B6040", Offset = "0x13B6040", Length = "0x238")]
	[Token(Token = "0x60001D7")]
	public static BinaryExpression Add(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13B98F4", Offset = "0x13B98F4", Length = "0x28C")]
	[Token(Token = "0x60001D8")]
	public static BinaryExpression AddAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13BB3CC", Offset = "0x13BB3CC", Length = "0x28C")]
	[Token(Token = "0x60001DA")]
	public static BinaryExpression AddAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B6278", Offset = "0x13B6278", Length = "0x23C")]
	[Token(Token = "0x60001DB")]
	public static BinaryExpression AddChecked(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13B75DC", Offset = "0x13B75DC", Length = "0x23C")]
	[Token(Token = "0x60001EE")]
	public static BinaryExpression And(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13B7818", Offset = "0x13B7818", Length = "0x4EC")]
	[Token(Token = "0x60001D3")]
	public static BinaryExpression AndAlso(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BC294", Offset = "0x13BC294", Length = "0x68")]
	[Token(Token = "0x60001D2")]
	public static BinaryExpression AndAlso(Expression left, Expression right) { }

	[Address(RVA = "0x13B9B80", Offset = "0x13B9B80", Length = "0x28C")]
	[Token(Token = "0x60001EF")]
	public static BinaryExpression AndAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13C4B28", Offset = "0x13C4B28", Length = "0xB4")]
	[Token(Token = "0x600025D")]
	private static MethodInfo ApplyTypeArgs(MethodInfo m, Type[] typeArgs) { }

	[Address(RVA = "0x13BF0A8", Offset = "0x13BF0A8", Length = "0x458")]
	[Token(Token = "0x6000222")]
	public static IndexExpression ArrayAccess(Expression array, IEnumerable<Expression> indexes) { }

	[Address(RVA = "0x13BF500", Offset = "0x13BF500", Length = "0x64")]
	[Token(Token = "0x6000221")]
	public static IndexExpression ArrayAccess(Expression array, Expression[] indexes) { }

	[Address(RVA = "0x13B92F0", Offset = "0x13B92F0", Length = "0x1CC")]
	[Token(Token = "0x60001F6")]
	public static BinaryExpression ArrayIndex(Expression array, Expression index) { }

	[Address(RVA = "0x13C7388", Offset = "0x13C7388", Length = "0x1B0")]
	[Token(Token = "0x600027E")]
	public static UnaryExpression ArrayLength(Expression array) { }

	[Address(RVA = "0x13B1E84", Offset = "0x13B1E84", Length = "0x1EC")]
	[Token(Token = "0x60001B3")]
	public static BinaryExpression Assign(Expression left, Expression right) { }

	[Address(RVA = "0x13BC84C", Offset = "0x13BC84C", Length = "0x124")]
	[Token(Token = "0x60001F9")]
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13BC6A0", Offset = "0x13BC6A0", Length = "0xBC")]
	[Token(Token = "0x60001F7")]
	public static BlockExpression Block(Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13BCAC0", Offset = "0x13BCAC0", Length = "0x8C")]
	[Token(Token = "0x60001FB")]
	public static BlockExpression Block(IEnumerable<Expression> expressions) { }

	[Address(RVA = "0x13BCB4C", Offset = "0x13BCB4C", Length = "0x88")]
	[Token(Token = "0x60001FC")]
	public static BlockExpression Block(Type type, Expression[] expressions) { }

	[Address(RVA = "0x13BCBD4", Offset = "0x13BCBD4", Length = "0x9C")]
	[Token(Token = "0x60001FD")]
	public static BlockExpression Block(Type type, IEnumerable<Expression> expressions) { }

	[Address(RVA = "0x13BCE8C", Offset = "0x13BCE8C", Length = "0x64")]
	[Token(Token = "0x60001FE")]
	public static BlockExpression Block(IEnumerable<ParameterExpression> variables, Expression[] expressions) { }

	[Address(RVA = "0x13BCEF0", Offset = "0x13BCEF0", Length = "0x6C")]
	[Token(Token = "0x60001FF")]
	public static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, Expression[] expressions) { }

	[Address(RVA = "0x13B22AC", Offset = "0x13B22AC", Length = "0x174")]
	[Token(Token = "0x6000200")]
	public static BlockExpression Block(IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions) { }

	[Address(RVA = "0x13BC75C", Offset = "0x13BC75C", Length = "0xF0")]
	[Token(Token = "0x60001F8")]
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13BCC70", Offset = "0x13BCC70", Length = "0x21C")]
	[Token(Token = "0x6000201")]
	public static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions) { }

	[Address(RVA = "0x13BC970", Offset = "0x13BC970", Length = "0x150")]
	[Token(Token = "0x60001FA")]
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13BD950", Offset = "0x13BD950", Length = "0x360")]
	[Token(Token = "0x6000202")]
	private static BlockExpression BlockCore(Type type, ReadOnlyCollection<ParameterExpression> variables, ReadOnlyCollection<Expression> expressions) { }

	[Address(RVA = "0x13BE93C", Offset = "0x13BE93C", Length = "0x90")]
	[Token(Token = "0x6000218")]
	public static GotoExpression Break(LabelTarget target) { }

	[Address(RVA = "0x13C36D4", Offset = "0x13C36D4", Length = "0x6C")]
	[Token(Token = "0x600024D")]
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression[] arguments) { }

	[Address(RVA = "0x13C2D7C", Offset = "0x13C2D7C", Length = "0xD0")]
	[Token(Token = "0x6000244")]
	internal static MethodCallExpression Call(MethodInfo method) { }

	[Address(RVA = "0x13B31F0", Offset = "0x13B31F0", Length = "0x148")]
	[Token(Token = "0x6000245")]
	public static MethodCallExpression Call(MethodInfo method, Expression arg0) { }

	[Address(RVA = "0x13B3338", Offset = "0x13B3338", Length = "0x1B0")]
	[Token(Token = "0x6000246")]
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13C2EE0", Offset = "0x13C2EE0", Length = "0x218")]
	[Token(Token = "0x6000247")]
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13C30F8", Offset = "0x13C30F8", Length = "0x280")]
	[Token(Token = "0x6000248")]
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13C3378", Offset = "0x13C3378", Length = "0x2F4")]
	[Token(Token = "0x6000249")]
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13C366C", Offset = "0x13C366C", Length = "0x68")]
	[Token(Token = "0x600024A")]
	public static MethodCallExpression Call(MethodInfo method, Expression[] arguments) { }

	[Address(RVA = "0x13C3740", Offset = "0x13C3740", Length = "0x68")]
	[Token(Token = "0x600024B")]
	public static MethodCallExpression Call(MethodInfo method, IEnumerable<Expression> arguments) { }

	[Address(RVA = "0x13C4110", Offset = "0x13C4110", Length = "0x10C")]
	[Token(Token = "0x600024C")]
	public static MethodCallExpression Call(Expression instance, MethodInfo method) { }

	[Address(RVA = "0x13C421C", Offset = "0x13C421C", Length = "0x184")]
	[Token(Token = "0x600024E")]
	internal static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0) { }

	[Address(RVA = "0x13C43A0", Offset = "0x13C43A0", Length = "0x1F0")]
	[Token(Token = "0x600024F")]
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13C4590", Offset = "0x13C4590", Length = "0x25C")]
	[Token(Token = "0x6000250")]
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13B3088", Offset = "0x13B3088", Length = "0x168")]
	[Token(Token = "0x6000251")]
	public static MethodCallExpression Call(Expression instance, string methodName, Type[] typeArguments, Expression[] arguments) { }

	[Address(RVA = "0x13C37A8", Offset = "0x13C37A8", Length = "0x968")]
	[Token(Token = "0x6000252")]
	public static MethodCallExpression Call(Expression instance, MethodInfo method, IEnumerable<Expression> arguments) { }

	[Address(RVA = "0x13B8E60", Offset = "0x13B8E60", Length = "0x490")]
	[Token(Token = "0x60001D5")]
	public static BinaryExpression Coalesce(Expression left, Expression right, LambdaExpression conversion) { }

	[Address(RVA = "0x13B3778", Offset = "0x13B3778", Length = "0x1D8")]
	[Token(Token = "0x6000206")]
	public static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse) { }

	[Address(RVA = "0x13BE0CC", Offset = "0x13BE0CC", Length = "0x254")]
	[Token(Token = "0x6000207")]
	public static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	[Address(RVA = "0x13BE448", Offset = "0x13BE448", Length = "0x5C")]
	[Token(Token = "0x6000209")]
	public static ConstantExpression Constant(object value) { }

	[Address(RVA = "0x13B3550", Offset = "0x13B3550", Length = "0x228")]
	[Token(Token = "0x600020A")]
	public static ConstantExpression Constant(object value, Type type) { }

	[Address(RVA = "0x13C7538", Offset = "0x13C7538", Length = "0x208")]
	[Token(Token = "0x600027C")]
	public static UnaryExpression Convert(Expression expression, Type type, MethodInfo method) { }

	[Address(RVA = "0x13B34E8", Offset = "0x13B34E8", Length = "0x68")]
	[Token(Token = "0x600027B")]
	public static UnaryExpression Convert(Expression expression, Type type) { }

	[Address(RVA = "0x13C7740", Offset = "0x13C7740", Length = "0x224")]
	[Token(Token = "0x600027D")]
	public static UnaryExpression ConvertChecked(Expression expression, Type type, MethodInfo method) { }

	[Address(RVA = "0x13C1A64", Offset = "0x13C1A64", Length = "0x458")]
	[Token(Token = "0x6000236")]
	internal static LambdaExpression CreateLambda(Type delegateType, Expression body, string name, bool tailCall, ReadOnlyCollection<ParameterExpression> parameters) { }

	[Address(RVA = "0x13C8218", Offset = "0x13C8218", Length = "0x198")]
	[Token(Token = "0x6000282")]
	public static UnaryExpression Decrement(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13BE4A4", Offset = "0x13BE4A4", Length = "0xBC")]
	[Token(Token = "0x600020C")]
	public static DefaultExpression Default(Type type) { }

	[Address(RVA = "0x13B6DA4", Offset = "0x13B6DA4", Length = "0x23C")]
	[Token(Token = "0x60001E0")]
	public static BinaryExpression Divide(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13B9E0C", Offset = "0x13B9E0C", Length = "0x28C")]
	[Token(Token = "0x60001E1")]
	public static BinaryExpression DivideAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13BE3C0", Offset = "0x13BE3C0", Length = "0x88")]
	[Token(Token = "0x600020B")]
	public static DefaultExpression Empty() { }

	[Address(RVA = "0x13B89C4", Offset = "0x13B89C4", Length = "0x130")]
	[Token(Token = "0x60001C7")]
	public static BinaryExpression Equal(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13BBB70", Offset = "0x13BBB70", Length = "0x6C")]
	[Token(Token = "0x60001C6")]
	public static BinaryExpression Equal(Expression left, Expression right) { }

	[Address(RVA = "0x13B8C24", Offset = "0x13B8C24", Length = "0x23C")]
	[Token(Token = "0x60001F2")]
	public static BinaryExpression ExclusiveOr(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BA098", Offset = "0x13BA098", Length = "0x28C")]
	[Token(Token = "0x60001F3")]
	public static BinaryExpression ExclusiveOrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13C27A4", Offset = "0x13C27A4", Length = "0x1B4")]
	[Token(Token = "0x600023F")]
	public static MemberExpression Field(Expression expression, FieldInfo field) { }

	[Address(RVA = "0x13C2958", Offset = "0x13C2958", Length = "0x170")]
	[Token(Token = "0x6000240")]
	public static MemberExpression Field(Expression expression, string fieldName) { }

	[Address(RVA = "0x13C47EC", Offset = "0x13C47EC", Length = "0x254")]
	[Token(Token = "0x600025B")]
	private static MethodInfo FindMethod(Type type, string methodName, Type[] typeArgs, Expression[] args, BindingFlags flags) { }

	[Address(RVA = "0x13BE748", Offset = "0x13BE748", Length = "0x8")]
	[Token(Token = "0x6000210")]
	public override bool get_CanReduce() { }

	[Address(RVA = "0x13BE560", Offset = "0x13BE560", Length = "0xF4")]
	[Token(Token = "0x600020E")]
	public override ExpressionType get_NodeType() { }

	[Address(RVA = "0x13BE654", Offset = "0x13BE654", Length = "0xF4")]
	[Token(Token = "0x600020F")]
	public override Type get_Type() { }

	[Address(RVA = "0x13BC05C", Offset = "0x13BC05C", Length = "0x238")]
	[Token(Token = "0x60001D1")]
	private static BinaryExpression GetComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull) { }

	[Address(RVA = "0x13BBBDC", Offset = "0x13BBBDC", Length = "0x414")]
	[Token(Token = "0x60001CC")]
	private static BinaryExpression GetEqualityComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull) { }

	[Address(RVA = "0x13C0308", Offset = "0x13C0308", Length = "0x1F4")]
	[Token(Token = "0x600022F")]
	internal static MethodInfo GetInvokeMethod(Expression expression) { }

	[Address(RVA = "0x13B4B30", Offset = "0x13B4B30", Length = "0x268")]
	[Token(Token = "0x60001B6")]
	private static BinaryExpression GetMethodBasedAssignOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, LambdaExpression conversion, bool liftToNull) { }

	[Address(RVA = "0x13B42FC", Offset = "0x13B42FC", Length = "0x57C")]
	[Token(Token = "0x60001B5")]
	private static BinaryExpression GetMethodBasedBinaryOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, bool liftToNull) { }

	[Address(RVA = "0x13C8F14", Offset = "0x13C8F14", Length = "0x398")]
	[Token(Token = "0x6000270")]
	private static UnaryExpression GetMethodBasedCoercionOperator(ExpressionType unaryType, Expression operand, Type convertToType, MethodInfo method) { }

	[Address(RVA = "0x13C89D8", Offset = "0x13C89D8", Length = "0x3A4")]
	[Token(Token = "0x600026D")]
	private static UnaryExpression GetMethodBasedUnaryOperator(ExpressionType unaryType, Expression operand, MethodInfo method) { }

	[Address(RVA = "0x13BD0A4", Offset = "0x13BD0A4", Length = "0x8AC")]
	[Token(Token = "0x6000204")]
	private static BlockExpression GetOptimizedBlockExpression(IReadOnlyList<Expression> expressions) { }

	[Address(RVA = "0x13C04FC", Offset = "0x13C04FC", Length = "0x8")]
	[Token(Token = "0x6000257")]
	private static ParameterInfo[] GetParametersForValidation(MethodBase method, ExpressionType nodeKind) { }

	[Address(RVA = "0x13BC544", Offset = "0x13BC544", Length = "0x15C")]
	[Token(Token = "0x60001E9")]
	private static Type GetResultTypeOfShift(Type left, Type right) { }

	[Address(RVA = "0x13B522C", Offset = "0x13B522C", Length = "0x268")]
	[Token(Token = "0x60001B8")]
	private static BinaryExpression GetUserDefinedAssignOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, LambdaExpression conversion, bool liftToNull) { }

	[Address(RVA = "0x13B3D68", Offset = "0x13B3D68", Length = "0x378")]
	[Token(Token = "0x60001B4")]
	private static BinaryExpression GetUserDefinedBinaryOperator(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull) { }

	[Address(RVA = "0x13B40E0", Offset = "0x13B40E0", Length = "0x21C")]
	[Token(Token = "0x60001B9")]
	private static MethodInfo GetUserDefinedBinaryOperator(ExpressionType binaryType, Type leftType, Type rightType, string name) { }

	[Address(RVA = "0x13B5010", Offset = "0x13B5010", Length = "0x21C")]
	[Token(Token = "0x60001B7")]
	private static BinaryExpression GetUserDefinedBinaryOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull) { }

	[Address(RVA = "0x13C8E30", Offset = "0x13C8E30", Length = "0xE4")]
	[Token(Token = "0x600026F")]
	private static UnaryExpression GetUserDefinedCoercion(ExpressionType coercionType, Expression expression, Type convertToType) { }

	[Address(RVA = "0x13C8D7C", Offset = "0x13C8D7C", Length = "0xB4")]
	[Token(Token = "0x600026E")]
	private static UnaryExpression GetUserDefinedCoercionOrThrow(ExpressionType coercionType, Expression expression, Type convertToType) { }

	[Address(RVA = "0x13C86D4", Offset = "0x13C86D4", Length = "0x304")]
	[Token(Token = "0x600026C")]
	private static UnaryExpression GetUserDefinedUnaryOperator(ExpressionType unaryType, string name, Expression operand) { }

	[Address(RVA = "0x13C8550", Offset = "0x13C8550", Length = "0x184")]
	[Token(Token = "0x600026B")]
	private static UnaryExpression GetUserDefinedUnaryOperatorOrThrow(ExpressionType unaryType, string name, Expression operand) { }

	[Address(RVA = "0x13BEC50", Offset = "0x13BEC50", Length = "0x9C")]
	[Token(Token = "0x600021C")]
	public static GotoExpression Goto(LabelTarget target, Expression value) { }

	[Address(RVA = "0x13BEBE4", Offset = "0x13BEBE4", Length = "0x6C")]
	[Token(Token = "0x600021B")]
	public static GotoExpression Goto(LabelTarget target, Type type) { }

	[Address(RVA = "0x13B8764", Offset = "0x13B8764", Length = "0x130")]
	[Token(Token = "0x60001CD")]
	public static BinaryExpression GreaterThan(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13B8894", Offset = "0x13B8894", Length = "0x130")]
	[Token(Token = "0x60001CF")]
	public static BinaryExpression GreaterThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13BE320", Offset = "0x13BE320", Length = "0xA0")]
	[Token(Token = "0x6000208")]
	public static ConditionalExpression IfThen(Expression test, Expression ifTrue) { }

	[Address(RVA = "0x13C8080", Offset = "0x13C8080", Length = "0x198")]
	[Token(Token = "0x6000281")]
	public static UnaryExpression Increment(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C0204", Offset = "0x13C0204", Length = "0x104")]
	[Token(Token = "0x6000228")]
	internal static InvocationExpression Invoke(Expression expression) { }

	[Address(RVA = "0x13B1D28", Offset = "0x13B1D28", Length = "0x15C")]
	[Token(Token = "0x6000229")]
	internal static InvocationExpression Invoke(Expression expression, Expression arg0) { }

	[Address(RVA = "0x13C0518", Offset = "0x13C0518", Length = "0x1B4")]
	[Token(Token = "0x600022A")]
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13C06CC", Offset = "0x13C06CC", Length = "0x204")]
	[Token(Token = "0x600022B")]
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13C08D0", Offset = "0x13C08D0", Length = "0x25C")]
	[Token(Token = "0x600022C")]
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13C0B2C", Offset = "0x13C0B2C", Length = "0x2B4")]
	[Token(Token = "0x600022D")]
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13C0DE0", Offset = "0x13C0DE0", Length = "0x928")]
	[Token(Token = "0x600022E")]
	public static InvocationExpression Invoke(Expression expression, IEnumerable<Expression> arguments) { }

	[Address(RVA = "0x13C4BDC", Offset = "0x13C4BDC", Length = "0x234")]
	[Token(Token = "0x600025C")]
	private static bool IsCompatible(MethodBase m, Expression[] arguments) { }

	[Address(RVA = "0x13C6EC0", Offset = "0x13C6EC0", Length = "0x198")]
	[Token(Token = "0x6000276")]
	public static UnaryExpression IsFalse(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13B5494", Offset = "0x13B5494", Length = "0xC8")]
	[Token(Token = "0x60001BA")]
	private static bool IsLiftingConditionalLogicalOperator(Type left, Type right, MethodInfo method, ExpressionType binaryType) { }

	[Address(RVA = "0x13B55EC", Offset = "0x13B55EC", Length = "0x10C")]
	[Token(Token = "0x60001BF")]
	private static bool IsNullComparison(Expression left, Expression right) { }

	[Address(RVA = "0x13B56F8", Offset = "0x13B56F8", Length = "0x84")]
	[Token(Token = "0x60001C0")]
	private static bool IsNullConstant(Expression e) { }

	[Address(RVA = "0x13BC46C", Offset = "0x13BC46C", Length = "0xD8")]
	[Token(Token = "0x60001E8")]
	private static bool IsSimpleShift(Type left, Type right) { }

	[Address(RVA = "0x13C7058", Offset = "0x13C7058", Length = "0x198")]
	[Token(Token = "0x6000277")]
	public static UnaryExpression IsTrue(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13B5D78", Offset = "0x13B5D78", Length = "0x104")]
	[Token(Token = "0x60001C3")]
	private static bool IsValidLiftedConditionalLogicalOperator(Type left, Type right, ParameterInfo[] pms) { }

	[Address(RVA = "0x13C1710", Offset = "0x13C1710", Length = "0x58")]
	[Token(Token = "0x6000230")]
	public static LabelExpression Label(LabelTarget target) { }

	[Address(RVA = "0x13C18C0", Offset = "0x13C18C0", Length = "0xC4")]
	[Token(Token = "0x6000235")]
	public static LabelTarget Label(Type type, string name) { }

	[Address(RVA = "0x13C1A0C", Offset = "0x13C1A0C", Length = "0x58")]
	[Token(Token = "0x6000234")]
	public static LabelTarget Label(Type type) { }

	[Address(RVA = "0x13C1984", Offset = "0x13C1984", Length = "0x88")]
	[Token(Token = "0x6000233")]
	public static LabelTarget Label(string name) { }

	[Address(RVA = "0x13C183C", Offset = "0x13C183C", Length = "0x84")]
	[Token(Token = "0x6000232")]
	public static LabelTarget Label() { }

	[Address(RVA = "0x13C1768", Offset = "0x13C1768", Length = "0xD4")]
	[Token(Token = "0x6000231")]
	public static LabelExpression Label(LabelTarget target, Expression defaultValue) { }

	[Address(RVA = "0xF22F6C", Offset = "0xF22F6C", Length = "0x74")]
	[Token(Token = "0x6000238")]
	public static Expression<TDelegate> Lambda(Expression body, IEnumerable<ParameterExpression> parameters) { }

	[Address(RVA = "0xF22FE0", Offset = "0xF22FE0", Length = "0x70")]
	[Token(Token = "0x6000237")]
	public static Expression<TDelegate> Lambda(Expression body, ParameterExpression[] parameters) { }

	[Address(RVA = "0x13C1F30", Offset = "0x13C1F30", Length = "0xE0")]
	[Token(Token = "0x600023C")]
	public static LambdaExpression Lambda(Type delegateType, Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters) { }

	[Address(RVA = "0x13C1EBC", Offset = "0x13C1EBC", Length = "0x74")]
	[Token(Token = "0x600023B")]
	public static LambdaExpression Lambda(Type delegateType, Expression body, ParameterExpression[] parameters) { }

	[Address(RVA = "0xF23050", Offset = "0xF23050", Length = "0x80")]
	[Token(Token = "0x6000239")]
	public static Expression<TDelegate> Lambda(Expression body, bool tailCall, IEnumerable<ParameterExpression> parameters) { }

	[Address(RVA = "0xF230D0", Offset = "0xF230D0", Length = "0x180")]
	[Token(Token = "0x600023A")]
	public static Expression<TDelegate> Lambda(Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters) { }

	[Address(RVA = "0x13B96D8", Offset = "0x13B96D8", Length = "0x21C")]
	[Token(Token = "0x60001EA")]
	public static BinaryExpression LeftShift(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BA324", Offset = "0x13BA324", Length = "0x26C")]
	[Token(Token = "0x60001EB")]
	public static BinaryExpression LeftShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B8504", Offset = "0x13B8504", Length = "0x130")]
	[Token(Token = "0x60001CE")]
	public static BinaryExpression LessThan(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13B8634", Offset = "0x13B8634", Length = "0x130")]
	[Token(Token = "0x60001D0")]
	public static BinaryExpression LessThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13C2698", Offset = "0x13C2698", Length = "0x10C")]
	[Token(Token = "0x600023E")]
	public static LoopExpression Loop(Expression body, LabelTarget break, LabelTarget continue) { }

	[Address(RVA = "0x13B1CA0", Offset = "0x13B1CA0", Length = "0x88")]
	[Token(Token = "0x60001C4")]
	public static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13B0838", Offset = "0x13B0838", Length = "0xA30")]
	[Token(Token = "0x60001C5")]
	public static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13BDE60", Offset = "0x13BDE60", Length = "0x26C")]
	[Token(Token = "0x6000205")]
	public static CatchBlock MakeCatchBlock(Type type, ParameterExpression variable, Expression body, Expression filter) { }

	[Address(RVA = "0x13BE9CC", Offset = "0x13BE9CC", Length = "0xEC")]
	[Token(Token = "0x600021D")]
	public static GotoExpression MakeGoto(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	[Address(RVA = "0x13B2420", Offset = "0x13B2420", Length = "0xA4")]
	[Token(Token = "0x6000220")]
	public static IndexExpression MakeIndex(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments) { }

	[Address(RVA = "0x13BF564", Offset = "0x13BF564", Length = "0xBC")]
	[Token(Token = "0x6000224")]
	private static IndexExpression MakeIndexProperty(Expression instance, PropertyInfo indexer, string paramName, ReadOnlyCollection<Expression> argList) { }

	[Address(RVA = "0x13B20E8", Offset = "0x13B20E8", Length = "0x1C4")]
	[Token(Token = "0x6000243")]
	public static MemberExpression MakeMemberAccess(Expression expression, MemberInfo member) { }

	[Address(RVA = "0x13C9360", Offset = "0x13C9360", Length = "0x290")]
	[Token(Token = "0x6000288")]
	private static UnaryExpression MakeOpAssignUnary(ExpressionType kind, Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C56D4", Offset = "0x13C56D4", Length = "0x234")]
	[Token(Token = "0x6000266")]
	public static TryExpression MakeTry(Type type, Expression body, Expression finally, Expression fault, IEnumerable<CatchBlock> handlers) { }

	[Address(RVA = "0x13C63CC", Offset = "0x13C63CC", Length = "0x57C")]
	[Token(Token = "0x600026A")]
	public static UnaryExpression MakeUnary(ExpressionType unaryType, Expression operand, Type type, MethodInfo method) { }

	[Address(RVA = "0x13B6FE0", Offset = "0x13B6FE0", Length = "0x23C")]
	[Token(Token = "0x60001E2")]
	public static BinaryExpression Modulo(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BA590", Offset = "0x13BA590", Length = "0x28C")]
	[Token(Token = "0x60001E3")]
	public static BinaryExpression ModuloAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B692C", Offset = "0x13B692C", Length = "0x23C")]
	[Token(Token = "0x60001E4")]
	public static BinaryExpression Multiply(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BA81C", Offset = "0x13BA81C", Length = "0x28C")]
	[Token(Token = "0x60001E5")]
	public static BinaryExpression MultiplyAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13BB8E4", Offset = "0x13BB8E4", Length = "0x28C")]
	[Token(Token = "0x60001E6")]
	public static BinaryExpression MultiplyAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B6B68", Offset = "0x13B6B68", Length = "0x23C")]
	[Token(Token = "0x60001E7")]
	public static BinaryExpression MultiplyChecked(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13C6948", Offset = "0x13C6948", Length = "0x1D0")]
	[Token(Token = "0x6000271")]
	public static UnaryExpression Negate(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C6B18", Offset = "0x13C6B18", Length = "0x1D0")]
	[Token(Token = "0x6000273")]
	public static UnaryExpression NegateChecked(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C5270", Offset = "0x13C5270", Length = "0x298")]
	[Token(Token = "0x6000260")]
	public static NewArrayExpression NewArrayBounds(Type type, IEnumerable<Expression> bounds) { }

	[Address(RVA = "0x13C4E10", Offset = "0x13C4E10", Length = "0x64")]
	[Token(Token = "0x600025E")]
	public static NewArrayExpression NewArrayInit(Type type, Expression[] initializers) { }

	[Address(RVA = "0x13C4E74", Offset = "0x13C4E74", Length = "0x3FC")]
	[Token(Token = "0x600025F")]
	public static NewArrayExpression NewArrayInit(Type type, IEnumerable<Expression> initializers) { }

	[Address(RVA = "0x13C6CE8", Offset = "0x13C6CE8", Length = "0x1D8")]
	[Token(Token = "0x6000275")]
	public static UnaryExpression Not(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C92AC", Offset = "0x13C92AC", Length = "0x58")]
	[Token(Token = "0x6000274")]
	public static UnaryExpression Not(Expression expression) { }

	[Address(RVA = "0x13B8AF4", Offset = "0x13B8AF4", Length = "0x130")]
	[Token(Token = "0x60001CA")]
	public static BinaryExpression NotEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	[Address(RVA = "0x13BBFF0", Offset = "0x13BBFF0", Length = "0x6C")]
	[Token(Token = "0x60001C9")]
	public static BinaryExpression NotEqual(Expression left, Expression right) { }

	[Address(RVA = "0x13C71F0", Offset = "0x13C71F0", Length = "0x198")]
	[Token(Token = "0x6000278")]
	public static UnaryExpression OnesComplement(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13B7D04", Offset = "0x13B7D04", Length = "0x23C")]
	[Token(Token = "0x60001F0")]
	public static BinaryExpression Or(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BAAA8", Offset = "0x13BAAA8", Length = "0x28C")]
	[Token(Token = "0x60001F1")]
	public static BinaryExpression OrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B7F40", Offset = "0x13B7F40", Length = "0x5C4")]
	[Token(Token = "0x60001D4")]
	public static BinaryExpression OrElse(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13C5508", Offset = "0x13C5508", Length = "0x58")]
	[Token(Token = "0x6000261")]
	public static ParameterExpression Parameter(Type type) { }

	[Address(RVA = "0x13B2E68", Offset = "0x13B2E68", Length = "0xAC")]
	[Token(Token = "0x6000262")]
	public static ParameterExpression Parameter(Type type, string name) { }

	[Address(RVA = "0x13B49B0", Offset = "0x13B49B0", Length = "0xA4")]
	[Token(Token = "0x60001BB")]
	internal static bool ParameterIsAssignable(ParameterInfo pi, Type argType) { }

	[Address(RVA = "0x13C84E8", Offset = "0x13C84E8", Length = "0x68")]
	[Token(Token = "0x6000287")]
	public static UnaryExpression PostDecrementAssign(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C8418", Offset = "0x13C8418", Length = "0x68")]
	[Token(Token = "0x6000286")]
	public static UnaryExpression PostIncrementAssign(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13B721C", Offset = "0x13B721C", Length = "0x3C0")]
	[Token(Token = "0x60001F4")]
	public static BinaryExpression Power(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BAD34", Offset = "0x13BAD34", Length = "0x1A0")]
	[Token(Token = "0x60001F5")]
	public static BinaryExpression PowerAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13C8480", Offset = "0x13C8480", Length = "0x68")]
	[Token(Token = "0x6000285")]
	public static UnaryExpression PreDecrementAssign(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C9304", Offset = "0x13C9304", Length = "0x5C")]
	[Token(Token = "0x6000283")]
	public static UnaryExpression PreIncrementAssign(Expression expression) { }

	[Address(RVA = "0x13C83B0", Offset = "0x13C83B0", Length = "0x68")]
	[Token(Token = "0x6000284")]
	public static UnaryExpression PreIncrementAssign(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C2AC8", Offset = "0x13C2AC8", Length = "0x2B4")]
	[Token(Token = "0x6000242")]
	public static MemberExpression Property(Expression expression, PropertyInfo property) { }

	[Address(RVA = "0x13B2F14", Offset = "0x13B2F14", Length = "0x174")]
	[Token(Token = "0x6000241")]
	public static MemberExpression Property(Expression expression, string propertyName) { }

	[Address(RVA = "0x13BEFF4", Offset = "0x13BEFF4", Length = "0xB4")]
	[Token(Token = "0x6000223")]
	public static IndexExpression Property(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments) { }

	[Address(RVA = "0x13C7C14", Offset = "0x13C7C14", Length = "0x118")]
	[Token(Token = "0x600027F")]
	public static UnaryExpression Quote(Expression expression) { }

	[Address(RVA = "0x13BE750", Offset = "0x13BE750", Length = "0x48")]
	[Token(Token = "0x6000211")]
	public override Expression Reduce() { }

	[Address(RVA = "0x13BE80C", Offset = "0x13BE80C", Length = "0x104")]
	[Token(Token = "0x6000214")]
	public Expression ReduceAndCheck() { }

	[Address(RVA = "0x13B049C", Offset = "0x13B049C", Length = "0x188")]
	[Token(Token = "0x60001C8")]
	public static BinaryExpression ReferenceEqual(Expression left, Expression right) { }

	[Address(RVA = "0x13B0624", Offset = "0x13B0624", Length = "0x188")]
	[Token(Token = "0x60001CB")]
	public static BinaryExpression ReferenceNotEqual(Expression left, Expression right) { }

	[Address(RVA = "0x13BCF5C", Offset = "0x13BCF5C", Length = "0x148")]
	[Token(Token = "0x6000216")]
	private static void RequiresCanRead(IReadOnlyList<Expression> items, string paramName) { }

	[Address(RVA = "0x13B3B08", Offset = "0x13B3B08", Length = "0x260")]
	[Token(Token = "0x6000217")]
	private static void RequiresCanWrite(Expression expression, string paramName) { }

	[Address(RVA = "0x13BEB48", Offset = "0x13BEB48", Length = "0x9C")]
	[Token(Token = "0x600021A")]
	public static GotoExpression Return(LabelTarget target, Expression value) { }

	[Address(RVA = "0x13BEAB8", Offset = "0x13BEAB8", Length = "0x90")]
	[Token(Token = "0x6000219")]
	public static GotoExpression Return(LabelTarget target) { }

	[Address(RVA = "0x13B94BC", Offset = "0x13B94BC", Length = "0x21C")]
	[Token(Token = "0x60001EC")]
	public static BinaryExpression RightShift(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BAED4", Offset = "0x13BAED4", Length = "0x26C")]
	[Token(Token = "0x60001ED")]
	public static BinaryExpression RightShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B64B4", Offset = "0x13B64B4", Length = "0x23C")]
	[Token(Token = "0x60001DC")]
	public static BinaryExpression Subtract(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13BB140", Offset = "0x13BB140", Length = "0x28C")]
	[Token(Token = "0x60001DD")]
	public static BinaryExpression SubtractAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13BB658", Offset = "0x13BB658", Length = "0x28C")]
	[Token(Token = "0x60001DE")]
	public static BinaryExpression SubtractAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B66F0", Offset = "0x13B66F0", Length = "0x23C")]
	[Token(Token = "0x60001DF")]
	public static BinaryExpression SubtractChecked(Expression left, Expression right, MethodInfo method) { }

	[Address(RVA = "0x13C7964", Offset = "0x13C7964", Length = "0x148")]
	[Token(Token = "0x6000280")]
	public static UnaryExpression Throw(Expression value, Type type) { }

	[Address(RVA = "0x13BE934", Offset = "0x13BE934", Length = "0x8")]
	[Token(Token = "0x6000215")]
	public virtual string ToString() { }

	[Address(RVA = "0x13C5664", Offset = "0x13C5664", Length = "0x70")]
	[Token(Token = "0x6000265")]
	public static TryExpression TryFinally(Expression body, Expression finally) { }

	[Address(RVA = "0x13BEFEC", Offset = "0x13BEFEC", Length = "0x8")]
	[Token(Token = "0x600025A")]
	private static bool TryQuote(Type parameterType, ref Expression argument) { }

	[Address(RVA = "0x13C7AAC", Offset = "0x13C7AAC", Length = "0x168")]
	[Token(Token = "0x6000279")]
	public static UnaryExpression TypeAs(Expression expression, Type type) { }

	[Address(RVA = "0x13C62CC", Offset = "0x13C62CC", Length = "0x100")]
	[Token(Token = "0x6000269")]
	public static TypeBinaryExpression TypeEqual(Expression expression, Type type) { }

	[Address(RVA = "0x13C61CC", Offset = "0x13C61CC", Length = "0x100")]
	[Token(Token = "0x6000268")]
	public static TypeBinaryExpression TypeIs(Expression expression, Type type) { }

	[Address(RVA = "0x13C7D2C", Offset = "0x13C7D2C", Length = "0x198")]
	[Token(Token = "0x6000272")]
	public static UnaryExpression UnaryPlus(Expression expression, MethodInfo method) { }

	[Address(RVA = "0x13C7EC4", Offset = "0x13C7EC4", Length = "0x1BC")]
	[Token(Token = "0x600027A")]
	public static UnaryExpression Unbox(Expression expression, Type type) { }

	[Address(RVA = "0x13C5560", Offset = "0x13C5560", Length = "0x104")]
	[Token(Token = "0x6000264")]
	private static void Validate(Type type, bool allowByRef) { }

	[Address(RVA = "0x13BFB70", Offset = "0x13BFB70", Length = "0x1B0")]
	[Token(Token = "0x6000226")]
	private static void ValidateAccessor(Expression instance, MethodInfo method, ParameterInfo[] indexes, ref ReadOnlyCollection<Expression>& arguments, string paramName) { }

	[Address(RVA = "0x13BFDD8", Offset = "0x13BFDD8", Length = "0x42C")]
	[Token(Token = "0x6000227")]
	private static void ValidateAccessorArgumentTypes(MethodInfo method, ParameterInfo[] indexes, ref ReadOnlyCollection<Expression>& arguments, string paramName) { }

	[Address(RVA = "0x13C0504", Offset = "0x13C0504", Length = "0x8")]
	[Token(Token = "0x6000258")]
	private static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, ParameterInfo[] pis) { }

	[Address(RVA = "0x13C1708", Offset = "0x13C1708", Length = "0x8")]
	[Token(Token = "0x6000256")]
	private static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression>& arguments, string methodParamName) { }

	[Address(RVA = "0x13BFD20", Offset = "0x13BFD20", Length = "0xB8")]
	[Token(Token = "0x6000255")]
	private static void ValidateCallInstanceType(Type instanceType, MethodInfo method) { }

	[Address(RVA = "0x13BC2FC", Offset = "0x13BC2FC", Length = "0x170")]
	[Token(Token = "0x60001D6")]
	private static Type ValidateCoalesceArgTypes(Type left, Type right) { }

	[Address(RVA = "0x13BECEC", Offset = "0x13BECEC", Length = "0x1A4")]
	[Token(Token = "0x600021E")]
	private static void ValidateGoto(LabelTarget target, ref Expression value, string targetParameter, string valueParameter, Type type) { }

	[Address(RVA = "0x13BEE90", Offset = "0x13BEE90", Length = "0x15C")]
	[Token(Token = "0x600021F")]
	private static void ValidateGotoType(Type expectedType, ref Expression value, string paramName) { }

	[Address(RVA = "0x13BF620", Offset = "0x13BF620", Length = "0x550")]
	[Token(Token = "0x6000225")]
	private static void ValidateIndexedProperty(Expression instance, PropertyInfo indexer, string paramName, ref ReadOnlyCollection<Expression>& argList) { }

	[Address(RVA = "0x13C2010", Offset = "0x13C2010", Length = "0x688")]
	[Token(Token = "0x600023D")]
	private static void ValidateLambdaArgs(Type delegateType, ref Expression body, ReadOnlyCollection<ParameterExpression> parameters, string paramName) { }

	[Address(RVA = "0x13C2E4C", Offset = "0x13C2E4C", Length = "0x94")]
	[Token(Token = "0x6000253")]
	private static ParameterInfo[] ValidateMethodAndGetParameters(Expression instance, MethodInfo method) { }

	[Address(RVA = "0x13B555C", Offset = "0x13B555C", Length = "0x90")]
	[Token(Token = "0x60001BE")]
	private static void ValidateMethodInfo(MethodInfo method, string paramName) { }

	[Address(RVA = "0x13C050C", Offset = "0x13C050C", Length = "0xC")]
	[Token(Token = "0x6000259")]
	private static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arg, ParameterInfo pi, string methodParamName, string argumentParamName) { }

	[Address(RVA = "0x13B4D98", Offset = "0x13B4D98", Length = "0x278")]
	[Token(Token = "0x60001D9")]
	private static void ValidateOpAssignConversionLambda(LambdaExpression conversion, Expression left, MethodInfo method, ExpressionType nodeType) { }

	[Address(RVA = "0x13B4878", Offset = "0x13B4878", Length = "0x138")]
	[Token(Token = "0x60001BD")]
	private static void ValidateOperator(MethodInfo method) { }

	[Address(RVA = "0x13B4A54", Offset = "0x13B4A54", Length = "0xDC")]
	[Token(Token = "0x60001BC")]
	private static void ValidateParamswithOperandsOrThrow(Type paramType, Type operandType, ExpressionType exprType, string name) { }

	[Address(RVA = "0x13C4A40", Offset = "0x13C4A40", Length = "0xE8")]
	[Token(Token = "0x6000254")]
	private static void ValidateStaticOrInstanceMethod(Expression instance, MethodInfo method) { }

	[Address(RVA = "0x13C5908", Offset = "0x13C5908", Length = "0x8C4")]
	[Token(Token = "0x6000267")]
	private static void ValidateTryAndCatchHaveSameType(Type type, Expression tryBody, ReadOnlyCollection<CatchBlock> handlers) { }

	[Address(RVA = "0x13B577C", Offset = "0x13B577C", Length = "0x5FC")]
	[Token(Token = "0x60001C1")]
	private static void ValidateUserDefinedConditionalLogicOperator(ExpressionType nodeType, Type left, Type right, MethodInfo method) { }

	[Address(RVA = "0x13BDCB0", Offset = "0x13BDCB0", Length = "0x1B0")]
	[Token(Token = "0x6000203")]
	internal static void ValidateVariables(ReadOnlyCollection<ParameterExpression> varList, string collectionName) { }

	[Address(RVA = "0x13B2070", Offset = "0x13B2070", Length = "0x78")]
	[Token(Token = "0x6000263")]
	public static ParameterExpression Variable(Type type, string name) { }

	[Address(RVA = "0x13B5E7C", Offset = "0x13B5E7C", Length = "0x1C4")]
	[Token(Token = "0x60001C2")]
	private static void VerifyOpTrueFalse(ExpressionType nodeType, Type left, MethodInfo opTrue, string paramName) { }

	[Address(RVA = "0x13BE798", Offset = "0x13BE798", Length = "0x74")]
	[Token(Token = "0x6000212")]
	protected private override Expression VisitChildren(ExpressionVisitor visitor) { }

}

