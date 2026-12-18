namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000219")]
internal sealed class LoadObjectInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003DE")]
	private readonly object _value; //Field offset: 0x10

	[Token(Token = "0x17000221")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14108B8", Offset = "0x14108B8", Length = "0x40")]
		[Token(Token = "0x6000A83")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000220")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14108B0", Offset = "0x14108B0", Length = "0x8")]
		[Token(Token = "0x6000A82")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1410888", Offset = "0x1410888", Length = "0x28")]
	[Token(Token = "0x6000A81")]
	internal LoadObjectInstruction(object value) { }

	[Address(RVA = "0x14108B8", Offset = "0x14108B8", Length = "0x40")]
	[Token(Token = "0x6000A83")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14108B0", Offset = "0x14108B0", Length = "0x8")]
	[Token(Token = "0x6000A82")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x14108F8", Offset = "0x14108F8", Length = "0x74")]
	[Token(Token = "0x6000A84")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x141096C", Offset = "0x141096C", Length = "0xAC")]
	[Token(Token = "0x6000A85")]
	public virtual string ToString() { }

}

