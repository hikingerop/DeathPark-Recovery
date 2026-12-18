namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000FD")]
internal sealed class StringSwitchInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023E")]
	private readonly Dictionary<String, Int32> _cases; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400023F")]
	private readonly StrongBox<Int32> _nullCase; //Field offset: 0x18

	[Token(Token = "0x17000189")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1BF0", Offset = "0x13E1BF0", Length = "0x8")]
		[Token(Token = "0x600064D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000188")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1BB0", Offset = "0x13E1BB0", Length = "0x40")]
		[Token(Token = "0x600064C")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E1B84", Offset = "0x13E1B84", Length = "0x2C")]
	[Token(Token = "0x600064B")]
	internal StringSwitchInstruction(Dictionary<String, Int32> cases, StrongBox<Int32> nullCase) { }

	[Address(RVA = "0x13E1BF0", Offset = "0x13E1BF0", Length = "0x8")]
	[Token(Token = "0x600064D")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E1BB0", Offset = "0x13E1BB0", Length = "0x40")]
	[Token(Token = "0x600064C")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1BF8", Offset = "0x13E1BF8", Length = "0xC0")]
	[Token(Token = "0x600064E")]
	public virtual int Run(InterpretedFrame frame) { }

}

