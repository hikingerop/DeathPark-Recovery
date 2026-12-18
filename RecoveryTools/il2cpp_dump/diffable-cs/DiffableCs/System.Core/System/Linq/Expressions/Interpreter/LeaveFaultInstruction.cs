namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F6")]
internal sealed class LeaveFaultInstruction : Instruction
{
	[Token(Token = "0x400022F")]
	internal static readonly Instruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000177")]
	public virtual int ConsumedContinuations
	{
		[Address(RVA = "0x13E13A8", Offset = "0x13E13A8", Length = "0x8")]
		[Token(Token = "0x6000625")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000176")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E13A0", Offset = "0x13E13A0", Length = "0x8")]
		[Token(Token = "0x6000624")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000178")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E13B0", Offset = "0x13E13B0", Length = "0x40")]
		[Token(Token = "0x6000626")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E1414", Offset = "0x13E1414", Length = "0x5C")]
	[Token(Token = "0x6000628")]
	private static LeaveFaultInstruction() { }

	[Address(RVA = "0x13E1398", Offset = "0x13E1398", Length = "0x8")]
	[Token(Token = "0x6000623")]
	private LeaveFaultInstruction() { }

	[Address(RVA = "0x13E13A8", Offset = "0x13E13A8", Length = "0x8")]
	[Token(Token = "0x6000625")]
	public virtual int get_ConsumedContinuations() { }

	[Address(RVA = "0x13E13A0", Offset = "0x13E13A0", Length = "0x8")]
	[Token(Token = "0x6000624")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E13B0", Offset = "0x13E13B0", Length = "0x40")]
	[Token(Token = "0x6000626")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E13F0", Offset = "0x13E13F0", Length = "0x24")]
	[Token(Token = "0x6000627")]
	public virtual int Run(InterpretedFrame frame) { }

}

