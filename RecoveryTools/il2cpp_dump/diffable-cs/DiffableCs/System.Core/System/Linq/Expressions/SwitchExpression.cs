namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(SwitchExpressionProxy))]
[Token(Token = "0x20000BE")]
public sealed class SwitchExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C5")]
	private readonly Expression <SwitchValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001C6")]
	private readonly ReadOnlyCollection<SwitchCase> <Cases>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001C7")]
	private readonly Expression <DefaultBody>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001C8")]
	private readonly MethodInfo <Comparison>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700011E")]
	public ReadOnlyCollection<SwitchCase> Cases
	{
		[Address(RVA = "0x13D91F0", Offset = "0x13D91F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000535")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000120")]
	public MethodInfo Comparison
	{
		[Address(RVA = "0x13D9200", Offset = "0x13D9200", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000537")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011F")]
	public Expression DefaultBody
	{
		[Address(RVA = "0x13D91F8", Offset = "0x13D91F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000536")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011D")]
	public Expression SwitchValue
	{
		[Address(RVA = "0x13D91E8", Offset = "0x13D91E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000534")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D91F0", Offset = "0x13D91F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000535")]
	public ReadOnlyCollection<SwitchCase> get_Cases() { }

	[Address(RVA = "0x13D9200", Offset = "0x13D9200", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000537")]
	public MethodInfo get_Comparison() { }

	[Address(RVA = "0x13D91F8", Offset = "0x13D91F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000536")]
	public Expression get_DefaultBody() { }

	[Address(RVA = "0x13D91E8", Offset = "0x13D91E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000534")]
	public Expression get_SwitchValue() { }

}

