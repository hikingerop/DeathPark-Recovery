namespace System.Linq.Expressions;

[Token(Token = "0x20000B8")]
internal sealed class PrimitiveParameterExpression : ParameterExpression
{

	[Token(Token = "0x170000DF")]
	public virtual Type Type
	{
		[Address(RVA = "0x1033324", Offset = "0x1033324", Length = "0x38")]
		[Token(Token = "0x60004B1")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x103331C", Offset = "0x103331C", Length = "0x8")]
	[Token(Token = "0x60004B0")]
	internal PrimitiveParameterExpression`1(string name) { }

	[Address(RVA = "0x1033324", Offset = "0x1033324", Length = "0x38")]
	[Token(Token = "0x60004B1")]
	public virtual Type get_Type() { }

}

