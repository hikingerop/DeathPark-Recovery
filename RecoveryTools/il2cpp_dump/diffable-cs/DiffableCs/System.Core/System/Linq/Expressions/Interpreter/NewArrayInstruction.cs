namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000DF")]
internal sealed class NewArrayInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020C")]
	private readonly Type _elementType; //Field offset: 0x10

	[Token(Token = "0x17000140")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DD810", Offset = "0x13DD810", Length = "0x8")]
		[Token(Token = "0x60005A0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000142")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DD820", Offset = "0x13DD820", Length = "0x40")]
		[Token(Token = "0x60005A2")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000141")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DD818", Offset = "0x13DD818", Length = "0x8")]
		[Token(Token = "0x60005A1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DD7E8", Offset = "0x13DD7E8", Length = "0x28")]
	[Token(Token = "0x600059F")]
	internal NewArrayInstruction(Type elementType) { }

	[Address(RVA = "0x13DD810", Offset = "0x13DD810", Length = "0x8")]
	[Token(Token = "0x60005A0")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DD820", Offset = "0x13DD820", Length = "0x40")]
	[Token(Token = "0x60005A2")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DD818", Offset = "0x13DD818", Length = "0x8")]
	[Token(Token = "0x60005A1")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DD860", Offset = "0x13DD860", Length = "0x90")]
	[Token(Token = "0x60005A3")]
	public virtual int Run(InterpretedFrame frame) { }

}

