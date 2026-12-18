namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000ED")]
internal sealed class CoalescingBranchInstruction : OffsetInstruction
{
	[Token(Token = "0x4000220")]
	private static Instruction[] s_cache; //Field offset: 0x0

	[Token(Token = "0x1700015E")]
	public virtual Instruction[] Cache
	{
		[Address(RVA = "0x13DFB94", Offset = "0x13DFB94", Length = "0x84")]
		[Token(Token = "0x60005EA")]
		 get { } //Length: 132
	}

	[Token(Token = "0x17000160")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DFC58", Offset = "0x13DFC58", Length = "0x8")]
		[Token(Token = "0x60005EC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015F")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DFC18", Offset = "0x13DFC18", Length = "0x40")]
		[Token(Token = "0x60005EB")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000161")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DFC60", Offset = "0x13DFC60", Length = "0x8")]
		[Token(Token = "0x60005ED")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DFC9C", Offset = "0x13DFC9C", Length = "0x10")]
	[Token(Token = "0x60005EF")]
	public CoalescingBranchInstruction() { }

	[Address(RVA = "0x13DFB94", Offset = "0x13DFB94", Length = "0x84")]
	[Token(Token = "0x60005EA")]
	public virtual Instruction[] get_Cache() { }

	[Address(RVA = "0x13DFC58", Offset = "0x13DFC58", Length = "0x8")]
	[Token(Token = "0x60005EC")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DFC18", Offset = "0x13DFC18", Length = "0x40")]
	[Token(Token = "0x60005EB")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DFC60", Offset = "0x13DFC60", Length = "0x8")]
	[Token(Token = "0x60005ED")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DFC68", Offset = "0x13DFC68", Length = "0x34")]
	[Token(Token = "0x60005EE")]
	public virtual int Run(InterpretedFrame frame) { }

}

