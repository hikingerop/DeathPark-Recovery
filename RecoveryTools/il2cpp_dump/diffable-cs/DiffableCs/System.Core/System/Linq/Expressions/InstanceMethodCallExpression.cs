namespace System.Linq.Expressions;

[Token(Token = "0x20000A4")]
internal class InstanceMethodCallExpression : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A1")]
	private readonly Expression _instance; //Field offset: 0x18

	[Address(RVA = "0x13D6CF0", Offset = "0x13D6CF0", Length = "0x24")]
	[Token(Token = "0x6000466")]
	public InstanceMethodCallExpression(MethodInfo method, Expression instance) { }

	[Address(RVA = "0x13D6D14", Offset = "0x13D6D14", Length = "0x8")]
	[Token(Token = "0x6000467")]
	internal virtual Expression GetInstance() { }

}

