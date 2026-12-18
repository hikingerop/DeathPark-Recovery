namespace System.Linq.Expressions;

[Token(Token = "0x2000090")]
public class Expression : LambdaExpression
{

	[Token(Token = "0x170000A9")]
	internal virtual Type PublicType
	{
		[Address(RVA = "0xFE82C8", Offset = "0xFE82C8", Length = "0x38")]
		[Token(Token = "0x600041F")]
		internal get { } //Length: 56
	}

	[Token(Token = "0x170000A8")]
	internal virtual Type TypeCore
	{
		[Address(RVA = "0xFE8290", Offset = "0xFE8290", Length = "0x38")]
		[Token(Token = "0x600041E")]
		internal get { } //Length: 56
	}

	[Address(RVA = "0xFE8288", Offset = "0xFE8288", Length = "0x8")]
	[Token(Token = "0x600041D")]
	internal Expression`1(Expression body) { }

	[Address(RVA = "0xFE84E0", Offset = "0xFE84E0", Length = "0x54")]
	[Token(Token = "0x6000423")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0xFE8300", Offset = "0xFE8300", Length = "0x8C")]
	[Token(Token = "0x6000420")]
	public TDelegate Compile() { }

	[Address(RVA = "0xFE838C", Offset = "0xFE838C", Length = "0x13C")]
	[Token(Token = "0x6000421")]
	public TDelegate Compile(bool preferInterpretation) { }

	[Address(RVA = "0xFE82C8", Offset = "0xFE82C8", Length = "0x38")]
	[Token(Token = "0x600041F")]
	internal virtual Type get_PublicType() { }

	[Address(RVA = "0xFE8290", Offset = "0xFE8290", Length = "0x38")]
	[Token(Token = "0x600041E")]
	internal virtual Type get_TypeCore() { }

	[Address(RVA = "0xFE84C8", Offset = "0xFE84C8", Length = "0x18")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000422")]
	internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

