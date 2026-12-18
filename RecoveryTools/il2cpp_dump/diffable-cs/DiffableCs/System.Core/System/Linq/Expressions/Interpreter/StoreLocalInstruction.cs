namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A5")]
internal sealed class StoreLocalInstruction : LocalAccessInstruction, IBoxableInstruction
{

	[Token(Token = "0x170001DA")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1404EE8", Offset = "0x1404EE8", Length = "0x8")]
		[Token(Token = "0x600093D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DB")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1404EF0", Offset = "0x1404EF0", Length = "0x40")]
		[Token(Token = "0x600093E")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1404EC0", Offset = "0x1404EC0", Length = "0x28")]
	[Token(Token = "0x600093C")]
	internal StoreLocalInstruction(int index) { }

	[Address(RVA = "0x1404FA8", Offset = "0x1404FA8", Length = "0x78")]
	[Token(Token = "0x6000940")]
	public override Instruction BoxIfIndexMatches(int index) { }

	[Address(RVA = "0x1404EE8", Offset = "0x1404EE8", Length = "0x8")]
	[Token(Token = "0x600093D")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1404EF0", Offset = "0x1404EF0", Length = "0x40")]
	[Token(Token = "0x600093E")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1404F30", Offset = "0x1404F30", Length = "0x78")]
	[Token(Token = "0x600093F")]
	public virtual int Run(InterpretedFrame frame) { }

}

