namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000107")]
internal sealed class DefaultValueInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000248")]
	private readonly Type _type; //Field offset: 0x10

	[Token(Token = "0x1700018E")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E2574", Offset = "0x13E2574", Length = "0x40")]
		[Token(Token = "0x6000666")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700018D")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E256C", Offset = "0x13E256C", Length = "0x8")]
		[Token(Token = "0x6000665")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E2544", Offset = "0x13E2544", Length = "0x28")]
	[Token(Token = "0x6000664")]
	internal DefaultValueInstruction(Type type) { }

	[Address(RVA = "0x13E2574", Offset = "0x13E2574", Length = "0x40")]
	[Token(Token = "0x6000666")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E256C", Offset = "0x13E256C", Length = "0x8")]
	[Token(Token = "0x6000665")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E25B4", Offset = "0x13E25B4", Length = "0x38")]
	[Token(Token = "0x6000667")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13E25EC", Offset = "0x13E25EC", Length = "0x6C")]
	[Token(Token = "0x6000668")]
	public virtual string ToString() { }

}

