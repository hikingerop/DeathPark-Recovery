namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000EB")]
internal sealed class BranchFalseInstruction : OffsetInstruction
{
	[Token(Token = "0x400021E")]
	private static Instruction[] s_cache; //Field offset: 0x0

	[Token(Token = "0x17000158")]
	public virtual Instruction[] Cache
	{
		[Address(RVA = "0x13DF914", Offset = "0x13DF914", Length = "0x84")]
		[Token(Token = "0x60005E0")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700015A")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DF9D8", Offset = "0x13DF9D8", Length = "0x8")]
		[Token(Token = "0x60005E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000159")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DF998", Offset = "0x13DF998", Length = "0x40")]
		[Token(Token = "0x60005E1")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13DFA44", Offset = "0x13DFA44", Length = "0x10")]
	[Token(Token = "0x60005E4")]
	public BranchFalseInstruction() { }

	[Address(RVA = "0x13DF914", Offset = "0x13DF914", Length = "0x84")]
	[Token(Token = "0x60005E0")]
	public virtual Instruction[] get_Cache() { }

	[Address(RVA = "0x13DF9D8", Offset = "0x13DF9D8", Length = "0x8")]
	[Token(Token = "0x60005E2")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DF998", Offset = "0x13DF998", Length = "0x40")]
	[Token(Token = "0x60005E1")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DF9E0", Offset = "0x13DF9E0", Length = "0x64")]
	[Token(Token = "0x60005E3")]
	public virtual int Run(InterpretedFrame frame) { }

}

