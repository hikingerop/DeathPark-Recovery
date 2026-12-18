namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000FC")]
internal sealed class IntSwitchInstruction : Instruction
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400023D")]
	private readonly Dictionary<T, Int32> _cases; //Field offset: 0x0

	[Token(Token = "0x17000187")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0xFFEEBC", Offset = "0xFFEEBC", Length = "0x8")]
		[Token(Token = "0x6000649")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000186")]
	public virtual string InstructionName
	{
		[Address(RVA = "0xFFEE7C", Offset = "0xFFEE7C", Length = "0x40")]
		[Token(Token = "0x6000648")]
		 get { } //Length: 64
	}

	[Address(RVA = "0xFFEE54", Offset = "0xFFEE54", Length = "0x28")]
	[Token(Token = "0x6000647")]
	internal IntSwitchInstruction`1(Dictionary<T, Int32> cases) { }

	[Address(RVA = "0xFFEEBC", Offset = "0xFFEEBC", Length = "0x8")]
	[Token(Token = "0x6000649")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0xFFEE7C", Offset = "0xFFEE7C", Length = "0x40")]
	[Token(Token = "0x6000648")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0xFFEEC4", Offset = "0xFFEEC4", Length = "0x114")]
	[Token(Token = "0x600064A")]
	public virtual int Run(InterpretedFrame frame) { }

}

