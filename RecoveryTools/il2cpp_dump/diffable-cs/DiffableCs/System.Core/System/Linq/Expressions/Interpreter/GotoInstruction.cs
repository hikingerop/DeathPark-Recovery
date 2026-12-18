namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F0")]
internal sealed class GotoInstruction : IndexedBranchInstruction
{
	[Token(Token = "0x4000225")]
	private static readonly GotoInstruction[] s_cache; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000226")]
	private readonly bool _hasResult; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x4000227")]
	private readonly bool _hasValue; //Field offset: 0x15
	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x4000228")]
	private readonly bool _labelTargetGetsValue; //Field offset: 0x16

	[Token(Token = "0x17000167")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E01B8", Offset = "0x13E01B8", Length = "0x8")]
		[Token(Token = "0x60005FC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000166")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E0178", Offset = "0x13E0178", Length = "0x40")]
		[Token(Token = "0x60005FB")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000168")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E01C0", Offset = "0x13E01C0", Length = "0x8")]
		[Token(Token = "0x60005FD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E0440", Offset = "0x13E0440", Length = "0x68")]
	[Token(Token = "0x6000601")]
	private static GotoInstruction() { }

	[Address(RVA = "0x13E01C8", Offset = "0x13E01C8", Length = "0x48")]
	[Token(Token = "0x60005FE")]
	private GotoInstruction(int targetIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	[Address(RVA = "0x13E0210", Offset = "0x13E0210", Length = "0x168")]
	[Token(Token = "0x60005FF")]
	internal static GotoInstruction Create(int labelIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	[Address(RVA = "0x13E01B8", Offset = "0x13E01B8", Length = "0x8")]
	[Token(Token = "0x60005FC")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E0178", Offset = "0x13E0178", Length = "0x40")]
	[Token(Token = "0x60005FB")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E01C0", Offset = "0x13E01C0", Length = "0x8")]
	[Token(Token = "0x60005FD")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E0378", Offset = "0x13E0378", Length = "0xC8")]
	[Token(Token = "0x6000600")]
	public virtual int Run(InterpretedFrame frame) { }

}

