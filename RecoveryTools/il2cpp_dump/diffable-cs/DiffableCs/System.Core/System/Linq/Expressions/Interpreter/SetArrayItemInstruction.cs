namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E2")]
internal sealed class SetArrayItemInstruction : Instruction
{
	[Token(Token = "0x4000210")]
	internal static readonly SetArrayItemInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000149")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DDCE8", Offset = "0x13DDCE8", Length = "0x8")]
		[Token(Token = "0x60005B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014A")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DDCF0", Offset = "0x13DDCF0", Length = "0x40")]
		[Token(Token = "0x60005B1")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13DDDD0", Offset = "0x13DDDD0", Length = "0x5C")]
	[Token(Token = "0x60005B3")]
	private static SetArrayItemInstruction() { }

	[Address(RVA = "0x13DDCE0", Offset = "0x13DDCE0", Length = "0x8")]
	[Token(Token = "0x60005AF")]
	private SetArrayItemInstruction() { }

	[Address(RVA = "0x13DDCE8", Offset = "0x13DDCE8", Length = "0x8")]
	[Token(Token = "0x60005B0")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DDCF0", Offset = "0x13DDCF0", Length = "0x40")]
	[Token(Token = "0x60005B1")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DDD30", Offset = "0x13DDD30", Length = "0xA0")]
	[Token(Token = "0x60005B2")]
	public virtual int Run(InterpretedFrame frame) { }

}

