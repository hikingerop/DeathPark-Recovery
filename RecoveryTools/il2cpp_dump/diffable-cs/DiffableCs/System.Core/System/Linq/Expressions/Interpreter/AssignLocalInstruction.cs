namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A4")]
internal sealed class AssignLocalInstruction : LocalAccessInstruction, IBoxableInstruction
{

	[Token(Token = "0x170001D7")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1404D80", Offset = "0x1404D80", Length = "0x8")]
		[Token(Token = "0x6000937")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001D9")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1404D90", Offset = "0x1404D90", Length = "0x40")]
		[Token(Token = "0x6000939")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001D8")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1404D88", Offset = "0x1404D88", Length = "0x8")]
		[Token(Token = "0x6000938")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1404D58", Offset = "0x1404D58", Length = "0x28")]
	[Token(Token = "0x6000936")]
	internal AssignLocalInstruction(int index) { }

	[Address(RVA = "0x1404E48", Offset = "0x1404E48", Length = "0x78")]
	[Token(Token = "0x600093B")]
	public override Instruction BoxIfIndexMatches(int index) { }

	[Address(RVA = "0x1404D80", Offset = "0x1404D80", Length = "0x8")]
	[Token(Token = "0x6000937")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1404D90", Offset = "0x1404D90", Length = "0x40")]
	[Token(Token = "0x6000939")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1404D88", Offset = "0x1404D88", Length = "0x8")]
	[Token(Token = "0x6000938")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1404DD0", Offset = "0x1404DD0", Length = "0x78")]
	[Token(Token = "0x600093A")]
	public virtual int Run(InterpretedFrame frame) { }

}

