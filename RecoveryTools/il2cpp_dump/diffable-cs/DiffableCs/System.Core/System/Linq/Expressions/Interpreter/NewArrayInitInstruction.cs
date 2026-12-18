namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000DE")]
internal sealed class NewArrayInitInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020A")]
	private readonly Type _elementType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400020B")]
	private readonly int _elementCount; //Field offset: 0x18

	[Token(Token = "0x1700013D")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DD708", Offset = "0x13DD708", Length = "0x8")]
		[Token(Token = "0x600059B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700013F")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DD718", Offset = "0x13DD718", Length = "0x40")]
		[Token(Token = "0x600059D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700013E")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DD710", Offset = "0x13DD710", Length = "0x8")]
		[Token(Token = "0x600059C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DD6D8", Offset = "0x13DD6D8", Length = "0x30")]
	[Token(Token = "0x600059A")]
	internal NewArrayInitInstruction(Type elementType, int elementCount) { }

	[Address(RVA = "0x13DD708", Offset = "0x13DD708", Length = "0x8")]
	[Token(Token = "0x600059B")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DD718", Offset = "0x13DD718", Length = "0x40")]
	[Token(Token = "0x600059D")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DD710", Offset = "0x13DD710", Length = "0x8")]
	[Token(Token = "0x600059C")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DD758", Offset = "0x13DD758", Length = "0x90")]
	[Token(Token = "0x600059E")]
	public virtual int Run(InterpretedFrame frame) { }

}

