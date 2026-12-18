namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000138")]
internal sealed class StoreFieldInstruction : FieldInstruction
{

	[Token(Token = "0x1700019E")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E613C", Offset = "0x13E613C", Length = "0x8")]
		[Token(Token = "0x60006D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019D")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E60FC", Offset = "0x13E60FC", Length = "0x40")]
		[Token(Token = "0x60006D8")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E60D4", Offset = "0x13E60D4", Length = "0x28")]
	[Token(Token = "0x60006D7")]
	public StoreFieldInstruction(FieldInfo field) { }

	[Address(RVA = "0x13E613C", Offset = "0x13E613C", Length = "0x8")]
	[Token(Token = "0x60006D9")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E60FC", Offset = "0x13E60FC", Length = "0x40")]
	[Token(Token = "0x60006D8")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E6144", Offset = "0x13E6144", Length = "0x58")]
	[Token(Token = "0x60006DA")]
	public virtual int Run(InterpretedFrame frame) { }

}

