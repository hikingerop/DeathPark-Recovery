namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F2")]
internal sealed class EnterTryFaultInstruction : IndexedBranchInstruction
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400022B")]
	private TryFaultHandler _tryHandler; //Field offset: 0x18

	[Token(Token = "0x1700016E")]
	internal TryFaultHandler Handler
	{
		[Address(RVA = "0x13E0C40", Offset = "0x13E0C40", Length = "0x8")]
		[Token(Token = "0x600060E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700016C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E0BF8", Offset = "0x13E0BF8", Length = "0x40")]
		[Token(Token = "0x600060C")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700016D")]
	public virtual int ProducedContinuations
	{
		[Address(RVA = "0x13E0C38", Offset = "0x13E0C38", Length = "0x8")]
		[Token(Token = "0x600060D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E0BD0", Offset = "0x13E0BD0", Length = "0x28")]
	[Token(Token = "0x600060B")]
	internal EnterTryFaultInstruction(int targetIndex) { }

	[Address(RVA = "0x13E0C40", Offset = "0x13E0C40", Length = "0x8")]
	[Token(Token = "0x600060E")]
	internal TryFaultHandler get_Handler() { }

	[Address(RVA = "0x13E0BF8", Offset = "0x13E0BF8", Length = "0x40")]
	[Token(Token = "0x600060C")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E0C38", Offset = "0x13E0C38", Length = "0x8")]
	[Token(Token = "0x600060D")]
	public virtual int get_ProducedContinuations() { }

	[Address(RVA = "0x13E0C50", Offset = "0x13E0C50", Length = "0x200")]
	[Token(Token = "0x6000610")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13E0C48", Offset = "0x13E0C48", Length = "0x8")]
	[Token(Token = "0x600060F")]
	internal void SetTryHandler(TryFaultHandler tryHandler) { }

}

