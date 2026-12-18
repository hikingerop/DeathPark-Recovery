namespace System.Linq.Expressions;

[Token(Token = "0x2000092")]
internal sealed class Expression0 : Expression<TDelegate>
{

	[Token(Token = "0x170000AA")]
	internal virtual int ParameterCount
	{
		[Address(RVA = "0xFE7658", Offset = "0xFE7658", Length = "0x8")]
		[Token(Token = "0x6000426")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0xFE7650", Offset = "0xFE7650", Length = "0x8")]
	[Token(Token = "0x6000425")]
	public Expression0`1(Expression body) { }

	[Address(RVA = "0xFE7658", Offset = "0xFE7658", Length = "0x8")]
	[Token(Token = "0x6000426")]
	internal virtual int get_ParameterCount() { }

	[Address(RVA = "0xFE7660", Offset = "0xFE7660", Length = "0x24")]
	[Token(Token = "0x6000427")]
	internal virtual ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0xFE7684", Offset = "0xFE7684", Length = "0x74")]
	[Token(Token = "0x6000428")]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

