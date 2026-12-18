namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A0")]
internal sealed class LoadLocalInstruction : LocalAccessInstruction, IBoxableInstruction
{

	[Token(Token = "0x170001D0")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14047B4", Offset = "0x14047B4", Length = "0x40")]
		[Token(Token = "0x6000927")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001CF")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14047AC", Offset = "0x14047AC", Length = "0x8")]
		[Token(Token = "0x6000926")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1404784", Offset = "0x1404784", Length = "0x28")]
	[Token(Token = "0x6000925")]
	internal LoadLocalInstruction(int index) { }

	[Address(RVA = "0x140487C", Offset = "0x140487C", Length = "0x78")]
	[Token(Token = "0x6000929")]
	public override Instruction BoxIfIndexMatches(int index) { }

	[Address(RVA = "0x14047B4", Offset = "0x14047B4", Length = "0x40")]
	[Token(Token = "0x6000927")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14047AC", Offset = "0x14047AC", Length = "0x8")]
	[Token(Token = "0x6000926")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x14047F4", Offset = "0x14047F4", Length = "0x88")]
	[Token(Token = "0x6000928")]
	public virtual int Run(InterpretedFrame frame) { }

}

