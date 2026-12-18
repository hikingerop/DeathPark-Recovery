namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(NewExpressionProxy))]
[Token(Token = "0x20000B4")]
public class NewExpression : Expression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001BB")]
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001BC")]
	private readonly ConstructorInfo <Constructor>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000D9")]
	public ConstructorInfo Constructor
	{
		[Address(RVA = "0x13D8A04", Offset = "0x13D8A04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004A2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D8A04", Offset = "0x13D8A04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004A2")]
	public ConstructorInfo get_Constructor() { }

	[Address(RVA = "0x13D8A0C", Offset = "0x13D8A0C", Length = "0xA8")]
	[Token(Token = "0x60004A3")]
	public override Expression GetArgument(int index) { }

}

