namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A8")]
internal sealed class AssignLocalToClosureInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001E1")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x14053A4", Offset = "0x14053A4", Length = "0x8")]
		[Token(Token = "0x600094B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E3")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14053B4", Offset = "0x14053B4", Length = "0x40")]
		[Token(Token = "0x600094D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001E2")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14053AC", Offset = "0x14053AC", Length = "0x8")]
		[Token(Token = "0x600094C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140537C", Offset = "0x140537C", Length = "0x28")]
	[Token(Token = "0x600094A")]
	internal AssignLocalToClosureInstruction(int index) { }

	[Address(RVA = "0x14053A4", Offset = "0x14053A4", Length = "0x8")]
	[Token(Token = "0x600094B")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x14053B4", Offset = "0x14053B4", Length = "0x40")]
	[Token(Token = "0x600094D")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14053AC", Offset = "0x14053AC", Length = "0x8")]
	[Token(Token = "0x600094C")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x14053F4", Offset = "0x14053F4", Length = "0xE8")]
	[Token(Token = "0x600094E")]
	public virtual int Run(InterpretedFrame frame) { }

}

