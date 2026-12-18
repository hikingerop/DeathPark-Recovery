namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200021B")]
internal sealed class PopInstruction : Instruction
{
	[Token(Token = "0x40003E0")]
	internal static readonly PopInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000224")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1410CDC", Offset = "0x1410CDC", Length = "0x8")]
		[Token(Token = "0x6000A8D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000225")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1410CE4", Offset = "0x1410CE4", Length = "0x40")]
		[Token(Token = "0x6000A8E")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1410D48", Offset = "0x1410D48", Length = "0x5C")]
	[Token(Token = "0x6000A90")]
	private static PopInstruction() { }

	[Address(RVA = "0x1410CD4", Offset = "0x1410CD4", Length = "0x8")]
	[Token(Token = "0x6000A8C")]
	private PopInstruction() { }

	[Address(RVA = "0x1410CDC", Offset = "0x1410CDC", Length = "0x8")]
	[Token(Token = "0x6000A8D")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1410CE4", Offset = "0x1410CE4", Length = "0x40")]
	[Token(Token = "0x6000A8E")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1410D24", Offset = "0x1410D24", Length = "0x24")]
	[Token(Token = "0x6000A8F")]
	public virtual int Run(InterpretedFrame frame) { }

}

