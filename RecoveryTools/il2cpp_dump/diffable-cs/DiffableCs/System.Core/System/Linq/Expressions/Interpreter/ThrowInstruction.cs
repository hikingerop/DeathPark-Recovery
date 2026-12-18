namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000FB")]
internal sealed class ThrowInstruction : Instruction
{
	[Token(Token = "0x4000237")]
	internal static readonly ThrowInstruction Throw; //Field offset: 0x0
	[Token(Token = "0x4000238")]
	internal static readonly ThrowInstruction VoidThrow; //Field offset: 0x8
	[Token(Token = "0x4000239")]
	internal static readonly ThrowInstruction Rethrow; //Field offset: 0x10
	[Token(Token = "0x400023A")]
	internal static readonly ThrowInstruction VoidRethrow; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023B")]
	private readonly bool _hasResult; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x400023C")]
	private readonly bool _rethrow; //Field offset: 0x11

	[Token(Token = "0x17000185")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1980", Offset = "0x13E1980", Length = "0x8")]
		[Token(Token = "0x6000643")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000183")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1938", Offset = "0x13E1938", Length = "0x40")]
		[Token(Token = "0x6000641")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000184")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E1978", Offset = "0x13E1978", Length = "0x8")]
		[Token(Token = "0x6000642")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E1AB4", Offset = "0x13E1AB4", Length = "0xD0")]
	[Token(Token = "0x6000646")]
	private static ThrowInstruction() { }

	[Address(RVA = "0x13E1908", Offset = "0x13E1908", Length = "0x30")]
	[Token(Token = "0x6000640")]
	private ThrowInstruction(bool hasResult, bool isRethrow) { }

	[Address(RVA = "0x13E1980", Offset = "0x13E1980", Length = "0x8")]
	[Token(Token = "0x6000643")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E1938", Offset = "0x13E1938", Length = "0x40")]
	[Token(Token = "0x6000641")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1978", Offset = "0x13E1978", Length = "0x8")]
	[Token(Token = "0x6000642")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E1988", Offset = "0x13E1988", Length = "0x88")]
	[Token(Token = "0x6000644")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13E1A10", Offset = "0x13E1A10", Length = "0xA4")]
	[Token(Token = "0x6000645")]
	private static Exception WrapThrownObject(object thrown) { }

}

