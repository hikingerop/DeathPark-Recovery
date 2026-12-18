namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F1")]
internal sealed class EnterTryCatchFinallyInstruction : IndexedBranchInstruction
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000229")]
	private readonly bool _hasFinally; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400022A")]
	private TryCatchFinallyHandler _tryHandler; //Field offset: 0x18

	[Token(Token = "0x17000169")]
	internal TryCatchFinallyHandler Handler
	{
		[Address(RVA = "0x13E04B0", Offset = "0x13E04B0", Length = "0x8")]
		[Token(Token = "0x6000603")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700016B")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E0AC4", Offset = "0x13E0AC4", Length = "0x6C")]
		[Token(Token = "0x6000609")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700016A")]
	public virtual int ProducedContinuations
	{
		[Address(RVA = "0x13E04B8", Offset = "0x13E04B8", Length = "0x8")]
		[Token(Token = "0x6000604")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E04C0", Offset = "0x13E04C0", Length = "0x30")]
	[Token(Token = "0x6000605")]
	private EnterTryCatchFinallyInstruction(int targetIndex, bool hasFinally) { }

	[Address(RVA = "0x13E0554", Offset = "0x13E0554", Length = "0x60")]
	[Token(Token = "0x6000607")]
	internal static EnterTryCatchFinallyInstruction CreateTryCatch() { }

	[Address(RVA = "0x13E04F0", Offset = "0x13E04F0", Length = "0x64")]
	[Token(Token = "0x6000606")]
	internal static EnterTryCatchFinallyInstruction CreateTryFinally(int labelIndex) { }

	[Address(RVA = "0x13E04B0", Offset = "0x13E04B0", Length = "0x8")]
	[Token(Token = "0x6000603")]
	internal TryCatchFinallyHandler get_Handler() { }

	[Address(RVA = "0x13E0AC4", Offset = "0x13E0AC4", Length = "0x6C")]
	[Token(Token = "0x6000609")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E04B8", Offset = "0x13E04B8", Length = "0x8")]
	[Token(Token = "0x6000604")]
	public virtual int get_ProducedContinuations() { }

	[Address(RVA = "0x13E05B4", Offset = "0x13E05B4", Length = "0x510")]
	[Token(Token = "0x6000608")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13E04A8", Offset = "0x13E04A8", Length = "0x8")]
	[Token(Token = "0x6000602")]
	internal void SetTryHandler(TryCatchFinallyHandler tryHandler) { }

	[Address(RVA = "0x13E0B30", Offset = "0x13E0B30", Length = "0xA0")]
	[Token(Token = "0x600060A")]
	public virtual string ToString() { }

}

