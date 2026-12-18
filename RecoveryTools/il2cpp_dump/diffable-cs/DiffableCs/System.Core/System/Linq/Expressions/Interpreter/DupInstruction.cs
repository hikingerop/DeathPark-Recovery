namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200021C")]
internal sealed class DupInstruction : Instruction
{
	[Token(Token = "0x40003E1")]
	internal static readonly DupInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000227")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1410DB4", Offset = "0x1410DB4", Length = "0x40")]
		[Token(Token = "0x6000A93")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000226")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1410DAC", Offset = "0x1410DAC", Length = "0x8")]
		[Token(Token = "0x6000A92")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1410E18", Offset = "0x1410E18", Length = "0x5C")]
	[Token(Token = "0x6000A95")]
	private static DupInstruction() { }

	[Address(RVA = "0x1410DA4", Offset = "0x1410DA4", Length = "0x8")]
	[Token(Token = "0x6000A91")]
	private DupInstruction() { }

	[Address(RVA = "0x1410DB4", Offset = "0x1410DB4", Length = "0x40")]
	[Token(Token = "0x6000A93")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1410DAC", Offset = "0x1410DAC", Length = "0x8")]
	[Token(Token = "0x6000A92")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1410DF4", Offset = "0x1410DF4", Length = "0x24")]
	[Token(Token = "0x6000A94")]
	public virtual int Run(InterpretedFrame frame) { }

}

