namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001B3")]
internal sealed class RuntimeVariablesInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000378")]
	private readonly int _count; //Field offset: 0x10

	[Token(Token = "0x170001F0")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140612C", Offset = "0x140612C", Length = "0x8")]
		[Token(Token = "0x6000974")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F1")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1406134", Offset = "0x1406134", Length = "0x40")]
		[Token(Token = "0x6000975")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001EF")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1406124", Offset = "0x1406124", Length = "0x8")]
		[Token(Token = "0x6000973")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14060FC", Offset = "0x14060FC", Length = "0x28")]
	[Token(Token = "0x6000972")]
	public RuntimeVariablesInstruction(int count) { }

	[Address(RVA = "0x140612C", Offset = "0x140612C", Length = "0x8")]
	[Token(Token = "0x6000974")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1406134", Offset = "0x1406134", Length = "0x40")]
	[Token(Token = "0x6000975")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1406124", Offset = "0x1406124", Length = "0x8")]
	[Token(Token = "0x6000973")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1406174", Offset = "0x1406174", Length = "0x134")]
	[Token(Token = "0x6000976")]
	public virtual int Run(InterpretedFrame frame) { }

}

