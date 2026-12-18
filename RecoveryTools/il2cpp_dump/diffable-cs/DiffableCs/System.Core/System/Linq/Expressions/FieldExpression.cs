namespace System.Linq.Expressions;

[Token(Token = "0x200009E")]
internal sealed class FieldExpression : MemberExpression
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400019A")]
	private readonly FieldInfo _field; //Field offset: 0x18

	[Token(Token = "0x170000BE")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D6B44", Offset = "0x13D6B44", Length = "0x20")]
		[Token(Token = "0x6000454")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x13D6AC0", Offset = "0x13D6AC0", Length = "0x24")]
	[Token(Token = "0x6000452")]
	public FieldExpression(Expression expression, FieldInfo member) { }

	[Address(RVA = "0x13D6B44", Offset = "0x13D6B44", Length = "0x20")]
	[Token(Token = "0x6000454")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D6B3C", Offset = "0x13D6B3C", Length = "0x8")]
	[Token(Token = "0x6000453")]
	internal virtual MemberInfo GetMember() { }

}

