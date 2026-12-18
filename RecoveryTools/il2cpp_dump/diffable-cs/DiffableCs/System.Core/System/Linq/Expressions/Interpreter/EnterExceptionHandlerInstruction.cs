namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F9")]
internal sealed class EnterExceptionHandlerInstruction : Instruction
{
	[Token(Token = "0x4000232")]
	internal static readonly EnterExceptionHandlerInstruction Void; //Field offset: 0x0
	[Token(Token = "0x4000233")]
	internal static readonly EnterExceptionHandlerInstruction NonVoid; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000234")]
	private readonly bool _hasValue; //Field offset: 0x10

	[Token(Token = "0x1700017E")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1640", Offset = "0x13E1640", Length = "0x8")]
		[Token(Token = "0x6000635")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700017D")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1600", Offset = "0x13E1600", Length = "0x40")]
		[Token(Token = "0x6000634")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700017F")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E1648", Offset = "0x13E1648", Length = "0x8")]
		[Token(Token = "0x6000636")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E1658", Offset = "0x13E1658", Length = "0x88")]
	[Token(Token = "0x6000638")]
	private static EnterExceptionHandlerInstruction() { }

	[Address(RVA = "0x13E15D8", Offset = "0x13E15D8", Length = "0x28")]
	[Token(Token = "0x6000633")]
	private EnterExceptionHandlerInstruction(bool hasValue) { }

	[Address(RVA = "0x13E1640", Offset = "0x13E1640", Length = "0x8")]
	[Token(Token = "0x6000635")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E1600", Offset = "0x13E1600", Length = "0x40")]
	[Token(Token = "0x6000634")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1648", Offset = "0x13E1648", Length = "0x8")]
	[Token(Token = "0x6000636")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E1650", Offset = "0x13E1650", Length = "0x8")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000637")]
	public virtual int Run(InterpretedFrame frame) { }

}

