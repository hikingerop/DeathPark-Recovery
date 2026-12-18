namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A9")]
internal sealed class ValueTypeCopyInstruction : Instruction
{
	[Token(Token = "0x4000373")]
	public static readonly ValueTypeCopyInstruction Instruction; //Field offset: 0x0

	[Token(Token = "0x170001E4")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x14054DC", Offset = "0x14054DC", Length = "0x8")]
		[Token(Token = "0x600094F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E6")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14054EC", Offset = "0x14054EC", Length = "0x40")]
		[Token(Token = "0x6000951")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001E5")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14054E4", Offset = "0x14054E4", Length = "0x8")]
		[Token(Token = "0x6000950")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1405578", Offset = "0x1405578", Length = "0x5C")]
	[Token(Token = "0x6000954")]
	private static ValueTypeCopyInstruction() { }

	[Address(RVA = "0x1405570", Offset = "0x1405570", Length = "0x8")]
	[Token(Token = "0x6000953")]
	public ValueTypeCopyInstruction() { }

	[Address(RVA = "0x14054DC", Offset = "0x14054DC", Length = "0x8")]
	[Token(Token = "0x600094F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x14054EC", Offset = "0x14054EC", Length = "0x40")]
	[Token(Token = "0x6000951")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14054E4", Offset = "0x14054E4", Length = "0x8")]
	[Token(Token = "0x6000950")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x140552C", Offset = "0x140552C", Length = "0x44")]
	[Token(Token = "0x6000952")]
	public virtual int Run(InterpretedFrame frame) { }

}

