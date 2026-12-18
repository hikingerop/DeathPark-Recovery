namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000EC")]
internal sealed class BranchTrueInstruction : OffsetInstruction
{
	[Token(Token = "0x400021F")]
	private static Instruction[] s_cache; //Field offset: 0x0

	[Token(Token = "0x1700015B")]
	public virtual Instruction[] Cache
	{
		[Address(RVA = "0x13DFA54", Offset = "0x13DFA54", Length = "0x84")]
		[Token(Token = "0x60005E5")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700015D")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DFB18", Offset = "0x13DFB18", Length = "0x8")]
		[Token(Token = "0x60005E7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DFAD8", Offset = "0x13DFAD8", Length = "0x40")]
		[Token(Token = "0x60005E6")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13DFB84", Offset = "0x13DFB84", Length = "0x10")]
	[Token(Token = "0x60005E9")]
	public BranchTrueInstruction() { }

	[Address(RVA = "0x13DFA54", Offset = "0x13DFA54", Length = "0x84")]
	[Token(Token = "0x60005E5")]
	public virtual Instruction[] get_Cache() { }

	[Address(RVA = "0x13DFB18", Offset = "0x13DFB18", Length = "0x8")]
	[Token(Token = "0x60005E7")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DFAD8", Offset = "0x13DFAD8", Length = "0x40")]
	[Token(Token = "0x60005E6")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DFB20", Offset = "0x13DFB20", Length = "0x64")]
	[Token(Token = "0x60005E8")]
	public virtual int Run(InterpretedFrame frame) { }

}

