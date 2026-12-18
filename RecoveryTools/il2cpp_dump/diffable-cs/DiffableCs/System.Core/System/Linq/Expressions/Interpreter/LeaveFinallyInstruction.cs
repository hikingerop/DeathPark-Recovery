namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F4")]
internal sealed class LeaveFinallyInstruction : Instruction
{
	[Token(Token = "0x400022D")]
	internal static readonly Instruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000172")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1098", Offset = "0x13E1098", Length = "0x8")]
		[Token(Token = "0x6000619")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000173")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E10A0", Offset = "0x13E10A0", Length = "0x40")]
		[Token(Token = "0x600061A")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E1128", Offset = "0x13E1128", Length = "0x5C")]
	[Token(Token = "0x600061C")]
	private static LeaveFinallyInstruction() { }

	[Address(RVA = "0x13E1090", Offset = "0x13E1090", Length = "0x8")]
	[Token(Token = "0x6000618")]
	private LeaveFinallyInstruction() { }

	[Address(RVA = "0x13E1098", Offset = "0x13E1098", Length = "0x8")]
	[Token(Token = "0x6000619")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E10A0", Offset = "0x13E10A0", Length = "0x40")]
	[Token(Token = "0x600061A")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E10E0", Offset = "0x13E10E0", Length = "0x48")]
	[Token(Token = "0x600061B")]
	public virtual int Run(InterpretedFrame frame) { }

}

