namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F7")]
internal sealed class EnterExceptionFilterInstruction : Instruction
{
	[Token(Token = "0x4000230")]
	internal static readonly EnterExceptionFilterInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000179")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1478", Offset = "0x13E1478", Length = "0x40")]
		[Token(Token = "0x600062A")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700017A")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E14B8", Offset = "0x13E14B8", Length = "0x8")]
		[Token(Token = "0x600062B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E14C8", Offset = "0x13E14C8", Length = "0x5C")]
	[Token(Token = "0x600062D")]
	private static EnterExceptionFilterInstruction() { }

	[Address(RVA = "0x13E1470", Offset = "0x13E1470", Length = "0x8")]
	[Token(Token = "0x6000629")]
	private EnterExceptionFilterInstruction() { }

	[Address(RVA = "0x13E1478", Offset = "0x13E1478", Length = "0x40")]
	[Token(Token = "0x600062A")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E14B8", Offset = "0x13E14B8", Length = "0x8")]
	[Token(Token = "0x600062B")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E14C0", Offset = "0x13E14C0", Length = "0x8")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x600062C")]
	public virtual int Run(InterpretedFrame frame) { }

}

