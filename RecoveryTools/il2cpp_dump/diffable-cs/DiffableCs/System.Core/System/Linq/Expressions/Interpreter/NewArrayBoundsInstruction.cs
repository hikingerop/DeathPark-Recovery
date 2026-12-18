namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E0")]
internal sealed class NewArrayBoundsInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020D")]
	private readonly Type _elementType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400020E")]
	private readonly int _rank; //Field offset: 0x18

	[Token(Token = "0x17000143")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DDA34", Offset = "0x13DDA34", Length = "0x8")]
		[Token(Token = "0x60005A5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000145")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DDA44", Offset = "0x13DDA44", Length = "0x40")]
		[Token(Token = "0x60005A7")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000144")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DDA3C", Offset = "0x13DDA3C", Length = "0x8")]
		[Token(Token = "0x60005A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DDA04", Offset = "0x13DDA04", Length = "0x30")]
	[Token(Token = "0x60005A4")]
	internal NewArrayBoundsInstruction(Type elementType, int rank) { }

	[Address(RVA = "0x13DDA34", Offset = "0x13DDA34", Length = "0x8")]
	[Token(Token = "0x60005A5")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DDA44", Offset = "0x13DDA44", Length = "0x40")]
	[Token(Token = "0x60005A7")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DDA3C", Offset = "0x13DDA3C", Length = "0x8")]
	[Token(Token = "0x60005A6")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DDA84", Offset = "0x13DDA84", Length = "0x10C")]
	[Token(Token = "0x60005A8")]
	public virtual int Run(InterpretedFrame frame) { }

}

