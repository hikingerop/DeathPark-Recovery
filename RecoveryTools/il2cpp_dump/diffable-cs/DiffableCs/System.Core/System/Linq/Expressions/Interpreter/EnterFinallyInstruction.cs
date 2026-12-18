namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F3")]
internal sealed class EnterFinallyInstruction : IndexedBranchInstruction
{
	[Token(Token = "0x400022C")]
	private static readonly EnterFinallyInstruction[] s_cache; //Field offset: 0x0

	[Token(Token = "0x17000171")]
	public virtual int ConsumedContinuations
	{
		[Address(RVA = "0x13E0EC0", Offset = "0x13E0EC0", Length = "0x8")]
		[Token(Token = "0x6000614")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016F")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E0E78", Offset = "0x13E0E78", Length = "0x40")]
		[Token(Token = "0x6000612")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000170")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E0EB8", Offset = "0x13E0EB8", Length = "0x8")]
		[Token(Token = "0x6000613")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E1028", Offset = "0x13E1028", Length = "0x68")]
	[Token(Token = "0x6000617")]
	private static EnterFinallyInstruction() { }

	[Address(RVA = "0x13E0E50", Offset = "0x13E0E50", Length = "0x28")]
	[Token(Token = "0x6000611")]
	private EnterFinallyInstruction(int labelIndex) { }

	[Address(RVA = "0x13E0EC8", Offset = "0x13E0EC8", Length = "0xF4")]
	[Token(Token = "0x6000615")]
	internal static EnterFinallyInstruction Create(int labelIndex) { }

	[Address(RVA = "0x13E0EC0", Offset = "0x13E0EC0", Length = "0x8")]
	[Token(Token = "0x6000614")]
	public virtual int get_ConsumedContinuations() { }

	[Address(RVA = "0x13E0E78", Offset = "0x13E0E78", Length = "0x40")]
	[Token(Token = "0x6000612")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E0EB8", Offset = "0x13E0EB8", Length = "0x8")]
	[Token(Token = "0x6000613")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E0FBC", Offset = "0x13E0FBC", Length = "0x6C")]
	[Token(Token = "0x6000616")]
	public virtual int Run(InterpretedFrame frame) { }

}

