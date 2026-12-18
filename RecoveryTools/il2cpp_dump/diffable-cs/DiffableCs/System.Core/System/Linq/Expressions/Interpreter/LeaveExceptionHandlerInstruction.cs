namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000FA")]
internal sealed class LeaveExceptionHandlerInstruction : IndexedBranchInstruction
{
	[Token(Token = "0x4000235")]
	private static readonly LeaveExceptionHandlerInstruction[] s_cache; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000236")]
	private readonly bool _hasValue; //Field offset: 0x14

	[Token(Token = "0x17000181")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1750", Offset = "0x13E1750", Length = "0x8")]
		[Token(Token = "0x600063B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000180")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1710", Offset = "0x13E1710", Length = "0x40")]
		[Token(Token = "0x600063A")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000182")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E1758", Offset = "0x13E1758", Length = "0x8")]
		[Token(Token = "0x600063C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E18A0", Offset = "0x13E18A0", Length = "0x68")]
	[Token(Token = "0x600063F")]
	private static LeaveExceptionHandlerInstruction() { }

	[Address(RVA = "0x13E16E0", Offset = "0x13E16E0", Length = "0x30")]
	[Token(Token = "0x6000639")]
	private LeaveExceptionHandlerInstruction(int labelIndex, bool hasValue) { }

	[Address(RVA = "0x13E1760", Offset = "0x13E1760", Length = "0x11C")]
	[Token(Token = "0x600063D")]
	internal static LeaveExceptionHandlerInstruction Create(int labelIndex, bool hasValue) { }

	[Address(RVA = "0x13E1750", Offset = "0x13E1750", Length = "0x8")]
	[Token(Token = "0x600063B")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E1710", Offset = "0x13E1710", Length = "0x40")]
	[Token(Token = "0x600063A")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1758", Offset = "0x13E1758", Length = "0x8")]
	[Token(Token = "0x600063C")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E187C", Offset = "0x13E187C", Length = "0x24")]
	[Token(Token = "0x600063E")]
	public virtual int Run(InterpretedFrame frame) { }

}

