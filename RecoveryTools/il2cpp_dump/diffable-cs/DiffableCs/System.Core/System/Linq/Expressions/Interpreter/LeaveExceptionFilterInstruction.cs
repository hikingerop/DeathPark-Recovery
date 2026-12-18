namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F8")]
internal sealed class LeaveExceptionFilterInstruction : Instruction
{
	[Token(Token = "0x4000231")]
	internal static readonly LeaveExceptionFilterInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x1700017C")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E156C", Offset = "0x13E156C", Length = "0x8")]
		[Token(Token = "0x6000630")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700017B")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E152C", Offset = "0x13E152C", Length = "0x40")]
		[Token(Token = "0x600062F")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E157C", Offset = "0x13E157C", Length = "0x5C")]
	[Token(Token = "0x6000632")]
	private static LeaveExceptionFilterInstruction() { }

	[Address(RVA = "0x13E1524", Offset = "0x13E1524", Length = "0x8")]
	[Token(Token = "0x600062E")]
	private LeaveExceptionFilterInstruction() { }

	[Address(RVA = "0x13E156C", Offset = "0x13E156C", Length = "0x8")]
	[Token(Token = "0x6000630")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E152C", Offset = "0x13E152C", Length = "0x40")]
	[Token(Token = "0x600062F")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1574", Offset = "0x13E1574", Length = "0x8")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000631")]
	public virtual int Run(InterpretedFrame frame) { }

}

