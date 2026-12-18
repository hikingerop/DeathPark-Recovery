namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000200")]
internal sealed class NullCheckInstruction : Instruction
{
	[Token(Token = "0x40003C8")]
	public static readonly Instruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000211")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140CE04", Offset = "0x140CE04", Length = "0x8")]
		[Token(Token = "0x6000A36")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000213")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140CE14", Offset = "0x140CE14", Length = "0x40")]
		[Token(Token = "0x6000A38")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000212")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140CE0C", Offset = "0x140CE0C", Length = "0x8")]
		[Token(Token = "0x6000A37")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140CEB0", Offset = "0x140CEB0", Length = "0x5C")]
	[Token(Token = "0x6000A3A")]
	private static NullCheckInstruction() { }

	[Address(RVA = "0x140CDFC", Offset = "0x140CDFC", Length = "0x8")]
	[Token(Token = "0x6000A35")]
	private NullCheckInstruction() { }

	[Address(RVA = "0x140CE04", Offset = "0x140CE04", Length = "0x8")]
	[Token(Token = "0x6000A36")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140CE14", Offset = "0x140CE14", Length = "0x40")]
	[Token(Token = "0x6000A38")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140CE0C", Offset = "0x140CE0C", Length = "0x8")]
	[Token(Token = "0x6000A37")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x140CE54", Offset = "0x140CE54", Length = "0x5C")]
	[Token(Token = "0x6000A39")]
	public virtual int Run(InterpretedFrame frame) { }

}

