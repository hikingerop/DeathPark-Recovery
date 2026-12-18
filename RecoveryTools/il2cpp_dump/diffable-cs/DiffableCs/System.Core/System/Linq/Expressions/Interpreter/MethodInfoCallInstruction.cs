namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E8")]
internal class MethodInfoCallInstruction : CallInstruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400021A")]
	protected readonly MethodInfo _target; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400021B")]
	protected readonly int _argumentCount; //Field offset: 0x18

	[Token(Token = "0x17000154")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13DEC40", Offset = "0x13DEC40", Length = "0x8")]
		[Token(Token = "0x60005D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000155")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DEC48", Offset = "0x13DEC48", Length = "0x78")]
		[Token(Token = "0x60005D4")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x13DEA24", Offset = "0x13DEA24", Length = "0x30")]
	[Token(Token = "0x60005D3")]
	internal MethodInfoCallInstruction(MethodInfo target, int argumentCount) { }

	[Address(RVA = "0x13DEC40", Offset = "0x13DEC40", Length = "0x8")]
	[Token(Token = "0x60005D2")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13DEC48", Offset = "0x13DEC48", Length = "0x78")]
	[Token(Token = "0x60005D4")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DEF8C", Offset = "0x13DEF8C", Length = "0x184")]
	[Token(Token = "0x60005D6")]
	protected Object[] GetArgs(InterpretedFrame frame, int first, int skip) { }

	[Address(RVA = "0x13DECC0", Offset = "0x13DECC0", Length = "0x2CC")]
	[Token(Token = "0x60005D5")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13DF110", Offset = "0x13DF110", Length = "0x84")]
	[Token(Token = "0x60005D7")]
	public virtual string ToString() { }

}

