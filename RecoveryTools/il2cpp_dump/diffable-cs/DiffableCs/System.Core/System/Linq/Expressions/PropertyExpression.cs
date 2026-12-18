namespace System.Linq.Expressions;

[Token(Token = "0x200009F")]
internal sealed class PropertyExpression : MemberExpression
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400019B")]
	private readonly PropertyInfo _property; //Field offset: 0x18

	[Token(Token = "0x170000BF")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D6B6C", Offset = "0x13D6B6C", Length = "0x20")]
		[Token(Token = "0x6000457")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x13D6A34", Offset = "0x13D6A34", Length = "0x24")]
	[Token(Token = "0x6000455")]
	public PropertyExpression(Expression expression, PropertyInfo member) { }

	[Address(RVA = "0x13D6B6C", Offset = "0x13D6B6C", Length = "0x20")]
	[Token(Token = "0x6000457")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D6B64", Offset = "0x13D6B64", Length = "0x8")]
	[Token(Token = "0x6000456")]
	internal virtual MemberInfo GetMember() { }

}

