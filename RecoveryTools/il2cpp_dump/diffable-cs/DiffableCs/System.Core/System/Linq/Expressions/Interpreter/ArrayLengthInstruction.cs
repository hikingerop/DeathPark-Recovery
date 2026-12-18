namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E3")]
internal sealed class ArrayLengthInstruction : Instruction
{
	[Token(Token = "0x4000211")]
	public static readonly ArrayLengthInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x1700014B")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DDE2C", Offset = "0x13DDE2C", Length = "0x8")]
		[Token(Token = "0x60005B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014D")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DDE3C", Offset = "0x13DDE3C", Length = "0x40")]
		[Token(Token = "0x60005B6")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700014C")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DDE34", Offset = "0x13DDE34", Length = "0x8")]
		[Token(Token = "0x60005B5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DDF00", Offset = "0x13DDF00", Length = "0x5C")]
	[Token(Token = "0x60005B9")]
	private static ArrayLengthInstruction() { }

	[Address(RVA = "0x13DDE7C", Offset = "0x13DDE7C", Length = "0x8")]
	[Token(Token = "0x60005B7")]
	private ArrayLengthInstruction() { }

	[Address(RVA = "0x13DDE2C", Offset = "0x13DDE2C", Length = "0x8")]
	[Token(Token = "0x60005B4")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DDE3C", Offset = "0x13DDE3C", Length = "0x40")]
	[Token(Token = "0x60005B6")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DDE34", Offset = "0x13DDE34", Length = "0x8")]
	[Token(Token = "0x60005B5")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DDE84", Offset = "0x13DDE84", Length = "0x7C")]
	[Token(Token = "0x60005B8")]
	public virtual int Run(InterpretedFrame frame) { }

}

