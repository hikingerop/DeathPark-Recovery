namespace System.Linq.Expressions;

[Token(Token = "0x2000076")]
internal sealed class FullConditionalExpressionWithType : FullConditionalExpression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000102")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000071")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CB5B8", Offset = "0x13CB5B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002EE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CB3D4", Offset = "0x13CB3D4", Length = "0x28")]
	[Token(Token = "0x60002ED")]
	internal FullConditionalExpressionWithType(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	[Address(RVA = "0x13CB5B8", Offset = "0x13CB5B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002EE")]
	public virtual Type get_Type() { }

}

