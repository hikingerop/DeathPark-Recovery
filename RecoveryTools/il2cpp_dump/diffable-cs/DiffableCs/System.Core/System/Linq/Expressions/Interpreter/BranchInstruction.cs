namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000EE")]
internal class BranchInstruction : OffsetInstruction
{
	[Token(Token = "0x4000221")]
	private static Instruction[][][] s_caches; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000222")]
	internal readonly bool _hasResult; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x4000223")]
	internal readonly bool _hasValue; //Field offset: 0x15

	[Token(Token = "0x17000162")]
	public virtual Instruction[] Cache
	{
		[Address(RVA = "0x13DFCAC", Offset = "0x13DFCAC", Length = "0x228")]
		[Token(Token = "0x60005F0")]
		 get { } //Length: 552
	}

	[Token(Token = "0x17000164")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DFF70", Offset = "0x13DFF70", Length = "0x8")]
		[Token(Token = "0x60005F4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000163")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DFF30", Offset = "0x13DFF30", Length = "0x40")]
		[Token(Token = "0x60005F3")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000165")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DFF78", Offset = "0x13DFF78", Length = "0x8")]
		[Token(Token = "0x60005F5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DFED4", Offset = "0x13DFED4", Length = "0x24")]
	[Token(Token = "0x60005F1")]
	internal BranchInstruction() { }

	[Address(RVA = "0x13DFEF8", Offset = "0x13DFEF8", Length = "0x38")]
	[Token(Token = "0x60005F2")]
	public BranchInstruction(bool hasResult, bool hasValue) { }

	[Address(RVA = "0x13DFCAC", Offset = "0x13DFCAC", Length = "0x228")]
	[Token(Token = "0x60005F0")]
	public virtual Instruction[] get_Cache() { }

	[Address(RVA = "0x13DFF70", Offset = "0x13DFF70", Length = "0x8")]
	[Token(Token = "0x60005F4")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DFF30", Offset = "0x13DFF30", Length = "0x40")]
	[Token(Token = "0x60005F3")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DFF78", Offset = "0x13DFF78", Length = "0x8")]
	[Token(Token = "0x60005F5")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DFF80", Offset = "0x13DFF80", Length = "0x8")]
	[Token(Token = "0x60005F6")]
	public virtual int Run(InterpretedFrame frame) { }

}

