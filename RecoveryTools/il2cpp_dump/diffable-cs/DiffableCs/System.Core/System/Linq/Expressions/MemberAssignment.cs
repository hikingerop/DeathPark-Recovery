namespace System.Linq.Expressions;

[Token(Token = "0x200009A")]
public sealed class MemberAssignment : MemberBinding
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000192")]
	private readonly Expression _expression; //Field offset: 0x20

	[Token(Token = "0x170000B8")]
	public Expression Expression
	{
		[Address(RVA = "0x13D6940", Offset = "0x13D6940", Length = "0x8")]
		[Token(Token = "0x6000446")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6940", Offset = "0x13D6940", Length = "0x8")]
	[Token(Token = "0x6000446")]
	public Expression get_Expression() { }

}

