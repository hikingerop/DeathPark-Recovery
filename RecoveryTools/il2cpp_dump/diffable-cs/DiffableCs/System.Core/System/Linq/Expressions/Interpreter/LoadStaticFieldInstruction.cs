namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000136")]
internal sealed class LoadStaticFieldInstruction : FieldInstruction
{

	[Token(Token = "0x17000198")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E5F64", Offset = "0x13E5F64", Length = "0x40")]
		[Token(Token = "0x60006CF")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000199")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E5FA4", Offset = "0x13E5FA4", Length = "0x8")]
		[Token(Token = "0x60006D0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E5F3C", Offset = "0x13E5F3C", Length = "0x28")]
	[Token(Token = "0x60006CE")]
	public LoadStaticFieldInstruction(FieldInfo field) { }

	[Address(RVA = "0x13E5F64", Offset = "0x13E5F64", Length = "0x40")]
	[Token(Token = "0x60006CF")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E5FA4", Offset = "0x13E5FA4", Length = "0x8")]
	[Token(Token = "0x60006D0")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E5FAC", Offset = "0x13E5FAC", Length = "0x44")]
	[Token(Token = "0x60006D1")]
	public virtual int Run(InterpretedFrame frame) { }

}

